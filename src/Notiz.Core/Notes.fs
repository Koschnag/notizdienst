namespace Notiz.Core

open System
open System.IO
open System.Text.Json

/// Eine Notiz: Titel, Text, beliebig viele Tags (term-notiz).
type Notiz =
    { Id    : string
      Titel : string
      Text  : string
      Tags  : string array }

module Store =

    let private notesDir root = Path.Combine(root, "notes")
    let private archivDir root = Path.Combine(root, "archiv")

    /// Mitigation risk-datenverlust: atomar schreiben — erst Temp-Datei, dann Umbenennen.
    let private write (path: string) (n: Notiz) =
        Directory.CreateDirectory(Path.GetDirectoryName path) |> ignore
        let tmp = path + ".tmp"
        File.WriteAllText(tmp, JsonSerializer.Serialize n)
        File.Move(tmp, path, true)

    let private read (path: string) : Notiz =
        JsonSerializer.Deserialize<Notiz>(File.ReadAllText path)

    let private readAll dir =
        if not (Directory.Exists dir) then []
        else [ for f in Directory.GetFiles(dir, "*.json") -> read f ]

    /// spec-notiz-anlegen: leerer Titel ist ungültig (die API antwortet darauf mit 400).
    let create root (titel: string) (text: string) (tags: string array) : Result<Notiz, string> =
        if String.IsNullOrWhiteSpace titel then
            Error "Titel darf nicht leer sein"
        else
            let n = { Id = Guid.NewGuid().ToString "N"; Titel = titel; Text = text; Tags = tags }
            write (Path.Combine(notesDir root, n.Id + ".json")) n
            Ok n

    let list root : Notiz list = readAll (notesDir root)

    let archiv root : Notiz list = readAll (archivDir root)

    /// spec-notiz-suchen: Tags sind der Suchweg; unbekanntes Tag liefert eine leere Liste.
    let searchByTag root (tag: string) : Notiz list =
        list root |> List.filter (fun n -> Array.contains tag n.Tags)

    /// spec-notiz-loeschen: zweistufig — erst ins Archiv (term-archiv), beim zweiten Mal endgültig.
    /// false, wenn die Id weder aktiv noch archiviert existiert.
    let delete root (id: string) : bool =
        let active = Path.Combine(notesDir root, id + ".json")
        let archived = Path.Combine(archivDir root, id + ".json")
        if File.Exists active then
            write archived (read active)
            File.Delete active
            true
        elif File.Exists archived then
            File.Delete archived
            true
        else
            false

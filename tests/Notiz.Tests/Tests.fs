module Notiz.Tests

// Implementiert die mit `cdd derive-code` abgeleiteten Test-Skelette.
// Die Akzeptanzkriterien sind API-formuliert; die Tests prüfen die Kernlogik,
// auf die die Endpunkte 1:1 abbilden (Error → 400, delete=false → 404).

open System
open System.IO
open Xunit
open Notiz.Core

let private tempRoot () =
    let d = Path.Combine(Path.GetTempPath(), "notiz-tests", Guid.NewGuid().ToString "N")
    Directory.CreateDirectory d |> ignore
    d

[<Fact; Trait("spot", "spec-notiz-anlegen-test-1")>]
let ``Notiz anlegen — when POST /notes aufgerufen wird then wird die Notiz gespeichert und mit Id zurückgegeben`` () =
    let root = tempRoot ()
    match Store.create root "Einkauf" "Milch und Brot" [| "einkauf"; "privat" |] with
    | Error e -> failwith e
    | Ok n ->
        Assert.False(String.IsNullOrWhiteSpace n.Id)
        let gespeichert = Assert.Single(Store.list root)
        Assert.Equal("Einkauf", gespeichert.Titel)
        Assert.Equal<string array>([| "einkauf"; "privat" |], gespeichert.Tags)

[<Fact; Trait("spot", "spec-notiz-anlegen-test-2")>]
let ``Notiz anlegen — when POST /notes aufgerufen wird then wird 400 mit Fehlermeldung geantwortet und nichts gespeichert`` () =
    let root = tempRoot ()
    match Store.create root "   " "Text ohne Titel" [||] with
    | Ok _ -> failwith "leerer Titel darf nicht gespeichert werden"
    | Error msg ->
        Assert.False(String.IsNullOrWhiteSpace msg)
        Assert.Empty(Store.list root)

[<Fact; Trait("spot", "spec-notiz-suchen-test-1")>]
let ``Notizen über Tags suchen — when GET /notes?tag=einkauf aufgerufen wird then werden genau diese zwei Notizen geliefert`` () =
    let root = tempRoot ()
    let muss = Store.create root "Milch" "" [| "einkauf" |] |> Result.toOption |> Option.get
    let auch = Store.create root "Brot" "" [| "einkauf"; "backen" |] |> Result.toOption |> Option.get
    Store.create root "Urlaub" "" [| "reise" |] |> ignore
    let treffer = Store.searchByTag root "einkauf"
    Assert.Equal(2, List.length treffer)
    let ids = treffer |> List.map (fun n -> n.Id) |> Set.ofList
    Assert.Equal<Set<string>>(Set.ofList [ muss.Id; auch.Id ], ids)

[<Fact; Trait("spot", "spec-notiz-suchen-test-2")>]
let ``Notizen über Tags suchen — when GET /notes?tag=x aufgerufen wird then wird eine leere Liste geliefert, kein Fehler`` () =
    let root = tempRoot ()
    Store.create root "Milch" "" [| "einkauf" |] |> ignore
    Assert.Empty(Store.searchByTag root "x")

[<Fact; Trait("spot", "spec-notiz-loeschen-test-1")>]
let ``Notiz löschen mit Archiv — when DELETE /notes/{id} aufgerufen wird then verschwindet sie aus der Liste und liegt im Archiv`` () =
    let root = tempRoot ()
    let n = Store.create root "Weg damit" "" [||] |> Result.toOption |> Option.get
    Assert.True(Store.delete root n.Id)
    Assert.Empty(Store.list root)
    let archiviert = Assert.Single(Store.archiv root)
    Assert.Equal(n.Id, archiviert.Id)

[<Fact; Trait("spot", "spec-notiz-loeschen-test-2")>]
let ``Notiz löschen mit Archiv — when DELETE /notes/{id} erneut aufgerufen wird then ist sie endgültig entfernt`` () =
    let root = tempRoot ()
    let n = Store.create root "Weg damit" "" [||] |> Result.toOption |> Option.get
    Assert.True(Store.delete root n.Id)   // 1. Mal: ins Archiv
    Assert.True(Store.delete root n.Id)   // 2. Mal: endgültig
    Assert.Empty(Store.list root)
    Assert.Empty(Store.archiv root)

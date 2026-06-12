module Notiz.Api.Program

open System
open Microsoft.AspNetCore.Builder
open Microsoft.AspNetCore.Http
open Notiz.Core

/// Eingabe für POST /notes.
type NeueNotiz =
    { Titel : string
      Text  : string
      Tags  : string array }

[<EntryPoint>]
let main argv =
    // Datenverzeichnis via --data, sonst ./daten (adr-001: JSON-Dateien, keine DB).
    let dataRoot =
        match Array.tryFindIndex ((=) "--data") argv with
        | Some i when argv.Length > i + 1 -> argv.[i + 1]
        | _ -> "daten"
    let rest = argv |> Array.filter (fun a -> a <> "--data" && a <> dataRoot)

    let builder = WebApplication.CreateBuilder(rest)
    let app = builder.Build()

    app.MapPost("/notes", Func<NeueNotiz, IResult>(fun eingabe ->
        match Store.create dataRoot eingabe.Titel eingabe.Text (defaultArg (Option.ofObj eingabe.Tags) [||]) with
        | Ok notiz  -> Results.Ok notiz
        | Error msg -> Results.BadRequest {| Fehler = msg |})) |> ignore

    app.MapGet("/notes", Func<string, IResult>(fun tag ->
        match Option.ofObj tag with
        | Some t -> Results.Ok(Store.searchByTag dataRoot t)
        | None   -> Results.Ok(Store.list dataRoot))) |> ignore

    app.MapGet("/archiv", Func<IResult>(fun () ->
        Results.Ok(Store.archiv dataRoot))) |> ignore

    app.MapDelete("/notes/{id}", Func<string, IResult>(fun id ->
        if Store.delete dataRoot id then Results.NoContent() else Results.NotFound())) |> ignore

    app.Run()
    0

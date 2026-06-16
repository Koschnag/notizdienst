# Notizdienst

Ein kleiner Notiz-Dienst (Notizen mit Tags anlegen, über Tags suchen, löschen mit Archiv) —
entstanden als **Fremdprojekt-Beweis** für [CDD](https://github.com/Koschnag/cong-driven-development):
aus Prosa-Beschreibung → SPOT-Modell → abgeleitete Tests → Code → gemessene Konvergenz.

- **Stack:** F#/.NET 9 (Domäne + JSON-Store), ASP.NET Minimal API. Kein Python.
- **Modell:** `.spot/` (Ontologie Notiz/Tag/Archiv, Specs, Invarianten) — `cdd validate`/`sync-tests` grün.
- **Bauen/Testen:** `dotnet test tests/Notiz.Tests` · API: `dotnet run --project src/Notiz.Api`

Spec-driven mit CDD gebaut. Lizenz: MPL-2.0.

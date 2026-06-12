# SPOT-Kontext

Generiert aus 21 Knoten (`cdd export-context`). Der SPOT-Graph ist die Quelle — dieses Dokument ist Derivat und ersetzt handgepflegte Doku.

**Konvergenz:** Aligned 21 · Pending 0 · Diverged 0 · Orphaned 0

## Ubiquitäre Sprache (Ontologie)

Diese Begriffe sind verbindlich — in Code, Antworten und allen Artefakten:

- **Archiv** — Zwischenablage für gelöschte Notizen vor dem endgültigen Entfernen
  - bezieht sich auf `term-notiz`
- **Notiz** *(auch: Note)* — Kurzer Text mit Titel und beliebig vielen Tags — die zentrale Einheit des Dienstes
- **Tag** *(auch: Schlagwort)* — Frei vergebenes Schlagwort zur Kategorisierung und Suche von Notizen
  - bezieht sich auf `term-notiz`

## Invarianten (Governance — werden bei jeder Validierung erzwungen)

- **Jeder Begriff der ubiquitären Sprache ist definiert** — jeder Begriff braucht eine Definition
- **Kritische Risiken brauchen eine Mitigation** — kritische Risiken brauchen eine Mitigation
- **Jede Spec hat mindestens einen Test** — jede Spec braucht mindestens einen Test

## Prämissen (nicht verhandelbar)

- **Ein einzelner Nutzer, lokaler Betrieb — keine Authentifizierung** — Persönliches Werkzeug; Auth wäre Komplexität ohne Nutzen
- **F#/.NET 9 — kein Python** — Ein Stack, Typsicherheit durchgängig; Vorgabe des Projekts

## Entscheidungen (ADRs)

### Notizen als JSON-Dateien, keine Datenbank (`adr-001-json-dateien`)
- **Kontext:** Mini-Dienst für einen Nutzer; Daten müssen git-diffbar und ohne Server lesbar sein
- **Entscheidung:** Eine JSON-Datei pro Notiz in einem Datenverzeichnis
- **Konsequenzen:** Kein Query-Layer; Suche lädt alle Dateien — bei Mini-Umfang akzeptabel

## Spezifikationen

### Notiz anlegen (`spec-notiz-anlegen`, Aligned)
**Intent:** Notizen mit Titel, Text und Tags entstehen über die API

- GIVEN ein gültiger Titel und Text mit zwei Tags WHEN POST /notes aufgerufen wird THEN wird die Notiz gespeichert und mit Id zurückgegeben
- GIVEN ein leerer Titel WHEN POST /notes aufgerufen wird THEN wird 400 mit Fehlermeldung geantwortet und nichts gespeichert

### Notiz löschen mit Archiv (`spec-notiz-loeschen`, Aligned)
**Intent:** Löschen ist zweistufig — erst Archiv, dann endgültig

- GIVEN eine bestehende Notiz WHEN DELETE /notes/{id} aufgerufen wird THEN verschwindet sie aus der Liste und liegt im Archiv
- GIVEN eine archivierte Notiz WHEN DELETE /notes/{id} erneut aufgerufen wird THEN ist sie endgültig entfernt

### Notizen über Tags suchen (`spec-notiz-suchen`, Aligned)
**Intent:** Tags sind der Suchweg — eine Suche liefert alle passenden Notizen

- GIVEN drei Notizen, zwei davon mit Tag einkauf WHEN GET /notes?tag=einkauf aufgerufen wird THEN werden genau diese zwei Notizen geliefert
- GIVEN ein Tag, das keine Notiz trägt WHEN GET /notes?tag=x aufgerufen wird THEN wird eine leere Liste geliefert, kein Fehler

## Risiken

- **Absturz während des Schreibens zerstört eine Notiz-Datei** (Likelihood Medium, Impact Critical) — Mitigation: Atomares Schreiben implementiert: erst Temp-Datei, dann File.Move — siehe Notiz.Core Store.write

## Komponenten

- **Notiz.Api** (`comp-notiz-api`) → hängt ab von `comp-notiz-core`
- **Notiz.Core** (`comp-notiz-core`)


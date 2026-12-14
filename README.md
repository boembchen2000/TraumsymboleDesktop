# Traumsymbole Desktop

Offline-Windows-App zum Nachschlagen von Traumsymbolen. Das Lexikon umfasst 2.598 Einträge
mit ihren traditionellen Traumdeutungen. Die Anwendung verwendet WPF und WebView2;
Oberfläche, Sternenhintergrund und Lexikondaten (`wwwroot/data/traumsymbole.json`)
werden vollständig lokal mitgeliefert. Es wird keine Internetverbindung benötigt.

## Funktionen

- Suche in 2.598 Traumsymbolen; die Treffer erscheinen schon während der Eingabe
- Suche ohne Rücksicht auf Groß-/Kleinschreibung, Umlaute und Akzente (z. B. „ae“ oder „a“ für „ä“)
- Detailansicht je Symbol mit allen Deutungen
- Querverweise („siehe …“) in den Texten sind anklickbar und führen zum genannten Symbol
- Verlauf: Zurück zur vorherigen Ansicht bzw. Trefferliste
- Schaltflächen für Zurück, Startseite und Neu laden
- Externe Links werden im Standardbrowser geöffnet; die App selbst lädt nur lokale Inhalte
- Offline-Betrieb: Alle Daten liegen im Programmordner

## Tastenkürzel

- `Strg+F`: Suchfeld fokussieren
- `Alt+Links`: zurück zur Trefferliste
- `F5`: Oberfläche neu laden

## Voraussetzungen

- Windows 10/11 (64 Bit)
- Microsoft Edge WebView2 Runtime (bei aktuellen Windows-Versionen meist schon vorhanden)

## Installation

- **Installer:** `Traumsymbole-Desktop-Setup-1.0.1.exe` starten. Die Installation erfolgt ohne Administratorrechte in den Benutzerordner; optional kann eine Desktopverknüpfung angelegt werden.
- **Portable Version:** `Traumsymbole-Portable-1.0.1-win-x64.zip` entpacken und `Traumsymbole.exe` aus dem entpackten Ordner starten.

## Entwickeln

Voraussetzung: .NET SDK 10.

```powershell
$dotnet = Join-Path $env:LOCALAPPDATA 'Microsoft\dotnet\dotnet.exe'
& $dotnet build
& $dotnet run
```

Unter `tools/` liegt ein kleines Node.js-Skript (`apply-lexikon-korrekturen.mjs`), das Korrekturen aus `traumsymbole-korrekturen.json` auf die Lexikondaten anwendet.

## Release erstellen

`build-release.ps1` erzeugt den eigenständigen Windows-Build, den Installer (Inno Setup 6) und
die portable ZIP-Datei. Die Ergebnisse liegen anschließend im Ordner `dist`.

## Lizenz

Dieses Projekt steht unter der [MIT-Lizenz](LICENSE).

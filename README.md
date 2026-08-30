# Traumsymbole Desktop

Offline-Windows-App für die Suche in 2.598 Traumsymbolen. Die Anwendung verwendet
WPF und WebView2; Oberfläche, Sternenhintergrund und Lexikondaten werden vollständig
lokal mitgeliefert.

## Tastenkürzel

- `Strg+F`: Suchfeld fokussieren
- `Alt+Links`: zurück zur Trefferliste
- `F5`: Oberfläche neu laden

## Entwickeln

```powershell
$dotnet = Join-Path $env:LOCALAPPDATA 'Microsoft\dotnet\dotnet.exe'
& $dotnet build
& $dotnet run
```

## Release erstellen

`build-release.ps1` erzeugt den eigenständigen Windows-Build, den Installer und
die portable ZIP-Datei. Die Ergebnisse liegen anschließend im Ordner `dist`.

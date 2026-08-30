$ErrorActionPreference = 'Stop'

$projectRoot = $PSScriptRoot
$dotnet = Join-Path $env:LOCALAPPDATA 'Microsoft\dotnet\dotnet.exe'
$iscc = Join-Path $env:LOCALAPPDATA 'Programs\Inno Setup 6\ISCC.exe'
$publishDirectory = Join-Path $projectRoot 'publish\win-x64'
$distributionDirectory = Join-Path $projectRoot 'dist'
$portableArchive = Join-Path $distributionDirectory 'Traumsymbole-Portable-1.0.1-win-x64.zip'

if (-not (Test-Path -LiteralPath $dotnet)) {
    throw "Das .NET-SDK wurde nicht gefunden: $dotnet"
}

if (-not (Test-Path -LiteralPath $iscc)) {
    throw "Inno Setup wurde nicht gefunden: $iscc"
}

& (Join-Path $projectRoot 'tools\create-icon.ps1')

& $dotnet publish `
    (Join-Path $projectRoot 'TraumsymboleDesktop.csproj') `
    -c Release `
    -r win-x64 `
    --self-contained true `
    -o $publishDirectory

if ($LASTEXITCODE -ne 0) {
    throw 'Der Windows-Build ist fehlgeschlagen.'
}

& $iscc (Join-Path $projectRoot 'installer.iss')

if ($LASTEXITCODE -ne 0) {
    throw 'Der Installer-Build ist fehlgeschlagen.'
}

Compress-Archive `
    -Path (Join-Path $publishDirectory '*') `
    -DestinationPath $portableArchive `
    -CompressionLevel Optimal `
    -Force

Write-Host "Release erstellt: $distributionDirectory"

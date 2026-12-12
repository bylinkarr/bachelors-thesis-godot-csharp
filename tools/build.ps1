param(
    [Parameter(Mandatory = $true)][string]$GodotPath,
    [ValidateSet('Debug', 'Release')][string]$Configuration = 'Debug'
)
$ErrorActionPreference = 'Stop'
$projectRoot = Split-Path $PSScriptRoot -Parent
$engineRoot = if (Test-Path $GodotPath -PathType Leaf) { Split-Path (Resolve-Path $GodotPath) -Parent } else { (Resolve-Path $GodotPath).Path }
foreach ($apiConfiguration in @('Debug', 'Release')) {
    $source = Join-Path $engineRoot "GodotSharp/Api/$apiConfiguration"
    if (!(Test-Path "$source/GodotSharp.dll")) { throw "Chýba Mono API: $source" }
    $destination = Join-Path $projectRoot ".mono/assemblies/$apiConfiguration"
    New-Item -ItemType Directory -Force $destination | Out-Null
    Copy-Item "$source/*.dll" $destination -Force
}
dotnet build "$projectRoot/BakalarskaPraca_Neupauer.csproj" --configuration $Configuration --nologo
if ($LASTEXITCODE -ne 0) { throw 'Zostavenie zlyhalo.' }

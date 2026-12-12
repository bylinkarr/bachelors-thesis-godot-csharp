$ErrorActionPreference = 'Stop'
$projectRoot = Split-Path $PSScriptRoot -Parent
$references = [System.Collections.Generic.HashSet[string]]::new()
$files = Get-ChildItem "$projectRoot/Scenes", "$projectRoot/Scripts", "$projectRoot/tests", "$projectRoot/fonts" -Recurse -File |
    Where-Object { $_.Extension -in @('.tscn', '.tres', '.cs') -and $_.FullName -notmatch '[\\/](bin|obj)[\\/]' }
$files += Get-Item "$projectRoot/project.godot", "$projectRoot/default_env.tres"
foreach ($file in $files) {
    foreach ($match in [regex]::Matches([IO.File]::ReadAllText($file.FullName), 'res://[^"\r\n]+')) {
        $relative = $match.Value.Substring(6)
        if ($relative.Contains('" +')) { continue }
        # Expressions generating scene names are checked by the engine smoke test.
        if ($relative -eq 'Scenes/game') { continue }
        [void]$references.Add($relative)
    }
}
foreach ($relative in $references) {
    if (!(Test-Path -LiteralPath (Join-Path $projectRoot $relative) -PathType Leaf)) {
        throw "Chýba zdroj: res://$relative"
    }
}
Write-Output "PASS: $($references.Count) odkazov na zdroje"

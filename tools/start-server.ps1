param(
    [string]$PostgrestPath = 'postgrest',
    [string]$ConfigPath = '',
    [ValidateRange(1, 65535)][int]$Port = 3000
)
$ErrorActionPreference = 'Stop'
if (!$ConfigPath) { $ConfigPath = Join-Path (Split-Path $PSScriptRoot -Parent) 'server/postgrest.conf' }
$config = (Resolve-Path -LiteralPath $ConfigPath).Path
$previousHost = $env:PGRST_SERVER_HOST
$previousPort = $env:PGRST_SERVER_PORT
$previousDbConfig = $env:PGRST_DB_CONFIG
try {
    $env:PGRST_SERVER_HOST = '127.0.0.1'
    $env:PGRST_SERVER_PORT = "$Port"
    $env:PGRST_DB_CONFIG = 'false'
    Write-Output "Lokálne API: http://127.0.0.1:$Port/ (ukončenie Ctrl+C)"
    & $PostgrestPath $config
    if ($LASTEXITCODE -ne 0) { throw 'PostgREST sa nepodarilo spustiť. Skontroluj konfiguráciu a spojenie s DB.' }
}
finally {
    $env:PGRST_SERVER_HOST = $previousHost
    $env:PGRST_SERVER_PORT = $previousPort
    $env:PGRST_DB_CONFIG = $previousDbConfig
}

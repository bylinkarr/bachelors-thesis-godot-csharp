param(
    [ValidatePattern('^[a-z][a-z0-9_]{0,40}$')][string]$DatabaseName = 'learning_quest',
    [string]$PgHost = '127.0.0.1',
    [int]$PgPort = 5432,
    [string]$PsqlPath = 'psql'
)
$ErrorActionPreference = 'Stop'
$projectRoot = Split-Path $PSScriptRoot -Parent
$connection = @('-h', $PgHost, '-p', "$PgPort", '-U', 'postgres', '-w', '-v', 'ON_ERROR_STOP=1')
$exists = & $PsqlPath @connection -d postgres -At -c "SELECT 1 FROM pg_database WHERE datname = '$DatabaseName'"
if ($LASTEXITCODE -ne 0) { throw 'Pripojenie k PostgreSQL zlyhalo. Nastav PGPASSWORD alebo pgpass.' }
if ($exists -eq '1') { throw "Databáza $DatabaseName už existuje. Nebola zmenená; vyber iný názov alebo použi existujúcu konfiguráciu servera." }
& $PsqlPath @connection -d postgres -c "CREATE DATABASE $DatabaseName"
if ($LASTEXITCODE -ne 0) { throw 'Vytvorenie databázy zlyhalo.' }
& $PsqlPath @connection -d $DatabaseName --single-transaction `
    -f "$projectRoot/database/schema.sql" `
    -f "$projectRoot/database/sample-data.sql" `
    -f "$projectRoot/database/api-role.sql"
if ($LASTEXITCODE -ne 0) { throw 'Import databázy zlyhal.' }
Write-Output "Databáza $DatabaseName je pripravená. Testovací účet: student / student."

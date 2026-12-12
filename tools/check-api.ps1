param(
    [string]$ApiUrl = 'http://127.0.0.1:3001/',
    [switch]$SampleDatabase
)
$ErrorActionPreference = 'Stop'
if (!$SampleDatabase) { throw 'Tento test zapisuje odpovede účtu student. Použi oddelenú DB so sample-data.sql a prepínač -SampleDatabase.' }
$uri = [Uri]$ApiUrl
if (!$uri.IsLoopback -or $uri.Scheme -notin @('http', 'https')) { throw 'Test vyžaduje lokálne API.' }
$baseUrl = $ApiUrl.TrimEnd('/')
$checks = 0
function Check([bool]$Condition, [string]$Message) {
    if (!$Condition) { throw $Message }
    $script:checks++
}
function GetRows([string]$Path) {
    $result = Invoke-RestMethod "$baseUrl/$Path"
    foreach ($row in $result) { $row }
}
$player = @(GetRows 'rpc/getPlayer?param1=student&param2=student')
Check ($player.Count -eq 1 -and $player[0].username -eq 'student') 'Prihlásenie študenta'
$invalid = @(GetRows 'rpc/getPlayer?param1=student&param2=invalid')
Check ($invalid.Count -eq 0) 'Odmietnutie nesprávneho hesla'
$tests = @(GetRows 'rpc/getTestOfUser?param=student')
Check ($tests.Count -eq 1) 'Priradený test'
$testId = $tests[0].id
$materials = @(GetRows "rpc/getMaterialsTest?param=$testId")
Check ($materials.Count -eq 3) 'Učebné materiály'
for ($game = 1; $game -le 3; $game++) {
    $answers = @(GetRows "rpc/getQuestionsAndAnswers?param1=$testId&param2=$game")
    $questions = @($answers | Group-Object id_otazka)
    Check ($questions.Count -eq 3) "Otázky hry $game"
    foreach ($question in $questions) {
        Check ($question.Count -eq 3) 'Možnosti otázky'
        $body = @{
            id_test = $testId
            id_otazka = [int]$question.Name
            id_user = 'student'
            spravnost = 1
            datum_odpovede = [DateTime]::UtcNow.ToString('o')
        } | ConvertTo-Json
        Invoke-RestMethod "$baseUrl/zodpovedana_otazka" -Method Post -ContentType 'application/json' -Body $body | Out-Null
    }
    $scores = @(GetRows "rpc/get_game_scores?param1=student&param2=$testId")
    $score = $scores | Where-Object hra -eq $game
    Check ($score.aktualny_pocet -eq 3 -and $score.celkovy_pocet -eq 3) 'Body uložené v DB'
}
Write-Output "PASS: $checks kontrol lokálneho API a DB"

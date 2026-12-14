param([string]$Server = 'http://127.0.0.1:5266', [string]$Client = 'http://localhost:8001')
$ErrorActionPreference = 'Stop'
$checks = 0
function Assert-Check([bool]$Value, [string]$Message) {
    if (-not $Value) { throw $Message }
    $script:checks++
}
$base = $Server + '/api/slag-forecast'
$history = Invoke-RestMethod ($base + '/history?furnaceId=1&count=5')
Assert-Check ($history.releases.Count -eq 5 -and $history.totalCount -gt 5) 'History pagination failed.'
Assert-Check ($null -ne $history.releases[0].prediction) 'Prediction is missing.'
$input = Invoke-RestMethod ($Server + '/api/slag-predictions/input?furnaceId=1&dateBeg=' + $history.releases[0].dateBeg)
Assert-Check ($input.PSObject.Properties.Name -notcontains 'lab_CaO_1') 'Current target leaked into model input.'
Assert-Check ($input.CaO_1 -lt 1000) 'Original v3 inputs do not reproduce the legacy material ordering.'
$noModel = Invoke-RestMethod ($base + '/history?furnaceId=2&count=2')
Assert-Check ($null -eq $noModel.modelVersion -and $null -eq $noModel.releases[0].prediction) 'Wrong furnace model was used.'
$noInputs = Invoke-RestMethod ($base + '/history?furnaceId=4&count=2')
Assert-Check (-not $noInputs.releases[0].inputsReady -and $null -eq $noInputs.releases[0].prediction) 'Incomplete inputs generated a forecast.'
$empty = Invoke-RestMethod ($base + '/history?furnaceId=1&from=1900-01-01&to=1900-01-02')
Assert-Check ($empty.totalCount -eq 0 -and $empty.releases.Count -eq 0) 'Empty period failed.'
$invalid = Invoke-WebRequest ($base + '/history?count=0') -SkipHttpErrorCheck
Assert-Check ($invalid.StatusCode -eq 400) 'Invalid pagination was accepted.'
$jobs = Invoke-RestMethod ($base + '/rebuilds')
$job = $jobs | Where-Object status -eq 'completed' | Select-Object -First 1
Assert-Check ($null -ne $job -and $null -ne $job.report) 'Completed job with acceptance report is missing.'
Assert-Check (-not $job.activated -and -not $job.report.prospective) 'Retrospective candidate was activated.'
$eventsUrl = $base + '/rebuilds/' + $job.id + '/events'
$sse = (Invoke-WebRequest $eventsUrl -Headers @{ 'Last-Event-ID' = '3' }).Content
$ids = @([regex]::Matches($sse, '(?m)^id: (\d+)') | ForEach-Object { [int]$_.Groups[1].Value })
Assert-Check (($ids -join ',') -eq ((4..$job.events.Count) -join ',')) 'SSE replay has missing/duplicate event IDs.'
Assert-Check ($sse.Contains('event: done')) 'SSE completion event is missing.'
$proxy = (Invoke-WebRequest ($Client + '/api/slag-forecast/rebuilds/' + $job.id + '/events?after=3')).Content
Assert-Check ($proxy.Contains('event: done') -and $proxy.Contains('id: 4')) 'React proxy does not pass SSE.'
[pscustomobject]@{ checks = $checks; jobId = $job.id; status = 'passed'; sseReplayIds = $ids;
    activeVersion = $history.modelVersion; validationRows = $job.report.validationRows } | ConvertTo-Json

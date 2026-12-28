[CmdletBinding()]
param(
    [string]$BaselineRef = 'fa1296eeef',
    [Parameter(Mandatory = $true)][uri]$BaselineUrl,
    [Parameter(Mandatory = $true)][uri]$CandidateUrl,
    [Parameter(Mandatory = $true)][string]$BaselineCookie,
    [Parameter(Mandatory = $true)][string]$CandidateCookie,
    [int]$Requests = 10000,
    [int]$Repetitions = 5,
    [int]$WarmupRequests = 100,
    [double]$MaxSlowdown = 1.5,
    [string]$Path = '/ho-so',
    [Parameter(Mandatory = $true)][string]$FixtureMarker
)

$ErrorActionPreference = 'Stop'

if ($Requests -lt 1 -or $Repetitions -lt 5 -or $WarmupRequests -lt 0 -or $MaxSlowdown -le 0) {
    throw 'Requests phải dương, Repetitions phải ít nhất 5, WarmupRequests không âm và MaxSlowdown phải dương.'
}

function Assert-Loopback([uri]$Uri, [string]$Name) {
    if ($Uri.Scheme -ne 'https') { throw "$Name phải dùng HTTPS: $Uri" }
    if ($Uri.Host -notin @('127.0.0.1', 'localhost', '::1')) { throw "$Name phải trỏ loopback: $Uri" }
}

Assert-Loopback $BaselineUrl 'BaselineUrl'
Assert-Loopback $CandidateUrl 'CandidateUrl'

function New-LocalClient([string]$Cookie) {
    $handler = [System.Net.Http.HttpClientHandler]::new()
    $handler.AllowAutoRedirect = $false
    $handler.ServerCertificateCustomValidationCallback = [System.Net.Http.HttpClientHandler]::DangerousAcceptAnyServerCertificateValidator
    $client = [System.Net.Http.HttpClient]::new($handler)
    $client.Timeout = [TimeSpan]::FromMinutes(10)
    $client.DefaultRequestHeaders.TryAddWithoutValidation('Cookie', $Cookie) | Out-Null
    $client.DefaultRequestHeaders.TryAddWithoutValidation('Accept', 'text/html') | Out-Null
    return $client
}

function Invoke-Measurement([uri]$BaseUri, [string]$Cookie, [string]$Name) {
    $client = New-LocalClient $Cookie
    try {
        $warmupUri = [uri]::new($BaseUri, $Path)
        for ($i = 0; $i -lt $WarmupRequests; $i++) {
            $response = $client.GetAsync($warmupUri).GetAwaiter().GetResult()
            $body = $response.Content.ReadAsByteArrayAsync().GetAwaiter().GetResult()
            if (-not $response.IsSuccessStatusCode -or $body.Length -eq 0) {
                throw "$Name warm-up thất bại ở request $($i + 1): HTTP $([int]$response.StatusCode)."
            }
            $response.Dispose()
        }

        $runs = [System.Collections.Generic.List[double]]::new()
        for ($rep = 0; $rep -lt $Repetitions; $rep++) {
            $watch = [Diagnostics.Stopwatch]::StartNew()
            for ($i = 0; $i -lt $Requests; $i++) {
                $response = $client.GetAsync($warmupUri).GetAwaiter().GetResult()
                $body = $response.Content.ReadAsByteArrayAsync().GetAwaiter().GetResult()
                if (-not $response.IsSuccessStatusCode -or $body.Length -eq 0) {
                    throw "$Name thất bại ở lượt $($rep + 1), request $($i + 1): HTTP $([int]$response.StatusCode)."
                }
                if ($FixtureMarker) {
                    $text = [Net.WebUtility]::HtmlDecode([Text.Encoding]::UTF8.GetString($body))
                    if ($text.IndexOf($FixtureMarker, [StringComparison]::Ordinal) -lt 0) {
                        throw "$Name không chứa fixture marker '$FixtureMarker'."
                    }
                }
                $response.Dispose()
            }
            $watch.Stop()
            $runs.Add($watch.Elapsed.TotalMilliseconds)
            Write-Host ("{0}: lượt {1}/{2}: {3:N0} ms ({4:N2} ms/request)" -f $Name, ($rep + 1), $Repetitions, $watch.Elapsed.TotalMilliseconds, ($watch.Elapsed.TotalMilliseconds / $Requests))
        }
        return [pscustomobject]@{
            runsMs = @($runs)
            medianMs = @($runs | Sort-Object)[[int][Math]::Floor($runs.Count / 2)]
        }
    }
    finally { $client.Dispose() }
}

$baseline = Invoke-Measurement $BaselineUrl $BaselineCookie 'baseline'
$candidate = Invoke-Measurement $CandidateUrl $CandidateCookie 'candidate'
$baselineMedian = $baseline.medianMs
$candidateMedian = $candidate.medianMs
$ratio = $candidateMedian / $baselineMedian
$result = [ordered]@{
    baselineRef = $BaselineRef
    path = $Path
    requestsPerRepetition = $Requests
    repetitions = $Repetitions
    warmupRequests = $WarmupRequests
    maxSlowdown = $MaxSlowdown
    baselineUrl = $BaselineUrl.AbsoluteUri
    candidateUrl = $CandidateUrl.AbsoluteUri
    machine = [Environment]::MachineName
    os = [Environment]::OSVersion.VersionString
    powershell = $PSVersionTable.PSVersion.ToString()
    dotnet = [Environment]::Version.ToString()
    fixtureMarker = $FixtureMarker
    baselineRunsMs = @($baseline.runsMs)
    candidateRunsMs = @($candidate.runsMs)
    baselineMedianMs = [Math]::Round($baselineMedian, 3)
    candidateMedianMs = [Math]::Round($candidateMedian, 3)
    slowdown = [Math]::Round($ratio, 4)
    passed = $ratio -le $MaxSlowdown
}

$result | ConvertTo-Json -Depth 4
if (-not $result.passed) {
    throw ("Median candidate vượt giới hạn: {0:N4}x > {1:N2}x." -f $ratio, $MaxSlowdown)
}

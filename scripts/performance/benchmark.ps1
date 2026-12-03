param(
    [string]$BaseUrl = "http://localhost:8080"
)

$ErrorActionPreference = "Stop"

$credential = Get-Credential `
    -UserName "planner" `
    -Message "BlindSpot benchmark credentials"

if ($null -eq $credential) {
    throw "Credentials are required."
}

$login = Invoke-RestMethod `
    -Uri "$BaseUrl/api/auth/login" `
    -Method Post `
    -ContentType "application/json" `
    -Body (@{
        username = $credential.UserName
        password = $credential.GetNetworkCredential().Password
    } | ConvertTo-Json)

$headers = @{
    Authorization = "Bearer $($login.accessToken)"
}

$results = New-Object System.Collections.Generic.List[object]

function Measure-Request {

    param(
        [string]$Name,
        [string]$Path,
        [string]$Method = "Get",
        $Body = $null,
        [int]$Iterations = 5,
        [string]$Zone = ""
    )

    for ($i = 1; $i -le $Iterations; $i++) {

        $watch = [Diagnostics.Stopwatch]::StartNew()

        try {

            if ($Method -eq "Post") {

                $response = Invoke-RestMethod `
                    -Uri "$BaseUrl$Path" `
                    -Method Post `
                    -Headers $headers `
                    -ContentType "application/json" `
                    -Body ($Body | ConvertTo-Json -Depth 20) `
                    -TimeoutSec 180
            }
            else {

                $response = Invoke-RestMethod `
                    -Uri "$BaseUrl$Path" `
                    -Headers $headers `
                    -TimeoutSec 180
            }

            $watch.Stop()

            $results.Add([PSCustomObject]@{
                Operation = $Name
                Zone = $Zone
                Iteration = $i
                Milliseconds = [math]::Round(
                    $watch.Elapsed.TotalMilliseconds, 2)
                Success = $true
            })

            Write-Host "$Name - $($watch.ElapsedMilliseconds) ms" `
                -ForegroundColor Green
        }
        catch {

            $watch.Stop()

            $results.Add([PSCustomObject]@{
                Operation = $Name
                Zone = $Zone
                Iteration = $i
                Milliseconds = $watch.ElapsedMilliseconds
                Success = $false
            })

            Write-Host "$Name FAILED: $($_.Exception.Message)" `
                -ForegroundColor Red
        }
    }
}

Measure-Request -Name "GetZones" -Path "/api/zones"

Measure-Request -Name "GetProfiles" -Path "/api/profiles"

Measure-Request -Name "GetScenarios" -Path "/api/scenarios"

$zones = Invoke-RestMethod `
    "$BaseUrl/api/zones" -Headers $headers

$profiles = Invoke-RestMethod `
    "$BaseUrl/api/profiles" -Headers $headers

$profileIds = @($profiles | ForEach-Object { $_.id })

foreach ($zone in $zones) {

    Write-Host "`nZONE: $($zone.name)" -ForegroundColor Cyan

    Measure-Request `
        -Name "GetNetwork" `
        -Path "/api/zones/$($zone.id)/network" `
        -Zone $zone.name

    $network = Invoke-RestMethod `
        "$BaseUrl/api/zones/$($zone.id)/network" `
        -Headers $headers

    if ($network.segments.Count -lt 2 -or
        $network.destinations.Count -eq 0) {
        continue
    }

    $originIds = @(
        $network.nodes |
        Select-Object -First 5 |
        ForEach-Object { $_.id }
    )

    $segments = @(
        $network.segments |
        Select-Object -First 2
    )

    $start = (Get-Date).ToString("yyyy-MM-dd")

    $end = (Get-Date).AddDays(7).ToString("yyyy-MM-dd")

    $scenario = Invoke-RestMethod `
        -Uri "$BaseUrl/api/scenarios" `
        -Method Post `
        -Headers $headers `
        -ContentType "application/json" `
        -Body (@{
            zoneId = $zone.id
            name = "Performance benchmark " + (Get-Date -Format "HHmmss")
            startDate = $start
            endDate = $end
            interventions = @(
                @{
                    name = "Benchmark A"
                    type = "SidewalkRepair"
                    startDate = $start
                    durationDays = 2
                    blockedSegmentIds = @($segments[0].id)
                },
                @{
                    name = "Benchmark B"
                    type = "SidewalkRepair"
                    startDate = $start
                    durationDays = 2
                    blockedSegmentIds = @($segments[1].id)
                }
            )
        } | ConvertTo-Json -Depth 20)

    $mode = "Exploratory"

    if ($zone.name -like "*Demo*") {
        $mode = "Verified"
    }

    $request = @{
        profileIds = $profileIds
        originNodeIds = $originIds
        analysisMode = $mode
    }

    Measure-Request `
        -Name "Simulation" `
        -Path "/api/scenarios/$($scenario.id)/simulate" `
        -Method Post `
        -Body $request `
        -Iterations 5 `
        -Zone $zone.name

    $optimizationRequest = @{
        profileIds = $profileIds
        originNodeIds = $originIds
        analysisMode = $mode
        timeLimitSeconds = 15
    }

    Measure-Request `
        -Name "Optimization" `
        -Path "/api/scenarios/$($scenario.id)/optimize" `
        -Method Post `
        -Body $optimizationRequest `
        -Iterations 3 `
        -Zone $zone.name
}

$output = Join-Path $PSScriptRoot "../../docs/quality/performance-results.csv"

$results | Export-Csv `
    -Path $output `
    -NoTypeInformation `
    -Encoding UTF8

Write-Host "`nPERFORMANCE RESULTS" -ForegroundColor Cyan

$results |
    Group-Object Operation, Zone |
    ForEach-Object {

        $successful = @(
            $_.Group | Where-Object Success
        )

        $stats = $successful |
            Measure-Object Milliseconds -Average -Minimum -Maximum

        [PSCustomObject]@{
            Operation = $_.Name
            Requests = $_.Count
            Successful = $successful.Count
            AverageMs = [math]::Round([double]$stats.Average, 2)
            MinMs = $stats.Minimum
            MaxMs = $stats.Maximum
        }
    } | Format-Table -AutoSize

Write-Host "`nResults saved to: $output" -ForegroundColor Green


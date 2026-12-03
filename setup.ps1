$ErrorActionPreference = "Stop"

Set-Location $PSScriptRoot

Write-Host ""
Write-Host "======================================" -ForegroundColor Cyan
Write-Host "          BLINDSPOT SETUP" -ForegroundColor Cyan
Write-Host "======================================" -ForegroundColor Cyan

Write-Host "`nChecking Docker..." -ForegroundColor Cyan

docker info --format '{{.ServerVersion}}'

if ($LASTEXITCODE -ne 0) {
    throw "Docker Desktop must be running."
}

Write-Host "`nChecking Docker Compose..." -ForegroundColor Cyan

docker compose version

if ($LASTEXITCODE -ne 0) {
    throw "Docker Compose is required."
}

Write-Host "`nGenerating environment..." -ForegroundColor Cyan

if (-not (Test-Path ".env")) {

    docker run --rm `
        --mount "type=bind,source=$($PWD.Path),target=/workspace" `
        -w /workspace `
        mcr.microsoft.com/dotnet/sdk:10.0 `
        dotnet run --project tools/BlindSpot.Setup/BlindSpot.Setup.csproj

    if ($LASTEXITCODE -ne 0) {
        throw "Credential generation failed."
    }
}
else {
    Write-Host "Existing environment preserved." -ForegroundColor Green
}

docker compose `
    -f docker-compose.yml `
    -f docker-compose.app.yml `
    config --quiet

if ($LASTEXITCODE -ne 0) {
    throw "Invalid Docker Compose configuration."
}

Write-Host "`nBuilding and starting BlindSpot..." -ForegroundColor Cyan

docker compose `
    -f docker-compose.yml `
    -f docker-compose.app.yml `
    up -d --build

if ($LASTEXITCODE -ne 0) {
    throw "Docker deployment failed."
}

$healthy = $false

for ($attempt = 1; $attempt -le 60; $attempt++) {

    try {
        $response = Invoke-WebRequest `
            -Uri "http://localhost:8080/health" `
            -UseBasicParsing `
            -TimeoutSec 5

        if ($response.StatusCode -eq 200) {
            $healthy = $true
            break
        }
    }
    catch {
        Start-Sleep -Seconds 3
    }
}

if (-not $healthy) {
    throw "BlindSpot did not become healthy. Check Docker logs."
}

Write-Host ""
Write-Host "BLINDSPOT IS READY" -ForegroundColor Green
Write-Host "http://localhost:8080" -ForegroundColor Green

Start-Process "http://localhost:8080"

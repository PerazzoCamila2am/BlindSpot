Set-Location $PSScriptRoot

docker compose `
    -f docker-compose.yml `
    -f docker-compose.app.yml `
    stop

Write-Host "BlindSpot stopped. Database preserved." -ForegroundColor Green

$ErrorActionPreference = "Stop"

$root = Resolve-Path "$PSScriptRoot/../.."

$output = Join-Path $root "data/geospatial/rosario-centro.json"

$query = @"
[out:json][timeout:120];
(
  way["highway"](-32.9490,-60.6430,-32.9460,-60.6380);
  node["highway"="crossing"](-32.9490,-60.6430,-32.9460,-60.6380);
  node["kerb"](-32.9490,-60.6430,-32.9460,-60.6380);
  nwr["amenity"~"^(hospital|clinic|pharmacy|school|doctors|townhall|university|bank)$"](-32.9490,-60.6430,-32.9460,-60.6380);
);
out body center;
>;
out skel qt;
"@

Write-Host "Descargando datos de Rosario..." -ForegroundColor Cyan

curl.exe --fail --silent --show-error `
    --max-time 180 `
    --user-agent "BlindSpot-AcademicProject/1.0" `
    --header "Accept: application/json" `
    --data-urlencode "data=$query" `
    "https://overpass.kumi.systems/api/interpreter" `
    --output "$output"

if ($LASTEXITCODE -ne 0) {
    throw "Error durante la descarga."
}

$data = Get-Content $output -Raw | ConvertFrom-Json

if (-not $data.elements) {
    throw "La respuesta no contiene datos geograficos."
}

Write-Host "DESCARGA COMPLETADA" -ForegroundColor Green
Write-Host "Elementos: $($data.elements.Count)"

$data.elements |
    Group-Object type |
    Select-Object Name, Count |
    Format-Table -AutoSize

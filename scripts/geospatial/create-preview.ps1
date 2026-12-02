$ErrorActionPreference = "Stop"

$root = Resolve-Path "$PSScriptRoot/../.."

[xml]$osm = Get-Content `
    "$root/data/geospatial/rosario-centro.osm" `
    -Raw -Encoding UTF8

$nodes = @{}

foreach ($node in $osm.osm.node) {
    $nodes[[string]$node.id] = $node
}

$features = @()

foreach ($way in $osm.osm.way) {

    $tags = @{}

    foreach ($tag in $way.tag) {
        if ($tag.k) {
            $tags[$tag.k] = [string]$tag.v
        }
    }

    if (-not $tags.ContainsKey("highway")) {
        continue
    }

    $coordinates = @()

    foreach ($reference in $way.nd) {

        $node = $nodes[[string]$reference.ref]

        if ($null -ne $node) {
            $coordinates += ,@(
                [double]::Parse(
                    $node.lon,
                    [Globalization.CultureInfo]::InvariantCulture
                ),
                [double]::Parse(
                    $node.lat,
                    [Globalization.CultureInfo]::InvariantCulture
                )
            )
        }
    }

    if ($coordinates.Count -lt 2) {
        continue
    }

    $features += @{
        type = "Feature"
        properties = @{
            osmId = [string]$way.id
            name = $tags["name"]
            highway = $tags["highway"]
            sidewalk = $tags["sidewalk"]
            footway = $tags["footway"]
            surface = $tags["surface"]
        }
        geometry = @{
            type = "LineString"
            coordinates = $coordinates
        }
    }
}

$geojson = @{
    type = "FeatureCollection"
    features = $features
}

$output = "$root/data/geospatial/rosario-preview.geojson"

$json = $geojson | ConvertTo-Json -Depth 20

[System.IO.File]::WriteAllText(
    $output,
    $json,
    [System.Text.UTF8Encoding]::new($false)
)

Write-Host "GeoJSON generado correctamente" -ForegroundColor Green
Write-Host "Conexiones: $($features.Count)"
Write-Host "Archivo: $output"

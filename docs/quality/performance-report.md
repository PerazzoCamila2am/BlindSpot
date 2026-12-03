# BlindSpot - Performance Evaluation

## Objective

Evaluate the response times of the main application operations
under a controlled local workload.

## Environment

- Docker Compose deployment
- ASP.NET Core / .NET 10
- PostgreSQL 17
- React frontend served by NGINX
- Google OR-Tools CP-SAT
- Local Windows development workstation

## Methodology

Sequential HTTP requests through the deployed application.
Three mobility profiles and up to five origin nodes.
Seven-day scenario with two urban interventions.

The synthetic network uses Verified analysis.
The OpenStreetMap V2 network uses Exploratory analysis.

## Results

| Operation | Average (ms) | Maximum (ms) | Target (ms) |
|---|---:|---:|---:|
| Get zones | 7.69 | 13.28 | 500 |
| Get profiles | 8.60 | 24.72 | 500 |
| Get scenarios | 28.44 | 120.56 | 500 |
| Demo network | 7.66 | 9.72 | 1000 |
| OSM V1 network | 13.10 | 21.21 | 1000 |
| OSM V2 network | 15.37 | 16.45 | 1000 |
| Demo simulation | 35.86 | 74.98 | 2000 |
| OSM V2 simulation | 192.79 | 212.58 | 5000 |
| Demo optimization | 115.94 | 233.34 | 5000 |
| OSM V2 optimization | 483.76 | 518.24 | 20000 |

## Summary

- Measured requests: 46
- Successful requests: 46
- Failed requests: 0
- Observed success rate: 100%
- All defined performance targets were satisfied.

## Limitations

This benchmark measures a small sequential workload.
It does not establish production scalability, concurrent
user capacity or performance across an entire city.

The legacy OSM V1 network was excluded from simulation
and optimization by the benchmark eligibility conditions.

Exploratory analysis does not certify physical accessibility.

## Conclusion

BlindSpot satisfies the initial performance acceptance
criteria for the evaluated MVP workload.

Further testing is required for larger networks,
longer scenarios and concurrent institutional users.

## Evidence

Raw measurements: performance-results.csv
Benchmark script: ../../scripts/performance/benchmark.ps1

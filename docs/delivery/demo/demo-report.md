# BlindSpot - Final Demonstration

## Objective

Demonstrate the preventive optimization of urban
interventions using Google OR-Tools CP-SAT.

## Environment

- Docker Compose.
- ASP.NET Core Web API.
- PostgreSQL.
- Rosario Centro - Demo.
- Verified analysis mode.

## Scenario

- Four pedestrian nodes.
- Five pedestrian segments.
- Three destinations.
- Three mobility profiles.
- Two interventions.
- Seven-day planning horizon.
- Two days per intervention.

## Original results

| Mobility profile | ARI during simultaneous closures |
|---|---:|
| Standard pedestrian | 33.33% |
| Reduced mobility | 11.11% |
| Wheelchair | 11.11% |

## Optimization results

| Metric | Value |
|---|---:|
| Original weighted cost | 100 |
| Optimized weighted cost | 88 |
| Improvement | 12% |
| Feasible solution | True |
| Optimal solution | True |

## Original and optimized schedule

| Intervention | Original start | Optimized start | Duration |
|---|---|---|---|
| Sidewalk repair | 2026-12-04 | 2026-12-08 | 2 days |
| Infrastructure maintenance | 2026-12-04 | 2026-12-05 | 2 days |

## Conclusions

BlindSpot reduced the accumulated weighted accessibility
impact by modifying intervention start dates.

All interventions were preserved.

Intervention durations were preserved.

The solver confirmed optimality for the modeled scenario.

## Evidence

- scenario.json
- simulation-result.json
- optimization-result.json

## Limitations

This demonstration uses a controlled synthetic pedestrian
network.

The 12% improvement applies to the modeled weighted objective
and does not represent a percentage of citizens affected.

Results cannot be extrapolated directly to an entire city.

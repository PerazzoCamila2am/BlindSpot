# BlindSpot — Accessibility Retention Index (ARI)

## Definition

ARI measures the proportion of initially reachable
origin-destination pairs that remain reachable during
urban interventions.

ARI = Retained reachable pairs / Baseline reachable pairs * 100

## Interpretation

- 100: no baseline connectivity loss.
- 0: complete loss of baseline connectivity.
- Null: no reachable pairs in the baseline.

## Dimensions

The indicator is calculated independently for:

- Each mobility profile.
- Each simulation date.
- All selected destinations.
- Essential destinations only.

## Complementary metrics

- Lost origin-destination pairs.
- Additional travel distance.
- Blocked pedestrian segments.
- Accessibility recovery over time.

## Limitations

ARI is a project-specific connectivity metric.

It does not measure the percentage of accessible citizens,
legal compliance, individual safety or pedestrian demand.

Unknown and unverified connections are excluded from
confirmed accessible routes.

Pairs whose origin is the destination node are excluded
to avoid artificially inflating the indicator.

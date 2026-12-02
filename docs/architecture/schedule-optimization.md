# BlindSpot - Schedule Optimization

## Technology

Google OR-Tools CP-SAT.

## Decision variables

Start dates of urban interventions.

## Hard constraints

- All original interventions are preserved.
- Intervention durations remain unchanged.
- Affected segments remain unchanged.
- Interventions must remain within the scenario horizon.
- The weighted accessibility cost cannot exceed the original cost.

## Objective function

Minimize accumulated lost origin-destination pair-days.

Weighted cost = General lost pair-days + 2 * Essential lost pair-days.

Essential destinations therefore receive triple weight.

## Method

1. Enumerate combinations of active interventions.
2. Evaluate their accessibility impact using Dijkstra.
3. Build a daily combination cost table.
4. Construct the CP-SAT scheduling model.
5. Minimize total weighted cost.
6. Verify the proposed schedule using the simulation engine.
7. Return the original and optimized simulations.

## Solution status

Optimal: the solver proves optimality for the specified model.

Feasible: a valid solution exists without proven optimality.

Other statuses must not be presented as valid recommendations.

## Limitations

- Maximum of eight interventions per optimization.
- Maximum horizon of 90 days.
- Maximum of 50 selected origin nodes.
- Experimental mobility thresholds.
- No workforce availability constraints.
- No intervention-specific scheduling windows.
- No automatic modification of original scenarios.

## Human oversight

The proposed schedule is a decision-support recommendation.

Municipal professionals remain responsible for final approval.

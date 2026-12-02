using Google.OrTools.Sat;

namespace BlindSpot.Infrastructure.Optimization;

public sealed class OrToolsProofOfConcept
{
    public OptimizationProofResult Solve(int horizon = 7)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(horizon);

        const int durationA = 3;
        const int durationB = 2;

        var model = new CpModel();

        IntVar startA =
            model.NewIntVar(0, horizon, "start_a");

        IntVar endA =
            model.NewIntVar(0, horizon, "end_a");

        IntVar startB =
            model.NewIntVar(0, horizon, "start_b");

        IntVar endB =
            model.NewIntVar(0, horizon, "end_b");

        IntervalVar workA = model.NewIntervalVar(
            startA,
            durationA,
            endA,
            "work_a");

        IntervalVar workB = model.NewIntervalVar(
            startB,
            durationB,
            endB,
            "work_b");

        model.AddNoOverlap(
            new[] { workA, workB });

        IntVar makespan =
            model.NewIntVar(0, horizon, "makespan");

        model.AddMaxEquality(
            makespan,
            new[] { endA, endB });

        model.Minimize(makespan);

        var solver = new CpSolver();

        solver.StringParameters =
            "max_time_in_seconds:10 num_search_workers:1";

        CpSolverStatus status = solver.Solve(model);

        bool isFeasible =
            status == CpSolverStatus.Optimal ||
            status == CpSolverStatus.Feasible;

        if (!isFeasible)
        {
            return new OptimizationProofResult(
                false,
                status.ToString(),
                0,
                0,
                0,
                0);
        }

        return new OptimizationProofResult(
            true,
            status.ToString(),
            solver.Value(startA),
            solver.Value(endA),
            solver.Value(startB),
            solver.Value(endB));
    }
}

public sealed record OptimizationProofResult(
    bool IsFeasible,
    string Status,
    long StartA,
    long EndA,
    long StartB,
    long EndB);

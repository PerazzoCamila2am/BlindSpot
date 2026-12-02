using BlindSpot.Application.Abstractions.Optimization;
using Google.OrTools.Sat;

namespace BlindSpot.Infrastructure.Optimization;

public sealed class CpSatScheduleOptimizer : IScheduleOptimizer
{
    public ScheduleOptimizationSolution Optimize(
        ScheduleOptimizationProblem problem,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(problem);

        cancellationToken.ThrowIfCancellationRequested();

        if (problem.HorizonDays is < 1 or > 90)
        {
            throw new ArgumentOutOfRangeException(
                nameof(problem));
        }

        var count = problem.Works.Count;

        if (count is < 1 or > 8)
        {
            throw new ArgumentException(
                "Optimization supports between 1 and 8 works.");
        }

        if (problem.CombinationCosts.Count != (1 << count))
        {
            throw new ArgumentException(
                "Invalid combination cost table.");
        }

        if (problem.CombinationCosts.Any(cost => cost < 0))
        {
            throw new ArgumentException(
                "Combination costs cannot be negative.");
        }

        if (problem.TimeLimitSeconds is < 1 or > 30)
        {
            throw new ArgumentOutOfRangeException(
                nameof(problem));
        }

        if (problem.Works.Select(work => work.InterventionId)
            .Distinct().Count() != count)
        {
            throw new ArgumentException(
                "Intervention identifiers must be unique.");
        }

        var model = new CpModel();

        var starts = new IntVar[count];
        var ends = new IntVar[count];

        for (int index = 0; index < count; index++)
        {
            var work = problem.Works[index];

            if (work.DurationDays < 1 ||
                work.DurationDays > problem.HorizonDays ||
                work.OriginalStartOffset < 0 ||
                work.OriginalStartOffset >
                    problem.HorizonDays - work.DurationDays)
            {
                throw new ArgumentException(
                    "Invalid work dates or duration.");
            }

            starts[index] = model.NewIntVar(
                0,
                problem.HorizonDays - work.DurationDays,
                $"start_{index}");

            ends[index] = model.NewIntVar(
                work.DurationDays,
                problem.HorizonDays,
                $"end_{index}");

            model.Add(
                ends[index] ==
                starts[index] + work.DurationDays);

            model.AddHint(
                starts[index],
                work.OriginalStartOffset);
        }

        var dailyCosts = new List<IntVar>();

        var costs = problem.CombinationCosts
            .Select(value => (long)value)
            .ToArray();

        var maximumCost = costs.Max();

        for (int day = 0; day < problem.HorizonDays; day++)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var active = new BoolVar[count];

            for (int index = 0; index < count; index++)
            {
                var hasStarted = model.NewBoolVar(
                    $"started_{index}_{day}");

                var hasNotEnded = model.NewBoolVar(
                    $"not_ended_{index}_{day}");

                active[index] = model.NewBoolVar(
                    $"active_{index}_{day}");

                model.Add(starts[index] <= day)
                    .OnlyEnforceIf(hasStarted);

                model.Add(starts[index] > day)
                    .OnlyEnforceIf(hasStarted.Not());

                model.Add(ends[index] > day)
                    .OnlyEnforceIf(hasNotEnded);

                model.Add(ends[index] <= day)
                    .OnlyEnforceIf(hasNotEnded.Not());

                model.AddBoolAnd(
                    new ILiteral[]
                    {
                        hasStarted,
                        hasNotEnded
                    })
                    .OnlyEnforceIf(active[index]);

                model.AddBoolOr(
                    new ILiteral[]
                    {
                        hasStarted.Not(),
                        hasNotEnded.Not()
                    })
                    .OnlyEnforceIf(active[index].Not());
            }

            var mask = model.NewIntVar(
                0,
                (1 << count) - 1,
                $"combination_{day}");

            var coefficients = Enumerable.Range(0, count)
                .Select(index => 1L << index)
                .ToArray();

            model.Add(
                mask == LinearExpr.WeightedSum(
                    active.Select(value => (IntVar)value),
                    coefficients));

            var dailyCost = model.NewIntVar(
                0,
                maximumCost,
                $"cost_{day}");

            model.AddElement(mask, costs, dailyCost);

            dailyCosts.Add(dailyCost);
        }

        var totalCost = LinearExpr.Sum(dailyCosts);

        long originalCost = 0;

        for (int day = 0; day < problem.HorizonDays; day++)
        {
            int mask = 0;

            for (int index = 0; index < count; index++)
            {
                var work = problem.Works[index];

                if (day >= work.OriginalStartOffset &&
                    day < work.OriginalStartOffset +
                          work.DurationDays)
                {
                    mask |= 1 << index;
                }
            }

            originalCost += problem.CombinationCosts[mask];
        }

        model.Add(totalCost <= originalCost);

        model.Minimize(totalCost);

        var solver = new CpSolver();

        solver.StringParameters =
            $"max_time_in_seconds:{problem.TimeLimitSeconds} " +
            "num_search_workers:1";

        using var registration =
            cancellationToken.Register(() => solver.StopSearch());

        var status = solver.Solve(model);

        cancellationToken.ThrowIfCancellationRequested();

        bool feasible =
            status == CpSolverStatus.Optimal ||
            status == CpSolverStatus.Feasible;

        if (!feasible)
        {
            return new ScheduleOptimizationSolution(
                false,
                false,
                status.ToString(),
                null,
                null,
                Array.Empty<OptimizedWork>());
        }

        var optimized = problem.Works
            .Select((work, index) => new OptimizedWork(
                work.InterventionId,
                checked((int)solver.Value(starts[index]))))
            .ToArray();

        return new ScheduleOptimizationSolution(
            true,
            status == CpSolverStatus.Optimal,
            status.ToString(),
            checked((long)Math.Round(solver.ObjectiveValue)),
            solver.BestObjectiveBound,
            optimized);
    }
}

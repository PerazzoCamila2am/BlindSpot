namespace BlindSpot.Application.Abstractions.Optimization;

public sealed record OptimizationWork(
    Guid InterventionId,
    int OriginalStartOffset,
    int DurationDays);

public sealed record ScheduleOptimizationProblem(
    int HorizonDays,
    IReadOnlyList<OptimizationWork> Works,
    IReadOnlyList<int> CombinationCosts,
    int TimeLimitSeconds);

public sealed record OptimizedWork(
    Guid InterventionId,
    int StartOffset);

public sealed record ScheduleOptimizationSolution(
    bool IsFeasible,
    bool IsOptimal,
    string Status,
    long? ObjectiveValue,
    double? BestObjectiveBound,
    IReadOnlyList<OptimizedWork> Works);

public interface IScheduleOptimizer
{
    ScheduleOptimizationSolution Optimize(
        ScheduleOptimizationProblem problem,
        CancellationToken cancellationToken = default);
}

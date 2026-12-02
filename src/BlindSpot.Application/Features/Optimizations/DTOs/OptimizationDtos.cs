using BlindSpot.Domain.ValueObjects;

namespace BlindSpot.Application.Features.Optimizations.DTOs;

public sealed record OptimizationRequest(
    Guid[] ProfileIds,
    Guid[] OriginNodeIds,
    int TimeLimitSeconds = 15, string AnalysisMode = "Verified");

public sealed record OptimizedInterventionDto(
    Guid InterventionId,
    string Name,
    DateOnly OriginalStartDate,
    DateOnly OptimizedStartDate,
    DateOnly OptimizedEndDate,
    int DurationDays,
    IReadOnlyList<Guid> BlockedSegmentIds);

public sealed record OptimizationMetrics(
    long LostPairDays,
    long EssentialLostPairDays,
    long WeightedCost);

public sealed record OptimizationResponse(
    Guid ScenarioId,
    string Status,
    bool IsFeasible,
    bool IsOptimal,
    double? ImprovementPercentage,
    OptimizationMetrics OriginalMetrics,
    OptimizationMetrics? OptimizedMetrics,
    IReadOnlyList<OptimizedInterventionDto> Interventions,
    ScenarioSimulationResult OriginalSimulation,
    ScenarioSimulationResult? OptimizedSimulation);


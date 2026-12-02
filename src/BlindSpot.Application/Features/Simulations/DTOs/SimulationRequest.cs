namespace BlindSpot.Application.Features.Simulations.DTOs;

public sealed record SimulationRequest(
    Guid[] ProfileIds,
    Guid[] OriginNodeIds,
    string AnalysisMode = "Verified");

using BlindSpot.Domain.Enums;
using BlindSpot.Application.Abstractions.Persistence;
using BlindSpot.Application.Common;
using BlindSpot.Domain.Services;
using BlindSpot.Domain.ValueObjects;
using FluentValidation;
using MediatR;

namespace BlindSpot.Application.Features.Analytics.Queries;

public sealed record CriticalSegmentsRequest(
    Guid[] ProfileIds,
    Guid[] OriginNodeIds, string AnalysisMode = "Verified");

public sealed record GetCriticalSegmentsQuery(
    Guid ZoneId,
    CriticalSegmentsRequest Data)
    : IRequest<Result<IReadOnlyList<CriticalSegmentResult>>>;

public sealed class GetCriticalSegmentsQueryValidator
    : AbstractValidator<GetCriticalSegmentsQuery>
{
    public GetCriticalSegmentsQueryValidator()
    {
        RuleFor(x => x.ZoneId).NotEmpty();

        RuleFor(x => x.Data).NotNull();

        When(x => x.Data is not null, () =>
        {
            RuleFor(x => x.Data.AnalysisMode)
                .Must(mode => mode is "Verified" or "Exploratory")
                .WithMessage("Invalid analysis mode.");

            RuleFor(x => x.Data.ProfileIds)
                .NotEmpty()
                .Must(ids => ids is not null &&
                    ids.Length <= 3 &&
                    ids.Distinct().Count() == ids.Length);

            RuleForEach(x => x.Data.ProfileIds)
                .NotEmpty();

            RuleFor(x => x.Data.OriginNodeIds)
                .NotEmpty()
                .Must(ids => ids is not null &&
                    ids.Length <= 50 &&
                    ids.Distinct().Count() == ids.Length);

            RuleForEach(x => x.Data.OriginNodeIds)
                .NotEmpty();
        });
    }
}

public sealed class GetCriticalSegmentsQueryHandler
    : IRequestHandler<
        GetCriticalSegmentsQuery,
        Result<IReadOnlyList<CriticalSegmentResult>>>
{
    private readonly IUrbanNetworkRepository _repository;

    public GetCriticalSegmentsQueryHandler(
        IUrbanNetworkRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<IReadOnlyList<CriticalSegmentResult>>> Handle(
        GetCriticalSegmentsQuery request,
        CancellationToken cancellationToken)
    {
        var network = await _repository.GetNetworkAsync(
            request.ZoneId,
            cancellationToken);

        if (network is null)
        {
            return Fail(
                "ZONE_NOT_FOUND",
                "Urban zone does not exist.");
        }

        var availableProfiles =
            await _repository.GetProfilesAsync(
                cancellationToken);

        var profiles = availableProfiles
            .Where(profile =>
                request.Data.ProfileIds.Contains(profile.Id))
            .ToArray();

        if (profiles.Length != request.Data.ProfileIds.Length)
        {
            return Fail(
                "INVALID_PROFILE",
                "One or more profiles do not exist.");
        }

        var validNodes = network.Nodes
            .Select(node => node.Id)
            .ToHashSet();

        if (request.Data.OriginNodeIds.Any(
            id => !validNodes.Contains(id)))
        {
            return Fail(
                "INVALID_ORIGIN",
                "An origin does not belong to the zone.");
        }

        long estimatedWork =
            (network.Segments.Count + 1L) *
            network.Destinations.Count *
            profiles.Length *
            request.Data.OriginNodeIds.Length;

        if (estimatedWork > 100000)
        {
            return Fail(
                "ANALYSIS_COMPLEXITY_LIMIT",
                "The selected analysis is too large.");
        }

        var result = new CriticalSegmentAnalyzer().Analyze(
            network,
            profiles,
            request.Data.OriginNodeIds,
            cancellationToken,
            Enum.Parse<AnalysisMode>(request.Data.AnalysisMode));

        return Result<IReadOnlyList<CriticalSegmentResult>>
            .Success(result);
    }

    private static Result<IReadOnlyList<CriticalSegmentResult>> Fail(
        string code,
        string message)
    {
        return Result<IReadOnlyList<CriticalSegmentResult>>
            .Failure(new Error(code, message));
    }
}


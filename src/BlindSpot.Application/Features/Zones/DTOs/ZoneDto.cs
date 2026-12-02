namespace BlindSpot.Application.Features.Zones.DTOs;

public sealed record ZoneDto(
    Guid Id,
    string Name,
    string City,
    string Country);

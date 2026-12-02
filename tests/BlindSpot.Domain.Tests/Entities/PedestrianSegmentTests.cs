using BlindSpot.Domain.Entities;
using BlindSpot.Domain.Enums;
using BlindSpot.Domain.ValueObjects;
using Xunit;

namespace BlindSpot.Domain.Tests.Entities;

public sealed class PedestrianSegmentTests
{
    private static readonly Guid ZoneId = Guid.NewGuid();

    private static PedestrianNode CreateNode()
    {
        return new PedestrianNode(
            ZoneId,
            new GeoCoordinate(-32.94, -60.63));
    }

    [Fact]
    public void Should_Create_Valid_Segment()
    {
        var from = CreateNode();
        var to = CreateNode();
        var attributes = new AccessibilityAttributes(
            widthMeters: 1.8);

        var segment = new PedestrianSegment(
            from,
            to,
            100,
            SegmentType.Sidewalk,
            attributes,
            VerificationStatus.Verified);

        Assert.NotEqual(Guid.Empty, segment.Id);
        Assert.Equal(ZoneId, segment.ZoneId);
        Assert.Equal(from.Id, segment.FromNodeId);
        Assert.Equal(to.Id, segment.ToNodeId);
        Assert.Equal(100d, segment.DistanceMeters);
        Assert.Equal(SegmentType.Sidewalk, segment.Type);
        Assert.Equal(attributes, segment.Accessibility);
    }

    [Fact]
    public void Should_Reject_Identical_Nodes()
    {
        var node = CreateNode();

        Assert.Throws<ArgumentException>(() =>
            new PedestrianSegment(
                node,
                node,
                100,
                SegmentType.Sidewalk,
                new AccessibilityAttributes()));
    }

    [Fact]
    public void Should_Reject_Nodes_From_Different_Zones()
    {
        var from = CreateNode();

        var to = new PedestrianNode(
            Guid.NewGuid(),
            new GeoCoordinate(0, 0));

        Assert.Throws<ArgumentException>(() =>
            new PedestrianSegment(
                from,
                to,
                100,
                SegmentType.Sidewalk,
                new AccessibilityAttributes()));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10)]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    public void Should_Reject_Invalid_Distance(double distance)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new PedestrianSegment(
                CreateNode(),
                CreateNode(),
                distance,
                SegmentType.Sidewalk,
                new AccessibilityAttributes()));
    }

    [Fact]
    public void Should_Reject_Null_Accessibility()
    {
        Assert.Throws<ArgumentNullException>(() =>
            new PedestrianSegment(
                CreateNode(),
                CreateNode(),
                100,
                SegmentType.Sidewalk,
                null!));
    }

    [Fact]
    public void Should_Reject_Invalid_Segment_Type()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new PedestrianSegment(
                CreateNode(),
                CreateNode(),
                100,
                (SegmentType)999,
                new AccessibilityAttributes()));
    }

    [Fact]
    public void Should_Reject_Invalid_Verification_Status()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new PedestrianSegment(
                CreateNode(),
                CreateNode(),
                100,
                SegmentType.Sidewalk,
                new AccessibilityAttributes(),
                (VerificationStatus)999));
    }
}

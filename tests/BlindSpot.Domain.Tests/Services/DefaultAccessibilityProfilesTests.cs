using BlindSpot.Domain.Enums;
using BlindSpot.Domain.Services;
using Xunit;

namespace BlindSpot.Domain.Tests.Services;

public sealed class DefaultAccessibilityProfilesTests
{
    [Fact]
    public void Should_Create_Three_Default_Profiles()
    {
        var profiles = DefaultAccessibilityProfiles.Create();

        Assert.Equal(3, profiles.Count);

        Assert.Contains(profiles,
            profile => profile.Type ==
                MobilityType.StandardPedestrian);

        Assert.Contains(profiles,
            profile => profile.Type ==
                MobilityType.Wheelchair);

        Assert.Contains(profiles,
            profile => profile.Type ==
                MobilityType.ReducedMobility);
    }

    [Fact]
    public void Wheelchair_Profile_Should_Not_Allow_Steps()
    {
        var profile = DefaultAccessibilityProfiles.Create()
            .Single(item =>
                item.Type == MobilityType.Wheelchair);

        Assert.Equal(0, profile.MaximumSteps);
        Assert.True(profile.RequiresCurbRamp);
        Assert.True(profile.RequiresStableSurface);
    }
}

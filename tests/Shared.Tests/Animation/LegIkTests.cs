using Ravenscape.Shared.Animation;

namespace Ravenscape.Shared.Tests.Animation;

public sealed class LegIkTests
{
    [Theory]
    [InlineData(1f, 0.85f, 0.12f, 0.09f, 0.3f)]
    [InlineData(-1f, 0.80f, -0.12f, 0.15f, -0.25f)]
    [InlineData(1f, 0.75f, 0.30f, 0.09f, 0.0f)]
    [InlineData(-1f, 0.70f, -0.11f, 0.30f, 0.2f)]
    public void Solve_PutsTheAnkleOnTheTarget(float side, float hips, float x, float y, float z)
    {
        var leg = LegIk.Solve(side, hips, x, y, z);
        var (ax, ay, az) = LegIk.AnkleFromHip(leg, side);

        Assert.Equal(x, (side * BodyProportions.HipOffset) + ax, 3);
        Assert.Equal(y, hips + ay, 3);
        Assert.Equal(z, az, 3);
        Assert.True(leg.Knee >= 0f, "The knee folds backwards only.");
    }

    [Fact]
    public void Solve_AgreesWithGrounding_OnTheAnkleHeight()
    {
        var leg = LegIk.Solve(1f, 0.82f, 0.13f, 0.11f, 0.2f);
        Assert.Equal(0.11f, Grounding.AnkleHeight(leg, 0.82f - BodyProportions.HipHeight), 3);
    }

    [Fact]
    public void Solve_OutOfReach_StretchesTheLegStraight_WithoutBreaking()
    {
        var leg = LegIk.Solve(1f, 0.92f, 0.1f, 0.09f, 2f);
        Assert.False(float.IsNaN(leg.Forward) || float.IsNaN(leg.Knee));
        Assert.InRange(leg.Knee, 0f, 0.05f);
    }
}

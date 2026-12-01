using Ravenscape.Shared.Animation;

namespace Ravenscape.Shared.Tests.Animation;

public sealed class AnglesTests
{
    [Theory]
    [InlineData(0f, 0f)]
    [InlineData(4f, 4f - (2f * MathF.PI))]
    [InlineData(-4f, -4f + (2f * MathF.PI))]
    [InlineData((7f * MathF.PI) - 0.5f, MathF.PI - 0.5f)]
    public void Wrap_LandsInMinusPiToPi(float input, float expected)
    {
        Assert.Equal(expected, Angles.Wrap(input), 0.0005f);
    }

    [Fact]
    public void Wrap_TurnsMinusPiIntoPi()
    {
        Assert.Equal(MathF.PI, Angles.Wrap(-MathF.PI), 5);
    }

    [Fact]
    public void StepTowards_NeverMovesMoreThanTheStep()
    {
        float result = Angles.StepTowards(0f, 2f, 0.5f);
        Assert.Equal(0.5f, result, 5);
    }

    [Fact]
    public void StepTowards_StopsOnTheTarget_WithoutOvershooting()
    {
        Assert.Equal(1f, Angles.StepTowards(0.8f, 1f, 0.5f), 5);
    }

    [Fact]
    public void StepTowards_TakesTheShortWayRound()
    {
        // From just left of "behind" to just right of it: two small steps across ±π, not a full turn.
        float from = MathF.PI - 0.1f, to = -MathF.PI + 0.1f;
        float result = Angles.StepTowards(from, to, 0.05f);
        Assert.Equal(MathF.PI - 0.05f, result, 4);
    }
}

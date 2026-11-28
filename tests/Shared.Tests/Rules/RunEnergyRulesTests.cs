using Ravenscape.Shared.Rules;
using Ravenscape.Shared.World;

namespace Ravenscape.Shared.Tests.Rules;

public sealed class RunEnergyRulesTests
{
    private static readonly RunEnergySettings Settings = new(
        MaxEnergy: 10000, DrainPerTile: 40, RegenPerTickResting: 40, RegenPerTickMoving: 25, MinEnergyToStart: 100);

    [Fact]
    public void Running_SpendsEnergyPerTile()
    {
        Assert.Equal(10000 - 80, RunEnergyRules.Next(Settings, 10000, tilesRun: 2, moved: true));
        Assert.Equal(10000 - 40, RunEnergyRules.Next(Settings, 10000, tilesRun: 1, moved: true));
    }

    [Fact]
    public void Running_NeverGoesBelowZero()
    {
        Assert.Equal(0, RunEnergyRules.Next(Settings, 50, tilesRun: 2, moved: true));
    }

    [Fact]
    public void NotRunning_Recovers_FasterWhenStill()
    {
        Assert.Equal(5040, RunEnergyRules.Next(Settings, 5000, tilesRun: 0, moved: false));
        Assert.Equal(5025, RunEnergyRules.Next(Settings, 5000, tilesRun: 0, moved: true));
    }

    [Fact]
    public void Recovery_StopsAtTheMaximum()
    {
        Assert.Equal(10000, RunEnergyRules.Next(Settings, 9990, tilesRun: 0, moved: false));
    }

    [Theory]
    [InlineData(99, false)]
    [InlineData(100, true)]
    [InlineData(10000, true)]
    public void CanStartRunning_NeedsTheMinimum(int energy, bool expected)
    {
        Assert.Equal(expected, RunEnergyRules.CanStartRunning(Settings, energy));
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(99, 0)]
    [InlineData(100, 1)]
    [InlineData(9999, 99)]
    [InlineData(10000, 100)]
    public void Percent_RoundsDown(int energy, int expected)
    {
        Assert.Equal(expected, RunEnergyRules.Percent(Settings, energy));
    }
}

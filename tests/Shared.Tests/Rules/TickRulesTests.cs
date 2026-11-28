using Ravenscape.Shared.Rules;

namespace Ravenscape.Shared.Tests.Rules;

public sealed class TickRulesTests
{
    [Fact]
    public void TickDuration_Is600Milliseconds()
    {
        Assert.Equal(600, TickRules.TickDurationMilliseconds);
        Assert.Equal(TimeSpan.FromMilliseconds(600), TickRules.TickDuration);
    }

    [Fact]
    public void AutosaveInterval_IsOneMinuteOfTicks()
    {
        var interval = TickRules.TickDuration * SaveRules.AutosaveIntervalTicks;

        Assert.Equal(TimeSpan.FromMinutes(1), interval);
    }

    [Fact]
    public void MaxCommandsPerTick_IsPositive()
    {
        Assert.True(InputRules.MaxCommandsPerTick > 0);
    }
}

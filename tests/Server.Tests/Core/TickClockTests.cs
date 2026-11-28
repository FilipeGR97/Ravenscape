using Ravenscape.Server.Core;

namespace Ravenscape.Server.Tests.Core;

public sealed class TickClockTests
{
    private static readonly TimeSpan Tick = TimeSpan.FromMilliseconds(600);

    [Fact]
    public void Advance_BeforeFullTick_ReturnsZero()
    {
        var clock = new TickClock(Tick, maxCatchUpTicks: 5);

        Assert.Equal(0, clock.Advance(TimeSpan.FromMilliseconds(599)));
    }

    [Fact]
    public void Advance_ExactlyOneTick_ReturnsOne()
    {
        var clock = new TickClock(Tick, maxCatchUpTicks: 5);

        Assert.Equal(1, clock.Advance(Tick));
    }

    [Fact]
    public void Advance_AccumulatesRemainderAcrossCalls()
    {
        var clock = new TickClock(Tick, maxCatchUpTicks: 5);

        Assert.Equal(0, clock.Advance(TimeSpan.FromMilliseconds(400)));
        Assert.Equal(1, clock.Advance(TimeSpan.FromMilliseconds(400)));
        Assert.Equal(TimeSpan.FromMilliseconds(400), clock.TimeUntilNextTick);
    }

    [Fact]
    public void Advance_ManySmallSteps_DoesNotDrift()
    {
        var clock = new TickClock(Tick, maxCatchUpTicks: 5);
        int total = 0;

        for (int i = 0; i < 6000; i++)
            total += clock.Advance(TimeSpan.FromMilliseconds(1));

        Assert.Equal(10, total);
    }

    [Fact]
    public void Advance_AfterLongStall_CapsAndReportsDroppedTicks()
    {
        var clock = new TickClock(Tick, maxCatchUpTicks: 5);

        int due = clock.Advance(TimeSpan.FromMilliseconds(600 * 12 + 100));

        Assert.Equal(5, due);
        Assert.Equal(7, clock.LastDroppedTicks);
        Assert.Equal(TimeSpan.FromMilliseconds(500), clock.TimeUntilNextTick);
    }

    [Fact]
    public void Advance_WithinCap_ReportsNoDroppedTicks()
    {
        var clock = new TickClock(Tick, maxCatchUpTicks: 5);
        clock.Advance(Tick * 20);

        clock.Advance(Tick * 2);

        Assert.Equal(0, clock.LastDroppedTicks);
    }

    [Fact]
    public void Advance_NegativeElapsed_Throws()
    {
        var clock = new TickClock(Tick, maxCatchUpTicks: 5);

        Assert.Throws<ArgumentOutOfRangeException>(() => clock.Advance(TimeSpan.FromMilliseconds(-1)));
    }

    [Theory]
    [InlineData(0, 5)]
    [InlineData(-600, 5)]
    [InlineData(600, 0)]
    public void Constructor_InvalidArguments_Throws(int tickMilliseconds, int maxCatchUp)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new TickClock(TimeSpan.FromMilliseconds(tickMilliseconds), maxCatchUp));
    }
}

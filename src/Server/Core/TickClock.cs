namespace Ravenscape.Server.Core;

/// <summary>
/// Turns real elapsed time into a count of simulation ticks. Pure and deterministic
/// so it can be tested without waiting on a real clock.
/// </summary>
public sealed class TickClock
{
    private readonly TimeSpan _tickDuration;
    private readonly int _maxCatchUpTicks;
    private TimeSpan _accumulated;

    public TickClock(TimeSpan tickDuration, int maxCatchUpTicks)
    {
        if (tickDuration <= TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(nameof(tickDuration), tickDuration, "Tick duration must be positive.");
        if (maxCatchUpTicks < 1)
            throw new ArgumentOutOfRangeException(nameof(maxCatchUpTicks), maxCatchUpTicks, "Must allow at least one tick.");

        _tickDuration = tickDuration;
        _maxCatchUpTicks = maxCatchUpTicks;
    }

    /// <summary>Ticks skipped by the last <see cref="Advance"/> because the host fell too far behind.</summary>
    public long LastDroppedTicks { get; private set; }

    public TimeSpan TimeUntilNextTick => _tickDuration - _accumulated;

    /// <returns>How many ticks are due now.</returns>
    public int Advance(TimeSpan elapsed)
    {
        if (elapsed < TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(nameof(elapsed), elapsed, "Elapsed time cannot be negative.");

        _accumulated += elapsed;
        long due = _accumulated.Ticks / _tickDuration.Ticks;
        _accumulated = TimeSpan.FromTicks(_accumulated.Ticks % _tickDuration.Ticks);

        // After a long stall (debugger, sleep) running every missed tick back-to-back
        // would freeze the game; the backlog is dropped instead and reported.
        LastDroppedTicks = Math.Max(0, due - _maxCatchUpTicks);
        return (int)Math.Min(due, _maxCatchUpTicks);
    }
}

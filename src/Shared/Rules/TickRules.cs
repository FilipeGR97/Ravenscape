namespace Ravenscape.Shared.Rules;

/// <summary>
/// Timing rules shared by the simulation and the client (the client interpolates between ticks).
/// </summary>
public static class TickRules
{
    public const int TickDurationMilliseconds = 600;

    public static TimeSpan TickDuration { get; } = TimeSpan.FromMilliseconds(TickDurationMilliseconds);
}

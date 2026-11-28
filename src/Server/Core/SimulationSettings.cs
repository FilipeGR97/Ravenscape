using Ravenscape.Shared.Rules;

namespace Ravenscape.Server.Core;

/// <summary>Tunable simulation values. Production uses <see cref="Default"/>; tests shrink them to run fast.</summary>
public sealed record SimulationSettings(TimeSpan TickDuration, int AutosaveIntervalTicks, int MaxCommandsPerTick)
{
    /// <summary>After a stall, at most this many missed ticks run back-to-back; the rest are dropped.</summary>
    public const int MaxCatchUpTicks = 5;

    public static SimulationSettings Default { get; } = new(
        TickRules.TickDuration,
        SaveRules.AutosaveIntervalTicks,
        InputRules.MaxCommandsPerTick);
}

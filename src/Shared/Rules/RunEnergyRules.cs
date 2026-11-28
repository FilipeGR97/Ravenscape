using Ravenscape.Shared.World;

namespace Ravenscape.Shared.Rules;

/// <summary>
/// Classic run energy (decision 0006): running spends energy per tile, anything else recovers it,
/// faster when standing still. Pure functions so the client shows exactly what the simulation decides.
/// </summary>
public static class RunEnergyRules
{
    /// <summary>Energy after one tick.</summary>
    /// <param name="tilesRun">Tiles moved while running this tick (0 when walking or standing).</param>
    /// <param name="moved">Whether the character moved at all this tick.</param>
    public static int Next(RunEnergySettings settings, int energy, int tilesRun, bool moved)
    {
        ArgumentNullException.ThrowIfNull(settings);
        ArgumentOutOfRangeException.ThrowIfNegative(tilesRun);
        if (tilesRun > 0)
            return Math.Max(0, energy - (tilesRun * settings.DrainPerTile));

        int regen = moved ? settings.RegenPerTickMoving : settings.RegenPerTickResting;
        return Math.Min(settings.MaxEnergy, energy + regen);
    }

    public static bool CanStartRunning(RunEnergySettings settings, int energy) =>
        energy >= settings.MinEnergyToStart;

    /// <summary>Whole percent shown on the orb, rounded down so 100% only shows when the bar is truly full.</summary>
    public static int Percent(RunEnergySettings settings, int energy) =>
        (int)((long)Math.Clamp(energy, 0, settings.MaxEnergy) * 100 / settings.MaxEnergy);
}

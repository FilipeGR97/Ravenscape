using Ravenscape.Shared.Rules;
using Ravenscape.Shared.World;

namespace Ravenscape.Server.Players;

/// <summary>The player's run energy and whether running is on (decision 0006).</summary>
public sealed class RunState
{
    private readonly RunEnergySettings _settings;

    public RunState(RunEnergySettings settings)
    {
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        Energy = settings.MaxEnergy;
        HasUnsentChanges = true;
    }

    /// <summary>Hundredths of a percentage point; see <see cref="RunEnergySettings"/>.</summary>
    public int Energy { get; private set; }

    public bool IsRunning { get; private set; }

    public int Percent => RunEnergyRules.Percent(_settings, Energy);

    public int TilesPerTick => IsRunning ? MovementRules.RunTilesPerTick : MovementRules.WalkTilesPerTick;

    /// <summary>Set when the orb would look different (percent or on/off); the state broadcast clears it.</summary>
    public bool HasUnsentChanges { get; private set; }

    /// <returns>False when asked to run without enough energy; nothing changes then.</returns>
    public bool TrySetRunning(bool running)
    {
        if (running && !RunEnergyRules.CanStartRunning(_settings, Energy))
            return false;
        Update(Energy, running);
        return true;
    }

    /// <summary>Spends or recovers energy for one tick of movement.</summary>
    /// <returns>True when the energy ran out this tick and running switched itself off.</returns>
    public bool ApplyTick(int tilesMoved)
    {
        int tilesRun = IsRunning ? tilesMoved : 0;
        int energy = RunEnergyRules.Next(_settings, Energy, tilesRun, tilesMoved > 0);
        bool ranOut = IsRunning && energy == 0;
        Update(energy, IsRunning && !ranOut);
        return ranOut;
    }

    /// <summary>Loads saved values. Energy above the current maximum (data changed) is capped.</summary>
    public void Restore(int energy, bool running)
    {
        int capped = Math.Clamp(energy, 0, _settings.MaxEnergy);
        Update(capped, running && RunEnergyRules.CanStartRunning(_settings, capped));
        HasUnsentChanges = true;
    }

    public void MarkSent() => HasUnsentChanges = false;

    private void Update(int energy, bool running)
    {
        if (RunEnergyRules.Percent(_settings, energy) != Percent || running != IsRunning)
            HasUnsentChanges = true;
        Energy = energy;
        IsRunning = running;
    }
}

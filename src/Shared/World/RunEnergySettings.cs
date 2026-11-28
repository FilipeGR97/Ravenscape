namespace Ravenscape.Shared.World;

/// <summary>
/// Run energy numbers from data/world/run_energy.json. Energy is counted in hundredths of a
/// percentage point (MaxEnergy 10000 = 100%), so the simulation stays in whole numbers.
/// </summary>
public sealed record RunEnergySettings(
    int MaxEnergy,
    int DrainPerTile,
    int RegenPerTickResting,
    int RegenPerTickMoving,
    int MinEnergyToStart);

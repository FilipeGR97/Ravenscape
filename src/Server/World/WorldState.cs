namespace Ravenscape.Server.World;

/// <summary>Authoritative world state. Only the simulation thread touches it.</summary>
public sealed class WorldState
{
    public WorldState(long currentTick = 0)
    {
        if (currentTick < 0)
            throw new ArgumentOutOfRangeException(nameof(currentTick), currentTick, "Tick cannot be negative.");
        CurrentTick = currentTick;
    }

    public long CurrentTick { get; private set; }

    public void AdvanceTick() => CurrentTick++;
}

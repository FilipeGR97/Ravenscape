using Ravenscape.Shared.Gathering;
using Ravenscape.Shared.World;

namespace Ravenscape.Server.World;

/// <summary>One tree or rock standing in the world, with its depleted/respawn state.</summary>
public sealed class ResourceNodeInstance
{
    public ResourceNodeInstance(ResourceNodeDefinition definition, TilePosition position)
    {
        Definition = definition ?? throw new ArgumentNullException(nameof(definition));
        Position = position;
    }

    public ResourceNodeDefinition Definition { get; }

    public TilePosition Position { get; }

    /// <summary>Tick at which a depleted node comes back; null while available.</summary>
    public long? RespawnAtTick { get; private set; }

    public bool IsDepleted => RespawnAtTick is not null;

    public void Deplete(long currentTick) => RespawnAtTick = currentTick + Definition.RespawnTicks;

    /// <returns>True if the node came back this tick.</returns>
    public bool TryRespawn(long currentTick)
    {
        if (RespawnAtTick is not long at || currentTick < at)
            return false;
        RespawnAtTick = null;
        return true;
    }
}

using Ravenscape.Shared.Protocol;
using Ravenscape.Shared.World;

namespace Ravenscape.Server.World;

/// <summary>Authoritative world state. Only the simulation thread touches it.</summary>
public sealed class WorldState
{
    private readonly List<WorldEntity> _entities = new();
    private int _nextEntityId = 1;

    public WorldState(WorldMap map, TilePosition playerPosition, string playerName, long currentTick = 0)
    {
        if (currentTick < 0)
            throw new ArgumentOutOfRangeException(nameof(currentTick), currentTick, "Tick cannot be negative.");

        Map = map ?? throw new ArgumentNullException(nameof(map));
        Doors = new DoorStates(map.Collision);
        Collision = new WorldCollision(map.Collision, Doors);
        CurrentTick = currentTick;
        Player = AddEntity(EntityKind.Player, playerName, playerPosition);
    }

    public long CurrentTick { get; private set; }

    public WorldMap Map { get; }

    public DoorStates Doors { get; }

    public WorldCollision Collision { get; }

    public WorldEntity Player { get; }

    /// <summary>Player first, then bots in spawn order. Systems iterate in this order every tick.</summary>
    public IReadOnlyList<WorldEntity> Entities => _entities;

    public void AdvanceTick() => CurrentTick++;

    public WorldEntity AddEntity(EntityKind kind, string name, TilePosition position)
    {
        if (!Collision.IsWalkable(position))
            throw new InvalidOperationException($"Cannot place '{name}' on blocked tile {position}.");

        var entity = new WorldEntity(_nextEntityId++, kind, name, position);
        _entities.Add(entity);
        return entity;
    }

    public bool IsOccupied(TilePosition tile) => _entities.Any(e => e.Position == tile);
}

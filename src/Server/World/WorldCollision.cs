using Ravenscape.Shared.World;

namespace Ravenscape.Server.World;

/// <summary>Live walkability: the static map, the current door states and the objects standing on tiles.</summary>
public sealed class WorldCollision : ITileWalkability
{
    private readonly CollisionMap _map;
    private readonly DoorStates _doors;
    private readonly WorldObjects _objects;

    public WorldCollision(CollisionMap map, DoorStates doors, WorldObjects objects)
    {
        _map = map ?? throw new ArgumentNullException(nameof(map));
        _doors = doors ?? throw new ArgumentNullException(nameof(doors));
        _objects = objects ?? throw new ArgumentNullException(nameof(objects));
    }

    public bool IsWalkable(TilePosition tile)
    {
        bool open = _map.GetTile(tile) switch
        {
            TileKind.Floor => true,
            TileKind.Door => _doors.IsOpen(tile),
            _ => false,
        };
        return open && !_objects.IsOccupied(tile);
    }
}

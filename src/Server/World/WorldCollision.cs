using Ravenscape.Shared.World;

namespace Ravenscape.Server.World;

/// <summary>Live walkability: the static map plus the current door states.</summary>
public sealed class WorldCollision : ITileWalkability
{
    private readonly CollisionMap _map;
    private readonly DoorStates _doors;

    public WorldCollision(CollisionMap map, DoorStates doors)
    {
        _map = map ?? throw new ArgumentNullException(nameof(map));
        _doors = doors ?? throw new ArgumentNullException(nameof(doors));
    }

    public bool IsWalkable(TilePosition tile) => _map.GetTile(tile) switch
    {
        TileKind.Floor => true,
        TileKind.Door => _doors.IsOpen(tile),
        _ => false,
    };
}

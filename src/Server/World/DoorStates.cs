using Ravenscape.Shared.World;

namespace Ravenscape.Server.World;

/// <summary>Which doors are open. Every door starts closed.</summary>
public sealed class DoorStates
{
    private readonly CollisionMap _map;
    private readonly HashSet<TilePosition> _open = new();

    public DoorStates(CollisionMap map) => _map = map ?? throw new ArgumentNullException(nameof(map));

    public bool IsDoor(TilePosition tile) => _map.GetTile(tile) == TileKind.Door;

    public bool IsOpen(TilePosition tile) => _open.Contains(tile);

    /// <summary>Open doors in row order, so snapshots are stable tick to tick.</summary>
    public IReadOnlyList<TilePosition> OpenDoors =>
        _open.OrderBy(t => t.Z).ThenBy(t => t.X).ToArray();

    public void SetOpen(TilePosition tile, bool open)
    {
        if (!IsDoor(tile))
            throw new ArgumentException($"{tile} is not a door.", nameof(tile));

        if (open)
            _open.Add(tile);
        else
            _open.Remove(tile);
    }
}

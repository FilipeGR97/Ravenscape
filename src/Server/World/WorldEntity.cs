using Ravenscape.Shared.Protocol;
using Ravenscape.Shared.World;

namespace Ravenscape.Server.World;

/// <summary>Anything that stands on a tile and can walk: the player or a bot.</summary>
public sealed class WorldEntity
{
    private readonly Queue<TilePosition> _path = new();

    public WorldEntity(int id, EntityKind kind, string name, TilePosition position)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Id = id;
        Kind = kind;
        Name = name;
        Position = position;
    }

    public int Id { get; }

    public EntityKind Kind { get; }

    public string Name { get; }

    public TilePosition Position { get; private set; }

    /// <summary>
    /// When the entity ran two tiles this tick, the tile between them. The client glides through it,
    /// so a run around a wall corner is drawn along the real path instead of across the corner.
    /// </summary>
    public TilePosition? RunVia { get; set; }

    /// <summary>Door to toggle once the walk ends next to it.</summary>
    public TilePosition? PendingDoor { get; set; }

    public bool HasPath => _path.Count > 0;

    public int RemainingSteps => _path.Count;

    public void SetPath(IEnumerable<TilePosition> steps)
    {
        ArgumentNullException.ThrowIfNull(steps);
        _path.Clear();
        foreach (var step in steps)
            _path.Enqueue(step);
    }

    public void ClearPath() => _path.Clear();

    public bool TryPeekNextStep(out TilePosition next) => _path.TryPeek(out next);

    /// <summary>Moves onto the next queued tile. Legality is checked by the movement system first.</summary>
    public void AdvanceAlongPath()
    {
        var next = _path.Dequeue();
        if (next.ChebyshevDistanceTo(Position) != 1)
            throw new InvalidOperationException($"Entity {Id} cannot jump from {Position} to {next}.");
        Position = next;
    }
}

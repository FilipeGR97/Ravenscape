using Ravenscape.Shared.Data;
using Ravenscape.Shared.Gathering;
using Ravenscape.Shared.World;

namespace Ravenscape.Server.World;

/// <summary>Trees, rocks and fires currently in the world. Each occupies and blocks one tile.</summary>
public sealed class WorldObjects
{
    private readonly Dictionary<TilePosition, ResourceNodeInstance> _nodes = new();
    private readonly Dictionary<TilePosition, FireInstance> _fires = new();

    public WorldObjects(IReadOnlyList<MapObjectPlacement> placements, Catalog<ResourceNodeDefinition> definitions)
    {
        ArgumentNullException.ThrowIfNull(placements);
        ArgumentNullException.ThrowIfNull(definitions);
        foreach (var placement in placements)
        {
            // GameContent already guarantees the type exists; Get still fails loudly if not.
            var definition = definitions.Get(placement.TypeId);
            _nodes.Add(placement.Position, new ResourceNodeInstance(definition, placement.Position));
        }
    }

    public IEnumerable<ResourceNodeInstance> Nodes => _nodes.Values;

    public IEnumerable<FireInstance> Fires => _fires.Values;

    public bool IsOccupied(TilePosition tile) => _nodes.ContainsKey(tile) || _fires.ContainsKey(tile);

    public ResourceNodeInstance? NodeAt(TilePosition tile) => _nodes.GetValueOrDefault(tile);

    public void AddFire(FireInstance fire)
    {
        ArgumentNullException.ThrowIfNull(fire);
        if (IsOccupied(fire.Position))
            throw new InvalidOperationException($"Tile {fire.Position} is already occupied.");
        _fires.Add(fire.Position, fire);
    }

    /// <summary>Respawns nodes and puts out fires whose time is up.</summary>
    public void Update(long currentTick)
    {
        foreach (var node in _nodes.Values)
            node.TryRespawn(currentTick);

        foreach (var fire in _fires.Values.Where(f => currentTick >= f.BurnsOutAtTick).ToList())
            _fires.Remove(fire.Position);
    }
}

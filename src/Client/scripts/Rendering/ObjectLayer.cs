using Godot;
using Ravenscape.Shared.Protocol;
using Ravenscape.Shared.World;

namespace Ravenscape.Client.Rendering;

/// <summary>Keeps the trees, rocks and fires on screen in sync with the latest snapshot.</summary>
public partial class ObjectLayer : Node3D
{
    private readonly Dictionary<TilePosition, (ObjectSnapshot State, Node3D View)> _objects = new();

    public bool TryGet(TilePosition tile, out ObjectSnapshot snapshot)
    {
        bool found = _objects.TryGetValue(tile, out var entry);
        snapshot = entry.State;
        return found;
    }

    public float HeightAt(TilePosition tile) =>
        _objects.TryGetValue(tile, out var entry) && entry.State.Kind == WorldObjectKind.ResourceNode
            ? ResourceVisuals.HeightOf(entry.State.TypeId, entry.State.Depleted)
            : 0f;

    public void Apply(IReadOnlyList<ObjectSnapshot> objects)
    {
        var seen = new HashSet<TilePosition>();
        foreach (var snapshot in objects)
        {
            seen.Add(snapshot.Position);
            if (_objects.TryGetValue(snapshot.Position, out var existing) && existing.State == snapshot)
                continue;

            existing.View?.QueueFree();
            var view = snapshot.Kind == WorldObjectKind.Fire
                ? new CampfireView()
                : ResourceVisuals.Build(snapshot.TypeId, snapshot.Depleted);
            view.Position = TileSpace.Center(snapshot.Position);
            AddChild(view);
            _objects[snapshot.Position] = (snapshot, view);
        }

        foreach (var gone in _objects.Keys.Where(tile => !seen.Contains(tile)).ToList())
        {
            _objects[gone].View.QueueFree();
            _objects.Remove(gone);
        }
    }
}

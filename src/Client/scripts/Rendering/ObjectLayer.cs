using Godot;
using Ravenscape.Shared.Protocol;
using Ravenscape.Shared.World;

namespace Ravenscape.Client.Rendering;

/// <summary>
/// Keeps the trees, rocks and fires on screen in sync with the latest snapshot. Trees and rocks are
/// instanced (see <see cref="ResourceInstancer"/>); fires are few and animated, so each is a node.
/// </summary>
public partial class ObjectLayer : Node3D
{
    private readonly Dictionary<TilePosition, ObjectSnapshot> _states = new();
    private readonly Dictionary<TilePosition, Node3D> _fires = new();
    private readonly ResourceInstancer _resources = new() { Name = "Resources" };

    public override void _Ready() => AddChild(_resources);

    public bool TryGet(TilePosition tile, out ObjectSnapshot snapshot) => _states.TryGetValue(tile, out snapshot!);

    public float HeightAt(TilePosition tile) =>
        _states.TryGetValue(tile, out var state) && state.Kind == WorldObjectKind.ResourceNode
            ? ResourceVisuals.HeightOf(state.TypeId, state.Depleted)
            : 0f;

    public void Apply(IReadOnlyList<ObjectSnapshot> objects)
    {
        var seen = new HashSet<TilePosition>();
        foreach (var snapshot in objects)
        {
            seen.Add(snapshot.Position);
            if (_states.TryGetValue(snapshot.Position, out var existing))
            {
                if (existing == snapshot)
                    continue;
                Hide(existing);
            }

            Show(snapshot);
            _states[snapshot.Position] = snapshot;
        }

        foreach (var gone in _states.Keys.Where(tile => !seen.Contains(tile)).ToList())
        {
            Hide(_states[gone]);
            _states.Remove(gone);
        }

        _resources.Flush();
    }

    private void Show(ObjectSnapshot snapshot)
    {
        if (snapshot.Kind != WorldObjectKind.Fire)
        {
            _resources.Set(snapshot.Position, ResourceVisuals.VisualKey(snapshot.TypeId, snapshot.Depleted));
            return;
        }

        var fire = new CampfireView { Position = TileSpace.Center(snapshot.Position) };
        AddChild(fire);
        _fires[snapshot.Position] = fire;
    }

    private void Hide(ObjectSnapshot snapshot)
    {
        if (snapshot.Kind != WorldObjectKind.Fire)
        {
            _resources.Remove(snapshot.Position);
            return;
        }

        if (_fires.Remove(snapshot.Position, out var fire))
            fire.QueueFree();
    }
}

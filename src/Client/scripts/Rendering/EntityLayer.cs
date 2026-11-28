using Godot;
using Ravenscape.Shared.Protocol;

namespace Ravenscape.Client.Rendering;

/// <summary>Keeps one <see cref="EntityView"/> per entity in the latest snapshot.</summary>
public partial class EntityLayer : Node3D
{
    private readonly Dictionary<int, EntityView> _views = new();

    /// <summary>An entity's tool hit its target (entity id, activity), for sound.</summary>
    public event Action<int, EntityActivity>? ToolStrike;

    public bool TryGetView(int entityId, out EntityView view) => _views.TryGetValue(entityId, out view!);

    /// <summary>Every entity on screen (the minimap draws them as dots).</summary>
    public IEnumerable<EntityView> Views => _views.Values;

    public void Apply(IReadOnlyList<EntitySnapshot> entities)
    {
        var seen = new HashSet<int>();
        foreach (var snapshot in entities)
        {
            seen.Add(snapshot.EntityId);
            if (!_views.TryGetValue(snapshot.EntityId, out var view))
            {
                view = new EntityView();
                AddChild(view);
                view.Setup(snapshot);
                view.ToolStrike += activity => ToolStrike?.Invoke(snapshot.EntityId, activity);
                _views[snapshot.EntityId] = view;
            }

            view.MoveTo(snapshot.Position, snapshot.RunVia);
            view.SetActivity(snapshot.Activity, snapshot.FacingTile);
        }

        foreach (int gone in _views.Keys.Where(id => !seen.Contains(id)).ToArray())
        {
            _views[gone].QueueFree();
            _views.Remove(gone);
        }
    }
}

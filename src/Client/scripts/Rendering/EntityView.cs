using Godot;
using Ravenscape.Shared.Protocol;
using Ravenscape.Shared.Rules;
using Ravenscape.Shared.World;

namespace Ravenscape.Client.Rendering;

/// <summary>
/// Placeholder body for a player or bot. The simulation moves it one tile per tick (two when
/// running); this view glides between those tiles over one tick so movement looks smooth, never
/// ahead of the server. A run passes through the tile in between, so it follows the real path.
/// </summary>
public partial class EntityView : Node3D
{
    private const float BodyRadius = 0.3f;
    /// <summary>Placeholder at real human scale (1.8 m), so greybox proportions are honest.</summary>
    private const float BodyHeight = 1.8f;
    private const float NameHeight = 2.3f;
    private const float TurnSharpness = 12f;

    /// <summary>Farther than this between two snapshots means a teleport or spawn: snap, do not glide.</summary>
    private const int SnapDistanceTiles = 2;

    private static readonly Color PlayerColor = new(0.25f, 0.45f, 0.85f);
    private static readonly Color BotColor = new(0.85f, 0.55f, 0.2f);

    private Vector3 _from;
    private Vector3? _via;
    private Vector3 _to;
    private float _elapsed;
    private float _targetYaw;
    private bool _hasPosition;
    private bool _movedSinceLastFrame;

    public int EntityId { get; private set; }

    public TilePosition Tile { get; private set; }

    public void Setup(EntitySnapshot snapshot)
    {
        EntityId = snapshot.EntityId;
        Name = $"Entity_{snapshot.EntityId}";
        var color = snapshot.Kind == EntityKind.Player ? PlayerColor : BotColor;
        var material = new StandardMaterial3D { AlbedoColor = color, Roughness = 0.6f };

        AddChild(new MeshInstance3D
        {
            Mesh = new CapsuleMesh { Radius = BodyRadius, Height = BodyHeight },
            Position = new Vector3(0f, BodyHeight / 2f, 0f),
            MaterialOverride = material,
        });

        // Small "nose" shows which way the entity faces.
        AddChild(new MeshInstance3D
        {
            Mesh = new BoxMesh { Size = new Vector3(0.15f, 0.15f, 0.25f) },
            Position = new Vector3(0f, BodyHeight * 0.75f, BodyRadius),
            MaterialOverride = material,
        });

        AddChild(new Label3D
        {
            Text = snapshot.Name,
            Position = new Vector3(0f, NameHeight, 0f),
            Billboard = BaseMaterial3D.BillboardModeEnum.Enabled,
            FontSize = 48,
            PixelSize = 0.006f,
            OutlineSize = 12,
            NoDepthTest = true,
        });
    }

    public void MoveTo(TilePosition tile, TilePosition? runVia = null)
    {
        // Several snapshots in one frame (the simulation catching up after a stall): finish
        // the previous step instantly, so the glide is always one legal tile and never cuts
        // a straight line through a wall corner.
        if (_movedSinceLastFrame)
            Position = _to;
        _movedSinceLastFrame = true;

        var target = TileSpace.Center(tile);
        bool snap = !_hasPosition || Tile.ChebyshevDistanceTo(tile) > SnapDistanceTiles;
        _from = snap ? target : Position;
        _via = snap || runVia is not { } via ? null : TileSpace.Center(via);
        _to = target;
        _elapsed = 0f;
        Tile = tile;
        _hasPosition = true;

        var direction = _to - (_via ?? _from);
        if (direction.LengthSquared() > 0.0001f)
            _targetYaw = Mathf.Atan2(direction.X, direction.Z);
        if (snap)
            Position = target;
    }

    public override void _Process(double delta)
    {
        _movedSinceLastFrame = false;
        if (!_hasPosition)
            return;

        float step = (float)delta;
        _elapsed += step;
        float t = Mathf.Clamp(_elapsed / (float)TickRules.TickDuration.TotalSeconds, 0f, 1f);
        Position = _via is { } via
            ? (t < 0.5f ? _from.Lerp(via, t * 2f) : via.Lerp(_to, (t * 2f) - 1f))
            : _from.Lerp(_to, t);
        Rotation = new Vector3(0f, Mathf.LerpAngle(Rotation.Y, _targetYaw, 1f - Mathf.Exp(-TurnSharpness * step)), 0f);
        AnimateWork(step);
    }

    /// <summary>Raised at the bottom of each tool swing, so the scene can play the matching sound.</summary>
    public event Action<EntityActivity>? ToolStrike;

    public EntityActivity Activity { get; private set; }

    public void SetActivity(EntityActivity activity, TilePosition? facing)
    {
        if (facing is { } target)
        {
            var direction = TileSpace.Center(target) - TileSpace.Center(Tile);
            _targetYaw = Mathf.Atan2(direction.X, direction.Z);
        }

        if (activity == Activity)
            return;
        Activity = activity;
        _swingTime = 0f;
        _hatchet ??= CreateTool(isPickaxe: false);
        _pickaxe ??= CreateTool(isPickaxe: true);
        _hatchet.Visible = activity == EntityActivity.Woodcutting;
        _pickaxe.Visible = activity == EntityActivity.Mining;
        _hatchet.RotationDegrees = Vector3.Zero;
        _pickaxe.RotationDegrees = Vector3.Zero;
        Scale = Vector3.One;
    }

    /// <summary>The tool in hand for the current activity (null when nothing is held).</summary>
    private Node3D? _tool => Activity switch
    {
        EntityActivity.Woodcutting => _hatchet,
        EntityActivity.Mining => _pickaxe,
        EntityActivity.Firemaking => _hatchet, // Only used as "something is happening"; hidden.
        _ => null,
    };

    private void AnimateWork(float step)
    {
        if (Activity == EntityActivity.Idle || _tool is null)
            return;

        float before = _swingTime;
        _swingTime += step;
        float phase = (_swingTime % SwingSeconds) / SwingSeconds;
        if (Activity == EntityActivity.Firemaking)
        {
            // Crouch and blow on the tinder.
            Scale = new Vector3(1f, 1f - (Mathf.Sin(phase * Mathf.Pi) * 0.08f), 1f);
            return;
        }

        // Raise slowly, strike fast: reads as effort from far away.
        float angle = phase < 0.7f ? Mathf.Lerp(0f, -120f, phase / 0.7f) : Mathf.Lerp(-120f, 10f, (phase - 0.7f) / 0.3f);
        _tool.RotationDegrees = new Vector3(angle, 0f, 0f);
        if (Mathf.FloorToInt(before / SwingSeconds) != Mathf.FloorToInt(_swingTime / SwingSeconds))
            ToolStrike?.Invoke(Activity);
    }

    /// <summary>Placeholder tools: a hatchet has a flat blade, a pickaxe a long pointed head across the handle.</summary>
    private Node3D CreateTool(bool isPickaxe)
    {
        var pivot = new Node3D { Position = new Vector3(0.28f, BodyHeight * 0.62f, 0.1f), Visible = false };
        pivot.AddChild(new MeshInstance3D
        {
            Mesh = new BoxMesh { Size = new Vector3(0.05f, 0.05f, 0.6f) },
            Position = new Vector3(0f, 0f, 0.3f),
            MaterialOverride = new StandardMaterial3D { AlbedoColor = ToolHandleColor },
        });
        pivot.AddChild(new MeshInstance3D
        {
            Mesh = isPickaxe
                ? new BoxMesh { Size = new Vector3(0.05f, 0.46f, 0.06f) }
                : new BoxMesh { Size = new Vector3(0.03f, 0.2f, 0.14f) },
            Position = isPickaxe ? new Vector3(0f, 0f, 0.58f) : new Vector3(0f, 0.08f, 0.55f),
            MaterialOverride = new StandardMaterial3D { AlbedoColor = ToolHeadColor },
        });
        AddChild(pivot);
        return pivot;
    }

    private const float SwingSeconds = 1.2f;
    private static readonly Color ToolHandleColor = new(0.72f, 0.62f, 0.45f);
    private static readonly Color ToolHeadColor = new(0.25f, 0.25f, 0.28f);
    private Node3D? _hatchet;
    private Node3D? _pickaxe;
    private float _swingTime;
}

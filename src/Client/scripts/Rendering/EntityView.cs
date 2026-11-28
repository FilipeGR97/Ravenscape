using Godot;
using Ravenscape.Shared.Protocol;
using Ravenscape.Shared.Rules;
using Ravenscape.Shared.World;

namespace Ravenscape.Client.Rendering;

/// <summary>
/// Placeholder body for a player or bot. The simulation moves it one tile per tick; this
/// view glides between those tiles over one tick so movement looks smooth, never ahead of the server.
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

    public void MoveTo(TilePosition tile)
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
        _to = target;
        _elapsed = 0f;
        Tile = tile;
        _hasPosition = true;

        var direction = _to - _from;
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
        Position = _from.Lerp(_to, t);
        Rotation = new Vector3(0f, Mathf.LerpAngle(Rotation.Y, _targetYaw, 1f - Mathf.Exp(-TurnSharpness * step)), 0f);
    }
}

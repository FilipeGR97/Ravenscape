using Godot;
using Ravenscape.Shared.Animation;
using Ravenscape.Shared.Protocol;
using Ravenscape.Shared.Rules;
using Ravenscape.Shared.World;

namespace Ravenscape.Client.Rendering;

/// <summary>
/// A player or bot on screen. The simulation moves it one tile per tick (two when running); this
/// view walks the tiles it was sent in order (<see cref="MovementTrack"/>), never ahead of the
/// server, turns the body at a limited speed and plays the two animation layers
/// (<see cref="CharacterAnimator"/>; docs/REFERENCIA_ANIMACAO.md). Decides nothing.
/// </summary>
public partial class EntityView : Node3D
{
    private const float NameHeight = 2.3f;

    /// <summary>How fast the body can turn, degrees per second: a half turn takes under half a second.</summary>
    private const float TurnDegreesPerSecond = 420f;

    /// <summary>Farther than this between two snapshots means a teleport or spawn: snap, do not glide.</summary>
    private const int SnapDistanceTiles = 2;

    private static readonly float TickSeconds = (float)TickRules.TickDuration.TotalSeconds;

    private readonly MovementTrack _track = new();
    private readonly CharacterAnimator _animator = new();
    private CharacterModel _model = null!;
    private HeldTools _tools = null!;
    private TilePosition? _facing;
    private float _bodyYaw;

    public int EntityId { get; private set; }

    public TilePosition Tile { get; private set; }

    public EntityActivity Activity { get; private set; }

    /// <summary>Raised when a tool hits its target in the swing, so the scene can play the matching sound.</summary>
    public event Action<EntityActivity>? ToolStrike;

    public void Setup(EntitySnapshot snapshot)
    {
        EntityId = snapshot.EntityId;
        Name = $"Entity_{snapshot.EntityId}";

        // Until characters are created and saved (Patch 4), bots get a stable look from their id.
        var look = snapshot.Kind == EntityKind.Player
            ? CharacterAppearance.Default
            : CharacterAppearance.Varied(snapshot.EntityId);
        _model = CharacterModel.Create(look);
        AddChild(_model);
        _tools = new HeldTools(_model.RightForearm);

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
        var target = Planar(tile);
        if (!_track.HasPosition || Tile.ChebyshevDistanceTo(tile) > SnapDistanceTiles)
            _track.Snap(target);
        else if (tile != Tile)
        {
            var steps = runVia is { } via ? new[] { Planar(via), target } : new[] { target };
            _track.Follow(steps, TickSeconds * MovementTrack.SmoothingTicks, running: runVia is not null);
        }

        Tile = tile;
        PlaceOnTrack();
    }

    public void SetActivity(EntityActivity activity, TilePosition? facing)
    {
        _facing = facing;
        if (activity == Activity)
            return;
        Activity = activity;
        _animator.SetAction(ActionClips.For(activity));
    }

    public override void _Process(double delta)
    {
        if (!_track.HasPosition)
            return;

        float dt = (float)delta;
        _track.Advance(dt);
        PlaceOnTrack();

        float before = _bodyYaw;
        if (TargetYaw() is { } target)
            _bodyYaw = Angles.StepTowards(_bodyYaw, target, Mathf.DegToRad(TurnDegreesPerSecond) * dt);
        float yawRate = dt > 0f ? Angles.Wrap(_bodyYaw - before) / dt : 0f;
        Rotation = new Vector3(0f, _bodyYaw, 0f);

        int impacts = _animator.Update(dt, _track.Speed, _track.Heading, _bodyYaw, yawRate, _track.IsRunning);
        _model.ApplyPose(_animator.Pose, _animator.HipsOffset);
        _tools.Show(_animator.HeldItem);
        if (impacts > 0)
            ToolStrike?.Invoke(Activity);
    }

    /// <summary>Face where the step goes; standing at work, face the tree or rock.</summary>
    private float? TargetYaw()
    {
        if (_track.Heading is { } heading)
            return heading;
        if (_facing is { } tile && tile != Tile)
            return Planar(Tile).YawTowards(Planar(tile));
        return null;
    }

    private void PlaceOnTrack() => Position = new Vector3(_track.Position.X, 0f, _track.Position.Z);

    private static PlanarPoint Planar(TilePosition tile)
    {
        var center = TileSpace.Center(tile);
        return new PlanarPoint(center.X, center.Z);
    }
}

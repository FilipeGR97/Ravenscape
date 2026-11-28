using Godot;
using Ravenscape.Client.CameraControl;
using Ravenscape.Client.Rendering;
using Ravenscape.Shared.Data;
using Ravenscape.Shared.Text;
using Ravenscape.Shared.World;

namespace Ravenscape.Client.UI;

/// <summary>
/// Top-right corner: minimap with the compass above-left and the orbs down its left side
/// (run now; life and special come with combat in Patch 4). Reads the camera, the entity views
/// and the destination marker every frame; sends nothing itself, only raises events.
/// </summary>
public partial class MapCluster : Control
{
    public const float Width = Minimap.Diameter + OrbColumnWidth;
    public const float Height = Minimap.Diameter + 8f;
    private const float OrbColumnWidth = 74f;

    private Minimap _minimap = null!;
    private Compass _compass = null!;
    private RunOrb _runOrb = null!;
    private EntityLayer? _entities;
    private OrbitCamera? _camera;
    private DestinationMarker? _marker;
    private int? _playerId;

    public event Action<TilePosition>? WalkRequested;

    public event Action<bool>? RunToggleRequested;

    public event Action? CompassClicked;

    public override void _Ready()
    {
        CustomMinimumSize = new Vector2(Width, Height);
        MouseFilter = MouseFilterEnum.Ignore;

        _minimap = new Minimap { Position = new Vector2(OrbColumnWidth, 0f) };
        _compass = new Compass { Position = new Vector2(OrbColumnWidth - 14f, -4f) };
        _runOrb = new RunOrb { Position = new Vector2(0f, Minimap.Diameter * 0.62f) };
        AddChild(_minimap);
        AddChild(_compass);
        AddChild(_runOrb);

        _minimap.WalkRequested += tile => WalkRequested?.Invoke(tile);
        _runOrb.RunToggleRequested += running => RunToggleRequested?.Invoke(running);
        _compass.Clicked += () => CompassClicked?.Invoke();
    }

    public void Configure(GameContent content)
    {
        _minimap.Configure(content);
        _runOrb.Configure(content.Texts);
        _compass.SetTooltip(content.Texts.Format(GameTextKeys.CompassTooltip));
    }

    /// <summary>Scene pieces the minimap follows. The player id arrives later, with the loaded game.</summary>
    public void Bind(EntityLayer entities, OrbitCamera camera, DestinationMarker marker)
    {
        _entities = entities;
        _camera = camera;
        _marker = marker;
    }

    public void SetPlayer(int playerEntityId) => _playerId = playerEntityId;

    public void ShowRunEnergy(int percent, bool running) => _runOrb.ShowEnergy(percent, running);

    public override void _Process(double delta)
    {
        if (_entities is null || _camera is null || _playerId is not int playerId
            || !_entities.TryGetView(playerId, out var player))
            return;

        var forward = _camera.GroundForward;
        var others = _entities.Views
            .Where(v => v.EntityId != playerId)
            .Select(v => new Vector2(v.Position.X, v.Position.Z));
        Vector2? flag = _marker?.Tile is { } tile ? new Vector2(tile.X + 0.5f, tile.Z + 0.5f) : null;
        _minimap.UpdateView(new Vector2(player.Position.X, player.Position.Z), forward, others, flag);
        _compass.SetViewForward(forward);
    }
}

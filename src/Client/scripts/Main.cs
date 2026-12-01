using Godot;
using Ravenscape.Client.Audio;
using Ravenscape.Client.CameraControl;
using Ravenscape.Client.Data;
using Ravenscape.Client.Diagnostics;
using Ravenscape.Client.Interaction;
using Ravenscape.Client.Networking;
using Ravenscape.Client.Rendering;
using Ravenscape.Client.UI;
using Ravenscape.Shared;
using Ravenscape.Shared.Data;
using Ravenscape.Shared.Items;
using Ravenscape.Shared.Protocol;
using Ravenscape.Shared.Protocol.Commands;
using Ravenscape.Shared.Protocol.Messages;
using Ravenscape.Shared.Rules;
using Ravenscape.Shared.Text;
using Ravenscape.Shared.World;

namespace Ravenscape.Client;

/// <summary>
/// Root of the main scene: wires connection, world view, camera, input, UI and sound.
/// Holds no game rules: clicks become requests, and only server messages change what is shown.
/// </summary>
public partial class Main : Node3D
{
    private static readonly Color RefusalColor = new(1f, 0.8f, 0.45f);

    private GameConnectionNode _connection = null!;
    private DebugHud _hud = null!;
    private GameUi _ui = null!;
    private WorldRenderer _world = null!;
    private EntityLayer _entities = null!;
    private ObjectLayer _objects = null!;
    private OrbitCamera _camera = null!;
    private TileClickPicker _picker = null!;
    private DestinationMarker _marker = null!;
    private SoundPlayer _sounds = null!;
    private AtmosphereController _atmosphere = null!;
    private GraphicsController _graphics = null!;
    private string? _currentRegionId;
    private GameContent? _content;
    private PlayerStateMessage? _playerState;
    private HashSet<TilePosition> _openDoors = new();
    private int? _playerEntityId;
    private bool _cameraFollowsPlayer;
    private TilePosition? _photoTile;
    private PlayerActions? _actions;

    public override void _Ready()
    {
        DisplayServer.WindowSetTitle(GameInfo.Name);
        _connection = GetNode<GameConnectionNode>("GameConnection");
        _hud = GetNode<DebugHud>("Hud/DebugHud");
        _ui = GetNode<GameUi>("Ui/GameUi");
        _world = GetNode<WorldRenderer>("World");
        _entities = GetNode<EntityLayer>("Entities");
        _objects = GetNode<ObjectLayer>("Objects");
        _camera = GetNode<OrbitCamera>("OrbitCamera");
        _picker = GetNode<TileClickPicker>("TileClickPicker");
        _marker = GetNode<DestinationMarker>("DestinationMarker");
        _sounds = GetNode<SoundPlayer>("Sounds");
        _atmosphere = new AtmosphereController();
        AddChild(_atmosphere);
        _graphics = new GraphicsController();
        AddChild(_graphics);

        _connection.MessageReceived += OnMessageReceived;
        _connection.ConnectionFailed += _hud.ShowError;
        _connection.SaveFailedOnExit += OnSaveFailedOnExit;
        _hud.SaveRequested += OnSaveRequested;
        _picker.TileClicked += OnTileClicked;
        _picker.HoverChanged += OnHoverChanged;
        _ui.InventorySlotClicked += OnInventorySlotClicked;
        _entities.ToolStrike += OnToolStrike;
        _ui.Map.Bind(_entities, _camera, _marker);
        _ui.Map.WalkRequested += OnMinimapWalk;
        _ui.Map.RunToggleRequested += OnRunToggle;
        _ui.Map.CompassClicked += _camera.FaceNorth;
        _graphics.Changed += OnGraphicsChanged;

        if (!TryLoadContent())
            return;
        _connection.Open();
    }

    public override void _ExitTree()
    {
        _connection.MessageReceived -= OnMessageReceived;
        _connection.ConnectionFailed -= _hud.ShowError;
        _connection.SaveFailedOnExit -= OnSaveFailedOnExit;
        _hud.SaveRequested -= OnSaveRequested;
        _picker.TileClicked -= OnTileClicked;
        _picker.HoverChanged -= OnHoverChanged;
        _ui.InventorySlotClicked -= OnInventorySlotClicked;
        _entities.ToolStrike -= OnToolStrike;
        _ui.Map.WalkRequested -= OnMinimapWalk;
        _ui.Map.RunToggleRequested -= OnRunToggle;
        _ui.Map.CompassClicked -= _camera.FaceNorth;
        _graphics.Changed -= OnGraphicsChanged;
    }

    private bool TryLoadContent()
    {
        try
        {
            // The client draws from its own copy of the data; the simulation loads and enforces its own.
            _content = GameContent.Load(DataPaths.DataDirectory, WorldRules.StartingMapId);
        }
        catch (GameDataException ex)
        {
            GD.PushError(ex.ToString());
            _hud.ShowError(ex.Message);
            return false;
        }

        _world.Build(_content.Map);
        _actions = new PlayerActions(_connection, _content, _objects, _marker, _ui);
        _graphics.Configure(GetNode<WorldEnvironment>("WorldEnvironment"), GetNode<DirectionalLight3D>("Sun"), _camera, _world);
        _picker.Configure(_camera.Camera, _content.Map.Collision, tile => Mathf.Max(_world.TileHeight(tile), _objects.HeightAt(tile)));
        _ui.Configure(_content);
        _atmosphere.Configure(_content, GetNode<WorldEnvironment>("WorldEnvironment"), GetNode<DirectionalLight3D>("Sun"));
        _atmosphere.SetAtmosphere(_content.Map.AtmosphereAt(_content.Map.PlayerSpawn));
        _camera.FocusOn(TileSpace.Center(_content.Map.PlayerSpawn));
        _photoTile = PhotoMode.Apply(_camera, new[] { GetNode<CanvasLayer>("Ui"), GetNode<CanvasLayer>("Hud"), GetNode<CanvasLayer>("PerformanceOverlay") });
        if (AnimationSheet.Requested && _photoTile is { } sheetTile)
            AddChild(AnimationSheet.Create(sheetTile));
        return true;
    }

    private string Text(string key, params (string Name, string Value)[] args) =>
        _content!.Texts.Format(key, args.ToDictionary(a => a.Name, a => a.Value));

    private void OnGraphicsChanged(GraphicsSettings preset) =>
        _ui.AddChatLine(Text(GameTextKeys.GraphicsChanged, ("preset", Text(GameTextKeys.GraphicsPreset(preset.Id)))));

    private void OnSaveRequested() => _connection.Send(new RequestSaveCommand());

    private void OnSaveFailedOnExit(string error) => _ui.AskToQuitWithoutSaving(error, _connection.Quit);

    private void OnTileClicked(TilePosition tile, bool examine) => _actions?.ClickTile(tile, examine);

    private void OnMinimapWalk(TilePosition tile) => _actions?.WalkTo(tile);

    private void OnRunToggle(bool running) => _connection.Send(new SetRunCommand(running));

    private void OnHoverChanged(TilePosition? tile) =>
        _ui.SetHoverText(tile is { } t && _content is not null ? WorldDescriptions.ActionText(_content, _objects, _openDoors, t) : null);

    private void OnInventorySlotClicked(int slot, bool examine, bool drop) =>
        _actions?.ClickInventorySlot(slot, examine, drop, _playerState?.Inventory.ElementAtOrDefault(slot));

    private void OnToolStrike(int entityId, EntityActivity activity)
    {
        if (entityId != _playerEntityId)
            return;
        // Striking the flint has no sound of its own yet (Patch 6 brings the fire sounds).
        if (activity == EntityActivity.Mining)
            _sounds.Play(SoundBank.Pick, -10f);
        else if (activity == EntityActivity.Woodcutting)
            _sounds.Play(SoundBank.Chop, -10f);
    }

    private void OnMessageReceived(ServerMessage message)
    {
        switch (message)
        {
            case GameLoadedMessage loaded:
                OnGameLoaded(loaded);
                break;
            case WorldStateMessage state:
                OnWorldState(state);
                break;
            case PlayerStateMessage player:
                _playerState = player;
                _ui.ShowPlayerState(player);
                break;
            case RunEnergyMessage run:
                _ui.Map.ShowRunEnergy(run.Percent, run.Running);
                break;
            case XpGainedMessage xp:
                OnXpGained(xp);
                break;
            case GameTextMessage text:
                _ui.AddChatLine(_content?.Texts.Format(text.Key, text.Args) ?? text.Key);
                if (text.Key == GameTextKeys.FireLit)
                    _sounds.Play(SoundBank.FireLit);
                break;
            case ActionRejectedMessage rejected:
                // A refused run does not stop the walk under way, so its flag stays.
                if (rejected.Reason != ActionRejection.NotEnoughRunEnergy)
                    _marker.HideMarker();
                _ui.AddChatLine(Text(GameTextKeys.Rejected(rejected.Reason)), RefusalColor);
                break;
            case SaveResultMessage saveResult:
                _hud.ShowSaveResult(saveResult);
                break;
            case SimulationFaultedMessage faulted:
                _hud.ShowError(faulted.Error);
                break;
            default:
                GD.PushWarning($"Unhandled server message: {message.GetType().Name}");
                break;
        }
    }

    private void OnGameLoaded(GameLoadedMessage loaded)
    {
        _playerEntityId = loaded.PlayerEntityId;
        _ui.Map.SetPlayer(loaded.PlayerEntityId);
        if (_content is not null && loaded.MapId != _content.Map.Id)
            _hud.ShowError($"O mapa do cliente ({_content.Map.Id}) é diferente do mapa da simulação ({loaded.MapId}).");
        else
            _hud.ShowLoaded(loaded);
    }

    /// <summary>Light, fog and sky follow the region the player is in; its name shows on entering.</summary>
    private void UpdateRegion(TilePosition tile)
    {
        if (_content is null)
            return;
        _atmosphere.SetAtmosphere(_content.Map.AtmosphereAt(tile));

        var region = _content.Map.RegionAt(tile);
        string regionId = region?.Id ?? string.Empty;
        if (regionId == _currentRegionId)
            return;
        bool firstUpdate = _currentRegionId is null;
        _currentRegionId = regionId;
        if (region is not null && !firstUpdate)
            _ui.ShowRegionName(region.Name);
    }

    private void OnXpGained(XpGainedMessage xp)
    {
        string skillName = _content?.Skills.TryGet(xp.SkillId, out var skill) == true ? skill.Name : xp.SkillId;
        _ui.ShowXpGain(skillName, xp.Amount, xp.NewLevel);
        _sounds.Play(xp.NewLevel is null ? SoundBank.Gain : SoundBank.LevelUp, xp.NewLevel is null ? -14f : -4f);
    }

    private void OnWorldState(WorldStateMessage state)
    {
        _entities.Apply(state.Entities);
        _objects.Apply(state.Objects);
        _openDoors = state.OpenDoors.ToHashSet();
        _world.SetOpenDoors(state.OpenDoors);
        if (_picker.Hovered is { } hovered)
            _ui.RefreshHoverText(WorldDescriptions.ActionText(_content!, _objects, _openDoors, hovered)); // A tree may have become a stump under a still mouse.
        _hud.ShowTick(state.WorldTick);

        if (_playerEntityId is not int playerId || !_entities.TryGetView(playerId, out var player))
            return;

        if (!_cameraFollowsPlayer)
        {
            _camera.Follow(player);
            _cameraFollowsPlayer = true;
        }

        _hud.ShowPosition(player.Tile);
        UpdateRegion(_photoTile ?? player.Tile); // Photo mode lights the photographed place.
        _world.UpdateRoofs(player.Tile);
        _actions?.TrackPlayer(player.Tile);
    }
}

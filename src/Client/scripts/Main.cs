using Ravenscape.Shared.Data;
using Godot;
using Ravenscape.Client.CameraControl;
using Ravenscape.Client.Data;
using Ravenscape.Client.Interaction;
using Ravenscape.Client.Networking;
using Ravenscape.Client.Rendering;
using Ravenscape.Client.UI;
using Ravenscape.Shared;
using Ravenscape.Shared.Protocol;
using Ravenscape.Shared.Protocol.Commands;
using Ravenscape.Shared.Protocol.Messages;
using Ravenscape.Shared.Rules;
using Ravenscape.Shared.World;

namespace Ravenscape.Client;

/// <summary>
/// Root of the main scene: wires connection, world view, camera, input and HUD.
/// Holds no game rules: clicks become requests, and only server messages change what is shown.
/// </summary>
public partial class Main : Node3D
{
    private const int StillTicksToHideMarker = 2;

    private GameConnectionNode _connection = null!;
    private DebugHud _hud = null!;
    private WorldRenderer _world = null!;
    private EntityLayer _entities = null!;
    private OrbitCamera _camera = null!;
    private TileClickPicker _picker = null!;
    private DestinationMarker _marker = null!;
    private WorldMap? _map;
    private int? _playerEntityId;
    private bool _cameraFollowsPlayer;
    private TilePosition? _lastPlayerTile;
    private int _stillTicks;

    public override void _Ready()
    {
        DisplayServer.WindowSetTitle(GameInfo.Name);
        _connection = GetNode<GameConnectionNode>("GameConnection");
        _hud = GetNode<DebugHud>("Hud/DebugHud");
        _world = GetNode<WorldRenderer>("World");
        _entities = GetNode<EntityLayer>("Entities");
        _camera = GetNode<OrbitCamera>("OrbitCamera");
        _picker = GetNode<TileClickPicker>("TileClickPicker");
        _marker = GetNode<DestinationMarker>("DestinationMarker");

        _connection.MessageReceived += OnMessageReceived;
        _connection.ConnectionFailed += _hud.ShowError;
        _hud.SaveRequested += OnSaveRequested;
        _picker.TileClicked += OnTileClicked;

        if (!TryLoadMap())
            return;
        _connection.Open();
    }

    public override void _ExitTree()
    {
        _connection.MessageReceived -= OnMessageReceived;
        _connection.ConnectionFailed -= _hud.ShowError;
        _hud.SaveRequested -= OnSaveRequested;
        _picker.TileClicked -= OnTileClicked;
    }

    private bool TryLoadMap()
    {
        try
        {
            // The client draws from its own copy of the map; the simulation loads and enforces its own.
            _map = WorldMapLoader.Load(WorldPaths.MapFile(DataPaths.DataDirectory, WorldRules.StartingMapId));
        }
        catch (GameDataException ex)
        {
            GD.PushError(ex.ToString());
            _hud.ShowError(ex.Message);
            return false;
        }

        _world.Build(_map);
        _picker.Configure(_camera.Camera, _world);
        _camera.FocusOn(TileSpace.Center(_map.PlayerSpawn));
        return true;
    }

    private void OnSaveRequested() => _connection.Send(new RequestSaveCommand());

    private void OnTileClicked(TilePosition tile, TileKind kind)
    {
        // A snapshot from before this click must not count toward "player stopped".
        _stillTicks = 0;
        if (kind == TileKind.Door)
        {
            _marker.HideMarker();
            _connection.Send(new InteractDoorCommand(tile));
            return;
        }

        _marker.ShowAt(tile);
        _connection.Send(new MoveToCommand(tile));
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
            case ActionRejectedMessage rejected:
                _marker.HideMarker();
                _hud.ShowRejection(rejected.Reason);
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
        if (_map is not null && loaded.MapId != _map.Id)
            _hud.ShowError($"O mapa do cliente ({_map.Id}) é diferente do mapa da simulação ({loaded.MapId}).");
        else
            _hud.ShowLoaded(loaded);
    }

    private void OnWorldState(WorldStateMessage state)
    {
        _entities.Apply(state.Entities);
        _world.SetOpenDoors(state.OpenDoors);
        _hud.ShowTick(state.WorldTick);

        if (_playerEntityId is not int playerId || !_entities.TryGetView(playerId, out var player))
            return;

        if (!_cameraFollowsPlayer)
        {
            _camera.Follow(player);
            _cameraFollowsPlayer = true;
        }

        _hud.ShowPosition(player.Tile);
        _stillTicks = player.Tile == _lastPlayerTile ? _stillTicks + 1 : 0;
        _lastPlayerTile = player.Tile;

        // Arrived, or stopped short (wall target, blocked path): either way the walk is over.
        if (_marker.Tile == player.Tile || _stillTicks >= StillTicksToHideMarker)
            _marker.HideMarker();
    }
}

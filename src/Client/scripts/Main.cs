using Godot;
using Ravenscape.Client.Networking;
using Ravenscape.Client.UI;
using Ravenscape.Shared;
using Ravenscape.Shared.Protocol;
using Ravenscape.Shared.Protocol.Commands;
using Ravenscape.Shared.Protocol.Messages;

namespace Ravenscape.Client;

/// <summary>Root of the main scene: wires the connection to the UI. Holds no game rules.</summary>
public partial class Main : Control
{
    private GameConnectionNode _connection = null!;
    private DebugHud _hud = null!;

    public override void _Ready()
    {
        DisplayServer.WindowSetTitle(GameInfo.Name);
        _connection = GetNode<GameConnectionNode>("GameConnection");
        _hud = GetNode<DebugHud>("DebugHud");

        _connection.MessageReceived += OnMessageReceived;
        _connection.ConnectionFailed += _hud.ShowError;
        _hud.SaveRequested += OnSaveRequested;

        _connection.Open();
    }

    public override void _ExitTree()
    {
        _connection.MessageReceived -= OnMessageReceived;
        _connection.ConnectionFailed -= _hud.ShowError;
        _hud.SaveRequested -= OnSaveRequested;
    }

    private void OnSaveRequested() => _connection.Send(new RequestSaveCommand());

    private void OnMessageReceived(ServerMessage message)
    {
        switch (message)
        {
            case GameLoadedMessage loaded:
                _hud.ShowLoaded(loaded);
                break;
            case WorldStateMessage state:
                _hud.ShowTick(state.WorldTick);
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
}

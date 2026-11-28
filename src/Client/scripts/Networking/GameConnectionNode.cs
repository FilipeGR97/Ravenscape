using Godot;
using Ravenscape.Client.Data;
using Ravenscape.Client.Logging;
using Ravenscape.Server.Core;
using Ravenscape.Server.Persistence;
using Ravenscape.Shared.Protocol;

namespace Ravenscape.Client.Networking;

/// <summary>
/// Owns the client's <see cref="IGameConnection"/> and delivers server messages on the main thread.
/// This is the only place that knows the connection is local; swapping in a network
/// connection in the online phase changes this file and nothing else in the client.
/// </summary>
public partial class GameConnectionNode : Node
{
    private const string SaveFilePath = "user://saves/ravenscape.db";

    private readonly List<ServerMessage> _received = new();
    private IGameConnection? _connection;

    public event Action<ServerMessage>? MessageReceived;

    public event Action<string>? ConnectionFailed;

    public void Open()
    {
        if (_connection is not null)
            return;

        string savePath = ProjectSettings.GlobalizePath(SaveFilePath);
        var connection = LocalGameConnection.CreateWithSaveFile(savePath, DataPaths.DataDirectory, new GodotGameLogger());
        try
        {
            connection.Connect();
            _connection = connection;
            GD.Print($"Simulation started. Save file: {savePath}");
        }
        catch (PersistenceException ex)
        {
            connection.Dispose();
            GD.PushError($"Could not open the save. The file was left untouched. {ex}");
            ConnectionFailed?.Invoke(ex.Message);
        }
        catch (Exception ex)
        {
            // E.g. the native SQLite library failing to load. Shown to the player instead of a frozen screen.
            connection.Dispose();
            GD.PushError($"Simulation failed to start. {ex}");
            ConnectionFailed?.Invoke($"Falha inesperada ao iniciar: {ex.Message}");
        }
    }

    public void Send(ClientCommand command)
    {
        if (_connection is null)
        {
            GD.PushWarning($"{command.GetType().Name} not sent: no connection.");
            return;
        }

        _connection.Send(command);
    }

    public override void _Process(double delta)
    {
        if (_connection is null)
            return;

        _received.Clear();
        _connection.ReceiveMessages(_received);
        foreach (var message in _received)
            MessageReceived?.Invoke(message);
    }

    public override void _Notification(int what)
    {
        // Save before the window closes, not only when the node is freed.
        if (what == NotificationWMCloseRequest)
            Close();
    }

    public override void _ExitTree() => Close();

    private void Close()
    {
        _connection?.Dispose();
        _connection = null;
    }
}

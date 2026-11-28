using Godot;
using Ravenscape.Client.Data;
using Ravenscape.Client.Logging;
using Ravenscape.Server.Core;
using Ravenscape.Server.Persistence;
using Ravenscape.Shared.Protocol;
using Ravenscape.Shared.Protocol.Commands;
using Ravenscape.Shared.Protocol.Messages;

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
    private bool _closing;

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
        {
            MessageReceived?.Invoke(message);
            if (_closing && message is SaveResultMessage result)
                OnSaveResultWhileClosing(result);
        }
    }

    /// <summary>
    /// The save before closing failed. The game keeps running until the player decides;
    /// call <see cref="Quit"/> to close anyway.
    /// </summary>
    public event Action<string>? SaveFailedOnExit;

    public override void _Ready()
    {
        // Closing is handled here, so a failed final save can be shown before the window goes away.
        GetTree().AutoAcceptQuit = false;
    }

    public override void _Notification(int what)
    {
        if (what != NotificationWMCloseRequest)
            return;

        if (_connection is not { IsConnected: true })
        {
            Quit();
            return;
        }

        // Save while the simulation is still running, so a failure can be retried without losing anything.
        _closing = true;
        _connection.Send(new RequestSaveCommand());
    }

    /// <summary>Disconnects (one more save) and closes the game.</summary>
    public void Quit()
    {
        Close();
        GetTree().Quit();
    }

    public override void _ExitTree() => Close();

    private void OnSaveResultWhileClosing(SaveResultMessage result)
    {
        _closing = false;
        if (result.Success)
        {
            Quit();
            return;
        }

        GD.PushError($"Save before closing failed: {result.Error}");
        SaveFailedOnExit?.Invoke(result.Error ?? string.Empty);
    }

    private void Close()
    {
        _connection?.Dispose();
        _connection = null;
    }
}

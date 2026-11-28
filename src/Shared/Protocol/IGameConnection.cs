namespace Ravenscape.Shared.Protocol;

/// <summary>
/// The only way the client talks to the simulation. Offline it is backed by an
/// embedded simulation; in the online phase a network implementation replaces it
/// without touching the client or the simulation.
/// </summary>
public interface IGameConnection : IDisposable
{
    bool IsConnected { get; }

    void Connect();

    void Send(ClientCommand command);

    /// <summary>Moves every pending server message into <paramref name="buffer"/>.</summary>
    /// <returns>How many messages were added.</returns>
    int ReceiveMessages(ICollection<ServerMessage> buffer);
}

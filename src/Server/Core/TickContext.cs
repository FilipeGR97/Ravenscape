using Ravenscape.Server.World;
using Ravenscape.Shared.Protocol;

namespace Ravenscape.Server.Core;

/// <summary>Everything a system may read or produce during one tick.</summary>
public sealed class TickContext
{
    private readonly List<ServerMessage> _outbound = new();

    public TickContext(WorldState world, IReadOnlyList<ClientCommand> commands)
    {
        World = world ?? throw new ArgumentNullException(nameof(world));
        Commands = commands ?? throw new ArgumentNullException(nameof(commands));
    }

    public WorldState World { get; }

    public long Tick => World.CurrentTick;

    /// <summary>Commands accepted in the inputs stage of this tick.</summary>
    public IReadOnlyList<ClientCommand> Commands { get; }

    public IReadOnlyList<ServerMessage> Outbound => _outbound;

    public void Emit(ServerMessage message)
    {
        ArgumentNullException.ThrowIfNull(message);
        _outbound.Add(message);
    }
}

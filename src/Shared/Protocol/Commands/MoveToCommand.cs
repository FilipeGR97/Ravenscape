using Ravenscape.Shared.World;

namespace Ravenscape.Shared.Protocol.Commands;

/// <summary>The player clicked the ground. The simulation decides whether and how to get there.</summary>
public sealed record MoveToCommand(TilePosition Target) : ClientCommand;

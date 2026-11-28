using Ravenscape.Shared.World;

namespace Ravenscape.Shared.Protocol.Commands;

/// <summary>The player clicked a door: walk next to it, then open or close it.</summary>
public sealed record InteractDoorCommand(TilePosition Door) : ClientCommand;

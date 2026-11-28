using Ravenscape.Shared.World;

namespace Ravenscape.Shared.Protocol.Commands;

/// <summary>The player clicked a tree or rock: walk to it and keep gathering until told otherwise.</summary>
public sealed record GatherCommand(TilePosition Target) : ClientCommand;

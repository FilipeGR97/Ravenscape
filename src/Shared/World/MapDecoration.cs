namespace Ravenscape.Shared.World;

/// <summary>
/// A decoration on a wall tile (see <see cref="DecorationKinds"/>). <paramref name="Facing"/> is the
/// side it shows on: the walkable neighbour a wall torch hangs towards.
/// </summary>
public sealed record MapDecoration(string Kind, TilePosition Position, Direction Facing);

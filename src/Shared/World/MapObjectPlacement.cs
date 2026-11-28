namespace Ravenscape.Shared.World;

/// <summary>A world object placed by the map file, e.g. a tree or a rock. <see cref="TypeId"/> points to a definition in data/.</summary>
public sealed record MapObjectPlacement(string TypeId, TilePosition Position);

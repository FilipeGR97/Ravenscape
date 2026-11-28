namespace Ravenscape.Shared.World;

/// <summary>
/// A named rectangle of the world (city, forest, wilderness...) with its atmosphere profile.
/// Later regions in the map file win where they overlap.
/// </summary>
public sealed record MapRegion(string Id, string Name, string Atmosphere, int X, int Z, int Width, int Height, bool Wilderness)
{
    public bool Contains(TilePosition tile) =>
        tile.X >= X && tile.Z >= Z && tile.X < X + Width && tile.Z < Z + Height;
}

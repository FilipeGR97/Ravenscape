namespace Ravenscape.Shared.World;

/// <summary>
/// Deterministic noise per tile, for looks that must be the same every run (tree turn, grass spot,
/// stone pattern). Visual only, never game rules.
/// </summary>
public static class TileNoise
{
    private const float OneOver2Pow24 = 1f / 16777216f;

    /// <summary>A value in [0, 1), never 1: safe to multiply by a count and use as an index.</summary>
    public static float At(int x, int z, int salt)
    {
        uint h = (uint)(x * 374761393) ^ (uint)(z * 668265263) ^ (uint)(salt * 2246822519);
        h = (h ^ (h >> 13)) * 1274126177u;
        h ^= h >> 16;
        // A float holds 24 bits exactly; dividing all 32 by 2^32 can round up to 1.0.
        return (h >> 8) * OneOver2Pow24;
    }

    public static float At(TilePosition tile, int salt) => At(tile.X, tile.Z, salt);

    /// <summary>The top value the noise can return, for tests and index math.</summary>
    public static float Max => (uint.MaxValue >> 8) * OneOver2Pow24;
}

namespace Ravenscape.Shared.World;

/// <summary>Ground type of every tile, read from the same map rows as the collision.</summary>
public sealed class GroundMap
{
    private readonly GroundKind[] _ground;

    public GroundMap(int width, int height, GroundKind[] ground)
    {
        ArgumentNullException.ThrowIfNull(ground);
        if (ground.Length != width * height)
            throw new ArgumentException($"Expected {width * height} ground tiles, got {ground.Length}.", nameof(ground));
        Width = width;
        Height = height;
        _ground = (GroundKind[])ground.Clone();
    }

    public int Width { get; }

    public int Height { get; }

    public static GroundMap Uniform(int width, int height, GroundKind kind) =>
        new(width, height, Enumerable.Repeat(kind, width * height).ToArray());

    public GroundKind At(TilePosition tile) =>
        tile.X >= 0 && tile.Z >= 0 && tile.X < Width && tile.Z < Height ? _ground[(tile.Z * Width) + tile.X] : GroundKind.Grass;
}

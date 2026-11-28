using Godot;
using Ravenscape.Client.Rendering;
using Ravenscape.Shared.Data;
using Ravenscape.Shared.Items;
using Ravenscape.Shared.World;

namespace Ravenscape.Client.UI;

/// <summary>
/// Paints the whole map once, seen from above, for the minimap: ground colours, water, walls in
/// light stone, doors in red, and a small dot for each tree or rock so forests and quarries read.
/// </summary>
public static class MinimapImage
{
    /// <summary>Pixels per tile. Enough for dots inside a tile while the whole map stays small.</summary>
    public const int PixelsPerTile = 4;

    private const float GroundShade = 0.82f;
    private static readonly Color WaterColor = new(0.18f, 0.38f, 0.62f);
    private static readonly Color WallColor = new(0.88f, 0.86f, 0.80f);
    private static readonly Color DoorColor = new(0.78f, 0.16f, 0.10f);
    private static readonly Color TreeColor = new(0.12f, 0.30f, 0.10f);
    private static readonly Color RockColor = new(0.42f, 0.38f, 0.34f);

    public static ImageTexture Build(GameContent content)
    {
        ArgumentNullException.ThrowIfNull(content);
        var map = content.Map;
        int width = map.Collision.Width;
        int height = map.Collision.Height;
        var image = Image.CreateEmpty(width * PixelsPerTile, height * PixelsPerTile, false, Image.Format.Rgb8);

        for (int z = 0; z < height; z++)
        {
            for (int x = 0; x < width; x++)
                FillTile(image, x, z, TileColor(map, new TilePosition(x, z)));
        }

        foreach (var placed in map.Objects)
        {
            bool isTree = content.ResourceNodes.TryGet(placed.TypeId, out var node) && node.Tool == ToolKind.Hatchet;
            DrawDot(image, placed.Position, isTree ? TreeColor : RockColor);
        }

        return ImageTexture.CreateFromImage(image);
    }

    private static Color TileColor(WorldMap map, TilePosition tile) => map.Collision.GetTile(tile) switch
    {
        TileKind.Water => WaterColor,
        TileKind.Wall => WallColor,
        TileKind.Door => DoorColor,
        _ => TerrainBuilder.ColorOf(map.Ground.At(tile)) * GroundShade,
    };

    private static void FillTile(Image image, int x, int z, Color color)
    {
        for (int py = 0; py < PixelsPerTile; py++)
        {
            for (int px = 0; px < PixelsPerTile; px++)
                image.SetPixel((x * PixelsPerTile) + px, (z * PixelsPerTile) + py, color);
        }
    }

    /// <summary>A 2×2 dot in the middle of the tile.</summary>
    private static void DrawDot(Image image, TilePosition tile, Color color)
    {
        int start = (PixelsPerTile / 2) - 1;
        for (int py = start; py < start + 2; py++)
        {
            for (int px = start; px < start + 2; px++)
                image.SetPixel((tile.X * PixelsPerTile) + px, (tile.Z * PixelsPerTile) + py, color);
        }
    }
}

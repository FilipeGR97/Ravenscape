using Godot;
using Ravenscape.Shared.World;

namespace Ravenscape.Client.Rendering;

/// <summary>
/// One mesh for all the water, a flat surface over every water tile. Each corner carries its
/// distance to the bank (from <see cref="WaterDepthMap"/>) in the vertex colour, which
/// <see cref="WaterMaterial"/> turns into shore foam and depth. The sunken riverbed shows through.
/// </summary>
public static class WaterBuilder
{
    public const float WaterLevel = -0.15f;

    /// <summary>Past this many tiles from the bank the water is simply deep.</summary>
    private const int MaxDistance = 4;

    public static MeshInstance3D Build(CollisionMap collision)
    {
        ArgumentNullException.ThrowIfNull(collision);
        var view = new MeshInstance3D
        {
            Name = "Water",
            CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
            MaterialOverride = WaterMaterial.Create(MaxDistance),
        };

        var tiles = collision.FindTiles(TileKind.Water).ToList();
        if (tiles.Count == 0)
            return view;

        var depth = new WaterDepthMap(collision, MaxDistance);
        var surface = new SurfaceTool();
        surface.Begin(Mesh.PrimitiveType.Triangles);
        foreach (var tile in tiles)
        {
            // Same winding as the ground: two triangles split along the north-east diagonal.
            AddCorner(surface, depth, tile.X, tile.Z);
            AddCorner(surface, depth, tile.X + 1, tile.Z);
            AddCorner(surface, depth, tile.X, tile.Z + 1);
            AddCorner(surface, depth, tile.X + 1, tile.Z);
            AddCorner(surface, depth, tile.X + 1, tile.Z + 1);
            AddCorner(surface, depth, tile.X, tile.Z + 1);
        }

        surface.Index();
        view.Mesh = surface.Commit();
        return view;
    }

    private static void AddCorner(SurfaceTool surface, WaterDepthMap depth, int x, int z)
    {
        surface.SetColor(new Color(depth.CornerDistance(x, z) / (float)MaxDistance, 0f, 0f));
        surface.SetNormal(Vector3.Up);
        surface.AddVertex(new Vector3(x, WaterLevel, z));
    }
}

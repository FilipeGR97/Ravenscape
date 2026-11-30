using Godot;
using Ravenscape.Shared.World;

namespace Ravenscape.Client.Rendering;

/// <summary>
/// One building on screen: the ground floor (always shown) and everything above it (upper storey,
/// roof, chimney), which hides while the player stands inside so the interior stays visible.
/// Two draw calls per building. Visual only: walls and doors still come from the collision grid.
/// </summary>
public partial class BuildingView : Node3D
{
    private const float Wobble = 0.025f;

    private static readonly Material SharedMaterial = new StandardMaterial3D
    {
        VertexColorUseAsAlbedo = true,
        VertexColorIsSrgb = true,
        Roughness = 0.9f,
    };

    private BuildingFootprint _footprint = null!;
    private RoofProfile _roof = null!;
    private MeshInstance3D _upper = null!;

    public bool RoofShown => _upper.Visible;

    public static BuildingView Create(BuildingFootprint footprint, CollisionMap collision)
    {
        var plan = new BuildingPlan(footprint, collision);
        var lower = new PartList();
        BuildingWalls.Build(plan, lower);
        var upper = new PartList();
        var roof = BuildingRoofs.Build(plan, upper);

        var view = new BuildingView
        {
            Name = $"Building_{footprint.X}_{footprint.Z}",
            Position = new Vector3(footprint.X, 0f, footprint.Z),
            _footprint = footprint,
            _roof = roof,
            _upper = new MeshInstance3D { Mesh = MeshMerger.MergeFlat(upper.Parts, Wobble, SharedMaterial) },
        };
        view.AddChild(new MeshInstance3D { Mesh = MeshMerger.MergeFlat(lower.Parts, Wobble, SharedMaterial) });
        view.AddChild(view._upper);
        return view;
    }

    /// <summary>Walls, doors and the floor inside: the tiles the roof covers.</summary>
    public bool Covers(TilePosition tile) =>
        tile.X >= _footprint.X && tile.X < _footprint.X + _footprint.Width
        && tile.Z >= _footprint.Z && tile.Z < _footprint.Z + _footprint.Height;

    public void ShowRoof(bool shown) => _upper.Visible = shown;

    /// <summary>Height of the roof's outer surface over a covered tile (for mouse picking).</summary>
    public float RoofHeightAt(TilePosition tile) =>
        _roof.HeightAt(new Vector2(tile.X - _footprint.X + 0.5f, tile.Z - _footprint.Z + 0.5f));
}

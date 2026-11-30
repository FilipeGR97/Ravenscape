using Godot;

namespace Ravenscape.Client.Rendering;

/// <summary>
/// Which mesh each tree or rock state uses, and how tall it is for mouse picking. Meshes are built
/// once and shared by every copy on the map. Provisional procedural art (ADR 0005), replaced by real
/// models after the Patch 2.5 quality gate.
/// </summary>
public static class ResourceVisuals
{
    public const string StumpKey = "stump";
    public const string SpentRockKey = "rock_depleted";

    private static readonly Dictionary<string, ArrayMesh> Meshes = new();
    private static readonly Material SolidMaterial = new StandardMaterial3D
    {
        VertexColorUseAsAlbedo = true,
        VertexColorIsSrgb = true,
        Roughness = 0.92f,
    };

    private static ShaderMaterial? _foliageMaterial;

    /// <summary>Tree crowns sway in the wind; presets may turn it down to 0.</summary>
    public static ShaderMaterial FoliageMaterial => _foliageMaterial ??= WindMaterial.Create();

    /// <summary>Clickable height of the object, used to pick what the mouse is over.</summary>
    public static float HeightOf(string typeId, bool depleted) => typeId switch
    {
        _ when depleted && IsTree(typeId) => 0.5f,
        _ when IsTree(typeId) => 3.5f,
        _ when depleted => 0.5f,
        _ => 0.9f,
    };

    /// <summary>The visual a resource state shows. Every felled tree shares the stump, every spent rock the bare stone.</summary>
    public static string VisualKey(string typeId, bool depleted) => (IsTree(typeId), depleted) switch
    {
        (true, true) => StumpKey,
        (false, true) => SpentRockKey,
        _ => typeId,
    };

    public static ArrayMesh MeshFor(string visualKey)
    {
        if (Meshes.TryGetValue(visualKey, out var cached))
            return cached;

        var mesh = visualKey switch
        {
            "tree_pine" => MeshMerger.MergeFlat(ResourceShapes.Pine(), 0.03f, FoliageMaterial),
            "tree_ash" => MeshMerger.MergeFlat(ResourceShapes.Ash(), 0.05f, FoliageMaterial),
            "tree_red_cedar" => MeshMerger.MergeFlat(ResourceShapes.RedCedar(), 0.03f, FoliageMaterial),
            StumpKey => MeshMerger.MergeFlat(ResourceShapes.Stump(), 0.02f, SolidMaterial),
            SpentRockKey => MeshMerger.MergeFlat(ResourceShapes.Rock(visualKey, depleted: true), 0.06f, SolidMaterial),
            // A tree with no shape yet stands as a stump rather than vanishing.
            _ when IsTree(visualKey) => MeshFor(StumpKey),
            _ => MeshMerger.MergeFlat(ResourceShapes.Rock(visualKey, depleted: false), 0.07f, SolidMaterial),
        };
        Meshes[visualKey] = mesh;
        return mesh;
    }

    private static bool IsTree(string typeId) => typeId.StartsWith("tree_", StringComparison.Ordinal);
}

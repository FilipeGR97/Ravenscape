using Godot;
using Ravenscape.Shared.World;

namespace Ravenscape.Client.Rendering;

/// <summary>
/// Draws every tree and rock with MultiMesh: the map is cut into 32×32-tile chunks and each chunk
/// has one MultiMesh per visual (pine, ash, stump, copper rock...). A chunk far off screen is culled
/// as a whole, and a forest costs a handful of draw calls instead of one per tree part. When a tree
/// falls only its chunk is rebuilt.
/// </summary>
public partial class ResourceInstancer : Node3D
{
    public const int ChunkSize = 32;

    private const float MinScale = 0.88f;
    private const float MaxScale = 1.12f;
    private const float TintRange = 0.07f;

    private readonly Dictionary<Vector2I, Dictionary<TilePosition, string>> _chunks = new();
    private readonly Dictionary<Vector2I, List<MultiMeshInstance3D>> _views = new();
    private readonly HashSet<Vector2I> _dirty = new();

    public void Set(TilePosition tile, string visualKey)
    {
        var chunk = ChunkOf(tile);
        if (!_chunks.TryGetValue(chunk, out var members))
            _chunks[chunk] = members = new Dictionary<TilePosition, string>();
        members[tile] = visualKey;
        _dirty.Add(chunk);
    }

    public void Remove(TilePosition tile)
    {
        var chunk = ChunkOf(tile);
        if (_chunks.TryGetValue(chunk, out var members) && members.Remove(tile))
            _dirty.Add(chunk);
    }

    /// <summary>Rebuilds the chunks touched since the last call. Called once per snapshot.</summary>
    public void Flush()
    {
        foreach (var chunk in _dirty)
            Rebuild(chunk);
        _dirty.Clear();
    }

    private void Rebuild(Vector2I chunk)
    {
        if (_views.Remove(chunk, out var old))
        {
            foreach (var view in old)
                view.QueueFree();
        }

        if (!_chunks.TryGetValue(chunk, out var members) || members.Count == 0)
            return;

        var views = new List<MultiMeshInstance3D>();
        foreach (var group in members.GroupBy(pair => pair.Value))
        {
            var tiles = group.Select(pair => pair.Key).ToList();
            var view = new MultiMeshInstance3D { Multimesh = BuildMultiMesh(ResourceVisuals.MeshFor(group.Key), tiles) };
            AddChild(view);
            views.Add(view);
        }

        _views[chunk] = views;
    }

    private static MultiMesh BuildMultiMesh(Mesh mesh, List<TilePosition> tiles)
    {
        // UseColors must be set before InstanceCount, or Godot allocates no colour buffer.
        var multiMesh = new MultiMesh
        {
            TransformFormat = MultiMesh.TransformFormatEnum.Transform3D,
            UseColors = true,
            Mesh = mesh,
        };
        multiMesh.InstanceCount = tiles.Count;
        for (int i = 0; i < tiles.Count; i++)
        {
            var tile = tiles[i];
            // Fixed per tile: the forest looks the same every run, but no two neighbours match.
            float yaw = Hash(tile, 1) * Mathf.Tau;
            float scale = Mathf.Lerp(MinScale, MaxScale, Hash(tile, 2));
            float tint = 1f + ((Hash(tile, 3) - 0.5f) * 2f * TintRange);
            var basis = new Basis(Vector3.Up, yaw).Scaled(new Vector3(scale, scale, scale));
            multiMesh.SetInstanceTransform(i, new Transform3D(basis, TileSpace.Center(tile)));
            multiMesh.SetInstanceColor(i, new Color(tint, tint, tint));
        }

        return multiMesh;
    }

    private static Vector2I ChunkOf(TilePosition tile) =>
        new(Mathf.FloorToInt(tile.X / (float)ChunkSize), Mathf.FloorToInt(tile.Z / (float)ChunkSize));

    /// <summary>Deterministic noise in [0, 1).</summary>
    private static float Hash(TilePosition tile, int salt)
    {
        uint h = (uint)(tile.X * 374761393) ^ (uint)(tile.Z * 668265263) ^ (uint)(salt * 2246822519);
        h = (h ^ (h >> 13)) * 1274126177u;
        return (h ^ (h >> 16)) / ((float)uint.MaxValue + 1f);
    }
}

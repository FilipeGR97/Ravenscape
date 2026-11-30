using Godot;
using Ravenscape.Shared.World;

namespace Ravenscape.Client.Rendering;

/// <summary>
/// Tufts of grass on natural ground, swaying in the same breeze as the trees. MultiMesh per
/// 16×16-tile chunk, so far chunks are culled whole; tufts also shrink away smoothly before their
/// chunk is culled, so nothing pops. Each tuft takes the colour of the ground under it, which
/// keeps grass and terrain one painted surface. Density and draw distance come from the preset.
/// </summary>
public partial class GrassField : Node3D
{
    private const int ChunkSize = 16;
    private const int BladesPerTuft = 5;

    /// <summary>How much of the preset density each ground gets: lush grass, dry tufts elsewhere.</summary>
    private static readonly Dictionary<GroundKind, float> Lushness = new()
    {
        [GroundKind.Grass] = 1f,
        [GroundKind.WildGround] = 0.4f,
        [GroundKind.Dirt] = 0.15f,
        [GroundKind.ForestFloor] = 0.6f,
    };

    private static readonly Dictionary<GroundKind, Color> TuftColor = new()
    {
        [GroundKind.Grass] = TerrainBuilder.ColorOf(GroundKind.Grass),
        [GroundKind.WildGround] = new Color(0.31f, 0.31f, 0.21f),
        [GroundKind.Dirt] = new Color(0.40f, 0.40f, 0.26f),
        [GroundKind.ForestFloor] = new Color(0.27f, 0.38f, 0.20f),
    };

    private const string ShaderCode = """
        shader_type spatial;
        render_mode cull_disabled, diffuse_burley;
        uniform float wind_strength = 0.9;
        uniform float wind_speed = 1.6;
        uniform vec2 wind_direction = vec2(0.8, 0.6);
        uniform float fade_start = 22.0;
        uniform float fade_end = 30.0;

        vec3 srgb_to_linear(vec3 c) {
            return mix(c / 12.92, pow((c + 0.055) / 1.055, vec3(2.4)), step(vec3(0.04045), c));
        }

        void vertex() {
            vec3 origin = MODEL_MATRIX[3].xyz;
            float keep = 1.0 - smoothstep(fade_start, fade_end, distance(origin, CAMERA_POSITION_WORLD));
            float phase = TIME * wind_speed + origin.x * 0.21 + origin.z * 0.17;
            float gust = sin(phase) + 0.4 * sin(phase * 2.7 + 1.3);
            vec3 push = vec3(wind_direction.x, 0.0, wind_direction.y) * gust * wind_strength * VERTEX.y * VERTEX.y;
            VERTEX += inverse(mat3(MODEL_MATRIX)) * push;
            VERTEX *= keep;
            // Lit like the ground it grows from, so tufts never shine or darken against it.
            NORMAL = vec3(0.0, 1.0, 0.0);
        }

        void fragment() {
            // Vertex colours are stored in 8 bits (0..1), so the root-to-tip gradient is halved there and doubled back here.
            ALBEDO = srgb_to_linear(clamp(COLOR.rgb * 1.3, 0.0, 1.0));
            // Both faces show (cull_disabled) and Godot flips the back face's normal down, which
            // turns blades black; every blade is lit like the ground instead.
            NORMAL = normalize((VIEW_MATRIX * vec4(0.0, 1.0, 0.0, 0.0)).xyz);
            ROUGHNESS = 0.95;
            SPECULAR = 0.1;
        }
        """;

    private static readonly ShaderMaterial Material = new() { Shader = new Shader { Code = ShaderCode } };
    private static readonly Mesh TuftMesh = BuildTuft();

    /// <summary>Plants the grass; <paramref name="tuftsPerTile"/> 0 leaves the field empty (Low preset).</summary>
    public void Plant(WorldMap map, float tuftsPerTile, float drawDistance)
    {
        ArgumentNullException.ThrowIfNull(map);
        foreach (var child in GetChildren())
            child.QueueFree();
        if (tuftsPerTile <= 0f)
            return;

        Material.SetShaderParameter("fade_start", drawDistance * 0.75f);
        Material.SetShaderParameter("fade_end", drawDistance);

        var layout = new GroundLayout(map);
        var blocked = map.Objects.Select(o => o.Position).ToHashSet();
        var chunks = new Dictionary<Vector2I, List<(Vector3 Position, float Yaw, float Scale, Color Color)>>();
        for (int z = 0; z < map.Collision.Height; z++)
        {
            for (int x = 0; x < map.Collision.Width; x++)
            {
                var tile = new TilePosition(x, z);
                if (!map.Collision.IsWalkable(tile) || blocked.Contains(tile))
                    continue;
                var surface = layout.At(tile);
                if (surface.Overlay is not null || !Lushness.TryGetValue(surface.Underlay, out float lushness))
                    continue;
                PlantTile(tile, surface.Underlay, tuftsPerTile * lushness * Meadow(tile), chunks);
            }
        }

        foreach (var (chunk, tufts) in chunks)
            AddChild(BuildChunk(tufts, drawDistance));
    }

    /// <summary>Some patches are lush, others nearly bare: grass in clumps reads as painted, even cover as carpet.</summary>
    private static float Meadow(TilePosition tile)
    {
        float coarse = Hash(new TilePosition(tile.X / 5, tile.Z / 5), 7);
        return 0.35f + (coarse * 1.1f);
    }

    private static void PlantTile(TilePosition tile, GroundKind ground, float expected, Dictionary<Vector2I, List<(Vector3, float, float, Color)>> chunks)
    {
        // A fractional count becomes 0 or 1 extra tuft, fixed per tile.
        int count = Mathf.FloorToInt(expected) + (Hash(tile, 1) < expected - Mathf.Floor(expected) ? 1 : 0);
        if (count == 0)
            return;

        var key = new Vector2I(tile.X / ChunkSize, tile.Z / ChunkSize);
        if (!chunks.TryGetValue(key, out var list))
            chunks[key] = list = new List<(Vector3, float, float, Color)>();
        var baseColor = TuftColor[ground];
        for (int i = 0; i < count; i++)
        {
            int salt = 10 + (i * 4);
            var spot = new Vector3(tile.X + Hash(tile, salt), 0f, tile.Z + Hash(tile, salt + 1));
            float shade = 0.9f + (Hash(tile, salt + 2) * 0.2f);
            list.Add((spot, Hash(tile, salt + 3) * Mathf.Tau, 0.75f + (Hash(tile, salt + 2) * 0.5f), baseColor * shade));
        }
    }

    private static MultiMeshInstance3D BuildChunk(List<(Vector3 Position, float Yaw, float Scale, Color Color)> tufts, float drawDistance)
    {
        // UseColors must be set before InstanceCount, or Godot allocates no colour buffer.
        var multiMesh = new MultiMesh
        {
            TransformFormat = MultiMesh.TransformFormatEnum.Transform3D,
            UseColors = true,
            Mesh = TuftMesh,
        };
        multiMesh.InstanceCount = tufts.Count;
        for (int i = 0; i < tufts.Count; i++)
        {
            var (position, yaw, scale, color) = tufts[i];
            multiMesh.SetInstanceTransform(i, new Transform3D(new Basis(Vector3.Up, yaw).Scaled(Vector3.One * scale), position));
            multiMesh.SetInstanceColor(i, new Color(color, 1f));
        }

        return new MultiMeshInstance3D
        {
            Multimesh = multiMesh,
            MaterialOverride = Material,
            CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
            // Whole chunks beyond the fade are skipped by the CPU; the margin covers the chunk's half-diagonal.
            VisibilityRangeEnd = drawDistance + (ChunkSize * 0.75f),
        };
    }

    /// <summary>A clump of thin blades leaning out from the centre; dark at the root, light at the tip.</summary>
    private static Mesh BuildTuft()
    {
        var tool = new SurfaceTool();
        tool.Begin(Mesh.PrimitiveType.Triangles);
        var root = new Color(0.6f, 0.6f, 0.6f);
        var tip = new Color(0.96f, 1f, 0.85f);
        for (int i = 0; i < BladesPerTuft; i++)
        {
            float angle = i * Mathf.Tau / BladesPerTuft + (i * 0.7f);
            var outward = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
            var side = new Vector3(-outward.Z, 0f, outward.X) * 0.04f;
            var foot = outward * 0.05f;
            float height = 0.24f + ((i % 3) * 0.06f);
            var top = foot + (outward * (0.08f + (i % 2 * 0.04f))) + (Vector3.Up * height);

            tool.SetColor(root);
            tool.SetNormal(Vector3.Up);
            tool.AddVertex(foot - side);
            tool.SetColor(root);
            tool.SetNormal(Vector3.Up);
            tool.AddVertex(foot + side);
            tool.SetColor(tip);
            tool.SetNormal(Vector3.Up);
            tool.AddVertex(top);
        }

        return tool.Commit();
    }

    /// <summary>Deterministic noise in [0, 1).</summary>
    private static float Hash(TilePosition tile, int salt)
    {
        uint h = (uint)(tile.X * 374761393) ^ (uint)(tile.Z * 668265263) ^ (uint)(salt * 2246822519);
        h = (h ^ (h >> 13)) * 1274126177u;
        return (h ^ (h >> 16)) / ((float)uint.MaxValue + 1f);
    }
}

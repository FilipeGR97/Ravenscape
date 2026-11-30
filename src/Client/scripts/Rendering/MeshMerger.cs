using Godot;

namespace Ravenscape.Client.Rendering;

/// <summary>One piece of a procedural model: a shape (primitive or custom, indexed), its colour and where it sits.</summary>
/// <param name="JitterScale">Share of the model's wobble this piece takes; small details want less.</param>
public readonly record struct MeshPart(Mesh Mesh, Color Color, Transform3D Transform, float JitterScale = 1f);

/// <summary>
/// Bakes several primitive pieces into one flat-shaded mesh with the colours in the vertices, so a
/// whole tree or rock is a single mesh that a MultiMesh can repeat in one draw call. Flat normals
/// give the faceted low-poly look of the art bible; a soft bottom-to-top shade fakes painted light.
/// </summary>
public static class MeshMerger
{
    private const float BottomShade = 0.78f;
    private const float TopShade = 1.08f;

    /// <param name="jitter">How far (in metres) vertices wobble, so shapes look hand-made, not perfect.</param>
    /// <param name="shadeSpan">
    /// Heights the bottom-to-top shade runs between. By default the mesh's own; a jointed model
    /// passes the whole body's, so its limbs and torso shade as one figure with no seam at the joints.
    /// </param>
    /// <param name="origin">Subtracted from every vertex: pieces modelled in place, pivoting at a joint.</param>
    public static ArrayMesh MergeFlat(
        IReadOnlyList<MeshPart> parts, float jitter, Material material, Vector2? shadeSpan = null, Vector3 origin = default)
    {
        ArgumentNullException.ThrowIfNull(parts);
        var triangles = new List<(Vector3 A, Vector3 B, Vector3 C, Vector3 Outward, Color Color)>();
        foreach (var part in parts)
            CollectTriangles(part, jitter, triangles);

        float minY = shadeSpan?.X ?? (triangles.Count == 0 ? 0f : triangles.Min(t => Mathf.Min(t.A.Y, Mathf.Min(t.B.Y, t.C.Y))));
        float maxY = shadeSpan?.Y ?? (triangles.Count == 0 ? 1f : triangles.Max(t => Mathf.Max(t.A.Y, Mathf.Max(t.B.Y, t.C.Y))));
        float span = Mathf.Max(maxY - minY, 0.01f);

        var vertices = new Vector3[triangles.Count * 3];
        var normals = new Vector3[vertices.Length];
        var colors = new Color[vertices.Length];
        for (int i = 0; i < triangles.Count; i++)
        {
            var (a, b, c, outward, color) = triangles[i];
            // Godot draws clockwise faces as the front, so seen from outside the cross product of a
            // front face points inwards. The source normals say which side is out.
            if ((b - a).Cross(c - a).Dot(outward) > 0f)
                (b, c) = (c, b);
            var normal = -(b - a).Cross(c - a).Normalized();

            float height = Mathf.Clamp(((a.Y + b.Y + c.Y) / 3f - minY) / span, 0f, 1f);
            var shaded = color * Mathf.Lerp(BottomShade, TopShade, height);
            shaded.A = 1f;
            int v = i * 3;
            (vertices[v], vertices[v + 1], vertices[v + 2]) = (a - origin, b - origin, c - origin);
            normals[v] = normals[v + 1] = normals[v + 2] = normal;
            colors[v] = colors[v + 1] = colors[v + 2] = shaded;
        }

        var arrays = new Godot.Collections.Array();
        arrays.Resize((int)Mesh.ArrayType.Max);
        arrays[(int)Mesh.ArrayType.Vertex] = vertices;
        arrays[(int)Mesh.ArrayType.Normal] = normals;
        arrays[(int)Mesh.ArrayType.Color] = colors;

        var mesh = new ArrayMesh();
        mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, arrays);
        mesh.SurfaceSetMaterial(0, material);
        return mesh;
    }

    private static void CollectTriangles(
        MeshPart part, float jitter, List<(Vector3, Vector3, Vector3, Vector3, Color)> into)
    {
        var arrays = part.Mesh.SurfaceGetArrays(0);
        var source = arrays[(int)Mesh.ArrayType.Vertex].AsVector3Array();
        var sourceNormals = arrays[(int)Mesh.ArrayType.Normal].AsVector3Array();
        var indices = arrays[(int)Mesh.ArrayType.Index].AsInt32Array();

        var placed = new Vector3[source.Length];
        for (int i = 0; i < source.Length; i++)
            placed[i] = Wobble(part.Transform * source[i], jitter * part.JitterScale);

        for (int i = 0; i + 2 < indices.Length; i += 3)
        {
            int ia = indices[i], ib = indices[i + 1], ic = indices[i + 2];
            var outward = part.Transform.Basis * (sourceNormals[ia] + sourceNormals[ib] + sourceNormals[ic]);
            var (a, b, c) = (placed[ia], placed[ib], placed[ic]);
            if ((b - a).Cross(c - a).LengthSquared() < 1e-10f)
                continue; // Poles of spheres and cones collapse into slivers: nothing to draw.
            into.Add((a, b, c, outward, part.Color));
        }
    }

    /// <summary>
    /// Moves a vertex by a fixed amount for its position, so the copies of one vertex along a seam
    /// move together and the surface stays closed.
    /// </summary>
    private static Vector3 Wobble(Vector3 p, float jitter)
    {
        if (jitter <= 0f)
            return p;
        int x = Mathf.RoundToInt(p.X * 1000f), y = Mathf.RoundToInt(p.Y * 1000f), z = Mathf.RoundToInt(p.Z * 1000f);
        return p + (new Vector3(Hash(x, y, z, 1), Hash(x, y, z, 2), Hash(x, y, z, 3)) * jitter);
    }

    /// <summary>Deterministic noise in [-1, 1].</summary>
    private static float Hash(int x, int y, int z, int salt)
    {
        uint h = (uint)(x * 374761393) ^ (uint)(y * 668265263) ^ (uint)(z * 1442695041) ^ (uint)(salt * 2246822519);
        h = (h ^ (h >> 13)) * 1274126177u;
        return ((h ^ (h >> 16)) / (float)uint.MaxValue * 2f) - 1f;
    }
}

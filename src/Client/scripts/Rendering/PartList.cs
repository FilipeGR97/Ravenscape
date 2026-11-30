using Godot;

namespace Ravenscape.Client.Rendering;

/// <summary>Collects the pieces of a procedural model with short helpers for the common shapes.</summary>
public sealed class PartList
{
    private readonly List<MeshPart> _parts = new();

    public IReadOnlyList<MeshPart> Parts => _parts;

    public bool IsEmpty => _parts.Count == 0;

    public void Box(Vector3 size, Color color, Vector3 center, Basis? basis = null, float jitterScale = 1f) =>
        Shape(new BoxMesh { Size = size }, color, center, basis, jitterScale);

    public void Shape(Mesh mesh, Color color, Vector3 center, Basis? basis = null, float jitterScale = 1f) =>
        _parts.Add(new MeshPart(mesh, color, new Transform3D(basis ?? Basis.Identity, center), jitterScale));

    /// <summary>Adds a piece placed in another frame (for example a roof built along X, then turned).</summary>
    public void Add(MeshPart part, Transform3D frame) =>
        _parts.Add(part with { Transform = frame * part.Transform });

    /// <summary>A rotation whose local +Z points along <paramref name="outward"/> (a wall face's normal).</summary>
    public static Basis Facing(Vector3 outward) => Basis.LookingAt(-outward, Vector3.Up);
}

using Godot;

namespace Ravenscape.Client.Rendering;

/// <summary>
/// Everything above the ground-floor walls: the jettied upper storey of timber houses, steep gable
/// roofs laid in rows of tiles or slate, thick hipped thatch, gable ends and chimneys. All of it is
/// hidden while the player is inside, so it never blocks the view of the interior.
/// Roofs are built along local X (ridge along X) and turned when the building is deeper than wide.
/// </summary>
public static class BuildingRoofs
{
    public const float UpperStoreyHeight = 2.1f;

    private const float Jetty = 0.3f;
    private const float Eave = 0.45f;
    private const float ThatchEave = 0.6f;
    private const float ThatchSkirt = 0.3f;
    private const int ThatchCourses = 3;
    private const float GableOverhang = 0.35f;
    private const float TileRowLength = 0.42f;
    private const float RoofThickness = 0.1f;

    public static RoofProfile Build(BuildingPlan plan, PartList parts)
    {
        ArgumentNullException.ThrowIfNull(plan);
        var look = plan.Look;
        float margin = 0f;
        float baseY = WorldRenderer.WallHeight;
        if (look.UpperStorey)
        {
            AddUpperStorey(plan, parts);
            margin = Jetty;
            baseY += UpperStoreyHeight;
        }

        float sizeX = plan.Width + (2f * margin);
        float sizeZ = plan.Depth + (2f * margin);
        bool ridgeAlongX = sizeX >= sizeZ;
        float length = ridgeAlongX ? sizeX : sizeZ;
        float span = ridgeAlongX ? sizeZ : sizeX;
        var center = new Vector2(plan.Width / 2f, plan.Depth / 2f);
        var frame = new Transform3D(new Basis(Vector3.Up, ridgeAlongX ? 0f : Mathf.Pi / 2f), new Vector3(center.X, baseY, center.Y));

        float tan = Mathf.Tan(Mathf.DegToRad(look.PitchDegrees));
        float rise = span / 2f * tan;
        var local = new PartList();
        float halfRidge = look.Thatched
            ? AddThatch(look, length / 2f, span / 2f, tan, local)
            : AddTiledGable(look, length / 2f, span / 2f, tan, local);
        AddChimney(look, length / 2f, span / 2f, tan, halfRidge, local);

        foreach (var part in local.Parts)
            parts.Add(part, frame);
        return new RoofProfile(center, ridgeAlongX, baseY + rise, tan, halfRidge);
    }

    /// <summary>Gable roof: rows of tiles stepping down each slope, a ridge cap and filled gable ends.</summary>
    private static float AddTiledGable(BuildingLook look, float halfLength, float halfSpan, float tan, PartList parts)
    {
        float pitch = Mathf.Atan(tan);
        float rise = halfSpan * tan;
        float slope = (halfSpan + Eave) / Mathf.Cos(pitch);
        int rows = Math.Max(3, Mathf.RoundToInt(slope / TileRowLength));
        float rowLength = slope / rows;
        float ridgeLength = 2f * (halfLength + GableOverhang);

        foreach (float side in new[] { -1f, 1f })
        {
            var tilt = new Basis(Vector3.Right, side * pitch);
            var outward = new Vector3(0f, Mathf.Cos(pitch), side * Mathf.Sin(pitch));
            for (int row = 0; row < rows; row++)
            {
                float down = (row + 0.5f) * rowLength;
                // Upper rows sit a little proud of the ones below, so each row casts a thin step.
                var at = new Vector3(0f, rise - (down * Mathf.Sin(pitch)), side * down * Mathf.Cos(pitch))
                    + (outward * ((RoofThickness / 2f) + ((rows - row) * 0.012f)));
                var color = look.Roof * (row % 2 == 0 ? 1f : 0.9f);
                parts.Box(new Vector3(ridgeLength, RoofThickness, rowLength * 1.15f), color, at, tilt, 0.6f);
            }
        }

        parts.Box(new Vector3(ridgeLength + 0.06f, 0.16f, 0.36f), look.Ridge, new Vector3(0f, rise + 0.1f, 0f));
        foreach (float end in new[] { -1f, 1f })
        {
            var gable = new PrismMesh { Size = new Vector3(2f * halfSpan, rise, 0.25f) };
            var turned = new Basis(Vector3.Up, Mathf.Pi / 2f);
            var at = new Vector3(end * (halfLength - 0.125f), rise / 2f, 0f);
            parts.Shape(gable, look.Gable, at, turned, 0.4f);
            if (!look.TimberFrame)
                continue;

            var face = PartList.Facing(new Vector3(end, 0f, 0f));
            float faceX = end * (halfLength + 0.02f);
            parts.Box(new Vector3(0.16f, rise * 0.85f, BuildingWalls.BeamDepth), look.Beam, new Vector3(faceX, rise * 0.42f, 0f), face, 0.5f);
            parts.Box(new Vector3(halfSpan * 1.1f, 0.14f, BuildingWalls.BeamDepth), look.Beam, new Vector3(faceX, rise * 0.45f, 0f), face, 0.5f);
            parts.Box(new Vector3(2f * halfSpan, 0.16f, BuildingWalls.BeamDepth), look.Beam, new Vector3(faceX, 0.08f, 0f), face, 0.5f);
        }

        return halfLength + GableOverhang;
    }

    /// <summary>
    /// Thick hipped thatch in overlapping courses (each one flares out over the one below, like
    /// bundles of straw), with a deep eave and a rolled ridge.
    /// </summary>
    private static float AddThatch(BuildingLook look, float halfLength, float halfSpan, float tan, PartList parts)
    {
        float halfRidge = Mathf.Max(halfLength - halfSpan, 0.25f);
        float ridgeY = halfSpan * tan;
        float outer = halfSpan + ThatchEave;

        // Distance from the ridge line, eave to top; y follows the slope (0 at the wall line).
        for (int course = 0; course < ThatchCourses; course++)
        {
            float bottom = outer * (1f - (course / (float)ThatchCourses));
            float top = course == ThatchCourses - 1 ? 0f : (outer * (1f - ((course + 1f) / ThatchCourses))) - 0.15f;
            float flare = course == 0 ? 0f : 0.12f;
            var shade = look.Roof * (course % 2 == 0 ? 1f : 0.93f);
            var mesh = HipCourse(halfRidge, bottom + flare, ridgeY - (bottom * tan), top, ridgeY - (top * tan));
            parts.Shape(mesh, shade, Vector3.Zero, null, 2.5f);
        }

        var roll = new CylinderMesh { TopRadius = 0.2f, BottomRadius = 0.2f, Height = (2f * halfRidge) + 0.5f, RadialSegments = 6, Rings = 0 };
        parts.Shape(roll, look.Ridge, new Vector3(0f, ridgeY, 0f), new Basis(Vector3.Back, Mathf.Pi / 2f), 1.5f);
        return halfRidge;
    }

    /// <summary>
    /// One course of a hipped roof: a sloped band from <paramref name="bottom"/> to <paramref name="top"/>
    /// (distances from the ridge line) on a short vertical skirt. A top of 0 closes it at the ridge.
    /// </summary>
    private static ArrayMesh HipCourse(float halfRidge, float bottom, float bottomY, float top, float topY)
    {
        float lowY = bottomY - ThatchSkirt;
        float a = halfRidge + bottom, b = bottom, c = halfRidge + top, d = top;
        Vector3[] v =
        {
            new(-a, lowY, -b), new(a, lowY, -b), new(a, lowY, b), new(-a, lowY, b),
            new(-a, bottomY, -b), new(a, bottomY, -b), new(a, bottomY, b), new(-a, bottomY, b),
            new(-c, topY, -d), new(c, topY, -d), new(c, topY, d), new(-c, topY, d),
        };
        int[] indices =
        {
            0, 1, 2, 0, 2, 3, // underside
            0, 1, 5, 0, 5, 4, 1, 2, 6, 1, 6, 5, 2, 3, 7, 2, 7, 6, 3, 0, 4, 3, 4, 7, // skirt
            4, 5, 9, 4, 9, 8, 5, 6, 10, 5, 10, 9, 6, 7, 11, 6, 11, 10, 7, 4, 8, 7, 8, 11, // slopes
            8, 9, 10, 8, 10, 11, // top (hidden under the next course, or a sliver at the ridge)
        };

        // Rough outward normals (from the middle); the merger only uses them to tell outside from inside.
        var middle = new Vector3(0f, (lowY + topY) / 2f, 0f);
        var normals = v.Select(p => (p - middle).Normalized()).ToArray();
        var arrays = new Godot.Collections.Array();
        arrays.Resize((int)Mesh.ArrayType.Max);
        arrays[(int)Mesh.ArrayType.Vertex] = v;
        arrays[(int)Mesh.ArrayType.Normal] = normals;
        arrays[(int)Mesh.ArrayType.Index] = indices;
        var mesh = new ArrayMesh();
        mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, arrays);
        return mesh;
    }

    private static void AddChimney(BuildingLook look, float halfLength, float halfSpan, float tan, float halfRidge, PartList parts)
    {
        // Near one end of the ridge, so it rises just above it whatever the roof shape.
        var at = new Vector2(Mathf.Min(halfLength - 1.3f, halfRidge + 0.6f), halfSpan * 0.35f);
        float ridgeY = halfSpan * tan;
        // Lowest roof point under the stack (its far corner), so the stack never floats on a hipped end.
        float fromRidge = Mathf.Max(at.Y + 0.35f, at.X + 0.35f - halfRidge);
        float roofAtLowEdge = ridgeY - (fromRidge * tan);
        float top = ridgeY + 0.6f;
        float height = top - roofAtLowEdge + 0.2f;
        parts.Box(new Vector3(0.7f, height, 0.7f), look.Chimney, new Vector3(at.X, top - (height / 2f), at.Y), null, 0.8f);
        parts.Box(new Vector3(0.86f, 0.12f, 0.86f), look.Chimney.Darkened(0.25f), new Vector3(at.X, top + 0.06f, at.Y), null, 0.3f);
    }

    /// <summary>Upper floor overhanging the ground floor on all sides (a jetty), timber-framed, with windows.</summary>
    private static void AddUpperStorey(BuildingPlan plan, PartList parts)
    {
        var look = plan.Look;
        float floorY = WorldRenderer.WallHeight;
        float sizeX = plan.Width + (2f * Jetty);
        float sizeZ = plan.Depth + (2f * Jetty);
        (Vector3 Normal, Vector3 Start, Vector3 Along, float Length)[] faces =
        {
            (new Vector3(0f, 0f, -1f), new Vector3(-Jetty, 0f, -Jetty), Vector3.Right, sizeX),
            (new Vector3(0f, 0f, 1f), new Vector3(-Jetty, 0f, plan.Depth + Jetty), Vector3.Right, sizeX),
            (new Vector3(-1f, 0f, 0f), new Vector3(-Jetty, 0f, -Jetty), Vector3.Back, sizeZ),
            (new Vector3(1f, 0f, 0f), new Vector3(plan.Width + Jetty, 0f, -Jetty), Vector3.Back, sizeZ),
        };

        const float WallThickness = 0.25f;
        const float BandHeight = 0.24f;
        float wallHeight = UpperStoreyHeight - BandHeight;
        foreach (var (normal, start, along, length) in faces)
        {
            var facing = PartList.Facing(normal);
            var middle = start + (along * (length / 2f));
            var size = new Vector3(length + 0.02f, 0f, WallThickness);
            parts.Box(size with { Y = BandHeight }, look.Beam, middle + (Vector3.Up * (floorY + (BandHeight / 2f))) - (normal * ((WallThickness / 2f) - 0.04f)), facing, 0.5f);
            parts.Box(size with { Y = wallHeight }, look.Wall, middle + (Vector3.Up * (floorY + BandHeight + (wallHeight / 2f))) - (normal * (WallThickness / 2f)), facing, 0.4f);

            int bays = Math.Max(2, Mathf.RoundToInt(length / 1.3f));
            float bay = length / bays;
            var lift = normal * (BuildingWalls.BeamDepth / 2f);
            for (int k = 0; k <= bays; k++)
                parts.Box(new Vector3(0.18f, wallHeight, BuildingWalls.BeamDepth), look.Beam, start + (along * (k * bay)) + lift + (Vector3.Up * (floorY + BandHeight + (wallHeight / 2f))), facing, 0.5f);
            parts.Box(new Vector3(length + 0.1f, 0.15f, BuildingWalls.BeamDepth), look.Beam, middle + lift + (Vector3.Up * (floorY + UpperStoreyHeight - 0.08f)), facing, 0.5f);

            for (int k = 1; k < bays - 1; k += 2)
            {
                var window = start + (along * ((k + 0.5f) * bay)) + (Vector3.Up * (floorY + BandHeight + (wallHeight / 2f)));
                BuildingWalls.AddWindow(parts, look, window, normal, along, shutters: false);
            }
        }
    }
}

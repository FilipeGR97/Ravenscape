using Godot;

namespace Ravenscape.Client.Rendering;

/// <summary>
/// Ground-floor walls of a building, one wall tile at a time so they always match the collision
/// grid: a stone plinth under plaster with dark beams (timber styles) or coursed stone (masonry),
/// lintels over doors and green-framed windows. Everything stays below <see cref="WorldRenderer.WallHeight"/>.
/// </summary>
public static class BuildingWalls
{
    public const float PlinthHeight = 0.55f;
    public const float BeamDepth = 0.09f;

    private const float WindowY = 1.5f;
    private const int MasonryCourses = 3;
    private static readonly Color Glass = new(0.10f, 0.11f, 0.14f);

    public static void Build(BuildingPlan plan, PartList parts)
    {
        ArgumentNullException.ThrowIfNull(plan);
        foreach (var side in plan.Sides)
        {
            var windows = WindowTiles(plan, side);
            for (int i = 0; i < side.Length; i++)
            {
                var (x, z) = side.TileAt(i);
                var center = new Vector3(x + 0.5f, 0f, z + 0.5f);
                if (plan.IsDoor(x, z))
                    AddDoorway(plan, side, i, center, parts);
                else if (plan.IsWall(x, z) && IsFirstSideOf(plan, side, i))
                    AddWallBlock(plan, x, z, center, IsCorner(side, i), parts);

                if (windows.Contains(i))
                    AddWindow(parts, plan.Look, side.FaceAt(i + 0.5f) + (Vector3.Up * WindowY), side.Normal, side.Along, plan.Look.Shutters);
            }

            if (plan.Look.TimberFrame)
                AddFraming(plan, side, windows, parts);
        }
    }

    /// <summary>A framed window on a wall face; <paramref name="along"/> runs left to right on the face.</summary>
    public static void AddWindow(PartList parts, BuildingLook look, Vector3 center, Vector3 outward, Vector3 along, bool shutters)
    {
        var facing = PartList.Facing(outward);
        Vector3 At(float right, float up, float depth) => center + (along * right) + (Vector3.Up * up) + (outward * depth);

        parts.Box(new Vector3(0.5f, 0.7f, 0.04f), Glass, At(0f, 0f, 0.02f), facing, 0f);
        parts.Box(new Vector3(0.66f, 0.08f, 0.07f), look.Frame, At(0f, 0.39f, 0.035f), facing, 0f);
        parts.Box(new Vector3(0.66f, 0.08f, 0.07f), look.Frame, At(0f, -0.39f, 0.035f), facing, 0f);
        parts.Box(new Vector3(0.08f, 0.7f, 0.07f), look.Frame, At(-0.29f, 0f, 0.035f), facing, 0f);
        parts.Box(new Vector3(0.08f, 0.7f, 0.07f), look.Frame, At(0.29f, 0f, 0.035f), facing, 0f);
        parts.Box(new Vector3(0.04f, 0.7f, 0.05f), look.Frame, At(0f, 0f, 0.03f), facing, 0f);
        parts.Box(new Vector3(0.5f, 0.04f, 0.05f), look.Frame, At(0f, 0f, 0.03f), facing, 0f);
        parts.Box(new Vector3(0.8f, 0.07f, 0.18f), look.Base, At(0f, -0.45f, 0.08f), facing, 0.3f);
        if (!shutters)
            return;
        parts.Box(new Vector3(0.24f, 0.74f, 0.04f), look.Frame.Darkened(0.18f), At(-0.46f, 0f, 0.03f), facing, 0f);
        parts.Box(new Vector3(0.24f, 0.74f, 0.04f), look.Frame.Darkened(0.18f), At(0.46f, 0f, 0.03f), facing, 0f);
    }

    /// <summary>Windows go on every third tile away from corners and doors, so a facade reads at a glance.</summary>
    private static HashSet<int> WindowTiles(BuildingPlan plan, BuildingPlan.WallSide side)
    {
        var windows = new HashSet<int>();
        for (int i = 2; i <= side.Length - 3; i += 3)
        {
            bool nearDoor = Enumerable.Range(i - 1, 3).Any(j => plan.IsDoor(side.TileAt(j).X, side.TileAt(j).Z));
            var (x, z) = side.TileAt(i);
            if (!nearDoor && plan.IsWall(x, z))
                windows.Add(i);
        }

        return windows;
    }

    private static void AddWallBlock(BuildingPlan plan, int x, int z, Vector3 center, bool corner, PartList parts)
    {
        var look = plan.Look;
        float height = WorldRenderer.WallHeight;
        if (look.MasonryWalls)
        {
            // Coursed stone: each course a little different, corners in lighter quoins.
            float course = height / MasonryCourses;
            for (int c = 0; c < MasonryCourses; c++)
            {
                float shade = 0.9f + (0.16f * plan.Noise(x, z, c));
                var color = (corner && (c + x + z) % 2 == 0 ? look.Wall.Lightened(0.12f) : look.Wall) * shade;
                var size = new Vector3(1.02f + (0.03f * plan.Noise(x, z, c + 7)), course - 0.02f, 1.02f);
                parts.Box(size, color, center + (Vector3.Up * ((c + 0.5f) * course)));
            }

            return;
        }

        float plinthShade = 0.88f + (0.16f * plan.Noise(x, z, 1));
        parts.Box(new Vector3(1.05f, PlinthHeight, 1.05f), look.Base * plinthShade, center + (Vector3.Up * (PlinthHeight / 2f)));
        float body = height - PlinthHeight;
        float plasterShade = 0.97f + (0.05f * plan.Noise(x, z, 2));
        parts.Box(new Vector3(1f, body, 1f), look.Wall * plasterShade, center + (Vector3.Up * (PlinthHeight + (body / 2f))), null, 0.4f);
    }

    private static void AddDoorway(BuildingPlan plan, BuildingPlan.WallSide side, int index, Vector3 center, PartList parts)
    {
        var look = plan.Look;
        float lintel = WorldRenderer.WallHeight - WorldRenderer.DoorHeight;
        parts.Box(new Vector3(1f, lintel, 1f), look.Wall, center + (Vector3.Up * (WorldRenderer.DoorHeight + (lintel / 2f))), null, 0.4f);

        var facing = PartList.Facing(side.Normal);
        var face = side.FaceAt(index + 0.5f);
        var frame = look.MasonryWalls ? look.Wall.Lightened(0.15f) : look.Beam;
        parts.Box(new Vector3(1.25f, 0.18f, 0.12f), frame, face + (Vector3.Up * (WorldRenderer.DoorHeight + 0.09f)) + (side.Normal * 0.05f), facing);
        foreach (float sideways in new[] { -0.5f, 0.5f })
            parts.Box(new Vector3(0.16f, WorldRenderer.DoorHeight, 0.12f), frame, face + (side.Along * sideways) + (Vector3.Up * (WorldRenderer.DoorHeight / 2f)) + (side.Normal * 0.05f), facing);
        parts.Box(new Vector3(1.1f, 0.08f, 0.35f), look.Base, face + (Vector3.Up * 0.04f) + (side.Normal * 0.15f), facing, 0.3f);
    }

    /// <summary>Half-timbering on one face: corner and bay posts, sill and head rails, corner braces.</summary>
    private static void AddFraming(BuildingPlan plan, BuildingPlan.WallSide side, HashSet<int> windows, PartList parts)
    {
        var look = plan.Look;
        var facing = PartList.Facing(side.Normal);
        var lift = side.Normal * (BeamDepth / 2f);
        float body = WorldRenderer.WallHeight - PlinthHeight;
        bool Open(int i) => i >= 0 && i < side.Length && (windows.Contains(i) || plan.IsDoor(side.TileAt(i).X, side.TileAt(i).Z));

        for (int k = 0; k <= side.Length; k++)
        {
            bool corner = k == 0 || k == side.Length;
            if (!corner && (k % 2 != 0 || Open(k - 1) || Open(k)))
                continue;
            parts.Box(new Vector3(0.18f, body, BeamDepth), look.Beam, side.FaceAt(k) + lift + (Vector3.Up * (PlinthHeight + (body / 2f))), facing, 0.5f);
        }

        float headY = WorldRenderer.WallHeight - 0.08f;
        parts.Box(new Vector3(side.Length + 0.1f, 0.15f, BeamDepth), look.Beam, side.FaceAt(side.Length / 2f) + lift + (Vector3.Up * headY), facing, 0.5f);
        for (int i = 0; i < side.Length; i++)
        {
            if (!plan.IsDoor(side.TileAt(i).X, side.TileAt(i).Z))
                parts.Box(new Vector3(1.02f, 0.14f, BeamDepth), look.Beam, side.FaceAt(i + 0.5f) + lift + (Vector3.Up * (PlinthHeight + 0.07f)), facing, 0.5f);
        }

        // Braces in the tiles next to each corner, rising towards the corner post, when nothing else is there.
        float rise = body - 0.3f;
        float length = Mathf.Sqrt(1f + (rise * rise));
        foreach (var (tile, towardsCorner) in new[] { (1, -1f), (side.Length - 2, 1f) })
        {
            if (side.Length < 4 || Open(tile))
                continue;
            var up = ((Vector3.Up * rise) + (side.Along * towardsCorner)).Normalized();
            var brace = new Basis(up.Cross(side.Normal), up, side.Normal);
            parts.Box(new Vector3(0.13f, length, BeamDepth), look.Beam, side.FaceAt(tile + 0.5f) + lift + (Vector3.Up * (PlinthHeight + 0.15f + (rise / 2f))), brace, 0.5f);
        }
    }

    private static bool IsCorner(BuildingPlan.WallSide side, int index) => index == 0 || index == side.Length - 1;

    /// <summary>Corner tiles belong to two faces; build their block only once.</summary>
    private static bool IsFirstSideOf(BuildingPlan plan, BuildingPlan.WallSide side, int index) =>
        !(IsCorner(side, index) && (side.Normal.X != 0f));
}

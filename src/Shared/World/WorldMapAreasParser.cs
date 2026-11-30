using Ravenscape.Shared.Data;

namespace Ravenscape.Shared.World;

/// <summary>Parses and checks the rectangular parts of a map file: regions and building footprints.</summary>
internal static class WorldMapAreasParser
{
    public static List<MapRegion> ParseRegions(List<RegionFileModel>? regions, CollisionMap collision, string source)
    {
        var result = new List<MapRegion>();
        var ids = new HashSet<string>(StringComparer.Ordinal);
        foreach (var (entry, index) in (regions ?? new List<RegionFileModel>()).Select((r, i) => (r, i)))
        {
            string where = $"{source}: regions[{index}]";
            string id = DataIds.Require(entry.Id, where);
            if (!ids.Add(id))
                throw new GameDataException($"{where}: duplicate region id '{id}'.");

            var (x, z, width, height) = Rectangle(entry.X, entry.Z, entry.Width, entry.Height, collision, where);
            result.Add(new MapRegion(
                id,
                DataIds.RequireText(entry.Name, $"{where}.name"),
                DataIds.Require(entry.Atmosphere, $"{where}.atmosphere"),
                x, z, width, height,
                entry.Wilderness ?? false));
        }

        return result;
    }

    public static List<BuildingFootprint> ParseBuildings(List<BuildingFileModel>? buildings, CollisionMap collision, string source)
    {
        var result = new List<BuildingFootprint>();
        foreach (var (entry, index) in (buildings ?? new List<BuildingFileModel>()).Select((b, i) => (b, i)))
        {
            string where = $"{source}: buildings[{index}]";
            var (x, z, width, height) = Rectangle(entry.X, entry.Z, entry.Width, entry.Height, collision, where);
            var building = new BuildingFootprint(x, z, width, height, DataIds.Require(entry.Style, $"{where}.style"));
            // Overlapping footprints would make two roofs claim the same tile.
            if (result.FirstOrDefault(other => Overlap(other, building)) is { } other)
                throw new GameDataException($"{where}: overlaps the building at ({other.X}, {other.Z}).");
            result.Add(building);
        }

        return result;
    }

    private static bool Overlap(BuildingFootprint a, BuildingFootprint b) =>
        a.X < b.X + b.Width && b.X < a.X + a.Width && a.Z < b.Z + b.Height && b.Z < a.Z + a.Height;

    private static (int X, int Z, int Width, int Height) Rectangle(int? x, int? z, int? width, int? height, CollisionMap collision, string where)
    {
        if (x is not int left || z is not int top || width is not int w || height is not int h)
            throw new GameDataException($"{where}: 'x', 'z', 'width' and 'height' are required.");
        if (w < 1 || h < 1 || left < 0 || top < 0 || left + w > collision.Width || top + h > collision.Height)
            throw new GameDataException($"{where}: rectangle ({left}, {top}) {w}x{h} must be inside the {collision.Width}x{collision.Height} map.");
        return (left, top, w, h);
    }
}

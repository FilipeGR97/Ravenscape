using Ravenscape.Shared.Data;
using Ravenscape.Shared.World;

namespace Ravenscape.Shared.Tests.World;

public sealed class WorldMapAreasTests
{
    private const string MapWith = """
        {
          "id": "mapa_teste",
          "name": "Mapa",
          "legend": { ".": "floor", "#": "wall" },
          "playerSpawn": { "x": 1, "z": 1 },
          "rows": [ "######", "#....#", "#....#", "######" ],
          "regions": [ REGIONS ],
          "buildings": [ BUILDINGS ]
        }
        """;

    private static WorldMap Parse(string regions = "", string buildings = "") =>
        WorldMapLoader.Parse(MapWith.Replace("REGIONS", regions).Replace("BUILDINGS", buildings), "areas.json");

    [Fact]
    public void Parse_RegionAndBuilding_AreKept()
    {
        var map = Parse(
            """{ "id": "vila", "name": "Vila", "atmosphere": "city", "x": 0, "z": 0, "width": 3, "height": 2 }""",
            """{ "x": 0, "z": 0, "width": 3, "height": 3, "style": "stone_house" }""");

        Assert.Equal("vila", map.RegionAt(new TilePosition(1, 1))?.Id);
        Assert.Equal(new BuildingFootprint(0, 0, 3, 3, "stone_house"), Assert.Single(map.Buildings));
    }

    [Theory]
    [InlineData("""{ "id": "a", "name": "A", "atmosphere": "city", "x": 4, "z": 0, "width": 3, "height": 1 }""", "must be inside the 6x4 map")]
    [InlineData("""{ "id": "a", "name": "A", "atmosphere": "city", "x": 0, "z": 0, "height": 1 }""", "'x', 'z', 'width' and 'height' are required")]
    [InlineData("""{ "id": "a", "name": "A", "atmosphere": "city", "x": 0, "z": 0, "width": 1, "height": 1 }, { "id": "a", "name": "B", "atmosphere": "city", "x": 1, "z": 0, "width": 1, "height": 1 }""", "duplicate region id 'a'")]
    public void Parse_BadRegion_ExplainsTheProblem(string regions, string expected)
    {
        var error = Assert.Throws<GameDataException>(() => Parse(regions: regions));

        Assert.Contains("areas.json", error.Message);
        Assert.Contains(expected, error.Message);
    }

    [Theory]
    [InlineData("""{ "x": 0, "z": 0, "width": 3, "height": 3, "style": "stone_house" }, { "x": 2, "z": 1, "width": 3, "height": 2, "style": "stone_house" }""", "overlaps the building at (0, 0)")]
    [InlineData("""{ "x": 0, "z": 0, "width": 0, "height": 3, "style": "stone_house" }""", "must be inside the 6x4 map")]
    public void Parse_BadBuilding_ExplainsTheProblem(string buildings, string expected)
    {
        var error = Assert.Throws<GameDataException>(() => Parse(buildings: buildings));

        Assert.Contains(expected, error.Message);
    }

    [Fact]
    public void Parse_BuildingsSideBySide_AreFine()
    {
        var map = Parse(buildings: """
            { "x": 0, "z": 0, "width": 3, "height": 3, "style": "stone_house" },
            { "x": 3, "z": 0, "width": 3, "height": 3, "style": "timber_house" }
            """);

        Assert.Equal(2, map.Buildings.Count);
    }
}

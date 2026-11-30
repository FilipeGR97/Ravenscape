using Ravenscape.Shared.Data;
using Ravenscape.Shared.World;

namespace Ravenscape.Shared.Tests.World;

public sealed class WorldMapDecorationsTests
{
    private const string MapWith = """
        {
          "id": "mapa_teste",
          "name": "Mapa",
          "legend": { ".": "floor", "#": "wall", "D": "door" },
          "playerSpawn": { "x": 1, "z": 1 },
          "rows": [ "#####", "#...#", "##D##" ],
          "decorations": [ DECORATIONS ]
        }
        """;

    private static WorldMap Parse(string decorations) =>
        WorldMapLoader.Parse(MapWith.Replace("DECORATIONS", decorations), "deco.json");

    [Fact]
    public void Parse_TorchAndLamp_KeepTheirPlaceAndFacing()
    {
        var map = Parse("""
            { "type": "wall_torch", "x": 2, "z": 0, "facing": "south" },
            { "type": "lamp_post", "x": 0, "z": 1 }
            """);

        Assert.Equal(new MapDecoration("wall_torch", new(2, 0), Direction.South), map.Decorations[0]);
        Assert.Equal(new MapDecoration("lamp_post", new(0, 1), Direction.South), map.Decorations[1]);
    }

    [Fact]
    public void Parse_Decorations_NeverChangeCollision()
    {
        var map = Parse("""{ "type": "lamp_post", "x": 0, "z": 1 }""");

        Assert.Equal(TileKind.Wall, map.Collision.GetTile(new(0, 1)));
    }

    [Fact]
    public void Parse_NoDecorations_IsEmpty()
    {
        var map = Parse(string.Empty);

        Assert.Empty(map.Decorations);
    }

    [Theory]
    [InlineData("""{ "type": "lamp_post", "x": 1, "z": 1 }""", "must be a wall tile")]
    [InlineData("""{ "type": "lamp_post", "x": 9, "z": 1 }""", "must be a wall tile")]
    [InlineData("""{ "type": "lamp_post", "x": 2 }""", "'x' and 'z' are required")]
    [InlineData("""{ "type": "Lamp", "x": 0, "z": 1 }""", "decorations[0].type")]
    [InlineData("""{ "type": "wall_torch", "x": 2, "z": 0 }""", "needs 'facing'")]
    [InlineData("""{ "type": "wall_torch", "x": 2, "z": 0, "facing": "up" }""", "unknown facing 'up'")]
    [InlineData("""{ "type": "wall_torch", "x": 2, "z": 0, "facing": "north" }""", "must be a walkable floor tile")]
    [InlineData("""{ "type": "lamp_post", "x": 0, "z": 1 }, { "type": "wall_torch", "x": 0, "z": 1, "facing": "east" }""", "already has a decoration")]
    public void Parse_InvalidDecoration_ExplainsTheProblem(string decorations, string expected)
    {
        var error = Assert.Throws<GameDataException>(() => Parse(decorations));

        Assert.Contains("deco.json", error.Message);
        Assert.Contains(expected, error.Message);
    }
}

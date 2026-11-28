using Ravenscape.Shared.Data;
using Ravenscape.Shared.Tests.TestSupport;
using Ravenscape.Shared.World;

namespace Ravenscape.Shared.Tests.World;

public sealed class WorldMapLoaderTests
{
    private const string ValidMap = """
        {
          "id": "mapa_teste",
          "name": "Mapa",
          "legend": { ".": "floor", "#": "wall", "D": "door" },
          "playerSpawn": { "x": 1, "z": 1 },
          "bots": [ { "id": "bot_a", "name": "A", "x": 2, "z": 1, "wanderRadius": 2, "minIdleTicks": 1, "maxIdleTicks": 3 } ],
          "rows": [ "#####", "#...#", "##D##" ]
        }
        """;

    [Fact]
    public void Parse_ValidMap_BuildsCollisionAndSpawns()
    {
        var map = WorldMapLoader.Parse(ValidMap, "test");

        Assert.Equal("mapa_teste", map.Id);
        Assert.Equal(5, map.Collision.Width);
        Assert.Equal(3, map.Collision.Height);
        Assert.Equal(TileKind.Door, map.Collision.GetTile(new(2, 2)));
        Assert.Equal(new TilePosition(1, 1), map.PlayerSpawn);
        var bot = Assert.Single(map.Bots);
        Assert.Equal(new BotSpawn("bot_a", "A", new(2, 1), 2, 1, 3), bot);
    }

    [Theory]
    [InlineData("\"#...#\"", "\"#..#\"", "row 1 has 4 tiles")]
    [InlineData("\"#...#\"", "\"#.x.#\"", "unknown symbol 'x' at (2, 1)")]
    [InlineData("\"playerSpawn\": { \"x\": 1, \"z\": 1 }", "\"playerSpawn\": { \"x\": 0, \"z\": 0 }", "'playerSpawn' at (0, 0) is not a walkable")]
    [InlineData("\"id\": \"mapa_teste\"", "\"id\": \"Mapa Teste\"", "must be lowercase")]
    [InlineData("\"door\" }", "\"lava\" }", "unknown tile 'lava'")]
    [InlineData("\"maxIdleTicks\": 3", "\"maxIdleTicks\": 0", "maxIdleTicks")]
    [InlineData("\"maxIdleTicks\": 3", "\"maxIdleTicks\": 2147483647", "maxIdleTicks' must be an integer from 1 to 1000")]
    [InlineData("\"wanderRadius\": 2", "\"wanderRadius\": 2147483647", "wanderRadius' must be an integer from 0 to 5")]
    [InlineData("\"x\": 2, \"z\": 1", "\"x\": 2, \"z\": 2", "'bots[0]' at (2, 2) is not a walkable")]
    public void Parse_InvalidData_ExplainsTheProblem(string find, string replace, string expectedMessage)
    {
        string json = ValidMap.Replace(find, replace);
        Assert.NotEqual(ValidMap, json);

        var error = Assert.Throws<GameDataException>(() => WorldMapLoader.Parse(json, "broken.json"));

        Assert.Contains("broken.json", error.Message);
        Assert.Contains(expectedMessage, error.Message);
    }

    [Fact]
    public void Parse_DuplicateBotIds_Throws()
    {
        string json = ValidMap.Replace(
            "\"bots\": [ {",
            "\"bots\": [ { \"id\": \"bot_a\", \"name\": \"B\", \"x\": 3, \"z\": 1, \"wanderRadius\": 1, \"minIdleTicks\": 1, \"maxIdleTicks\": 1 }, {");

        var error = Assert.Throws<GameDataException>(() => WorldMapLoader.Parse(json, "dup.json"));
        Assert.Contains("duplicate bot id 'bot_a'", error.Message);
    }

    [Fact]
    public void Parse_InvalidJson_Throws()
    {
        Assert.Throws<GameDataException>(() => WorldMapLoader.Parse("{ nope", "bad.json"));
    }

    [Fact]
    public void Load_MissingFile_Throws()
    {
        Assert.Throws<GameDataException>(() => WorldMapLoader.Load(Path.Combine(Path.GetTempPath(), "nao_existe_ravenscape.json")));
    }

    [Fact]
    public void RealTestMap_LoadsAndIsConsistent()
    {
        var map = WorldMapLoader.Load(Path.Combine(RepositoryPaths.Data, "world", "campo_de_testes.json"));

        Assert.Equal(64, map.Collision.Width);
        Assert.Equal(64, map.Collision.Height);
        Assert.Equal(4, map.Collision.FindTiles(TileKind.Door).Count());
        Assert.Equal(3, map.Bots.Count);
    }

    [Fact]
    public void RealTestMap_EveryDoorCanBeReachedFromSpawn()
    {
        var map = WorldMapLoader.Load(Path.Combine(RepositoryPaths.Data, "world", "campo_de_testes.json"));
        var doorsOpen = new AllDoorsOpen(map.Collision);

        foreach (var door in map.Collision.FindTiles(TileKind.Door))
        {
            var path = Pathfinder.FindPathToCardinalNeighbour(doorsOpen, map.PlayerSpawn, door, 64 * 64);
            Assert.True(path.ReachedGoal, $"Door {door} unreachable from spawn.");
        }
    }

    private sealed class AllDoorsOpen : ITileWalkability
    {
        private readonly CollisionMap _map;

        public AllDoorsOpen(CollisionMap map) => _map = map;

        public bool IsWalkable(TilePosition tile) => _map.GetTile(tile) is TileKind.Floor or TileKind.Door;
    }
}

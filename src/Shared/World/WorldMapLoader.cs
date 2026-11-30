using Ravenscape.Shared.Data;
using System.Text.Json;
using System.Text.RegularExpressions;
using Ravenscape.Shared.Rules;

namespace Ravenscape.Shared.World;

/// <summary>
/// Reads and validates a map file. Every problem becomes a <see cref="GameDataException"/>
/// naming the file and the exact spot, so broken data fails at load time, not mid-game.
/// </summary>
public static partial class WorldMapLoader
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
    };

    private static readonly Dictionary<string, TileKind> TileKindsByName = new(StringComparer.Ordinal)
    {
        ["floor"] = TileKind.Floor,
        ["wall"] = TileKind.Wall,
        ["door"] = TileKind.Door,
        ["water"] = TileKind.Water,
    };

    private static readonly Dictionary<string, GroundKind> GroundKindsByName = new(StringComparer.Ordinal)
    {
        ["grass"] = GroundKind.Grass,
        ["path"] = GroundKind.Path,
        ["stone"] = GroundKind.Stone,
        ["sand"] = GroundKind.Sand,
        ["dirt"] = GroundKind.Dirt,
        ["wild"] = GroundKind.WildGround,
        ["wood"] = GroundKind.Wood,
        ["riverbed"] = GroundKind.Riverbed,
        ["forest"] = GroundKind.ForestFloor,
    };

    public static WorldMap Load(string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        string json;
        try
        {
            json = File.ReadAllText(filePath);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new GameDataException($"Cannot read map file '{filePath}': {ex.Message}", ex);
        }

        return Parse(json, filePath);
    }

    public static WorldMap Parse(string json, string sourceName)
    {
        WorldMapFileModel? model;
        try
        {
            model = JsonSerializer.Deserialize<WorldMapFileModel>(json, JsonOptions);
        }
        catch (JsonException ex)
        {
            throw new GameDataException($"{sourceName}: invalid JSON: {ex.Message}", ex);
        }

        if (model is null)
            throw new GameDataException($"{sourceName}: file is empty.");

        return Build(model, sourceName);
    }

    private static WorldMap Build(WorldMapFileModel model, string source)
    {
        string id = RequireId(model.Id, source, "id");
        string name = Require(model.Name, source, "name");
        var legend = ParseLegend(model.Legend, source);
        var (collision, ground) = ParseRows(model.Rows, legend, source);

        var objects = ParseObjects(model.Objects, collision, source);
        var occupied = objects.Select(o => o.Position).ToHashSet();

        var spawn = ParseTile(model.PlayerSpawn, source, "playerSpawn");
        RequireWalkable(collision, spawn, source, "playerSpawn");
        RequireFree(occupied, spawn, source, "playerSpawn");
        var bots = ParseBots(model.Bots, collision, source);
        for (int i = 0; i < bots.Count; i++)
            RequireFree(occupied, bots[i].Position, source, $"bots[{i}]");

        var regions = WorldMapAreasParser.ParseRegions(model.Regions, collision, source);
        var buildings = WorldMapAreasParser.ParseBuildings(model.Buildings, collision, source);
        var decorations = WorldMapDecorationsParser.Parse(model.Decorations, collision, source);
        string defaultAtmosphere = model.DefaultAtmosphere is null ? "fields" : RequireId(model.DefaultAtmosphere, source, "defaultAtmosphere");
        return new WorldMap(id, name, collision, spawn, bots, objects, ground, regions, buildings, defaultAtmosphere, decorations);
    }

    /// <summary>Objects stand on floor tiles, one per tile. Whether the type exists is checked by the data validator.</summary>
    private static List<MapObjectPlacement> ParseObjects(List<ObjectFileModel>? objects, CollisionMap collision, string source)
    {
        var result = new List<MapObjectPlacement>();
        var used = new HashSet<TilePosition>();
        foreach (var (entry, index) in (objects ?? new List<ObjectFileModel>()).Select((o, i) => (o, i)))
        {
            string field = $"objects[{index}]";
            string type = RequireId(entry.Type, source, $"{field}.type");
            var position = ParseTile(new TileFileModel { X = entry.X, Z = entry.Z }, source, field);
            RequireWalkable(collision, position, source, field);
            if (!used.Add(position))
                throw new GameDataException($"{source}: '{field}' at {position} shares its tile with another object.");
            result.Add(new MapObjectPlacement(type, position));
        }

        return result;
    }

    private static void RequireFree(HashSet<TilePosition> occupied, TilePosition tile, string source, string field)
    {
        if (occupied.Contains(tile))
            throw new GameDataException($"{source}: '{field}' at {tile} is on top of an object.");
    }

    /// <summary>Legend values are "tile" or "tile:ground", e.g. "floor", "floor:path", "water".</summary>
    private static Dictionary<char, (TileKind Tile, GroundKind Ground)> ParseLegend(Dictionary<string, string>? legend, string source)
    {
        if (legend is null || legend.Count == 0)
            throw new GameDataException($"{source}: 'legend' is required.");

        var result = new Dictionary<char, (TileKind, GroundKind)>();
        foreach (var (symbol, value) in legend)
        {
            if (symbol.Length != 1)
                throw new GameDataException($"{source}: legend key '{symbol}' must be a single character.");

            string[] parts = value.Split(':');
            if (parts.Length > 2 || !TileKindsByName.TryGetValue(parts[0], out var kind))
                throw new GameDataException(
                    $"{source}: legend '{symbol}' uses unknown tile '{value}'. Known: {string.Join(", ", TileKindsByName.Keys)}.");

            var ground = DefaultGround(kind);
            if (parts.Length == 2 && !GroundKindsByName.TryGetValue(parts[1], out ground))
                throw new GameDataException(
                    $"{source}: legend '{symbol}' uses unknown ground '{parts[1]}'. Known: {string.Join(", ", GroundKindsByName.Keys)}.");
            result[symbol[0]] = (kind, ground);
        }

        return result;
    }

    private static GroundKind DefaultGround(TileKind kind) => kind switch
    {
        TileKind.Wall => GroundKind.Stone,
        TileKind.Door => GroundKind.Wood,
        TileKind.Water => GroundKind.Riverbed,
        _ => GroundKind.Grass,
    };

    private static (CollisionMap Collision, GroundMap Ground) ParseRows(List<string>? rows, Dictionary<char, (TileKind Tile, GroundKind Ground)> legend, string source)
    {
        if (rows is null || rows.Count == 0)
            throw new GameDataException($"{source}: 'rows' is required.");

        int width = rows[0].Length;
        if (width == 0)
            throw new GameDataException($"{source}: rows cannot be empty.");

        var tiles = new TileKind[width * rows.Count];
        var ground = new GroundKind[width * rows.Count];
        for (int z = 0; z < rows.Count; z++)
        {
            if (rows[z].Length != width)
                throw new GameDataException($"{source}: row {z} has {rows[z].Length} tiles; expected {width}.");

            for (int x = 0; x < width; x++)
            {
                if (!legend.TryGetValue(rows[z][x], out var entry))
                    throw new GameDataException($"{source}: unknown symbol '{rows[z][x]}' at ({x}, {z}).");
                tiles[(z * width) + x] = entry.Tile;
                ground[(z * width) + x] = entry.Ground;
            }
        }

        return (new CollisionMap(width, rows.Count, tiles), new GroundMap(width, rows.Count, ground));
    }

    private static List<BotSpawn> ParseBots(List<BotFileModel>? bots, CollisionMap collision, string source)
    {
        var result = new List<BotSpawn>();
        var seenIds = new HashSet<string>(StringComparer.Ordinal);
        foreach (var (bot, index) in (bots ?? new List<BotFileModel>()).Select((b, i) => (b, i)))
        {
            string field = $"bots[{index}]";
            string id = RequireId(bot.Id, source, $"{field}.id");
            if (!seenIds.Add(id))
                throw new GameDataException($"{source}: duplicate bot id '{id}'.");

            var position = ParseTile(new TileFileModel { X = bot.X, Z = bot.Z }, source, field);
            RequireWalkable(collision, position, source, field);
            int maxRadius = Math.Max(collision.Width, collision.Height);
            int radius = RequireRange(bot.WanderRadius, 0, maxRadius, source, $"{field}.wanderRadius");
            int minIdle = RequireRange(bot.MinIdleTicks, 1, BotRules.MaxIdleTicks, source, $"{field}.minIdleTicks");
            int maxIdle = RequireRange(bot.MaxIdleTicks, minIdle, BotRules.MaxIdleTicks, source, $"{field}.maxIdleTicks");

            result.Add(new BotSpawn(id, Require(bot.Name, source, $"{field}.name"), position, radius, minIdle, maxIdle));
        }

        return result;
    }

    private static TilePosition ParseTile(TileFileModel? tile, string source, string field)
    {
        if (tile?.X is not int x || tile.Z is not int z)
            throw new GameDataException($"{source}: '{field}' needs integer 'x' and 'z'.");
        return new TilePosition(x, z);
    }

    private static void RequireWalkable(CollisionMap collision, TilePosition tile, string source, string field)
    {
        if (!collision.IsWalkable(tile))
            throw new GameDataException($"{source}: '{field}' at {tile} is not a walkable floor tile.");
    }

    private static int RequireRange(int? value, int min, int max, string source, string field)
    {
        if (value is not int number || number < min || number > max)
            throw new GameDataException($"{source}: '{field}' must be an integer from {min} to {max}.");
        return number;
    }

    private static string Require(string? value, string source, string field)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new GameDataException($"{source}: '{field}' is required.");
        return value;
    }

    private static string RequireId(string? value, string source, string field)
    {
        string id = Require(value, source, field);
        if (!IdPattern().IsMatch(id))
            throw new GameDataException($"{source}: '{field}' = '{id}' must be lowercase letters, digits and underscores.");
        return id;
    }

    [GeneratedRegex("^[a-z][a-z0-9_]*$")]
    private static partial Regex IdPattern();
}

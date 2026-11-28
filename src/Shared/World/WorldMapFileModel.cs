namespace Ravenscape.Shared.World;

// JSON shape of data/world/*.json. Internal: only WorldMapLoader reads it, and the rest
// of the code sees the validated WorldMap instead.

internal sealed class WorldMapFileModel
{
    public string? Id { get; set; }

    public string? Name { get; set; }

    public Dictionary<string, string>? Legend { get; set; }

    public TileFileModel? PlayerSpawn { get; set; }

    public List<BotFileModel>? Bots { get; set; }

    public List<string>? Rows { get; set; }

    public List<ObjectFileModel>? Objects { get; set; }
}

internal sealed class ObjectFileModel
{
    public string? Type { get; set; }

    public int? X { get; set; }

    public int? Z { get; set; }
}

internal sealed class TileFileModel
{
    public int? X { get; set; }

    public int? Z { get; set; }
}

internal sealed class BotFileModel
{
    public string? Id { get; set; }

    public string? Name { get; set; }

    public int? X { get; set; }

    public int? Z { get; set; }

    public int? WanderRadius { get; set; }

    public int? MinIdleTicks { get; set; }

    public int? MaxIdleTicks { get; set; }
}

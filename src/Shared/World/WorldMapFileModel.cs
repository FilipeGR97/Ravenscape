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

    public List<RegionFileModel>? Regions { get; set; }

    public List<BuildingFileModel>? Buildings { get; set; }

    public List<DecorationFileModel>? Decorations { get; set; }

    public string? DefaultAtmosphere { get; set; }
}

internal sealed class RegionFileModel
{
    public string? Id { get; set; }

    public string? Name { get; set; }

    public string? Atmosphere { get; set; }

    public int? X { get; set; }

    public int? Z { get; set; }

    public int? Width { get; set; }

    public int? Height { get; set; }

    public bool? Wilderness { get; set; }
}

internal sealed class BuildingFileModel
{
    public int? X { get; set; }

    public int? Z { get; set; }

    public int? Width { get; set; }

    public int? Height { get; set; }

    public string? Style { get; set; }
}

internal sealed class DecorationFileModel
{
    public string? Type { get; set; }

    public int? X { get; set; }

    public int? Z { get; set; }

    public string? Facing { get; set; }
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

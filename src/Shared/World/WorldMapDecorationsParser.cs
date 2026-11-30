using Ravenscape.Shared.Data;

namespace Ravenscape.Shared.World;

/// <summary>Parses and checks the decorations of a map file. Whether the kind exists is checked by <see cref="GameContent"/>.</summary>
internal static class WorldMapDecorationsParser
{
    private static readonly Dictionary<string, Direction> Facings = new(StringComparer.Ordinal)
    {
        ["north"] = Direction.North,
        ["south"] = Direction.South,
        ["east"] = Direction.East,
        ["west"] = Direction.West,
    };

    public static List<MapDecoration> Parse(List<DecorationFileModel>? decorations, CollisionMap collision, string source)
    {
        var result = new List<MapDecoration>();
        var used = new HashSet<TilePosition>();
        foreach (var (entry, index) in (decorations ?? new List<DecorationFileModel>()).Select((d, i) => (d, i)))
        {
            string where = $"{source}: decorations[{index}]";
            string kind = DataIds.Require(entry.Type, $"{where}.type");
            if (entry.X is not int x || entry.Z is not int z)
                throw new GameDataException($"{where}: 'x' and 'z' are required.");

            var tile = new TilePosition(x, z);
            if (!collision.Contains(tile) || collision.GetTile(tile) != TileKind.Wall)
                throw new GameDataException($"{where}: {tile} must be a wall tile inside the map (decorations never change collision).");
            if (!used.Add(tile))
                throw new GameDataException($"{where}: {tile} already has a decoration.");

            var facing = ParseFacing(entry.Facing, kind, where);
            if (DecorationKinds.NeedsFacing(kind) && !collision.IsWalkable(tile.Step(facing)))
                throw new GameDataException($"{where}: '{entry.Facing}' side of {tile} must be a walkable floor tile.");
            result.Add(new MapDecoration(kind, tile, facing));
        }

        return result;
    }

    private static Direction ParseFacing(string? facing, string kind, string where)
    {
        if (facing is null)
        {
            if (DecorationKinds.NeedsFacing(kind))
                throw new GameDataException($"{where}: '{kind}' needs 'facing' ({string.Join(", ", Facings.Keys)}).");
            return Direction.South;
        }

        return Facings.TryGetValue(facing, out var direction)
            ? direction
            : throw new GameDataException($"{where}: unknown facing '{facing}'. Known: {string.Join(", ", Facings.Keys)}.");
    }
}

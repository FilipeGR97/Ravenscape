using Ravenscape.Client.Rendering;
using Ravenscape.Shared.Data;
using Ravenscape.Shared.Items;
using Ravenscape.Shared.Protocol;
using Ravenscape.Shared.Text;
using Ravenscape.Shared.World;

namespace Ravenscape.Client.Interaction;

/// <summary>What a tile is called and what it says when examined. Text only, all from data/.</summary>
public static class WorldDescriptions
{
    /// <summary>Action shown under the mouse ("Cortar Pinheiro", "Abrir porta"...), or null for nothing to do.</summary>
    public static string? ActionText(GameContent content, ObjectLayer objects, IReadOnlySet<TilePosition> openDoors, TilePosition tile)
    {
        if (objects.TryGet(tile, out var obj))
        {
            if (obj.Kind == WorldObjectKind.Fire)
                return content.Texts.Format(GameTextKeys.FireName);
            if (!content.ResourceNodes.TryGet(obj.TypeId, out var node))
                return null;
            if (obj.Depleted)
                return node.DepletedName;
            string key = node.Tool == ToolKind.Hatchet ? GameTextKeys.ActionChop : GameTextKeys.ActionMine;
            return content.Texts.Format(key, new Dictionary<string, string> { ["target"] = node.Name });
        }

        return content.Map.Collision.GetTile(tile) switch
        {
            TileKind.Door => content.Texts.Format(openDoors.Contains(tile) ? GameTextKeys.ActionCloseDoor : GameTextKeys.ActionOpenDoor),
            TileKind.Floor => content.Texts.Format(GameTextKeys.ActionWalk),
            _ => null,
        };
    }

    /// <summary>"Examinar" text for whatever stands on the tile, or null if there is nothing to describe.</summary>
    public static string? ExamineText(GameContent content, ObjectLayer objects, TilePosition tile)
    {
        if (!objects.TryGet(tile, out var obj))
            return null;
        if (obj.Kind == WorldObjectKind.Fire)
            return content.Texts.Format(GameTextKeys.FireExamine);
        if (!content.ResourceNodes.TryGet(obj.TypeId, out var node))
            return null;
        return obj.Depleted ? node.DepletedExamine : node.Examine;
    }
}

using Ravenscape.Shared.Items;

namespace Ravenscape.Shared.Gathering;

/// <summary>A gatherable world object (tree, rock) from data/world/resource_nodes.json.</summary>
/// <param name="DepleteChance">Chance that a successful attempt exhausts the node (1 = always).</param>
public sealed record ResourceNodeDefinition(
    string Id,
    string Name,
    string Examine,
    string DepletedName,
    string DepletedExamine,
    string SkillId,
    int Level,
    int Xp,
    string ProductItemId,
    ToolKind Tool,
    SuccessChance Success,
    decimal DepleteChance,
    int RespawnTicks);

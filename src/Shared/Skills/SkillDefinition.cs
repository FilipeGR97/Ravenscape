namespace Ravenscape.Shared.Skills;

/// <summary>One skill from data/skills/skills.json (schema in docs/HABILIDADES.md, section 9).</summary>
public sealed record SkillDefinition(
    string Id,
    string Name,
    SkillGroup Group,
    bool AffectsCombatLevel,
    int StartLevel);

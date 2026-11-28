namespace Ravenscape.Shared.Combat;

/// <summary>Combat tuning loaded from data/combat/combat_rules.json. Grows with Patch 4 (hit chance, max hit...).</summary>
public sealed record CombatRules(CombatLevelFormula CombatLevel);

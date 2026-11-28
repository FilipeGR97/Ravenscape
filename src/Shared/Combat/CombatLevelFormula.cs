namespace Ravenscape.Shared.Combat;

/// <summary>
/// Combat Level: one number that sums up a character's fighting power. Only combat skills
/// count. Coefficients come from data/combat/combat_rules.json; decimal arithmetic keeps
/// the floors exact (no 59.9999 turning a 60 into a 59).
/// </summary>
public sealed record CombatLevelFormula(decimal DefensiveWeight, decimal OffensiveWeight, decimal OffensiveLevelMultiplier)
{
    public int Calculate(CombatSkillLevels levels)
    {
        ArgumentNullException.ThrowIfNull(levels);
        levels.Validate();

        decimal defensive = DefensiveWeight * (levels.Defence + levels.Life);
        decimal offensive = OffensiveWeight * Math.Floor(OffensiveLevelMultiplier * levels.BestOffensive);
        return (int)Math.Floor(defensive + offensive);
    }
}

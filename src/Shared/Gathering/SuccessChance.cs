namespace Ravenscape.Shared.Gathering;

/// <summary>
/// Chance that one gathering attempt succeeds: starts at <see cref="AtRequiredLevel"/> when the
/// player has exactly the required level and grows <see cref="PerLevel"/> per extra level, up to <see cref="Max"/>.
/// </summary>
public sealed record SuccessChance(decimal AtRequiredLevel, decimal PerLevel, decimal Max)
{
    public decimal Evaluate(int playerLevel, int requiredLevel)
    {
        if (playerLevel < requiredLevel)
            return 0m;
        return Math.Min(Max, AtRequiredLevel + (PerLevel * (playerLevel - requiredLevel)));
    }
}

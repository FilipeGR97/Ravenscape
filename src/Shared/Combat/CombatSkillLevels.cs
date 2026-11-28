namespace Ravenscape.Shared.Combat;

/// <summary>The five combat skills that make up the Combat Level (docs/HABILIDADES.md, section 4).</summary>
public sealed record CombatSkillLevels(int Strength, int Ranged, int Magic, int Defence, int Life)
{
    public const int MinLevel = 1;
    public const int MaxLevel = 99;

    /// <summary>A brand-new character: everything at 1 except Life, which starts at 10.</summary>
    public static CombatSkillLevels NewCharacter { get; } = new(1, 1, 1, 1, 10);

    /// <summary>Only the best offensive skill counts, so training all three never inflates the level.</summary>
    public int BestOffensive => Math.Max(Strength, Math.Max(Ranged, Magic));

    public void Validate()
    {
        Check(Strength, nameof(Strength));
        Check(Ranged, nameof(Ranged));
        Check(Magic, nameof(Magic));
        Check(Defence, nameof(Defence));
        Check(Life, nameof(Life));
    }

    private static void Check(int level, string skill)
    {
        if (level is < MinLevel or > MaxLevel)
            throw new ArgumentOutOfRangeException(skill, level, $"Skill levels go from {MinLevel} to {MaxLevel}.");
    }
}

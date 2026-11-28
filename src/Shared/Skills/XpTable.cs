namespace Ravenscape.Shared.Skills;

/// <summary>
/// The single XP-per-level table for every skill. Exponential: the XP needed for each next
/// level grows by a fixed factor. Built once from data/skills/xp_curve.json; decimal math
/// keeps it identical on every machine.
/// </summary>
public sealed class XpTable
{
    public const int MinLevel = 1;

    // _totalForLevel[level] = total XP needed to reach that level. Index 0 is unused.
    private readonly long[] _totalForLevel;

    public XpTable(long firstLevelXp, decimal growthPerLevel, int maxLevel, long maxXp)
    {
        if (firstLevelXp < 1)
            throw new ArgumentOutOfRangeException(nameof(firstLevelXp), firstLevelXp, "Must be at least 1.");
        if (growthPerLevel < 1m)
            throw new ArgumentOutOfRangeException(nameof(growthPerLevel), growthPerLevel, "Must be at least 1 (never cheaper).");
        if (maxLevel < 2)
            throw new ArgumentOutOfRangeException(nameof(maxLevel), maxLevel, "Must be at least 2.");

        _totalForLevel = new long[maxLevel + 1];
        decimal factor = 1m;
        for (int level = MinLevel + 1; level <= maxLevel; level++)
        {
            _totalForLevel[level] = _totalForLevel[level - 1] + (long)Math.Floor(firstLevelXp * factor);
            factor *= growthPerLevel;
        }

        if (maxXp < _totalForLevel[maxLevel])
            throw new ArgumentOutOfRangeException(nameof(maxXp), maxXp, $"Must be at least the XP for level {maxLevel} ({_totalForLevel[maxLevel]}).");

        MaxLevel = maxLevel;
        MaxXp = maxXp;
    }

    public int MaxLevel { get; }

    /// <summary>XP stops accumulating here. Past the max level it only counts as a long-term goal.</summary>
    public long MaxXp { get; }

    public long TotalXpForLevel(int level)
    {
        if (level < MinLevel || level > MaxLevel)
            throw new ArgumentOutOfRangeException(nameof(level), level, $"Levels go from {MinLevel} to {MaxLevel}.");
        return _totalForLevel[level];
    }

    public int LevelForXp(long xp)
    {
        if (xp < 0)
            throw new ArgumentOutOfRangeException(nameof(xp), xp, "XP cannot be negative.");

        // Highest level whose requirement is <= xp.
        int index = Array.BinarySearch(_totalForLevel, MinLevel, MaxLevel, xp);
        return index >= 0 ? index : ~index - 1;
    }

    /// <summary>XP still missing for the next level; 0 at the max level.</summary>
    public long XpToNextLevel(long xp)
    {
        int level = LevelForXp(xp);
        return level >= MaxLevel ? 0 : _totalForLevel[level + 1] - xp;
    }
}

using Ravenscape.Shared.Skills;

namespace Ravenscape.Server.Skills;

/// <summary>XP per skill for one character. Levels are always derived from XP with the shared table.</summary>
public sealed class PlayerSkills
{
    private readonly SkillCatalog _catalog;
    private readonly Dictionary<string, long> _xp = new(StringComparer.Ordinal);

    /// <summary>A new character: every skill at its start level (Life at 10).</summary>
    public PlayerSkills(SkillCatalog catalog)
    {
        _catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
        foreach (var skill in catalog.Skills)
            _xp[skill.Id] = catalog.XpTable.TotalXpForLevel(skill.StartLevel);
    }

    public IReadOnlyDictionary<string, long> Xp => _xp;

    public long XpOf(string skillId) =>
        _xp.TryGetValue(skillId, out long xp) ? xp : throw new KeyNotFoundException($"Unknown skill '{skillId}'.");

    public int LevelOf(string skillId) => _catalog.XpTable.LevelForXp(XpOf(skillId));

    /// <returns>The new level if this gain crossed into a higher level, otherwise null.</returns>
    public int? AddXp(string skillId, int amount)
    {
        if (amount < 0)
            throw new ArgumentOutOfRangeException(nameof(amount), amount, "XP gains cannot be negative.");

        int before = LevelOf(skillId);
        _xp[skillId] = Math.Min(_catalog.XpTable.MaxXp, _xp[skillId] + amount);
        int after = LevelOf(skillId);
        return after > before ? after : null;
    }

    /// <summary>Restores saved XP. Never lowers a skill below its start level.</summary>
    public void Restore(string skillId, long xp)
    {
        if (!_catalog.TryGet(skillId, out var skill))
            throw new KeyNotFoundException($"Unknown skill '{skillId}'.");
        long minimum = _catalog.XpTable.TotalXpForLevel(skill.StartLevel);
        _xp[skillId] = Math.Clamp(xp, minimum, _catalog.XpTable.MaxXp);
    }
}

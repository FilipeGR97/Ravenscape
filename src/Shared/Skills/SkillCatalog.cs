namespace Ravenscape.Shared.Skills;

/// <summary>Every skill in the game plus the shared XP table. Loaded and validated by <see cref="SkillCatalogLoader"/>.</summary>
public sealed class SkillCatalog
{
    private readonly Dictionary<string, SkillDefinition> _byId;

    public SkillCatalog(IReadOnlyList<SkillDefinition> skills, XpTable xpTable)
    {
        Skills = skills ?? throw new ArgumentNullException(nameof(skills));
        XpTable = xpTable ?? throw new ArgumentNullException(nameof(xpTable));
        _byId = skills.ToDictionary(s => s.Id, StringComparer.Ordinal);
    }

    /// <summary>In file order, which is the order shown to the player.</summary>
    public IReadOnlyList<SkillDefinition> Skills { get; }

    public XpTable XpTable { get; }

    public bool TryGet(string id, out SkillDefinition skill) => _byId.TryGetValue(id, out skill!);

    public SkillDefinition Get(string id) =>
        _byId.TryGetValue(id, out var skill) ? skill : throw new KeyNotFoundException($"Unknown skill '{id}'.");
}

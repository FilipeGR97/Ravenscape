using System.Globalization;
using Godot;
using Ravenscape.Shared.Combat;
using Ravenscape.Shared.Skills;

namespace Ravenscape.Client.UI;

/// <summary>
/// Skills in a 3-column grid (icon placeholder + level), grouped as in the catalog. Hovering shows
/// current XP and what is left for the next level. Footer: Total Level and Combat Level.
/// </summary>
public partial class SkillsPanel : VBoxContainer
{
    private const int Columns = 3;
    private static readonly CultureInfo PtBr = CultureInfo.GetCultureInfo("pt-BR");

    private readonly Dictionary<string, Button> _cells = new(StringComparer.Ordinal);
    private SkillCatalog? _skills;
    private CombatLevelFormula? _combat;
    private Label _footer = null!;

    public override void _Ready() => Name = "Habilidades";

    public void Configure(SkillCatalog skills, CombatLevelFormula combat)
    {
        _skills = skills;
        _combat = combat;

        var grid = new GridContainer { Columns = Columns };
        grid.AddThemeConstantOverride("h_separation", 4);
        grid.AddThemeConstantOverride("v_separation", 4);
        AddChild(grid);
        foreach (var skill in skills.Skills.OrderBy(s => s.Group))
        {
            var cell = new Button { CustomMinimumSize = new Vector2(86, 40), FocusMode = FocusModeEnum.None };
            cell.AddThemeFontSizeOverride("font_size", 12);
            grid.AddChild(cell);
            _cells[skill.Id] = cell;
        }

        _footer = new Label();
        _footer.AddThemeColorOverride("font_color", UiStyle.Parchment);
        AddChild(_footer);
    }

    public void Show(IReadOnlyDictionary<string, long> skillXp)
    {
        if (_skills is null || _combat is null)
            return;

        var table = _skills.XpTable;
        int total = 0;
        foreach (var skill in _skills.Skills)
        {
            long xp = skillXp.GetValueOrDefault(skill.Id, table.TotalXpForLevel(skill.StartLevel));
            int level = table.LevelForXp(xp);
            total += level;
            var cell = _cells[skill.Id];
            cell.Text = $"{skill.Name}\n{level}";
            cell.TooltipText = level >= table.MaxLevel
                ? $"{skill.Name}: {xp.ToString("N0", PtBr)} XP (nível máximo)"
                : $"{skill.Name}: {xp.ToString("N0", PtBr)} XP\nFaltam {table.XpToNextLevel(xp).ToString("N0", PtBr)} XP para o nível {level + 1}";
        }

        int LevelOf(string id) => table.LevelForXp(skillXp.GetValueOrDefault(id, table.TotalXpForLevel(_skills.Get(id).StartLevel)));
        int combat = _combat.Calculate(new CombatSkillLevels(
            LevelOf("strength"), LevelOf("ranged"), LevelOf("magic"), LevelOf("defence"), LevelOf("life")));
        _footer.Text = $"Nível total: {total}    Nível de combate: {combat}";
    }
}

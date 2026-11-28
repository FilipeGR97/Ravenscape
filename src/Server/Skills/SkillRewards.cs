using Ravenscape.Server.Core;
using Ravenscape.Server.Players;
using Ravenscape.Shared.Protocol.Messages;
using Ravenscape.Shared.Text;

namespace Ravenscape.Server.Skills;

/// <summary>The one place XP is granted, so every gain produces the same feedback (XP drop, level-up text).</summary>
public static class SkillRewards
{
    public static void Grant(TickContext context, PlayerCharacter character, string skillId, int xp)
    {
        int? newLevel = character.Skills.AddXp(skillId, xp);
        character.MarkChanged();
        context.Emit(new XpGainedMessage(skillId, xp, newLevel));

        if (newLevel is int level)
        {
            string skillName = context.World.Content.Skills.Get(skillId).Name;
            context.Emit(Texts.Make(GameTextKeys.LevelUp, ("level", level.ToString()), ("skill", skillName)));
        }
    }
}

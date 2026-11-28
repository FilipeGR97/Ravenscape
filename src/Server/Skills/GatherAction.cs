using Ravenscape.Server.World;

namespace Ravenscape.Server.Skills;

/// <summary>Cutting or mining. <see cref="Target"/> changes when the player moves on to the next node by themselves.</summary>
public sealed class GatherAction : PlayerAction
{
    public GatherAction(ResourceNodeInstance target) => Target = target ?? throw new ArgumentNullException(nameof(target));

    public ResourceNodeInstance Target { get; set; }
}

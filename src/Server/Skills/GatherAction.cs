using Ravenscape.Server.World;

namespace Ravenscape.Server.Skills;

/// <summary>Cutting or mining one specific tree or rock, until it runs out.</summary>
public sealed class GatherAction : PlayerAction
{
    public GatherAction(ResourceNodeInstance target) => Target = target ?? throw new ArgumentNullException(nameof(target));

    public ResourceNodeInstance Target { get; }
}

using Ravenscape.Shared.Data;
using Ravenscape.Shared.Rules;

namespace Ravenscape.Integration.Tests;

/// <summary>The real game data, loaded once for tests that need to look things up.</summary>
public static class TestContent
{
    public static GameContent World { get; } = GameContent.Load(RepositoryPaths.Data, WorldRules.StartingMapId);
}

using Ravenscape.Shared.Data;
using Ravenscape.Shared.Tests.TestSupport;
using Ravenscape.Shared.World;

namespace Ravenscape.Shared.Tests.World;

public sealed class RunEnergyLoaderTests
{
    [Fact]
    public void RealData_Loads()
    {
        var settings = RunEnergyLoader.Load(RepositoryPaths.Data);

        Assert.True(settings.MaxEnergy > 0);
        Assert.True(settings.RegenPerTickResting >= settings.RegenPerTickMoving, "Standing still should recover at least as fast as walking.");
    }

    [Theory]
    [InlineData("""{ "drainPerTile": 1, "regenPerTickResting": 1, "regenPerTickMoving": 1, "minEnergyToStart": 1 }""")]
    [InlineData("""{ "maxEnergy": 100, "drainPerTile": 0, "regenPerTickResting": 1, "regenPerTickMoving": 1, "minEnergyToStart": 1 }""")]
    [InlineData("""{ "maxEnergy": 100, "drainPerTile": 1, "regenPerTickResting": 1, "regenPerTickMoving": 1, "minEnergyToStart": 101 }""")]
    [InlineData("""{ "maxEnergy": 100, "drainPerTile": 200, "regenPerTickResting": 1, "regenPerTickMoving": 1, "minEnergyToStart": 1 }""")]
    public void InvalidValues_AreRejected(string json)
    {
        Assert.Throws<GameDataException>(() => RunEnergyLoader.Parse(json, "test"));
    }
}

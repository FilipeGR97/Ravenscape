namespace Ravenscape.Shared.Tests;

public sealed class GameInfoTests
{
    [Fact]
    public void Name_IsRavenscape()
    {
        Assert.Equal("Ravenscape", GameInfo.Name);
    }
}

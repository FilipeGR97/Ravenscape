using Ravenscape.Shared.Protocol.Commands;
using Ravenscape.Shared.Protocol.Messages;

namespace Ravenscape.Shared.Tests.Protocol;

public sealed class ProtocolMessageTests
{
    [Fact]
    public void Messages_WithSameData_AreEqual()
    {
        // Value equality keeps messages safe to compare in tests and, later, to deduplicate on the wire.
        Assert.Equal(new WorldStateMessage(42), new WorldStateMessage(42));
        Assert.Equal(new SaveResultMessage(true, 7, null), new SaveResultMessage(true, 7, null));
        Assert.Equal(new RequestSaveCommand(), new RequestSaveCommand());
    }

    [Fact]
    public void Messages_WithDifferentData_AreNotEqual()
    {
        Assert.NotEqual(new WorldStateMessage(1), new WorldStateMessage(2));
        Assert.NotEqual(new GameLoadedMessage(5, true), new GameLoadedMessage(5, false));
    }
}

using Ravenscape.Shared.Protocol;
using Ravenscape.Shared.Protocol.Commands;
using Ravenscape.Shared.Protocol.Messages;

namespace Ravenscape.Shared.Tests.Protocol;

public sealed class ProtocolMessageTests
{
    [Fact]
    public void Messages_WithSameData_AreEqual()
    {
        // Value equality keeps messages safe to compare in tests and, later, to deduplicate on the wire.
        Assert.Equal(new SaveResultMessage(true, 7, null), new SaveResultMessage(true, 7, null));
        Assert.Equal(new RequestSaveCommand(), new RequestSaveCommand());
        Assert.Equal(new MoveToCommand(new(3, 4)), new MoveToCommand(new(3, 4)));
        Assert.Equal(new EntitySnapshot(1, EntityKind.Bot, "Iara", new(2, 2)), new EntitySnapshot(1, EntityKind.Bot, "Iara", new(2, 2)));
    }

    [Fact]
    public void Messages_WithDifferentData_AreNotEqual()
    {
        Assert.NotEqual(new MoveToCommand(new(1, 1)), new MoveToCommand(new(1, 2)));
        Assert.NotEqual(new GameLoadedMessage(5, true, "mapa", 1), new GameLoadedMessage(5, false, "mapa", 1));
    }
}

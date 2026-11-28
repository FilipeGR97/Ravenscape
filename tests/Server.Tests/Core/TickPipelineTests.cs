using Ravenscape.Server.Core;
using Ravenscape.Server.Tests.TestDoubles;
using Ravenscape.Shared.Protocol;

namespace Ravenscape.Server.Tests.Core;

public sealed class TickPipelineTests
{
    [Fact]
    public void Phases_AreDeclaredInDocumentedOrder()
    {
        // CLAUDE.md section 7: inputs -> movement -> NPCs -> combat -> skills -> saves -> state output.
        TickPhase[] expected =
        {
            TickPhase.Inputs, TickPhase.Movement, TickPhase.Npcs, TickPhase.Combat,
            TickPhase.Skills, TickPhase.Saves, TickPhase.StateOutput,
        };

        Assert.Equal(expected, Enum.GetValues<TickPhase>().OrderBy(p => (int)p));
    }

    [Fact]
    public void Run_ExecutesSystemsInPhaseOrder_RegardlessOfRegistrationOrder()
    {
        var log = new List<string>();
        var systems = Enum.GetValues<TickPhase>()
            .Reverse()
            .Select(phase => new RecordingSystem(phase, phase.ToString(), log));
        var pipeline = new TickPipeline(systems);

        pipeline.Run(NewContext());

        Assert.Equal(Enum.GetValues<TickPhase>().Select(p => p.ToString()), log);
    }

    [Fact]
    public void Run_SystemsInSamePhase_KeepRegistrationOrder()
    {
        var log = new List<string>();
        var pipeline = new TickPipeline(new ITickSystem[]
        {
            new RecordingSystem(TickPhase.Skills, "first", log),
            new RecordingSystem(TickPhase.Movement, "movement", log),
            new RecordingSystem(TickPhase.Skills, "second", log),
        });

        pipeline.Run(NewContext());

        Assert.Equal(new[] { "movement", "first", "second" }, log);
    }

    private static TickContext NewContext() => new(TestWorlds.State(), Array.Empty<ClientCommand>());

    private sealed class RecordingSystem : ITickSystem
    {
        private readonly string _name;
        private readonly List<string> _log;

        public RecordingSystem(TickPhase phase, string name, List<string> log)
        {
            Phase = phase;
            _name = name;
            _log = log;
        }

        public TickPhase Phase { get; }

        public void Process(TickContext context) => _log.Add(_name);
    }
}

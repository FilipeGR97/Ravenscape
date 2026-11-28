using System.Collections.Concurrent;
using System.Diagnostics;
using Ravenscape.Shared.Protocol;
using Ravenscape.Shared.Protocol.Messages;

namespace Ravenscape.Server.Core;

/// <summary>
/// Runs a <see cref="GameSimulation"/> on its own thread at a fixed tick rate, so the
/// client's frame rate never affects game timing. Only this thread touches the simulation;
/// other threads talk to it through the two concurrent queues.
/// </summary>
public sealed class SimulationHost : IDisposable
{
    private const int StateCreated = 0;
    private const int StateRunning = 1;
    private const int StateStopped = 2;

    private static readonly TimeSpan StopTimeout = TimeSpan.FromSeconds(10);

    private readonly GameSimulation _simulation;
    private readonly IGameLogger _logger;
    private readonly TickClock _clock;
    private readonly ConcurrentQueue<ClientCommand> _inbox = new();
    private readonly ConcurrentQueue<ServerMessage> _outbox = new();
    private readonly ManualResetEventSlim _stopSignal = new(false);
    private Thread? _thread;
    private int _state = StateCreated;
    private volatile bool _loopActive;
    private volatile bool _faulted;

    public SimulationHost(GameSimulation simulation, IGameLogger logger, TimeSpan tickDuration)
    {
        _simulation = simulation ?? throw new ArgumentNullException(nameof(simulation));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _clock = new TickClock(tickDuration, SimulationSettings.MaxCatchUpTicks);
    }

    public bool IsRunning => _loopActive;

    public bool IsFaulted => _faulted;

    public void Start()
    {
        if (Interlocked.CompareExchange(ref _state, StateRunning, StateCreated) != StateCreated)
            throw new InvalidOperationException("The simulation host can only be started once.");

        _outbox.Enqueue(_simulation.CreateLoadedMessage());
        _loopActive = true;
        // Background thread: a crashed client process must not hang on it. The final
        // save relies on Stop() being called, which IGameConnection.Dispose guarantees.
        _thread = new Thread(RunLoop) { IsBackground = true, Name = "Ravenscape simulation" };
        _thread.Start();
    }

    public void Post(ClientCommand command)
    {
        ArgumentNullException.ThrowIfNull(command);
        if (!IsRunning)
        {
            _logger.Warning($"Command {command.GetType().Name} ignored: the simulation is not running.");
            return;
        }

        _inbox.Enqueue(command);
    }

    public int Drain(ICollection<ServerMessage> buffer)
    {
        ArgumentNullException.ThrowIfNull(buffer);
        int count = 0;
        while (_outbox.TryDequeue(out var message))
        {
            buffer.Add(message);
            count++;
        }

        return count;
    }

    /// <summary>Stops ticking and performs the final save. Safe to call more than once.</summary>
    public void Stop()
    {
        if (Interlocked.Exchange(ref _state, StateStopped) != StateRunning)
            return;

        _stopSignal.Set();
        if (_thread is not null && !_thread.Join(StopTimeout))
            _logger.Error("Simulation thread did not stop in time. The final save may not have happened.");
    }

    public void Dispose()
    {
        Stop();
        // A thread that missed the stop timeout may still wait on the signal.
        if (_thread is null || !_thread.IsAlive)
            _stopSignal.Dispose();
    }

    private void RunLoop()
    {
        try
        {
            var stopwatch = Stopwatch.StartNew();
            var lastElapsed = TimeSpan.Zero;
            while (!_stopSignal.Wait(_clock.TimeUntilNextTick))
            {
                var now = stopwatch.Elapsed;
                int dueTicks = _clock.Advance(now - lastElapsed);
                lastElapsed = now;
                if (_clock.LastDroppedTicks > 0)
                    _logger.Warning($"Simulation fell behind and skipped {_clock.LastDroppedTicks} ticks.");

                for (int i = 0; i < dueTicks; i++)
                    RunOneTick();
            }

            _outbox.Enqueue(_simulation.SaveNow());
        }
        catch (Exception ex)
        {
            // State is unknown after an unexpected error, so nothing is saved: a broken
            // world must never overwrite the last good save.
            _faulted = true;
            _logger.Error($"Simulation crashed at tick {_simulation.CurrentTick}. Stopped without saving.", ex);
            _outbox.Enqueue(new SimulationFaultedMessage(ex.Message));
        }
        finally
        {
            _loopActive = false;
        }
    }

    private void RunOneTick()
    {
        while (_inbox.TryDequeue(out var command))
            _simulation.Enqueue(command);

        foreach (var message in _simulation.ProcessTick())
            _outbox.Enqueue(message);
    }
}

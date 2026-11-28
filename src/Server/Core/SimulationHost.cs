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

    // Start, Stop and Dispose may come from different threads; one lock keeps them ordered.
    private readonly object _lifecycleLock = new();
    private Thread? _thread;
    private volatile int _state = StateCreated;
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
        lock (_lifecycleLock)
        {
            if (_state != StateCreated)
                throw new InvalidOperationException("The simulation host can only be started once.");

            _state = StateRunning;
            _outbox.Enqueue(_simulation.CreateLoadedMessage());
            _loopActive = true;
            // Background thread: a crashed client process must not hang on it. The final
            // save relies on Stop() being called, which IGameConnection.Dispose guarantees.
            _thread = new Thread(RunLoop) { IsBackground = true, Name = "Ravenscape simulation" };
            _thread.Start();
        }
    }

    public void Post(ClientCommand command)
    {
        ArgumentNullException.ThrowIfNull(command);
        if (_state != StateRunning || !_loopActive)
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
        lock (_lifecycleLock)
        {
            bool wasRunning = _state == StateRunning;
            _state = StateStopped;
            if (!wasRunning)
                return;

            _stopSignal.Set();
            if (!_thread!.Join(StopTimeout))
                _logger.Error("Simulation thread did not stop in time. The final save may not have happened.");
        }
    }

    public void Dispose()
    {
        lock (_lifecycleLock)
        {
            Stop();
            // A thread that missed the stop timeout may still wait on the signal.
            if (_thread is null || !_thread.IsAlive)
                _stopSignal.Dispose();
        }
    }

    private void RunLoop()
    {
        try
        {
            var stopwatch = Stopwatch.StartNew();
            var lastElapsed = TimeSpan.Zero;
            while (!_stopSignal.Wait(RoundUpToMillisecond(_clock.TimeUntilNextTick)))
            {
                var now = stopwatch.Elapsed;
                int dueTicks = _clock.Advance(now - lastElapsed);
                lastElapsed = now;
                if (_clock.LastDroppedTicks > 0)
                    _logger.Warning($"Simulation fell behind and skipped {_clock.LastDroppedTicks} ticks.");

                for (int i = 0; i < dueTicks; i++)
                    RunOneTick();
            }

            DiscardUnprocessedCommands();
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

    private void DiscardUnprocessedCommands()
    {
        int discarded = 0;
        while (_inbox.TryDequeue(out _))
            discarded++;
        if (discarded > 0)
            _logger.Warning($"Simulation stopped with {discarded} unprocessed commands; they were discarded.");
    }

    // Wait() truncates to whole milliseconds; rounding up avoids a busy loop just before each tick.
    private static TimeSpan RoundUpToMillisecond(TimeSpan value) =>
        TimeSpan.FromMilliseconds(Math.Ceiling(value.TotalMilliseconds));
}

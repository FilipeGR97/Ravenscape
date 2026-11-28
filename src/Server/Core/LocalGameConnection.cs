using Ravenscape.Server.Persistence;
using Ravenscape.Shared.Protocol;

namespace Ravenscape.Server.Core;

/// <summary>
/// Offline implementation of <see cref="IGameConnection"/>: the simulation runs embedded
/// in the game process, on its own thread. Same contract a network connection will honour.
/// </summary>
public sealed class LocalGameConnection : IGameConnection
{
    private readonly ISaveRepository _repository;
    private readonly IGameLogger _logger;
    private readonly TimeProvider _timeProvider;
    private readonly SimulationSettings _settings;
    private SimulationHost? _host;
    private IDisposable? _sessionLock;

    public LocalGameConnection(
        ISaveRepository repository,
        IGameLogger logger,
        SimulationSettings? settings = null,
        TimeProvider? timeProvider = null)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _settings = settings ?? SimulationSettings.Default;
        _timeProvider = timeProvider ?? TimeProvider.System;
    }

    public bool IsConnected => _host?.IsRunning ?? false;

    public static LocalGameConnection CreateWithSaveFile(string saveFilePath, IGameLogger logger) =>
        new(new SqliteSaveRepository(saveFilePath), logger);

    /// <exception cref="PersistenceException">The save is in use by another session or could not be read.</exception>
    public void Connect()
    {
        if (_host is not null)
            throw new InvalidOperationException("Already connected.");

        var sessionLock = _repository.AcquireSessionLock();
        try
        {
            var simulation = GameSimulation.LoadOrCreate(_repository, _logger, _timeProvider, _settings);
            var host = new SimulationHost(simulation, _logger, _settings.TickDuration);
            host.Start();
            _host = host;
            _sessionLock = sessionLock;
        }
        catch
        {
            // Release the save for a retry; the caller still receives the original exception.
            sessionLock.Dispose();
            throw;
        }
    }

    public void Send(ClientCommand command)
    {
        if (_host is null)
            throw new InvalidOperationException("Call Connect before sending commands.");
        _host.Post(command);
    }

    public int ReceiveMessages(ICollection<ServerMessage> buffer)
    {
        ArgumentNullException.ThrowIfNull(buffer);
        return _host?.Drain(buffer) ?? 0;
    }

    /// <summary>Disconnects and saves. The offline equivalent of logging out.</summary>
    public void Dispose()
    {
        // Order matters: the final save must finish before another session may open the file.
        _host?.Dispose();
        _sessionLock?.Dispose();
        _sessionLock = null;
    }
}

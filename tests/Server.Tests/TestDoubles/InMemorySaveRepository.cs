using Ravenscape.Server.Persistence;

namespace Ravenscape.Server.Tests.TestDoubles;

public sealed class InMemorySaveRepository : ISaveRepository
{
    private readonly object _lock = new();
    private readonly List<SaveData> _saves = new();

    public InMemorySaveRepository(SaveData? initial = null)
    {
        if (initial is not null)
            _saves.Add(initial);
    }

    /// <summary>When true, every Save throws, simulating a full disk or a locked file.</summary>
    public bool FailSaves { get; set; }

    public bool FailLoads { get; set; }

    /// <summary>
    /// When true, Save throws a non-persistence exception: a bug, not a disk problem.
    /// SaveSystem does not catch it, so it reaches the host's crash path.
    /// </summary>
    public bool CrashOnSave { get; set; }

    public int ActiveSessionLocks { get; private set; }

    public IDisposable AcquireSessionLock()
    {
        lock (_lock)
        {
            if (ActiveSessionLocks > 0)
                throw new PersistenceException("Simulated save already in use.");
            ActiveSessionLocks++;
        }

        return new SessionLock(this);
    }

    public IReadOnlyList<SaveData> Saves
    {
        get
        {
            lock (_lock)
                return _saves.ToArray();
        }
    }

    public SaveData? Load()
    {
        if (FailLoads)
            throw new PersistenceException("Simulated corrupt save.");
        lock (_lock)
            return _saves.LastOrDefault();
    }

    public void Save(SaveData data)
    {
        if (CrashOnSave)
            throw new InvalidOperationException("Simulated bug during save.");
        if (FailSaves)
            throw new PersistenceException("Simulated disk failure.");
        lock (_lock)
            _saves.Add(data);
    }

    private sealed class SessionLock : IDisposable
    {
        private InMemorySaveRepository? _owner;

        public SessionLock(InMemorySaveRepository owner) => _owner = owner;

        public void Dispose()
        {
            var owner = Interlocked.Exchange(ref _owner, null);
            if (owner is null)
                return;
            lock (owner._lock)
                owner.ActiveSessionLocks--;
        }
    }
}

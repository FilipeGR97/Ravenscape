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
        if (FailSaves)
            throw new PersistenceException("Simulated disk failure.");
        lock (_lock)
            _saves.Add(data);
    }
}

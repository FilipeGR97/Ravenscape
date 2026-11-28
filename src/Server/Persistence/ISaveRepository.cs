namespace Ravenscape.Server.Persistence;

public interface ISaveRepository
{
    /// <summary>
    /// Claims the save for one game session until disposed. Without it, two open game
    /// instances would each save over the other's progress.
    /// </summary>
    /// <exception cref="PersistenceException">Another session already holds the save.</exception>
    IDisposable AcquireSessionLock();

    /// <returns>The saved game, or null when no save exists yet.</returns>
    /// <exception cref="PersistenceException">The save exists but cannot be read.</exception>
    SaveData? Load();

    /// <summary>Writes atomically: either the whole snapshot is stored or nothing changes.</summary>
    /// <exception cref="PersistenceException">The save could not be written.</exception>
    void Save(SaveData data);
}

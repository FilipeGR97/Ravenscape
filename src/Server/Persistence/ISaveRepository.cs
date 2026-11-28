namespace Ravenscape.Server.Persistence;

public interface ISaveRepository
{
    /// <returns>The saved game, or null when no save exists yet.</returns>
    /// <exception cref="PersistenceException">The save exists but cannot be read.</exception>
    SaveData? Load();

    /// <summary>Writes atomically: either the whole snapshot is stored or nothing changes.</summary>
    /// <exception cref="PersistenceException">The save could not be written.</exception>
    void Save(SaveData data);
}

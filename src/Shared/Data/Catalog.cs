namespace Ravenscape.Shared.Data;

/// <summary>Read-only id → entry lookup shared by every data catalog (items, resources, fires...).</summary>
public sealed class Catalog<T>
    where T : class
{
    private readonly Dictionary<string, T> _byId;

    public Catalog(IReadOnlyList<T> entries, Func<T, string> idOf, string kind)
    {
        ArgumentNullException.ThrowIfNull(entries);
        ArgumentNullException.ThrowIfNull(idOf);
        Entries = entries;
        Kind = kind;
        _byId = new Dictionary<string, T>(StringComparer.Ordinal);
        foreach (var entry in entries)
        {
            string id = idOf(entry);
            if (!_byId.TryAdd(id, entry))
                throw new GameDataException($"Duplicate {kind} id '{id}'.");
        }
    }

    public IReadOnlyList<T> Entries { get; }

    public string Kind { get; }

    public bool Contains(string id) => _byId.ContainsKey(id);

    public bool TryGet(string id, out T entry) => _byId.TryGetValue(id, out entry!);

    public T Get(string id) =>
        _byId.TryGetValue(id, out var entry) ? entry : throw new KeyNotFoundException($"Unknown {Kind} '{id}'.");
}

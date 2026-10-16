using System.Security.Cryptography;
namespace Recovered.GS.Configuration;

/// <summary>NEW finite shared IniFile cache for the verified original construction resource.</summary>
public sealed class New_VnChangeIniCache : IDisposable
{
    public const string OriginalPath = @"\script\online_activites\ini\VnChangeMain.ini";
    public const string OnlineOriginalPath = @"\script\online_activites\ini\VnOnlineMain.ini";
    private sealed class Entry(KIniFile table)
    {
        internal readonly KIniFile Table = table;
        internal int References = 1;
    }
    private readonly object _gate = new();
    private readonly string _directory;
    private readonly Dictionary<string, Entry> _entries = new(StringComparer.Ordinal);
    private bool _disposed;
    public New_VnChangeIniCache(string verifiedResourceDirectory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(verifiedResourceDirectory);
        _directory = Path.GetFullPath(verifiedResourceDirectory);
    }
    public int Load(string path)
    {
        ArgumentNullException.ThrowIfNull(path);
        lock (_gate)
        {
            Live();
            if (_entries.TryGetValue(path, out var old))
            {
                old.References = checked(old.References + 1);
                return 1;
            }
            string file; int size; string sha;
            if(path==OriginalPath){file="VnChangeMain.ini";size=26876;sha="c97361ec701973f83c1a1f340f52b22c9e6add8b50853f624696509a72c70cb1";}
            else if(path==OnlineOriginalPath){file="VnOnlineMain.ini";size=104254;sha="699cb5ea24a77b60c94860e4c17c4bc67d8d07a9941827175940f4187b3a3e51";}
            else return 0;
            byte[] bytes;
            try { bytes = File.ReadAllBytes(Path.Combine(_directory, file)); }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return 0; }
            if (bytes.Length != size || Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant() != sha)
                throw new InvalidDataException("vnchange_ini_original_identity_mismatch");
            _entries.Add(path, new Entry(new KIniFile(bytes)));
            return 1;
        }
    }
    public int Unload(string path)
    {
        ArgumentNullException.ThrowIfNull(path);
        lock (_gate)
        {
            Live();
            if (!_entries.TryGetValue(path, out var entry)) return 0;
            if (--entry.References == 0) _entries.Remove(path);
            return 1;
        }
    }
    public byte[] GetData(string path, byte[] section, byte[] key)
    {
        ArgumentNullException.ThrowIfNull(path);
        ArgumentNullException.ThrowIfNull(section);
        ArgumentNullException.ThrowIfNull(key);
        lock (_gate)
        {
            Live();
            return _entries.TryGetValue(path, out var entry)
                ? entry.Table.Recovered_GetString(section, key, null, 1024).Recovered_CopyBytes()
                : [];
        }
    }
    public int InspectReferenceCount(string path)
    {
        lock (_gate) { Live(); return _entries.TryGetValue(path, out var entry) ? entry.References : 0; }
    }
    private void Live() => ObjectDisposedException.ThrowIf(_disposed, this);
    public void Dispose()
    {
        lock (_gate) { if (_disposed) return; _disposed = true; _entries.Clear(); }
    }
}

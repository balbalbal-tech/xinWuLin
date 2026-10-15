using System.Security.Cryptography;

namespace Recovered.GS.Configuration;

/// <summary>NEW finite, shared owner for the five original plaintext gtask tables.
/// Mirrors recovered path-keyed Load/Unload reference counts. Share one owner across
/// participating VMs; disposing a single VM must not dispose this shared owner.</summary>
public sealed class New_GTaskTabFileCache : IDisposable
{
    private sealed class Entry(KTabFile table)
    {
        internal readonly KTabFile Table = table;
        internal int References = 1;
    }
    private readonly object _gate = new();
    private readonly string _directory;
    private readonly Dictionary<string, Entry> _entries = new(StringComparer.Ordinal);
    private bool _disposed;
    public New_GTaskTabFileCache(string verifiedResourceDirectory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(verifiedResourceDirectory);
        _directory = Path.GetFullPath(verifiedResourceDirectory);
    }

    private static (string File, int Size, string Hash)? Resource(string path) => path switch
    {
        @"\settings\gtask\gtask_main.txt" => ("gtask_main.txt", 98596, "7cdfe0a965c935fa7805b99f6277025f040a5f49cdcd98eae350f26b4842f926"),
        @"\settings\gtask\gtask_condition.txt" => ("gtask_condition.txt", 83139, "07142c8fc043276b71d4c61b16cfaadc86f86006f7c07672938e90ecc93af025"),
        @"\settings\gtask\gtask_prize.txt" => ("gtask_prize.txt", 61985, "2d0886728481f1f28d62b1bb35b8ca5f523c975e0767b7e5edfaa85fa951680f"),
        @"\settings\gtask\gtask_dialog.txt" => ("gtask_dialog.txt", 846291, "32bc47c3e363fb6b984f190d69725f6ae60259c5465fc4dad935127d7034bbea"),
        @"\settings\gtask\gtask_tsdl.txt" => ("gtask_tsdl.txt", 13322, "19c1e4f2f659f5c3f29118e610f172d2cfd577d6244aaaee024b2f71f7d42be3"),
        _ => null
    };

    public int Load(string path)
    {
        ArgumentNullException.ThrowIfNull(path);
        lock (_gate)
        {
            ThrowIfDisposed();
            if (_entries.TryGetValue(path, out var existing))
            {
                existing.References = checked(existing.References + 1);
                return 1;
            }
            var resource = Resource(path);
            if (resource is not { } source) return 0; // finite original resource domain
            byte[] bytes;
            try { bytes = File.ReadAllBytes(Path.Combine(_directory, source.File)); }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return 0; }
            if (bytes.Length != source.Size ||
                Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant() != source.Hash)
                throw new InvalidDataException("gtask_table_original_identity_mismatch");
            var table = new KTabFile(bytes, Recovered_TableInputForm.ConfirmedPlainBytes);
            _entries.Add(path, new Entry(table));
            return 1;
        }
    }

    // Original E85DDC returns 1 whenever a cache entry existed, including the
    // call that drops its final reference. The next call returns 0.
    public int Unload(string path)
    {
        ArgumentNullException.ThrowIfNull(path);
        lock (_gate)
        {
            ThrowIfDisposed();
            if (!_entries.TryGetValue(path, out var entry)) return 0;
            entry.References--;
            if (entry.References == 0) _entries.Remove(path);
            return 1;
        }
    }
    public int GetRowCount(string path)
    {
        lock (_gate) { ThrowIfDisposed(); return _entries.TryGetValue(path, out var e) ? e.Table.Recovered_RowCount : 0; }
    }
    public int GetColumnCount(string path)
    {
        lock (_gate) { ThrowIfDisposed(); return _entries.TryGetValue(path, out var e) ? e.Table.Recovered_ColumnCount : 0; }
    }
    public byte[] GetData(string path, int row, int column, byte[]? defaultValue = null, int encodingType = 0)
    {
        lock (_gate)
        {
            ThrowIfDisposed();
            if (!_entries.TryGetValue(path, out var e)) return [];
            RequireRawEncoding(encodingType);
            return e.Table.Recovered_GetString(row, column, defaultValue, 1024).Recovered_CopyBytes();
        }
    }
    public byte[] GetData(string path, int row, byte[] columnName, byte[]? defaultValue = null, int encodingType = 0)
    {
        ArgumentNullException.ThrowIfNull(columnName);
        lock (_gate)
        {
            ThrowIfDisposed();
            if (!_entries.TryGetValue(path, out var e)) return [];
            RequireRawEncoding(encodingType);
            int column = e.Table.Recovered_FindColumn(columnName);
            return e.Table.Recovered_GetString(row, column, defaultValue, 1024).Recovered_CopyBytes();
        }
    }
    public int InspectReferenceCount(string path)
    {
        lock (_gate) { ThrowIfDisposed(); return _entries.TryGetValue(path, out var e) ? e.References : 0; }
    }
    private static void RequireRawEncoding(int value)
    {
        if (value != 0) throw new NotSupportedException("gtask_table_encoding_transform_not_bound");
    }
    private void ThrowIfDisposed() => ObjectDisposedException.ThrowIf(_disposed, this);
    public void Dispose()
    {
        lock (_gate) { if (_disposed) return; _disposed = true; _entries.Clear(); }
    }
}

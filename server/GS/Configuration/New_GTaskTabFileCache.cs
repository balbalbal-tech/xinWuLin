using System.Security.Cryptography;

namespace Recovered.GS.Configuration;

/// <summary>NEW finite, shared owner for the original plaintext gtask and killer tables.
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
    private readonly string? _killerDirectory;
    private readonly Dictionary<string, Entry> _entries = new(StringComparer.Ordinal);
    private bool _disposed;
    public New_GTaskTabFileCache(string verifiedResourceDirectory, string? verifiedKillerResourceDirectory = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(verifiedResourceDirectory);
        _directory = Path.GetFullPath(verifiedResourceDirectory);
        _killerDirectory = verifiedKillerResourceDirectory is null ? null : Path.GetFullPath(verifiedKillerResourceDirectory);
    }

    private static (string File, int Size, string Hash)? Resource(string path) => path switch
    {
        @"\settings\gtask\gtask_main.txt" => ("gtask_main.txt", 98596, "7cdfe0a965c935fa7805b99f6277025f040a5f49cdcd98eae350f26b4842f926"),
        @"\settings\gtask\gtask_condition.txt" => ("gtask_condition.txt", 83139, "07142c8fc043276b71d4c61b16cfaadc86f86006f7c07672938e90ecc93af025"),
        @"\settings\gtask\gtask_prize.txt" => ("gtask_prize.txt", 61985, "2d0886728481f1f28d62b1bb35b8ca5f523c975e0767b7e5edfaa85fa951680f"),
        @"\settings\gtask\gtask_dialog.txt" => ("gtask_dialog.txt", 846291, "32bc47c3e363fb6b984f190d69725f6ae60259c5465fc4dad935127d7034bbea"),
        @"\settings\gtask\gtask_tsdl.txt" => ("gtask_tsdl.txt", 13322, "19c1e4f2f659f5c3f29118e610f172d2cfd577d6244aaaee024b2f71f7d42be3"),
        @"\settings\task\killer\killer_surname.txt" => ("killer_surname.txt", 796, "4fe46655c62b8f0d4b01d1b65b122314f21ba7273d823db99b99bef5b58366b5"),
        @"\settings\task\killer\killer_firstname.txt" => ("killer_firstname.txt", 842, "b7d220cb9ba627faa0aea80af983fbcbddf4fe75cefcf73b198a65be59184767"),
        @"\settings\task\killer\killer_mode.txt" => ("killer_mode.txt", 605, "f47208fa870248f9c3e59daaf0a3c134bcd8de03eb692108939d21e72d6bfe78"),
        @"\settings\task\killer\killer_pos.txt" => ("killer_pos.txt", 12629, "4cbabd9e54ede019a486362bbdb20ed413235cb676727d3a16ce02087109447f"),
        @"\settings\task\killer\killer_par_mode.txt" => ("killer_par_mode.txt", 215, "9660f7aa446103fa87d3f9e624177aa59083b568df49e3b076f955779eca6bec"),
        @"\settings\task\killer\award_medicine.txt" => ("award_medicine.txt", 847, "c41a9253fd8bbf918363d818294aaaafe47c1b9f710ff3d8d5ba9c6af640872e"),
        @"\settings\task\killer\killer_top_pos.txt" => ("killer_top_pos.txt", 4966, "a598840f63b57e4345658ac5e4227e75975986180a14c80dcda46590db539a5f"),
        @"\settings\task\killer\killer_top_mode.txt" => ("killer_top_mode.txt", 395, "f1ca6ee3aed2f53633d979d1e9e0ee116f92e5f88a90873c33c5752da5a6f943"),
        @"\settings\task\killer\killer_pay.txt" => ("killer_pay.txt", 1447, "31a9ca2f778246a48353efb27c117be05d6058413d294a8eccc548c64da8b77f"),
        @"\settings\task\killer\topkiller_equip.txt" => ("topkiller_equip.txt", 3899, "8f311174d172ed750d9a768220719bac9c620ef81347259a707d05b04d81093a"),
        @"\settings\task\killer\pos_trigger_id.txt" => ("pos_trigger_id.txt", 1039, "27fdc99afb1c0ded09b340ec02ccf300d4478db63ba05a9b75a79a8b6da3ae3f"),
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
            var directory = path.StartsWith(@"\settings\task\killer\", StringComparison.Ordinal)
                ? _killerDirectory : _directory;
            if (directory is null) return 0;
            byte[] bytes;
            try { bytes = File.ReadAllBytes(Path.Combine(directory, source.File)); }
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

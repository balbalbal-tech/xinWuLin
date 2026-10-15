using System.Globalization;
using System.Text;

namespace Jianxia2.BusinessScripts;

/// <summary>Owned, loaded open-time table. This alone does not initialize an isolate or dispatch events.</summary>
public sealed class IsolateOpenTimeStore : IDisposable
{
    private readonly SortedDictionary<string, uint> _values = new(StringComparer.Ordinal);
    private readonly string _file;
    private readonly Func<long> _time;
    private readonly TimeZoneInfo _zone;
    private readonly Action<string> _log;
    private bool _disposed;
    public bool? LastSaveSucceeded { get; private set; }
    public string? LastSaveError { get; private set; }
    public int Count { get { RequireLive(); return _values.Count; } }

    private IsolateOpenTimeStore(string file, Func<long> time, TimeZoneInfo zone, Action<string> log)
    { _file = file; _time = time; _zone = zone; _log = log; }

    /// <summary>NEW host path policy: seed a dedicated mutable data directory, never overwrite original resources.</summary>
    public static IsolateOpenTimeStore Load(string originalTable, string dataDirectory,
        Action<string> log, Func<long>? timeSeconds = null, TimeZoneInfo? localTimeZone = null)
    {
        ArgumentNullException.ThrowIfNull(log);
        string seed = Path.GetFullPath(originalTable), directory = Path.GetFullPath(dataDirectory);
        string file = Path.Combine(directory, "isolate_online_time.txt");
        if (string.Equals(seed, file, StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("isolate_open_time_requires_separate_mutable_directory");
        Directory.CreateDirectory(directory);
        if (!File.Exists(file))
        {
            byte[] bytes = ReadTable(seed);
            // CreateNew prevents an intervening writer from being overwritten.
            using var output = new FileStream(file, FileMode.CreateNew, FileAccess.Write, FileShare.None);
            output.Write(bytes); output.Flush(true);
        }
        var owner = new IsolateOpenTimeStore(file,
            timeSeconds ?? (() => DateTimeOffset.UtcNow.ToUnixTimeSeconds()),
            localTimeZone ?? TimeZoneInfo.Local, log);
        try { owner.ReadRows(ReadTable(file)); return owner; }
        catch { owner.Dispose(); throw; }
    }

    // D6FD04: missing key in an actually loaded table returns zero, without inserting it.
    public uint Get(string scriptPath)
    { RequireLive(); ValidatePath(scriptPath); return _values.TryGetValue(scriptPath, out uint value) ? value : 0; }

    // D6FB78: change memory first; save failure is logged by D7006C and does not undo the change.
    public bool Update(string scriptPath, uint beginDate)
    {
        uint old = Get(scriptPath);
        if (old != 0 && LocalDate(old) >= beginDate) return false;
        uint now = unchecked((uint)_time());
        _values[scriptPath] = now;
        Save();
        _log($"isolate_open_time_updated:{scriptPath}:{old}:{now}");
        return true;
    }

    private uint LocalDate(uint seconds)
    {
        DateTimeOffset local = TimeZoneInfo.ConvertTime(DateTimeOffset.FromUnixTimeSeconds(seconds), _zone);
        return unchecked((uint)(local.Year * 10000 + local.Month * 100 + local.Day));
    }

    private void ReadRows(byte[] bytes)
    {
        // NEW bounded adapter domain: the fixed table uses ASCII paths. No encoding/case/slash normalization.
        string text = Encoding.Latin1.GetString(bytes);
        int row = 0;
        foreach (string line in text.Split('\n'))
        {
            string value = line.TrimEnd('\r');
            if (value.Length == 0) continue;
            row++;
            string[] cells = value.Split('\t');
            if (cells.Length < 3) throw new InvalidDataException("isolate_open_time_row_columns");
            ValidatePath(cells[0]);
            uint seconds = ParseWord(cells[1]);
            uint storedCheck = ParseWord(cells[2]);
            if (Checksum(cells[0], seconds) != storedCheck)
                _log($"isolate_open_time_checksum_mismatch:{row}:{cells[0]}");
            _values[cells[0]] = seconds; // Original logs bad checksums but still loads; last duplicate wins.
        }
    }

    private void Save()
    {
        string temporary = _file + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            var text = new StringBuilder();
            foreach (var row in _values)
            {
                DateTimeOffset local = TimeZoneInfo.ConvertTime(DateTimeOffset.FromUnixTimeSeconds(row.Value), _zone);
                uint date = unchecked((uint)(local.Year * 10000 + local.Month * 100 + local.Day));
                uint clock = unchecked((uint)(local.Hour * 10000 + local.Minute * 100 + local.Second));
                text.Append(row.Key).Append('\t').Append(row.Value.ToString(CultureInfo.InvariantCulture)).Append('\t')
                    .Append(Checksum(row.Key, row.Value).ToString(CultureInfo.InvariantCulture)).Append('\t')
                    .Append(date.ToString(CultureInfo.InvariantCulture)).Append('\t').Append(clock.ToString(CultureInfo.InvariantCulture)).Append('\n');
            }
            // NEW host persistence uses replace after a full flushed file; original table path remains untouched.
            using (var output = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            { output.Write(Encoding.ASCII.GetBytes(text.ToString())); output.Flush(true); }
            File.Move(temporary, _file, overwrite: true);
            LastSaveSucceeded = true; LastSaveError = null;
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            LastSaveSucceeded = false; LastSaveError = error.GetType().Name;
            _log("isolate_open_time_save_failed:" + LastSaveError);
        }
        finally
        {
            if (File.Exists(temporary))
            {
                try { File.Delete(temporary); }
                catch (Exception error) when (error is IOException or UnauthorizedAccessException)
                { _log("isolate_open_time_temporary_cleanup_failed:" + error.GetType().Name); }
            }
        }
    }

    // F566E9 then D70376. All operations are source wrap32, with signed bytes in the path hash.
    public static uint Checksum(string scriptPath, uint seconds)
    {
        ValidatePath(scriptPath);
        uint hash = 0;
        unchecked
        {
            for (int i = 0; i < scriptPath.Length; i++)
            {
                uint sum = hash + (uint)((i + 1) * (sbyte)(byte)scriptPath[i]);
                if (sum >= 0x8000000bU) sum -= 0x8000000bU;
                hash = 0U - sum * 17U;
            }
            hash ^= 0x12345678U;
            return (hash & 0x7fff0000U) | ((seconds * 0x830443U + 0xcc5fc3U) & 0xffffU);
        }
    }

    private static uint ParseWord(string value)
    {
        if (!long.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out long parsed)
            || parsed < int.MinValue || parsed > uint.MaxValue)
            throw new InvalidDataException("isolate_open_time_integer_domain");
        return unchecked((uint)parsed);
    }
    private static void ValidatePath(string path)
    {
        ArgumentNullException.ThrowIfNull(path);
        if (path.Length is 0 or > 255 || path.Any(c => c < 32 || c > 126))
            throw new InvalidDataException("NEW_isolate_open_time_ascii_path_domain");
    }
    private static byte[] ReadTable(string file)
    {
        using var input = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.Read);
        if (input.Length > 1024 * 1024) throw new InvalidDataException("NEW_isolate_open_time_table_budget");
        byte[] bytes = new byte[checked((int)input.Length)]; input.ReadExactly(bytes); return bytes;
    }
    private void RequireLive() { ObjectDisposedException.ThrowIf(_disposed, this); }
    public void Dispose() { if (_disposed) return; _disposed = true; _values.Clear(); }
}

using Jianxia2.GS;
using Recovered.GS.Configuration;

namespace Jianxia2.Server.GS.SystemTimeTask;

public sealed class Recovered_SystemTimeEntry(byte hour, byte minute, short sourceRow, uint scriptId, byte[] script)
{
    public byte Hour { get; } = hour;
    public byte Minute { get; } = minute;
    public short SourceRow { get; } = sourceRow;
    public uint ScriptId { get; } = scriptId;
    private readonly byte[] script = (byte[])script.Clone();
    public byte[] CopyScriptBytes() => (byte[])script.Clone();
    public uint Key => (uint)(Hour * 100 + Minute);
}

/// <summary>Mandatory source effects. Calls must synchronously execute or throw;
/// no default logger-only substitute for the script executor is supplied.</summary>
public interface IExternal_SystemTimeTaskCalls
{
    uint ReadFreshFrame();
    void LogDispatch(Recovered_SystemTimeEntry entry, uint capturedFrame);
    void Execute7eda68(uint scriptId, string function, ReadOnlyMemory<byte> emptyArgument, int rawEcx);
    void LogClockRegression(int previousHour, int previousMinute, int hour, int minute);
    void LogLoaded(int actualEntries, int sourceRows);
}

/// <summary>Finite stable-table KSystemTimeTask owner, not a Host scheduler.</summary>
public sealed class Recovered_SystemTimeTask(IExternal_SystemTimeTaskCalls calls)
{
    private readonly IExternal_SystemTimeTaskCalls calls = calls ?? throw new ArgumentNullException(nameof(calls));
    private readonly SortedDictionary<uint, List<Recovered_SystemTimeEntry>> entries = new();
    private List<Recovered_SystemTimeEntry>? pending;
    private int cursor;
    private int minute = -1, hour = -1; // d5f3d7/d5f3e2
    private bool loaded, busy;
    public (int Hour, int Minute, int Pending) Inspect() => (hour, minute, (pending?.Count ?? 0) - cursor);
    public int Count => entries.Values.Sum(x => x.Count);

    public void LoadConfirmedPlainFile(string path)
    {
        Enter();
        try { ResetAtD5f892(); LoadCore(new KTabFile(File.ReadAllBytes(path), Recovered_TableInputForm.ConfirmedPlainBytes)); }
        finally { busy = false; }
    }
    public void Load(KTabFile table)
    {
        ArgumentNullException.ThrowIfNull(table);
        Enter();
        try { ResetAtD5f892(); LoadCore(table); }
        finally { busy = false; }
    }
    private void ResetAtD5f892()
    {
        minute = -1; hour = -1; entries.Clear(); pending = null; cursor = 0; loaded = false;
    }
    private void LoadCore(KTabFile table)
    {
        int hc = table.Recovered_FindColumn("HOUR"u8), mc = table.Recovered_FindColumn("MIN"u8), sc = table.Recovered_FindColumn("SCRIPT"u8);
        for (int row = 2; row <= table.Recovered_RowCount; ++row)
        {
            byte h = unchecked((byte)table.Recovered_GetInteger(row, hc, -1).Value);
            byte m = unchecked((byte)table.Recovered_GetInteger(row, mc, -1).Value);
            byte[] path = table.Recovered_GetString(row, sc, capacity: 260).Recovered_CopyBytes();
            // f5680b(empty) is the final XOR without a loop body. Nonempty reuses recovered hash.
            uint hash = path.Length == 0 ? 0x12345678u : Recovered_KapkArchive.FilenameHash(path);
            var entry = new Recovered_SystemTimeEntry(h, m, unchecked((short)row), hash, path);
            if (!entries.TryGetValue(entry.Key, out var group)) entries.Add(entry.Key, group = new());
            group.Add(entry); // multimap insert_equal preserves equal-key insertion order
        }
        calls.LogLoaded(Count, table.Recovered_RowCount - 1);
        loaded = true;
    }

    public int AdvanceAtD5f93a(int capturedHour, int capturedMinute)
    {
        // NEW finite localtime domain / stable collection / successfully loaded qualification.
        if (capturedHour is < 0 or > 23 || capturedMinute is < 0 or > 59)
            throw new ArgumentOutOfRangeException(nameof(capturedHour));
        if (!loaded) throw new InvalidOperationException("Actual systemtimetask table must load successfully first.");
        Enter();
        try
        {
            if (DispatchOneAtD5fbb8() != 0) return 1;
            if (minute == capturedMinute) return 0; // source does not separately compare hour here
            if (minute < 0)
            {
                minute = (capturedMinute + 59) % 60;
                hour = capturedHour;
                if (capturedMinute == 0) hour = (capturedHour + 23) % 24;
            }
            uint before = (uint)(hour * 100 + minute), now = (uint)(capturedHour * 100 + capturedMinute);
            if (before < now || before == 2359 && now == 0)
            {
                minute = (minute + 1) % 60;
                if (minute == 0) hour = (hour + 1) % 24;
                entries.TryGetValue((uint)(hour * 100 + minute), out pending);
                cursor = 0;
                return DispatchOneAtD5fbb8();
            }
            calls.LogClockRegression(hour, minute, capturedHour, capturedMinute);
            hour = -2; minute = -1; // source commits these only after normal logger return
            return 0;
        }
        finally { busy = false; }
    }
    private int DispatchOneAtD5fbb8()
    {
        if (pending is null || cursor == pending.Count) return 0;
        var item = pending[cursor];
        uint frame = calls.ReadFreshFrame();
        calls.LogDispatch(item, frame);
        if (item.ScriptId != 0) calls.Execute7eda68(item.ScriptId, "main", ReadOnlyMemory<byte>.Empty, -1);
        ++cursor; // exceptions preserve pending item; caller policy decides whether to retry
        return 1;
    }
    private void Enter()
    {
        if (busy) throw new InvalidOperationException("NEW stable-table domain rejects reentrant load/advance.");
        busy = true;
    }
}

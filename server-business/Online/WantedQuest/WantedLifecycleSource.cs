using System.Collections.ObjectModel;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace Jianxia2.BusinessHost.WantedQuest;

/// <summary>Finite pinned ordinary source in the NEW modern Lua host. No old VM or world-spawn equivalence.</summary>
public static class WantedLifecycleSource
{
    public const string Commit = WantedTurnInSource.Commit;
    public const string Entry = "WantedOfficerMain";
    private static readonly (string Path, string Blob)[] Inputs =
    [
        ("script/task/killer/killer_head.lua", "73c78e45d109f23fcbf3ab2aefc93d07f7d77e9e"),
        ("script/中原二区/成都/npc/捕头.lua", "4f2be387a03fe03dbb7bab26d90ea42de40ee4e0"),
        ("script/system_switch_config.lua", "860467f047e1d1417d237bb230b218ddc4008504"),
        ("script/class/ktabfile.lua", "941d42828e3fa62ae417795832514b948fe288b2"),
        ("settings/task/killer/killer_surname.txt", "5f521df6e31a786d9447f4e331f33bed1c242a34"),
        ("settings/task/killer/killer_firstname.txt", "4e57f19331f6400d2b23ac9e57d0b50cedd96095"),
        ("settings/task/killer/killer_mode.txt", "e75ce797eb2c4661eb28d4399b249fa1185c6a7f"),
        ("settings/task/killer/killer_pos.txt", "9209288c1d3691be6eb1de6fce4ba900ff6f331d"),
        ("settings/task/killer/pos_trigger_id.txt", "30a62d912c5973bedfefac05d428eaa75fc264c2"),
        ("settings/trigger/time.txt", "a293d704cbc64ad592d3ccc2403cfc17c549b694"),
        ("settings/trigger/rect.txt", "26bda679191b522d8b77b1d7b437a873b3b132de")
    ];

    public static IReadOnlyList<string> MenuCallbacks { get; } = Array.AsReadOnly(new[]
    { "Task_Confirm", "Task_Finish", "Task_Cancel", "Task_CancelConfirm", "Task_Show", "Task_Backdrop", "Taks_Exit", "Task_Exit" });
    public static IReadOnlyList<string> ServerCallbacks { get; } = Array.AsReadOnly(new[] { "TimeOut", "CreateKiller" });
    public static IReadOnlyList<string> RequiredHostApis { get; } = Array.AsReadOnly(WantedTurnInSource.RequiredHostApis.Concat(new[]
    {
        "GetWorldPos", "GetLevel", "GetTime", "IsSubSystemOpen", "CreateTrigger", "GetTrigger", "ContinueTimer",
        "RemoveTrigger", "TaskTip", "GetReputation", "Msg2Player", "CreateNpc", "SetNpcLifeTime", "SetNpcScript"
    }).Distinct(StringComparer.Ordinal).ToArray());

    /// <summary>
    /// sourceRoot is dataRoot/LifecycleSources; sibling dataRoot/TurnInSources supplies the
    /// existing, independently verified Task_Finish assembly. No source executes Include.
    /// </summary>
    public static byte[] BuildBytes(string sourceRoot)
    {
        var raw = ReadAll(sourceRoot);
        _ = Catalog(raw); // fail admission before emitting malformed or incompatible rows
        using var output = new MemoryStream();
        void New(string text) => output.Write(Encoding.ASCII.GetBytes(text));
        void Span(int source, int first, int last)
        {
            New("\n-- verified lifecycle source[" + source + "] lines " + first + "-" + last + "\n");
            output.Write(Lines(raw[source], first, last));
        }
        New("-- NEW finite wanted lifecycle assembly; gs@" + Commit + "; modern Lua only.\n");
        string parent = Path.GetDirectoryName(Path.GetFullPath(sourceRoot).TrimEnd(Path.DirectorySeparatorChar))
            ?? throw new InvalidDataException("wanted_lifecycle_source_parent");
        output.Write(WantedTurnInSource.BuildBytes(Path.Combine(parent, "TurnInSources")));
        Span(0, 32, 52);
        Span(2, 28, 28);
        Span(2, 163, 165); // original IsSSstemOpen -> actual host switch26 observation

        // NEW bounded Lua-resident table backend. Cell strings preserve original bytes,
        // physical row numbers and source order. No host call per cell, no row truncation.
        New("\ndo\nlocal tables = {}\n");
        string[] names = ["tabKillerSurname", "tabKillerFirstname", "tabKillerMode", "tabKillerPos", "tabTriggerID"];
        for (int i = 0; i < names.Length; i++)
        {
            byte[][] rows = PhysicalRows(raw[i + 4]);
            byte[][] headers = Cells(rows[0]);
            New("tables[\"" + names[i] + "\"] = { count = " + rows.Length + ", columns = {");
            for (int c = 0; c < headers.Length; c++) New("[" + Quote(headers[c]) + "]=" + (c + 1) + ",");
            New("}, rows = {\n");
            for (int r = 2; r < rows.Length; r++)
                New("[" + (r + 1) + "]={" + string.Join(',', Cells(rows[r]).Select(Quote)) + "},\n");
            New("}}\n");
        }
        New("""

local function TabFile_GetData(filename,row,column,empty,encoding)
    local t=tables[filename]
    if not t or empty~="" or encoding~=0 or not t.rows[row] or not t.columns[column] then
        return __WantedSourceError("wanted_lifecycle_table_cell")
    end
    return t.rows[row][t.columns[column]]
end
local function TabFile_GetRowCount(filename)
    local t=tables[filename]
    if not t then return __WantedSourceError("wanted_lifecycle_table_name") end
    return t.count
end
local KTabFile = {
""");
        Span(3, 45, 51);
        Span(3, 72, 83);
        New("\n}\n");
        foreach (string name in names)
            New(name + "={__filename=\"" + name + "\",__encodeType=0,getCell=KTabFile.getCell,getRow=KTabFile.getRow,selectRowNum=KTabFile.selectRowNum}\n");
        New("end\n");

        Span(0, 93, 230); // exact ordered random/name/template/position selection functions
        Span(0, 234, 266); // actual source; NEW host must throw at unsupported CreateNpc
        Span(0, 413, 444); // trigger lookup, timeout, punishment
        Span(0, 463, 466);
        New("\n-- NEW integral spelling at the cooldown-text boundary only.\n" +
            "nHour,nMinute,nSecond=__WantedDisplayInteger(nHour),__WantedDisplayInteger(nMinute),__WantedDisplayInteger(nSecond)\n");
        Span(0, 467, 502);
        New("\n-- NEW entry rename; original officer body below.\nfunction WantedOfficerMain()\n");
        Span(1, 10, 53);
        DisplayCoordinates();
        Span(1, 54, 68);
        DisplayCoordinates();
        Span(1, 69, 81);
        Span(1, 112, 157);
        DisplayCoordinates();
        Span(1, 158, 192);
        Span(1, 219, 263);
        New("\n-- NEW close-only spelling alias; original file defines only Taks_Exit.\nTask_Exit=Taks_Exit\n");
        return output.ToArray();

        void DisplayCoordinates() => New("\n-- NEW integral spelling at a coordinate-text boundary only.\nnMx,nMy=__WantedDisplayInteger(nMx),__WantedDisplayInteger(nMy)\n");
    }

    public static WantedLifecycleCatalog LoadCatalog(string sourceRoot) => Catalog(ReadAll(sourceRoot));

    private static byte[][] ReadAll(string root)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(root);
        return Inputs.Select(input => ReadVerified(root, input.Path, input.Blob)).ToArray();
    }
    private static byte[] ReadVerified(string root, string path, string blob)
    {
        using var stream = new FileStream(Path.Combine(root, path.Replace('/', Path.DirectorySeparatorChar)), FileMode.Open, FileAccess.Read, FileShare.Read);
        const int limit = 128 * 1024;
        byte[] buffer = new byte[limit + 1];
        int count = stream.ReadAtLeast(buffer, buffer.Length, throwOnEndOfStream: false);
        if (count > limit) throw new InvalidDataException("wanted_lifecycle_source_budget:" + path);
        byte[] bytes = buffer.AsSpan(0, count).ToArray();
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA1);
        hash.AppendData(Encoding.ASCII.GetBytes("blob " + count.ToString(CultureInfo.InvariantCulture) + "\0"));
        hash.AppendData(bytes);
        if (!Convert.ToHexString(hash.GetHashAndReset()).Equals(blob, StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("wanted_lifecycle_source_identity:" + path);
        return bytes;
    }
    private static ReadOnlySpan<byte> Lines(byte[] raw, int first, int last)
    {
        int line = 1, start = first == 1 ? 0 : -1;
        for (int i = 0; i < raw.Length; i++)
        {
            if (raw[i] != 10) continue;
            if (line == last && start >= 0) return raw.AsSpan(start, i + 1 - start);
            if (++line == first) start = i + 1;
        }
        if (line == last && start >= 0) return raw.AsSpan(start);
        throw new InvalidDataException("wanted_lifecycle_source_span");
    }
    private static byte[][] PhysicalRows(byte[] raw)
    {
        List<byte[]> rows = [];
        int start = 0;
        for (int i = 0; i < raw.Length; i++)
        {
            if (raw[i] != 10) continue;
            int length = i - start;
            if (length > 0 && raw[i - 1] == 13) length--;
            rows.Add(raw.AsSpan(start, length).ToArray()); start = i + 1;
        }
        if (start < raw.Length) rows.Add(raw.AsSpan(start).ToArray());
        return rows.ToArray();
    }
    private static byte[][] Cells(byte[] row)
    {
        List<byte[]> cells = []; int start = 0;
        for (int i = 0; i < row.Length; i++) if (row[i] == 9) { cells.Add(row.AsSpan(start, i - start).ToArray()); start = i + 1; }
        cells.Add(row.AsSpan(start).ToArray()); return cells.ToArray();
    }
    private static string Quote(byte[] cell) => "\"" + string.Concat(cell.Select(value => "\\" + value.ToString("D3", CultureInfo.InvariantCulture))) + "\"";
    private static WantedLifecycleCatalog Catalog(byte[][] raw)
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        var gbk = Encoding.GetEncoding(936, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback);
        string[][] Table(int index, string header, int count, int idColumn)
        {
            byte[][] rows = PhysicalRows(raw[index]);
            if (rows.Length != count + 2 || Encoding.ASCII.GetString(rows[0]) != header || rows[1].Length != 0)
                throw new InvalidDataException("wanted_lifecycle_table_rows:" + index);
            var cells = rows.Skip(2).Select(row => Cells(row).Select(gbk.GetString).ToArray()).ToArray();
            int columns = header.Split('\t').Length;
            if (cells.Any(row => row.Length != columns || row.Any(cell => cell.Length == 0 || cell.Any(char.IsControl))) ||
                cells.Select(row => Num(row[idColumn])).Distinct().Count() != count)
                throw new InvalidDataException("wanted_lifecycle_table_schema:" + index);
            return cells;
        }
        var surnames = Table(4, "SurnameID\tText", 100, 0).Select((r, i) => new WantedLifecycleName(i + 3, Num(r[0]), r[1])).ToArray();
        var firstnames = Table(5, "FirstnameID\tText", 100, 0).Select((r, i) => new WantedLifecycleName(i + 3, Num(r[0]), r[1])).ToArray();
        var templates = Table(6, "Level\tKillerID\tKillerMode", 36, 1).Select((r, i) => new WantedLifecycleTemplate(i + 3, Num(r[0]), Num(r[1]), r[2])).ToArray();
        var positions = Table(7, "Level\tPosID\tMapName\tMapID\tWorldX\tWorldY\tMapX\tMapY", 329, 1)
            .Select((r, i) => new WantedLifecyclePosition(i + 3, Num(r[0]), Num(r[1]), r[2], Num(r[3]), Num(r[4]), Num(r[5]), Num(r[6]), Num(r[7]))).ToArray();
        var triggers = Table(8, "PosID\tTriggerID\tCustomID\tText", 44, 0)
            .Select((r, i) => new WantedLifecycleTrigger(i + 3, Num(r[0]), Num(r[1]), Num(r[2]), r[3])).ToArray();
        string switchLine = Encoding.ASCII.GetString(Lines(raw[2], 70, 70));
        if (!switchLine.StartsWith("\t{26, 1, \"shashou\"}", StringComparison.Ordinal))
            throw new InvalidDataException("wanted_lifecycle_switch_config");
        string[][] timerRows = PhysicalRows(raw[9]).Select(row => Cells(row).Select(gbk.GetString).ToArray()).ToArray();
        string[] timer = timerRows.Single(row => row[0] == "400");
        if (!timer.SequenceEqual(new[] { "400", "0", "1800", "\\script\\task\\killer\\killer_head.lua", "TimeOut" }))
            throw new InvalidDataException("wanted_lifecycle_timer_config");
        string[][] rectRows = PhysicalRows(raw[10]).Select(row => Cells(row).Select(gbk.GetString).ToArray()).ToArray();
        foreach (int map in positions.Select(p => p.MapId).Distinct())
        {
            var trigger = triggers.Single(t => t.MapId == map);
            var rect = rectRows.Single(row => row[0] == trigger.TriggerId.ToString(CultureInfo.InvariantCulture));
            if (rect.Length != 9 || rect[1] != "0" || Num(rect[2]) != map || rect.Skip(3).Take(4).Any(value => value.Length != 0) ||
                rect[7] != "\\script\\task\\killer\\killer_head.lua" || rect[8] != "CreateKiller")
                throw new InvalidDataException("wanted_lifecycle_rect_config");
        }
        return new(surnames, firstnames, templates, positions, triggers, Num(timer[0]), Num(timer[2]));
    }
    private static int Num(string text) => int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out int value) && value > 0
        ? value : throw new InvalidDataException("wanted_lifecycle_table_number");
}

public sealed record WantedLifecycleName(int SourceLine, int Id, string Text);
public sealed record WantedLifecycleTemplate(int SourceLine, int Level, int Id, string Name);
public sealed record WantedLifecyclePosition(int SourceLine, int Level, int Id, string MapName, int MapId, int WorldX, int WorldY, int MapX, int MapY);
public sealed record WantedLifecycleTrigger(int SourceLine, int MapId, int TriggerId, int CustomId, string Text);
public sealed class WantedLifecycleCatalog
{
    public ReadOnlyCollection<WantedLifecycleName> Surnames { get; }
    public ReadOnlyCollection<WantedLifecycleName> Firstnames { get; }
    public ReadOnlyCollection<WantedLifecycleTemplate> Templates { get; }
    public ReadOnlyCollection<WantedLifecyclePosition> Positions { get; }
    public ReadOnlyCollection<WantedLifecycleTrigger> Triggers { get; }
    public int SwitchId => 26;
    public bool SwitchEnabled => true;
    public int TimerTriggerId { get; }
    public int TimerSeconds { get; }
    internal WantedLifecycleCatalog(WantedLifecycleName[] surnames, WantedLifecycleName[] firstnames,
        WantedLifecycleTemplate[] templates, WantedLifecyclePosition[] positions, WantedLifecycleTrigger[] triggers, int timerId, int timerSeconds)
    {
        Surnames = Array.AsReadOnly(surnames); Firstnames = Array.AsReadOnly(firstnames); Templates = Array.AsReadOnly(templates);
        Positions = Array.AsReadOnly(positions); Triggers = Array.AsReadOnly(triggers); TimerTriggerId = timerId; TimerSeconds = timerSeconds;
    }
    public string ResolveName(int surnameId, int firstnameId) =>
        Surnames.Single(value => value.Id == surnameId).Text + Firstnames.Single(value => value.Id == firstnameId).Text;
}

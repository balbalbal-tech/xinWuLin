using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace Jianxia2.BusinessHost.WantedQuest;

/// <summary>Finite, byte-pinned warrant source for the NEW protected modern Lua host.</summary>
public static class WantedWarrantSource
{
    public const string Commit = "5988037fa7f800370581c30c23d3b12a37655a9c";
    public const string Entry = "WantedWarrantOnUse";
    public const string CloseEntry = "WantedWarrantNothing";
    private static readonly (string Path, string Blob)[] Inputs =
    [
        ("script/item/tongjiling.lua", "5a4420223d14ac011823c7dbce3c2e8bc1b8492e"),
        ("script/task/killer/killer_head.lua", "73c78e45d109f23fcbf3ab2aefc93d07f7d77e9e"),
        ("script/lib/globalfunctions.lua", "ad7881bad03bc7b8a2d4af627899b694ca70f7f6"),
        ("script/class/ktabfile.lua", "941d42828e3fa62ae417795832514b948fe288b2"),
        ("settings/task/killer/killer_surname.txt", "5f521df6e31a786d9447f4e331f33bed1c242a34"),
        ("settings/task/killer/killer_firstname.txt", "4e57f19331f6400d2b23ac9e57d0b50cedd96095"),
        ("settings/task/killer/killer_pos.txt", "9209288c1d3691be6eb1de6fce4ba900ff6f331d"),
        ("settings/item/warrant-2-0-338.row", "ad0c6d677b680dada256ed9c8ff1f01ad46d372f")
    ];

    // Host must observe each reached task/time call separately. Unknown observations
    // throw; numeric observations use binary64. These are requirements, not defaults.
    public static IReadOnlyList<string> RequiredHostApis { get; } = Array.AsReadOnly(new[]
    { "GetTask", "GetTime", "Say", "Talk", "NewWorld", "SetFightState" });

    public static byte[] BuildBytes(string sourceRoot)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sourceRoot);
        byte[][] raw = Inputs.Select(input => ReadVerified(sourceRoot, input.Path, input.Blob)).ToArray();
        using var output = new MemoryStream();
        void New(string value) => output.Write(Encoding.ASCII.GetBytes(value));
        void Span(int source, int first, int last)
        {
            New("\n-- verified warrant source[" + source + "] lines " + first + "-" + last + "\n");
            output.Write(Lines(raw[source], first, last));
        }
        New("-- NEW finite wanted warrant assembly; gs@" + Commit + "; official modern Lua only.\n");
        Span(1, 32, 33);
        Span(1, 36, 37);
        Span(1, 46, 46);

        // Same bounded table backend as the already verified lifecycle assembly.
        // Copy raw cells as decimal escapes; physical rows and duplicate names survive.
        New("\ndo\nlocal tables = {}\n");
        string[] names = ["tabKillerSurname", "tabKillerFirstname", "tabKillerPos"];
        string[] headers = ["SurnameID\tText", "FirstnameID\tText", "Level\tPosID\tMapName\tMapID\tWorldX\tWorldY\tMapX\tMapY"];
        int[] counts = [100, 100, 329];
        for (int i = 0; i < names.Length; i++)
        {
            byte[][] rows = PhysicalRows(raw[i + 4]);
            if (rows.Length != counts[i] + 2 || Encoding.ASCII.GetString(rows[0]) != headers[i] || rows[1].Length != 0)
                throw new InvalidDataException("wanted_warrant_table_schema");
            byte[][] columns = Cells(rows[0]);
            New("tables[\"" + names[i] + "\"]={count=" + rows.Length + ",columns={");
            for (int c = 0; c < columns.Length; c++) New("[" + Quote(columns[c]) + "]=" + (c + 1) + ",");
            New("},rows={\n");
            for (int r = 2; r < rows.Length; r++)
            {
                byte[][] cells = Cells(rows[r]);
                if (cells.Length != columns.Length || cells.Any(cell => cell.Length == 0))
                    throw new InvalidDataException("wanted_warrant_table_schema");
                New("[" + (r + 1) + "]={" + string.Join(',', cells.Select(Quote)) + "},\n");
            }
            New("}}\n");
        }
        New("""

local function TabFile_GetData(filename,row,column,empty,encoding)
    local t=tables[filename]
    if not t or empty~="" or encoding~=0 or not t.rows[row] or not t.columns[column] then
        return __WantedSourceError("wanted_warrant_table_cell")
    end
    return t.rows[row][t.columns[column]]
end
local function TabFile_GetRowCount(filename)
    local t=tables[filename]
    if not t then return __WantedSourceError("wanted_warrant_table_name") end
    return t.count
end
local KTabFile={
""");
        Span(3, 45, 51);
        Span(3, 72, 83);
        New("\n}\n");
        foreach (string name in names)
            New(name + "={__filename=\"" + name + "\",__encodeType=0,getCell=KTabFile.getCell,getRow=KTabFile.getRow,selectRowNum=KTabFile.selectRowNum}\n");
        New("end\n");
        Span(1, 103, 115);
        Span(1, 192, 201);
        Span(1, 463, 466);
        New("\n-- NEW display-only integer spelling at the existing TurnTime boundary.\n" +
            "nHour,nMinute,nSecond=__WantedDisplayInteger(nHour),__WantedDisplayInteger(nMinute),__WantedDisplayInteger(nSecond)\n");
        Span(1, 467, 470);
        Span(2, 3746, 3755);

        // The exact original body closes over this NEW, item-local scalar adapter.
        // No tables cross the callback ABI, and no callback expression is executed.
        byte[] close = Literal(Lines(raw[0], 31, 31));
        byte[] travel = Literal(Lines(raw[0], 29, 29));
        int arguments = travel.AsSpan().IndexOf("(%d, %d, %d)"u8);
        if (arguments < 0) throw new InvalidDataException("wanted_warrant_option_literal");
        string pattern = Quote(new byte[] { (byte)'^' }.Concat(travel.Take(arguments))
            .Concat(Encoding.ASCII.GetBytes("%(%d+, %d+, %d+%)$")).ToArray());
        New("\ndo\nlocal hostSay=Say\nlocal closeOption=" + Quote(close) + "\nlocal travelPattern=" + pattern + "\n");
        New("""
local function Say(title,count,...)
    if type(title)~="string" or type(count)~="number" then
        return __WantedSourceError("wanted_warrant_say_arguments")
    end
    local size=__WantedWarrantOptionCount(...)
    if size~=count then return __WantedSourceError("wanted_warrant_say_options") end
    if count==0 then return hostSay(title,0) end
    local options=...
    if count~=1 and count~=2 then
        return __WantedSourceError("wanted_warrant_say_options")
    end
    if options[count]~=closeOption then return __WantedSourceError("wanted_warrant_say_close") end
    if count==1 then return hostSay(title,1,options[1]) end
    local remainder,matches=gsub(options[1],travelPattern,"")
    if matches~=1 or remainder~="" then return __WantedSourceError("wanted_warrant_say_travel") end
    return hostSay(title,2,options[1],options[2])
end
""");
        Span(0, 9, 47); // OnUse, go_to_kill_pos and nothing, all original bytes intact
        New("\n-- NEW fixed-entry aliases, no arbitrary function dispatch.\nWantedWarrantOnUse=OnUse\nWantedWarrantNothing=nothing\nend\n");
        return output.ToArray();
    }

    private static byte[] ReadVerified(string root, string path, string blob)
    {
        using var stream = new FileStream(Path.Combine(root, path.Replace('/', Path.DirectorySeparatorChar)), FileMode.Open, FileAccess.Read, FileShare.Read);
        const int limit = 128 * 1024;
        byte[] buffer = new byte[limit + 1];
        int count = stream.ReadAtLeast(buffer, buffer.Length, throwOnEndOfStream: false);
        if (count > limit) throw new InvalidDataException("wanted_warrant_source_budget:" + path);
        byte[] bytes = buffer.AsSpan(0, count).ToArray();
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA1);
        hash.AppendData(Encoding.ASCII.GetBytes("blob " + count.ToString(CultureInfo.InvariantCulture) + "\0"));
        hash.AppendData(bytes);
        if (!Convert.ToHexString(hash.GetHashAndReset()).Equals(blob, StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("wanted_warrant_source_identity:" + path);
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
        throw new InvalidDataException("wanted_warrant_source_span");
    }
    private static byte[] Literal(ReadOnlySpan<byte> line)
    {
        int start = line.IndexOf((byte)'"');
        if (start < 0) throw new InvalidDataException("wanted_warrant_option_literal");
        line = line[(start + 1)..];
        int end = line.IndexOf((byte)'"');
        if (end < 0) throw new InvalidDataException("wanted_warrant_option_literal");
        return line[..end].ToArray();
    }
    private static byte[][] PhysicalRows(byte[] raw)
    {
        List<byte[]> rows = []; int start = 0;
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
    private static string Quote(byte[] bytes) => "\"" + string.Concat(bytes.Select(b => "\\" + b.ToString("D3", CultureInfo.InvariantCulture))) + "\"";
}

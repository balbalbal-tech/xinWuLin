using System.Collections.ObjectModel;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace Jianxia2.BusinessHost.WantedCombat;

/// <summary>Pinned, source-ordered OnDeath in the NEW protected Lua host. No reward projection or state owner.</summary>
public static class WantedDeathSource
{
    public const string Commit = "5988037fa7f800370581c30c23d3b12a37655a9c";
    public const string Entry = "OnDeath";
    public const string Script = "\\script\\task\\killer\\killer_fight.lua";
    public const string CompanionScript = "\\script\\task\\killer\\killer_par_fight.lua";
    private static readonly (string Path, string Blob)[] Inputs =
    [
        ("script/task/killer/killer_fight.lua", "ce6fb2c4e7acdd699e18394f4765fe70c68ebb47"),
        ("script/task/killer/killer_head.lua", "73c78e45d109f23fcbf3ab2aefc93d07f7d77e9e"),
        ("script/lib/lingshi_head.lua", "132d8fd3609336d68d2b97a3a5dd31e34c0f6f34"),
        ("script/class/ktabfile.lua", "941d42828e3fa62ae417795832514b948fe288b2"),
        ("settings/task/killer/killer_surname.txt", "5f521df6e31a786d9447f4e331f33bed1c242a34"),
        ("settings/task/killer/killer_firstname.txt", "4e57f19331f6400d2b23ac9e57d0b50cedd96095"),
        ("settings/task/killer/killer_mode.txt", "e75ce797eb2c4661eb28d4399b249fa1185c6a7f"),
        ("settings/task/killer/killer_par_mode.txt", "6f0605315ea2b937d5b92a3811bb79ded88982f8"),
        ("script/task/killer/killer_par_fight.lua", "3505dd1c3f177f7267f56fe0e7fd5f14abd3aeec")
    ];

    public static IReadOnlyList<string> RequiredHostApis { get; } = Array.AsReadOnly(new[]
    {
        "GetTask", "SetTask", "random", "GetWorldPos", "SetNpcLifeTime", "SetNpcScript", "GetLevel",
        "ModifyExp", "Msg2Player", "TaskTip", "GetTrigger", "RemoveTrigger", "Talk", "CreateNpc", "AddItem"
    });
    public static IReadOnlyList<string> CompanionHostApis { get; } = Array.AsReadOnly(new[] { "SetNpcLifeTime", "SetNpcScript" });

    /// <summary>sourceRoot is the standalone DeathSources directory. No Include, GS, old VM, or live file loader.</summary>
    public static byte[] BuildBytes(string sourceRoot)
    {
        byte[][] raw = ReadAll(sourceRoot);
        _ = Catalog(raw);
        using var output = new MemoryStream();
        void New(string text) => output.Write(Encoding.ASCII.GetBytes(text));
        void Span(int source, int first, int last)
        {
            New("\n-- verified death source[" + source + "] lines " + first + "-" + last + "\n");
            output.Write(Lines(raw[source], first, last));
        }
        New("-- NEW finite source-ordered wanted death assembly; gs@" + Commit + "; modern Lua only.\n");
        Span(1, 32, 40);
        Span(2, 7, 7);
        Span(2, 25, 27);
        New("\ndo\nlocal tables = {}\n");
        string[] names = ["tabKillerSurname", "tabKillerFirstname", "tabKillerMode", "tabKillerParMode"];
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
        return __WantedSourceError("wanted_death_table_cell")
    end
    return t.rows[row][t.columns[column]]
end
local function TabFile_GetRowCount(filename)
    local t=tables[filename]
    if not t then return __WantedSourceError("wanted_death_table_name") end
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
        Span(1, 103, 115);
        Span(1, 270, 299);
        New("""

-- NEW local finite reply adapter. The host must have created and saved actual
-- entities before returning count plus five nil-padded scalar index slots.
-- Ordinary CreateKiller lives in a different module and keeps its single ID.
local hostCreateNpc=CreateNpc
local function CreateNpc(template,name,map,x,y,direction,requested,fight,radius)
    local count,a,b,c,d,e=hostCreateNpc(template,name,map,x,y,direction,requested,fight,radius)
    if type(count)~="number" or count~=floor(count) or count<0 or count>requested or requested<3 or requested>5 then
        return __WantedSourceError("wanted_death_companion_count")
    end
    local indices={[0]=a,[1]=b,[2]=c,[3]=d,[4]=e}
    for i=0,4 do
        local index=indices[i]
        if i<count then
            if type(index)~="number" or index~=floor(index) or index<1 or index>2147483647 then
                return __WantedSourceError("wanted_death_companion_index")
            end
            for j=0,i-1 do
                if indices[j]==index then return __WantedSourceError("wanted_death_companion_duplicate") end
            end
        elseif index~=nil then return __WantedSourceError("wanted_death_companion_padding") end
    end
    return count,indices
end
""");
        Span(0, 10, 31);
        New("\n-- NEW integral spelling at the experience-message boundary only, after actual ModifyExp.\nnExp=__WantedDisplayInteger(nExp)\n");
        Span(0, 32, 73);
        New("\n-- NEW integral spelling at the spirit-message boundary only, after actual task-counter write.\nnLSLevel=__WantedDisplayInteger(nLSLevel)\n");
        Span(0, 74, 78);
        return output.ToArray();
    }

    public static WantedDeathCatalog LoadCatalog(string sourceRoot) => Catalog(ReadAll(sourceRoot));

    /// <summary>Separate companion script: only actual lifetime zero followed by script clear; no rewards or RNG.</summary>
    public static byte[] BuildCompanionBytes(string sourceRoot)
    {
        byte[][] raw = ReadAll(sourceRoot);
        using var output = new MemoryStream();
        output.Write(Encoding.ASCII.GetBytes("-- NEW finite companion death assembly; gs@" + Commit + "; modern Lua only.\n"));
        output.Write(Lines(raw[8], 7, 15));
        return output.ToArray();
    }

    private static byte[][] ReadAll(string root)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(root);
        return Inputs.Select(input => ReadVerified(root, input.Path, input.Blob)).ToArray();
    }
    private static byte[] ReadVerified(string root, string path, string blob)
    {
        using var stream = new FileStream(Path.Combine(root, path.Replace('/', Path.DirectorySeparatorChar)), FileMode.Open, FileAccess.Read, FileShare.Read);
        const int limit = 32 * 1024;
        byte[] buffer = new byte[limit + 1];
        int count = stream.ReadAtLeast(buffer, buffer.Length, throwOnEndOfStream: false);
        if (count > limit) throw new InvalidDataException("wanted_death_source_budget:" + path);
        byte[] bytes = buffer.AsSpan(0, count).ToArray();
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA1);
        hash.AppendData(Encoding.ASCII.GetBytes("blob " + count.ToString(CultureInfo.InvariantCulture) + "\0"));
        hash.AppendData(bytes);
        if (!Convert.ToHexString(hash.GetHashAndReset()).Equals(blob, StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("wanted_death_source_identity:" + path);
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
        throw new InvalidDataException("wanted_death_source_span");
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
        for (int i = 0; i <= row.Length; i++)
            if (i == row.Length || row[i] == 9) { cells.Add(row.AsSpan(start, i - start).ToArray()); start = i + 1; }
        return cells.ToArray();
    }
    private static string Quote(byte[] bytes) => "\"" + string.Concat(bytes.Select(value => "\\" + value.ToString("D3", CultureInfo.InvariantCulture))) + "\"";
    private static WantedDeathCatalog Catalog(byte[][] raw)
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        Encoding gbk = Encoding.GetEncoding(936, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback);
        string[][] Table(int index, string header, int count, int uniqueColumn)
        {
            var rows = PhysicalRows(raw[index]);
            if (rows.Length != count + 2 || Encoding.ASCII.GetString(rows[0]) != header || rows[1].Length != 0)
                throw new InvalidDataException("wanted_death_table_header_count");
            var result = rows.Skip(2).Select(row => Cells(row).Select(gbk.GetString).ToArray()).ToArray();
            int width = header.Split('\t').Length;
            if (result.Any(row => row.Length != width || row.Any(string.IsNullOrEmpty)) || result.Select(row => row[uniqueColumn]).Distinct(StringComparer.Ordinal).Count() != count)
                throw new InvalidDataException("wanted_death_table_cells");
            return result;
        }
        var surnames = Table(4, "SurnameID\tText", 100, 0).Select((row, i) => new WantedDeathName(i + 3, Num(row[0]), row[1])).ToArray();
        var firstnames = Table(5, "FirstnameID\tText", 100, 0).Select((row, i) => new WantedDeathName(i + 3, Num(row[0]), row[1])).ToArray();
        var primary = Table(6, "Level\tKillerID\tKillerMode", 36, 1).Select((row, i) => new WantedDeathTemplate(i + 3, Num(row[0]), Num(row[1]), row[2])).ToArray();
        var companion = Table(7, "Level\tKillerParID\tKillerParMode", 9, 1).Select((row, i) => new WantedDeathTemplate(i + 3, Num(row[0]), Num(row[1]), row[2])).ToArray();
        if (primary.Any(template => !companion.Any(c => c.Level == template.Level)))
            throw new InvalidDataException("wanted_death_companion_level_missing");
        return new(surnames, firstnames, primary, companion);
    }
    private static int Num(string text) => int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out int value) && value > 0
        ? value : throw new InvalidDataException("wanted_death_table_number");
}

public sealed record WantedDeathName(int SourceLine, int Id, string Text);
public sealed record WantedDeathTemplate(int SourceLine, int Level, int Id, string Name);
public sealed class WantedDeathCatalog
{
    public ReadOnlyCollection<WantedDeathName> Surnames { get; }
    public ReadOnlyCollection<WantedDeathName> Firstnames { get; }
    public ReadOnlyCollection<WantedDeathTemplate> PrimaryTemplates { get; }
    public ReadOnlyCollection<WantedDeathTemplate> CompanionTemplates { get; }
    internal WantedDeathCatalog(WantedDeathName[] surnames, WantedDeathName[] firstnames,
        WantedDeathTemplate[] primary, WantedDeathTemplate[] companion)
    {
        Surnames = Array.AsReadOnly(surnames); Firstnames = Array.AsReadOnly(firstnames);
        PrimaryTemplates = Array.AsReadOnly(primary); CompanionTemplates = Array.AsReadOnly(companion);
    }
}

using System.Globalization;
using Jianxia2.Server.GS.Files;
using static Jianxia2.Server.GS.SourceSpawnCatalog.New_GsSpawnCatalogParser;

namespace Jianxia2.Server.GS.SourceSpawnCatalog;

/// <summary>NEW read-only catalog around source-proven byte formats. No game world is accepted or mutated.</summary>
public static class New_GsSpawnCatalogReader
{
    public const string EvidenceRevision = "5988037fa7f800370581c30c23d3b12a37655a9c";
    /// <summary>Exact template name hash at 0x4b306a: ASCII lowercase, signed GBK bytes; no slash normalization.</summary>
    public static uint NativeTemplateHash(string key)
    { ArgumentNullException.ThrowIfNull(key); byte[] bytes = Encode(key); Require(bytes.Length <= 4096 && !bytes.Contains((byte)0), "template_key_budget"); return TemplateHash(bytes); }

    /// <summary>
    /// Source must be a caller-supplied immutable mount snapshot. RevisionLabel is not independently authenticated.
    /// Each consumed file is hashed. Optional expected hashes are checked for requested paths (including absent paths).
    /// Missing optional region files remain explicit. Missing mandatory inputs/malformed bytes fail closed.
    /// </summary>
    public static New_GsSpawnCatalog Read(Recovered_GsFileSource source, int mapId, string revisionLabel,
        IReadOnlyDictionary<string, string>? expectedSha256 = null)
        => ReadCore(source,mapId,revisionLabel,expectedSha256,false);

    public const string MissingNpcSortsZeroProfile="GS-native-existing-main-missing-npcsorts-zero-v1";
    /// <summary>Explicit read-only compatibility subset: existing Main section, absent NpcSorts key only.
    /// Empty/invalid values and duplicate sections/keys remain strict. Never skips independent fixed region scanning.
    /// A consumed compatibility marker is rejected by legacy planning until identity-aware admission exists.</summary>
    public static New_GsSpawnCatalog ReadWithMissingNpcSortsZero(Recovered_GsFileSource source,int mapId,string revisionLabel,
        IReadOnlyDictionary<string,string>? expectedSha256=null)
        =>ReadCore(source,mapId,revisionLabel,expectedSha256,true);

    private static New_GsSpawnCatalog ReadCore(Recovered_GsFileSource source,int mapId,string revisionLabel,
        IReadOnlyDictionary<string,string>? expectedSha256,bool allowMissingNpcSortsZero)
    {
        ArgumentNullException.ThrowIfNull(source);
        Require(mapId >= 0 && !string.IsNullOrWhiteSpace(revisionLabel) && revisionLabel.Length <= 256, "catalog_identity");
        // Snapshot caller pins before any source read; an external mutable dictionary cannot change this validation.
        var pins = expectedSha256 is null ? new Dictionary<string, string>(StringComparer.Ordinal)
            : expectedSha256.ToDictionary(p => p.Key, p => p.Value, StringComparer.Ordinal);
        var sources = new List<New_GsCatalogSource>(); long totalBytes = 0;
        (byte[] Bytes, New_GsCatalogSource Source)? ReadFile(string path, bool required)
        {
            if (!source.TryRead(Encode(path), out var read))
            { Require(!required && !pins.ContainsKey(path), "missing_source:" + path); return null; }
            totalBytes += read!.Bytes.Length; Require(totalBytes <= 128L * 1024 * 1024 && sources.Count < 10010, "catalog_source_budget");
            string hash = Sha(read.Bytes);
            if (pins.TryGetValue(path, out string? expected)) Require(string.Equals(hash, expected, StringComparison.OrdinalIgnoreCase), "source_hash_mismatch:" + path);
            var provenance = new New_GsCatalogSource(path, hash, read.Bytes.Length, read.Origin); sources.Add(provenance);
            return (read.Bytes, provenance);
        }
        var mapList = Ini(ReadFile("\\maps\\map_list.ini", true)!.Value.Bytes);
        var map = Value(mapList, "List", mapId.ToString(CultureInfo.InvariantCulture));
        string stem = map.Value, prefix = "\\maps\\" + stem;
        // Existing FileSource validates absolute raw paths and rejects empty/dot components.
        var ini = Ini(ReadFile(prefix + ".ini", true)!.Value.Bytes);
        var wor = Ini(ReadFile(prefix + ".wor", true)!.Value.Bytes);
        bool defaulted=allowMissingNpcSortsZero&&ini.TryGetValue("Main",out var main)&&!main.ContainsKey("NpcSorts");
        int declared = defaulted?0:Integer(Value(ini, "Main", "NpcSorts").Value, 0, 10000);
        string[] rectValues = Value(wor, "MAIN", "rect").Value.Split(','); Require(rectValues.Length == 4, "map_rect_shape");
        int left = Integer(rectValues[0], -100000, 100000), top = Integer(rectValues[1], -100000, 100000),
            right = Integer(rectValues[2], left, 100000), bottom = Integer(rectValues[3], top, 100000);
        Require(((long)right - left + 1) * ((long)bottom - top + 1) <= 10000, "map_region_budget");
        var rect = new New_GsSourceRect(left, top, right, bottom);
        byte[] table = ReadFile("\\settings\\npcs.txt", true)!.Value.Bytes;
        byte[] oldNames = ReadFile("\\settings\\npc\\npc_replace_name_old.txt", true)!.Value.Bytes;
        byte[] newNames = ReadFile("\\settings\\npc\\npc_replace_name_new.txt", true)!.Value.Bytes;
        bool identity = oldNames.AsSpan().SequenceEqual(newNames);
        var parser = new New_GsSpawnCatalogParser(table, identity);
        if(defaulted)parser.Note("native_missing_npcsorts_default_zero",prefix+".ini; existing Main; absent NpcSorts; default=0; dynamic only");
        // Original NpcSorts=0 exits before opening DAT. A missing DAT here is valid, not fabricated zero data.
        uint[] datHeader = []; New_GsDynamicRecord[] records = [];
        if (declared > 0) (datHeader, records) = parser.Dynamic(ReadFile(prefix + "Npc_S.dat", true)!.Value.Bytes);
        if (declared > 0 && declared != records.Length) parser.Note("ini_dat_count_mismatch", $"INI={declared}, DAT={records.Length}");
        var configs = new (string Name, int Line, int Level1, int Level2, int Number)[declared];
        for (int i = 0; i < declared; i++)
        {
            string section = "NpcSort" + i.ToString(CultureInfo.InvariantCulture);
            var name = Value(ini, section, "Name"); Require(name.Value.Length > 0, "empty_sort_name");
            string[] levels = Value(ini, section, "Level").Value.Split(','); Require(levels.Length == 2, "ini_level_shape");
            configs[i] = (name.Value, name.Line, Integer(levels[0], int.MinValue, int.MaxValue),
                Integer(levels[1], int.MinValue, int.MaxValue), Integer(Value(ini, section, "Number").Value, 0, 1_000_000));
        }
        foreach (var duplicate in configs.GroupBy(c => c.Name, StringComparer.Ordinal).Where(g => g.Count() > 1)) parser.Note("ini_duplicate_name", duplicate.Key);
        foreach (var duplicate in records.GroupBy(r => r.DisplayName, StringComparer.Ordinal).Where(g => g.Count() > 1)) parser.Note("dat_duplicate_display_name_last_match", duplicate.Key);
        var sorts = new New_GsSpawnSort[declared];
        for (int i = 0; i < declared; i++)
        {
            var c = configs[i]; int[] matches = records.Where(r => r.DisplayName == c.Name).Select(r => r.Index).ToArray();
            int? joined = identity && matches.Length != 0 ? matches[^1] : null;
            if (matches.Length == 0) parser.Note("ini_name_without_dat_match", $"{i}:{c.Name}");
            if (matches.Length > 1) parser.Note("ini_name_multiple_dat_matches", $"{i}:{c.Name}");
            int? operand = null;
            if (joined is int j)
            {
                if (j != i) parser.Note("ini_dat_index_mismatch", $"INI[{i}] -> DAT[{j}]");
                if (j < configs.Length) operand = configs[j].Number;
                else parser.Note("native_anchor_ini_index_out_of_range", $"DAT[{j}] has no supplied INI[{j}]");
            }
            sorts[i] = new(i, c.Line, c.Name, c.Level1, c.Level2, c.Number, matches, joined, operand);
        }
        foreach (var r in records)
        {
            if (!sorts.Any(s => s.NativeJoinedDatIndex == r.Index)) parser.Note("dat_record_not_selected", r.Index.ToString(CultureInfo.InvariantCulture));
            foreach (var point in r.CandidateAnchors)
                if (point.X / 512 < left || point.X / 512 > right || point.Y / 1024 < top || point.Y / 1024 > bottom)
                    parser.Note("anchor_outside_wor_rect", $"DAT[{r.Index}] point[{point.Index}]");
        }
        var regions = new List<New_GsRegionCatalog>();
        // Raw world coordinates remain unchanged; division is integer truncation toward zero, not projection.
        static string Format3(int value) => value < 0 ? "-" + (-(long)value).ToString("D2", CultureInfo.InvariantCulture) : value.ToString("D3", CultureInfo.InvariantCulture);
        for (int y = top; y <= bottom; y++) for (int x = left; x <= right; x++)
        {
            string path = prefix + "\\v_" + Format3(y) + "\\" + Format3(x) + "_Region_S.dat";
            var region = ReadFile(path, false);
            regions.Add(region is null ? new(x, y, path, null, [], [], []) : parser.Region(x, y, path, region.Value.Source, region.Value.Bytes));
        }
        return new(revisionLabel, mapId, stem, map.Line, rect, sources.ToArray(), parser.Headers, parser.Rows,
            datHeader, sorts, records, regions.ToArray(), parser.Diagnostics.ToArray(),defaulted?MissingNpcSortsZeroProfile:null);
    }
}

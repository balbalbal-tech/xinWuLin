using System.Globalization;
using Jianxia2.BusinessHost.SourceItems;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
namespace Jianxia2.BusinessHost.CombatTestItems;

internal sealed record CombatTestItemDefinition(string File, int Line, int Genre, int Detail, int Particular,
    string Name, int Weight, int RequiredLevel, int MaximumStack, int EquipmentSlot, string SourceSha256,
    int PhysicalMin, int PhysicalMax, int MagicMin, int MagicMax, int OuterDefense, int InnerDefense,
    int HpPercent, int ManaPercent, int SourceCooldownFrames, int SourceEffectId,
    string SourceSex, string SourceBody, string SourceFaction, string SourceRoute)
{
    internal string Key => $"{Genre}/{Detail}/{Particular}";
    internal bool IsPotion => Genre == 1;
    internal bool IsWeapon => Genre == 0 && Detail is >= 0 and <= 14;
}

// Parses the exact original GBK bytes reconstructed from authenticated canonical
// configuration. Embedded selection still constrains the closed allowed test subset.
internal sealed class CombatTestItemCatalog
{
    internal const string ResourceRelativePath = "CombatTestItems/Resources";
    internal IReadOnlyList<CombatTestItemDefinition> Items { get; }
    internal CombatTestItemCatalog(string root)
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        var gbk = Encoding.GetEncoding(936, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback);
        var manifestBytes = ReadVerified(Path.Combine(root, "catalog.json"), CombatTestItemPins.CatalogSha256, 128 * 1024);
        using var manifest = JsonDocument.Parse(manifestBytes);
        var m = manifest.RootElement;
        if (m.GetProperty("version").GetInt32() != 1 || m.GetProperty("sourceCommit").GetString() != "5988037fa7f800370581c30c23d3b12a37655a9c" || m.GetProperty("originalExecuted").GetBoolean())
            throw new InvalidDataException("combat_test_item_source_manifest");
        Dictionary<string, string[]> files = [];
        foreach (var f in m.GetProperty("files").EnumerateArray())
        {
            string relative = f.GetProperty("path").GetString()!;
            if (!relative.StartsWith("original/settings/item/", StringComparison.Ordinal) || relative.Contains("..", StringComparison.Ordinal) || relative.Contains('\\'))
                throw new InvalidDataException("combat_test_item_source_path");
            byte[] raw = CanonicalItemSourceBytes.ReadTable(SourceItemConfiguration.Current,relative["original/".Length..],f.GetProperty("sha256").GetString()!,1024 * 1024);
            if (raw.Length != f.GetProperty("bytes").GetInt32()) throw new InvalidDataException("combat_test_item_source_length");
            using var sha1 = IncrementalHash.CreateHash(HashAlgorithmName.SHA1);
            sha1.AppendData(Encoding.ASCII.GetBytes($"blob {raw.Length.ToString(CultureInfo.InvariantCulture)}\0")); sha1.AppendData(raw);
            if (Convert.ToHexString(sha1.GetHashAndReset()).ToLowerInvariant() != f.GetProperty("gitBlob").GetString())
                throw new InvalidDataException("combat_test_item_source_blob");
            files.Add(Path.GetFileName(relative), gbk.GetString(raw).Replace("\r\n", "\n", StringComparison.Ordinal).Split('\n'));
        }
        List<CombatTestItemDefinition> parsed = [];
        foreach (var pin in CombatTestItemPins.Items)
        {
            var contract = m.GetProperty("items").EnumerateArray().Single(x => x.GetProperty("genre").GetInt32() == pin.Genre && x.GetProperty("detail").GetInt32() == pin.Detail && x.GetProperty("particular").GetInt32() == pin.Particular);
            var c = files[pin.File][pin.Line - 1].Split('\t');
            if (!c.SequenceEqual(contract.GetProperty("sourceCells").EnumerateArray().Select(x => x.GetString()!)))
                throw new InvalidDataException("combat_test_item_source_row");
            var item = ParseSourceDefinition(pin.File,pin.Line,pin.EquipmentSlot,pin.SourceSha256,c);
            if(item != pin) throw new InvalidDataException("combat_test_item_source_pin");
            parsed.Add(item);
        }
        if(files.Count != 6 || parsed.Count != 22 || m.GetProperty("items").GetArrayLength() != 22 || !parsed.Where(x=>x.IsWeapon).Select(x=>x.Detail).SequenceEqual(Enumerable.Range(0,15)))
            throw new InvalidDataException("combat_test_item_source_closure");
        Items = parsed.AsReadOnly();
    }
    // Explicit NEW test loadout data, never a new item capability or a GS default rule.
    internal static IReadOnlyList<CombatTestItemDefinition> ReadDefaultLoadout(IReadOnlyList<CombatTestItemDefinition> admitted)
    {
        using var stream = typeof(CombatTestItemCatalog).Assembly.GetManifestResourceStream("CombatTestItems.LegacySelection")
            ?? throw new InvalidDataException("combat_test_item_embedded_manifest_missing");
        if(stream.Length is <1 or >131072)throw new InvalidDataException("combat_test_item_source_budget");
        byte[] bytes=new byte[checked((int)stream.Length)];stream.ReadExactly(bytes);
        if(stream.ReadByte()!=-1||Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant()!=CombatTestItemPins.CatalogSha256)
            throw new InvalidDataException("combat_test_item_source_hash");
        using var document=JsonDocument.Parse(bytes);
        return ParseDefaultLoadout(document.RootElement.GetProperty("newDefaultLoadout"),admitted);
    }
    internal static IReadOnlyList<CombatTestItemDefinition> ParseDefaultLoadout(JsonElement data,IReadOnlyList<CombatTestItemDefinition> admitted)
    {
        static void Shape(JsonElement e,params string[] names)
        {
            if(e.ValueKind!=JsonValueKind.Object||!e.EnumerateObject().Select(p=>p.Name).Order(StringComparer.Ordinal).SequenceEqual(names.Order(StringComparer.Ordinal)))
                throw new InvalidDataException("combat_test_default_loadout_shape");
        }
        static int Number(JsonElement e,string name)=>e.GetProperty(name).ValueKind==JsonValueKind.Number&&e.GetProperty(name).TryGetInt32(out int n)?n:throw new InvalidDataException("combat_test_default_loadout_integer");
        Shape(data,"schemaVersion","authority","entries");
        if(Number(data,"schemaVersion")!=1||data.GetProperty("authority").ValueKind!=JsonValueKind.String||data.GetProperty("authority").GetString()!="NEW-isolated-test-default-empty-slot-selection"||data.GetProperty("entries").ValueKind!=JsonValueKind.Array)
            throw new InvalidDataException("combat_test_default_loadout_schema");
        var rows=data.GetProperty("entries");
        if(rows.GetArrayLength()!=5)throw new InvalidDataException("combat_test_default_loadout_slots");
        List<CombatTestItemDefinition> result=[];HashSet<int> slots=[];HashSet<string> keys=[];
        foreach(var row in rows.EnumerateArray())
        {
            Shape(row,"genre","detail","particular","equipmentSlot");
            int genre=Number(row,"genre"),detail=Number(row,"detail"),particular=Number(row,"particular"),slot=Number(row,"equipmentSlot");
            var found=admitted.Where(d=>d.Genre==genre&&d.Detail==detail&&d.Particular==particular).ToArray();
            if(found.Length!=1||found[0].IsPotion||slot is <1 or >5||found[0].EquipmentSlot!=slot||!slots.Add(slot)||!keys.Add(found[0].Key))
                throw new InvalidDataException("combat_test_default_loadout_binding");
            result.Add(found[0]);
        }
        return result.AsReadOnly();
    }
    // Static policy lookups use the same immutable manifest as the source verifier.
    // This is selection data only: the constructor still verifies the complete GS files.
    internal static IReadOnlyList<CombatTestItemDefinition> ReadPinnedDefinitions() =>
        ReadPinnedDefinitions("CombatTestItems.LegacySelection",CombatTestItemPins.CatalogSha256,22,6,true);
    internal static IReadOnlyList<CombatTestItemDefinition> ReadPinnedDefinitions(string resourceName,string expectedHash,int expectedCount,int expectedFiles,bool requireAllWeaponTypes)
    {
        using var stream = typeof(CombatTestItemCatalog).Assembly.GetManifestResourceStream(resourceName)
            ?? throw new InvalidDataException("combat_test_item_embedded_manifest_missing");
        if(stream.Length is < 1 or > 131072)throw new InvalidDataException("combat_test_item_source_budget");
        byte[] bytes=new byte[checked((int)stream.Length)];stream.ReadExactly(bytes);
        if(stream.ReadByte()!=-1||Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant()!=expectedHash)
            throw new InvalidDataException("combat_test_item_source_hash");
        using var manifest=JsonDocument.Parse(bytes);var m=manifest.RootElement;
        if(m.GetProperty("version").GetInt32()!=1||m.GetProperty("sourceCommit").GetString()!="5988037fa7f800370581c30c23d3b12a37655a9c"||m.GetProperty("originalExecuted").GetBoolean())
            throw new InvalidDataException("combat_test_item_source_manifest");
        var files=m.GetProperty("files").EnumerateArray().ToDictionary(f=>Path.GetFileName(f.GetProperty("path").GetString()!),f=>f.GetProperty("sha256").GetString()!,StringComparer.Ordinal);
        List<CombatTestItemDefinition> items=[];
        foreach(var contract in m.GetProperty("items").EnumerateArray())
        {
            string file=contract.GetProperty("file").GetString()!,sourceSha256=contract.GetProperty("sourceSha256").GetString()!;
            int line=contract.GetProperty("line").GetInt32();
            var cells=contract.GetProperty("sourceCells").EnumerateArray().Select(x=>x.GetString()??throw new InvalidDataException("combat_test_item_source_row")).ToArray();
            if(line<1||cells.Length!=30||!files.TryGetValue(file,out var expected)||sourceSha256!=expected)
                throw new InvalidDataException("combat_test_item_source_identity");
            var item=ParseSourceDefinition(file,line,contract.GetProperty("equipmentSlot").GetInt32(),sourceSha256,cells);
            if(contract.GetProperty("genre").GetInt32()!=item.Genre||contract.GetProperty("detail").GetInt32()!=item.Detail||contract.GetProperty("particular").GetInt32()!=item.Particular||
                contract.GetProperty("name").GetString()!=item.Name||contract.GetProperty("weight").GetInt32()!=item.Weight||contract.GetProperty("requiredLevel").GetInt32()!=item.RequiredLevel||
                contract.GetProperty("maxStack").GetInt32()!=item.MaximumStack||items.Any(x=>x.Key==item.Key))
                throw new InvalidDataException("combat_test_item_source_pin");
            items.Add(item);
        }
        // Existing execution capability closure, not permission to grant the full source table.
        if(files.Count!=expectedFiles||items.Count!=expectedCount||requireAllWeaponTypes&&!items.Where(x=>x.IsWeapon).Select(x=>x.Detail).SequenceEqual(Enumerable.Range(0,15)))
            throw new InvalidDataException("combat_test_item_source_closure");
        return items.AsReadOnly();
    }
    private static CombatTestItemDefinition ParseSourceDefinition(string file,int line,int slot,string sourceSha256,string[] c)
    {
        int N(int i) => int.Parse(c[i], NumberStyles.Integer, CultureInfo.InvariantCulture);
        static (int Min,int Max) Pair(string value) { if (value.Length == 0) return (0,0); var p = value.Split(';'); if(p.Length != 2) throw new InvalidDataException("combat_test_item_source_pair"); return (int.Parse(p[0],CultureInfo.InvariantCulture),int.Parse(p[1],CultureInfo.InvariantCulture)); }
        int g = N(1), d = N(2), p = N(3); bool weapon = g == 0 && d < 15;
        var physical = weapon ? Pair(c[9]) : (Min:0,Max:0); var magic = weapon ? Pair(c[10]) : (Min:0,Max:0); var defense = g == 0 && !weapon ? Pair(c[8]) : (Min:0,Max:0);
        int hp = 0, mana = 0;
        if (g == 1)
        {
            // Columns3/4 are the alternate PK pair, not additional doses.
            for (int i = 7; i <= 9; i += 2)
                if(c[i] == "imme_life_percent_add") hp = N(i+1);
                else if(c[i] == "imme_mana_percent_add") mana = N(i+1);
                else if(c[i].Length != 0) throw new InvalidDataException("combat_test_potion_effect_unsupported");
            if(c[11] != c[7] || c[12] != c[8] || c[13] != c[9] || c[14] != c[10] || c[15].Length != 0)
                throw new InvalidDataException("combat_test_potion_alternate_or_tick_unsupported");
        }
        return new CombatTestItemDefinition(file,line,g,d,p,c[0],N(4),g==0?N(14):1,g==0?1:N(6),slot,sourceSha256,
            physical.Min,physical.Max,magic.Min,magic.Max,defense.Min,defense.Max,hp,mana,g==1?N(27):0,g==1?N(28):0,
            g==0?c[15]:"",g==0?c[16]:"",g==0?c[17]:"",g==0?c[27]:"");
    }
    private static byte[] ReadVerified(string path,string expected,int max)
    {
        using var s = new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read);
        if(s.Length is < 1 || s.Length > max) throw new InvalidDataException("combat_test_item_source_budget");
        var b = new byte[checked((int)s.Length)];s.ReadExactly(b);
        if(s.ReadByte()!=-1 || Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant()!=expected) throw new InvalidDataException("combat_test_item_source_hash");
        return b;
    }
}

using System.Globalization;
using Jianxia2.BusinessHost.SourceItems;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using Jianxia2.SourceEvidence;
namespace Jianxia2.BusinessHost.CombatTestItems;

// Separate from equipment: no model, equipment slot or automatic grant action.
// Deployment selections use the independent typed quantity/receipt policy.
// Source cooldown remains evidence, not milliseconds.
internal sealed class ConfiguredConsumableCatalog
{
    internal const string Profile="static-immediate-percent-consumable-v1";
    // NEW temporary rule: zero-duration instant effects create no replaceable state.
    // Blank source replacement is preserved, not normalized to source value 1.
    internal const string NoStateProfile="new-zero-duration-immediate-percent-no-state-v1";
    internal const string ManifestFile="configured-consumables.v1.json";
    private static readonly Lazy<Snapshot> snapshot=new(()=>ParseSelection(ConfiguredCombatTestItemCatalog.Embedded("ConfiguredConsumables.Selection")));
    internal static Snapshot Registry=>snapshot.Value;
    internal IReadOnlyList<CombatTestItemDefinition> Items {get;}
    internal ConfiguredConsumableCatalog(string root)
    {
        byte[] selection=Read(Path.Combine(root,ManifestFile),1048576);
        if(GsFullItemCatalog.Hash(selection)!=Registry.Identity)throw Bad("deployment_identity");
        var canonical=GsFullItemCatalog.LoadCanonical(
            ConfiguredCombatTestItemCatalog.Embedded("ConfiguredEquipment.SourceTables"),
            ConfiguredCombatTestItemCatalog.CanonicalSourceManifestSha256,
            SourceItemConfiguration.Current.Document,SourceItemConfiguration.TrustedRawSha256);
        Items=VerifySources(Registry,canonical);
    }
    internal static IReadOnlyList<CombatTestItemDefinition> VerifySources(Snapshot selection,byte[] manifest,IReadOnlyDictionary<string,byte[]> sources)
    {
        return VerifySources(selection,GsFullItemCatalog.Load(manifest,ConfiguredCombatTestItemCatalog.CanonicalSourceManifestSha256,sources));
    }
    // Canonical rows are evidence only. The same pinned selection and derivation
    // still decide admission; this does not broaden supported effects or tuples.
    internal static IReadOnlyList<CombatTestItemDefinition> VerifySources(Snapshot selection,GsFullItemCatalog catalog)
    {
        if(catalog.ManifestSha256!=ConfiguredCombatTestItemCatalog.CanonicalSourceManifestSha256)throw new InvalidDataException("gs_item_manifest_hash");
        List<CombatTestItemDefinition> actual=[];
        foreach(var entry in selection.Entries)
        {
            var row=GsPinnedItemSourceVerifier.Verify(catalog,new(new(entry.Genre,entry.Detail,entry.Particular),entry.SourcePath,entry.SourceSha256,entry.PhysicalLine,entry.SourceCells));
            if(row.Origin.RawRowSha256!=entry.RawRowSha256)throw Bad("row_identity");
            var definition=Derive(entry,row.Cells);
            if(definition!=selection.Definitions.Single(d=>d.Key==definition.Key))throw Bad("derived_mismatch");
            actual.Add(definition);
        }
        return actual.AsReadOnly();
    }
    internal static Snapshot ParseSelection(byte[] bytes)
    {
        var selection=Decode<Selection>(bytes);
        if(selection.SchemaVersion!=1||selection.Revision<1||selection.Authority!="source-bound-new-test-capabilities-not-original-full-behavior"||selection.Entries is not{Length:<=32})throw Bad("schema");
        List<Entry> entries=[];List<CombatTestItemDefinition> definitions=[];
        foreach(var e in selection.Entries)
        {
            if(e is null||(e.Profile!=Profile&&e.Profile!=NoStateProfile)||e.SourcePath!="settings/item/usable.txt"||e.PhysicalLine<2||!Hex(e.SourceSha256)||!Hex(e.RawRowSha256)||
                e.SourceCells is not{Count:30}||e.SourceCells.Any(c=>c is null||c.IndexOfAny(['\0','\r','\n','\t'])>=0))throw Bad("entry_identity");
            var d=Derive(e,e.SourceCells);
            if(definitions.Any(x=>x.Key==d.Key)||CombatTestItemPins.Items.Any(x=>x.Key==d.Key)||CombatTestAppearanceWeaponCatalog.Pins.Any(x=>x.Key==d.Key)||ConfiguredCombatTestItemCatalog.Registry.Definitions.Any(x=>x.Key==d.Key))throw Bad("tuple_ambiguous");
            entries.Add(e with{SourceCells=Array.AsReadOnly(e.SourceCells.ToArray())});definitions.Add(d);
        }
        return new(GsFullItemCatalog.Hash(bytes),selection.Revision,entries.AsReadOnly(),definitions.AsReadOnly());
    }
    private static CombatTestItemDefinition Derive(Entry e,IReadOnlyList<string> c)
    {
        int N(int i)=>int.TryParse(c[i],NumberStyles.None,CultureInfo.InvariantCulture,out int n)&&n>=0?n:throw Bad("numeric");
        if(N(1)!=e.Genre||N(2)!=e.Detail||N(3)!=e.Particular||e.Genre!=1||e.Detail!=0||string.IsNullOrWhiteSpace(c[0])||c[0].Length>256)throw Bad("tuple_identity");
        if(c[11]!=c[7]||c[12]!=c[8]||c[13]!=c[9]||c[14]!=c[10]||c[15]!=""||(e.Profile==Profile?c[16]!="1":c[16]!="")||c[17]!="-1"||c[21]!=""||c[23]!="")throw Bad("conditions_or_tick_unsupported");
        int hp=0,mana=0;HashSet<string> effects=[];
        foreach(int i in new[]{7,9})
        {
            if(c[i]==""){if(c[i+1]!="")throw Bad("empty_effect_value");continue;}
            if(!effects.Add(c[i]))throw Bad("duplicate_effect");
            int percent=N(i+1);if(percent is <1 or >100)throw Bad("percent_domain");
            if(c[i]=="imme_life_percent_add")hp=percent;
            else if(c[i]=="imme_mana_percent_add")mana=percent;
            else throw Bad("effect_unsupported");
        }
        int weight=N(4),stack=N(6),cooldown=N(27),effectId=N(28);
        if(hp==0&&mana==0||weight>100000||stack is <1 or >10000||cooldown>1000000||effectId is <1 or >1000000)throw Bad("numeric_domain");
        return new("usable.txt",e.PhysicalLine,e.Genre,e.Detail,e.Particular,c[0],weight,1,stack,0,e.SourceSha256,0,0,0,0,0,0,hp,mana,cooldown,effectId,"","","","");
    }
    private static byte[] Read(string path,int limit)
    {
        using var stream=File.OpenRead(path);long length=stream.Length;if(length is <1||length>limit)throw Bad("input_budget");
        byte[] bytes=new byte[checked((int)length)];stream.ReadExactly(bytes);if(stream.ReadByte()!=-1)throw Bad("input_changed");return bytes;
    }
    private static bool Hex(string? value)=>value is{Length:64}&&value.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f');
    private static T Decode<T>(byte[] bytes)
    {
        if(bytes.Length is <1 or >1048576)throw Bad("json_budget");using var doc=JsonDocument.Parse(bytes,new JsonDocumentOptions{MaxDepth=16});
        static void Unique(JsonElement e){if(e.ValueKind==JsonValueKind.Object){HashSet<string> names=[];foreach(var p in e.EnumerateObject()){if(!names.Add(p.Name))throw Bad("duplicate_property");Unique(p.Value);}}else if(e.ValueKind==JsonValueKind.Array)foreach(var v in e.EnumerateArray())Unique(v);}
        Unique(doc.RootElement);var resolver=new DefaultJsonTypeInfoResolver();resolver.Modifiers.Add(t=>{if(t.Kind==JsonTypeInfoKind.Object)foreach(var p in t.Properties)p.IsRequired=true;});
        return JsonSerializer.Deserialize<T>(bytes,new JsonSerializerOptions{MaxDepth=16,TypeInfoResolver=resolver,PropertyNamingPolicy=JsonNamingPolicy.CamelCase,UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow})??throw Bad("json");
    }
    private static InvalidDataException Bad(string code)=>new("configured_consumable_"+code);
    internal sealed record Entry(string Profile,int Genre,int Detail,int Particular,string SourcePath,int PhysicalLine,string SourceSha256,string RawRowSha256,IReadOnlyList<string> SourceCells);
    internal sealed record Snapshot(string Identity,int Revision,IReadOnlyList<Entry> Entries,IReadOnlyList<CombatTestItemDefinition> Definitions);
    private sealed record Selection(int SchemaVersion,int Revision,string Authority,Entry[] Entries);
}

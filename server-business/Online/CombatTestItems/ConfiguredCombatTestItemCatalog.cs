using System.Globalization;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using Jianxia2.SourceEvidence;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.CombatTestItems;

// One immutable assembly-embedded deployment snapshot, not a hot-reloaded global.
// Expected JSON cells constrain identity; only canonical GS rows authorize stats.
internal sealed class ConfiguredCombatTestItemCatalog
{
    internal const string Action="grant-configured-equipment";
    internal const string ManifestFile="configured-equipment.v1.json";
    internal const string Profile="static-base-weapon-v1";
    internal const string UnmappedProfile="static-base-weapon-unmapped-v1";
    internal const string CanonicalSourceManifestSha256="4855bfbe3ae89b609e94af84218813edd78ca7a84174dc1e56bf32b26b48d4c6";
    // The immutable bounded grant plan is distinct from the complete definition directory.
    internal static ConfiguredItemRegistry Registry=>ConfiguredEquipmentDirectory.Current.DefaultPlan;
    internal IReadOnlyList<CombatTestItemDefinition> Items {get;}
    internal ConfiguredCombatTestItemCatalog(string root)
    {
        using var selectionFile=File.OpenRead(Path.Combine(root,ManifestFile));
        if(selectionFile.Length is <1 or >1048576)throw new InvalidDataException("configured_equipment_json_budget");
        var selection=new byte[checked((int)selectionFile.Length)];selectionFile.ReadExactly(selection);
        if(selectionFile.ReadByte()!=-1)throw new InvalidDataException("configured_equipment_selection_changed");
        if(GsFullItemCatalog.Hash(selection)!=Registry.Identity)throw new InvalidDataException("configured_equipment_deployment_identity");
        var sourceManifest=Embedded("ConfiguredEquipment.SourceTables");
        var sources=new Dictionary<string,byte[]>(StringComparer.Ordinal);
        foreach(string file in new[]{"cap","cloth","ring","shoe","usable","weapon"})
        {
            string path="settings/item/"+file+".txt";using var stream=File.OpenRead(Path.Combine(root,"original",path));
            if(stream.Length is <1 or >4194304)throw new InvalidDataException("configured_equipment_source_budget");
            var bytes=new byte[checked((int)stream.Length)];stream.ReadExactly(bytes);if(stream.ReadByte()!=-1)throw new InvalidDataException("configured_equipment_source_changed");sources.Add(path,bytes);
        }
        ConfiguredEquipmentDirectory.Current.Verify(sourceManifest,sources);
        Items=Registry.Definitions;
    }
    internal static IReadOnlyList<CombatTestItemDefinition> VerifySources(ConfiguredItemRegistry registry,byte[] manifest,IReadOnlyDictionary<string,byte[]> sources)
    {
        return VerifySources(registry,GsFullItemCatalog.Load(manifest,CanonicalSourceManifestSha256,sources));
    }
    // Reuse one authenticated immutable six-table snapshot across directory chunks.
    // An arbitrary caller-supplied manifest cannot become equipment authority.
    internal static IReadOnlyList<CombatTestItemDefinition> VerifySources(ConfiguredItemRegistry registry,GsFullItemCatalog catalog)
    {
        if(catalog.ManifestSha256!=CanonicalSourceManifestSha256)throw new InvalidDataException("gs_item_manifest_hash");
        var actual=new List<CombatTestItemDefinition>();
        foreach(var entry in registry.Entries)
        {
            var row=GsPinnedItemSourceVerifier.Verify(catalog,new(new(entry.Genre,entry.Detail,entry.Particular),entry.SourcePath,entry.SourceSha256,entry.PhysicalLine,entry.SourceCells));
            if(row.Origin.RawRowSha256!=entry.RawRowSha256)throw new InvalidDataException("configured_equipment_raw_row_identity");
            var definition=Derive(entry,row.Cells);
            if(definition!=registry.Require(definition.Key))throw new InvalidDataException("configured_equipment_derived_mismatch");actual.Add(definition);
        }
        return actual.AsReadOnly();
    }
    internal static ConfiguredItemRegistry ParseSelection(byte[] bytes)
    {
        var manifest=Decode<Selection>(bytes);
        if(manifest.SchemaVersion!=1||manifest.Revision<1||manifest.Authority!="source-bound-new-test-capabilities-not-original-full-behavior"||manifest.Entries is not{Length:>0 and <=32})throw new InvalidDataException("configured_equipment_schema");
        var bindings=Decode<AppearanceContract>(Embedded("ConfiguredEquipment.Appearance"));
        if(bindings.SchemaVersion!=1||bindings.Bindings is null)throw new InvalidDataException("configured_equipment_appearance_contract");
        var entries=new List<Entry>();var definitions=new List<CombatTestItemDefinition>();var models=new Dictionary<string,AppearanceBinding>(StringComparer.Ordinal);
        foreach(var entry in manifest.Entries)
        {
            if(entry is null||entry.Profile is not(Profile or UnmappedProfile))throw new InvalidDataException("configured_equipment_profile_unknown");
            if(entry.SourceCells is not{Count:30}||entry.SourceCells.Any(c=>c is null||c.Contains('\0')||c.Contains('\r')||c.Contains('\n')||c.Contains('\t'))||entry.SourcePath!="settings/item/weapon.txt"||entry.PhysicalLine<2||!Hex(entry.SourceSha256)||!Hex(entry.RawRowSha256))throw new InvalidDataException("configured_equipment_entry_identity");
            var item=Derive(entry,entry.SourceCells);
            if(definitions.Any(d=>d.Key==item.Key)||CombatTestItemPins.Items.Any(d=>d.Key==item.Key)||CombatTestAppearanceWeaponCatalog.Pins.Any(d=>d.Key==item.Key))throw new InvalidDataException("configured_equipment_tuple_ambiguous");
            // Explicit source-only capability. Unknown historical visual identity stays absent.
            // The client clears a previous handheld model; this is not an alias or a GS mapping.
            if(entry.Profile==UnmappedProfile)
            {
                if(bindings.Bindings.Any(b=>b.Genre==entry.Genre&&b.Detail==entry.Detail&&b.Particular==entry.Particular)||
                    CombatTestEquipmentVisualAliases.FindSource(entry.Genre,entry.Detail,entry.Particular) is not null)
                    throw new InvalidDataException("configured_equipment_unmapped_conflicts_known_visual");
                entries.Add(entry with{SourceCells=Array.AsReadOnly(entry.SourceCells.ToArray())});definitions.Add(item);
                continue;
            }
            var matches=bindings.Bindings.Where(b=>b.Genre==entry.Genre&&b.Detail==entry.Detail&&b.Particular==entry.Particular&&b.Name==item.Name).ToArray();
            AppearanceBinding model;
            if(matches.Length==0)model=ResolveNewVisualAlias(entry,item,bindings.Bindings);
            else
            {
                if(matches.Length!=1||matches[0].Model<=0||matches[0].UnityItem<=0||matches[0].HandType is <1 or >3||string.IsNullOrWhiteSpace(matches[0].Resource))throw new InvalidDataException("configured_equipment_model_unproven");
                model=matches[0]; // Exact existing binding always wins; aliases cannot override it.
            }
            entries.Add(entry with{SourceCells=Array.AsReadOnly(entry.SourceCells.ToArray())});definitions.Add(item);models.Add(item.Key,model);
        }
        return new(GsFullItemCatalog.Hash(bytes),manifest.Revision,entries,definitions,models);
    }
    private static AppearanceBinding ResolveNewVisualAlias(Entry entry,CombatTestItemDefinition item,IReadOnlyList<AppearanceBinding> proven)
    {
        var alias=CombatTestEquipmentVisualAliases.FindSource(entry.Genre,entry.Detail,entry.Particular)
            ??throw new InvalidDataException("configured_equipment_model_unproven");
        if(alias.Name!=item.Name||alias.SourcePath!=entry.SourcePath||alias.PhysicalLine!=entry.PhysicalLine||
            alias.SourceSha256!=entry.SourceSha256||alias.RawRowSha256!=entry.RawRowSha256)
            throw new InvalidDataException("configured_equipment_visual_alias_source_pin");
        CombatTestEquipmentVisualAliases.ValidateRegisteredTypes(proven.Select(x=>checked((uint)x.UnityItem)));
        var donors=proven.Where(x=>x.UnityItem==alias.DonorUnityItem).ToArray();
        if(donors.Length!=1)throw new InvalidDataException("configured_equipment_visual_alias_donor_missing");
        var donor=donors[0];
        if(donor.Genre!=alias.DonorGenre||donor.Detail!=alias.DonorDetail||donor.Particular!=alias.DonorParticular||donor.Name!=alias.DonorName||
            donor.Genre!=entry.Genre||donor.Detail!=entry.Detail||donor.Model!=alias.DonorModel||donor.HandType!=alias.DonorHandType||donor.Resource!=alias.DonorResource)
            throw new InvalidDataException("configured_equipment_visual_alias_donor_mismatch");
        // Only presentation is borrowed. Derive/VerifySources retain this entry's real GS stats.
        // Donor third-class/body/socket validation belongs to the matching client presentation registry.
        return new(entry.Genre,entry.Detail,entry.Particular,item.Name,checked((int)alias.PresentationType),donor.Model,donor.HandType,donor.Resource);
    }
    private static CombatTestItemDefinition Derive(Entry entry,IReadOnlyList<string> c)
    {
        int N(int column)=>int.TryParse(c[column],NumberStyles.None,CultureInfo.InvariantCulture,out int n)&&n>=0?n:throw new InvalidDataException("configured_equipment_numeric");
        if(N(1)!=entry.Genre||N(2)!=entry.Detail||N(3)!=entry.Particular||entry.Genre!=0||entry.Detail is <0 or >14||string.IsNullOrWhiteSpace(c[0]))throw new InvalidDataException("configured_equipment_tuple_identity");
        // This admitted profile deliberately reuses existing NEW base damage behavior.
        // It does not implement durability, sharpness, swing speed, five elements,
        // trade/drop/repair or full GS equipment logic. No effect/script is invented.
        if(c[13].Length!=0||c[15].Length!=0||c[16].Length!=0||c[17].Length!=0||c[23].Length!=0||c[27].Length!=0||c[6] is not("" or "0"))throw new InvalidDataException("configured_equipment_unsupported_field");
        static (int Min,int Max) Pair(string value)
        {
            if(value.Length==0)return(0,0);var p=value.Split(';');
            if(p.Length!=2||!int.TryParse(p[0],NumberStyles.None,CultureInfo.InvariantCulture,out int min)||!int.TryParse(p[1],NumberStyles.None,CultureInfo.InvariantCulture,out int max)||min<0||max<min||max>1000000)throw new InvalidDataException("configured_equipment_damage_pair");return(min,max);
        }
        var physical=Pair(c[9]);var magic=Pair(c[10]);int weight=N(4),level=N(14);
        if(weight>100000||level is <1 or >1000)throw new InvalidDataException("configured_equipment_numeric_domain");
        return new("weapon.txt",entry.PhysicalLine,entry.Genre,entry.Detail,entry.Particular,c[0],weight,level,1,2,entry.SourceSha256,physical.Min,physical.Max,magic.Min,magic.Max,0,0,0,0,0,0,"","","","");
    }
    private static bool Hex(string? value)=>value is{Length:64}&&value.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f');
    internal static byte[] Embedded(string name)
    {
        using var stream=typeof(ConfiguredCombatTestItemCatalog).Assembly.GetManifestResourceStream(name)??throw new InvalidDataException("configured_equipment_resource_missing");
        using var memory=new MemoryStream();stream.CopyTo(memory);return memory.ToArray();
    }
    private static T Decode<T>(byte[] bytes)
    {
        if(bytes.Length is <1 or >1048576)throw new InvalidDataException("configured_equipment_json_budget");using var doc=JsonDocument.Parse(bytes);
        static void Unique(JsonElement e){if(e.ValueKind==JsonValueKind.Object){var names=new HashSet<string>(StringComparer.Ordinal);foreach(var p in e.EnumerateObject()){if(!names.Add(p.Name))throw new InvalidDataException("configured_equipment_duplicate_property");Unique(p.Value);}}else if(e.ValueKind==JsonValueKind.Array)foreach(var v in e.EnumerateArray())Unique(v);}
        Unique(doc.RootElement);var resolver=new DefaultJsonTypeInfoResolver();resolver.Modifiers.Add(type=>{if(type.Kind==JsonTypeInfoKind.Object)foreach(var property in type.Properties)property.IsRequired=true;});return JsonSerializer.Deserialize<T>(bytes,new JsonSerializerOptions{TypeInfoResolver=resolver,PropertyNamingPolicy=JsonNamingPolicy.CamelCase,UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow})??throw new InvalidDataException("configured_equipment_json");
    }
    internal sealed record Entry(string Profile,int Genre,int Detail,int Particular,string SourcePath,int PhysicalLine,string SourceSha256,string RawRowSha256,IReadOnlyList<string> SourceCells);
    private sealed record Selection(int SchemaVersion,int Revision,string Authority,Entry[] Entries);
    private sealed record AppearanceContract(int SchemaVersion,string Source,string SourceSha256,AppearanceBinding[] Bindings);
    internal sealed record AppearanceBinding(int Genre,int Detail,int Particular,string Name,int UnityItem,int Model,int HandType,string Resource);
}
internal sealed class ConfiguredItemRegistry
{
    internal string Identity {get;}
    internal int Revision {get;}
    internal IReadOnlyList<ConfiguredCombatTestItemCatalog.Entry> Entries {get;}
    internal IReadOnlyList<CombatTestItemDefinition> Definitions {get;}
    private readonly IReadOnlyDictionary<string,ConfiguredCombatTestItemCatalog.AppearanceBinding> models;
    internal ConfiguredItemRegistry(string identity,int revision,List<ConfiguredCombatTestItemCatalog.Entry> entries,List<CombatTestItemDefinition> definitions,Dictionary<string,ConfiguredCombatTestItemCatalog.AppearanceBinding> bindings)
    {Identity=identity;Revision=revision;Entries=Array.AsReadOnly(entries.ToArray());Definitions=Array.AsReadOnly(definitions.ToArray());models=new System.Collections.ObjectModel.ReadOnlyDictionary<string,ConfiguredCombatTestItemCatalog.AppearanceBinding>(new Dictionary<string,ConfiguredCombatTestItemCatalog.AppearanceBinding>(bindings));}
    internal CombatTestItemDefinition Require(string key)=>Definitions.SingleOrDefault(d=>d.Key==key)??throw new InvalidDataException("configured_equipment_key_unknown");
    internal IReadOnlyList<CombatTestItemDefinition> GrantDefinitions(string action)=>action==ConfiguredCombatTestItemCatalog.Action?Definitions:throw new InvalidDataException("configured_equipment_group_unknown");
    internal ConfiguredCombatTestItemCatalog.AppearanceBinding? Appearance(string key)
    { _=Require(key);return models.TryGetValue(key,out var model)?model:null; }
    internal CombatTestEquipmentVisualAlias? AppearanceAlias(string key)
    {
        var item=Require(key);var alias=CombatTestEquipmentVisualAliases.FindSource(item.Genre,item.Detail,item.Particular);
        return alias is not null&&Appearance(key)?.UnityItem==alias.PresentationType?alias:null;
    }
    internal void RequireIdentity(string? identity){if(identity!=Identity)throw new InvalidDataException("configured_equipment_snapshot_changed");}
}

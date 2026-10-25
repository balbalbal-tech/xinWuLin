using System.Text.Json;
using System.Text.Json.Serialization;
using Jianxia2.SourceEvidence;
namespace Jianxia2.BusinessHost.CombatTestItems;

// Logical definitions are not grant authorization or proof of presentation coverage.
// Each source-bound chunk still passes the unchanged <=32 formal selection consumer.
internal sealed class ConfiguredEquipmentDirectory
{
    private static readonly Lazy<ConfiguredEquipmentDirectory> current=new(()=>Parse(ConfiguredCombatTestItemCatalog.Embedded("ConfiguredEquipment.Directory"),ConfiguredCombatTestItemCatalog.Embedded));
    internal static ConfiguredEquipmentDirectory Current=>current.Value;
    internal string Identity {get;}
    internal int PageSize {get;}
    internal ConfiguredItemRegistry DefaultPlan {get;}
    internal IReadOnlyList<CombatTestItemDefinition> Definitions {get;}
    private readonly IReadOnlyList<ConfiguredItemRegistry> chunks;
    private readonly HashSet<int> fallbackDetails;
    private readonly IReadOnlyDictionary<string,CombatTestItemDefinition> byKey;
    internal int PageCount=>(Definitions.Count+PageSize-1)/PageSize;
    private ConfiguredEquipmentDirectory(string identity,int size,List<ConfiguredItemRegistry> registries,ConfiguredItemRegistry plan,int[] fallbacks)
    {
        Identity=identity;PageSize=size;fallbackDetails=fallbacks.ToHashSet();chunks=registries.AsReadOnly();DefaultPlan=plan;
        Definitions=Array.AsReadOnly(registries.SelectMany(x=>x.Definitions).OrderBy(x=>x.Genre).ThenBy(x=>x.Detail).ThenBy(x=>x.Particular).ToArray());
        byKey=new System.Collections.ObjectModel.ReadOnlyDictionary<string,CombatTestItemDefinition>(Definitions.ToDictionary(x=>x.Key,StringComparer.Ordinal));
    }
    internal CombatTestItemDefinition Require(string key)=>byKey.TryGetValue(key,out var d)?d:throw new InvalidDataException("configured_equipment_directory_key");
    internal IReadOnlyList<CombatTestItemDefinition> Page(int page)
    {
        if(page<0||page>=PageCount)throw new InvalidDataException("configured_equipment_directory_page");
        return Array.AsReadOnly(Definitions.Skip(checked(page*PageSize)).Take(PageSize).ToArray());
    }
    internal bool GrantEligible(string key)=>DefaultPlan.Definitions.Any(x=>x.Key==key);
    internal string Presentation(string key)
    {
        _=Require(key);var registry=chunks.Single(x=>x.Definitions.Any(d=>d.Key==key));
        if(registry.Appearance(key) is not null)return "registered-binding";
        // Existing tested NEW fallbacks only; never infer original source model identity.
        return fallbackDetails.Contains(Require(key).Detail)?"new-type-fallback":"unproven";
    }
    internal void Verify(byte[] manifest,IReadOnlyDictionary<string,byte[]> sources)
    {
        Verify(GsFullItemCatalog.Load(manifest,ConfiguredCombatTestItemCatalog.CanonicalSourceManifestSha256,sources));
    }
    internal void Verify(GsFullItemCatalog catalog)
    {
        foreach(var registry in chunks)_=ConfiguredCombatTestItemCatalog.VerifySources(registry,catalog);
        _=ConfiguredCombatTestItemCatalog.VerifySources(DefaultPlan,catalog);
    }
    internal static ConfiguredEquipmentDirectory Parse(byte[] bytes,Func<string,byte[]> resource)
    {
        if(bytes.Length is <1 or >1048576)throw new InvalidDataException("configured_equipment_directory_budget");
        using(var doc=JsonDocument.Parse(bytes))Unique(doc.RootElement);
        var config=JsonSerializer.Deserialize<Configuration>(bytes,new JsonSerializerOptions{PropertyNamingPolicy=JsonNamingPolicy.CamelCase,UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow})??throw new InvalidDataException("configured_equipment_directory_json");
        if(config.SchemaVersion!=1||config.Authority!="source-bound-new-test-capabilities-not-original-full-behavior"||config.PageSize is <1 or >32||config.Chunks is not{Length:>0 and <=128}||config.DefaultPlan is null||config.DefaultPlan.Resource!="ConfiguredEquipment.Selection"||config.Presentation is null||config.Presentation.NewFallbackDetails is null||config.Presentation.NewFallbackDetails.Length>2||config.Presentation.NewFallbackDetails.Distinct().Count()!=config.Presentation.NewFallbackDetails.Length||config.Presentation.NewFallbackDetails.Any(x=>x is not(5 or 14)))throw new InvalidDataException("configured_equipment_directory_schema");
        var registries=new List<ConfiguredItemRegistry>();HashSet<string> names=[];HashSet<string> keys=[];
        foreach(var chunk in config.Chunks)
        {
            if(chunk is null||chunk.Resource is null||!chunk.Resource.StartsWith("ConfiguredEquipment.Definitions.",StringComparison.Ordinal)||!names.Add(chunk.Resource))throw new InvalidDataException("configured_equipment_directory_resource");
            var registry=Read(chunk,resource);foreach(var d in registry.Definitions)if(!keys.Add(d.Key))throw new InvalidDataException("configured_equipment_directory_duplicate");registries.Add(registry);
        }
        var plan=Read(config.DefaultPlan,resource);
        foreach(var d in plan.Definitions)
        {
            var owners=registries.Where(x=>x.Definitions.Any(x=>x.Key==d.Key)).ToArray();
            if(owners.Length!=1||owners[0].Require(d.Key)!=d||owners[0].Appearance(d.Key)!=plan.Appearance(d.Key))throw new InvalidDataException("configured_equipment_plan_directory_mismatch");
            if(plan.Appearance(d.Key) is null&&!config.Presentation.NewFallbackDetails.Contains(d.Detail))throw new InvalidDataException("configured_equipment_plan_presentation_unproven");
        }
        return new(GsFullItemCatalog.Hash(bytes),config.PageSize,registries,plan,config.Presentation.NewFallbackDetails);
    }
    private static ConfiguredItemRegistry Read(ResourcePin pin,Func<string,byte[]> read)
    {
        if(pin.Resource is null||pin.Sha256 is not{Length:64}||pin.Sha256.Any(c=>c is not(>= '0' and <= '9') and not(>= 'a' and <= 'f')))throw new InvalidDataException("configured_equipment_directory_pin");
        byte[] bytes=read(pin.Resource);if(GsFullItemCatalog.Hash(bytes)!=pin.Sha256)throw new InvalidDataException("configured_equipment_directory_identity");
        return ConfiguredCombatTestItemCatalog.ParseSelection(bytes);
    }
    private static void Unique(JsonElement e)
    {
        if(e.ValueKind==JsonValueKind.Object){HashSet<string> names=[];foreach(var p in e.EnumerateObject()){if(!names.Add(p.Name))throw new InvalidDataException("configured_equipment_directory_duplicate_property");Unique(p.Value);}}
        else if(e.ValueKind==JsonValueKind.Array)foreach(var v in e.EnumerateArray())Unique(v);
    }
    private sealed record Configuration([property:JsonRequired]int SchemaVersion,[property:JsonRequired]string Authority,[property:JsonRequired]int PageSize,[property:JsonRequired]ResourcePin[] Chunks,[property:JsonRequired]ResourcePin DefaultPlan,[property:JsonRequired]PresentationConfiguration Presentation);
    private sealed record PresentationConfiguration([property:JsonRequired]int[] NewFallbackDetails);
    private sealed record ResourcePin([property:JsonRequired]string Resource,[property:JsonRequired]string Sha256);
}

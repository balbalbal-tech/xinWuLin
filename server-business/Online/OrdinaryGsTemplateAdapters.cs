using System.Globalization;
using System.Text.Json;
using Jianxia2.BusinessHost.CombatTestMap;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;

// NEW display adapter, never an assertion of original GS numeric identity.
// Complete GS source rows remain authority; only explicitly implemented life and the closed source41 defense witness are consumed.
internal sealed record OrdinaryGsAttributes(uint PrototypeId,uint ModelId,string TemplateKey,int BaseHp,GsNpcTemplateRow Source);
internal sealed class OrdinaryGsTemplateAdapters
{
    private readonly IReadOnlyDictionary<uint,OrdinaryGsAttributes> bindings;
    private OrdinaryGsTemplateAdapters(Dictionary<uint,OrdinaryGsAttributes> bindings)=>this.bindings=new System.Collections.ObjectModel.ReadOnlyDictionary<uint,OrdinaryGsAttributes>(bindings);
    internal OrdinaryGsAttributes? Resolve(New_CanonicalCreatureState.Template template)
    {
        if(!bindings.TryGetValue(template.PrototypeId,out var binding))return null;
        if(binding.ModelId!=template.ModelId)throw new InvalidDataException("ordinary_gs_display_model_mismatch");
        return binding;
    }
    private static readonly Lazy<OrdinaryGsTemplateAdapters> current=new(()=>Load(AppContext.BaseDirectory));
    internal static OrdinaryGsTemplateAdapters Current=>current.Value;
    internal static OrdinaryGsTemplateAdapters Load(string root)
    {
        var table=CombatTestMapCatalog.ReadVerified(Path.Combine(root,"CombatTestMap/Resources/npcs.original.txt"),699994,CombatTestMapCatalog.SourceNpcSha256);
        var config=Jianxia2.BusinessScripts.BoundedFile.Read(Path.Combine(root,"Adventure/Resources/ordinary-gs-template-adapters-v1.json"),16384);
        return Parse(config,GsNpcTemplateCatalog.Parse(table));
    }
    internal static OrdinaryGsTemplateAdapters Parse(byte[] config,GsNpcTemplateCatalog source)
    {
        if(config.Length is 0 or >16384)throw new InvalidDataException("ordinary_gs_config_budget");
        using var doc=JsonDocument.Parse(config,new JsonDocumentOptions{MaxDepth=5});
        static void Keys(JsonElement element,params string[] expected)
        {
            if(element.ValueKind!=JsonValueKind.Object)throw new InvalidDataException("ordinary_gs_config_object");
            var keys=element.EnumerateObject().Select(p=>p.Name).ToArray();
            if(keys.Length!=expected.Length||keys.Distinct(StringComparer.Ordinal).Count()!=keys.Length||!keys.ToHashSet(StringComparer.Ordinal).SetEquals(expected))throw new InvalidDataException("ordinary_gs_config_keys");
        }
        Keys(doc.RootElement,"schema","bindings");
        if(doc.RootElement.GetProperty("schema").GetString()!="NEW-ordinary-gs-display-adapters-v1")throw new InvalidDataException("ordinary_gs_config_schema");
        var list=doc.RootElement.GetProperty("bindings");
        if(list.ValueKind!=JsonValueKind.Array||list.GetArrayLength() is <1 or >64)throw new InvalidDataException("ordinary_gs_config_count");
        var result=new Dictionary<uint,OrdinaryGsAttributes>();
        foreach(var entry in list.EnumerateArray())
        {
            Keys(entry,"prototypeId","modelId","gsTemplateKey","mechanism");
            if(!entry.GetProperty("prototypeId").TryGetUInt32(out var prototype)||!entry.GetProperty("modelId").TryGetUInt32(out var model)||prototype==0||model==0||entry.GetProperty("mechanism").GetString()!="gs-base-life-v1")throw new InvalidDataException("ordinary_gs_binding_domain");
            if(!New_CanonicalCreatureState.TemplateContracts.Any(c=>c.Template.PrototypeId==prototype&&c.Template.ModelId==model))throw new InvalidDataException("ordinary_gs_unknown_display");
            var key=entry.GetProperty("gsTemplateKey").GetString();
            if(string.IsNullOrEmpty(key)||key.Length>128)throw new InvalidDataException("ordinary_gs_template_key");
            var row=source.RequireUniqueSpawnTemplate(key);var hpText=row.Cells[4];
            if(key==SourceTargetDefense.Descriptor.TemplateKey)
                foreach(var column in SourceTargetDefense.Descriptor.Columns)
                    if(source.Headers[column.Column-1]!=column.Header)throw new InvalidDataException("source_defense_header");
            if(!int.TryParse(hpText,NumberStyles.None,CultureInfo.InvariantCulture,out var hp)||hp is <1 or >1000000||hp.ToString(CultureInfo.InvariantCulture)!=hpText)throw new InvalidDataException("ordinary_gs_life_domain");
            if(!result.TryAdd(prototype,new(prototype,model,key,hp,row)))throw new InvalidDataException("ordinary_gs_duplicate_display");
        }
        return new(result);
    }
    internal IReadOnlyList<SourceNpcDefenseInitialWrites.Write> DefenseFor(uint prototype,uint model)
    {
        if(!bindings.TryGetValue(prototype,out var source)||source.ModelId!=model)throw new InvalidDataException("source_defense_adapter_missing");
        return InitialDefense(source);
    }
    internal static IReadOnlyList<SourceNpcDefenseInitialWrites.Write> InitialDefense(OrdinaryGsAttributes? source)
    {
        var d=SourceTargetDefense.Descriptor;
        if(source is null||d.SourceSha256!=CombatTestMapCatalog.SourceNpcSha256||d.SourceBytes!=699994||d.SourcePath!="settings/npcs.txt"||d.SourceRevision!="5988037fa7f800370581c30c23d3b12a37655a9c"||
           source.TemplateKey!=d.TemplateKey||source.PrototypeId!=d.DisplayPrototypeId||source.ModelId!=d.DisplayModelId||source.Source.PhysicalLine!=d.PhysicalLine||source.Source.RawRowSha256!=d.RowSha256)
            throw new InvalidDataException("source_defense_adapter_mismatch");
        var actual=new List<int>();
        foreach(var c in d.Columns)
        {
            string value=source.Source.Cells[c.Column-1];if(value!=c.Value)throw new InvalidDataException("source_defense_column_mismatch");
            actual.Add(SourceTargetDefense.ParseInteger(value));
        }
        return SourceTargetDefense.Project(actual);
    }
    internal static int InitialHp(OrdinaryGsAttributes? source,MobileBladeTargetHealthPolicy? legacyHealth)
    {
        if(legacyHealth==MobileBladeRootEnduranceContract.TargetHealth)
        {
            var d=SourceTargetHealth.Descriptor;
            if(d.SourceSha256!=CombatTestMapCatalog.SourceNpcSha256||d.SourceBytes!=699994||d.SourcePath!="settings/npcs.txt"||d.SourceRevision!="5988037fa7f800370581c30c23d3b12a37655a9c"||source is null||source.TemplateKey!=d.TemplateKey||source.PrototypeId!=d.DisplayPrototypeId||source.ModelId!=d.DisplayModelId||source.Source.PhysicalLine!=d.PhysicalLine||source.Source.RawRowSha256!=d.RowSha256||source.Source.Cells[d.Column-1]!=d.Value||source.BaseHp!=legacyHealth.BaseHp||legacyHealth.Multiplier!=1||legacyHealth.MaxHp!=source.BaseHp)
                throw new InvalidDataException("source_health_adapter_mismatch");
            return source.BaseHp;
        }
        if(legacyHealth is null)return source?.BaseHp??100; // Explicit unchanged NEW fallback for unbound displays.
        // Old versioned combat health, witnesses and native movement remain sealed.
        // Do not pretend this domain admits arbitrary replacement template HP.
        if(source is null||!MobileBladeRootEnduranceContract.IsKnownHealthPolicy(legacyHealth)||legacyHealth.BaseHp!=source.BaseHp||legacyHealth.MaxHp!=checked(source.BaseHp*legacyHealth.Multiplier))throw new InvalidDataException("ordinary_gs_legacy_health_incompatible");
        return checked(source.BaseHp*legacyHealth.Multiplier);
    }
}

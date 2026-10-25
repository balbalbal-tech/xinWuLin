using System.Globalization;
using System.Text.Json;
using Jianxia2.BusinessHost.CombatTestMap;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;

// Complete GS source remains authority. Archive domains are trusted deployment
// declarations, never inferred from a save's self-reported hash or current maxHP.
internal sealed class OrdinaryGsHealthDomains
{
    private readonly IReadOnlyDictionary<string,MobileNpcHealthDomainV2> domains;
    internal MobileNpcHealthDomainV2 Active {get;}
    private OrdinaryGsHealthDomains(Dictionary<string,MobileNpcHealthDomainV2> domains,MobileNpcHealthDomainV2 active)
    {this.domains=new System.Collections.ObjectModel.ReadOnlyDictionary<string,MobileNpcHealthDomainV2>(domains);Active=active;}
    private static readonly Lazy<OrdinaryGsHealthDomains> current=new(()=>Load(AppContext.BaseDirectory));
    internal static OrdinaryGsHealthDomains Current=>current.Value;
    internal MobileNpcHealthDomainV2 Require(MobileNpcHealthDomainV2 value)
    {
        MobileNpcHealthDomainContract.ValidateDescriptor(value);
        if(!domains.TryGetValue(value.DomainId,out var trusted)||trusted!=value)throw new InvalidDataException("ordinary_gs_health_archive_unknown");
        return trusted;
    }
    // Resolve only an already admitted deployment domain. Source names alone never select a winner.
    // Lifecycle configuration does not declare display IDs; reuse the verified health binding instead.
    internal MobileNpcHealthDomainV2 RequireSourceDomain(string sourceSha256,string rowSha256,
        string templateKey,int baseHp,int multiplier)
    {
        var candidates=domains.Values.Where(value=>value.GsSourceSha256==sourceSha256&&
            value.GsRowSha256==rowSha256&&value.GsTemplateKey==templateKey&&
            value.GsBaseHp==baseHp&&value.NewMultiplier==multiplier).Take(2).ToArray();
        if(candidates.Length!=1)throw new InvalidDataException(candidates.Length==0?
            "ordinary_gs_health_source_domain_missing":"ordinary_gs_health_source_domain_ambiguous");
        return Require(candidates[0]);
    }
    internal static OrdinaryGsHealthDomains Load(string root)
    {
        var bytes=CombatTestMapCatalog.ReadVerified(Path.Combine(root,"CombatTestMap/Resources/npcs.original.txt"),699994,CombatTestMapCatalog.SourceNpcSha256);
        var config=Jianxia2.BusinessScripts.BoundedFile.Read(Path.Combine(root,"Adventure/Resources/ordinary-gs-health-domains-v2.json"),16384);
        return Parse(config,GsNpcTemplateCatalog.Parse(bytes),OrdinaryGsTemplateAdapters.Load(root));
    }
    internal static OrdinaryGsHealthDomains Parse(byte[] bytes,GsNpcTemplateCatalog source,OrdinaryGsTemplateAdapters adapters)
    {
        if(bytes.Length is 0 or >16384)throw new InvalidDataException("ordinary_gs_health_config_budget");
        using var doc=JsonDocument.Parse(bytes,new JsonDocumentOptions{MaxDepth=5});
        static void Keys(JsonElement e,params string[] keys)
        {
            if(e.ValueKind!=JsonValueKind.Object)throw new InvalidDataException("ordinary_gs_health_config_object");
            var names=e.EnumerateObject().Select(p=>p.Name).ToArray();
            if(names.Length!=keys.Length||names.Distinct(StringComparer.Ordinal).Count()!=names.Length||!names.ToHashSet(StringComparer.Ordinal).SetEquals(keys))throw new InvalidDataException("ordinary_gs_health_config_keys");
        }
        var root=doc.RootElement;Keys(root,"schema","sourceSha256","current","domains");
        if(root.GetProperty("schema").GetString()!=MobileNpcHealthDomainContract.Schema||root.GetProperty("sourceSha256").GetString()!=MobileNpcHealthDomainContract.GsSourceSha256)throw new InvalidDataException("ordinary_gs_health_config_source");
        var list=root.GetProperty("domains");
        if(list.ValueKind!=JsonValueKind.Array||list.GetArrayLength() is <1 or >16)throw new InvalidDataException("ordinary_gs_health_config_count");
        // Every declared archive is an authoritative domain, not just current.
        // This version admits only the existing explicit NEW display binding.
        void RequireAdapter(MobileNpcHealthDomainV2 value)
        {
            var template=New_CanonicalCreatureState.TemplateContracts.Single(c=>c.Template.PrototypeId==value.DisplayPrototypeId).Template;
            var binding=adapters.Resolve(template);
            if(binding is null||binding.ModelId!=value.DisplayModelId||binding.TemplateKey!=value.GsTemplateKey||binding.BaseHp!=value.GsBaseHp||binding.Source.RawRowSha256!=value.GsRowSha256)throw new InvalidDataException("ordinary_gs_health_adapter_mismatch");
        }
        var aliases=new Dictionary<string,MobileNpcHealthDomainV2>(StringComparer.Ordinal);var result=new Dictionary<string,MobileNpcHealthDomainV2>(StringComparer.Ordinal);
        foreach(var e in list.EnumerateArray())
        {
            Keys(e,"alias","prototypeId","modelId","gsTemplateKey","newMultiplier");
            var alias=e.GetProperty("alias").GetString();var key=e.GetProperty("gsTemplateKey").GetString();
            if(string.IsNullOrWhiteSpace(alias)||alias.Length>64||alias.Any(c=>!char.IsAsciiLetterOrDigit(c)&&c!='-'&&c!='_')||string.IsNullOrWhiteSpace(key)||
                !e.GetProperty("prototypeId").TryGetUInt32(out var prototype)||!e.GetProperty("modelId").TryGetUInt32(out var model)||
                !e.GetProperty("newMultiplier").TryGetInt32(out var multiplier)||multiplier is <1 or >3)
                throw new InvalidDataException("ordinary_gs_health_config_binding");
            var row=source.RequireUniqueSpawnTemplate(key);var hpText=row.Cells[4];
            if(!int.TryParse(hpText,NumberStyles.None,CultureInfo.InvariantCulture,out var hp)||hp is <1 or >333333||hp.ToString(CultureInfo.InvariantCulture)!=hpText)throw new InvalidDataException("ordinary_gs_health_source_hp");
            var value=new MobileNpcHealthDomainV2("",MobileNpcHealthDomainContract.GsSourceSha256,row.RawRowSha256,key,prototype,model,hp,multiplier,checked(hp*multiplier));
            value=value with{DomainId=MobileNpcHealthDomainContract.Digest(value)};MobileNpcHealthDomainContract.ValidateDescriptor(value);RequireAdapter(value);
            if(!aliases.TryAdd(alias,value)||!result.TryAdd(value.DomainId,value))throw new InvalidDataException("ordinary_gs_health_duplicate_domain");
        }
        var selected=root.GetProperty("current").GetString();
        if(selected is null||!aliases.TryGetValue(selected,out var active))throw new InvalidDataException("ordinary_gs_health_current_unknown");
        return new(result,active);
    }
}

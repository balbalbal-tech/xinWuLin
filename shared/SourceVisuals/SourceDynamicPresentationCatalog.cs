using System.Collections.ObjectModel;
using System.Text.Json;

namespace Jianxia2.Shared.SourceVisuals;

public sealed partial class SourceVisualCatalog
{
    public bool IsDynamicPresentationV2 {get;}
    public SourceFixedPlaceholderPolicy? DynamicPlaceholderPolicy {get;}
    public ReadOnlyCollection<SourceVisualTemplateEvidence> DynamicSourceEvidence {get;}
    public SourceVisualTemplateEvidence RequireDynamicSource(SourceVisualIdentity source)
    {
        if(!IsDynamicPresentationV2)throw Bad("dynamic_presentation_mode");
        return DynamicSourceEvidence.SingleOrDefault(s=>s.Identity==source)??throw Bad("dynamic_source_evidence");
    }
    public string DynamicSourceIdentity(SourceVisualIdentity source,string inventory)
    {
        var s=RequireDynamicSource(source);RequireDynamicInventory(source,inventory);
        return SourceFixedVisualDigest.Compute(w=>{w.Write("source-template-identity-v1");w.Write(inventory);
            w.Write("\\"+Pins.TemplateTablePath.Replace('/','\\'));w.Write(source.TemplateTableSha256);w.Write(s.TemplatePhysicalLine);
            w.Write(source.TemplateRowSha256);w.Write(source.SourceTemplateKey);w.Write(source.SourceTemplateLookupHash);});
    }
    public string DynamicMappedIdentity(SourceVisualIdentity source,string inventory)
    {
        _=RequireDynamicSource(source);RequireDynamicInventory(source,inventory);
        var b=ResolveRequired(source);
        return SourceFixedVisualDigest.Compute(w=>{w.Write("NEW-source-dynamic-mapped-presentation-v1");
            w.Write(DynamicSourceIdentity(source,inventory));w.Write(ConfigurationSha256);w.Write(b.Client.DescriptorId);});
    }
    public void RequireDynamicInventory(SourceVisualIdentity source,string inventory)
    {
        if(!IsDynamicPresentationV2||DynamicPlaceholderPolicy is not {} p||p.SourceInventorySha256!=inventory||p.SourceGsMapId!=source.SourceGsMapId)
            throw Bad("dynamic_placeholder_scope");
    }
    // Explicit dynamic display-only entry; neither old general nor fixed loaders accept this schema.
    public static SourceVisualCatalog LoadForDynamicPresentation(byte[] configurationJson,byte[] evidenceJson,string expectedEvidenceSha256)
    {
        ArgumentNullException.ThrowIfNull(configurationJson);ArgumentNullException.ThrowIfNull(evidenceJson);
        Budget(configurationJson);Budget(evidenceJson);
        var config=(byte[])configurationJson.Clone();var evidence=(byte[])evidenceJson.Clone();
        if(expectedEvidenceSha256 is not {Length:64}||expectedEvidenceSha256.Any(c=>!(c is >= '0' and <= '9' or >= 'a' and <= 'f'))||Sha(evidence)!=expectedEvidenceSha256)
            throw Bad("evidence_digest");
        using var ed=Document(evidence);var e=ed.RootElement;
        Shape(e,"schemaVersion","historicalForeignKeyStatus","pins","sourceTemplates","clientDescriptors");
        if(Int(e,"schemaVersion")!=4||Str(e,"historicalForeignKeyStatus")!="UNKNOWN")throw Bad("dynamic_evidence_header");
        var pins=ReadPins(e.GetProperty("pins"));
        var sources=Array(e,"sourceTemplates",1,32).Select(x=>ReadSource(x,pins)).ToArray();
        if(sources.Select(s=>s.Identity).Distinct().Count()!=sources.Length||sources.Select(s=>s.Identity.SourceTemplateKey).Distinct().Count()!=sources.Length||
            sources.Select(s=>s.Identity.SourceTemplateLookupHash).Distinct().Count()!=sources.Length||sources.Select(s=>s.Identity.SourceGsMapId).Distinct().Count()!=1)
            throw Bad("duplicate_source_evidence");
        var sourceMap=sources.ToDictionary(s=>s.Identity);
        var clients=Array(e,"clientDescriptors",1,32).Select(x=>ReadClient(x,2)).ToArray();
        if(clients.Select(c=>c.DescriptorId).Distinct().Count()!=clients.Length||clients.Select(c=>(c.MobileMapId,c.PrototypeId)).Distinct().Count()!=clients.Length||
            clients.Select(c=>c.MobileMapId).Distinct().Count()!=1)throw Bad("duplicate_client_evidence");
        var clientMap=clients.ToDictionary(c=>c.DescriptorId,StringComparer.Ordinal);
        using var cd=Document(config);var c=cd.RootElement;
        Shape(c,"schemaVersion","adapterPolicy","adapterId","historicalForeignKeyStatus","ordinaryWorldActivation","matchingPolicy","missingMappingPolicy","evidenceSha256","pins","mappings","clientPlaceholder");
        if(Int(c,"schemaVersion")!=4||Str(c,"adapterPolicy")!="NEW"||Str(c,"historicalForeignKeyStatus")!="UNKNOWN"||
            c.GetProperty("ordinaryWorldActivation").ValueKind!=JsonValueKind.False||Str(c,"matchingPolicy")!="explicit-source-identity-only"||
            Str(c,"missingMappingPolicy")!="client-placeholder-only"||Str(c,"evidenceSha256")!=expectedEvidenceSha256||ReadPins(c.GetProperty("pins"))!=pins)
            throw Bad("dynamic_adapter_policy");
        string adapter=Str(c,"adapterId");if(!adapter.StartsWith("NEW-",StringComparison.Ordinal))throw Bad("adapter_id");
        var p=c.GetProperty("clientPlaceholder");Shape(p,"profile","sourceInventorySha256","sourceGsMapId","descriptorId","mobileMapId","reason");
        string inventory=Hex(p,"sourceInventorySha256",64);int gsMap=Int(p,"sourceGsMapId");
        if(Str(p,"profile")!=SourceFixedPlaceholderPolicy.Profile||gsMap!=sources[0].Identity.SourceGsMapId||
            !clientMap.TryGetValue(Str(p,"descriptorId"),out var fallback)||fallback.MobileMapId!=UInt(p,"mobileMapId")||
            fallback.PresentationKind!=SourceVisualPresentationKind.FixedIdleOnly)throw Bad("dynamic_placeholder_policy");
        var policy=new SourceFixedPlaceholderPolicy(inventory,gsMap,fallback,Str(p,"reason"),Sha(config),expectedEvidenceSha256);
        var bindings=new List<SourceVisualBinding>();var used=new HashSet<SourceVisualIdentity>();
        foreach(var row in Array(c,"mappings",0,32))
        {
            Shape(row,"source","client");var source=ReadSource(row.GetProperty("source"),pins);
            if(!sourceMap.TryGetValue(source.Identity,out var verified)||verified!=source||!used.Add(source.Identity))throw Bad("source_template_evidence");
            var target=row.GetProperty("client");Shape(target,"descriptorId","mobileMapId","prototypeId","modelId","resourceName");
            if(!clientMap.TryGetValue(Str(target,"descriptorId"),out var client)||client.MobileMapId!=UInt(target,"mobileMapId")||
                client.PrototypeId!=UInt(target,"prototypeId")||client.ModelId!=UInt(target,"modelId")||client.ResourceName!=Str(target,"resourceName"))throw Bad("client_binding_mismatch");
            bindings.Add(new(source,client));
        }
        return new(adapter,Sha(config),pins,bindings.ToArray(),dynamicPresentationV2:true,dynamicPlaceholder:policy,dynamicSources:sources);
    }
}

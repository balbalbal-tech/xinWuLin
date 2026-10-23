using System.Collections.ObjectModel;
using System.Text.Json;
using System.Security.Cryptography;
using System.Text;

namespace Jianxia2.Shared.SourceVisuals;

// Pinned manual association evidence, never a historical foreign key or runtime UID.
public sealed record SourceFixedVisualOrigin(string SourceInventorySha256,string RegionVirtualPath,string RegionSha256,
    int RecordIndex,int RecordOffset,string RecordSha256,string OriginIdentitySha256,string AssociationKind,
    uint ClientMapId,uint ClientPrototypeId,uint ClientModelId,IReadOnlyList<uint> ClientSpawnIds);

public sealed class SourceFixedVisualScope
{
    internal SourceFixedVisualScope(SourceFixedVisualOrigin[] origins)
    {
        Origins=System.Array.AsReadOnly(origins.OrderBy(x=>x.OriginIdentitySha256,StringComparer.Ordinal).ToArray());
        IdentitySha256=SourceFixedVisualDigest.Compute(w=>{
            w.Write("NEW-manual-fixed-origin-visual-scope-v1");w.Write(Origins.Count);
            foreach(var o in Origins){w.Write(o.SourceInventorySha256);w.Write(o.RegionVirtualPath);w.Write(o.RegionSha256);
                w.Write(o.RecordIndex);w.Write(o.RecordOffset);w.Write(o.RecordSha256);w.Write(o.OriginIdentitySha256);
                w.Write(o.AssociationKind);w.Write(o.ClientMapId);w.Write(o.ClientPrototypeId);w.Write(o.ClientModelId);
                w.Write(o.ClientSpawnIds.Count);foreach(uint id in o.ClientSpawnIds)w.Write(id);}
        });
    }
    public ReadOnlyCollection<SourceFixedVisualOrigin> Origins {get;}
    public string IdentitySha256 {get;}
    public bool Contains(string inventory,string region,string regionSha,int index,int offset,string recordSha,string origin)
        =>Origins.Any(x=>x.SourceInventorySha256==inventory&&x.RegionVirtualPath==region&&x.RegionSha256==regionSha&&
            x.RecordIndex==index&&x.RecordOffset==offset&&x.RecordSha256==recordSha&&x.OriginIdentitySha256==origin);
}

// A single presentation-only fallback, reusable by future source kinds. Never a source model or gameplay policy.
public sealed class SourceFixedPlaceholderPolicy
{
    public const string Profile="NEW-client-unmapped-presentation-v1";
    internal SourceFixedPlaceholderPolicy(string inventory,int gsMap,SourceVisualClientDescriptor descriptor,string reason,string catalogSha,string evidenceSha)
    {
        SourceInventorySha256=inventory;SourceGsMapId=gsMap;Descriptor=descriptor;Reason=reason;
        IdentitySha256=SourceFixedVisualDigest.Compute(w=>{w.Write(Profile);w.Write(inventory);w.Write(gsMap);
            w.Write(descriptor.MobileMapId);w.Write(descriptor.DescriptorId);w.Write(reason);w.Write(catalogSha);w.Write(evidenceSha);});
    }
    public string SourceInventorySha256 {get;}
    public int SourceGsMapId {get;}
    public SourceVisualClientDescriptor Descriptor {get;}
    public string Reason {get;}
    public string IdentitySha256 {get;}
}

public sealed partial class SourceVisualCatalog
{
    // Only fixed population callers use this entry. All general/dynamic Load methods still reject schema3.
    public static SourceVisualCatalog LoadForFixedPopulation(byte[] configurationJson,byte[] evidenceJson,string expectedEvidenceSha256)
    {
        ArgumentNullException.ThrowIfNull(configurationJson);ArgumentNullException.ThrowIfNull(evidenceJson);
        Budget(configurationJson);Budget(evidenceJson);
        var config=(byte[])configurationJson.Clone();var evidence=(byte[])evidenceJson.Clone();
        using var header=Document(config);
        if(Int(header.RootElement,"schemaVersion")!=3)return Load(config,evidence,expectedEvidenceSha256);
        if(expectedEvidenceSha256 is not {Length:64}||expectedEvidenceSha256.Any(c=>!(c is >= '0' and <= '9' or >= 'a' and <= 'f'))||
            Sha(evidence)!=expectedEvidenceSha256)throw Bad("evidence_digest");
        try{return ReadFixedOrigins(config,evidence,expectedEvidenceSha256);}
        catch(JsonException ex){throw new InvalidDataException("source_visual_json",ex);}
        catch(FormatException ex){throw new InvalidDataException("source_visual_value",ex);}
        catch(InvalidOperationException ex){throw new InvalidDataException("source_visual_type",ex);}
        catch(OverflowException ex){throw new InvalidDataException("source_visual_range",ex);}
    }
    public SourceVisualTemplateEvidence RequireFixedSource(SourceVisualIdentity source)
    {
        if(!IsFixedOriginsV3)throw Bad("fixed_origin_mode");
        return FixedSourceEvidence.SingleOrDefault(x=>x.Identity==source)??throw Bad("fixed_source_evidence");
    }
    public string FixedPlaceholderTemplateIdentity(SourceVisualIdentity source,string inventory)
    {
        var s=RequireFixedSource(source);var policy=FixedPlaceholderPolicy;
        if(policy is null||policy.SourceInventorySha256!=inventory||policy.SourceGsMapId!=source.SourceGsMapId)
            throw Bad("placeholder_scope");
        return SourceFixedVisualDigest.Compute(w=>{
            w.Write("source-fixed-template-client-placeholder-v1");w.Write(inventory);w.Write(ConfigurationSha256);
            w.Write(source.SourceGsMapId);w.Write(source.SourceRevisionSha1);w.Write(Pins.TemplateTablePath);
            w.Write(source.TemplateTableSha256);w.Write(s.TemplatePhysicalLine);w.Write(source.TemplateRowSha256);
            w.Write(source.SourceTemplateKey);w.Write(source.SourceTemplateLookupHash);w.Write(policy.IdentitySha256);
        });
    }
    public bool IsExplicitlyMappedOrigin(string inventory,string origin)
    {
        if(!IsFixedOriginsV3)throw Bad("fixed_origin_mode");
        return Bindings.Any(x=>x.FixedScope!.Origins.Any(o=>o.SourceInventorySha256==inventory&&o.OriginIdentitySha256==origin));
    }
    public bool TryResolveFixedOrigin(SourceVisualIdentity source,string inventory,string origin,out SourceVisualBinding? binding)
    {
        if(!IsFixedOriginsV3)throw Bad("fixed_origin_mode");
        binding=Bindings.SingleOrDefault(x=>x.Source.Identity==source&&x.FixedScope!.Origins.Any(o=>
            o.SourceInventorySha256==inventory&&o.OriginIdentitySha256==origin));return binding is not null;
    }
    // Both sides derive the same template identity from the pinned catalog, not an arbitrary wire hash.
    public string FixedOriginTemplateIdentity(SourceVisualBinding binding,string inventory)
    {
        if(!IsFixedOriginsV3||binding.FixedScope is null||!Bindings.Any(x=>ReferenceEquals(x,binding))||
            binding.FixedScope.Origins.Any(x=>x.SourceInventorySha256!=inventory))throw Bad("fixed_origin_identity");
        var s=binding.Source;return SourceFixedVisualDigest.Compute(w=>{
            w.Write("source-fixed-template-origin-visual-v1");w.Write(inventory);w.Write(ConfigurationSha256);
            w.Write(s.Identity.SourceGsMapId);w.Write(s.Identity.SourceRevisionSha1);w.Write(Pins.TemplateTablePath);
            w.Write(s.Identity.TemplateTableSha256);w.Write(s.TemplatePhysicalLine);w.Write(s.Identity.TemplateRowSha256);
            w.Write(s.Identity.SourceTemplateKey);w.Write(s.Identity.SourceTemplateLookupHash);
            w.Write(binding.Client.DescriptorId);w.Write(binding.FixedScope.IdentitySha256);
        });
    }
    public void RequireFixedOriginsConsumed(int sourceMap,string inventory,IReadOnlySet<string> consumed)
    {
        if(!IsFixedOriginsV3)throw Bad("fixed_origin_mode");
        foreach(var binding in Bindings)
        {
            if(binding.Source.Identity.SourceGsMapId!=sourceMap)throw Bad("fixed_origin_map");
            foreach(var o in binding.FixedScope!.Origins)
                if(o.SourceInventorySha256!=inventory||!consumed.Contains(o.OriginIdentitySha256))throw Bad("fixed_origin_unconsumed");
        }
    }
    private static SourceVisualCatalog ReadFixedOrigins(byte[] config,byte[] evidence,string evidenceSha)
    {
        using var ed=Document(evidence);var e=ed.RootElement;
        Shape(e,"schemaVersion","historicalForeignKeyStatus","pins","sourceTemplates","clientDescriptors","fixedOrigins");
        if(Int(e,"schemaVersion")!=3||Str(e,"historicalForeignKeyStatus")!="UNKNOWN")throw Bad("evidence_header");
        var pins=ReadPins(e.GetProperty("pins"));
        var sources=Array(e,"sourceTemplates",1,32).Select(x=>ReadSource(x,pins)).ToArray();
        if(sources.Select(x=>x.Identity).Distinct().Count()!=sources.Length||
            sources.Select(x=>(x.Identity.SourceGsMapId,x.Identity.SourceTemplateKey)).Distinct().Count()!=sources.Length||
            sources.Select(x=>(x.Identity.SourceGsMapId,x.Identity.SourceTemplateLookupHash)).Distinct().Count()!=sources.Length)
            throw Bad("duplicate_source_evidence");
        var sourceMap=sources.ToDictionary(x=>x.Identity);
        var clients=Array(e,"clientDescriptors",1,32).Select(x=>ReadClient(x,2)).ToArray();
        if(clients.Any(x=>x.PresentationKind!=SourceVisualPresentationKind.FixedIdleOnly)||
            clients.Select(x=>x.DescriptorId).Distinct().Count()!=clients.Length||
            clients.Select(x=>(x.MobileMapId,x.PrototypeId)).Distinct().Count()!=clients.Length)throw Bad("fixed_client_evidence");
        var clientMap=clients.ToDictionary(x=>x.DescriptorId,StringComparer.Ordinal);
        var origins=new Dictionary<string,(SourceVisualTemplateEvidence Source,SourceFixedVisualOrigin Origin)>(StringComparer.Ordinal);
        foreach(var item in Array(e,"fixedOrigins",0,1800))
        {
            Shape(item,"source","sourceInventorySha256","regionVirtualPath","regionSha256","recordIndex","recordOffset",
                "recordSha256","originIdentitySha256","associationKind","clientMapId","clientPrototypeId","clientModelId","clientSpawnIds");
            var source=ReadSource(item.GetProperty("source"),pins);
            if(!sourceMap.TryGetValue(source.Identity,out var verified)||source!=verified)throw Bad("source_template_evidence");
            string inventory=Hex(item,"sourceInventorySha256",64),path=Str(item,"regionVirtualPath"),region=Hex(item,"regionSha256",64),
                record=Hex(item,"recordSha256",64),origin=Hex(item,"originIdentitySha256",64),kind=Str(item,"associationKind");
            int index=Int(item,"recordIndex"),offset=Int(item,"recordOffset");
            var parts=path.Split('\\');
            if(!path.StartsWith("\\maps\\",StringComparison.Ordinal)||path.Contains('/')||parts.Skip(1).Any(x=>x.Length==0||x is "." or ".."||x.Contains(':'))||
                index<0||index>=65536||offset<0||kind is not ("uniqueSameMapName" or "sharedModelAmbiguousInstance"))throw Bad("fixed_origin_proof");
            string calculated=SourceFixedVisualDigest.Compute(w=>{w.Write("source-fixed-origin-v1");w.Write(inventory);w.Write(path);
                w.Write(region);w.Write(index);w.Write(offset);w.Write(record);});
            if(calculated!=origin)throw Bad("fixed_origin_hash");
            uint map=UInt(item,"clientMapId"),prototype=UInt(item,"clientPrototypeId"),model=UInt(item,"clientModelId");
            var ids=Array(item,"clientSpawnIds",1,1800).Select(x=>x.GetUInt32()).ToArray();
            if(map==0||prototype==0||model==0||ids.Any(x=>x==0)||ids.Distinct().Count()!=ids.Length||
                (kind=="uniqueSameMapName"&&ids.Length!=1)||(kind=="sharedModelAmbiguousInstance"&&ids.Length<2))throw Bad("fixed_client_candidates");
            System.Array.Sort(ids);
            var proof=new SourceFixedVisualOrigin(inventory,path,region,index,offset,record,origin,kind,map,prototype,model,System.Array.AsReadOnly(ids));
            if(!origins.TryAdd(origin,(verified,proof)))throw Bad("duplicate_fixed_origin");
        }
        if(origins.Values.Select(x=>x.Origin.SourceInventorySha256).Distinct().Count()>1||
            sources.Select(x=>x.Identity.SourceGsMapId).Distinct().Count()!=1||clients.Select(x=>x.MobileMapId).Distinct().Count()!=1)
            throw Bad("fixed_origin_mixed_map");
        using var cd=Document(config);var r=cd.RootElement;
        Shape(r,"schemaVersion","adapterPolicy","adapterId","historicalForeignKeyStatus","ordinaryWorldActivation",
            "matchingPolicy","missingMappingPolicy","evidenceSha256","pins","mappings","clientPlaceholder");
        if(Int(r,"schemaVersion")!=3||Str(r,"adapterPolicy")!="NEW"||Str(r,"historicalForeignKeyStatus")!="UNKNOWN"||
            r.GetProperty("ordinaryWorldActivation").ValueKind!=JsonValueKind.False||Str(r,"matchingPolicy")!="explicit-fixed-origin-identity-only"||
            Str(r,"missingMappingPolicy") is not ("fail-closed" or "client-placeholder-only")||Str(r,"evidenceSha256")!=evidenceSha||ReadPins(r.GetProperty("pins"))!=pins)
            throw Bad("adapter_policy");
        SourceFixedPlaceholderPolicy? placeholder=null;
        var placeholderJson=r.GetProperty("clientPlaceholder");
        if(Str(r,"missingMappingPolicy")=="client-placeholder-only")
        {
            Shape(placeholderJson,"profile","sourceInventorySha256","sourceGsMapId","descriptorId","mobileMapId","reason");
            string inventory=Hex(placeholderJson,"sourceInventorySha256",64);int placeholderSourceMap=Int(placeholderJson,"sourceGsMapId");
            if(Str(placeholderJson,"profile")!=SourceFixedPlaceholderPolicy.Profile||!clientMap.TryGetValue(Str(placeholderJson,"descriptorId"),out var descriptor)||
                descriptor.MobileMapId!=UInt(placeholderJson,"mobileMapId")||sources.Any(x=>x.Identity.SourceGsMapId!=placeholderSourceMap)||
                origins.Values.Any(x=>x.Origin.SourceInventorySha256!=inventory))throw Bad("placeholder_policy");
            placeholder=new(inventory,placeholderSourceMap,descriptor,Str(placeholderJson,"reason"),Sha(config),evidenceSha);
        }
        else if(placeholderJson.ValueKind!=JsonValueKind.Null)throw Bad("placeholder_unrequested");
        string adapter=Str(r,"adapterId");if(!adapter.StartsWith("NEW-",StringComparison.Ordinal))throw Bad("adapter_id");
        var used=new HashSet<string>(StringComparer.Ordinal);var usedSources=new HashSet<SourceVisualIdentity>();var result=new List<SourceVisualBinding>();
        var groupKeys=new HashSet<(SourceVisualIdentity,string)>();
        foreach(var row in Array(r,"mappings",0,32))
        {
            Shape(row,"source","client","originIdentities");var source=ReadSource(row.GetProperty("source"),pins);
            if(!sourceMap.TryGetValue(source.Identity,out var verified)||source!=verified)throw Bad("source_template_evidence");
            var target=row.GetProperty("client");Shape(target,"descriptorId","mobileMapId","prototypeId","modelId","resourceName");
            if(!clientMap.TryGetValue(Str(target,"descriptorId"),out var client)||UInt(target,"mobileMapId")!=client.MobileMapId||
                UInt(target,"prototypeId")!=client.PrototypeId||UInt(target,"modelId")!=client.ModelId||Str(target,"resourceName")!=client.ResourceName)
                throw Bad("client_binding_mismatch");
            if(!groupKeys.Add((source.Identity,client.DescriptorId)))throw Bad("duplicate_fixed_scope_group");
            var proofs=new List<SourceFixedVisualOrigin>();
            foreach(var value in Array(row,"originIdentities",1,1800))
            {
                string? id=value.GetString();
                if(id is null||!origins.TryGetValue(id,out var entry)||entry.Source!=verified||!used.Add(id))throw Bad("fixed_scope_origin");
                var o=entry.Origin;if(o.ClientMapId!=client.MobileMapId||o.ClientPrototypeId!=client.PrototypeId||o.ClientModelId!=client.ModelId)
                    throw Bad("fixed_scope_target");
                proofs.Add(o);
            }
            usedSources.Add(source.Identity);result.Add(new(verified,client,new(proofs.ToArray())));
        }
        if(used.Count!=origins.Count||(placeholder is null&&(usedSources.Count!=sources.Length||result.Count==0)))throw Bad("fixed_scope_coverage");
        return new(adapter,Sha(config),pins,result.ToArray(),fixedOriginsV3:true,placeholder:placeholder,fixedSources:sources);
    }
}

internal static class SourceFixedVisualDigest
{
    // Same BinaryWriter UTF8(false,true) primitive encoding used by source-fixed-origin-v1.
    internal static string Compute(Action<BinaryWriter> write)
    {
        using var bytes=new MemoryStream();using(var writer=new BinaryWriter(bytes,new UTF8Encoding(false,true),true))write(writer);
        return Convert.ToHexString(SHA256.HashData(bytes.ToArray())).ToLowerInvariant();
    }
}

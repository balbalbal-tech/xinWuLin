using System.Collections.ObjectModel;
using System.Security.Cryptography;
using System.Text.Json;

namespace Jianxia2.Shared.SourceVisuals;

// Source identities are not client IDs or coordinates. Row SHA excludes CR/LF;
// the independent byte-exact row hash remains on SourceVisualTemplateEvidence.
public readonly record struct SourceVisualIdentity(int SourceGsMapId, string SourceTemplateKey,
    uint SourceTemplateLookupHash, string SourceRevisionSha1, string TemplateTableSha256,
    string TemplateRowSha256);

public sealed record SourceVisualPins(string SourceRepository, string SourceRevisionSha1,
    string TemplateTablePath, string TemplateTableSha256, string TemplateTableGitBlob,
    string ClientRepository, string ClientRevisionSha1, string ClientWorlddbSha256,
    string AssetRepository, string AssetRevisionSha1, string AssetManifestGitBlob);
public sealed record SourceVisualTemplateEvidence(SourceVisualIdentity Identity,
    int TemplatePhysicalLine, string RawRowIncludingNewlineSha256, string NpcResType);
public sealed record SourceVisualResourceReference(string Role, string Path, string GitBlob);

public enum SourceVisualPresentationKind { MonsterFiveAnimations, FixedIdleOnly }

// A verified *display* description. It carries no gameplay/coordinate authority.
// Collections are read-only snapshots; construction is confined to this parser.
public sealed class SourceVisualClientDescriptor
{
    internal SourceVisualClientDescriptor(string id, uint map, uint prototype, uint model, string name,
        string prototypeRow, string modelRow, string resource, double scale, string scene, string sceneBlob,
        string buffer, string bufferBlob, int bufferBytes, string texture, string textureBlob,
        SourceVisualResourceReference[] original, string[] animations, SourceVisualPresentationKind presentationKind = SourceVisualPresentationKind.MonsterFiveAnimations)
    {
        PresentationKind=presentationKind; DescriptorId=id; MobileMapId=map; PrototypeId=prototype; ModelId=model; ClientName=name;
        PrototypeRowSha256=prototypeRow; ModelRowSha256=modelRow; ResourceName=resource; ModelScale=scale;
        Scene=scene; SceneGitBlob=sceneBlob; BufferPath=buffer; BufferGitBlob=bufferBlob;
        BufferByteLength=bufferBytes; TexturePath=texture; TextureGitBlob=textureBlob;
        OriginalResources=System.Array.AsReadOnly((SourceVisualResourceReference[])original.Clone());
        Animations=System.Array.AsReadOnly((string[])animations.Clone());
    }
    public SourceVisualPresentationKind PresentationKind { get; }
    public string DescriptorId { get; } public uint MobileMapId { get; }
    public uint PrototypeId { get; } public uint ModelId { get; } public string ClientName { get; }
    public string PrototypeRowSha256 { get; } public string ModelRowSha256 { get; }
    public string ResourceName { get; } public double ModelScale { get; }
    public string Scene { get; } public string SceneGitBlob { get; }
    public string BufferPath { get; } public string BufferGitBlob { get; } public int BufferByteLength { get; }
    public string TexturePath { get; } public string TextureGitBlob { get; }
    public ReadOnlyCollection<SourceVisualResourceReference> OriginalResources { get; }
    public ReadOnlyCollection<string> Animations { get; }
}

public sealed class SourceVisualBinding
{
    internal SourceVisualBinding(SourceVisualTemplateEvidence source, SourceVisualClientDescriptor client, SourceFixedVisualScope? fixedScope=null)
    { Source=source; Client=client; FixedScope=fixedScope; }
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public SourceFixedVisualScope? FixedScope { get; }
    public SourceVisualTemplateEvidence Source { get; }
    public SourceVisualClientDescriptor Client { get; }
    public string AdapterPolicy => "NEW";
    public string HistoricalForeignKeyStatus => "UNKNOWN";
    public bool OrdinaryWorldActivation => false;
}

// Explicitly loaded catalog, never an admission capability or a global default.
// Activation=false is a safety constraint for this unwired slice, not a permanent
// per-monster admission policy. A future generic capability/configuration gate owns
// activation; never add species branches here.
// Evidence labels bind declared source provenance; resource bytes are not pinned in code.
// Changing one configured target to another verified descriptor changes the result.
public sealed partial class SourceVisualCatalog
{
    public const string VerifiedEvidenceSha256="35e0cfcee5c975dff03616a6cea4d8456f2093fa880ab1ab7853dc6c2185f9c0";
    public const int MaximumJsonBytes=262144;
    private readonly IReadOnlyDictionary<SourceVisualIdentity,SourceVisualBinding> bindings;
    private SourceVisualCatalog(string adapterId, string configDigest, SourceVisualPins pins, SourceVisualBinding[] values, bool fixedOriginsV3=false, SourceFixedPlaceholderPolicy? placeholder=null, SourceVisualTemplateEvidence[]? fixedSources=null, bool dynamicPresentationV2=false, SourceFixedPlaceholderPolicy? dynamicPlaceholder=null, SourceVisualTemplateEvidence[]? dynamicSources=null)
    {
        IsDynamicPresentationV2=dynamicPresentationV2; DynamicPlaceholderPolicy=dynamicPlaceholder; DynamicSourceEvidence=System.Array.AsReadOnly(dynamicSources??System.Array.Empty<SourceVisualTemplateEvidence>());
        AdapterId=adapterId; ConfigurationSha256=configDigest; Pins=pins; IsFixedOriginsV3=fixedOriginsV3; FixedPlaceholderPolicy=placeholder;
        FixedSourceEvidence=System.Array.AsReadOnly(fixedSources??System.Array.Empty<SourceVisualTemplateEvidence>());
        Bindings=System.Array.AsReadOnly(values);
        bindings=new ReadOnlyDictionary<SourceVisualIdentity,SourceVisualBinding>(values.Where(x=>x.FixedScope is null).ToDictionary(x=>x.Source.Identity));
    }
    public SourceFixedPlaceholderPolicy? FixedPlaceholderPolicy { get; }
    public ReadOnlyCollection<SourceVisualTemplateEvidence> FixedSourceEvidence { get; }
    public bool IsFixedOriginsV3 { get; }
    public string AdapterId { get; } public string ConfigurationSha256 { get; }
    public SourceVisualPins Pins { get; } public ReadOnlyCollection<SourceVisualBinding> Bindings { get; }
    public string AdapterPolicy => "NEW"; public string HistoricalForeignKeyStatus => "UNKNOWN";
    public bool OrdinaryWorldActivation => false;

    // Exact identity only. Missing/incorrect source never aliases to a similar name or 无赖.
    public bool TryResolve(SourceVisualIdentity identity, out SourceVisualBinding? binding)
        => bindings.TryGetValue(identity,out binding);
    public SourceVisualBinding ResolveRequired(SourceVisualIdentity identity)
        => bindings.TryGetValue(identity,out var result) ? result : throw Bad("source_identity_not_mapped");

    public static SourceVisualCatalog Load(byte[] configurationJson, byte[] verifiedEvidenceJson)
        => LoadCore(configurationJson, verifiedEvidenceJson, VerifiedEvidenceSha256, allowVersion2: false);

    // This compatibility label comes from explicit deployment input. Declared source
    // identities remain bound to it, but formatting/content bytes are not admission pins.
    public static SourceVisualCatalog Load(byte[] configurationJson, byte[] verifiedEvidenceJson, string expectedEvidenceSha256)
        => LoadCore(configurationJson, verifiedEvidenceJson, expectedEvidenceSha256, allowVersion2: true);

    // Only an explicitly negotiated fixed-world-v2 launch may use an empty dynamic catalog.
    public static SourceVisualCatalog LoadForFixedWorldV2(byte[] configurationJson,byte[] verifiedEvidenceJson,string expectedEvidenceSha256)
        =>LoadCore(configurationJson,verifiedEvidenceJson,expectedEvidenceSha256,allowVersion2:true,allowEmpty:true);

    private static SourceVisualCatalog LoadCore(byte[] configurationJson, byte[] verifiedEvidenceJson, string expectedEvidenceSha256, bool allowVersion2,bool allowEmpty=false)
    {
        ArgumentNullException.ThrowIfNull(configurationJson); ArgumentNullException.ThrowIfNull(verifiedEvidenceJson);
        // Snapshot caller-owned buffers: later caller mutations cannot change a validated catalog.
        Budget(configurationJson); Budget(verifiedEvidenceJson);
        var config=(byte[])configurationJson.Clone(); var evidence=(byte[])verifiedEvidenceJson.Clone();
        if(expectedEvidenceSha256 is not {Length:64} || expectedEvidenceSha256.Any(c=>!(c is >= '0' and <= '9' or >= 'a' and <= 'f')))throw Bad("evidence_digest");
        try { return Read(config,evidence,expectedEvidenceSha256,allowVersion2,allowEmpty); }
        catch(JsonException ex) { throw new InvalidDataException("source_visual_json",ex); }
        catch(FormatException ex) { throw new InvalidDataException("source_visual_value",ex); }
        catch(InvalidOperationException ex) { throw new InvalidDataException("source_visual_type",ex); }
        catch(OverflowException ex) { throw new InvalidDataException("source_visual_range",ex); }
    }

    private static SourceVisualCatalog Read(byte[] config, byte[] evidence, string expectedEvidenceSha256, bool allowVersion2,bool allowEmpty=false)
    {
        using var ed=Document(evidence); var e=ed.RootElement;
        Shape(e,"schemaVersion","historicalForeignKeyStatus","pins","sourceTemplates","clientDescriptors");
        int version=Int(e,"schemaVersion");
        if(version is not (1 or 2) || version==2&&!allowVersion2 || version==1&&expectedEvidenceSha256!=VerifiedEvidenceSha256 ||
            Str(e,"historicalForeignKeyStatus")!="UNKNOWN")throw Bad("evidence_header");
        if(allowEmpty&&version!=2)throw Bad("empty_mode_requires_v2");
        int minimum=allowEmpty?0:1;
        var pins=ReadPins(e.GetProperty("pins"));
        var sources=Array(e,"sourceTemplates",minimum,32).Select(x=>ReadSource(x,pins)).ToArray();
        var sourceMap=new Dictionary<SourceVisualIdentity,SourceVisualTemplateEvidence>();
        var sourceKeys=new HashSet<(int,string)>(); var nativeHashes=new HashSet<(int,uint)>();
        foreach(var s in sources)
            if(!sourceMap.TryAdd(s.Identity,s)||!sourceKeys.Add((s.Identity.SourceGsMapId,s.Identity.SourceTemplateKey))||
                !nativeHashes.Add((s.Identity.SourceGsMapId,s.Identity.SourceTemplateLookupHash)))throw Bad("duplicate_source_evidence");
        var clients=Array(e,"clientDescriptors",minimum,32).Select(x=>ReadClient(x,version)).ToArray();
        var clientMap=new Dictionary<string,SourceVisualClientDescriptor>(StringComparer.Ordinal);
        var clientIds=new HashSet<(uint,uint)>();
        foreach(var c in clients)
            if(!clientMap.TryAdd(c.DescriptorId,c)||!clientIds.Add((c.MobileMapId,c.PrototypeId)))throw Bad("duplicate_client_evidence");

        using var cd=Document(config); var r=cd.RootElement;
        Shape(r,"schemaVersion","adapterPolicy","adapterId","historicalForeignKeyStatus","ordinaryWorldActivation",
            "matchingPolicy","missingMappingPolicy","evidenceSha256","pins","mappings");
        if(Int(r,"schemaVersion")!=version||Str(r,"adapterPolicy")!="NEW"||Str(r,"historicalForeignKeyStatus")!="UNKNOWN"||
            r.GetProperty("ordinaryWorldActivation").ValueKind!=JsonValueKind.False||
            Str(r,"matchingPolicy")!="explicit-source-identity-only"||Str(r,"missingMappingPolicy")!="fail-closed"||
            Str(r,"evidenceSha256")!=expectedEvidenceSha256)throw Bad("adapter_policy");
        var adapterId=Str(r,"adapterId"); if(!adapterId.StartsWith("NEW-",StringComparison.Ordinal))throw Bad("adapter_id");
        if(ReadPins(r.GetProperty("pins"))!=pins)throw Bad("provenance_pin");
        var rows=Array(r,"mappings",minimum,32);
        if((rows.Length==0||sources.Length==0||clients.Length==0)&&
            !(allowEmpty&&version==2&&rows.Length==0&&sources.Length==0&&clients.Length==0))throw Bad("empty_catalog_consistency");
        if(rows.Length!=sources.Length)throw Bad("mapping_coverage");
        var used=new HashSet<SourceVisualIdentity>(); var result=new List<SourceVisualBinding>();
        foreach(var row in rows)
        {
            Shape(row,"source","client"); var source=ReadSource(row.GetProperty("source"),pins);
            if(!sourceMap.TryGetValue(source.Identity,out var verified)||source!=verified)throw Bad("source_template_evidence");
            if(!used.Add(source.Identity))throw Bad("duplicate_source_mapping");
            var target=row.GetProperty("client");
            Shape(target,"descriptorId","mobileMapId","prototypeId","modelId","resourceName");
            if(!clientMap.TryGetValue(Str(target,"descriptorId"),out var client))throw Bad("client_descriptor_not_verified");
            if(UInt(target,"mobileMapId")!=client.MobileMapId||UInt(target,"prototypeId")!=client.PrototypeId||
               UInt(target,"modelId")!=client.ModelId||Str(target,"resourceName")!=client.ResourceName)throw Bad("client_binding_mismatch");
            // No source-name/client-name equality, numeric-ID coercion, or fallback exists here.
            result.Add(new SourceVisualBinding(verified,client));
        }
        if(used.Count!=sources.Length)throw Bad("mapping_coverage");
        return new SourceVisualCatalog(adapterId,Sha(config),pins,result.ToArray());
    }

    private static SourceVisualPins ReadPins(JsonElement p)
    {
        Shape(p,"sourceRepository","sourceRevisionSha1","templateTablePath","templateTableSha256","templateTableGitBlob",
            "clientRepository","clientRevisionSha1","clientWorlddbSha256","assetRepository","assetRevisionSha1","assetManifestGitBlob");
        return new SourceVisualPins(Str(p,"sourceRepository"),Hex(p,"sourceRevisionSha1",40),Str(p,"templateTablePath"),
            Hex(p,"templateTableSha256",64),Hex(p,"templateTableGitBlob",40),Str(p,"clientRepository"),
            Hex(p,"clientRevisionSha1",40),Hex(p,"clientWorlddbSha256",64),Str(p,"assetRepository"),
            Hex(p,"assetRevisionSha1",40),Hex(p,"assetManifestGitBlob",40));
    }
    private static SourceVisualTemplateEvidence ReadSource(JsonElement s,SourceVisualPins p)
    {
        Shape(s,"sourceGsMapId","sourceTemplateKey","sourceTemplateLookupHash","sourceRevisionSha1","templateTableSha256",
            "templateRowSha256","templatePhysicalLine","rawRowIncludingNewlineSha256","npcResType");
        var identity=new SourceVisualIdentity(Int(s,"sourceGsMapId"),Str(s,"sourceTemplateKey"),UInt(s,"sourceTemplateLookupHash"),
            Hex(s,"sourceRevisionSha1",40),Hex(s,"templateTableSha256",64),Hex(s,"templateRowSha256",64));
        int line=Int(s,"templatePhysicalLine");
        if(identity.SourceGsMapId<=0||identity.SourceTemplateLookupHash==0||line<=0||
            identity.SourceRevisionSha1!=p.SourceRevisionSha1||identity.TemplateTableSha256!=p.TemplateTableSha256)throw Bad("source_pin");
        return new SourceVisualTemplateEvidence(identity,line,Hex(s,"rawRowIncludingNewlineSha256",64),Str(s,"npcResType"));
    }
    private static SourceVisualClientDescriptor ReadClient(JsonElement c,int version)
    {
        string[] fields=["descriptorId","mobileMapId","prototypeId","modelId","clientName","prototypeRowSha256","modelRowSha256",
            "resourceName","modelScale","scene","sceneGitBlob","bufferPath","bufferGitBlob","bufferByteLength",
            "texturePath","textureGitBlob","originalResources","animations"];
        Shape(c,version==2?fields.Concat(new[]{"presentationKind"}).ToArray():fields);
        var kind=SourceVisualPresentationKind.MonsterFiveAnimations;
        if(version==2)kind=Str(c,"presentationKind") switch {
            "MonsterFiveAnimations"=>SourceVisualPresentationKind.MonsterFiveAnimations,
            "FixedIdleOnly"=>SourceVisualPresentationKind.FixedIdleOnly,
            _=>throw Bad("presentation_kind") };
        var name=Str(c,"resourceName");
        string prefix=kind==SourceVisualPresentationKind.MonsterFiveAnimations?"monster_":"npc_";
        if(!name.StartsWith(prefix,StringComparison.Ordinal)||!name.All(x=>char.IsAsciiLetterOrDigit(x)||x=='_'))throw Bad("resource_name");
        var scene=Str(c,"scene"); var buffer=Str(c,"bufferPath"); var texture=Str(c,"texturePath");
        if(scene!=$"res://assets/characters/{name}.gltf"||buffer!=$"res://assets/characters/{name}.bin"||
            !texture.StartsWith("res://assets/characters/textures/",StringComparison.Ordinal)||
            !texture.EndsWith(".png",StringComparison.Ordinal)||texture.Contains("..")||texture.Contains('\\'))throw Bad("resource_path");
        uint map=UInt(c,"mobileMapId"),prototype=UInt(c,"prototypeId"),model=UInt(c,"modelId");
        int bufferBytes=Int(c,"bufferByteLength"); double scale=c.GetProperty("modelScale").GetDouble();
        if(map==0||prototype==0||model==0||bufferBytes<=0||!double.IsFinite(scale)||scale<=0||scale>100)throw Bad("client_value");
        var required=new HashSet<string>(kind==SourceVisualPresentationKind.MonsterFiveAnimations?new[]{"idle","run","attack","hurt","death"}:new[]{"idle"},StringComparer.Ordinal);
        var animations=Array(c,"animations",required.Count,required.Count).Select(x=>x.GetString()??throw Bad("animation_null")).ToArray();
        if(animations.Distinct(StringComparer.Ordinal).Count()!=required.Count||!required.SetEquals(animations))throw Bad("animation_set");
        var roles=new HashSet<string>(new[]{"prefab","material","mesh","texture"}.Concat(animations.Select(x=>"animation:"+x)),StringComparer.Ordinal);
        var refs=Array(c,"originalResources",4+required.Count,4+required.Count).Select(x=>
        {
            Shape(x,"role","path","gitBlob"); var role=Str(x,"role"); var path=Str(x,"path");
            if(!roles.Remove(role)||!path.StartsWith("Assets/",StringComparison.Ordinal)||path.Contains("..")||path.Contains('\\'))throw Bad("original_resource");
            return new SourceVisualResourceReference(role,path,Hex(x,"gitBlob",40));
        }).ToArray();
        if(roles.Count!=0||refs.Single(x=>x.Role=="texture").GitBlob!=Hex(c,"textureGitBlob",40))throw Bad("resource_closure");
        return new SourceVisualClientDescriptor(Str(c,"descriptorId"),map,prototype,model,Str(c,"clientName"),
            Hex(c,"prototypeRowSha256",64),Hex(c,"modelRowSha256",64),name,scale,scene,Hex(c,"sceneGitBlob",40),
            buffer,Hex(c,"bufferGitBlob",40),bufferBytes,texture,Hex(c,"textureGitBlob",40),refs,animations,kind);
    }

    private static JsonDocument Document(byte[] bytes)
    {
        ReadOnlyMemory<byte> json=bytes;
        if(bytes.AsSpan().StartsWith(new byte[]{0xef,0xbb,0xbf}))json=json[3..];
        var d=JsonDocument.Parse(json,new JsonDocumentOptions{MaxDepth=16,CommentHandling=JsonCommentHandling.Disallow,AllowTrailingCommas=false});
        try { Unique(d.RootElement); return d; } catch { d.Dispose(); throw; }
    }
    private static void Unique(JsonElement e)
    {
        if(e.ValueKind==JsonValueKind.Object)
        { var names=new HashSet<string>(StringComparer.Ordinal); foreach(var p in e.EnumerateObject()) { if(!names.Add(p.Name))throw Bad("duplicate_json_member"); Unique(p.Value); } }
        else if(e.ValueKind==JsonValueKind.Array)foreach(var item in e.EnumerateArray())Unique(item);
    }
    private static void Shape(JsonElement e,params string[] names)
    {
        if(e.ValueKind!=JsonValueKind.Object)throw Bad("object_required");
        var expected=new HashSet<string>(names,StringComparer.Ordinal);
        foreach(var p in e.EnumerateObject())if(!expected.Remove(p.Name))throw Bad("unknown_json_member");
        if(expected.Count!=0)throw Bad("missing_json_member");
    }
    private static JsonElement[] Array(JsonElement parent,string name,int min,int max)
    {var a=parent.GetProperty(name);if(a.ValueKind!=JsonValueKind.Array||a.GetArrayLength()<min||a.GetArrayLength()>max)throw Bad("array_budget");return a.EnumerateArray().ToArray();}
    private static string Str(JsonElement e,string name)
    {var s=e.GetProperty(name).GetString();if(string.IsNullOrWhiteSpace(s)||s.Length>512||s.Any(char.IsControl))throw Bad("string_value");return s;}
    private static string Hex(JsonElement e,string name,int length)
    {var s=Str(e,name);if(s.Length!=length||s.Any(x=>!(x>='0'&&x<='9'||x>='a'&&x<='f')))throw Bad("hex_value");return s;}
    private static int Int(JsonElement e,string name)=>e.GetProperty(name).GetInt32();
    private static uint UInt(JsonElement e,string name)=>e.GetProperty(name).GetUInt32();
    private static string Sha(byte[] bytes)=>Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
    private static void Budget(byte[] bytes){if(bytes.Length is <1 or >MaximumJsonBytes)throw Bad("json_budget");}
    private static InvalidDataException Bad(string reason)=>new("source_visual_"+reason);
}

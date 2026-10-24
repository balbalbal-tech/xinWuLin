using System.Text.Json;
using System.Text.Json.Serialization;

namespace Jianxia2.Shared.SourceWorld;

// NEW, read-only GS source preview. Neither visual admission nor this protocol
// grants transaction, item creation, Lua execution or currency authority.
public sealed record SourceFixedTextPreviewIdentity(int Version,string Profile,
    SourceFixedIdentity Fixed,string CatalogSha256);
public sealed record SourceFixedTextPreviewScope(string WorldEpoch,long SelectionEpoch,ulong InstanceRaw);
public sealed record SourceFixedTextPreviewTarget(uint RuntimeUid,long Generation,string OriginIdentitySha256);
public sealed record SourceFixedTextPreviewCapability(string OriginIdentitySha256,string ScriptSha256,
    string BodySha256);
public sealed record SourceFixedTextPreviewPublicContract(SourceFixedTextPreviewIdentity Identity,
    SourceFixedTextPreviewCapability[] Capabilities);
public sealed record SourceFixedTextPreviewCapabilitiesRequest(SourceFixedTextPreviewIdentity Identity,
    SourceFixedTextPreviewScope Scope,long Sequence);
public sealed record SourceFixedTextPreviewCapabilitiesResult(SourceFixedTextPreviewIdentity Identity,
    SourceFixedTextPreviewScope Scope,long Sequence,bool Accepted,string Reason,
    SourceFixedTextPreviewCapability[] Capabilities);
public sealed record SourceFixedTextPreviewRequest(SourceFixedTextPreviewIdentity Identity,
    SourceFixedTextPreviewScope Scope,SourceFixedTextPreviewTarget Target,long Sequence,string MenuToken);
public sealed record SourceFixedTextPreviewClose(SourceFixedTextPreviewIdentity Identity,
    SourceFixedTextPreviewScope Scope,SourceFixedTextPreviewTarget Target,long Sequence,string MenuToken);
// Literal source text only. Not the original Talk VM/menu/callback state machine.
public sealed record SourceFixedTextPreviewPage(SourceFixedTextPreviewIdentity Identity,
    SourceFixedTextPreviewScope Scope,SourceFixedTextPreviewTarget Target,long Sequence,string Status,string Reason,
    string MenuToken,string Body)
{
    public bool CanTransact=>false;
    public bool CanExecuteCallbacks=>false;
}

public static class SourceFixedTextPreviewWire
{
    public const string Profile="NEW-fixed-literal-text-preview-v1";
    public const ushort CapabilitiesRequest=2995,CapabilitiesResult=2996,Open=2997,PageResult=2998,Close=2999;
    public const int MaximumPayloadBytes=32768,MaximumCapabilities=64,MaximumBodyUtf8Bytes=4096;
    private static readonly JsonSerializerOptions Json=new()
    {
        PropertyNamingPolicy=JsonNamingPolicy.CamelCase,PropertyNameCaseInsensitive=false,
        UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,NumberHandling=JsonNumberHandling.Strict,MaxDepth=16
    };
    public static byte[] Encode<T>(T value)
    {
        Validate(value);byte[] bytes=JsonSerializer.SerializeToUtf8Bytes(value,Json);
        if(bytes.Length>MaximumPayloadBytes)throw Bad("payload_bytes");return bytes;
    }
    public static T Decode<T>(ReadOnlySpan<byte> payload)
    {
        if(payload.Length is <1 or >MaximumPayloadBytes)throw Bad("payload_bytes");
        try
        {
            using var source=JsonDocument.Parse(payload.ToArray(),new JsonDocumentOptions{MaxDepth=16});Unique(source.RootElement);
            var result=JsonSerializer.Deserialize<T>(payload,Json);Validate(result);
            using var canonical=JsonDocument.Parse(JsonSerializer.SerializeToUtf8Bytes(result,Json));
            Shape(source.RootElement,canonical.RootElement);return result!;
        }
        catch(JsonException error){throw new InvalidDataException("fixed_text_preview_json",error);}
    }
    public static void ValidateIdentity(SourceFixedTextPreviewIdentity identity)
    {
        if(identity is null||identity.Version!=1||identity.Profile!=Profile||identity.Fixed is null)throw Bad("identity");
        SourceFixedWire.ValidateIdentity(identity.Fixed);Hash(identity.CatalogSha256);
    }
    public static void ValidateScope(SourceFixedTextPreviewScope scope)
    {
        if(scope is null||scope.SelectionEpoch<0||scope.InstanceRaw==0||
            !Guid.TryParseExact(scope.WorldEpoch,"N",out var id)||id==Guid.Empty)throw Bad("scope");
    }
    public static void ValidateTarget(SourceFixedTextPreviewTarget target)
    {
        if(target is null||target.RuntimeUid==0||target.Generation<1)throw Bad("target");Hash(target.OriginIdentitySha256);
    }
    public static void RequireContext(SourceFixedTextPreviewIdentity identity,SourceFixedTextPreviewScope scope,
        SourceFixedTextPreviewIdentity expectedIdentity,SourceFixedTextPreviewScope expectedScope)
    {
        ValidateIdentity(identity);ValidateScope(scope);
        if(identity!=expectedIdentity||scope!=expectedScope)throw Bad("context_mismatch");
    }
    public static void Validate<T>(T message)
    {
        switch(message)
        {
            case SourceFixedTextPreviewPublicContract p:ValidateIdentity(p.Identity);Capabilities(p.Capabilities);break;
            case SourceFixedTextPreviewCapabilitiesRequest r:Header(r.Identity,r.Scope,r.Sequence);break;
            case SourceFixedTextPreviewCapabilitiesResult r:
                Header(r.Identity,r.Scope,r.Sequence);Capabilities(r.Capabilities);Text(r.Reason,80,true);
                if(r.Accepted?(r.Reason.Length!=0):(r.Reason.Length==0||r.Capabilities.Length!=0))throw Bad("capability_status");break;
            case SourceFixedTextPreviewRequest r:
                Header(r.Identity,r.Scope,r.Sequence);ValidateTarget(r.Target);Token(r.MenuToken,true);break;
            case SourceFixedTextPreviewClose r:
                Header(r.Identity,r.Scope,r.Sequence);ValidateTarget(r.Target);Token(r.MenuToken,false);break;
            case SourceFixedTextPreviewPage r:
                Header(r.Identity,r.Scope,r.Sequence);ValidateTarget(r.Target);Text(r.Reason,80,true);
                if(r.Status=="open")
                {Token(r.MenuToken,false);Text(r.Body,2046,false);if(r.Reason.Length!=0||System.Text.Encoding.UTF8.GetByteCount(r.Body)>MaximumBodyUtf8Bytes)throw Bad("body");}
                else if(r.Status is "closed" or "refused")
                {if(r.MenuToken!=""||r.Body!=""||(r.Status=="refused"?r.Reason.Length==0:r.Reason.Length!=0))throw Bad("status");}
                else throw Bad("status");break;
            default:throw Bad("message_type");
        }
    }
    private static void Header(SourceFixedTextPreviewIdentity identity,SourceFixedTextPreviewScope scope,long sequence)
    {ValidateIdentity(identity);ValidateScope(scope);if(sequence<1)throw Bad("sequence");}
    private static void Capabilities(SourceFixedTextPreviewCapability[] rows)
    {
        if(rows is null||rows.Length>MaximumCapabilities)throw Bad("capabilities");
        var origins=new HashSet<string>(StringComparer.Ordinal);
        foreach(var row in rows)
        {
            if(row is null)throw Bad("capability");
            Hash(row.OriginIdentitySha256);Hash(row.ScriptSha256);Hash(row.BodySha256);
            if(!origins.Add(row.OriginIdentitySha256))throw Bad("duplicate_origin");
        }
    }
    private static void Hash(string value)
    {if(value is not{Length:64}||value.Any(c=>!(c is >= '0' and <= '9' or >= 'a' and <= 'f')))throw Bad("hash");}
    private static void Token(string value,bool allowEmpty)
    {if(allowEmpty&&value=="")return;if(!Guid.TryParseExact(value,"N",out var id)||id==Guid.Empty)throw Bad("menu_token");}
    private static void Text(string value,int maximum,bool empty)
    {
        if(value is null||value.Length>maximum||(!empty&&string.IsNullOrWhiteSpace(value))||value.Any(char.IsControl))throw Bad("text");
        for(int i=0;i<value.Length;i++)if(char.IsSurrogate(value[i])&&
            (!char.IsHighSurrogate(value[i])||++i>=value.Length||!char.IsLowSurrogate(value[i])))throw Bad("unicode");
    }
    private static void Unique(JsonElement value)
    {
        if(value.ValueKind==JsonValueKind.Object)
        {var names=new HashSet<string>(StringComparer.Ordinal);foreach(var p in value.EnumerateObject()){if(!names.Add(p.Name))throw Bad("duplicate_member");Unique(p.Value);}}
        else if(value.ValueKind==JsonValueKind.Array)foreach(var e in value.EnumerateArray())Unique(e);
    }
    private static void Shape(JsonElement source,JsonElement canonical)
    {
        // True/False are different JsonValueKinds: forged canTransact:true is rejected.
        if(source.ValueKind!=canonical.ValueKind)throw Bad("json_shape");
        if(source.ValueKind==JsonValueKind.Object)
        {
            if(source.EnumerateObject().Count()!=canonical.EnumerateObject().Count())throw Bad("missing_member");
            foreach(var p in canonical.EnumerateObject())
            {if(!source.TryGetProperty(p.Name,out var value))throw Bad("missing_member");Shape(value,p.Value);}
        }
        else if(source.ValueKind==JsonValueKind.Array)
        {if(source.GetArrayLength()!=canonical.GetArrayLength())throw Bad("array_shape");for(int i=0;i<source.GetArrayLength();i++)Shape(source[i],canonical[i]);}
    }
    private static InvalidDataException Bad(string code)=>new("fixed_text_preview_"+code);
}

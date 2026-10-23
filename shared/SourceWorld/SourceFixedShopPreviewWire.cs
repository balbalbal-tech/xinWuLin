using System.Text.Json;
using System.Text.Json.Serialization;

namespace Jianxia2.Shared.SourceWorld;

// NEW, read-only GS source preview. Neither visual admission nor this protocol
// grants transaction, item creation, Lua execution or currency authority.
public sealed record SourceFixedShopPreviewIdentity(int Version,string Profile,
    SourceFixedIdentity Fixed,string CatalogSha256);
public sealed record SourceFixedShopPreviewScope(string WorldEpoch,long SelectionEpoch,ulong InstanceRaw);
public sealed record SourceFixedShopPreviewTarget(uint RuntimeUid,long Generation,string OriginIdentitySha256);
public sealed record SourceFixedShopPreviewCapability(string OriginIdentitySha256,string ScriptSha256,
    string StockSha256,int SaleArgument);
public sealed record SourceFixedShopPreviewPublicContract(SourceFixedShopPreviewIdentity Identity,
    SourceFixedShopPreviewCapability[] Capabilities);
public sealed record SourceFixedShopPreviewCapabilitiesRequest(SourceFixedShopPreviewIdentity Identity,
    SourceFixedShopPreviewScope Scope,long Sequence);
public sealed record SourceFixedShopPreviewCapabilitiesResult(SourceFixedShopPreviewIdentity Identity,
    SourceFixedShopPreviewScope Scope,long Sequence,bool Accepted,string Reason,
    SourceFixedShopPreviewCapability[] Capabilities);
public sealed record SourceFixedShopPreviewRequest(SourceFixedShopPreviewIdentity Identity,
    SourceFixedShopPreviewScope Scope,SourceFixedShopPreviewTarget Target,long Sequence,string MenuToken,int PageIndex);
public sealed record SourceFixedShopPreviewClose(SourceFixedShopPreviewIdentity Identity,
    SourceFixedShopPreviewScope Scope,SourceFixedShopPreviewTarget Target,long Sequence,string MenuToken);
// SourceLevel is the source cell, never the entity/item initialization level.
// Annotation is original table commentary, not a verified localized item name.
public sealed record SourceFixedShopPreviewOffer(int SourceSlot,int GoodsReference,string GoodsRowSha256,
    int SourceColumn1,int SourceColumn2,int SourceColumn3,int SourceColumn4,int? SourceLevel,int SourceQuantityParameter,
    bool SourceQuantityParameterWasDefaulted,string SourceAnnotation,long? FinalPrice,string? Currency);
public sealed record SourceFixedShopPreviewPage(SourceFixedShopPreviewIdentity Identity,
    SourceFixedShopPreviewScope Scope,SourceFixedShopPreviewTarget Target,long Sequence,string Status,string Reason,
    string MenuToken,int PageIndex,int TotalOffers,SourceFixedShopPreviewOffer[] Offers)
{
    public bool CanTransact=>false;
}

public static class SourceFixedShopPreviewWire
{
    public const string Profile="NEW-fixed-source-shop-preview-v1";
    public const ushort CapabilitiesRequest=2990,CapabilitiesResult=2991,OpenOrPage=2992,PageResult=2993,Close=2994;
    public const int MaximumPayloadBytes=32768,MaximumCapabilities=64,MaximumOffers=200,OffersPerPage=20;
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
        catch(JsonException error){throw new InvalidDataException("fixed_shop_preview_json",error);}
    }
    public static void ValidateIdentity(SourceFixedShopPreviewIdentity identity)
    {
        if(identity is null||identity.Version!=1||identity.Profile!=Profile||identity.Fixed is null)throw Bad("identity");
        SourceFixedWire.ValidateIdentity(identity.Fixed);Hash(identity.CatalogSha256);
    }
    public static void ValidateScope(SourceFixedShopPreviewScope scope)
    {
        if(scope is null||scope.SelectionEpoch<0||scope.InstanceRaw==0||
            !Guid.TryParseExact(scope.WorldEpoch,"N",out var id)||id==Guid.Empty)throw Bad("scope");
    }
    public static void ValidateTarget(SourceFixedShopPreviewTarget target)
    {
        if(target is null||target.RuntimeUid==0||target.Generation<1)throw Bad("target");Hash(target.OriginIdentitySha256);
    }
    public static void RequireContext(SourceFixedShopPreviewIdentity identity,SourceFixedShopPreviewScope scope,
        SourceFixedShopPreviewIdentity expectedIdentity,SourceFixedShopPreviewScope expectedScope)
    {
        ValidateIdentity(identity);ValidateScope(scope);
        if(identity!=expectedIdentity||scope!=expectedScope)throw Bad("context_mismatch");
    }
    public static void Validate<T>(T message)
    {
        switch(message)
        {
            case SourceFixedShopPreviewPublicContract p:ValidateIdentity(p.Identity);Capabilities(p.Capabilities);break;
            case SourceFixedShopPreviewCapabilitiesRequest r:Header(r.Identity,r.Scope,r.Sequence);break;
            case SourceFixedShopPreviewCapabilitiesResult r:
                Header(r.Identity,r.Scope,r.Sequence);Capabilities(r.Capabilities);Text(r.Reason,80,true);
                if(r.Accepted?(r.Reason.Length!=0):(r.Reason.Length==0||r.Capabilities.Length!=0))throw Bad("capability_status");break;
            case SourceFixedShopPreviewRequest r:
                Header(r.Identity,r.Scope,r.Sequence);ValidateTarget(r.Target);Token(r.MenuToken,true);
                if(r.PageIndex<0||r.PageIndex>=(MaximumOffers+OffersPerPage-1)/OffersPerPage||
                    (r.MenuToken.Length==0&&r.PageIndex!=0))throw Bad("requested_page");break;
            case SourceFixedShopPreviewClose r:
                Header(r.Identity,r.Scope,r.Sequence);ValidateTarget(r.Target);Token(r.MenuToken,false);break;
            case SourceFixedShopPreviewPage r:
                Header(r.Identity,r.Scope,r.Sequence);ValidateTarget(r.Target);Text(r.Reason,80,true);
                if(r.Offers is null||r.Offers.Length>OffersPerPage||r.TotalOffers is <0 or >MaximumOffers)throw Bad("offers");
                if(r.Status=="open")
                {
                    Token(r.MenuToken,false);
                    int pages=Math.Max(1,(r.TotalOffers+OffersPerPage-1)/OffersPerPage);
                    if(r.Reason.Length!=0||r.PageIndex<0||r.PageIndex>=pages||
                        r.Offers.Length!=Math.Min(OffersPerPage,r.TotalOffers-r.PageIndex*OffersPerPage))throw Bad("page_count");
                    int previous=-1;foreach(var offer in r.Offers)
                    {Offer(offer);if(offer.SourceSlot<=previous)throw Bad("slot_order");previous=offer.SourceSlot;}
                }
                else if(r.Status is "refused" or "closed")
                {
                    if(r.MenuToken!=""||r.PageIndex!=0||r.TotalOffers!=0||r.Offers.Length!=0||
                        (r.Status=="refused"?r.Reason.Length==0:r.Reason.Length!=0))throw Bad("empty_result");
                }
                else throw Bad("status");break;
            default:throw Bad("message_type");
        }
    }
    private static void Header(SourceFixedShopPreviewIdentity identity,SourceFixedShopPreviewScope scope,long sequence)
    {ValidateIdentity(identity);ValidateScope(scope);if(sequence<1)throw Bad("sequence");}
    private static void Capabilities(SourceFixedShopPreviewCapability[] rows)
    {
        if(rows is null||rows.Length>MaximumCapabilities)throw Bad("capabilities");
        var origins=new HashSet<string>(StringComparer.Ordinal);
        foreach(var row in rows)
        {
            if(row is null||row.SaleArgument is <1 or >65536)throw Bad("capability");
            Hash(row.OriginIdentitySha256);Hash(row.ScriptSha256);Hash(row.StockSha256);
            if(!origins.Add(row.OriginIdentitySha256))throw Bad("duplicate_origin");
        }
    }
    private static void Offer(SourceFixedShopPreviewOffer row)
    {
        if(row is null||row.SourceSlot is <0 or >=MaximumOffers||row.GoodsReference<1||
            row.SourceColumn1<0||row.SourceColumn2<0||row.SourceColumn3<0||row.SourceColumn4<0||row.SourceLevel is <0||
            row.SourceQuantityParameter is <1 or >1_000_000||row.FinalPrice is not null||row.Currency is not null||
            (row.SourceQuantityParameterWasDefaulted&&row.SourceQuantityParameter!=1))throw Bad("source_offer");
        Hash(row.GoodsRowSha256);Text(row.SourceAnnotation,256,true);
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
    private static InvalidDataException Bad(string code)=>new("fixed_shop_preview_"+code);
}

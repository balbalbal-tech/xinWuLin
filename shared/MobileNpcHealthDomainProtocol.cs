using System.Security.Cryptography;
using System.Text.Json;
namespace Jianxia2.Shared;

// NEW versioned server-negotiated NPC domain, not an original GS numeric identity.
// ValidateDescriptor checks framing/math/digest only. Source authority is verified
// independently by the server against its pinned full GS table and domain registry.
public sealed record MobileNpcHealthDomainV2(string DomainId,string GsSourceSha256,string GsRowSha256,
    string GsTemplateKey,uint DisplayPrototypeId,uint DisplayModelId,int GsBaseHp,int NewMultiplier,int MaxHp);
public static class MobileNpcHealthDomainContract
{
    public const string Schema="new-ordinary-gs-health-v2";
    public const string GsSourceSha256="914d9c98314152137be8bb196849efd6bae02d0ce95cbeedba2d60a2f01b8e47";
    public const string BasicAttackPolicy="new-mobile-innate-unarmed-gs1-health-v2";
    public static string Digest(MobileNpcHealthDomainV2 value)=>Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(new object[]{Schema,value.GsSourceSha256,value.GsRowSha256,value.GsTemplateKey,value.DisplayPrototypeId,value.DisplayModelId,value.GsBaseHp,value.NewMultiplier,value.MaxHp}))).ToLowerInvariant();
    public static void ValidateDescriptor(MobileNpcHealthDomainV2 value)
    {
        ArgumentNullException.ThrowIfNull(value);
        static bool Hash(string? x)=>x is {Length:64}&&x.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f');
        if(!Hash(value.DomainId)||value.GsSourceSha256!=GsSourceSha256||!Hash(value.GsRowSha256)||
            string.IsNullOrWhiteSpace(value.GsTemplateKey)||value.GsTemplateKey.Length>128||
            value.DisplayPrototypeId!=1183||value.DisplayModelId!=4058||value.GsBaseHp is <1 or >333333||
            value.NewMultiplier is <1 or >3||value.MaxHp!=checked(value.GsBaseHp*value.NewMultiplier)||value.DomainId!=Digest(value))
            throw new InvalidDataException("ordinary_gs_health_descriptor");
    }
}

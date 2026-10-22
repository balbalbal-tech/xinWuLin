using System.Security.Cryptography;
using System.Text.Json;
namespace Jianxia2.Shared;
// NEW server-only lifecycle identity. The registry, not a self-reported digest,
// establishes GS authority. Source units are accepted core frames, never seconds.
public sealed record MobileNpcLifecycleDomainV1(string DomainId,string Alias,string HealthDomainId,
 string GsSourceSha256,string GsRowSha256,int SourceRespawnFrames,int NewScaleNumerator,int NewScaleDenominator,int RespawnFrames);
public static class MobileNpcLifecycleDomainContract
{
 public const string Schema="new-ordinary-gs-lifecycle-v1";
 public const string BasicAttackPolicy="new-mobile-basic-gs-npc-lifecycle-v1";
 public static string Digest(MobileNpcLifecycleDomainV1 v)=>Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(new object[]{Schema,v.Alias,v.HealthDomainId,v.GsSourceSha256,v.GsRowSha256,v.SourceRespawnFrames,v.NewScaleNumerator,v.NewScaleDenominator,v.RespawnFrames}))).ToLowerInvariant();
 public static void ValidateDescriptor(MobileNpcLifecycleDomainV1 v)
 {
  ArgumentNullException.ThrowIfNull(v);
  static bool Hash(string? x)=>x is {Length:64}&&x.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f');
  if(!Hash(v.DomainId)||!Hash(v.HealthDomainId)||v.GsSourceSha256!=MobileNpcHealthDomainContract.GsSourceSha256||!Hash(v.GsRowSha256)||
   string.IsNullOrEmpty(v.Alias)||v.Alias.Length>64||v.Alias.Any(c=>!char.IsAsciiLetterOrDigit(c)&&c!='-'&&c!='_')||
   v.SourceRespawnFrames is <1 or >108000||v.NewScaleNumerator!=1||v.NewScaleDenominator is not(1 or 3)||
   v.SourceRespawnFrames%v.NewScaleDenominator!=0||v.RespawnFrames!=v.SourceRespawnFrames/v.NewScaleDenominator||v.RespawnFrames<1||v.DomainId!=Digest(v))
   throw new InvalidDataException("ordinary_gs_lifecycle_descriptor");
 }
 public static void RequireHealth(MobileNpcLifecycleDomainV1 v,MobileNpcHealthDomainV2? health)
 {
  ValidateDescriptor(v);
  if(health is null)throw new InvalidDataException("ordinary_gs_lifecycle_requires_health_v2");
  MobileNpcHealthDomainContract.ValidateDescriptor(health);
  if(v.HealthDomainId!=health.DomainId||v.GsSourceSha256!=health.GsSourceSha256||v.GsRowSha256!=health.GsRowSha256)throw new InvalidDataException("ordinary_gs_lifecycle_health_binding");
 }
}

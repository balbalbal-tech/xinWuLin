using System.Text.Json.Serialization;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;
internal sealed record ConfiguredWeaponReceiptV2(
 [property:JsonRequired] string OperationId,[property:JsonRequired] string RequestHash,[property:JsonRequired] string GrantPolicy,
 [property:JsonRequired] uint Character,[property:JsonRequired] int Generation,[property:JsonRequired] long AcceptedMs,
 [property:JsonRequired] long OwnerRevisionBefore,[property:JsonRequired] long OwnerRevisionAfter,
 [property:JsonRequired] long PlayerRevisionBefore,[property:JsonRequired] long PlayerRevisionAfter,[property:JsonRequired] long ActorRevision,
 [property:JsonRequired] string TemplateKey,[property:JsonRequired] string DefinitionSha256,[property:JsonRequired] int ClaimLimit,
 [property:JsonRequired] int InitialBagSlot,[property:JsonRequired] StoredTumoWeaponInstance Instance);
internal sealed record ConfiguredWeaponLedgerV2(
 [property:JsonRequired] int Version,[property:JsonRequired] long NextInstanceId,[property:JsonRequired] IReadOnlyList<ConfiguredWeaponReceiptV2> Receipts);
internal sealed partial record StoredTumoWeaponOwner
{
 [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public ConfiguredWeaponLedgerV2? ConfiguredEquipmentV2{get;init;}
}
internal sealed partial class OnlineState
{
 [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public uint? ConfiguredWeaponNextWireV2{get;set;}
}
// A server-only explicit grant approval, never deserialized from a client request.
internal sealed class ConfiguredWeaponGrantApproval
{
 internal uint Character{get;} internal int Generation{get;} internal string TemplateKey{get;} internal int ClaimLimit{get;}
 private ConfiguredWeaponGrantApproval(uint c,int g,string key,int limit){Character=c;Generation=g;TemplateKey=key;ClaimLimit=limit;}
 internal static ConfiguredWeaponGrantApproval Authorize(uint authenticatedCharacter,int generation,string key,
     IReadOnlySet<uint> serverEligibleCharacters,IReadOnlySet<string> serverAllowedTemplates,int claimLimit)
 {
  if(!serverEligibleCharacters.Contains(authenticatedCharacter)||!serverAllowedTemplates.Contains(key)||generation<1||claimLimit is<1 or>16)
   throw new InvalidOperationException("configured_grant_not_authorized");
  _=ConfiguredWeaponCatalog.Shipping.Require(key);
  return new(authenticatedCharacter,generation,key,claimLimit);
 }
}

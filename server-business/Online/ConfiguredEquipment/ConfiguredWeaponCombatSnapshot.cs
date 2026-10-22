using System.Text.Json.Serialization;
using Jianxia2.BusinessHost.ActiveSkills;
namespace Jianxia2.BusinessHost;
internal sealed record ConfiguredBladeAttackSnapshotV2(
 [property:JsonRequired] int Version,
 [property:JsonRequired] string CapabilitySha256,
 [property:JsonRequired] string AdmissionSha256,
 [property:JsonRequired] uint Character,
 [property:JsonRequired] int Generation,
 [property:JsonRequired] string TemplateKey,
 [property:JsonRequired] string DefinitionSha256,
 [property:JsonRequired] string SourceSha256,
 [property:JsonRequired] string RowSha256,
 [property:JsonRequired] string GrantOperationId,
 [property:JsonRequired] long PlayerRevision,
 [property:JsonRequired] long ActorRevision,
 [property:JsonRequired] int CatalogVersion,
 [property:JsonRequired] BladePhysicalAttackSnapshot Source);
internal sealed partial record StoredMobileTumoCast
{
 [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public ConfiguredBladeAttackSnapshotV2? ConfiguredAttack{get;init;}
}
internal sealed partial record StoredTumoWeaponOwner
{
 [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? ConfiguredCombatSha256{get;init;}
}
// Server-only decision. Neither the client nor JSON deserializer can construct it.
internal sealed class ConfiguredWeaponCombatApproval
{
 internal uint Character{get;} internal int Generation{get;} internal string AdmissionSha256{get;} internal string TemplateKey{get;}
 internal string SourceSha256{get;}
 internal string CapabilitySha256=>Jianxia2.Shared.ConfiguredWeaponCombatContract.Sha256;
 private ConfiguredWeaponCombatApproval(uint id,int generation,string hash,string key,string source){Character=id;Generation=generation;AdmissionSha256=hash;TemplateKey=key;SourceSha256=source;}
 internal static ConfiguredWeaponCombatApproval Authorize(uint id,int generation,string account,
  IReadOnlySet<string> eligibleAccounts,IReadOnlySet<uint> eligibleCharacters,string admissionSha256,string key,IReadOnlySet<string> eligibleTemplates,string sourceSha256=MobileWeaponSourceTemplates.SourceSha256,IReadOnlySet<string>? eligibleSources=null)
 {
  if(!(eligibleSources??new HashSet<string>{MobileWeaponSourceTemplates.SourceSha256}).Contains(sourceSha256)||!eligibleTemplates.Contains(key)||generation<1||!eligibleAccounts.Contains(account)||!eligibleCharacters.Contains(id)||!Jianxia2.Shared.MobileRootWeaponSupplyContract.Hash(admissionSha256))throw new InvalidOperationException("configured_combat_not_authorized");
  return new(id,generation,admissionSha256,key,sourceSha256);
 }
}

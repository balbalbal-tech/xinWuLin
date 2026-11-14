using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31ManualLevel.Persistence;
using XinWuLin.NewQuest1201;
namespace Jianxia2.BusinessHost.ConfiguredWorld;

// Trusted server composition only. Uses the complete existing WorldSave, including its
// per-root credential and process lease; selection is not network authorization.
internal sealed class NewKillExperienceCharacterWorldRootFactory:INewCharacterRootFactory
{
 readonly NewConfiguredWorldCatalog catalog;readonly uint start;readonly string policyFile,registryFile,population,npc;
 readonly NewDefaultGenericQuestStartup startup;readonly NewConfiguredOrdinaryProximityPolicy? proximity;
 public string Identity{get;}
 public OrdinaryGenericFreshCreationPolicy CreatePolicy(string name,int career)=>OrdinaryGenericFreshCreationPolicy.CreateNamedCareersV2(name,career);
 internal NewKillExperienceCharacterWorldRootFactory(NewConfiguredWorldCatalog catalog,uint start,string policyFile,string registryFile,string populationIdentity,string npcIdentity,NewDefaultGenericQuestStartup startup,NewConfiguredOrdinaryProximityPolicy? proximity=null)
 {
  if(!Path.IsPathFullyQualified(policyFile)||!Path.IsPathFullyQualified(registryFile))throw new InvalidDataException("character_factory_absolute_inputs");
  _=catalog.RequirePlayable(start);this.catalog=catalog;this.start=start;this.policyFile=policyFile;this.registryFile=registryFile;population=populationIdentity;npc=npcIdentity;this.startup=startup;this.proximity=proximity;
  if(startup.GuideBinding is null||!startup.GuideBinding.QuestIds.SequenceEqual(new uint[]{1206,1209})||!startup.Binding.Deployment.QuestIds.SequenceEqual(new uint[]{1204,1205,1206,1207,1208,1209}))throw new InvalidDataException("character_factory_reviewed_six_fresh_only");
  var policy=PinnedPolicy.Load(File.ReadAllBytes(policyFile));
  if(!StringComparer.Ordinal.Equals(OrdinaryGenericFreshCreationPolicy.CareersV2PolicyId,NewOrdinaryCharacterDirectoryContract.CareersV2CreationPolicyId))throw new InvalidDataException("character_factory_creation_policy_pin");
  var bytes=JsonSerializer.SerializeToUtf8Bytes(new{creationPolicy=NewOrdinaryCharacterDirectoryContract.CareersV2CreationPolicyId,version=3,killExperienceProfile=FreshCombatQuestStore.KillExperienceProfile,killExperienceManifest=FreshCombatQuestStore.KillExperienceManifest,guidePolicy=NewGuide1206Policy.Version,mode=NewOrdinaryCharacterDirectory.Profile,start,catalog=catalog.IdentitySha256,policy=policy.Sha256,registry=NewConfiguredJsonInput.SemanticIdentity(File.ReadAllBytes(registryFile),32),population,npc,quests=startup.Identity,trainingEquipment=NewTrainingEquipmentProtocol.Mode,trainingPolicy=NewTrainingEquipmentProtocol.PolicySha256,damagePolicy=NewTrainingEquipmentProtocol.DamagePolicySha256});
  Identity=Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
 }
 public NewCharacterRootDescriptor Create(string directory,OrdinaryGenericFreshCreationPolicy creation)
 {
  RequireNamed(creation);if(Directory.Exists(directory)||File.Exists(directory))throw new InvalidDataException("character_factory_fresh_only");
  using var save=World(directory,creation);var state=save.Aggregate.Read();
  if(!save.Aggregate.IsKillExperienceProfile||state.KillExperience is not {Receipts.IsEmpty:true}||state.DerivedLevel!=1||state.TotalExperience!=0||state.PlayerLife?.Hp!=100||state.PlayerLife.LifeSequence!=1||state.Inventory.Count!=0||state.GenericRoot is not null||state.Equipment is not{ClaimReceipt:null,WeaponItemKey:null,Revision:0}||!state.Equipment.Operations.IsEmpty)throw new InvalidDataException("character_factory_fresh_genesis");
  return Describe(save,creation);
 }
 public NewCharacterRootDescriptor Inspect(string directory,OrdinaryGenericFreshCreationPolicy creation)
 {RequireExisting(directory,creation);using var save=World(directory,creation);return Describe(save,creation);}
 public INewCharacterRootSession Open(string directory,OrdinaryGenericFreshCreationPolicy creation)
 {
  RequireExisting(directory,creation);var save=World(directory,creation);
  try{return new Session(save,Describe(save,creation));}catch{save.Dispose();throw;}
 }
 NewConfiguredManualLevelWorldSave World(string directory,OrdinaryGenericFreshCreationPolicy creation)=>new(directory,catalog,start,policyFile,registryFile,population,npc,startup,creation,proximity,killExperience:true);
 static void RequireNamed(OrdinaryGenericFreshCreationPolicy creation){if(!creation.Named||creation.CreationPolicyId!=NewOrdinaryCharacterDirectoryContract.CareersV2CreationPolicyId)throw new InvalidDataException("character_factory_named_only");}
 static void RequireExisting(string directory,OrdinaryGenericFreshCreationPolicy creation){RequireNamed(creation);if(!Directory.Exists(directory)||!File.Exists(Path.Combine(directory,NewConfiguredManualLevelWorldSave.Marker)))throw new InvalidDataException("character_factory_complete_existing_only");}
 static NewCharacterRootDescriptor Describe(NewConfiguredManualLevelWorldSave save,OrdinaryGenericFreshCreationPolicy creation)
 {
  var state=save.Aggregate.Read();if(!save.Aggregate.IsKillExperienceProfile||save.Aggregate.StorageSchemaVersion!=24||state.KillExperience is null||state.Name!=creation.Name||state.Quest.Genesis.Name!=creation.Name||state.Quest.Genesis.CareerEnum!=creation.Career)throw new InvalidDataException("character_factory_actual_genesis_identity");
  return new(state.CharacterId,state.Name,state.Quest.Genesis.CareerEnum);
 }
 internal sealed class Session(NewConfiguredManualLevelWorldSave save,NewCharacterRootDescriptor descriptor):INewCharacterRootSession
 {
  // Internal composition may pass this actual save to the existing Host in a later RPC slice.
  bool closed;
  public NewConfiguredManualLevelWorldSave WorldSave=>!closed?save:throw new ObjectDisposedException(nameof(Session));
  public NewCharacterRootDescriptor Descriptor=>descriptor;
  public void Dispose(){if(closed)return;save.Dispose();closed=true;}
 }
}

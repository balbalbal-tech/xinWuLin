using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31ManualLevel.Persistence;
using XinWuLin.NewQuest1201;
namespace Jianxia2.BusinessHost.ConfiguredWorld;

// Explicit schema22 factory using the real ordinary WorldSave/session interface.
// New factory Identity enforces a new directory namespace; old14/18 are not migrated.
// No default factory replacement or CLI registration. Root token authorization is disabled.
internal sealed class NewDefault1267CharacterWorldRootFactory:INewCharacterRootFactory
{
 readonly NewConfiguredWorldCatalog catalog;readonly uint start;readonly string policyFile,registryFile,population,npc;
 readonly NewDefault1267WorldSelection selection;readonly NewDefaultGenericQuestStartup startup;readonly NewConfiguredOrdinaryProximityPolicy? proximity;
 public string Identity{get;}
 public OrdinaryGenericFreshCreationPolicy CreatePolicy(string name,int career)=>OrdinaryGenericFreshCreationPolicy.CreateNamedCareersV2(name,career);
 internal NewDefault1267CharacterWorldRootFactory(NewConfiguredWorldCatalog catalog,uint start,string policyFile,string registryFile,string populationIdentity,string npcIdentity,NewDefaultGenericQuestStartup startup,NewDefault1267WorldSelection selection,NewConfiguredOrdinaryProximityPolicy? proximity=null)
 {
  if(!Path.IsPathFullyQualified(policyFile)||!Path.IsPathFullyQualified(registryFile))throw new InvalidDataException("character_factory_absolute_inputs");
  _=catalog.RequirePlayable(start);this.catalog=catalog;this.start=start;this.policyFile=policyFile;this.registryFile=registryFile;population=populationIdentity;npc=npcIdentity;this.startup=startup;this.proximity=proximity;ArgumentNullException.ThrowIfNull(selection);selection.Require(startup);this.selection=selection;
  if(startup.GuideBinding is null||!startup.GuideBinding.QuestIds.SequenceEqual(new uint[]{1206,1209})||!startup.Binding.Deployment.QuestIds.SequenceEqual(new uint[]{1204,1205,1206,1207,1208,1209}))throw new InvalidDataException("character_factory_reviewed_six_fresh_only");
  var policy=PinnedPolicy.Load(File.ReadAllBytes(policyFile));
  if(!StringComparer.Ordinal.Equals(OrdinaryGenericFreshCreationPolicy.CareersV2PolicyId,NewOrdinaryCharacterDirectoryContract.CareersV2CreationPolicyId))throw new InvalidDataException("character_factory_creation_policy_pin");
  var bytes=JsonSerializer.SerializeToUtf8Bytes(new{Schema=FreshCombatQuestStore.Default1267Schema,Profile=FreshCombatQuestStore.Default1267Profile,Manifest=FreshCombatQuestStore.Default1267Manifest,Default1267Selection=selection.Identity,FreshNamespace="NEW-default1267-directory-v1",creationPolicy=NewOrdinaryCharacterDirectoryContract.CareersV2CreationPolicyId,version=2,guidePolicy=NewGuide1206Policy.Version,mode=NewOrdinaryCharacterDirectory.Profile,start,catalog=catalog.IdentitySha256,policy=policy.Sha256,registry=NewConfiguredJsonInput.SemanticIdentity(File.ReadAllBytes(registryFile),32),population,npc,quests=startup.Identity,trainingEquipment=NewTrainingEquipmentProtocol.Mode,trainingPolicy=NewTrainingEquipmentProtocol.PolicySha256,damagePolicy=NewTrainingEquipmentProtocol.DamagePolicySha256});
  Identity=Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
 }
 public NewCharacterRootDescriptor Create(string directory,OrdinaryGenericFreshCreationPolicy creation)
 {
  RequireNamed(creation);if(Directory.Exists(directory)||File.Exists(directory))throw new InvalidDataException("character_factory_fresh_only");
  using var save=World(directory,creation);var state=save.Aggregate.Read();
  if(!save.Aggregate.IsDefault1267Profile||state.ReviewedGuides1267 is not{Version:1,Revision:0}||!state.ReviewedGuides1267.Transactions.IsEmpty||state.MultiEquipment is not null||state.DerivedLevel!=1||state.TotalExperience!=0||state.PlayerLife?.Hp!=100||state.PlayerLife.LifeSequence!=1||state.Inventory.Count!=0||state.GenericRoot is not null||state.Equipment is not{ClaimReceipt:null,WeaponItemKey:null,Revision:0}||!state.Equipment.Operations.IsEmpty)throw new InvalidDataException("character_factory_fresh_genesis");
  return Describe(save,creation);
 }
 public NewCharacterRootDescriptor Inspect(string directory,OrdinaryGenericFreshCreationPolicy creation)
 {RequireExisting(directory,creation);using var save=World(directory,creation);return Describe(save,creation);}
 public INewCharacterRootSession Open(string directory,OrdinaryGenericFreshCreationPolicy creation)
 {
  RequireExisting(directory,creation);var save=World(directory,creation);
  try{return new Session(save,Describe(save,creation));}catch{save.Dispose();throw;}
 }
 NewConfiguredManualLevelWorldSave World(string directory,OrdinaryGenericFreshCreationPolicy creation)=>new(directory,catalog,start,policyFile,registryFile,population,npc,startup,creation,proximity,default1267:selection);
 static void RequireNamed(OrdinaryGenericFreshCreationPolicy creation){if(!creation.Named||creation.CreationPolicyId!=NewOrdinaryCharacterDirectoryContract.CareersV2CreationPolicyId)throw new InvalidDataException("character_factory_named_only");}
 static void RequireExisting(string directory,OrdinaryGenericFreshCreationPolicy creation){RequireNamed(creation);if(!Directory.Exists(directory)||!File.Exists(Path.Combine(directory,NewConfiguredManualLevelWorldSave.Marker)))throw new InvalidDataException("character_factory_complete_existing_only");}
 static NewCharacterRootDescriptor Describe(NewConfiguredManualLevelWorldSave save,OrdinaryGenericFreshCreationPolicy creation)
 {
  var state=save.Aggregate.Read();if(!save.Aggregate.IsDefault1267Profile||save.Default1267Selection is null||!save.Default1267Selection.Matches(save)||state.Name!=creation.Name||state.Quest.Genesis.Name!=creation.Name||state.Quest.Genesis.CareerEnum!=creation.Career)throw new InvalidDataException("character_factory_actual_genesis_identity");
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

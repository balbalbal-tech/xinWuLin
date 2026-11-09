using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Shared.ConfiguredWorld;
using Jianxia2.BusinessHost.SourceItems;
using XinWuLin.All31ManualLevel.Persistence;
using XinWuLin.NewQuest1201;
namespace Jianxia2.BusinessHost.ConfiguredWorld;

// Explicit opt-in composition for a NEW independent character directory. Never the
// default factory; no schema14 root, credential or selection handle is imported.
internal sealed class NewRebindCharacterWorldRootFactory:INewCharacterRootFactory
{
 readonly NewConfiguredWorldCatalog catalog;readonly uint start;readonly string policyFile,registryFile,population,npc;
 readonly XinWuLin.GenericNewQuest.Deployment reviewed;
 readonly NewDefaultGenericQuestStartup startup;readonly NewConfiguredOrdinaryProximityPolicy? proximity;
 public string Identity{get;}
 internal bool MatchesTaskRuntime(NewConfiguredWorldCatalog candidate,NewConfiguredPopulationCatalog population,NewGuide1267SourceBinding source)=>catalog.IdentitySha256==candidate.IdentitySha256&&this.population==population.IdentitySha256&&reviewed.Sha256==source.Deployment.Sha256;
 public OrdinaryGenericFreshCreationPolicy CreatePolicy(string name,int career)=>OrdinaryGenericFreshCreationPolicy.CreateNamedCareersV2(name,career);
 internal NewRebindCharacterWorldRootFactory(NewConfiguredWorldCatalog catalog,uint start,string policyFile,string registryFile,string populationIdentity,string npcIdentity,NewDefaultGenericQuestStartup startup,string reviewedFile,NewConfiguredOrdinaryProximityPolicy? proximity=null)
 {
  if(!Path.IsPathFullyQualified(policyFile)||!Path.IsPathFullyQualified(registryFile))throw new InvalidDataException("rebind_factory_absolute_inputs");
  _=catalog.RequirePlayable(start);this.catalog=catalog;this.start=start;this.policyFile=policyFile;this.registryFile=registryFile;population=populationIdentity;npc=npcIdentity;this.startup=startup;this.proximity=proximity;
  if(startup.GuideBinding is null||!startup.GuideBinding.QuestIds.SequenceEqual(new uint[]{1206,1209})||!startup.Binding.Deployment.QuestIds.SequenceEqual(new uint[]{1204,1205,1206,1207,1208,1209}))throw new InvalidDataException("rebind_factory_reviewed_domain");
  if(!Path.IsPathFullyQualified(reviewedFile))throw new InvalidDataException("rebind_factory_review_absolute");
  var bytes=File.ReadAllBytes(reviewedFile);if(bytes.Length>1024*1024)throw new InvalidDataException("rebind_factory_review_budget");
  var reviewedSha=XinWuLin.GenericNewQuest.Policy.HashText(System.Text.Encoding.UTF8.GetString(bytes));
  if(reviewedSha!=FreshCombatQuestStore.CombinedGuideDeploymentSha256)throw new InvalidDataException("rebind_factory_review_pin");
  reviewed=XinWuLin.GenericNewQuest.Deployment.Load(bytes,reviewedSha,XinWuLin.GenericNewQuest.ReviewedGuide1267Admission.RegistryIdentity);
  XinWuLin.GenericNewQuest.ReviewedGuide1267Admission.Require(reviewed);
  if(reviewed.Sha256!=FreshCombatQuestStore.CombinedGuideDeploymentSha256)throw new InvalidDataException("rebind_factory_review_pin");
  var policy=PinnedPolicy.Load(File.ReadAllBytes(policyFile));
  Identity=Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(new{Version=1,Mode="NEW-rebind-character-directory-factory-v1",Session=RebindExecutionSessionIdentity.IdentitySha256,Schema=18,Profile=FreshCombatQuestStore.CombinedGuideRebindProfile,Manifest=FreshCombatQuestStore.CombinedGuideRebindManifestSha256,Reviewed=reviewed.Sha256,Creation=OrdinaryGenericFreshCreationPolicy.CareersV2PolicyId,Careers=new[]{1,2,3},Start=start,Catalog=catalog.IdentitySha256,Policy=policy.Sha256,Registry=NewConfiguredJsonInput.SemanticIdentity(File.ReadAllBytes(registryFile),32),Population=population,Npc=npc,Quests=startup.Identity}))).ToLowerInvariant();
 }
 public NewCharacterRootDescriptor Create(string directory,OrdinaryGenericFreshCreationPolicy creation)
 {
  RequireCreation(creation);if(Directory.Exists(directory)||File.Exists(directory))throw new InvalidDataException("rebind_factory_fresh_only");
  using var save=World(directory,creation);var state=save.Aggregate.Read();
  if(state.DerivedLevel!=1||state.TotalExperience!=0||state.PlayerLife?.Hp!=100||state.PlayerLife.LifeSequence!=1||state.Inventory.Count!=0||state.GenericRoot is not null||state.Equipment is not null||state.MultiEquipment is not{Version:1,Revision:0,Claim:null,Instance:null} p||!p.Instances.IsEmpty||!p.Locations.IsEmpty||state.ReviewedGuides1267 is not{Revision:0} reviewedRoot||!reviewedRoot.Transactions.IsEmpty||reviewedRoot.Version!=2||reviewedRoot.OwnerBindings is null||!reviewedRoot.OwnerBindings.Value.IsEmpty)throw new InvalidDataException("rebind_factory_empty_genesis");
  return Describe(save,creation);
 }
 public NewCharacterRootDescriptor Inspect(string directory,OrdinaryGenericFreshCreationPolicy creation)
 {RequireExisting(directory,creation);using var save=World(directory,creation);return Describe(save,creation);}
 public INewCharacterRootSession Open(string directory,OrdinaryGenericFreshCreationPolicy creation)
 {RequireExisting(directory,creation);var save=World(directory,creation);try{return new Session(save,Describe(save,creation));}catch{save.Dispose();throw;}}
 NewConfiguredManualLevelWorldSave World(string directory,OrdinaryGenericFreshCreationPolicy creation)=>new(directory,catalog,start,policyFile,registryFile,population,npc,startup,creation,proximity,combinedReviewed:reviewed,combinedRebind:true);
 static void RequireCreation(OrdinaryGenericFreshCreationPolicy creation){if(!creation.Named||creation.CreationPolicyId!=OrdinaryGenericFreshCreationPolicy.CareersV2PolicyId||creation.Career is not(1 or 2 or 3))throw new InvalidDataException("rebind_factory_named_domain");}
 static void RequireExisting(string directory,OrdinaryGenericFreshCreationPolicy creation){RequireCreation(creation);if(!Directory.Exists(directory)||!File.Exists(Path.Combine(directory,NewConfiguredManualLevelWorldSave.Marker)))throw new InvalidDataException("rebind_factory_complete_existing_only");}
 static NewCharacterRootDescriptor Describe(NewConfiguredManualLevelWorldSave save,OrdinaryGenericFreshCreationPolicy creation)
 {var state=save.Aggregate.Read();if(!save.Aggregate.IsCombinedGuideRebindProfile||state.Name!=creation.Name||state.Quest.Genesis.Name!=creation.Name||state.Quest.Genesis.CareerEnum!=creation.Career)throw new InvalidDataException("rebind_factory_actual_identity");return new(state.CharacterId,state.Name,state.Quest.Genesis.CareerEnum);}
 sealed class Session(NewConfiguredManualLevelWorldSave save,NewCharacterRootDescriptor descriptor):INewCharacterRootSession
 {bool closed;public NewConfiguredManualLevelWorldSave WorldSave=>!closed?save:throw new ObjectDisposedException(nameof(Session));public NewCharacterRootDescriptor Descriptor=>descriptor;public void Dispose(){if(closed)return;save.Dispose();closed=true;}}
}

using System.Security.Cryptography;
using System.Text;
using Jianxia2.BusinessHost.ConfiguredWorld;
using Jianxia2.BusinessHost.SourceItems;
using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31ManualLevel.Persistence;
using XinWuLin.All31SourceMonsters;
using XinWuLin.NewQuest1201.Persistence;
using XinWuLin.NewQuest1201;
using G=XinWuLin.GenericNewQuest;
internal static class ProfileBoundaryChecks
{
 internal static void Run(string repo,string baseline,string fresh,string maps)
 {
  if(Directory.Exists(fresh))throw new IOException("fresh_boundary_fixture");Directory.CreateDirectory(fresh);
  int checks=0;void Check(bool ok,string name){if(!ok)throw new Exception(name);Console.WriteLine($"PASS {++checks} {name}");}
  void Reject(Action action,string name){try{action();}catch(Exception e)when(e is InvalidDataException or IOException or InvalidOperationException){Check(true,name);return;}throw new Exception("accepted_"+name);}
  string config=Path.Combine(baseline,"config/new-configured-world");
  var startup=NewDefaultGenericQuestStartup.LoadGuides1206And1209(config,Path.Combine(config,"npc-readonly-source.v1.json.gz"));
  var normal=startup.Binding.Deployment;
  var catalog=NewConfiguredWorldCatalog.Load(Path.Combine(baseline,"config/configured-world/maps.NEW168-170.v1.json"),maps,NewConfiguredWorldNavigationUse.IsolatedMap168And170PointRoadTest,true);
  var population=NewConfiguredPopulationCatalog.Load(Path.Combine(config,"population.packed.v1.json"),true);
  string policyFile=Path.Combine(config,"quest1201-new-policy.v1.json"),registryFile=Path.Combine(config,"all31-monster-registry.v1.json"),reviewFile=Path.Combine(repo,"config/reviewed-task-candidates/guide1267-1269-admission.v1.json");
  var policy=PinnedPolicy.Load(File.ReadAllBytes(policyFile));var registry=All31Registry.LoadFile(registryFile);
  byte[] raw=File.ReadAllBytes(reviewFile);var reviewed=G.Deployment.Load(raw,G.Policy.HashText(Encoding.UTF8.GetString(raw)),G.ReviewedGuide1267Admission.RegistryIdentity);
  var factory=new NewCombinedCharacterWorldRootFactory(catalog,25,policyFile,registryFile,population.IdentitySha256,startup.NpcSource.IdentitySha256,startup,reviewFile);
  var creation=OrdinaryGenericFreshCreationPolicy.CreateNamedCareersV2("边界角色",3);
  string root18=Path.Combine(fresh,"schema18");byte[] original;
  using(var store=FreshCombatQuestStore.CreateCombinedGuideRebinding(root18,policy,NewConfiguredQuest1201Save.Stored(catalog.Entry(25)),registry,normal,reviewed,creation))
  {
   var state=store.Read();original=store.ReadCommittedBytes();
   Check(store.StorageSchemaVersion==18&&store.IsCombinedGuideRebindProfile&&!store.IsCombinedGuideEquipmentProfile&&!store.IsMultiPartEquipmentProfile&&!store.IsGsFreshBootstrapProfile,"actual18_is_not16_15_or17");
   Check(FreshCombatQuestStore.CombinedGuideRebindManifestSha256!=FreshCombatQuestStore.CombinedGuideEquipmentManifestSha256,"distinct_manifest");
   var owner=store.BindAuthenticatedOwner(state.CharacterId);
   Reject(()=>store.ClaimCombinedTrainingWeapon(owner,state,Guid.NewGuid().ToString("N")),"valid_owner_does_not_grant16_claim_on18");
   Reject(()=>store.ClaimMultiPartTrainingWeapon(owner,state,Guid.NewGuid().ToString("N")),"valid_owner_does_not_grant15_claim_on18");
   Reject(()=>store.EquipCombinedTrainingWeapon(owner,state,Guid.NewGuid().ToString("N"),new string('a',64),1),"18_rejects16_equip");
   Reject(()=>store.UnequipCombinedTrainingWeapon(owner,state,Guid.NewGuid().ToString("N"),new string('a',64),1),"18_rejects16_unequip");
   Check(store.ReadCommittedBytes().SequenceEqual(original)&&store.Read().StoreRevision==0,"all_rejected_equipment_operations_leave18_root_unchanged");
  }
  Dictionary<string,string> Files()=>Directory.GetFiles(root18,"*",SearchOption.AllDirectories).ToDictionary(p=>Path.GetRelativePath(root18,p),p=>Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(p))));
  var before=Files();
  Reject(()=>{using var old=FreshCombatQuestStore.OpenCombinedGuideEquipment(root18,policy,registry,normal,reviewed,creation);},"actual16_store_open_rejects18");
  // There is intentionally no schema18 WorldSave/selection factory. Old16 must
  // reject an actual18 root rather than manufacturing wrapper/authentication files.
  Reject(()=>factory.Create(root18,creation),"old16_factory_cannot_overwrite18");
  Reject(()=>factory.Inspect(root18,creation),"old16_factory_cannot_inspect18_as_selected_world");
  Reject(()=>{using var wrong=factory.Open(root18,creation);},"old16_factory_cannot_open18_as_gameplay");
  Check(!File.Exists(Path.Combine(root18,NewConfiguredManualLevelWorldSave.Marker))&&!File.Exists(Path.Combine(root18,NewConfiguredManualLevelWorldSave.TokenFile)),"no16_wrapper_or_credentials_manufactured");
  var after=Files();Check(before.Count==after.Count&&before.All(p=>after.TryGetValue(p.Key,out var hash)&&hash==p.Value),"all18_files_unchanged_after_cross_profile_attempts");
  using(var cold=FreshCombatQuestStore.OpenCombinedGuideRebinding(root18,policy,registry,normal,reviewed,creation))Check(cold.ReadCommittedBytes().SequenceEqual(original),"real18_cold_open_unchanged");
  string root16=Path.Combine(fresh,"schema16");var descriptor=factory.Create(root16,creation);
  using(var game=factory.Open(root16,creation))Check(game.WorldSave.Aggregate.IsCombinedGuideEquipmentProfile&&game.Descriptor==descriptor,"actual16_factory_still_works");
  Reject(()=>{using var wrong=FreshCombatQuestStore.OpenCombinedGuideRebinding(Path.Combine(root16,"aggregate"),policy,registry,normal,reviewed,creation);},"18_store_open_rejects16");
  using(var game=factory.Open(root16,creation))Check(game.WorldSave.Aggregate.Read().MultiEquipment is{Instance:null,Revision:0},"failed18_open_preserves16_empty_equipment");
  Console.WriteLine($"EQUIPMENT_REBIND_PROFILE_BOUNDARY {checks} PASS; actual roots, no18 gameplay factory or equipment grant");
 }
}

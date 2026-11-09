using Jianxia2.BusinessHost.ConfiguredWorld;
using Jianxia2.BusinessHost.SourceItems;
using XinWuLin.NewQuest1201;
using XinWuLin.NewQuest1201.Persistence;
using XinWuLin.All31ManualLevel.Persistence;
using XinWuLin.All31SourceMonsters;
using XinWuLin.All31Combat;
if(args.Length!=3)throw new ArgumentException("repository component-repository fresh-directory");
string config=Path.Combine(args[0],"config/new-configured-world"),path=Path.GetFullPath(args[2]);
if(Directory.Exists(path))throw new InvalidDataException("fresh_test_directory_required");
var policy=PinnedPolicy.Load(File.ReadAllBytes(Path.Combine(config,"quest1201-new-policy.v1.json")));
var registry=All31Registry.LoadFile(Path.Combine(config,"all31-monster-registry.v1.json"));
var startup=NewDefaultGenericQuestStartup.LoadGuides1206And1209(config,Path.Combine(config,"npc-readonly-source.v1.json.gz"));var deployment=startup.GuideBinding!.Deployment;
var creation=OrdinaryGenericFreshCreationPolicy.CreateNamed("训练测试",1);var initial=new QuestWorldPosition(25,1,1,74.416,0,79.4823);
var table=File.ReadAllBytes(Path.Combine(args[1],"server-business/Online/CombatTestItems/Resources/original/settings/item/weapon.txt"));
var positions=OriginalEquipmentPositions.Read(File.ReadAllBytes(Path.Combine(args[1],"server-business/ModernLua/data/player-events/equip-shop/script__equip_shop__equip_shop.lua")));
int checks=0;void Check(bool ok,string name){if(!ok)throw new Exception(name);checks++;}
void Reject(Action a,string name){try{a();}catch(Exception e)when(e is InvalidDataException or QuestStoreConflictException or QuestStoreFaultedException or IOException or ObjectDisposedException){checks++;return;}throw new Exception(name);}
TrainingEquipmentStoreFence captured;string identity,hash;byte[] persisted;
using(var store=FreshCombatQuestStore.CreateTrainingEquipmentGeneric(path,policy,initial,registry,deployment,creation))
{
 Reject(()=>TrainingEquipmentStoreFence.Capture(store,table,positions),"unclaimed_not_owned");
 var before=store.Read();var retired=store.BindAuthenticatedOwner(before.CharacterId);var owner=store.BindAuthenticatedOwner(before.CharacterId);var position=before.Position with{MapEpoch=before.Position.MapEpoch+1,Revision=before.Position.Revision+1};
 var context=new TrustedCombatContext(before.CharacterId,before.ConnectionGeneration+1,position,true);
 var geometry=new Geometry();using var journal=store.PrepareMapEntry(owner,before,()=>context,geometry);var map=CombatMapRegistry.ForMap(registry,(uint)position.MapId);
 using var core=WorldCombatCore.CreateFresh(map,map.Monsters.Values.Select(x=>new RuntimeMonsterObservation(x,1,true)).ToArray(),position.MapEpoch,before.CharacterId,journal,geometry);
 var claimed=store.ClaimTrainingWeapon(owner,store.Read(),Guid.NewGuid().ToString("N"));
 byte[] beforeRead=store.ReadCommittedBytes();captured=TrainingEquipmentStoreFence.Capture(store,table,positions);captured.RequireCurrent(store);
 identity=captured.Binding.Instance.InstanceId;
 Check(captured.StoreRevision==claimed.StoreRevision&&!captured.Equipped&&identity==claimed.Equipment!.Instance!.InstanceId,"actual_owned_snapshot_binding");
 Check(store.ReadCommittedBytes().SequenceEqual(beforeRead),"capture_does_not_write");
 Reject(()=>TrainingEquipmentCandidateAnchor.CaptureEquipped(store,table,positions,64),"unworn_source_has_no_inferred_bag_cell");
 Reject(()=>TrainingEquipmentBoundCommand.Equip(store,retired,captured,Guid.NewGuid().ToString("N")),"bound_command_rejects_retired_actual_lease");
 Check(store.ReadCommittedBytes().SequenceEqual(beforeRead),"retired_lease_rejection_no_write");
 string equipOperation=Guid.NewGuid().ToString("N");
 var equipped=TrainingEquipmentBoundCommand.Equip(store,owner,captured,equipOperation);
 Reject(()=>captured.RequireCurrent(store),"old_fence_rejected_after_real_commit");
 Reject(()=>store.UnequipTrainingWeapon(owner,claimed,Guid.NewGuid().ToString("N")),"real_store_rejects_old_expected_snapshot");
 var fresh=TrainingEquipmentStoreFence.Capture(store,table,positions);fresh.RequireCurrent(store);
 var anchor=TrainingEquipmentCandidateAnchor.CaptureEquipped(store,table,positions,64);
 byte[] beforePreview=store.ReadCommittedBytes();
 var preview=anchor.PreviewUnequip(store,Guid.NewGuid().ToString("N"),63);var staged=anchor.ValidatePreview(store,preview);
 Check(anchor.Initial.Owner==equipped.CharacterId&&anchor.Initial.Revision==equipped.StoreRevision&&anchor.StoreAggregateSha256==equipped.AggregateSha256,"candidate_bound_to_real_store_owner_revision_root");
 Check(anchor.Initial.Locations[identity]==new EquipmentPlanWorn(2)&&staged.Locations[identity]==new EquipmentPlanBag(63)&&ReferenceEquals(staged.Instances,anchor.Initial.Instances),"actual_identity_through_candidate_receipt_without_loss");
 Check(store.ReadCommittedBytes().SequenceEqual(beforePreview)&&store.Read().Equipment!.Equipped,"preview_does_not_write_or_unequip_actual_store");
 Reject(()=>anchor.ValidatePreview(store,preview with{BeforeSha256=new string('0',64)}),"preview_root_forgery");
 Reject(()=>anchor.PreviewUnequip(store,Guid.NewGuid().ToString("N"),64),"staging_bounds");
 Check(fresh.Equipped&&fresh.StoreRevision==equipped.StoreRevision&&fresh.Binding.Instance.InstanceId==identity,"new_fence_retains_instance_after_equip");
 Check(fresh.InventorySha256==captured.InventorySha256&&fresh.AggregateSha256!=captured.AggregateSha256,"ownership_constant_aggregate_advances");
 Reject(()=>TrainingEquipmentBoundCommand.Unequip(store,owner,captured,Guid.NewGuid().ToString("N")),"bound_command_rejects_old_fence");
 byte[] beforeRejected=store.ReadCommittedBytes();
 Reject(()=>TrainingEquipmentBoundCommand.Unequip(store,owner,fresh,equipOperation),"bound_command_rejects_persisted_operation_replay");
 Check(store.ReadCommittedBytes().SequenceEqual(beforeRejected),"replay_rejection_no_write");
 var unequipped=TrainingEquipmentBoundCommand.Unequip(store,owner,fresh,Guid.NewGuid().ToString("N"));
 Check(!unequipped.Equipment!.Equipped&&unequipped.InventorySha256==claimed.InventorySha256&&unequipped.Equipment.Instance!.InstanceId==identity,"actual_bound_unequip_conserves_owned_instance");
 Reject(()=>anchor.ValidatePreview(store,preview),"committed_store_change_invalidates_preview");
 var finalFence=TrainingEquipmentStoreFence.Capture(store,table,positions);
 _=TrainingEquipmentBoundCommand.Equip(store,owner,finalFence,Guid.NewGuid().ToString("N"));
 captured=TrainingEquipmentStoreFence.Capture(store,table,positions);hash=captured.AggregateSha256;persisted=store.ReadCommittedBytes();
}
using(var reopened=FreshCombatQuestStore.OpenTrainingEquipmentGeneric(path,policy,registry,deployment,creation))
{
 Reject(()=>captured.RequireCurrent(reopened),"fence_cannot_cross_store_open");
 var fresh=TrainingEquipmentStoreFence.Capture(reopened,table,positions);fresh.RequireCurrent(reopened);
 Check(fresh.Equipped&&fresh.Binding.Instance.InstanceId==identity&&fresh.AggregateSha256==hash,"real_reopen_preserves_exact_instance_and_equipped_state");
 Check(reopened.ReadCommittedBytes().SequenceEqual(persisted),"binding_after_reopen_does_not_rewrite_store");
}
(AggregateLease Owner,MapJournal Journal,WorldCombatCore Core) Enter(FreshCombatQuestStore store)
{
 var b=store.Read();var owner=store.BindAuthenticatedOwner(b.CharacterId);var pos=b.Position with{MapEpoch=b.Position.MapEpoch+1,Revision=b.Position.Revision+1};
 var context=new TrustedCombatContext(b.CharacterId,b.ConnectionGeneration+1,pos,b.PlayerLife!.Hp>0);var geometry=new Geometry();
 var journal=store.PrepareMapEntry(owner,b,()=>context,geometry);var map=CombatMapRegistry.ForMap(registry,(uint)pos.MapId);
 var core=b.Maps.ContainsKey((uint)pos.MapId)?WorldCombatCore.RestoreCommitted(map,b.CharacterId,pos.MapEpoch,journal,geometry):WorldCombatCore.CreateFresh(map,map.Monsters.Values.Select(x=>new RuntimeMonsterObservation(x,1,true)).ToArray(),pos.MapEpoch,b.CharacterId,journal,geometry);
 return(owner,journal,core);
}
foreach(var point in Enum.GetValues<QuestStoreFaultPoint>())
{
 string faultPath=path+"-"+point;
 if(Directory.Exists(faultPath))throw new InvalidDataException("fresh_fault_directory_required");
 using(var seed=FreshCombatQuestStore.CreateTrainingEquipmentGeneric(faultPath,policy,initial,registry,deployment,creation))
 {
  var entered=Enter(seed);using var journal=entered.Journal;using var core=entered.Core;
  _=seed.ClaimTrainingWeapon(entered.Owner,seed.Read(),Guid.NewGuid().ToString("N"));
 }
 var injector=new Injector(point);long beforeRevision;string ownedId,inventoryHash,claimHash;int operations;
 using(var failing=FreshCombatQuestStore.OpenTrainingEquipmentGeneric(faultPath,policy,registry,deployment,creation,injector))
 {
  var entered=Enter(failing);using var journal=entered.Journal;using var core=entered.Core;
  var before=failing.Read();var fence=TrainingEquipmentStoreFence.Capture(failing,table,positions);
  beforeRevision=before.StoreRevision;ownedId=fence.Binding.Instance.InstanceId;inventoryHash=before.InventorySha256;claimHash=before.Equipment!.ClaimReceipt!.ReceiptSha256;operations=before.Equipment.Operations.Length;
  injector.Armed=true;
  Reject(()=>TrainingEquipmentBoundCommand.Equip(failing,entered.Owner,fence,Guid.NewGuid().ToString("N")),"injected_failure_never_reported_success_"+point);
  Check(failing.IsFaulted,"real_store_latches_unknown_"+point);
  Reject(()=>fence.RequireCurrent(failing),"old_fence_cannot_read_unknown_"+point);
  Reject(()=>TrainingEquipmentBoundCommand.Equip(failing,entered.Owner,fence,Guid.NewGuid().ToString("N")),"no_second_command_on_unknown_store_"+point);
 }
 using(var recovered=FreshCombatQuestStore.OpenTrainingEquipmentGeneric(faultPath,policy,registry,deployment,creation))
 {
  bool published=point is QuestStoreFaultPoint.AfterCommitPublish or QuestStoreFaultPoint.AfterCommitDirectorySync;
  var current=recovered.Read();var fence=TrainingEquipmentStoreFence.Capture(recovered,table,positions);
  Check(current.StoreRevision==beforeRevision+(published?1:0)&&fence.Equipped==published&&current.Equipment!.Operations.Length==operations+(published?1:0),"whole_old_or_new_equipment_commit_"+point);
  Check(fence.Binding.Instance.InstanceId==ownedId&&current.InventorySha256==inventoryHash&&current.Equipment!.ClaimReceipt!.ReceiptSha256==claimHash,"recovery_preserves_owned_instance_and_claim_"+point);
 }
}
Console.WriteLine($"TRAINING_EQUIPMENT_STORE_FENCE PASS {checks}");
// Required map-entry test dependency only; no hit/attack is requested in this test.
sealed class Geometry:IServerHitGeometry{public bool Admits(HitSegment _) => true;}

sealed class Injector(QuestStoreFaultPoint point):IQuestStoreFaultInjector
{public bool Armed;public void Hit(QuestStoreFaultPoint actual){if(Armed&&actual==point)throw new IOException("isolated-bound-command-fault");}}

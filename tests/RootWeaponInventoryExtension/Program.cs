using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Shared;
using System.Text.Json;
using EA=GsFoundation.EquipmentAttackSource.EquipmentAttackSource;
int checks=0;
void Check(bool ok,string label){if(!ok)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
void Reject(Action action,string label){bool rejected=false;try{action();}catch(Exception e)when(e is InvalidDataException or InvalidOperationException or NotSupportedException){rejected=true;}Check(rejected,label);}
const long Created=1700000000000,Accepted=1700000001000;
string Json<T>(T value)=>JsonSerializer.Serialize(value,BusinessStore.Json);
T Clone<T>(T value)=>JsonSerializer.Deserialize<T>(Json(value),BusinessStore.Json)!;
StoredTumoWeaponOwner Owner()=>new(){Version=MobileFuhuWeaponCatalog.StorageVersion,Policy=MobileFuhuWeaponCatalog.Policy,Character=1,Generation=1,Revision=1,
 Item=new(){Type=1001,SourceInstanceId=1,SourceGeneration=1,Guid=0x64000001,Serial=0x64000001},Glove=new(){Type=1005,SourceInstanceId=2,SourceGeneration=1,Guid=0x65000001,Serial=0x65000001},Staff=new(){Type=1010,SourceInstanceId=3,SourceGeneration=1,Guid=0x66000001,Serial=0x66000001}};
StoredAdventureInventory Inventory(bool medicine=false)=>new(){Version=1,Width=AdventureInitialPolicy.BagWidth,Height=AdventureInitialPolicy.BagHeight,MaximumWeight=AdventureInitialPolicy.MaximumWeight,NextInstanceId=medicine?8:4,BagSlots=[2,3,..Enumerable.Repeat(0L,62)],Equipment=new(){{2,1}},Items=new(){
 [1]=new(){InstanceId=1,Generation=1,Genre=0,Detail=3,Particular=53,Name="戒刀",Quantity=1,Weight=30,RequiredLevel=1,EquipmentSlot=2,SourceCatalogSha256=MobileTumoWeaponCatalog.SourceSha256},
 [2]=new(){InstanceId=2,Generation=1,Genre=0,Detail=0,Particular=3,Name="皮护手",Quantity=1,Weight=35,RequiredLevel=1,EquipmentSlot=2,SourceCatalogSha256=MobileTumoWeaponCatalog.SourceSha256},
 [3]=new(){InstanceId=3,Generation=1,Genre=0,Detail=8,Particular=86,Name="锡杖",Quantity=1,Weight=30,RequiredLevel=1,EquipmentSlot=2,SourceCatalogSha256=MobileTumoWeaponCatalog.SourceSha256}}};
MobileRootWeaponGrantRequest Request()=>new(1,1,new('a',64),new('b',64),Accepted,Created,1,1,1,1,Created);
MobileWeaponWireIdentity[] Identities(StoredTumoWeaponOwner o,bool meds=false)=>MobileRootWeaponExtensionPolicy.CompleteIdentifiers(
 new[]{o.Item,o.Glove!,o.Staff!}.Concat(MobileRootWeaponExtensionPolicy.Instances(o)).Select(i=>new MobileWeaponWireIdentity(i.Guid,i.Serial)),meds?Enumerable.Range(0x67,4).Select(i=>new MobileWeaponWireIdentity((uint)i<<24|1,(uint)i<<24|1)):[]);
void Valid(MobileRootWeaponGrantProposal p,bool meds=false,long[]? held=null){MobileRootWeaponExtensionPolicy.ValidateInventoryMembership(p.Owner,p.Inventory,meds,held??[]);MobileRootWeaponExtensionPolicy.ValidateExtension(p.Owner,p.Inventory,1,Created,p.PlayerRevision,1);AdventureCreationService.ValidateInventory(p.Inventory,1,allowRootMedicine:meds);}
var owner=Owner();var inv=Inventory();string beforeOwner=Json(owner),beforeInv=Json(inv);
Check(!beforeOwner.Contains("RootWeaponExtension"),"old_owner_serializes_without_new_null_field");
MobileRootWeaponExtensionPolicy.ValidateInventoryMembership(owner,inv,false,[]);Check(inv.NextInstanceId==4,"old_no_medicine_exact3_next4");
var full=Identities(owner,true);Check(full.Length==7,"exhausted_medicine_grant_wires_retained");
var result=MobileRootWeaponExtensionPolicy.StageGrant(owner,inv,Request(),Identities(owner),false,[]);Valid(result);
Check(Json(owner)==beforeOwner&&Json(inv)==beforeInv,"proposal_never_mutates_original_owner_inventory");
Check(result.Owner.Revision==2&&result.PlayerRevision==2&&result.Receipt.ActorRevision==1&&!result.Replayed,"one_owner_player_revision_actor_unchanged");
Check(result.Inventory.NextInstanceId==10&&result.Inventory.Items.Keys.Order().SequenceEqual(new long[]{1,2,3,8,9}),"fixed8_9_reserves_medicine_holes_next10");
Check(result.Inventory.CurrentWeight==165&&result.Inventory.FreeCells==60,"real_item_weight_and_two_bag_cells");
Check(result.Inventory.Equipment.Count==1&&result.Inventory.Equipment[2]==1,"grant_never_auto_equips");
Check(result.Inventory.BagSlots[2]==8&&result.Inventory.BagSlots[3]==9,"two_real_initial_bag_locations");
foreach(var item in MobileRootWeaponExtensionPolicy.Instances(result.Owner))
{
 var d=MobileRootWeaponExtensionPolicy.Definition(item.SourceInstanceId);var built=EA.RebuildOrdinaryWeapon(d.Template,item.ItemSeed,item.CreationTime);
 Check(item.Type==d.Type&&item.Guid==d.WireGuid(1)&&item.Serial==item.Guid&&item.PhysicalPacked==built.PhysicalPacked&&item.MagicPacked==0&&item.CurrentDurability==70,item.Type+"_source_rebuilt_not_preview_pair");
 Check(item.CreationTime==Accepted/1000&&item.SourceSha256==MobileTumoWeaponCatalog.SourceSha256&&item.RebuildSha256==MobileWeaponInstancePolicy.RebuildSha256,item.Type+"_source_hash_time_durability");
}
var replay=MobileRootWeaponExtensionPolicy.StageGrant(result.Owner,result.Inventory,Request() with{PlayerRevision=2,ExpectedOwnerRevision=999,ExpectedPlayerRevision=999,AcceptedMs=0},Identities(result.Owner),false,[]);
Check(replay.Replayed&&ReferenceEquals(replay.Owner,result.Owner)&&ReferenceEquals(replay.Inventory,result.Inventory)&&replay.Receipt==result.Receipt,"durable_exact_replay_before_stale_clock_no_new_inputs");
Reject(()=>MobileRootWeaponExtensionPolicy.StageGrant(result.Owner,result.Inventory,Request() with{PlayerRevision=2,RequestHash=new('c',64)},Identities(result.Owner),false,[]),"same_operation_conflicting_hash_rejected");
Reject(()=>MobileRootWeaponExtensionPolicy.StageGrant(result.Owner,result.Inventory,Request() with{PlayerRevision=2,OperationId=new('c',64)},Identities(result.Owner),false,[]),"second_grant_operation_rejected");
var cold=Clone(result.Owner);MobileRootWeaponExtensionPolicy.ValidateExtension(cold,Clone(result.Inventory),1,Created,2,1);Check(Json(cold)==Json(result.Owner),"cold_json_roundtrip_preserves_seed_time_receipt");
var grown=result with{Owner=result.Owner with{Revision=8},PlayerRevision=9};MobileRootWeaponExtensionPolicy.ValidateExtension(grown.Owner,grown.Inventory,1,Created,9,12);Check(true,"later_legal_revisions_do_not_reinterpret_grant");
var swap=Clone(result.Inventory);swap.BagSlots[2]=1;swap.Equipment[2]=8;Valid(result with{Inventory=swap});Check(true,"real_slot2_equip8_preserves_historical_grant_locations");
swap.BagSlots[3]=8;swap.Equipment[2]=9;Valid(result with{Inventory=swap});Check(true,"real_swap8_to9_no_second_inventory");
var un=Clone(swap);un.Equipment.Clear();un.BagSlots[4]=9;Valid(result with{Inventory=un});Check(true,"real_unequip9_single_location");
foreach(var r in new[]{Request() with{Character=2},Request() with{Generation=2},Request() with{ExpectedOwnerRevision=2},Request() with{ExpectedPlayerRevision=2},Request() with{AcceptedMs=Created-1},Request() with{CommittedTimeHighWatermark=Accepted+1},Request() with{OperationId="bad"}})
 Reject(()=>MobileRootWeaponExtensionPolicy.StageGrant(owner,inv,r,Identities(owner),false,[]),"fresh_owner_revision_clock_token_rejected_"+checks);
Check(Json(owner)==beforeOwner&&Json(inv)==beforeInv,"all_rejections_leave_original_unchanged");
Reject(()=>MobileRootWeaponExtensionPolicy.StageGrant(owner,inv,Request(),Identities(owner).Skip(1),false,[]),"missing_core_wire_identity_rejected");
Reject(()=>MobileRootWeaponExtensionPolicy.CompleteIdentifiers(Identities(owner),[new(0x67000001,0x64000001)]),"cross_guid_serial_collision_rejected");
Reject(()=>MobileRootWeaponExtensionPolicy.CompleteIdentifiers(Identities(owner),[new(0x67000001,0x67000001),new(0x67000001,0x67000001)]),"duplicate_exhausted_medicine_identity_not_deduplicated");
Reject(()=>MobileRootWeaponExtensionPolicy.StageGrant(owner,inv,Request(),Identities(owner).Concat([new MobileWeaponWireIdentity(0x6B000001,0x6B000001)]),false,[]),"old_high_character_spear_wire_collision_rejected");
Reject(()=>MobileRootWeaponExtensionPolicy.Entries[0].WireGuid(0),"character_zero_rejected");
Check(MobileRootWeaponExtensionPolicy.Entries[0].WireGuid(0xFFFFFF)==0x6BFFFFFF,"character_max_lower24_boundary");
Reject(()=>MobileRootWeaponExtensionPolicy.Entries[0].WireGuid(0x1000000),"character_outside_lower24_rejected");
var ext=result.Owner.RootWeaponExtension!;
foreach(var changed in new[]{ext.Stick with{Type=1006},ext.Stick with{SourceInstanceId=9},ext.Stick with{SourceGeneration=2},ext.Stick with{Guid=0x6B000002},ext.Stick with{PhysicalPacked=ext.Stick.PhysicalPacked+1},ext.Stick with{CurrentDurability=69},ext.Stick with{CreationTime=ext.Stick.CreationTime+1},ext.Stick with{SourceSha256="bad"},ext.Stick with{RebuildSha256="bad"}})
{
 var rows=ext.Grant.Items.ToArray();rows[0]=rows[0] with{Instance=changed};var wrong=result.Owner with{RootWeaponExtension=ext with{Stick=changed,Grant=ext.Grant with{Items=rows}}};
 Reject(()=>MobileRootWeaponExtensionPolicy.ValidateExtension(wrong,result.Inventory,1,Created,2,1),"source_tamper_rejected_"+checks);
}
var missing=Clone(result.Inventory);missing.Items.Remove(9);missing.BagSlots[3]=0;Reject(()=>Valid(result with{Inventory=missing}),"half_pair_inventory_rejected");
Reject(()=>MobileRootWeaponExtensionPolicy.ValidateInventoryMembership(owner,result.Inventory,false,[]),"unowned8_9_not_inferred_from_inventory");
var wrongSlot=Clone(result.Inventory);wrongSlot.Equipment=new(){{10,1}};Reject(()=>Valid(result with{Inventory=wrongSlot}),"wire_slot10_not_source_slot2");
var duplicate=Clone(result.Inventory);duplicate.BagSlots[4]=8;Reject(()=>Valid(result with{Inventory=duplicate}),"duplicate_actual_location_rejected");
var rewind=Clone(result.Inventory);rewind.NextInstanceId=8;Reject(()=>Valid(result with{Inventory=rewind}),"extension_next8_rejected");
foreach(var held in new[]{Array.Empty<long>(),new long[]{4},new long[]{4,5,6,7}})
{
 var med=Inventory(true);
 foreach(long id in held){med.Items[id]=new(){InstanceId=id,Generation=1,Genre=1,Detail=0,Particular=MobileRootMedicineContract.IsHp(id)?42:45,Name=MobileRootMedicineContract.IsHp(id)?"续命丹":"无常散",Quantity=1,Weight=0,RequiredLevel=0,EquipmentSlot=0,SourceCatalogSha256=Jianxia2.BusinessHost.MobileMedicineSource.Sha256};med.BagSlots[(int)id-2]=id;}
 MobileRootWeaponExtensionPolicy.ValidateInventoryMembership(owner,med,true,held);Check(med.NextInstanceId==8,"old_medicine_membership_"+held.Length);
 var p=MobileRootWeaponExtensionPolicy.StageGrant(owner,med,Request(),Identities(owner,true),true,held);Valid(p,true,held);Check(p.Inventory.NextInstanceId==10&&p.Inventory.Items.Count==5+held.Length,"medicine_then_extension_"+held.Length);
 Check(MobileRootWeaponExtensionPolicy.NextInstanceId(p.Owner,true)==10,"extension_then_medicine_never_rewinds_"+held.Length);
}
Reject(()=>MobileRootWeaponExtensionPolicy.StageGrant(owner,Inventory(true),Request(),Identities(owner),true,[]),"exhausted_medicine_missing_reserved_wires_rejected");
Reject(()=>MobileRootWeaponExtensionPolicy.StageGrant(owner,inv,Request(),Identities(owner,true),false,[]),"false_medicine_owner_with_reserved_wires_rejected");
var lowWeight=Inventory();lowWeight.MaximumWeight=100;Reject(()=>MobileRootWeaponExtensionPolicy.StageGrant(owner,lowWeight,Request(),Identities(owner),false,[]),"bad_weight_policy_rejected_before_proposal");
var noCells=Inventory();noCells.BagSlots=Enumerable.Repeat(2L,64).ToList();Reject(()=>MobileRootWeaponExtensionPolicy.StageGrant(owner,noCells,Request(),Identities(owner),false,[]),"malformed_full_bag_rejected_without_partial_pair");
Check(!owner.RootWeaponExtension?.Equals(result.Owner.RootWeaponExtension)??true,"failures_never_install_extension_in_input");
Console.WriteLine("FINALPASS ROOT_WEAPON_INVENTORY_PROPOSAL "+checks);

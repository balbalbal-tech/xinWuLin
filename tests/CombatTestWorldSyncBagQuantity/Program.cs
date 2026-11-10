using System.Text.Json;
using Jianxia2.Shared;
using Jianxia2.Client.Business;

// Synthetic protocol DTOs through the real production cache and gates. No Host,
// connection, item grant, save receipt, scene or original executable is involved.
int checks=0;
void Check(bool value,string name){if(!value)throw new Exception(name);checks++;Console.WriteLine("PASS "+name);}
string hex=new('a',64);
var blade=new CombatTestItemSnapshot{InstanceId=1,Generation=1,Genre=0,Detail=3,Particular=53,
    Name="戒刀",Quantity=1,MaximumStack=99,BagCell=0,EquipmentSlot=0,AllowedEquipmentSlot=2,
    WeaponType=3,CanEquip=true,SourceCatalogSha256=CombatTestEquipmentAppearance.WeaponSourceSha256};
var state=new CombatTestState{CharacterId=7,Generation=1,ActorRevision=1,PlayerRevision=1,Revision=1,
    Enabled=true,Level=1,Hp=100,MaxHp=100,Map=100,SkillPageCount=1,SkillCatalogSha256=hex,
    LearnedSkillsSha256=hex,ItemCatalogSha256=hex,InventoryFreeCells=63,Items=[blade],EquippedWeaponType=-1,
    Menu=CombatTestEnvelope.TownActions.Select(a=>new CombatTestMenuOption(a,a,true)).ToArray()};
var owner=new CombatTestWorldSyncBuffer.Owner(1,new(1,1,7,1,"bag-quantity-fixture","map",100,10025));
CombatTestReply Full(CombatTestState s)=>new(){RequestId=new('b',32),RequestOpcode=CombatTestOp.StateRequest,
    Accepted=true,Saved=true,SkillsDetached=true,State=s,WorldSync=CombatTestWorldSyncCodec.Snapshot(s)};
CombatTestReply Unchanged(CombatTestReply r)=>r with{State=r.State! with{Items=[]},WorldSync=r.WorldSync! with{
    Inventory=r.WorldSync.Inventory with{Mode="unchanged"},Monsters=r.WorldSync.Monsters with{Mode="unchanged"}}};
var buffer=new CombatTestWorldSyncBuffer();var good=Full(state);
Check(CombatTestEnvelope.Valid(state,true),"valid_single_bag_equipment_envelope");
Check(buffer.TryPrepare(owner,good,out var candidate),"initial_single_equipment_full_prepared");buffer.Commit(candidate);
string admittedHash=buffer.Request(owner).InventoryHash;
foreach(int quantity in new[]{2,99})
{
    var bad=state with{Revision=2,ActorRevision=2,PlayerRevision=2,Items=[blade with{Quantity=quantity}]};
    var badReply=Full(bad);string before=JsonSerializer.Serialize(badReply);
    Check(CombatTestEnvelope.Valid(bad,true),"malformed_stack_passes_wire_shape_only_"+quantity);
    Check(badReply.WorldSync!.Inventory.Hash!=admittedHash&&badReply.WorldSync.Inventory.Count==1,
        "new_hash_is_not_an_ownership_permission_"+quantity);
    Check(!buffer.TryPrepare(owner,badReply,out var rejected)&&rejected is null,
        "full_stack_rejected_by_cache_consumer_"+quantity);
    Check(buffer.Request(owner).InventoryHash==admittedHash,"rejection_keeps_accepted_cursor_"+quantity);
    Check(buffer.TryPrepare(owner,Unchanged(good),out var old)&&old.State.Items.Single().Quantity==1,
        "valid_unchanged_can_still_reuse_old_rows_"+quantity);
    Check(JsonSerializer.Serialize(badReply)==before,"rejection_does_not_repair_or_mutate_reply_"+quantity);
}
var newer=state with{Revision=2,ActorRevision=2,PlayerRevision=2,Items=[blade with{CanEquip=false,UnavailableCode="pending"}]};
var next=Full(newer);
Check(buffer.TryPrepare(owner,next,out candidate),"valid_new_full_after_bad_reply_prepared");
Check(buffer.Request(owner).InventoryHash==admittedHash,"prepare_does_not_publish_new_cursor");
buffer.Commit(candidate);
Check(buffer.Request(owner).InventoryHash==next.WorldSync!.Inventory.Hash&&buffer.Request(owner).InventoryHash!=admittedHash,
    "only_commit_publishes_valid_new_cursor");
Check(!buffer.TryPrepare(owner,Unchanged(good),out _),"old_hash_rejected_after_new_valid_commit");
Check(buffer.TryPrepare(owner,Unchanged(next),out candidate)&&candidate.State.Items.Single().Quantity==1&&
    !candidate.State.Items.Single().CanEquip,"new_unchanged_preserves_single_quantity_and_server_denial");
buffer.Clear();
Check(buffer.Request(owner).InventoryHash==""&&!buffer.TryPrepare(owner,Unchanged(next),out _),"clear_requires_full_again");
Console.WriteLine("WORLD_SYNC_BAG_QUANTITY PASS "+checks);

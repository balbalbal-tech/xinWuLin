using Jianxia2.Shared;
using Jianxia2.Client.Business;
int checks=0;
void Check(bool pass,string name){if(!pass)throw new Exception(name);checks++;Console.WriteLine("PASS "+name);}
string hex=new('a',64);
var state=new CombatTestState{CharacterId=7,Generation=1,ActorRevision=1,PlayerRevision=1,Revision=1,Enabled=true,Level=1,Hp=100,MaxHp=100,
    Map=100,SkillPageCount=1,SkillCatalogSha256=hex,LearnedSkillsSha256=hex,ItemCatalogSha256=hex,InventoryFreeCells=64,
    Menu=CombatTestEnvelope.TownActions.Select(a=>new CombatTestMenuOption(a,a,true)).ToArray()};
var owner=new CombatTestWorldSyncBuffer.Owner(1,new(1,1,7,1,"movement","map",100,10025));
CombatTestReply Full(CombatTestState s)=>new(){RequestId=new('b',32),RequestOpcode=CombatTestOp.StateRequest,Accepted=true,Saved=true,SkillsDetached=true,State=s,WorldSync=CombatTestWorldSyncCodec.Snapshot(s)};
CombatTestReply Unchanged(CombatTestReply r)=>r with{State=r.State! with{Items=[],Combat=r.State.Combat is{} c?c with{Monsters=[]}:null},WorldSync=r.WorldSync! with{Inventory=r.WorldSync.Inventory with{Mode="unchanged"},Monsters=r.WorldSync.Monsters with{Mode="unchanged"}}};
var full=Full(state);var buffer=new CombatTestWorldSyncBuffer();
Check(buffer.TryPrepare(owner,full,out var staged),"initial_snapshot_prepared");
Check(buffer.Request(owner).InventoryHash=="","prepare_does_not_publish");buffer.Commit(staged);
Check(buffer.Request(owner).InventoryHash==full.WorldSync!.Inventory.Hash,"commit_publishes");
var unchanged=Unchanged(full);
Check(buffer.TryPrepare(owner,unchanged,out staged)&&staged.State.Items.Count==0,"empty_snapshot_and_unchanged_distinct_valid");
Check(!buffer.TryPrepare(owner with{Connection=2},unchanged,out _),"connection_scope_denied");
Check(!buffer.TryPrepare(owner with{View=owner.View with{AuthenticationEpoch=2}},unchanged,out _),"authentication_scope_denied");
Check(!buffer.TryPrepare(owner with{View=owner.View with{ViewEpoch=2}},unchanged,out _),"view_scope_denied");
Check(!buffer.TryPrepare(owner,unchanged with{WorldSync=unchanged.WorldSync! with{Monsters=unchanged.WorldSync.Monsters with{Hash=new('0',64)}}},out _),"single_domain_bad_hash_atomic");
Check(buffer.Request(owner).InventoryHash==full.WorldSync.Inventory.Hash,"failed_prepare_preserves_cursor");
Check(!buffer.TryPrepare(owner,unchanged with{RequestOpcode=CombatTestOp.Command},out _),"command_unchanged_denied");
Check(!buffer.TryPrepare(owner,unchanged with{Accepted=false},out _),"rejection_unchanged_denied");
Check(!buffer.TryPrepare(owner,full with{Saved=false},out _),"unsaved_cannot_commit");
Check(!buffer.TryPrepare(owner,Full(state with{InventoryFreeCells=63}),out _),"original_item_gate_not_weakened");
Check(buffer.Recover()&&buffer.Recovering&&buffer.Request(owner).InventoryHash=="","recovery_empty_hashes");
Check(!buffer.TryPrepare(owner,unchanged,out _),"recovery_requires_full");
Check(buffer.TryPrepare(owner,full,out staged),"full_recovery_prepared");buffer.Commit(staged);
Check(!buffer.Recovering,"full_recovery_reopens");
Check(buffer.Recover()&&!buffer.Recover()&&buffer.Failed,"second_invalid_full_terminal");buffer.Clear();
Check(!buffer.Failed&&!buffer.Recovering&&buffer.Request(owner).MonsterHash=="","retirement_clears_cache_and_recovery");
var item=new CombatTestItemSnapshot{InstanceId=1,Generation=1,Genre=1,Name="Potion",Quantity=1,MaximumStack=99,BagCell=0,SourceCatalogSha256=hex};
var inventory=state with{Items=[item],InventoryFreeCells=63};full=Full(inventory);
Check(buffer.TryPrepare(owner,full,out staged),"nonempty_inventory_prepared");buffer.Commit(staged);
Check(buffer.TryPrepare(owner,Unchanged(full),out staged)&&staged.State.Items.Single()==item,"unchanged_reconstructs_original_row");
Check(buffer.TryPrepare(owner,Full(inventory with{Items=[item with{CanUse=true}]}),out staged),"dynamic_qualification_same_revision_allowed");buffer.Commit(staged);
Check(!buffer.TryPrepare(owner,Unchanged(full),out _),"old_hash_after_dynamic_change_rejected");
var packet=new Packet(CombatTestOp.Reply,WireJson.Encode(full));
Check(CombatTestEnvelope.TryTransportReply(packet,out _),"strict_transport_snapshot");
var text=System.Text.Encoding.UTF8.GetString(packet.Payload);
Check(!CombatTestEnvelope.TryTransportReply(new(CombatTestOp.Reply,System.Text.Encoding.UTF8.GetBytes(text.Replace("\"worldSync\":{","\"worldSync\":{\"unexpected\":1,"))),out _),"strict_unknown_metadata_member");
Check(CombatTestEnvelope.MatchesIdentity(packet,full.RequestId,full.RequestOpcode),"malformed_reply_recovery_identity");
Check(!CombatTestEnvelope.TryTransportReply(new(CombatTestOp.Reply,System.Text.Encoding.UTF8.GetBytes(text.Replace("\"count\":1","\"count\":\"1\""))),out _),"numeric_string_metadata_rejected");
Check(!CombatTestEnvelope.TryTransportReply(new(CombatTestOp.Reply,System.Text.Encoding.UTF8.GetBytes(text.Replace("\"worldSync\":{","\"worldSync\":{\"version\":1,"))),out _),"duplicate_metadata_key_rejected");
var monsters=Enumerable.Range(1,80).Select(i=>{
    long id=105000+i;CombatTestDeployment.TryBinding(CombatTestDeployment.HumanoidDense,id,out var template,out var source,out var model);
    return new CombatTestMonsterSnapshot{EntityId=id,Generation=2,Revision=1,TemplateKey=template,SourceKey=source,Name=template,ModelResource=model,Level=1,Hp=100,MaxHp=100};}).ToArray();
var field=inventory with{Map=105,Menu=[new("travel-return","Return",true),new("reset-monsters","Reset",true)],
    Combat=new(){DeploymentId=CombatTestDeployment.HumanoidDense,Epoch=new('c',32),RulesSha256=hex,SourceCatalogSha256=hex,GsMap=105,ClientMap=10008,Monsters=monsters,Differences="NEW"}};
owner=owner with{View=owner.View with{GsMap=105,ClientMap=10008,MapEpoch="field",ViewEpoch=2}};buffer.Clear();full=Full(field);
Check(buffer.TryPrepare(owner,full,out staged),"dense80_full_original_projection_valid");buffer.Commit(staged);
var fresh=Unchanged(full) with{State=Unchanged(full).State! with{Hp=90,Combat=Unchanged(full).State!.Combat! with{ServerTimeMs=900,CooldownUntilMs=1000}}};
Check(buffer.TryPrepare(owner,fresh,out staged)&&staged.State.Combat!.Monsters.Count==80&&staged.State.Hp==90&&staged.State.Combat.ServerTimeMs==900,"dense_unchanged_fresh_scalars_full_rows");
Check(CombatTestEnvelope.TryTransportReply(new(CombatTestOp.Reply,WireJson.Encode(fresh)),out _)&&!CombatTestEnvelope.TryReply(new(CombatTestOp.Reply,WireJson.Encode(fresh)),out _),"transport_separate_from_original_full_validator");
var hurt=field with{Revision=2,Combat=field.Combat! with{Monsters=monsters.Select((m,i)=>i==0?m with{Hp=90,Revision=2}:m).ToArray()}};
var mixed=Full(hurt);mixed=mixed with{State=hurt with{Items=[]},WorldSync=mixed.WorldSync! with{Inventory=mixed.WorldSync.Inventory with{Mode="unchanged"}}};
Check(buffer.TryPrepare(owner,mixed,out staged)&&staged.State.Items.Count==1&&staged.State.Combat!.Monsters[0].Hp==90,"mixed_domains_atomic_prepare");buffer.Commit(staged);
Check(!buffer.TryPrepare(owner,Full(hurt with{Revision=3,Combat=hurt.Combat! with{Monsters=hurt.Combat.Monsters.Select((m,i)=>i==0?m with{Generation=1}:m).ToArray()}}),out _),"original_entity_generation_fence");
Check(!buffer.TryPrepare(owner,Full(hurt with{Combat=hurt.Combat! with{Monsters=hurt.Combat.Monsters.Select((m,i)=>i==0?m with{Hp=80}:m).ToArray()}}),out _),"original_same_entity_revision_conflict");
Check(!buffer.TryPrepare(owner,Full(hurt with{Combat=hurt.Combat! with{Epoch=new('d',32)}}),out _),"epoch_requires_new_view_binding");
Check(!buffer.TryPrepare(owner,Full(hurt with{Combat=hurt.Combat! with{Monsters=hurt.Combat.Monsters.Select((m,i)=>i==0?m with{SourceKey="unknown"}:m).ToArray()}}),out _),"original_source_identity_gate");
Check(buffer.Recover(),"dense_recovery_started");
Check(!buffer.TryPrepare(owner,Full(field),out _),"recovery_preserves_prior_revision_fence");
// Real admission and intent gates: the server's fixed absolute deadline is
// unchanged, only its current CanUse/UnavailableCode changes at natural expiry.
var potion=item with{HpRestorePercent=20,CooldownUntilUnixMs=1000,CanUse=false,UnavailableCode="cooldown"};
var blade=new CombatTestItemSnapshot{InstanceId=2,Generation=1,Genre=0,Detail=3,Particular=53,Name="戒刀",Quantity=1,MaximumStack=1,
    BagCell=-1,EquipmentSlot=2,AllowedEquipmentSlot=2,WeaponType=3,CanUnequip=true,SourceCatalogSha256=CombatTestEquipmentAppearance.WeaponSourceSha256};
var beforeCooldown=state with{Revision=5,ActorRevision=5,PlayerRevision=5,Hp=80,Items=[potion,blade],InventoryFreeCells=63,EquippedWeaponType=3,
    Combat=new(){Epoch=new('e',32),RulesSha256=hex,SourceCatalogSha256=hex,GsMap=100,ClientMap=10025,ServerTimeMs=999,Differences="NEW"}};
var afterCooldown=beforeCooldown with{Items=[potion with{CanUse=true,UnavailableCode=""},blade],Combat=beforeCooldown.Combat! with{ServerTimeMs=1000}};
owner=new(1,new(1,3,7,1,"movement","town-after",100,10025));buffer.Clear();
Check(buffer.TryPrepare(owner,Full(beforeCooldown),out staged),"cooldown_before_with_equipment_real_gates");buffer.Commit(staged);
Check(!CombatTestItemGate.TryIntent(staged.State,1,1,"use-potion",999,out _,out _),"cooldown_before_intent_denied");
Check(buffer.TryPrepare(owner,Full(afterCooldown),out staged),"natural_expiry_same_revisions_equipment_unchanged_admitted");buffer.Commit(staged);
Check(CombatTestItemGate.TryIntent(staged.State,1,1,"use-potion",1000,out _,out _),"natural_expiry_server_qualification_enables_intent");
Check(beforeCooldown.Revision==afterCooldown.Revision&&beforeCooldown.PlayerRevision==afterCooldown.PlayerRevision&&
    CombatTestWorldSyncCodec.InventoryHash(beforeCooldown)!=CombatTestWorldSyncCodec.InventoryHash(afterCooldown),"natural_expiry_hash_changes_without_business_revision");
Check(!buffer.TryPrepare(owner,Full(afterCooldown with{Items=[afterCooldown.Items[0],blade with{CanUnequip=false}]}),out _),"equipped_same_revision_content_conflict_still_denied");
if(args.Length==2)
{
    var before=System.Text.Json.JsonSerializer.Deserialize<CombatTestReply>(File.ReadAllBytes(args[0]),WireJson.Options)!;
    var after=System.Text.Json.JsonSerializer.Deserialize<CombatTestReply>(File.ReadAllBytes(args[1]),WireJson.Options)!;
    var bs=before.State!;var a=after.State!;
    owner=new(1,new(1,1,bs.CharacterId,bs.Generation,"real-host-movement","real-host-map",bs.Map,bs.Map==100?10025:10008));buffer.Clear();
    Check(buffer.TryPrepare(owner,before,out staged),"real_host_before_cooldown_full_admitted");buffer.Commit(staged);
    Check(buffer.TryPrepare(owner,after,out staged),"real_host_after_cooldown_full_admitted_same_revision");buffer.Commit(staged);
    Check(bs.Revision==a.Revision&&bs.PlayerRevision==a.PlayerRevision&&bs.ActorRevision==a.ActorRevision,"real_host_cooldown_no_revision_change");
    Check(bs.Items.Any(i=>!i.CanUse&&a.Items.Any(n=>n.InstanceId==i.InstanceId&&(n.CanUse!=i.CanUse||n.UnavailableCode!=i.UnavailableCode)&&n.CooldownUntilUnixMs==i.CooldownUntilUnixMs)),"real_host_natural_expiry_qualification");
}
// Equipment cache must never cross a character-generation boundary, even when
// its item hash happens to be identical. No network, nonce or scene is simulated.
var equipmentOwner=new CombatTestWorldSyncBuffer.Owner(1,new(1,3,7,1,"equipment-session","equipment-map",100,10025));
var equipmentState=beforeCooldown;
var equipmentReply=Full(equipmentState);
var equipmentBuffer=new CombatTestWorldSyncBuffer();
Check(equipmentBuffer.TryPrepare(equipmentOwner,equipmentReply,out var equipmentCandidate),"equipment_generation_old_full_prepared");
equipmentBuffer.Commit(equipmentCandidate);
var nextOwner=equipmentOwner with{View=equipmentOwner.View with{CharacterGeneration=2}};
var nextState=equipmentState with{Generation=2};
Check(equipmentBuffer.Request(nextOwner).InventoryHash=="","equipment_generation_new_owner_no_old_hash");
Check(!equipmentBuffer.TryPrepare(nextOwner,equipmentReply,out _),"equipment_generation_old_full_denied");
Check(!equipmentBuffer.TryPrepare(nextOwner,Unchanged(equipmentReply),out _),"equipment_generation_old_unchanged_denied");
Check(!equipmentBuffer.TryPrepare(nextOwner,Unchanged(Full(nextState)),out _),"equipment_generation_new_owner_requires_full_even_identical_items");
Check(equipmentBuffer.Request(equipmentOwner).InventoryHash==equipmentReply.WorldSync!.Inventory.Hash,"equipment_generation_rejections_do_not_publish");
Check(equipmentBuffer.TryPrepare(nextOwner,Full(nextState),out equipmentCandidate),"equipment_generation_new_full_prepared");
equipmentBuffer.Commit(equipmentCandidate);
Check(equipmentBuffer.Request(equipmentOwner).InventoryHash=="","equipment_generation_old_owner_retired_after_new_commit");
Check(!equipmentBuffer.TryPrepare(nextOwner,equipmentReply,out _),"equipment_generation_late_old_full_denied_after_commit");
Check(equipmentBuffer.TryPrepare(nextOwner,Unchanged(Full(nextState)),out equipmentCandidate)&&equipmentCandidate.State.Items.Single(i=>i.InstanceId==2).EquipmentSlot==2,
 "equipment_generation_new_unchanged_retains_confirmed_worn_instance");
// Saved death and revival are authoritative snapshots, not local HP edits used
// to authorize a real request. Mutation pending/unknown handling lives elsewhere.
var deadEquipment=nextState with{Hp=0,ActorRevision=6,PlayerRevision=6,Revision=6,
 Items=nextState.Items.Select(i=>i with{CanEquip=false,CanUnequip=false,CanUse=false,UnavailableCode="combat_test_item_actor_dead"}).ToArray()};
Check(equipmentBuffer.TryPrepare(nextOwner,Full(deadEquipment),out equipmentCandidate),"equipment_saved_death_snapshot_prepared");
equipmentBuffer.Commit(equipmentCandidate);
Check(!CombatTestItemGate.TryIntent(equipmentCandidate.State,2,1,"unequip",1000,out _,out _),"equipment_saved_death_blocks_unequip");
Check(!CombatTestItemGate.TryIntent(equipmentCandidate.State,1,1,"use-potion",1000,out _,out _),"equipment_saved_death_blocks_potion");
var aliveEquipment=nextState with{ActorRevision=7,PlayerRevision=7,Revision=7};
Check(equipmentBuffer.TryPrepare(nextOwner,Full(aliveEquipment),out equipmentCandidate),"equipment_saved_revival_snapshot_prepared");
equipmentBuffer.Commit(equipmentCandidate);
Check(CombatTestItemGate.TryIntent(equipmentCandidate.State,2,1,"unequip",1000,out _,out _),"equipment_saved_revival_allows_authorized_unequip");
equipmentBuffer.Clear();
Check(equipmentBuffer.Request(nextOwner).InventoryHash==""&&!equipmentBuffer.TryPrepare(nextOwner,Unchanged(Full(aliveEquipment)),out _),
 "equipment_disconnect_clear_requires_fresh_full");
Console.WriteLine($"PASS {checks} WorldSync client contracts");

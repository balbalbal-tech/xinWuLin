using Jianxia2.Client.Business;
using Jianxia2.Client.SkillVisual;
using Jianxia2.Shared;
using System.Security.Cryptography;
using System.Text.Json;

// Pure protocol/lifecycle regression. Handwritten state is explicitly a fixture;
// actual server timer/persistence and native actor identity are separate tests.
var checks=new List<string>();
void Check(bool pass,string label)
{if(!pass)throw new InvalidOperationException(label);checks.Add(label);Console.WriteLine("PASS RESPAWN_CLIENT "+label);}
var binding=new CombatTestViewBinding(1,1,7,1,"current-movement","current-map",105,10008);
CombatTestState State(string? deployment,int generation=1,long revision=10)
{
    var rows=Enumerable.Range(1,CombatTestDeployment.Count(deployment)).Select(i=>
    {
        long id=105000+i;
        if(!CombatTestDeployment.TryBinding(deployment,id,out var template,out var source,out var model))throw new InvalidOperationException("fixture_binding");
        return new CombatTestMonsterSnapshot{EntityId=id,Generation=generation,Revision=1,TemplateKey=template,SourceKey=source,
            Name=template,ModelResource=model,Position=new(40+i*.1f,0,50+i*.1f),Level=9,Hp=144,MaxHp=144};
    }).ToArray();
    return new(){CharacterId=7,Generation=1,ActorRevision=12,PlayerRevision=15,Revision=revision,Enabled=true,Level=60,
        Hp=3000,MaxHp=3000,Mana=70,MaxMana=70,Stamina=100,MaxStamina=100,Map=105,SkillPageCount=1,
        SkillCatalogSha256=new string('a',64),LearnedSkillsSha256=Convert.ToHexString(SHA256.HashData(Array.Empty<byte>())).ToLowerInvariant(),
        ItemCatalogSha256=new string('b',64),InventoryFreeCells=60,InventoryMaximumWeight=10000,
        Menu=[new("travel-return","return",true),new("reset-monsters","reset",true)],
        Combat=new(){DeploymentId=deployment,Epoch=new string('c',32),RulesSha256=new string('d',64),SourceCatalogSha256=new string('e',64),
            GsMap=105,ClientMap=10008,ServerTimeMs=1000,Monsters=rows}};
}
CombatTestState Monster(CombatTestState s,long id,Func<CombatTestMonsterSnapshot,CombatTestMonsterSnapshot> change)=>
    s with{Combat=s.Combat! with{Monsters=s.Combat.Monsters.Select(m=>m.EntityId==id?change(m):m).ToArray()}};
CombatTestReply Reply(CombatTestState state)=>new(){RequestId=new string('1',32),RequestOpcode=CombatTestOp.StateRequest,Accepted=true,Saved=true,State=state};
bool Wire(CombatTestState s)=>CombatTestEnvelope.TryReply(new Packet(CombatTestOp.Reply,WireJson.Encode(Reply(s))),out _);
CombatTestMonsterProjection Projection(CombatTestState s)
{var p=new CombatTestMonsterProjection();if(!p.Bind(binding)||!p.TryApply(binding,s))throw new InvalidOperationException(p.Diagnostic);return p;}
var full=State(CombatTestDeployment.HumanoidField);
Check(CombatTestDeployment.Count(CombatTestDeployment.HumanoidField)==40,"field_exact40_shared_contract");
Check(full.Combat!.Monsters.Count(m=>m.TemplateKey=="无赖")==36,"field36_original_humanoids_four_animals");
Check(full.Combat.Monsters.Single(m=>m.EntityId==105040).SourceKey=="sort3-extra35","last_exact_source_identity");
Check(Wire(full),"field_actual_wire_shape_admitted");
foreach(var mode in new string?[]{null,CombatTestDeployment.HumanoidSeven})
{
    var legacy=State(mode);Check(Wire(legacy),"old_wire_admitted_"+(mode??"five"));
    var old=Projection(legacy);var mixed=Monster(legacy,105004,m=>m with{Generation=2}) with{Revision=11};
    Check(!old.TryApply(binding,mixed),"old_mixed_generation_rejected_"+(mode??"five"));
    Check(old.TryApply(binding,State(CombatTestDeployment.HumanoidField,2,11)),"explicit_old_to_field_spawn_"+(mode??"five"));
    var staleUpgrade=Projection(legacy);
    Check(!staleUpgrade.TryApply(binding,full),"upgrade_requires_fresh_revision_generation_"+(mode??"five"));
}
var p=Projection(full);CombatTestMonsterFrame Current()=>p.Frame??throw new InvalidOperationException("frame_missing");var oldTarget=p.Target(105040)!;
Check(p.Select(binding,oldTarget),"select_current_humanoid_before_death");
var dead=Monster(full,105040,m=>m with{Revision=2,Hp=0,Lifecycle="dead"}) with{Revision=11};
Check(p.TryApply(binding,dead)&&p.Selected is null,"death_snapshot_clears_selection");
var event1=new CombatTestCombatEvent(1,new string('f',32),"Respawn",0,0,105040,2,0,0,144,3000,3000,70,70,11000);
var respawn=Monster(dead,105040,m=>m with{Generation=2,Revision=3,Hp=144,Lifecycle="alive"}) with{Revision=12};
respawn=respawn with{Combat=respawn.Combat! with{ServerTimeMs=11000,LastEventId=1,Events=[event1]}};
Check(Wire(respawn),"respawn_increase_exact_wire_exception");
Check(p.TryApply(binding,respawn),"independent_saved_generation_admitted");
Check(Projection(dead).TryApply(binding,respawn with{Combat=respawn.Combat! with{Events=[]}}),"generation_snapshot_does_not_require_retained_respawn_event");
Check(Current().Monsters.Count(m=>m.Generation==1)==39&&Current().Monsters.Single(m=>m.EntityId==105040).Generation==2,"only_one_generation_changed");
Check(respawn.ActorRevision==full.ActorRevision&&respawn.PlayerRevision==full.PlayerRevision,"system_tick_does_not_require_actor_player_revision_increment");
Check(p.Selected is null&&!p.Select(binding,oldTarget),"old_generation_selection_never_retargets_replacement");
Check(Current().Monsters.Where(m=>m.EntityId!=105040).SequenceEqual(Projection(full).Frame!.Monsters.Where(m=>m.EntityId!=105040)),"other39_presentations_identical");
Check(p.TryApply(binding,respawn),"same_respawn_snapshot_idempotent");
Check(!p.TryApply(binding,dead),"late_dead_snapshot_rejected");
Check(!p.TryApply(binding,Monster(respawn,105040,m=>m with{Generation=1}) with{Revision=13}),"target_generation_regression_rejected");
Check(!p.TryApply(binding,Monster(respawn,105040,m=>m with{Revision=2}) with{Revision=13}),"same_life_revision_regression_rejected");
Check(!p.TryApply(binding,Monster(respawn,105040,m=>m with{Hp=143}) with{Revision=13}),"same_target_revision_conflict_rejected");
Check(!p.TryApply(binding,Monster(respawn,105040,m=>m with{Generation=3,Revision=4})),"same_test_revision_new_life_rejected");
Check(!p.TryApply(binding,State(CombatTestDeployment.HumanoidSeven,3,13)),"field_cannot_downgrade_to_seven");
Check(p.TryApply(binding,State(CombatTestDeployment.HumanoidField,3,13) with{Combat=State(CombatTestDeployment.HumanoidField,3,13).Combat! with{LastEventId=1}}),"explicit_whole_reset_later_generation_revision_one");
int index=0;
foreach(var bad in new[]{event1 with{Kind="Damage"},event1 with{SkillId=39},event1 with{SkillLevel=1},event1 with{Damage=1},
    event1 with{HpBefore=1},event1 with{HpAfter=143},event1 with{PlayerHpAfter=2999},event1 with{ManaAfter=69},
    event1 with{TargetId=105041},event1 with{TargetGeneration=1},event1 with{TargetGeneration=3}})
 Check(!Wire(respawn with{Combat=respawn.Combat! with{Events=[bad]}}),"malformed_respawn_event_"+index++);
var legacyEvent=State(CombatTestDeployment.HumanoidSeven) with{Combat=State(CombatTestDeployment.HumanoidSeven).Combat! with{LastEventId=1,Events=[event1 with{TargetId=105004}]}};
Check(!Wire(legacyEvent),"respawn_event_rejected_in_legacy_mode");
var events8=Enumerable.Range(1,8).Select(i=>event1 with{EventId=i}).ToArray();
Check(Wire(respawn with{Combat=respawn.Combat! with{LastEventId=8,Events=events8}}),"field_eight_event_tail_admitted");
Check(!Wire(respawn with{Combat=respawn.Combat! with{LastEventId=9,Events=[..events8,event1 with{EventId=9}]}}),"field_ninth_event_rejected");
Check(!Wire(full with{Combat=full.Combat! with{Monsters=full.Combat.Monsters.Take(39).ToArray()}}),"field_missing_entity_rejected");
Check(!Wire(full with{Combat=full.Combat! with{Monsters=[..full.Combat.Monsters,full.Combat.Monsters[0]]}}),"field_overbound_duplicate_rejected");
Check(!Wire(Monster(full,105040,m=>m with{SourceKey="sort3-extra1"})),"wrong_source_binding_rejected");
Check(!Wire(Monster(full,105040,m=>m with{ModelResource="monster_10025"})),"borrowed_model_rejected");
var receipts=new CombatTestVisualReceipts();Check(receipts.Bind(binding)&&receipts.ObserveSnapshot(binding,dead),"real_receipt_component_baseline");
Check(!receipts.TryConsume(binding,Reply(respawn),null,out _)&&receipts.LastSnapshotAccepted&&receipts.Watermark==1,"respawn_read_advances_watermark_without_skill_visual");
var command=new CombatTestActionRequest{RequestId=new string('1',32),OperationId=new string('2',32),Action="cast-skill",Generation=1,
    MovementSession=binding.MovementSession,CombatEpoch=respawn.Combat!.Epoch,SkillId=35,SkillLevel=1,TargetId=105040,TargetGeneration=1,
    ExpectedTargetRevision=2,ExpectedTestRevision=12,ExpectedActorRevision=12,ExpectedPlayerRevision=15};
Check(!receipts.TryConsume(binding,Reply(respawn) with{RequestOpcode=CombatTestOp.Command},command,out _),"old_generation_cast_cannot_animate_respawned_actor");
Check(receipts.Watermark==1,"rejected_old_cast_preserves_consumed_system_watermark");
Check(!receipts.TryConsume(binding,Reply(dead),command,out _),"late_death_reply_cannot_restore_old_visual_state");
// Exercise the unchanged real single-click intent as well as projection refs.
// A pending old-life approach cannot turn a replacement into an implicit cast.
var intent=new CombatTestClickAttackIntent();
var choice=new CombatTestAttackChoice(78,1,"fixture original-compatible sword","explicit_test");
var oldPosition=full.Combat!.Monsters.Single(m=>m.EntityId==105040).Position;
Check(intent.Click(oldTarget)==CombatTestAttackClick.SelectOnly&&
    intent.Begin(oldTarget,oldPosition,oldPosition,choice,2,0,0,false,0),"original_click_intent_can_hold_old_life");
var replacementTarget=Projection(respawn).Target(105040)!;
var readyMovement=new AdventureMovementState{CharacterId=binding.CharacterId,CharacterGeneration=binding.CharacterGeneration,
    Session=binding.MovementSession,GsMap=105,ClientMap=10008,Saved=true,Moving=false,LastSequence=0,PositionRevision=1,
    Position=oldPosition,Destination=oldPosition,Code=""};
Check(intent.Poll(replacementTarget,oldPosition,readyMovement,2,true,false,false,true,1,out var newLifeDispatch)==CombatTestAttackPoll.Retired&&
    newLifeDispatch is null&&!intent.PendingAttack&&intent.Selected is null&&intent.RetirementReason=="attack_target_changed_or_lost","pending_old_life_retires_without_dispatch_on_new_generation");
intent.Click(oldTarget);
if(!intent.Begin(oldTarget,oldPosition,oldPosition,choice,2,0,0,false,0))throw new InvalidOperationException("intent_fixture_restart");
Check(intent.Poll(null,oldPosition,readyMovement,2,true,false,false,true,1,out var deathDispatch)==CombatTestAttackPoll.Retired&&
    deathDispatch is null&&!intent.PendingAttack&&intent.RetirementReason=="attack_target_changed_or_lost","pending_attack_retires_after_dead_selection_cleared");
Check(intent.Click(replacementTarget)==CombatTestAttackClick.SelectOnly&&!intent.PendingAttack,
    "replacement_first_click_selects_only_no_implicit_attack");
Console.WriteLine(JsonSerializer.Serialize(new{schema="combat-respawn-client-pure-v1",passed=true,checks=checks.Count,assertions=checks,
    syntheticFixtures=true,nativeExecuted=false,serverTimerExecuted=false}));

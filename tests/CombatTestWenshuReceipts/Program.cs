using Jianxia2.Client.Business;
using Jianxia2.Client.SkillVisual;
using Jianxia2.Shared;
using System.Text.Json;
using static Jianxia2.Client.QA.WenshuReceiptFixture;

// Synthetic complete Saved records using the actual Shared and receipt production.
// This executable requires narrow GS39 admission; no closed-gate PASS mode exists.
var labels=new List<string>();
void Check(bool value,string label){if(!value)throw new InvalidOperationException(label);labels.Add(label);Console.WriteLine("PASS WENSHU_RECEIPT "+label);}
void Refuse(string label,CombatTestReply r,CombatTestActionRequest? command=null)
{var gate=Fresh();Check(!gate.TryConsume(binding,r,command??Command(),out _),label);}
try
{
    foreach(int skill in new[]{35,36,39})foreach(var shape in new[]{("hit",false,false,false,false),("miss",true,false,false,false),("death",false,true,false,false),("retaliation",false,false,true,false),("miss_retaliation",true,false,true,false),("player_death",false,false,false,true),("miss_player_death",true,false,false,true)})
    {
        var gate=Fresh();var reply=Reply(skill,shape.Item2,shape.Item3,shape.Item4,shape.Item5);bool got=gate.TryConsume(binding,reply,Command(skill),out var batch);
        Check(got,$"admission_skill{skill}_{shape.Item1}");
        Check(gate.Watermark==reply.State!.Combat!.LastEventId,$"watermark_skill{skill}_{shape.Item1}");
        if(got)Check(batch.SkillId==skill&&batch.TargetGeneration==1&&batch.TargetDied==shape.Item3,$"batch_identity_skill{skill}_{shape.Item1}");
        Check(!gate.TryConsume(binding,reply,Command(skill),out _),$"duplicate_suppressed_skill{skill}_{shape.Item1}");
    }
    foreach(int skill in new[]{24,25,27,37,38,41,78,184})Refuse("still_unbound_"+skill,Reply(skill),Command(skill));
    var first=Fresh(false);Check(!first.TryConsume(binding,Reply(),Command(),out _)&&first.Watermark==4,"initial_read_does_not_animate39");
    var recovered=Fresh();Check(recovered.ObserveSnapshot(binding,Reply().State!)&&!recovered.TryConsume(binding,Reply(),Command(),out _)&&recovered.Watermark==4,"unknown_result_recovery_never_replays39");
    Refuse("read_has_no_39_cast",Reply() with{RequestOpcode=CombatTestOp.StateRequest},Command());
    Refuse("replay_has_no_39_cast",Reply() with{WasReplay=true});Refuse("unsaved_has_no_39_cast",Reply() with{Saved=false});Refuse("rejected_has_no_39_cast",Reply() with{Accepted=false});
    foreach(string action in new[]{"equip-item","use-potion","learn-all","grant-equipment"})Refuse("noncast_state_cannot_replay39_"+action,Reply(),Command() with{Action=action});
    Refuse("operation_mismatch",Reply(),Command() with{OperationId=new string('d',32)});Refuse("request_mismatch",Reply() with{RequestId=new string('d',32)});
    Refuse("old_target_generation",Reply(),Command() with{TargetGeneration=2});Refuse("old_target_revision",Reply(),Command() with{ExpectedTargetRevision=0});
    Refuse("old_actor_generation",Reply(),Command() with{Generation=2});Refuse("old_movement_session",Reply(),Command() with{MovementSession="old"});Refuse("old_combat_epoch",Reply(),Command() with{CombatEpoch=new string('d',32)});
    Refuse("rollback_actor_watermark",Reply(),Command() with{ExpectedActorRevision=0});Refuse("rollback_player_watermark",Reply(),Command() with{ExpectedPlayerRevision=0});Refuse("reply_actor_not_after_command",Reply(),Command() with{ExpectedActorRevision=2});
    var advanced=Fresh();var advancedReply=Reply() with{State=Reply().State! with{ActorRevision=4,PlayerRevision=5}};
    Check(advanced.TryConsume(binding,advancedReply,Command() with{ExpectedActorRevision=3,ExpectedPlayerRevision=4},out _),"independently_advanced_owner_watermarks_still_valid39");
    foreach(var stale in new[]{binding with{AuthenticationEpoch=2},binding with{ViewEpoch=2},binding with{CharacterId=11},binding with{CharacterGeneration=2},binding with{MovementSession="old"},binding with{MapEpoch="old"}})
    {var gate=Fresh();Check(!gate.TryConsume(stale,Reply(),Command(),out _)&&gate.Watermark==0,"old_binding_does_not_consume_current_"+labels.Count);}
    Refuse("wrong_event_skill",Change(Reply(),e=>e[1]=e[1] with{SkillId=38}));Refuse("wrong_event_level",Change(Reply(),e=>e[1]=e[1] with{SkillLevel=2}));
    Refuse("wrong_event_target",Change(Reply(),e=>e[2]=e[2] with{TargetId=105002}));Refuse("wrong_event_generation",Change(Reply(),e=>e[2]=e[2] with{TargetGeneration=2}));
    Refuse("gapped_event_group",Change(Reply(),e=>e[2]=e[2] with{EventId=9}));Refuse("duplicated_event_id",Change(Reply(),e=>e[2]=e[2] with{EventId=2}));
    Refuse("wrong_damage_receipt_arithmetic",Change(Reply(),e=>e[1]=e[1] with{Damage=26}));Refuse("wrong_server_event_time",Change(Reply(),e=>e[1]=e[1] with{ServerTimeMs=999}));
    Refuse("wrong_final_mana",Change(Reply(),e=>e[1]=e[1] with{ManaAfter=98}));Refuse("missing_hurt",Change(Reply(),e=>e[2]=e[2] with{Kind="Completed"}));
    Refuse("missing_completed",Change(Reply(),e=>e[^1]=e[^1] with{Kind="Hurt"}));Refuse("missing_lethal_death",Change(Reply(lethal:true),e=>e[3]=e[3] with{Kind="Hurt"}));
    Refuse("unknown_extra_phase",Change(Reply(),e=>e[2]=e[2] with{Kind="RageRecovered"}));
    Console.WriteLine(JsonSerializer.Serialize(new{passed=true,checks=labels.Count,assertions=labels,expected39Enabled=true,scope="synthetic_saved_single_impact39_receipt_extension",realHost=false,visualExecution=false}));return 0;
}
catch(Exception e){Console.WriteLine(JsonSerializer.Serialize(new{passed=false,error=e.ToString(),checks=labels.Count,assertions=labels,expected39Enabled=true}));return 1;}

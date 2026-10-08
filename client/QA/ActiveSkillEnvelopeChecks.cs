using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.Client.Business;
using Jianxia2.Client.SkillVisual;
using Jianxia2.Shared;
namespace Jianxia2.Client.QA;

// Pure hostile-input parser checks. Never injected into BusinessMain or a live connection.
internal static class ActiveSkillEnvelopeChecks
{
    internal static void Run(string output)
    {
        var cases=new List<string>();void Check(bool ok,string name){if(!ok)throw new InvalidOperationException(name);cases.Add(name);}
        bool Parse(ActiveSkillState s)=>ActiveSkillEnvelope.TryRead(new(ActiveSkillOp.State,WireJson.Encode(s)),out _,out _);
        var disabled=new ActiveSkillState{RequestId="status",CharacterId=1,Generation=1,Saved=true,Code="active_skill_not_enabled"};
        Check(Parse(disabled),"legitimate_service_disabled_zero_clock_and_sequence");
        var cast=new ActiveSkillEvent(1,"35-1-1-1","Cast",35,35,1,11069,1,1,3500000001,1,2,"casting",0,0,120,120,10,9,0,0,0,ActiveSkillVisualAdapter.Contract);
        var target=new ActiveSkillTarget(3500000001,1,1,10001,120,120,"alive",new(3,0,0),0,0,0);
        var state=new ActiveSkillState{CharacterId=1,Generation=1,RequestId="status",Revision=2,PlayerRevision=2,Enabled=true,IsolatedQaProfile=true,Saved=true,CompatibilityPolicy=ActiveSkillVisualAdapter.Contract,Provenance="explicit isolated test fixture",Hp=100,MaxHp=100,Gas=9,MaxGas=10,SkillId=35,SkillLevel=1,NextCastSequence=2,PendingCastId=cast.CastId,PendingImpactAtMs=400,LastEventId=1,Target=target,Events=[cast]};
        Check(Parse(state),"valid_epoch_zero_enabled_cast_snapshot");
        Check(!Parse(state with{Events=[cast,cast with{EventId=2}],LastEventId=2}),"duplicate_pending_cast_context_rejected");
        Check(!Parse(state with{PendingImpactAtMs=401}),"pending_deadline_contract_mismatch_rejected");
        Check(!Parse(state with{PendingCastId=""}),"pending_id_deadline_inconsistency_rejected");
        Check(Parse(state with{Saved=false}),"unsaved_authoritative_snapshot_remains_displayable");
        Check(!Parse(state with{NextCastSequence=0}),"enabled_zero_sequence_rejected");
        Check(!Parse(state with{CompatibilityPolicy="native-identical"}),"false_identity_contract_rejected");
        Check(!Parse(state with{Events=[cast with{Kind="Damage",Damage=999,HpBefore=120,HpAfter=0,Lifecycle="hp-zero"}]}),"damage_exceeds_current_hp_cap_rejected");
        Check(!Parse(state with{MaxGas=11}),"wrong_finite_rage_domain_rejected");
        Check(!Parse(state with{Target=target with{ModelResource=10013}}),"wrong_original_target_model_rejected");
        Check(!Parse(state with{Target=target with{Hp=0,Lifecycle="alive"}}),"dead_hp_alive_lifecycle_conflict_rejected");
        Check(!Parse(state with{Events=[cast with{StageSkillId=177}]}),"unmapped_child_stage_rejected");
        Check(!Parse(state with{Events=[cast with{SourcePresentationId=11046}]}),"wrong_unity_source_rejected");
        Check(!Parse(state with{Events=[cast with{TargetGeneration=2}]}),"event_target_generation_mismatch_rejected");
        Check(!Parse(state with{Events=[cast,cast]}),"duplicate_event_id_rejected");
        Check(!Parse(state with{Events=[cast with{EventId=2}]}),"future_event_above_state_cursor_rejected");
        Check(!Parse(state with{Events=[cast with{Kind="Hurt",Damage=49,HpBefore=120,HpAfter=72,Lifecycle="alive"}]}),"hurt_numeric_result_mismatch_rejected");
        Check(!Parse(state with{Events=[cast with{Kind="Death",Damage=0,HpBefore=1,HpAfter=1,Lifecycle="dead"}]}),"death_without_terminal_zero_rejected");
        Check(!ActiveSkillEnvelope.Follows(state with{CharacterId=2},state,1,1),"foreign_character_follow_rejected");
        Check(!ActiveSkillEnvelope.Follows(state with{Generation=2},state,1,1),"foreign_generation_follow_rejected");
        Check(!ActiveSkillEnvelope.Follows(state with{Revision=1},state,1,1),"stale_revision_follow_rejected");
        Check(!ActiveSkillEnvelope.Follows(state with{Gas=8},state,1,1),"same_revision_gas_rewrite_rejected");
        Check(!ActiveSkillEnvelope.Follows(state with{CooldownUntilMs=1400},state,1,1),"same_revision_cooldown_rewrite_rejected");
        Check(!ActiveSkillEnvelope.Follows(state with{Revision=3,CooldownUntilMs=1399},state with{CooldownUntilMs=1400},1,1),"new_revision_shortened_cooldown_rejected");
        string valid=Encoding.UTF8.GetString(WireJson.Encode(state));
        foreach(string bad in new[]{"null","[]","{}","{",valid.Replace("\"revision\":2","\"revision\":2,\"revision\":2"),valid.Replace("\"version\":1,", "\"unexpected\":true,\"version\":1,"),valid.Replace("\"stageSkillId\":35,", ""),valid.Replace("\"targetId\":3500000001","\"targetId\":9999999999999999999999999")})
            Check(!ActiveSkillEnvelope.TryRead(new(ActiveSkillOp.State,Encoding.UTF8.GetBytes(bad)),out _,out _),"malformed_exact_shape_"+cases.Count);
        Check(!Parse(state with{Target=target with{FetterCount=33,StateFlags=2,FetterDeadlineMs=2000}}),"primary_target_fetter_limit32_preserved");
        Check(!Parse(state with{Events=[cast with{FetterCount=33,StateFlags=2,FetterDeadlineMs=2000}]}),"primary_event_fetter_limit32_preserved");
        RunWhole(Check,Parse);
        string? authorityFixture=Environment.GetEnvironmentVariable("ACTIVE_SKILL_AUTHORITY_FIXTURE");
        if(!string.IsNullOrEmpty(authorityFixture))
        {
            Check(ActiveSkillEnvelope.TryRead(new(ActiveSkillOp.State,File.ReadAllBytes(authorityFixture)),out var authority,out _)&&authority is{Enabled:true,Target.FetterCount:>32}&&ActiveSkillEnvelope.Whole(authority.CompatibilityPolicy),"actual_host_high_stack_whole_snapshot_admitted_cross_end");
        }
        File.WriteAllText(Path.Combine(output,"envelope-pure-report.json"),JsonSerializer.Serialize(new{success=true,count=cases.Count,cases,scope="Pure parser tests with explicit synthetic fixtures; no BusinessMain.Handle injection and no real-server or render claim"},new JsonSerializerOptions{WriteIndented=true}));
    }
    private static void RunWhole(Action<bool,string> check,Func<ActiveSkillState,bool> parse)
    {
        const string castId="35-1-1-1";
        var cast=new ActiveSkillEvent(1,castId,"Cast",35,35,7,11069,1,1,3500000001,1,2,"casting",100,0,1000,1000,10,9,0,0,0,ActiveSkillVisualAdapter.WholeContract);
        ActiveSkillEvent Impact(long id,string kind,int slot,int before,int after,int stage=35)=>cast with
        {EventId=id,Kind=kind,StageSkillId=stage,SourcePresentationId=stage==35?11069:0,StageSlot=slot,ImpactId=$"{castId}:{slot}",Lifecycle=after==0?"hp-zero":"alive",ServerTimeMs=500+id,Damage=before-after,HpBefore=before,HpAfter=after};
        var first=Impact(2,"Damage",1,1000,950);var firstHurt=first with{EventId=3,Kind="Hurt"};
        var second=Impact(4,"Damage",2,950,900);var secondHurt=second with{EventId=5,Kind="Hurt"};
        var dispatch=Impact(6,"StageDispatched",3,900,900,177) with{SkillLevel=3};
        var child=Impact(7,"Damage",3,900,850,177) with{SkillLevel=3};var childHurt=child with{EventId=8,Kind="Hurt"};
        var completed=cast with{EventId=9,Kind="Completed",Lifecycle="completed",ServerTimeMs=1200,HpBefore=850,HpAfter=850,TerminalReason="resolved"};
        var target=new ActiveSkillTarget(3500000001,1,1,10001,900,1000,"alive",new(3,0,0),0,0,0);
        var state=new ActiveSkillState{CharacterId=1,Generation=1,RequestId="whole",Revision=2,PlayerRevision=2,Enabled=true,IsolatedQaProfile=true,Saved=true,CompatibilityPolicy=ActiveSkillVisualAdapter.WholeContract,Provenance="explicit isolated whole-cast synthetic fixture",Hp=100,MaxHp=100,Gas=9,MaxGas=10,SkillId=35,SkillLevel=7,NextCastSequence=2,PendingCastId=castId,PendingImpactAtMs=1100,LastEventId=6,Target=target,Events=[cast,first,firstHurt,second,secondHurt,dispatch]};
        check(parse(state),"whole_pending_after_two_main_impacts_and_child_dispatch");
        foreach(int count in new[]{33,96,97})
        {
            check(parse(state with{Target=target with{FetterCount=count,StateFlags=2,FetterDeadlineMs=60000}})==(count<=96),$"whole_target_fetter_{count}_finite_domain");
            check(parse(state with{Events=state.Events.Select(e=>e with{FetterCount=count,StateFlags=2,FetterDeadlineMs=60000}).ToArray()})==(count<=96),$"whole_event_fetter_{count}_finite_domain");
        }
        check(parse(state with{PendingImpactAtMs=1600}),"whole_pending_uses_next_slot_deadline_not_initial_400ms");
        check(!parse(state with{Events=[cast,first,firstHurt,second with{ImpactId=first.ImpactId},secondHurt,dispatch]}),"whole_duplicate_main_impact_id_rejected");
        check(!parse(state with{Events=[cast,first,firstHurt,second,secondHurt,dispatch with{SourcePresentationId=11069}]}),"whole_child_cannot_clone_main_presentation_id");
        check(!parse(state with{SkillLevel=8}),"whole_level_outside_seven_level_domain_rejected");
        check(!parse(state with{Target=target with{MaxHp=10001}}),"whole_target_hp_above_finite_domain_rejected");
        check(!parse(state with{Events=[cast,first,firstHurt,second,secondHurt,dispatch with{ImpactId="arbitrary"}]}),"whole_child_slot_identity_required");
        check(parse(state with{Target=target with{Hp=850},PendingCastId="",PendingImpactAtMs=0,LastEventId=9,Events=[cast,first,firstHurt,second,secondHurt,dispatch,child,childHurt,completed]}),"whole_child_dispatch_level_can_differ_from_root_admission_level");
        check(parse(state with{Target=target with{Lifecycle="despawned"},PendingCastId="",PendingImpactAtMs=0}),"whole_positive_hp_despawned_target_snapshot");
        check(!parse(state with{Target=target with{Lifecycle="despawned"}}),"whole_despawned_target_cannot_remain_pending");
        var receipts=new ActiveSkillEventReceipts();int hp=1000;
        check(receipts.TryAdmit(cast,ref hp,true),"whole_live_cast_admitted_once");
        check(receipts.TryAdmit(first,ref hp)&&receipts.TryAdmit(firstHurt,ref hp)&&hp==950,"whole_damage_hurt_pair_subtracts_once");
        check(!receipts.TryAdmit(second with{HpBefore=1000,HpAfter=950},ref hp)&&hp==950,"whole_later_packet_damage_requires_running_hp");
        check(receipts.TryAdmit(second,ref hp)&&receipts.TryAdmit(secondHurt,ref hp)&&hp==900,"whole_two_main_pairs_in_one_packet");
        check(!receipts.TryAdmit(child,ref hp),"whole_child_damage_requires_dispatch");
        check(receipts.TryAdmit(dispatch,ref hp)&&receipts.TryAdmit(child,ref hp),"whole_child_dispatch_then_real_damage");
        check(!receipts.TryAdmit(childHurt with{ImpactId=first.ImpactId},ref hp),"whole_hurt_must_match_exact_impact_id");
        check(receipts.TryAdmit(childHurt,ref hp)&&hp==850&&receipts.TryAdmit(completed,ref hp),"whole_child_hurt_and_one_terminal_complete");
        check(!receipts.TryAdmit(completed with{EventId=10},ref hp),"whole_duplicate_completion_rejected");
        check(!receipts.TryAdmit(second with{EventId=11},ref hp),"whole_late_damage_after_completion_rejected");
        var resumed=new ActiveSkillEventReceipts();hp=900;
        check(resumed.SeedPending(state)&&resumed.TryAdmit(child,ref hp)&&resumed.TryAdmit(childHurt,ref hp)&&hp==850,"whole_pending_receipts_seed_history_then_accept_only_future_impact");
        check(!resumed.TryAdmit(first,ref hp),"whole_historical_impact_cannot_reenter_live_receipts");
        var lethal=child with{Damage=900,HpAfter=0,Lifecycle="hp-zero"};var lethalHurt=lethal with{EventId=8,Kind="Hurt"};
        var death=lethal with{EventId=9,Kind="Death",Damage=0,HpBefore=0,Lifecycle="dead"};
        resumed=new ActiveSkillEventReceipts();hp=900;
        check(resumed.SeedPending(state)&&resumed.TryAdmit(lethal,ref hp)&&resumed.TryAdmit(lethalHurt,ref hp),"whole_latest_child_lethal_pair");
        check(!resumed.TryAdmit(death with{ImpactId=first.ImpactId,StageSkillId=35},ref hp),"whole_death_cannot_bind_old_main_hit");
        check(resumed.TryAdmit(death,ref hp),"whole_death_binds_latest_lethal_impact");
        var miss=first with{Kind="Miss",Damage=0,HpAfter=1000};var missedDispatch=dispatch with{HpBefore=1000,HpAfter=1000};
        receipts=new ActiveSkillEventReceipts();hp=1000;
        check(receipts.TryAdmit(cast,ref hp,true)&&receipts.TryAdmit(miss,ref hp)&&receipts.TryAdmit(missedDispatch,ref hp),"whole_main_miss_does_not_end_cast_or_block_child");
    }

}

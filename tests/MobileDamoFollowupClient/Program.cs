using System.Reflection;
using System.Net;
using System.Net.Sockets;
using Jianxia2.Shared;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.MobileAttributeProtocol;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.Client.SkillVisual;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual.Tumo;
using Wire = Jianxia2.Shared.Packet;
using Mobile = Jianxia2.MobileWorldProtocol.Packet;
FixtureThread.Run(async () =>
{
int checks=0;
void Check(bool ok,string label){if(!ok)throw new Exception("FAIL "+label);checks++;Console.WriteLine("PASS "+label);}
void Reject(Action action,string code,string label){bool caught=false;try{action();}catch(Exception e)when(e is InvalidDataException or ArgumentException){caught=e.Message==code;}Check(caught,label);}
if (Environment.GetEnvironmentVariable("JIANXIA_CAMP_EXPANSION_PROBE") == "1")
{
    Check(MobileBladeEnduranceCampContract.CatalogVersion==2 && MobileBladeEnduranceCampContract.TargetCatalog.Count==28 && MobileBladeEnduranceCampContract.MaximumTargets==29,"expanded_exact_version2_catalog28_plus_original");
    await using var expanded=await Harness.Create(camp:true);expanded.Ready();expanded.ReceiveMp(100);expanded.EnableBasic();expanded.EnableBladeBasic();
    var all=expanded.Scope.Entries.Where(e=>MobileBladeEnduranceCampContract.IsTarget(e.Guid.Uid)).OrderBy(e=>e.Guid.Uid).ToArray();
    Check(all.Length==29&&all.Select(e=>e.Guid.Uid).Distinct().Count()==29&&all.All(e=>expanded.Client.IsBladeRootEnduranceTarget(e)&&expanded.Scope.Project(e).MaximumHealth64==1440),"expanded29_admitted_current_selectable_with1440");
    Check(!expanded.Client.CanUseBladeRootField&&!expanded.Scope.AllowPathMotion&&!expanded.Scope.AllowCombatWander&&MobileBladeEnduranceCampContract.TargetCatalog.All(d=>!expanded.Scope.AllowsBladeEnemyChase(ObjGuid.Create(d.SpawnId,10))),"expanded_keeps_menu25_passive_no_new_AI");
    foreach(var target in all)
    {
        var p=expanded.Scope.Project(target).Position;expanded.PlaceHero(new(p.X-.5f,0,p.Z));
        Check(expanded.Client.CanCastBladeRootBasicAttack(target)&&expanded.Client.CanCastBladeRootEndurance(target,1038),"expanded_target_ordinary_and_representative_skill_"+target.Guid.Uid);
    }
    var last=all[^1];var lp=expanded.Scope.Project(last).Position;expanded.PlaceHero(new(lp.X-.5f,0,lp.Z));var cast=await expanded.Cast(1038,last);
    Check(cast.Target==last.Guid,"expanded_last_catalog_target_serializes_exact187_target");
    Check(!MobileBladeEnduranceCampContract.IsTargetsShapeValid(all.Skip(1).Select(e=>new MobileBladeRootFieldTarget(e.Guid.Uid,1)).Append(new(99999,1)).ToArray()),"expanded_rejects_arbitrary_extra_UID");
    var login=(AuthRequest)expanded.Call("PrepareTumoDemoAuthentication",Op.AuthLogin,new AuthRequest())!;
    var resume=(ResumeRequest)expanded.Call("PrepareTumoDemoAuthentication",Op.AuthResume,new ResumeRequest())!;
    Check(login.BladeRootEnduranceCamp&&resume.BladeRootEnduranceCamp&&login.BladeRootEnduranceCampVersion==2&&resume.BladeRootEnduranceCampVersion==2,"expanded_login_resume_request_catalog2");
    await using var negotiation=await Harness.Create();
    Reject(()=>negotiation.Call("AcceptTumoDemoAuthentication",new AuthResult{BladeRootEnduranceAccepted=true,BladeRootEnduranceCampAccepted=true}),"blade_endurance_camp_catalog_version","expanded_rejects_old_bool_only_camp_server");
    Reject(()=>negotiation.Call("AcceptTumoDemoAuthentication",new AuthResult{BladeRootEnduranceAccepted=true,BladeRootEnduranceCampAccepted=true,BladeRootEnduranceCampVersion=3}),"blade_endurance_camp_catalog_version","expanded_rejects_unknown_catalog_version");
    Reject(()=>negotiation.Call("AcceptTumoDemoAuthentication",new AuthResult{BladeRootEnduranceAccepted=true,BladeRootEnduranceCampVersion=2}),"blade_endurance_camp_catalog_version","expanded_rejects_version_without_acceptance");
    negotiation.Call("AcceptTumoDemoAuthentication",new AuthResult{BladeRootEnduranceAccepted=true});
    Check(!negotiation.Client.CanUseBladeRootEnduranceCamp,"expanded_no_camp_acceptance_keeps_legacy_single_target_mode");
    negotiation.Call("AcceptTumoDemoAuthentication",new AuthResult{BladeRootEnduranceAccepted=true,BladeRootEnduranceCampAccepted=true,BladeRootEnduranceCampVersion=2});
    Check(negotiation.Client.CanUseBladeRootEnduranceCamp,"expanded_exact2_acceptance_admitted");
    Console.WriteLine("CAMP_EXPANSION_FINALPASS "+checks);return;
}

await using var h=await Harness.Create();
Check(h.Client.BladeTargetLocallyInRange(h.Target) is null&&!h.Client.TryCastBladeRootEndurance(h.Target,11041)&&h.IssuedSerial==0&&!h.PacketWaiting,"range_unknown_before_current_state_never_submits");
h.Ready();h.PlaceHero(default);
Check(h.Client.IsBladeRootEnduranceTarget(h.Target)&&h.Client.BladeTargetLocallyInRange(h.Target)==false,"far_current_target_stays_selectable_but_out_of_local_range");
Check(h.StateValue.Definitions.All(d=>!h.Client.CanCastBladeRootEndurance(h.Target,d.DisplaySkillId)&&!h.Client.TryCastBladeRootEndurance(h.Target,d.DisplaySkillId))&&h.IssuedSerial==0&&!h.Client.BladeRootEndurancePending&&!h.PacketWaiting,"all_current_far_requests_send_no187_or_pending_root");
Check(h.Client.Presentation.CurrentMp==100&&h.Client.BladeRootEnduranceEvents.Count==0,"local_range_denial_does_not_spend_or_render");
var nearMethod=typeof(MobileBootstrapClient).GetMethod("BladeTargetWithinLocalRange",BindingFlags.Static|BindingFlags.NonPublic)!;
bool LocalNear(Vector3f a,Vector3f b)=>(bool)nearMethod.Invoke(null,new object[]{a,b})!;
bool HostNearOracle(Vector3f a,Vector3f b){double x=a.X-b.X,z=a.Z-b.Z;return double.IsFinite(x)&&double.IsFinite(z)&&Math.Abs(a.Y-b.Y)<1&&x*x+z*z<=1.2*1.2;}
var ranges=new (Vector3f A,Vector3f B)[]{(default,default),(default,new(MathF.BitDecrement(1.2f),0,0)),(default,new(1.2f,0,0)),(default,new(0.9f,0,0.9f)),(default,new(0.5f,MathF.BitDecrement(1f),0)),(default,new(0.5f,1,0)),(default,new(0.5f,-1,0)),(default,new(float.NaN,0,0)),(default,new(0,float.PositiveInfinity,0)),(new(float.MaxValue,0,0),new(-float.MaxValue,0,0))};
Check(ranges.All(v=>LocalNear(v.A,v.B)==HostNearOracle(v.A,v.B)),"local_geometry_matches_pinned_Host_float32_XZ_strictY_expression");
Check(LocalNear(default,new(MathF.BitDecrement(1.2f),0,0))&&!LocalNear(default,new(1.2f,0,0)),"float32_values_bracketing_double1_2_boundary");
Check(LocalNear(default,new(0.5f,MathF.BitDecrement(1f),0))&&!LocalNear(default,new(0.5f,1,0))&&!LocalNear(default,new(0.5f,-1,0)),"height_strict_one_not_3d_sphere");
h.PlaceNearTarget();
Check(h.Client.BladeTargetLocallyInRange(h.Target)==true&&h.StateValue.Definitions.Take(7).All(d=>h.Client.CanCastBladeRootEndurance(h.Target,d.DisplaySkillId)),"near_current_idle_target_opens_existing_seven_gates");
var waitingWrite=new TaskCompletionSource();h.Field("_movementTail",waitingWrite.Task);
Check(h.Client.BladeTargetLocallyInRange(h.Target) is null&&!h.Client.TryCastBladeRootEndurance(h.Target,11041)&&h.IssuedSerial==0&&!h.PacketWaiting,"unfinished_movement_writer_is_unknown_and_sends_nothing");
h.Field("_movementTail",Task.CompletedTask);
var retiredTarget=h.Target;h.Recreate();
Check(h.Client.BladeTargetLocallyInRange(retiredTarget) is null&&h.Client.BladeTargetLocallyInRange(h.Target) is null&&!h.Client.TryCastBladeRootEndurance(h.Target,11041),"83_new82_requires_fresh_exact_target_binding");
h.Ready();
Check(h.Client.BladeTargetLocallyInRange(h.Target)==true&&h.IssuedSerial==0&&!h.PacketWaiting,"fresh_new_creation_restores_preflight_without_autocast");
Check(MobileBladeRootCombatContract.ActionCatalogVersion==18&&MobileBladeRootCombatContract.IsCatalogShapeValid(h.StateValue.Definitions),"catalog18_thirteen_definitions_two_closed_followups");
Check(h.Wuchang.Followup==new MobileBladeFollowupDefinition(1910,1,11,"NEW-wuchang1910-after-first-impact-core11-v1")&&MobileBladeRootCombatContract.ExpectedImpactCount(h.Wuchang)==2,"only_exact_1910_L1_core11_policy_grants_second_impact");
Check(!MobileBladeRootCombatContract.IsDefinitionShapeValid(h.Wuchang with{Followup=null})&&!MobileBladeRootCombatContract.IsDefinitionShapeValid(h.Wuchang with{Followup=h.Wuchang.Followup! with{DelayAcceptedCoreFrames=10}})&&!MobileBladeRootCombatContract.IsDefinitionShapeValid(h.Wuchang with{Followup=h.Wuchang.Followup! with{SourceSkillId=172}}),"no_missing_shortened_or_other_child_plan");
Check(h.StateValue.Definitions.Take(5).All(d=>d.Followup is null&&MobileBladeRootCombatContract.ExpectedImpactCount(d)==1)&&!MobileBladeRootCombatContract.IsDefinitionShapeValid(h.Zhanmo with{Followup=h.Wuchang.Followup}),"old_five_keep_single_impact");
var demo=h.Tumo with{DefinitionId=MobileBladeActionContract.TumoDefinitionId,Cooldown=null,Requirement=null};Check(MobileBladeActionContract.IsDefinitionShapeValid(demo)&&!MobileBladeActionContract.IsDefinitionShapeValid(demo with{Followup=h.Wuchang.Followup}),"demo22_cannot_acquire_followup");
Check(h.Damo.Followup==new MobileBladeFollowupDefinition(172,1,18,"NEW-damo172-after-first-impact-core18-v1")&&MobileBladeRootCombatContract.ExpectedImpactCount(h.Damo)==2,"damo172_core18_plan_preserved");
Check(!MobileBladeRootCombatContract.IsDefinitionShapeValid(h.Wuchang with{Followup=h.Damo.Followup})&&!MobileBladeRootCombatContract.IsDefinitionShapeValid(h.Damo with{Followup=h.Wuchang.Followup}),"two_closed_parent_child_plans_cannot_be_swapped");
Check(MobileDachengPassiveContract.IsGrantValid(h.StateValue.DachengPassive),"current_fresh_catalog_retains_exact_dacheng_grant");
Reject(()=>h.PublishState(h.StateValue with{StateSequence=2,ActionCatalogVersion=17}),"mobile_tumo_demo_state_domain","old_catalog17_rejected");
Check(h.StateValue.Definitions.Select(d=>h.Client.BladeCooldownFor(d.DisplaySkillId)).All(c=>c is{Known:true,ClockValid:true,RemainingMs:0})&&h.Client.BladeCooldownFor(99999)==default,"all_current_deadline_rows_not_guessed_from_stage_duration");
Check(!MobileBladeActionContract.IsDefinitionShapeValid(demo with{Cooldown=h.Tumo.Cooldown}),"demo22_cannot_acquire_root_cooldown_policy");
var cooldownShape=typeof(MobileBootstrapClient).GetMethod("TumoCooldownStateShapeValid",BindingFlags.Static|BindingFlags.NonPublic)!;
bool DemoCooldownShape(MobileTumoDemoState state)=>(bool)cooldownShape.Invoke(null,new object[]{state,false})!;
var demoState=h.StateValue with{Definitions=[demo],Cooldowns=null,CooldownClockValid=null};
Check(DemoCooldownShape(demoState)&&!DemoCooldownShape(demoState with{Status="clock_unavailable"})&&!DemoCooldownShape(demoState with{Definitions=null!}),"active_and_retired_demo_reject_root_clock_status_and_null_definitions");
Reject(()=>h.PublishState(h.StateValue with{StateSequence=h.StateValue.StateSequence+1,Cooldowns=null}),"mobile_tumo_demo_state_domain","missing_deadline_rows_fail_closed");
Reject(()=>h.PublishState(h.StateValue with{StateSequence=h.StateValue.StateSequence+1,CooldownClockValid=null}),"mobile_tumo_demo_state_domain","missing_clock_validity_fail_closed");
Reject(()=>h.PublishState(h.StateValue with{StateSequence=h.StateValue.StateSequence+1,ServerTimeMs=-1}),"mobile_tumo_demo_state_domain","negative_server_time_fails_closed");
Reject(()=>h.PublishState(h.StateValue with{StateSequence=h.StateValue.StateSequence+1,Cooldowns=h.Deadlines(11041,-1)}),"mobile_tumo_demo_state_domain","negative_deadline_fails_closed");
Reject(()=>h.PublishState(h.StateValue with{StateSequence=h.StateValue.StateSequence+1,Cooldowns=h.Deadlines(11041,8101)}),"mobile_tumo_demo_state_domain","valid_clock_remaining_cannot_exceed_exact_duration");
var cooling=h.StateValue with{StateSequence=h.StateValue.StateSequence+1,Cooldowns=h.Deadlines(11041,8100)};h.PublishState(cooling);
Check(h.Client.BladeCooldownFor(11041) is{Known:true,ClockValid:true,RemainingMs:8000,DurationMs:8000}&&!h.Client.CanCastBladeRootEndurance(h.Target,11041)&&h.Client.CanCastBladeRootEndurance(h.Target,1038),"cooldown_gates_selected_definition_only");
Check(!h.Client.TryCastBladeRootEndurance(h.Target,11041)&&h.IssuedSerial==0&&!h.PacketWaiting&&!h.Client.BladeRootEndurancePending,"early_local_cast_creates_no_packet_serial_or_root");
h.ClockMs=1000;Check(h.Client.BladeCooldownFor(11041).RemainingMs==7000,"local_monotonic_elapsed_projects_server_deadline");
h.ReplayState(cooling);h.PublishState(cooling with{StateSequence=cooling.StateSequence+1});
Check(h.Client.BladeCooldownFor(11041).RemainingMs==7000,"replay_and_equal_server_sample_do_not_restart_countdown");
h.PublishState(h.StateValue with{StateSequence=h.StateValue.StateSequence+1,ServerTimeMs=1100});h.ClockMs=500;
Check(h.Client.BladeCooldownFor(11041).RemainingMs==7000,"local_clock_regression_does_not_undo_elapsed");
h.ClockMs=1500;Check(h.Client.BladeCooldownFor(11041).RemainingMs==6500,"local_clock_resumes_from_high_water");
h.PublishState(h.StateValue with{StateSequence=h.StateValue.StateSequence+1,ServerTimeMs=1000});
Check(h.Client.BladeCooldownFor(11041) is{ClockValid:true,RemainingMs:7100},"new_sequence_UTC_rollback_reanchors_even_when_clock_valid");
Reject(()=>h.PublishState(h.StateValue with{StateSequence=h.StateValue.StateSequence+1,Cooldowns=h.Deadlines(11041,8000)}),"mobile_blade_cooldown_deadline_regression","same_scope_deadline_cannot_be_erased_or_shortened");
h.ReplayState(cooling);Check(h.Client.BladeCooldownFor(11041).RemainingMs==7100,"old_sequence_cannot_reanchor_or_shorten");
h.PublishState(h.StateValue with{StateSequence=h.StateValue.StateSequence+1,ServerTimeMs=0,CooldownClockValid=false,Status="clock_unavailable",Available=false});h.ClockMs=100000;
Check(h.Client.BladeCooldownFor(11041) is{Known:true,ClockValid:false}&&!h.Client.CanCastBladeRootEndurance(h.Target,11041)&&!h.Client.CanCastBladeRootEndurance(h.Target,1038),"clock_invalid_blocks_all_even_after_local_countdown_expires");
Reject(()=>h.PublishState(h.StateValue with{StateSequence=h.StateValue.StateSequence+1,Status="ready",Available=true}),"mobile_tumo_demo_state_domain","invalid_clock_cannot_claim_available");
h.PublishState(h.StateValue with{StateSequence=h.StateValue.StateSequence+1,ServerTimeMs=8100,CooldownClockValid=true,Status="ready",Available=true});
Check(h.Client.BladeCooldownFor(11041) is{ClockValid:true,RemainingMs:0}&&h.IssuedSerial==0&&!h.PacketWaiting,"fresh_server_expiry_opens_precheck_without_auto_submit");
var first=await h.Cast(11041);Check(first.SpellId==11041&&first.SpellSerial>0,"actual187_remains_explicit_parent11041");h.Accept(first);h.CastStage(first);
var w1=h.Witness(first,2,200,1440,1240);var w2=h.Witness(first,2,200,1245,1045,2);
h.PublishState(h.PendingState(w1) with{RootImpact=null,Cooldowns=h.Deadlines(11041,16100)});
Reject(()=>h.Publish(w2),"mobile_blade_root_impact_witness","ordinal2_cannot_arrive_before_consumed1");
Reject(()=>h.Stop(first),"mobile_blade_root_stop_before_hurt","normal197_requires_impact_plan");
h.Publish(w1);h.Hurt(w1,first);var e1=h.Client.BladeRootEnduranceEvents[^1];
Check(e1.ImpactOrdinal==1&&e1.Damage==200&&h.Client.CurrentBladeRootEnduranceEvent(e1),"first_exact176_event_current");
Reject(()=>h.Hurt(w1,first),"mobile_blade_root_hurt_without_witness","duplicate_first176_rejected");
Reject(()=>h.Stop(first),"mobile_blade_root_stop_before_hurt","first_nonlethal_cannot_complete_two_impact_plan");
Reject(()=>h.Publish(w1),"mobile_blade_root_impact_witness","repeated_ordinal1_witness_rejected");
Reject(()=>h.Publish(w2 with{CastInstance=w2.CastInstance+1}),"mobile_blade_action_pending_definition","second_witness_cannot_change_accepted_instance");
h.ClockMs+=250;h.Publish(w2);Check(h.Client.BladeCooldownFor(11041).RemainingMs==7750,"followup_witness_does_not_restart_parent_deadline");Reject(()=>h.Hurt(w2 with{Damage=199},first),"mobile_blade_root_hurt_without_witness","second176_must_match_its_armed_witness");h.Hurt(w2,first);var e2=h.Client.BladeRootEnduranceEvents[^1];
Reject(()=>h.Hurt(w2,first),"mobile_blade_root_hurt_without_witness","duplicate_second176_rejected");
Check(e2.ImpactOrdinal==2&&e2.Damage==e1.Damage&&e2.Sequence>e1.Sequence&&h.Client.CurrentBladeRootEnduranceEvent(e1)&&h.Client.CurrentBladeRootEnduranceEvent(e2),"equal_damage_two_events_not_deduplicated_and_regeneration_gap_allowed");
Check(h.Client.BladeRootEnduranceEvents.Count(e=>e.Kind==MobileTumoDemoEventKind.Cast)==1&&h.Client.BladeRootEnduranceEvents.Where(e=>e.Kind==MobileTumoDemoEventKind.Hurt).All(e=>e.CastSerial==first.SpellSerial&&e.SkillId==11041&&e.Definition.Followup==h.Wuchang.Followup),"one195_one_parent_root_two_admitted_hurts");
Reject(()=>h.Publish(w2 with{Ordinal=3}),"mobile_tumo_demo_state_domain","ordinal3_never_admitted");h.Stop(first);h.Ready();
Check(h.Client.BladeCooldownFor(11041).RemainingMs==7750&&!h.Client.TryCastBladeRootEndurance(h.Target,11041)&&h.Client.CanCastBladeRootEndurance(h.Target,1038),"normal197_does_not_end_parent_cooldown_or_block_other_skill");
h.PublishState(h.StateValue with{StateSequence=h.StateValue.StateSequence+1,ServerTimeMs=16100});
var old=await h.Cast(11036);h.Accept(old);h.CastStage(old);var one=h.Witness(old,2,180,1440,1260);
Reject(()=>h.Publish(one with{Ordinal=2}),"mobile_tumo_demo_state_domain","old_five_cannot_gain_ordinal2");h.Publish(one);h.Hurt(one,old);h.Stop(old);h.Ready();Check(!h.Client.BladeRootEndurancePending,"old_single_plan_still_completes_after_one");
var damo=await h.Cast(11038);h.Accept(damo);var damoGoPosition=new Vector3f(3.25f,.625f,-4.5f);h.CastStage(damo,damoGoPosition);
Check(h.Client.BladeRootEnduranceEvents[^1] is {Kind:MobileTumoDemoEventKind.Cast} damoStage && damoStage.TargetPosition==damoGoPosition && damoStage.TargetPosition!=damo.TargetPosition && damoStage.TargetPosition!=damoStage.Position,"owner195_preserves_exact_wire_target_not_request_actor_or_snapshot");
var d1=h.Witness(damo,2,40,1440,1400);var d2=h.Witness(damo,2,40,1401,1361,2);
h.Publish(d1);h.Hurt(d1,damo);
Check(h.Client.BladeRootEnduranceEvents[^1].TargetPosition is null,"owner176_has_no_fabricated_target_position");
Reject(()=>h.Stop(damo),"mobile_blade_root_stop_before_hurt","damo_still_requires_its_second_impact");
h.Publish(d2);h.Hurt(d2,damo);h.Stop(damo);h.Ready();
var damoHurts=h.Client.BladeRootEnduranceEvents.Where(e=>e.Kind==MobileTumoDemoEventKind.Hurt&&e.CastSerial==damo.SpellSerial).ToArray();
Check(damoHurts.Length==2&&damoHurts.Select(e=>e.ImpactOrdinal).SequenceEqual(new[]{1,2})&&damoHurts.All(e=>e.SkillId==11038&&e.Definition.Followup==h.Damo.Followup),"damo172_two_actual176_keep_separate_parent_definition");
var zero=await h.Cast(11041);h.Accept(zero);h.CastStage(zero);var z1=h.Witness(zero,2,0,1440,1440);h.Publish(z1);h.Hurt(z1,zero);var z2=h.Witness(zero,1,0,1440,1440,2);h.Publish(z2);h.Hurt(z2,zero);
Check(h.Client.BladeRootEnduranceEvents[^1].ImpactOrdinal==2&&h.Client.BladeRootEnduranceEvents[^1].AttackResult==1&&h.Client.BladeRootEnduranceEvents[^2].Damage==0,"zero_and_dodge_each_consume_one_ordinal");h.Stop(zero);h.Ready();
var fatal=await h.Cast(11041);h.Accept(fatal);h.CastStage(fatal);var f=h.Witness(fatal,2,1440,1440,0,1,MobileBladeRootCombatContract.FirstImpactLethalSkip);
Reject(()=>h.Publish(f with{FollowupSkipReason=null},false),"mobile_tumo_demo_state_domain","lethal_first_requires_explicit_skip");
Reject(()=>h.Publish(w1 with{CastSerial=f.CastSerial,CastInstance=f.CastInstance,FollowupSkipReason=MobileBladeRootCombatContract.FirstImpactLethalSkip}),"mobile_tumo_demo_state_domain","nonlethal_cannot_forge_skip");
h.Publish(f,false);Reject(()=>h.Stop(fatal),"mobile_blade_root_stop_before_hurt","skip_witness_without176_cannot_complete");h.Hurt(f,fatal);h.Die();var corpse=h.Client.BladeRootEnduranceEvents[^1];
Check(h.Client.CurrentBladeRootEnduranceEvent(corpse)&&corpse.FinalHp==0,"171_same_creation_keeps_confirmed_fatal_receipt");
Reject(()=>h.Publish(h.Witness(fatal,2,1,1,0,2),false),"mobile_blade_root_impact_witness","lethal_skip_never_authorizes_second_corpse_hit");h.Stop(fatal);h.Recreate();h.Ready();Check(!h.Client.CurrentBladeRootEnduranceEvent(corpse),"83_new82_retires_old_fatal_feedback");
var refresh=await h.Cast(11041);h.Accept(refresh);h.CastStage(refresh);var r1=h.Witness(refresh,2,10,1440,1430);h.Publish(r1);h.Hurt(r1,refresh);var r2=h.Witness(refresh,2,10,1430,1420,2);h.Publish(r2);h.Recreate();
Reject(()=>h.Hurt(r2,refresh),"mobile_blade_root_hurt_without_witness","armed_second_cannot_rebind_new_target_creation");h.Stop(refresh,canceled:true);h.Ready();
var cancel=await h.Cast(11041);h.Accept(cancel);h.CastStage(cancel);var c1=h.Witness(cancel,2,10,1440,1430);h.Publish(c1);h.Hurt(c1,cancel);h.PublishState(h.StateValue with{StateSequence=h.StateValue.StateSequence+1,RootImpact=null,Cooldowns=h.Deadlines(11041,24100)});h.Stop(cancel,canceled:true);h.Ready();
Check(h.Client.BladeCooldownFor(11041).RemainingMs==8000&&!h.Client.TryCastBladeRootEndurance(h.Target,11041),"cancel_retains_confirmed_deadline");
h.PublishState(h.StateValue with{StateSequence=h.StateValue.StateSequence+1,ServerTimeMs=24100});Check(!h.Client.BladeRootEndurancePending,"cancel_between_impacts_retires_without_fabricating_second");
var leave=await h.Cast(11041);h.Accept(leave);h.CastStage(leave);var l1=h.Witness(leave,2,10,1440,1430);h.Publish(l1);h.Hurt(l1,leave);
var prefix=h.Call("CaptureTumoLeavingPrefix");h.Call("RetireScope");h.Field("<Phase>k__BackingField",MobileBootstrapPhase.Leaving);h.Field("_tumoRetiredPrefix",prefix);h.Field("_bladeRootEnduranceAccepted",false);
Check(h.Client.BladeCooldownFor(11041)==default,"retired_scope_clears_local_cooldown_projection");
Check(!h.Drain(MobileWorldCodec.EncodeSpellStop(h.StopValue(leave))),"leaving_prefix_keeps_first_consumed_but_requires_second");
var l2=h.Witness(leave,2,10,1431,1421,2);var state=h.PendingState(l2);
Check(!h.DrainState(state with{RootImpact=l1}),"leaving_prefix_rejects_replayed_first_witness");
Check(!h.DrainState(state with{Cooldowns=null})&&!h.DrainState(state with{CooldownClockValid=null}),"leaving_requires_exact_root_cooldown_snapshot_shape");
Check(h.DrainState(state)&&h.Drain(h.HurtPacket(l2,leave))&&h.Drain(MobileWorldCodec.EncodeSpellStop(h.StopValue(leave))),"leaving_exact_second176_and_normal197_drain");
Check(!h.Drain(h.HurtPacket(l2,leave))&&!h.DrainState(state),"ended_prefix_cannot_replay_second");
await using var fatalLeaving=await Harness.Create();fatalLeaving.Ready();
var fl=await fatalLeaving.Cast(11041);fatalLeaving.Accept(fl);fatalLeaving.CastStage(fl);
var fw=fatalLeaving.Witness(fl,2,1440,1440,0,1,MobileBladeRootCombatContract.FirstImpactLethalSkip);
fatalLeaving.Publish(fw,false);
var fp=fatalLeaving.Call("CaptureTumoLeavingPrefix");fatalLeaving.Call("RetireScope");fatalLeaving.Field("<Phase>k__BackingField",MobileBootstrapPhase.Leaving);fatalLeaving.Field("_tumoRetiredPrefix",fp);fatalLeaving.Field("_bladeRootEnduranceAccepted",false);
Check(!fatalLeaving.Drain(MobileWorldCodec.EncodeSpellStop(fatalLeaving.StopValue(fl))),"leaving_fatal_witness_not_consumed_cannot_stop");
Check(fatalLeaving.Drain(fatalLeaving.HurtPacket(fw,fl))&&fatalLeaving.Drain(MobileWorldCodec.EncodeSpellStop(fatalLeaving.StopValue(fl))),"leaving_actual_fatal176_then_explicit_skip_completes");
fatalLeaving.Call("RetireScope");Check(!fatalLeaving.Drain(MobileWorldCodec.EncodeSpellStop(fatalLeaving.StopValue(fl))),"another_scope_epoch_cannot_reuse_ended_prefix");
await using var limits=await Harness.Create();limits.Ready();
limits.PublishState(limits.StateValue with{StateSequence=limits.StateValue.StateSequence+1,ServerTimeMs=long.MaxValue-1,Cooldowns=limits.Deadlines(11041,long.MaxValue)});
Check(limits.Client.BladeCooldownFor(11041).RemainingMs==1&&!limits.Client.CanCastBladeRootEndurance(limits.Target,11041),"int64_server_deadline_last_ms_is_safe");
limits.ClockMs=long.MaxValue;Check(limits.Client.BladeCooldownFor(11041).RemainingMs==0&&!limits.PacketWaiting,"int64_local_elapsed_saturates_without_auto_cast");

await using var fist=await Harness.Create();fist.Ready();
Check(fist.StateValue.Definitions.Length==13&&fist.Luohan is{ManaCost:0,ChannelMilliseconds:166,CastMilliseconds:300,NormalStopMilliseconds:1000,Followup:null}&&fist.Luohan.Requirement is{WeaponType:1005,CostKind:"gas",Amount:1},"luohan_original_mapping_and_NEW_single_main_Gas1_plan");
Check(fist.Client.EquipmentState!.Items.Count==3&&fist.Client.EquipmentState.Items.Single(i=>i.TypeId==1005).Name=="飞鱼手"&&!fist.Client.CanCastBladeRootEndurance(fist.Target,11069),"real_three_items_do_not_make_bag_glove_equipped");
Reject(()=>new MobileEquipmentState(fist.Hero,fist.EquipmentBody(true),tumoDemo:true),"tumo_equipment_item_domain","old_demo22_does_not_admit_glove");
Check(new MobileEquipmentState(fist.Hero,fist.EquipmentBody(false),tumoDemo:true).Items.Count==1,"old_demo_single_blade_remains_valid");
Reject(()=>new MobileEquipmentState(fist.Hero,fist.EquipmentBody(false),tumoDemo:true,luohanRoot:true),"tumo_equipment_initial_count","root82_requires_all_three_real_instances");
var forged=fist.EquipmentBody(true);forged.Hero.Inventory.Bag[0].Item.Guid=MobileTumoWeaponCatalog.WireGuid(42);
Reject(()=>new MobileEquipmentState(fist.Hero,forged,tumoDemo:true,luohanRoot:true),"tumo_equipment_item_domain","glove_cannot_borrow_blade_GUID");
Reject(()=>fist.PublishState(fist.StateValue with{StateSequence=2,Gas=null}),"mobile_tumo_demo_state_domain","root_missing_Gas_is_unknown_not_free_cast");
Reject(()=>fist.PublishState(fist.StateValue with{StateSequence=2,Gas=fist.StateValue.Gas! with{Maximum=11}}),"mobile_tumo_demo_state_domain","Gas_exact_NEW_capacity10");
var gasShape=typeof(MobileBootstrapClient).GetMethod("TumoGasStateShapeValid",BindingFlags.Static|BindingFlags.NonPublic)!;
bool DemoGasShape(MobileTumoDemoState state)=>(bool)gasShape.Invoke(null,new object[]{state,false})!;
Check(DemoGasShape(fist.StateValue with{Gas=null,Definitions=[demo]})&&!DemoGasShape(fist.StateValue with{Definitions=[demo]})&&!DemoGasShape(fist.StateValue with{Gas=null}),"active_and_retired_demo_cannot_inherit_Gas_or_root_requirements");
Check(await fist.Swap(1001,false)==100&&!fist.Client.CanCastBladeRootEndurance(fist.Target,11069)&&!fist.Client.CanCastBladeRootEndurance(fist.Target,1038),"real100_106_101_417_empty_slot_does_not_authorize_fist_or_blade");
Check(await fist.Swap(1005)==98&&fist.Client.EquipmentState!.Items.Single(i=>i.Storage==0).TypeId==1005&&fist.Client.CanCastBladeRootEndurance(fist.Target,11069)&&fist.StateValue.Definitions.Take(7).All(d=>!fist.Client.CanCastBladeRootEndurance(fist.Target,d.DisplaySkillId)),"real98_106_99_417_glove_switches_definition_qualification");
fist.SetMp(0);Check(fist.Client.CanCastBladeRootEndurance(fist.Target,11069),"Gas1_not_Mana1_and_zero_MP_does_not_block35");
var lc=await fist.Cast(11069);Check(lc.SpellId==11069&&fist.StateValue.Gas!.Current==10&&fist.Client.Presentation.CurrentMp==0,"actual187_has_no_predicted_Gas_or_MP_charge");fist.Accept(lc);
fist.PublishState(fist.StateValue with{StateSequence=fist.StateValue.StateSequence+1,Gas=fist.StateValue.Gas! with{Current=9,Revision=2}});
Check(fist.Client.BladeRootEnduranceState!.Gas is{Current:9,Revision:2}&&fist.Client.Presentation.CurrentMp==0,"confirmed2961_Gas_delta_keeps_original85_MP_independent");
fist.CastStage(lc);var lw=fist.Witness(lc,2,23,1440,1417);fist.Publish(lw);fist.Hurt(lw,lc);var le=fist.Client.BladeRootEnduranceEvents[^1];
Check(le.SkillId==11069&&le.Definition.Requirement!.CostKind=="gas"&&le.ImpactOrdinal==1&&fist.Client.CurrentBladeRootEnduranceEvent(le),"single_true176_luohan_receipt_bound_to_accepted_definition");
Reject(()=>fist.Publish(lw with{Ordinal=2}),"mobile_tumo_demo_state_domain","luohan177178_never_authorized");
fist.Stop(lc);fist.Ready();Check(fist.Client.BladeRootEnduranceState!.Gas!.Current==9&&!fist.Client.BladeRootEndurancePending,"normal197_does_not_refill_Gas");
Reject(()=>fist.PublishState(fist.StateValue with{StateSequence=fist.StateValue.StateSequence+1,Gas=fist.StateValue.Gas! with{Current=10,Revision=3}}),"mobile_blade_gas_regression","same_scope_Gas_cannot_increase");
Reject(()=>fist.PublishState(fist.StateValue with{StateSequence=fist.StateValue.StateSequence+1,Gas=fist.StateValue.Gas! with{Current=8}}),"mobile_blade_gas_regression","same_revision_cannot_change_Gas");
Reject(()=>fist.PublishState(fist.StateValue with{StateSequence=fist.StateValue.StateSequence+1,Gas=fist.StateValue.Gas! with{Revision=1}}),"mobile_blade_gas_regression","Gas_revision_cannot_regress");
fist.PublishState(fist.StateValue with{StateSequence=fist.StateValue.StateSequence+1,Gas=fist.StateValue.Gas! with{Current=0,Revision=11}});
Check(!fist.Client.TryCastBladeRootEndurance(fist.Target,11069)&&!fist.PacketWaiting,"zero_Gas_blocks_selected35_without_request");
fist.SetMp(1);Check(await fist.Swap(1001)==98&&fist.Client.CanCastBladeRootEndurance(fist.Target,1038)&&!fist.Client.CanCastBladeRootEndurance(fist.Target,11069),"real_blade_swap_restores_old_Mana_skill_with_zero_Gas");
await using var fistLeave=await Harness.Create();fistLeave.Ready();await fistLeave.Swap(1005);
var flc=await fistLeave.Cast(11069);fistLeave.Accept(flc);fistLeave.CastStage(flc);var flw=fistLeave.Witness(flc,1,0,1440,1440);
var flp=fistLeave.Call("CaptureTumoLeavingPrefix");fistLeave.Call("RetireScope");fistLeave.Field("<Phase>k__BackingField",MobileBootstrapPhase.Leaving);fistLeave.Field("_tumoRetiredPrefix",flp);fistLeave.Field("_bladeRootEnduranceAccepted",false);
Check(!fistLeave.DrainState(fistLeave.PendingState(flw) with{Gas=null})&&fistLeave.DrainState(fistLeave.PendingState(flw))&&fistLeave.Drain(fistLeave.HurtPacket(flw,flc))&&fistLeave.Drain(MobileWorldCodec.EncodeSpellStop(fistLeave.StopValue(flc))),"Leaving_valid_Gas_exact_luohan_zero176_then197_drain");

await using var leg=await Harness.Create();leg.Ready();
Check(leg.Jiaye is{SourceSkillId:36,DisplaySkillId:11070,ManaCost:0,ChannelMilliseconds:166,CastMilliseconds:300,NormalStopMilliseconds:1000,Followup:null}&&leg.Jiaye.Requirement is{WeaponType:1005,CostKind:"gas",Amount:1}&&leg.Jiaye.Cooldown is{DurationMs:2500}&&MobileBladeRootCombatContract.ExpectedImpactCount(leg.Jiaye)==1,"jiaye_independent_definition_Gas1_CD2500_and_single_main");
Check(!leg.Client.CanCastBladeRootEndurance(leg.Target,11070),"real_blade_does_not_authorize_jiaye");
await leg.Swap(1005);leg.SetMp(0);
Check(leg.Client.CanCastBladeRootEndurance(leg.Target,11070)&&leg.Client.CanCastBladeRootEndurance(leg.Target,11069)&&leg.StateValue.Definitions.Take(7).All(d=>!leg.Client.CanCastBladeRootEndurance(leg.Target,d.DisplaySkillId)),"same_true_glove_qualifies_two_exact_Gas_skills_not_blades");
var jc=await leg.Cast(11070);Check(jc.SpellId==11070&&leg.StateValue.Gas!.Current==10&&leg.Client.Presentation.CurrentMp==0,"explicit187_jiaye_does_not_predict_resource_spend");leg.Accept(jc);
leg.PublishState(leg.StateValue with{StateSequence=leg.StateValue.StateSequence+1,Gas=leg.StateValue.Gas! with{Current=9,Revision=2},Cooldowns=leg.Deadlines(11070,2600)});
Check(leg.Client.BladeRootEnduranceState!.Gas is{Current:9,Revision:2}&&leg.Client.Presentation.CurrentMp==0,"jiaye_confirmed_Gas_delta_independent_of_MP");
leg.CastStage(jc);var jw=leg.Witness(jc,2,21,1440,1419);
Reject(()=>leg.Publish(jw with{DefinitionId=leg.Luohan.DefinitionId}),"mobile_blade_action_pending_definition","same_weapon_and_Gas_do_not_allow_luohan_witness_for_jiaye");
leg.Publish(jw);leg.Hurt(jw,jc);var je=leg.Client.BladeRootEnduranceEvents[^1];
Check(je.SkillId==11070&&je.Definition.DefinitionId==leg.Jiaye.DefinitionId&&je.ImpactOrdinal==1&&leg.Client.CurrentBladeRootEnduranceEvent(je),"single_true176_jiaye_bound_to_explicit_accepted_root");
Reject(()=>leg.Publish(jw with{Ordinal=2}),"mobile_tumo_demo_state_domain","jiaye179180_never_authorized");
leg.Stop(jc);leg.Ready();
Check(!leg.Client.BladeRootEndurancePending&&leg.Client.BladeCooldownFor(11070).RemainingMs==2500&&!leg.Client.CanCastBladeRootEndurance(leg.Target,11070)&&leg.Client.CanCastBladeRootEndurance(leg.Target,11069),"jiaye197_keeps_own_deadline_without_blocking_luohan");
leg.Recreate();Check(!leg.Client.CurrentBladeRootEnduranceEvent(je),"jiaye_old_hit_cannot_rebind_new_target_creation");
await using var legLeave=await Harness.Create();legLeave.Ready();await legLeave.Swap(1005);
var jlc=await legLeave.Cast(11070);legLeave.Accept(jlc);legLeave.CastStage(jlc);var jlw=legLeave.Witness(jlc,1,0,1440,1440);
var jlp=legLeave.Call("CaptureTumoLeavingPrefix");legLeave.Call("RetireScope");legLeave.Field("<Phase>k__BackingField",MobileBootstrapPhase.Leaving);legLeave.Field("_tumoRetiredPrefix",jlp);legLeave.Field("_bladeRootEnduranceAccepted",false);
Check(!legLeave.DrainState(legLeave.PendingState(jlw with{Ordinal=2}))&&legLeave.DrainState(legLeave.PendingState(jlw))&&legLeave.Drain(legLeave.HurtPacket(jlw,jlc))&&legLeave.Drain(MobileWorldCodec.EncodeSpellStop(legLeave.StopValue(jlc))),"Leaving_exact_jiaye_zero176_then197_no_extra_ordinal");

await using var wfist=await Harness.Create();wfist.Ready();
Check(wfist.Weituo is{SourceSkillId:38,DisplaySkillId:11072,ManaCost:0,ChannelMilliseconds:166,CastMilliseconds:300,NormalStopMilliseconds:1000,Followup:null}&&wfist.Weituo.Requirement is{WeaponType:1005,CostKind:"gas",Amount:2}&&wfist.Weituo.Cooldown is{DurationMs:3000}&&MobileBladeRootCombatContract.ExpectedImpactCount(wfist.Weituo)==1,"weituo_exact_Gas2_CD3000_one_main_without182183");
Check(!wfist.Client.CanCastBladeRootEndurance(wfist.Target,11072),"true_blade_cannot_authorize_weituo");
await wfist.Swap(1005);wfist.SetMp(0);wfist.PublishState(wfist.StateValue with{StateSequence=wfist.StateValue.StateSequence+1,Gas=wfist.StateValue.Gas! with{Current=1,Revision=2}});
Check(!wfist.Client.CanCastBladeRootEndurance(wfist.Target,11072)&&wfist.Client.CanCastBladeRootEndurance(wfist.Target,11069)&&wfist.Client.CanCastBladeRootEndurance(wfist.Target,11070),"one_Gas_allows35_36_but_not38_without_global_resource_lock");
await using var wt=await Harness.Create();wt.Ready();await wt.Swap(1005);wt.SetMp(0);wt.PublishState(wt.StateValue with{StateSequence=wt.StateValue.StateSequence+1,Gas=wt.StateValue.Gas! with{Current=2,Revision=2}});
Check(wt.Client.CanCastBladeRootEndurance(wt.Target,11072),"exact_two_Gas_admits38_with_MP0");
var wc=await wt.Cast(11072);Check(wc.SpellId==11072&&wt.StateValue.Gas!.Current==2&&wt.Client.Presentation.CurrentMp==0,"explicit187_38_does_not_predict_Gas_spend");wt.Accept(wc);
wt.PublishState(wt.StateValue with{StateSequence=wt.StateValue.StateSequence+1,Gas=wt.StateValue.Gas! with{Current=0,Revision=3},Cooldowns=wt.Deadlines(11072,3100)});wt.CastStage(wc);var ww=wt.Witness(wc,2,21,1440,1419);
Reject(()=>wt.Publish(ww with{DefinitionId=wt.Jiaye.DefinitionId}),"mobile_blade_action_pending_definition","same_glove_36_cannot_rebind_accepted38");
wt.Publish(ww);wt.Hurt(ww,wc);var we=wt.Client.BladeRootEnduranceEvents[^1];
Check(we.SkillId==11072&&we.Definition.DefinitionId==wt.Weituo.DefinitionId&&we.ImpactOrdinal==1&&wt.Client.CurrentBladeRootEnduranceEvent(we)&&wt.Client.BladeRootEnduranceState!.Gas is{Current:0,Revision:3},"one_exact38_witness176_and_confirmed_Gas2_spend");
Reject(()=>wt.Publish(ww with{Ordinal=2}),"mobile_tumo_demo_state_domain","weituo182183_are_not_authorized_extra_impacts");wt.Stop(wc);wt.Ready();
Check(!wt.Client.BladeRootEndurancePending&&wt.Client.BladeCooldownFor(11072).RemainingMs==3000&&!wt.Client.CanCastBladeRootEndurance(wt.Target,11072),"weituo197_preserves_own_deadline_and_Gas0_gate");
wt.Recreate();Check(!wt.Client.CurrentBladeRootEnduranceEvent(we),"weituo_old_hit_cannot_rebind_new_creation");
await using var wleave=await Harness.Create();wleave.Ready();await wleave.Swap(1005);
var wlc=await wleave.Cast(11072);wleave.Accept(wlc);wleave.CastStage(wlc);var wlw=wleave.Witness(wlc,1,0,1440,1440);
var wlp=wleave.Call("CaptureTumoLeavingPrefix");wleave.Call("RetireScope");wleave.Field("<Phase>k__BackingField",MobileBootstrapPhase.Leaving);wleave.Field("_tumoRetiredPrefix",wlp);wleave.Field("_bladeRootEnduranceAccepted",false);
Check(!wleave.DrainState(wleave.PendingState(wlw with{Ordinal=2}))&&wleave.DrainState(wleave.PendingState(wlw))&&wleave.Drain(wleave.HurtPacket(wlw,wlc))&&wleave.Drain(MobileWorldCodec.EncodeSpellStop(wleave.StopValue(wlc))),"Leaving_exact38_zero176_and197_no_child_ordinal");

await using var wsfist=await Harness.Create();wsfist.Ready();
Check(wsfist.Wenshu is{SourceSkillId:39,DisplaySkillId:11073,ManaCost:0,ChannelMilliseconds:166,CastMilliseconds:300,NormalStopMilliseconds:1000,Followup:null}&&wsfist.Wenshu.Requirement is{WeaponType:1005,CostKind:"gas",Amount:2}&&wsfist.Wenshu.Cooldown is{DurationMs:3500}&&MobileBladeRootCombatContract.ExpectedImpactCount(wsfist.Wenshu)==1,"wenshu_exact_Gas2_CD3500_one_main_without184185");
Check(!wsfist.Client.CanCastBladeRootEndurance(wsfist.Target,11073),"true_blade_cannot_authorize_wenshu");
await wsfist.Swap(1005);wsfist.SetMp(0);wsfist.PublishState(wsfist.StateValue with{StateSequence=wsfist.StateValue.StateSequence+1,Gas=wsfist.StateValue.Gas! with{Current=1,Revision=2}});
Check(!wsfist.Client.CanCastBladeRootEndurance(wsfist.Target,11073)&&wsfist.Client.CanCastBladeRootEndurance(wsfist.Target,11069)&&wsfist.Client.CanCastBladeRootEndurance(wsfist.Target,11070),"one_Gas_allows35_36_but_not39_without_global_resource_lock");
await using var ws=await Harness.Create();ws.Ready();await ws.Swap(1005);ws.SetMp(0);ws.PublishState(ws.StateValue with{StateSequence=ws.StateValue.StateSequence+1,Gas=ws.StateValue.Gas! with{Current=2,Revision=2}});
Check(ws.Client.CanCastBladeRootEndurance(ws.Target,11073),"exact_two_Gas_admits39_with_MP0");
var wsc=await ws.Cast(11073);Check(wsc.SpellId==11073&&ws.StateValue.Gas!.Current==2&&ws.Client.Presentation.CurrentMp==0,"explicit187_39_does_not_predict_Gas_spend");ws.Accept(wsc);
ws.PublishState(ws.StateValue with{StateSequence=ws.StateValue.StateSequence+1,Gas=ws.StateValue.Gas! with{Current=0,Revision=3},Cooldowns=ws.Deadlines(11073,3600)});ws.CastStage(wsc);var wsw=ws.Witness(wsc,2,21,1440,1419);
Reject(()=>ws.Publish(wsw with{DefinitionId=ws.Weituo.DefinitionId}),"mobile_blade_action_pending_definition","same_glove_Gas2_38_cannot_rebind_accepted39");
ws.Publish(wsw);ws.Hurt(wsw,wsc);var wse=ws.Client.BladeRootEnduranceEvents[^1];
Check(wse.SkillId==11073&&wse.Definition.DefinitionId==ws.Wenshu.DefinitionId&&wse.ImpactOrdinal==1&&ws.Client.CurrentBladeRootEnduranceEvent(wse)&&ws.Client.BladeRootEnduranceState!.Gas is{Current:0,Revision:3},"one_exact39_witness176_and_confirmed_Gas2_spend");
Reject(()=>ws.Publish(wsw with{Ordinal=2}),"mobile_tumo_demo_state_domain","wenshu184185_are_not_authorized_extra_impacts");ws.Stop(wsc);ws.Ready();
Check(!ws.Client.BladeRootEndurancePending&&ws.Client.BladeCooldownFor(11073).RemainingMs==3500&&!ws.Client.CanCastBladeRootEndurance(ws.Target,11073),"wenshu197_preserves_own_deadline_and_Gas0_gate");
ws.Recreate();Check(!ws.Client.CurrentBladeRootEnduranceEvent(wse),"wenshu_old_hit_cannot_rebind_new_creation");
await using var wsleave=await Harness.Create();wsleave.Ready();await wsleave.Swap(1005);
var wslc=await wsleave.Cast(11073);wsleave.Accept(wslc);wsleave.CastStage(wslc);var wslw=wsleave.Witness(wslc,1,0,1440,1440);
var wslp=wsleave.Call("CaptureTumoLeavingPrefix");wsleave.Call("RetireScope");wsleave.Field("<Phase>k__BackingField",MobileBootstrapPhase.Leaving);wsleave.Field("_tumoRetiredPrefix",wslp);wsleave.Field("_bladeRootEnduranceAccepted",false);
Check(!wsleave.DrainState(wsleave.PendingState(wslw with{Ordinal=2}))&&wsleave.DrainState(wsleave.PendingState(wslw))&&wsleave.Drain(wsleave.HurtPacket(wslw,wslc))&&wsleave.Drain(MobileWorldCodec.EncodeSpellStop(wsleave.StopValue(wslc))),"Leaving_exact39_zero176_and197_no_child_ordinal");

await using var dfist=await Harness.Create();dfist.Ready();
Check(dfist.Daxumi is{SourceSkillId:41,DisplaySkillId:11075,ManaCost:0,ChannelMilliseconds:433,CastMilliseconds:266,NormalStopMilliseconds:1000,Followup:null}&&dfist.Daxumi.Requirement is{WeaponType:1005,CostKind:"gas",Amount:2}&&dfist.Daxumi.Cooldown is{DurationMs:4000}&&MobileBladeRootCombatContract.ExpectedImpactCount(dfist.Daxumi)==1,"daxumi_exact_Gas2_CD4000_one_main_without186187");
Check(!dfist.Client.CanCastBladeRootEndurance(dfist.Target,11075),"true_blade_cannot_authorize_daxumi");
await dfist.Swap(1005);dfist.SetMp(0);dfist.PublishState(dfist.StateValue with{StateSequence=dfist.StateValue.StateSequence+1,Gas=dfist.StateValue.Gas! with{Current=1,Revision=2}});
Check(!dfist.Client.CanCastBladeRootEndurance(dfist.Target,11075)&&dfist.Client.CanCastBladeRootEndurance(dfist.Target,11069)&&dfist.Client.CanCastBladeRootEndurance(dfist.Target,11070),"one_Gas_allows35_36_but_not41_without_global_resource_lock");
await using var dx=await Harness.Create();dx.Ready();await dx.Swap(1005);dx.SetMp(0);dx.PublishState(dx.StateValue with{StateSequence=dx.StateValue.StateSequence+1,Gas=dx.StateValue.Gas! with{Current=2,Revision=2}});
Check(dx.Client.CanCastBladeRootEndurance(dx.Target,11075),"exact_two_Gas_admits41_with_MP0");
var dxc=await dx.Cast(11075);Check(dxc.SpellId==11075&&dx.StateValue.Gas!.Current==2&&dx.Client.Presentation.CurrentMp==0,"explicit187_41_does_not_predict_Gas_spend");dx.Accept(dxc);
dx.PublishState(dx.StateValue with{StateSequence=dx.StateValue.StateSequence+1,Gas=dx.StateValue.Gas! with{Current=0,Revision=3},Cooldowns=dx.Deadlines(11075,4100)});dx.CastStage(dxc);var dxw=dx.Witness(dxc,2,21,1440,1419);
Reject(()=>dx.Publish(dxw with{DefinitionId=dx.Wenshu.DefinitionId}),"mobile_blade_action_pending_definition","same_glove_Gas2_39_cannot_rebind_accepted41");
dx.Publish(dxw);dx.Hurt(dxw,dxc);var dxe=dx.Client.BladeRootEnduranceEvents[^1];
Check(dxe.SkillId==11075&&dxe.Definition.DefinitionId==dx.Daxumi.DefinitionId&&dxe.ImpactOrdinal==1&&dx.Client.CurrentBladeRootEnduranceEvent(dxe)&&dx.Client.BladeRootEnduranceState!.Gas is{Current:0,Revision:3},"one_exact41_witness176_and_confirmed_Gas2_spend");
Reject(()=>dx.Publish(dxw with{Ordinal=2}),"mobile_tumo_demo_state_domain","daxumi186187_are_not_authorized_extra_impacts");dx.Stop(dxc);dx.Ready();
Check(!dx.Client.BladeRootEndurancePending&&dx.Client.BladeCooldownFor(11075).RemainingMs==4000&&!dx.Client.CanCastBladeRootEndurance(dx.Target,11075),"daxumi197_preserves_own_deadline_and_Gas0_gate");
dx.Recreate();Check(!dx.Client.CurrentBladeRootEnduranceEvent(dxe),"daxumi_old_hit_cannot_rebind_new_creation");
await using var dleave=await Harness.Create();dleave.Ready();await dleave.Swap(1005);
var dlc=await dleave.Cast(11075);dleave.Accept(dlc);dleave.CastStage(dlc);var dlw=dleave.Witness(dlc,1,0,1440,1440);
var dlp=dleave.Call("CaptureTumoLeavingPrefix");dleave.Call("RetireScope");dleave.Field("<Phase>k__BackingField",MobileBootstrapPhase.Leaving);dleave.Field("_tumoRetiredPrefix",dlp);dleave.Field("_bladeRootEnduranceAccepted",false);
Check(!dleave.DrainState(dleave.PendingState(dlw with{Ordinal=2}))&&dleave.DrainState(dleave.PendingState(dlw))&&dleave.Drain(dleave.HurtPacket(dlw,dlc))&&dleave.Drain(MobileWorldCodec.EncodeSpellStop(dleave.StopValue(dlc))),"Leaving_exact41_zero176_and197_no_child_ordinal");

await using var staff=await Harness.Create();staff.Ready();
Check(staff.Fuhu is{SourceSkillId:46,DisplaySkillId:11046,ManaCost:8,ChantMilliseconds:633,ChannelMilliseconds:0,CastMilliseconds:433,NormalStopMilliseconds:1067,Followup:null}&&staff.Fuhu.Requirement is{WeaponType:1010,CostKind:"mp",Amount:8}&&staff.Fuhu.Cooldown is{DurationMs:4500}&&MobileBladeRootCombatContract.ExpectedImpactCount(staff.Fuhu)==1,"fuhu_exact_staff_MP8_CD4500_nonzero_Chant633_empty_Channel");
var realStaff=staff.Client.EquipmentState!.Items.Single(i=>i.TypeId==1010);
Check(realStaff.Name=="锡杖"&&realStaff.Guid==MobileFuhuWeaponCatalog.WireGuid(42)&&realStaff.SerialNumber==realStaff.Guid&&realStaff.Storage==1&&realStaff.Slot==2&&!staff.Client.CanCastBladeRootEndurance(staff.Target,11046),"third_real_staff_bag2_identity_does_not_authorize_bag_equipment");
var twoOnly=staff.EquipmentBody(true);twoOnly.Hero.Inventory.Bag.RemoveAll(i=>i.Item.TypeId==1010);
Reject(()=>new MobileEquipmentState(staff.Hero,twoOnly,tumoDemo:true,luohanRoot:true),"tumo_equipment_initial_count","new_root_requires_staff_in_addition_to_original_two_instances");
var badStaff=staff.EquipmentBody(true);badStaff.Hero.Inventory.Bag.Single(i=>i.Item.TypeId==1010).Item.Guid=MobileLuohanWeaponCatalog.WireGuid(42);
Reject(()=>new MobileEquipmentState(staff.Hero,badStaff,tumoDemo:true,luohanRoot:true),"tumo_equipment_item_domain","staff_cannot_borrow_true_glove_guid");
var demoStaff=staff.EquipmentBody(false);demoStaff.Hero.Inventory.Equipment[0].Item.TypeId=1010;
Reject(()=>new MobileEquipmentState(staff.Hero,demoStaff,tumoDemo:true),"tumo_equipment_item_domain","demo22_does_not_admit_third_weapon");
await staff.Swap(1005);Check(!staff.Client.CanCastBladeRootEndurance(staff.Target,11046),"real_Detail0_glove_cannot_authorize_Detail8_fuhu");
Check(await staff.Swap(1010)==98&&staff.StateValue.Weapon is{Type:1010,SourceInstanceId:3,SourceGeneration:1,Approved:true,BagSlot:-1}&&staff.Client.EquipmentState!.Items.Count==3,"actual98_106_99_417_selects_true_staff_and_preserves_all_three");
Reject(()=>staff.PublishState(staff.StateValue with{StateSequence=staff.StateValue.StateSequence+1,Weapon=staff.StateValue.Weapon! with{SourceInstanceId=2}}),"mobile_tumo_demo_weapon_qualification","state_staff_cannot_borrow_glove_source_instance");
staff.PublishState(staff.StateValue with{StateSequence=staff.StateValue.StateSequence+1,Gas=staff.StateValue.Gas! with{Current=0,Revision=2}});staff.SetMp(7);
Check(!staff.Client.CanCastBladeRootEndurance(staff.Target,11046)&&!staff.Client.TryCastBladeRootEndurance(staff.Target,11046)&&staff.IssuedSerial==0&&!staff.PacketWaiting,"MP7_rejects_without_187_or_pending");staff.SetMp(8);
Check(staff.Client.CanCastBladeRootEndurance(staff.Target,11046)&&staff.StateValue.Definitions.Where(d=>d.DisplaySkillId!=11046).All(d=>!staff.Client.CanCastBladeRootEndurance(staff.Target,d.DisplaySkillId)),"MP8_and_Gas0_allow_only_exact_equipped_staff_definition");
var fc=await staff.Cast(11046);Check(fc.SpellId==11046&&staff.Client.Presentation.CurrentMp==8&&staff.StateValue.Gas!.Current==0,"explicit187_46_does_not_predict_MP_or_Gas_spend");
staff.World(MobileWorldCodec.EncodeSpellCastResponse(new(fc.SpellSerial,1000UL+fc.SpellSerial,0)));
Reject(()=>staff.World(staff.StagePacket(194,fc,0)),"mobile_tumo_demo_stage_order","194_cannot_precede_true193");
Reject(()=>staff.World(staff.StagePacket(193,fc,0)),"mobile_tumo_demo_stage_order","46_does_not_accept_old_zero_Chant_duration");
staff.World(staff.StagePacket(193,fc,633));
Reject(()=>staff.World(staff.StagePacket(194,fc,166)),"mobile_tumo_demo_stage_order","46_does_not_inherit_other_fist_Channel166");
staff.World(staff.StagePacket(194,fc,0));staff.CastStage(fc);
Check(staff.Client.BladeRootEnduranceEvents.Where(e=>e.CastSerial==fc.SpellSerial&&e.Kind is MobileTumoDemoEventKind.Chant or MobileTumoDemoEventKind.Channel or MobileTumoDemoEventKind.Cast).Select(e=>e.AnimationTime).SequenceEqual(new uint[]{633,0,433}),"held46_exact_three_stage_durations_without_local_timer");
var fuhuWitness=staff.Witness(fc,2,23,1440,1417);Reject(()=>staff.Publish(fuhuWitness with{DefinitionId=staff.Daxumi.DefinitionId}),"mobile_blade_action_pending_definition","other_parent_cannot_replace_accepted46_witness");
staff.PublishState(staff.PendingState(fuhuWitness) with{RootImpact=null,Cooldowns=staff.Deadlines(11046,4600)});staff.ReceiveMp(0);staff.Publish(fuhuWitness);staff.Hurt(fuhuWitness,fc);var fe=staff.Client.BladeRootEnduranceEvents[^1];
Check(fe.SkillId==11046&&fe.Definition==staff.Fuhu&&fe.ImpactOrdinal==1&&staff.Client.CurrentBladeRootEnduranceEvent(fe)&&staff.StateValue.Gas!.Current==0&&staff.Client.Presentation.CurrentMp==0,"exact46_positive176_keeps_parent_identity_and_independent_Gas");
Reject(()=>staff.Publish(fuhuWitness with{Ordinal=2}),"mobile_tumo_demo_state_domain","fuhu195196_child_skills_never_authorized");staff.Stop(fc);staff.Ready();
Check(!staff.Client.BladeRootEndurancePending&&staff.Client.BladeCooldownFor(11046).RemainingMs==4500,"normal197_keeps_fuhu_deadline");
staff.Recreate();Check(!staff.Client.CurrentBladeRootEnduranceEvent(fe),"staff_old_hit_cannot_rebind_new_target_creation");
await using var fleave=await Harness.Create();fleave.Ready();await fleave.Swap(1010);var fuhuLeavingCast=await fleave.Cast(11046);
fleave.World(MobileWorldCodec.EncodeSpellCastResponse(new(fuhuLeavingCast.SpellSerial,1000UL+fuhuLeavingCast.SpellSerial,0)));fleave.World(fleave.StagePacket(193,fuhuLeavingCast,633));
var fuhuLeavingWitness=fleave.Witness(fuhuLeavingCast,1,0,1440,1440);var fuhuLeavingPrefix=fleave.Call("CaptureTumoLeavingPrefix");fleave.Call("RetireScope");fleave.Field("<Phase>k__BackingField",MobileBootstrapPhase.Leaving);fleave.Field("_tumoRetiredPrefix",fuhuLeavingPrefix);fleave.Field("_bladeRootEnduranceAccepted",false);
Check(!fleave.Drain(fleave.StagePacket(194,fuhuLeavingCast,166))&&fleave.Drain(fleave.StagePacket(194,fuhuLeavingCast,0))&&fleave.Drain(fleave.StagePacket(195,fuhuLeavingCast,433)),"Leaving_held_nonzero_Chant_root_drains_exact_zero_Channel_then433_Cast");
Check(!fleave.DrainState(fleave.PendingState(fuhuLeavingWitness with{Ordinal=2}))&&fleave.DrainState(fleave.PendingState(fuhuLeavingWitness))&&fleave.Drain(fleave.HurtPacket(fuhuLeavingWitness,fuhuLeavingCast))&&fleave.Drain(MobileWorldCodec.EncodeSpellStop(fleave.StopValue(fuhuLeavingCast))),"Leaving_exact46_zero176_and197_without_extra_child");

await using var fcancel=await Harness.Create();fcancel.Ready();await fcancel.Swap(1010);var fcc=await fcancel.Cast(11046);
fcancel.World(MobileWorldCodec.EncodeSpellCastResponse(new(fcc.SpellSerial,1000UL+fcc.SpellSerial,0)));fcancel.World(fcancel.StagePacket(193,fcc,633));fcancel.Stop(fcc,true);
Check(fcancel.Client.BladeRootEnduranceEvents[^1] is{Kind:MobileTumoDemoEventKind.Stop,IsCanceled:true}&&!fcancel.Client.BladeRootEnduranceEvents.Any(e=>e.CastSerial==fcc.SpellSerial&&e.Kind is MobileTumoDemoEventKind.Channel or MobileTumoDemoEventKind.Cast or MobileTumoDemoEventKind.Hurt),"matching_cancel_during633_Chant_needs_no194_195_or176");
await using var fleaveCancel=await Harness.Create();fleaveCancel.Ready();await fleaveCancel.Swap(1010);var flcc=await fleaveCancel.Cast(11046);
fleaveCancel.World(MobileWorldCodec.EncodeSpellCastResponse(new(flcc.SpellSerial,1000UL+flcc.SpellSerial,0)));fleaveCancel.World(fleaveCancel.StagePacket(193,flcc,633));
var flcp=fleaveCancel.Call("CaptureTumoLeavingPrefix");fleaveCancel.Call("RetireScope");fleaveCancel.Field("<Phase>k__BackingField",MobileBootstrapPhase.Leaving);fleaveCancel.Field("_tumoRetiredPrefix",flcp);fleaveCancel.Field("_bladeRootEnduranceAccepted",false);
Check(fleaveCancel.Drain(MobileWorldCodec.EncodeSpellStop(fleaveCancel.StopValue(flcc,true)))&&!fleaveCancel.Drain(fleaveCancel.StagePacket(194,flcc,0)),"Leaving_matching_cancel_after193_retires_Chant_without_following_stages");


// Explicit NEW Gas supply: real2962 loopback request, synthetic correlated reply/state.
await using var supply=await Harness.Create();
Check(!supply.Client.HasBladeTestGasSupply&&!supply.Client.TryRefillBladeTestGas()&&!supply.PacketWaiting,"supply_unknown_capability_does_not_request");
supply.Ready();
Check(!supply.Client.HasBladeTestGasSupply&&!supply.Client.CanRefillBladeTestGas,"legacy_catalog18_remains_castable_without_supply_capability");
await using var supplyFull=await Harness.Create();
supplyFull.PublishState(supplyFull.StateValue with{StateSequence=1,MovementSession=new string('a',32),GasSupplyPolicy=MobileBladeGasSupplyContract.Policy});
Check(supplyFull.Client.HasBladeTestGasSupply&&!supplyFull.Client.TryRefillBladeTestGas()&&!supplyFull.PacketWaiting,"confirmed_full_gas_does_not_send_or_change_balance");
supplyFull.PublishState(supplyFull.StateValue with{StateSequence=2,NextCastSequence=2,PlayerRevision=21,Revision=5,Gas=supplyFull.StateValue.Gas! with{Current=8,Revision=2},Cooldowns=supplyFull.Deadlines(11046,4600)});
Check(supplyFull.Client.CanRefillBladeTestGas,"supply_idle_admission_independent_of_target_skill_and_deadline");
var supplyHp=supplyFull.Client.Presentation.CurrentHp;var supplyMp=supplyFull.Client.Presentation.CurrentMp;var supplyHero=supplyFull.Client.Presentation.Hero;
var supplyRequest=await supplyFull.SupplyRequest();
Check(supplyRequest.CharacterId==42&&supplyRequest.Generation==1&&supplyRequest.MovementSession==new string('a',32)&&supplyRequest.ExpectedOwnerRevision==5&&supplyRequest.ExpectedGasRevision==2&&supplyRequest.ExpectedGasCurrent==8,"actual2962_freezes_exact_owner_and_gas_revisions");
Check(supplyFull.Client.BladeTestGasRefillPending&&!supplyFull.Client.TryRefillBladeTestGas()&&!supplyFull.Client.RequestBladeRootEnduranceState()&&!supplyFull.Client.TryCastBladeRootEndurance(supplyFull.Target,1038)&&!supplyFull.PacketWaiting,"supply_pending_blocks_repeat_query_and_cast_without_187");
Check(!supplyFull.Client.RequestEquipment(supplyFull.Client.EquipmentState!,supplyFull.Client.EquipmentState!.Items.Single(i=>i.TypeId==1001)),"supply_pending_blocks_equipment_mutation");
Check(supplyFull.Client.BladeRootEnduranceState!.Gas!.Current==8&&supplyFull.Client.Presentation.CurrentHp==supplyHp&&supplyFull.Client.Presentation.CurrentMp==supplyMp&&ReferenceEquals(supplyHero,supplyFull.Client.Presentation.Hero),"request_has_no_predicted_resource_or_creation_change");
var supplyReply=supplyFull.SupplyReplyFor(supplyRequest,1);var supplyReceipt=supplyReply.Receipt!;
Reject(()=>supplyFull.SupplyReply(supplyReply with{Receipt=supplyReceipt with{RequestHash=new string('f',64)}}),"blade_root_gas_supply_reply","reply_hash_must_match_the_actual_typed_request");
Reject(()=>supplyFull.SupplyReply(supplyReply with{Generation=2}),"blade_root_gas_supply_reply","reply_cannot_change_current_owner_generation");
var supplyConfirmed=supplyFull.StateValue with{StateSequence=3,Revision=6,Gas=supplyReceipt.GasAfter};
Reject(()=>supplyFull.PublishState(supplyConfirmed),"mobile_blade_gas_regression","new_policy_or_gas_increase_without_reply_is_rejected");
supplyFull.SupplyReply(supplyReply);
Check(supplyFull.Client.BladeTestGasRefillPending&&supplyFull.Client.BladeRootEnduranceState!.Gas!.Current==8,"accepted_reply_only_arms_once_and_does_not_publish_balance");
supplyFull.SupplyReply(supplyReply);
Reject(()=>supplyFull.PublishState(supplyConfirmed with{Gas=supplyReceipt.GasAfter with{Revision=4}}),"mobile_blade_gas_regression","confirmation_must_match_exact_after_gas_revision");
Reject(()=>supplyFull.PublishState(supplyConfirmed with{Cooldowns=supplyFull.Deadlines(11046,4599)}),"mobile_blade_gas_regression","supply_authorization_cannot_change_a_cooldown_deadline");
supplyFull.PublishState(supplyConfirmed);
Check(!supplyFull.Client.BladeTestGasRefillPending&&supplyFull.Client.BladeRootEnduranceState!.Gas==supplyReceipt.GasAfter&&supplyFull.Client.BladeTestGasRefillError=="","exact_new2961_consumes_authorization_and_confirms_ten");
Check(supplyFull.Client.BladeCooldownFor(11046).RemainingMs==4500&&supplyFull.Client.Presentation.CurrentHp==supplyHp&&supplyFull.Client.Presentation.CurrentMp==supplyMp&&supplyFull.Client.BladeRootEnduranceEvents.Count==0,"gas_confirmation_preserves_deadline_hp_mp_and_render_events");
supplyFull.ReplayState(supplyConfirmed);supplyFull.SupplyReply(supplyReply);
supplyFull.PublishState(supplyFull.StateValue with{StateSequence=4,NextCastSequence=3,Revision=7,Gas=supplyReceipt.GasAfter with{Current=7,Revision=4}});
Reject(()=>supplyFull.PublishState(supplyFull.StateValue with{StateSequence=5,Gas=supplyReceipt.GasAfter with{Revision=5}}),"mobile_blade_gas_regression","replayed_reply_or_state_does_not_rearm_after_later_spend");
var supplySecondRequest=await supplyFull.SupplyRequest();var supplySecondReply=supplyFull.SupplyReplyFor(supplySecondRequest,2);
supplyFull.SupplyReply(supplySecondReply with{Accepted=false,Saved=false,Code=MobileBladeGasSupplyContract.StaleError,Receipt=null});
Check(!supplyFull.Client.BladeTestGasRefillPending&&supplyFull.Client.BladeTestGasRefillError==MobileBladeGasSupplyContract.StaleError&&supplyFull.Client.BladeRootEnduranceState!.Gas!.Current==7,"rejection_clears_pending_without_half_supply");
var supplyThirdRequest=await supplyFull.SupplyRequest();var supplyThirdReply=supplyFull.SupplyReplyFor(supplyThirdRequest,2);supplyFull.SupplyReply(supplyThirdReply);
supplyFull.PublishState(supplyFull.StateValue with{StateSequence=5,Revision=8,Gas=supplyThirdReply.Receipt!.GasAfter});
Check(supplyFull.Client.BladeRootEnduranceState!.Gas is{PolicyId:MobileBladeGasSupplyContract.GasPolicyId,Current:10,Revision:5}&&!supplyFull.Client.BladeTestGasRefillPending,"later_new_policy_supply_uses_a_fresh_exact_request");
await using var supplyLeave=await Harness.Create();
supplyLeave.PublishState(supplyLeave.StateValue with{StateSequence=1,MovementSession=new string('b',32),NextCastSequence=2,PlayerRevision=23,Revision=5,Gas=new(MobileLuohanRootContract.GasPolicyId,1,0,10,2),GasSupplyPolicy=MobileBladeGasSupplyContract.Policy});
var supplyLeavingRequest=await supplyLeave.SupplyRequest();var supplyLeavingReply=supplyLeave.SupplyReplyFor(supplyLeavingRequest,1);
var supplyLeavingPrefix=supplyLeave.Call("CaptureTumoLeavingPrefix");supplyLeave.Call("RetireScope");supplyLeave.Field("<Phase>k__BackingField",MobileBootstrapPhase.Leaving);supplyLeave.Field("_tumoRetiredPrefix",supplyLeavingPrefix);supplyLeave.Field("_bladeRootEnduranceAccepted",false);
Check(supplyLeave.DrainSupplyReply(supplyLeavingReply)&&!supplyLeave.Client.HasBladeTestGasSupply&&!supplyLeave.Client.BladeTestGasRefillPending&&supplyLeave.Client.BladeRootEnduranceState is null,"leaving_reply_is_decoded_and_dropped_without_live_authorization");
Check(!supplyLeave.DrainSupplyReply(supplyLeavingReply with{MovementSession=new string('c',32)}),"leaving_prefix_rejects_other_session_reply");
Check(supplyLeave.DrainState(supplyLeave.StateValue with{StateSequence=2,Revision=6,Gas=supplyLeavingReply.Receipt!.GasAfter}),"leaving_matching_current_owner_state_does_not_rebind_new_scope");
supplyLeave.Call("RetireScope");
Check(!supplyLeave.DrainSupplyReply(supplyLeavingReply)&&!supplyLeave.Client.CanRefillBladeTestGas,"later_scope_cannot_consume_old_reply_prefix");
await using var supplyCold=await Harness.Create();
supplyCold.PublishState(supplyCold.StateValue with{StateSequence=1,MovementSession=new string('d',32),NextCastSequence=3,PlayerRevision=21,Revision=8,Gas=supplyThirdReply.Receipt!.GasAfter,GasSupplyPolicy=MobileBladeGasSupplyContract.Policy});
Check(supplyCold.Client.HasBladeTestGasSupply&&supplyCold.Client.BladeRootEnduranceState!.Gas!.Current==10&&!supplyCold.Client.BladeTestGasRefillPending,"new_scope_admits_confirmed_new_policy_without_old_authorization");
Reject(()=>supplyCold.PublishState(supplyCold.StateValue with{StateSequence=2,GasSupplyPolicy=null}),"mobile_tumo_demo_state_domain","new_gas_policy_requires_exact_supply_capability");
// Public observer controls are synthetic wire receipts, independent of local187.
await using var observer = await Harness.Create();
observer.PublishState(observer.StateValue with { StateSequence=1, MovementSession=new string('a',32) });
Check(!observer.Client.CanUseBladeObserver,"old_server_without_observer_acceptance_keeps_owner_only");
observer.EnableObserver();
var observerStart=observer.ObserverStart(1);
Check(MobileBladeObserverContract.IsStartValid(observerStart)&&observer.Client.CanUseBladeObserver,"exact_public35_observer_scope_and_catalog");
observer.ObserverControl(observerStart); // Unknown caster is permanently non-replayable.
observer.CreateObserverCaster();observer.ObserverControl(observerStart);observer.ObserverStage(observerStart,193);
Check(observer.Client.BladeObserverEvents.Count==0,"unknown_then_known82_does_not_replay_start_or193");
var observerDigest=observer.ObserverStart(2) with {Definition=observer.Luohan with{ConfigurationDigest=new string('e',64)}};
observer.ObserverControl(observerDigest);observer.ObserverStage(observerDigest,193);
Check(observer.Client.BladeObserverEvents.Count==0,"shape_only_other_digest_cannot_authorize_public_action");
var observerWrongScope=observer.ObserverStart(3) with{ObserverMovementSession=new string('b',32)};
observer.ObserverControl(observerWrongScope);observer.ObserverStage(observerWrongScope,193);
Check(observer.Client.BladeObserverEvents.Count==0,"other_observer_session_cannot_authorize_public_action");
Reject(()=>observer.ObserverControl(observer.ObserverStart(4) with{Definition=observer.Fuhu}),"blade_observer_start_shape","public_glove_group_rejects_staff_skill");
observer.ObserverEquip(1001);observer.ObserverControl(observer.ObserverStart(5));observer.ObserverStage(observer.ObserverStart(5),193);
Check(observer.Client.BladeObserverEvents.Count==0,"known_remote_blade_does_not_claim_glove35");
observer.ObserverEquip(1010);Check(((PlayerCreateBody)observer.ObserverCaster.Snapshot().Body).Player.VisibleEquipment.Single().Item.TypeId==1010,"remote417_true_staff_identity_is_projected");
Reject(()=>observer.World(MobileWorldCodec.EncodeEquipmentReload(new(observer.ObserverGuid,[observer.ObserverItem(1005,wrongIdentity:true)]))),"blade_observer_equipment_identity","remote417_cannot_borrow_owner_or_blade_identity");
observer.ObserverEquip(1005);
Check(((PlayerCreateBody)observer.ObserverCaster.Snapshot().Body).Player.VisibleEquipment.Single().Item.Guid==MobileLuohanWeaponCatalog.WireGuid(43),"remote417_true_glove43_identity_is_projected");
var observerOwn=await observer.Cast(1038); // This real local187 remains independently pending.
var observerOwnState=observer.Client.BladeRootEnduranceState;var observerOwnCooldown=observer.Client.BladeCooldownFor(1038);int observerOwnEvents=observer.Client.BladeRootEnduranceEvents.Count;
var observerNormal=observer.ObserverStart(6);observer.ObserverControl(observerNormal);observer.ObserverStage(observerNormal,193);
Check(observer.Client.BladeObserverEvents.Count==1&&observer.Client.BladeObserverEvents[^1].Start.CastSerial==6&&observer.Client.BladeRootEndurancePending,"remote193_does_not_require_or_replace_local_pending");
var observerChant=observer.Client.BladeObserverEvents[^1];
Check(observer.Client.CurrentBladeObserverEvent(observerChant)&&ReferenceEquals(observerChant.Caster,observer.ObserverCaster)&&observerChant.Caster.Guid!=observer.Hero,"public_receipt_captures_exact_remote82_creation");
Check(observer.Client.RemotePlayerScope!.Project(observer.ObserverCaster).HeadingDegrees==90,"actual_remote193_updates_original_real_facing");
observer.ObserverStage(observerNormal with{CastSerial=99},194);
Check(observer.Client.BladeObserverEvents.Count==1,"other_serial_cannot_advance_public_root");
observer.ObserverStage(observerNormal,194);observer.ObserverStage(observerNormal,195);
var observerImpact=observer.ObserverImpact(observerNormal,2,25,1440,1415);
Reject(()=>observer.ObserverHurt(observerImpact),"blade_observer_hurt_without_witness","remote176_requires_exact_prior_public_witness");
Reject(()=>observer.ObserverControl(observerImpact with{Witness=observerImpact.Witness! with{TargetCreationGeneration=2}}),"blade_observer_impact_witness","wrong_target_server_generation_witness_rejected");
observer.ObserverControl(observerImpact);observer.ObserverHurt(observerImpact);
Check(observer.Client.BladeObserverEvents.Count==4&&observer.Client.BladeObserverEvents[^1] is{Kind:MobileTumoDemoEventKind.Hurt,Damage:25,FinalHp:1415},"matched_public_witness176_consumed_once");
Reject(()=>observer.ObserverHurt(observerImpact),"blade_observer_hurt_without_witness","duplicate_no_serial176_cannot_repeat_feedback");
observer.ObserverStop(observerNormal);
Check(observer.Client.BladeObserverEvents.Count==5&&observer.Client.BladeObserverEvents[^1].Kind==MobileTumoDemoEventKind.Stop&&observer.Client.CurrentBladeObserverEvent(observerChant),"normal197_retires_action_but_current_creation_feedback_remains_valid");
Check(ReferenceEquals(observerOwnState,observer.Client.BladeRootEnduranceState)&&observer.Client.Presentation.CurrentMp==100&&observer.Client.BladeRootEnduranceState!.Gas!.Current==10&&observer.Client.BladeCooldownFor(1038)==observerOwnCooldown&&observer.Client.BladeRootEnduranceEvents.Count==observerOwnEvents&&observer.Client.BladeRootEndurancePending,"public_root_does_not_mutate_private_state_resources_cooldowns_or_events");
observer.Accept(observerOwn);observer.Stop(observerOwn,true);observer.Ready();
observer.ObserverControl(observerNormal);observer.ObserverStage(observerNormal,193);
Check(observer.Client.BladeObserverEvents.Count==5,"retired_publication_is_not_rearmed");
var observerZero=observer.ObserverStart(7);observer.ObserverControl(observerZero);observer.ObserverStage(observerZero,193);observer.ObserverStage(observerZero,194);observer.ObserverStage(observerZero,195);
Reject(()=>observer.ObserverStop(observerZero),"blade_observer_stop_order","normal197_requires_consumed_public_impact");
var observerMiss=observer.ObserverImpact(observerZero,1,0,1415,1415);observer.ObserverControl(observerMiss);observer.ObserverHurt(observerMiss);observer.ObserverStop(observerZero);
Check(observer.Client.BladeObserverEvents[^2] is{AttackResult:1,Damage:0},"public_zero_miss_consumes_ordinal_and_allows_normal197");
var observerFatal=observer.ObserverStart(8);observer.ObserverControl(observerFatal);observer.ObserverStage(observerFatal,193);observer.ObserverStage(observerFatal,194);observer.ObserverStage(observerFatal,195);
observer.Health(0);observer.Die();var observerFatalWitness=observer.ObserverImpact(observerFatal,2,1415,1415,0);observer.ObserverControl(observerFatalWitness);observer.ObserverHurt(observerFatalWitness);observer.ObserverStop(observerFatal);
var observerFatalEvent=observer.Client.BladeObserverEvents[^2];
Check(observer.Target.Snapshot().Body.Unit.IsDead&&observer.Scope.Project(observer.Target).Health64==0&&observer.Client.CurrentBladeObserverEvent(observerFatalEvent),"real85_171_same_creation_retains_confirmed_fatal_tail");
observer.Recreate();
Check(!observer.Client.CurrentBladeObserverEvent(observerFatalEvent)&&observer.Client.BladeObserverEvents.Count==0&&observer.Scope.Project(observer.Target).Health64==1440,"83_new82_invalidates_old_receipts_and_resets_actual_hp");
var observerOldLife=observer.ObserverStart(9);observer.ObserverControl(observerOldLife);observer.ObserverStage(observerOldLife,193);
Check(observer.Client.BladeObserverEvents.Count==0,"new_target82_does_not_accept_old_server_creation");
var observerNewLife=observer.ObserverStart(10) with{TargetCreationGeneration=2};observer.ObserverControl(observerNewLife);observer.ObserverStage(observerNewLife,193);
Check(observer.Client.BladeObserverEvents.Count==1,"new_target82_accepts_fresh_server_generation_only");
observer.ObserverStop(observerNewLife,true);var observerBeforeLeave=observer.Client.BladeObserverEvents[^1];
observer.World(MobileWorldCodec.EncodeRemoveObject(observer.ObserverGuid));observer.CreateObserverCaster();
Check(!observer.Client.CurrentBladeObserverEvent(observerBeforeLeave)&&observer.Client.BladeObserverEvents.Count==0,"remote83_new82_retires_previous_caster_creation");
var observerOldCaster=observer.ObserverStart(11) with{TargetCreationGeneration=2};observer.ObserverControl(observerOldCaster);observer.ObserverStage(observerOldCaster,193);
Check(observer.Client.BladeObserverEvents.Count==0,"new_caster82_rejects_old_public_generation");
var observerNewCaster=observer.ObserverStart(12) with{CasterCreationGeneration=2,TargetCreationGeneration=2};observer.ObserverControl(observerNewCaster);observer.ObserverStage(observerNewCaster,193);
Check(observer.Client.BladeObserverEvents.Count==1,"fresh_caster_and_target_generations_bind_new_root");
observer.Call("RetireTumoDemo");observer.Field("<Phase>k__BackingField",MobileBootstrapPhase.Leaving);observer.ObserverStage(observerNewCaster,194);observer.ObserverControl(observer.ObserverImpact(observerNewCaster,2,10,1440,1430));
Check(!observer.Client.CanUseBladeObserver&&observer.Client.BladeObserverEvents.Count==0,"leaving_discards_controls_and_stages_without_rebinding_or_local_pending");

// V2 grants only the exact three additional true1005 definitions; V1 remains35.
await using var gloveObserver = await Harness.Create();
var gloveAuth=(AuthRequest)gloveObserver.Call("PrepareTumoDemoAuthentication",Op.AuthLogin,new AuthRequest())!;
Check(gloveAuth.BladeRootObserver&&gloveAuth.BladeRootObserverGloveGroup,"root_auth_requests_both_observer_capabilities");
var gloveResume=(ResumeRequest)gloveObserver.Call("PrepareTumoDemoAuthentication",Op.AuthResume,new ResumeRequest())!;
Check(gloveResume.BladeRootObserver&&gloveResume.BladeRootObserverGloveGroup,"root_resume_requests_same_glove_group_capability");
Reject(()=>gloveObserver.Call("AcceptTumoDemoAuthentication",new AuthResult{BladeRootEnduranceAccepted=true,BladeRootObserverGloveGroupAccepted=true}),"blade_observer_glove_group_unrequested_capability","group_accepted_without_base_observer_is_rejected");
gloveObserver.Call("AcceptTumoDemoAuthentication",new AuthResult{BladeRootEnduranceAccepted=true,BladeRootObserverAccepted=true});
gloveObserver.PublishState(gloveObserver.StateValue with{StateSequence=1,MovementSession=new string('a',32)});gloveObserver.EnableObserver();gloveObserver.CreateObserverCaster();
Check(gloveObserver.Client.CanUseBladeObserver&&!gloveObserver.Client.CanUseBladeObserverGloveGroup,"old_server_base_acceptance_keeps35_without_silent_group_expansion");
Reject(()=>gloveObserver.ObserverControl(gloveObserver.ObserverStart(1,11070)),"blade_observer_glove_group_capability","valid_v2_requires_explicit_group_acceptance");
gloveObserver.Call("AcceptTumoDemoAuthentication",new AuthResult{BladeRootEnduranceAccepted=true,BladeRootObserverAccepted=true,BladeRootObserverGloveGroupAccepted=true});
Check(gloveObserver.Client.CanUseBladeObserverGloveGroup,"confirmed_group_acceptance_enables_v2");
Reject(()=>gloveObserver.ObserverControl(gloveObserver.ObserverStart(2,11070) with{PolicyId=MobileBladeObserverContract.PolicyId,PolicyVersion=1}),"blade_observer_start_shape","new_definition_cannot_borrow_v1_policy");
Reject(()=>gloveObserver.ObserverControl(gloveObserver.ObserverStart(3) with{PolicyId=MobileBladeObserverContract.GloveGroupPolicyId,PolicyVersion=2}),"blade_observer_start_shape","old35_keeps_exact_v1_policy");
var gloveBadDigest=gloveObserver.ObserverStart(4,11072) with{Definition=gloveObserver.Weituo with{ConfigurationDigest=new string('e',64)}};
gloveObserver.ObserverControl(gloveBadDigest);gloveObserver.ObserverStage(gloveBadDigest,193);
Check(gloveObserver.Client.BladeObserverEvents.Count==0,"new_group_also_requires_full_confirmed_definition_digest");
var gloveOwn=await gloveObserver.Cast(1038);
var gloveOwnState=gloveObserver.Client.BladeRootEnduranceState;var gloveOwnCooldown=gloveObserver.Client.BladeCooldownFor(1038);int gloveOwnEvents=gloveObserver.Client.BladeRootEnduranceEvents.Count;
uint gloveSerial=10;
foreach(int gloveDisplay in new[]{11070,11072,11073})
{
    var gloveStart=gloveObserver.ObserverStart(gloveSerial++,gloveDisplay);int gloveBefore=gloveObserver.Client.BladeObserverEvents.Count;
    gloveObserver.ObserverControl(gloveStart);gloveObserver.ObserverStage(gloveStart,193);gloveObserver.ObserverStage(gloveStart,194);gloveObserver.ObserverStage(gloveStart,195);
    Check(gloveObserver.Client.BladeObserverEvents.Count==gloveBefore+3&&gloveObserver.Client.BladeObserverEvents[^1].Start.Definition==gloveObserver.Definition(gloveDisplay),$"group_{gloveDisplay}_stages_hold_actual_definition");
    Reject(()=>gloveObserver.ObserverStop(gloveStart),"blade_observer_stop_order",$"group_{gloveDisplay}_normal_stop_requires_consumed_impact");
    var gloveHit=gloveObserver.ObserverImpact(gloveStart,gloveDisplay==11070?1:2,gloveDisplay==11070?0:25,1440,gloveDisplay==11070?1440:1415);
    Reject(()=>gloveObserver.ObserverControl(gloveHit with{PolicyId=MobileBladeObserverContract.PolicyId,PolicyVersion=1}),"blade_observer_impact_witness",$"group_{gloveDisplay}_impact_must_keep_v2_policy");
    Reject(()=>gloveObserver.ObserverControl(gloveHit with{Witness=gloveHit.Witness! with{DefinitionId=gloveObserver.Luohan.DefinitionId}}),"blade_observer_impact_witness",$"group_{gloveDisplay}_other_definition_cannot_match_no_serial176");
    gloveObserver.ObserverControl(gloveHit);gloveObserver.ObserverHurt(gloveHit);gloveObserver.ObserverStop(gloveStart);
    Check(gloveObserver.Client.BladeObserverEvents.Count==gloveBefore+5&&gloveObserver.Client.BladeObserverEvents[^2].Damage==gloveHit.Witness!.Damage&&gloveObserver.Client.CurrentBladeObserverEvent(gloveObserver.Client.BladeObserverEvents[^2]),$"group_{gloveDisplay}_exact_impact_including_zero_consumed_once");
    Check(ReferenceEquals(gloveOwnState,gloveObserver.Client.BladeRootEnduranceState)&&gloveObserver.Client.BladeRootEnduranceState!.Gas!.Current==10&&gloveObserver.Client.Presentation.CurrentMp==100&&gloveObserver.Client.BladeCooldownFor(1038)==gloveOwnCooldown&&gloveObserver.Client.BladeRootEnduranceEvents.Count==gloveOwnEvents&&gloveObserver.Client.BladeRootEndurancePending,$"group_{gloveDisplay}_private_pending_state_resources_cd_unchanged");
}
gloveObserver.Accept(gloveOwn);gloveObserver.Stop(gloveOwn,true);gloveObserver.Ready();
var gloveLeave=gloveObserver.ObserverStart(20,11073);gloveObserver.ObserverControl(gloveLeave);gloveObserver.ObserverStage(gloveLeave,193);
var gloveOldEvent=gloveObserver.Client.BladeObserverEvents[^1];gloveObserver.World(MobileWorldCodec.EncodeRemoveObject(gloveObserver.ObserverGuid));gloveObserver.CreateObserverCaster();
Check(!gloveObserver.Client.CurrentBladeObserverEvent(gloveOldEvent)&&gloveObserver.Client.BladeObserverEvents.Count==0,"group_remote83_new82_retires_held39_before_impact");
var gloveOldCaster=gloveObserver.ObserverStart(21,11070);gloveObserver.ObserverControl(gloveOldCaster);gloveObserver.ObserverStage(gloveOldCaster,193);
Check(gloveObserver.Client.BladeObserverEvents.Count==0,"group_new82_cannot_rebind_previous_caster_generation");
var gloveNewCaster=gloveObserver.ObserverStart(22,11070) with{CasterCreationGeneration=2};gloveObserver.ObserverControl(gloveNewCaster);gloveObserver.ObserverStage(gloveNewCaster,193);
Check(gloveObserver.Client.BladeObserverEvents.Count==1,"group_fresh_caster_generation_binds_new36");
gloveObserver.Call("RetireTumoDemo");gloveObserver.Field("<Phase>k__BackingField",MobileBootstrapPhase.Leaving);gloveObserver.ObserverStage(gloveNewCaster,194);
Check(!gloveObserver.Client.CanUseBladeObserverGloveGroup&&gloveObserver.Client.BladeObserverEvents.Count==0,"group_scope_retirement_blocks_delayed_stages");
// Complete V3 adds representative single, two-impact, glove41 and nonzero-chant46 branches.
await using var completeObserver=await Harness.Create();
var completeAuth=(AuthRequest)completeObserver.Call("PrepareTumoDemoAuthentication",Op.AuthLogin,new AuthRequest())!;
var completeResume=(ResumeRequest)completeObserver.Call("PrepareTumoDemoAuthentication",Op.AuthResume,new ResumeRequest())!;
Check(completeAuth.BladeRootObserverComplete&&completeResume.BladeRootObserverComplete,"complete_auth_resume_request_explicit_v3_capability");
Reject(()=>completeObserver.Call("AcceptTumoDemoAuthentication",new AuthResult{BladeRootEnduranceAccepted=true,BladeRootObserverCompleteAccepted=true}),"blade_observer_complete_unrequested_capability","complete_acceptance_requires_base_observer");
completeObserver.Call("AcceptTumoDemoAuthentication",new AuthResult{BladeRootEnduranceAccepted=true,BladeRootObserverAccepted=true,BladeRootObserverGloveGroupAccepted=true});
completeObserver.PublishState(completeObserver.StateValue with{StateSequence=1,MovementSession=new string('a',32)});completeObserver.EnableObserver();completeObserver.CreateObserverCaster();
Check(completeObserver.Client.CanUseBladeObserverGloveGroup&&!completeObserver.Client.CanUseBladeObserverComplete,"v1_v2_server_does_not_implicitly_authorize_v3");
Reject(()=>completeObserver.ObserverControl(completeObserver.ObserverStart(1,11046)),"blade_observer_complete_capability","valid_complete_start_requires_accepted_v3");
completeObserver.Call("AcceptTumoDemoAuthentication",new AuthResult{BladeRootEnduranceAccepted=true,BladeRootObserverAccepted=true,BladeRootObserverGloveGroupAccepted=true,BladeRootObserverCompleteAccepted=true});
Check(completeObserver.Client.CanUseBladeObserverComplete,"complete_capability_confirmed_in_current_scope");
Reject(()=>completeObserver.ObserverControl(completeObserver.ObserverStart(2,1038) with{PolicyId=MobileBladeObserverContract.GloveGroupPolicyId,PolicyVersion=2}),"blade_observer_start_shape","v3_blade_cannot_borrow_glove_v2_policy");
var completeOwn=await completeObserver.Cast(1038);var completeOwnState=completeObserver.Client.BladeRootEnduranceState;var completeOwnCooldown=completeObserver.Client.BladeCooldownFor(1038);int completeOwnEvents=completeObserver.Client.BladeRootEnduranceEvents.Count;
uint completeSerial=10;
foreach(int completeDisplay in new[]{1038,11041,11038,11075,11046})
{
    var completeDefinition=completeObserver.Definition(completeDisplay);uint completeWeapon=checked((uint)completeDefinition.Requirement!.WeaponType);
    completeObserver.ObserverEquip(completeWeapon==1005?1001u:1005u);
    var completeWrongWeapon=completeObserver.ObserverStart(completeSerial++,completeDisplay);int completeBefore=completeObserver.Client.BladeObserverEvents.Count;
    completeObserver.ObserverControl(completeWrongWeapon);completeObserver.ObserverStage(completeWrongWeapon,193);
    Check(completeObserver.Client.BladeObserverEvents.Count==completeBefore,$"complete_{completeDisplay}_requires_exact_visible_weapon_type");
    completeObserver.ObserverEquip(completeWeapon);
    var completeStart=completeObserver.ObserverStart(completeSerial++,completeDisplay);completeObserver.ObserverControl(completeStart);completeObserver.ObserverStage(completeStart,193);
    Check(completeObserver.Client.BladeObserverEvents[^1].AnimationTime==completeDefinition.ChantMilliseconds,$"complete_{completeDisplay}_193_uses_actual_held_chant");
    completeObserver.ObserverStage(completeStart,194);var completeGoPosition=new Vector3f(-3.5f,.875f,6.25f);completeObserver.ObserverStage(completeStart,195,completeGoPosition);
    Check(completeObserver.Client.BladeObserverEvents[^1] is {Kind:MobileTumoDemoEventKind.Cast} publicStage && publicStage.TargetPosition==completeGoPosition && publicStage.Position!=completeGoPosition,$"observer_{completeDisplay}_195_keeps_exact_wire_target_position");
    int completeExpected=MobileBladeRootCombatContract.ExpectedImpactCount(completeDefinition);
    var completeFirst=completeObserver.ObserverImpact(completeStart,2,15,1440,1425);
    if(completeExpected==2)
        Reject(()=>completeObserver.ObserverControl(completeObserver.ObserverImpact(completeStart,2,15,1440,1425,2)),"blade_observer_impact_witness",$"complete_{completeDisplay}_ordinal2_cannot_skip_first");
    completeObserver.ObserverControl(completeFirst);completeObserver.ObserverHurt(completeFirst);
    Check(completeObserver.Client.BladeObserverEvents[^1].ImpactOrdinal==1,$"complete_{completeDisplay}_event_carries_verified_first_ordinal");
    Reject(()=>completeObserver.ObserverHurt(completeFirst),"blade_observer_hurt_without_witness",$"complete_{completeDisplay}_duplicate_raw176_without_new_witness_rejected");
    if(completeExpected==2)
    {
        Reject(()=>completeObserver.ObserverStop(completeStart),"blade_observer_stop_order",$"complete_{completeDisplay}_normal197_waits_for_second_impact");
        Reject(()=>completeObserver.ObserverControl(completeFirst),"blade_observer_impact_witness",$"complete_{completeDisplay}_duplicate_witness1_cannot_rearm");
        var completeSecond=completeObserver.ObserverImpact(completeStart,2,15,1440,1425,2);
        completeObserver.ObserverControl(completeSecond);completeObserver.ObserverHurt(completeSecond);
        Check(completeObserver.Client.BladeObserverEvents[^1] is{ImpactOrdinal:2,Damage:15,FinalHp:1425},$"complete_{completeDisplay}_same_value176_uses_second_exact_witness");
    }
    completeObserver.ObserverStop(completeStart);
    Check(completeObserver.Client.BladeObserverEvents[^1].Kind==MobileTumoDemoEventKind.Stop&&ReferenceEquals(completeOwnState,completeObserver.Client.BladeRootEnduranceState)&&completeObserver.Client.BladeRootEnduranceState!.Gas!.Current==10&&completeObserver.Client.Presentation.CurrentMp==100&&completeObserver.Client.BladeCooldownFor(1038)==completeOwnCooldown&&completeObserver.Client.BladeRootEnduranceEvents.Count==completeOwnEvents&&completeObserver.Client.BladeRootEndurancePending,$"complete_{completeDisplay}_normal_plan_keeps_private_owner_state_cd_and_pending");
}
completeObserver.Accept(completeOwn);completeObserver.Stop(completeOwn,true);completeObserver.Ready();
completeObserver.ObserverEquip(1001);
var completeSkip=completeObserver.ObserverStart(30,11038);completeObserver.ObserverControl(completeSkip);completeObserver.ObserverStage(completeSkip,193);completeObserver.ObserverStage(completeSkip,194);completeObserver.ObserverStage(completeSkip,195);
completeObserver.Health(0);completeObserver.Die();
var completeFatal=completeObserver.ObserverImpact(completeSkip,2,1440,1440,0,1,true);
completeObserver.ObserverControl(completeFatal);
Reject(()=>completeObserver.ObserverStop(completeSkip),"blade_observer_stop_order","fatal_skip_control_alone_cannot_complete_without176");
completeObserver.ObserverHurt(completeFatal);
Reject(()=>completeObserver.ObserverControl(completeObserver.ObserverImpact(completeSkip,2,0,0,0,2)),"blade_observer_impact_witness","consumed_fatal_skip_forbids_second_impact");
completeObserver.ObserverStop(completeSkip);var completeFatalEvent=completeObserver.Client.BladeObserverEvents[^2];
Check(completeFatalEvent.ImpactOrdinal==1&&completeObserver.Client.CurrentBladeObserverEvent(completeFatalEvent),"fatal_first176_consumes_skip_and_same_creation_tail_remains_current");
completeObserver.Recreate();Check(!completeObserver.Client.CurrentBladeObserverEvent(completeFatalEvent),"complete_new_target_creation_clears_fatal_old_root");
completeObserver.ObserverEquip(1010);var completeEarly=completeObserver.ObserverStart(31,11046) with{TargetCreationGeneration=2};completeObserver.ObserverControl(completeEarly);completeObserver.ObserverStage(completeEarly,193);completeObserver.ObserverStop(completeEarly,true);
Check(completeObserver.Client.BladeObserverEvents.Count==2&&completeObserver.Client.BladeObserverEvents[^1].IsCanceled,"fuhu633_chant_can_cancel_before194_without_impact");
completeObserver.ObserverEquip(1001);var completeLeave=completeObserver.ObserverStart(32,11041) with{TargetCreationGeneration=2};completeObserver.ObserverControl(completeLeave);completeObserver.ObserverStage(completeLeave,193);completeObserver.ObserverStage(completeLeave,194);completeObserver.ObserverStage(completeLeave,195);
var completeLeaveHit=completeObserver.ObserverImpact(completeLeave,1,0,1440,1440);completeObserver.ObserverControl(completeLeaveHit);completeObserver.ObserverHurt(completeLeaveHit);
completeObserver.Call("RetireTumoDemo");completeObserver.Field("<Phase>k__BackingField",MobileBootstrapPhase.Leaving);completeObserver.ObserverControl(completeObserver.ObserverImpact(completeLeave,2,15,1440,1425,2));
Check(!completeObserver.Client.CanUseBladeObserverComplete&&completeObserver.Client.BladeObserverEvents.Count==0,"complete_leave_after_first_zero_cannot_consume_late_second_witness");
//150: actual wire-shaped enemy receipts and original life packets, on this same fixture thread.
await using var enemy=await Harness.Create();enemy.PublishState(enemy.StateValue with{StateSequence=1,MovementSession=new string('a',32)});enemy.EnableObserver();enemy.CreateObserverCaster();enemy.ReceiveMp(100);
Check(!enemy.Client.HeroLifeEnabled&&!enemy.Client.CanUseBladeRootEnemyCombat,"old_root_server_keeps_previous_life_behavior");
Reject(()=>enemy.Call("AcceptTumoDemoAuthentication",new AuthResult{BladeRootEnduranceAccepted=true,BladeRootEnemyCombatAccepted=true}),"blade_enemy_unrequested_capability","enemy_capability_requires_root_and_base_observer");
enemy.Call("AcceptTumoDemoAuthentication",new AuthResult{BladeRootEnduranceAccepted=true,BladeRootObserverAccepted=true,BladeRootEnemyCombatAccepted=true});enemy.Call("InstallHeroLife",false);
Check(enemy.Client.HeroLifeEnabled&&enemy.Client.CanUseBladeRootEnemyCombat&&enemy.Client.BladeEnemyReviveHp==53&&enemy.Client.CanMutateLivingHero,"current_root_accepted_enables_original_life_with_exact_NEW53");
var enemyOwnState=enemy.Client.BladeRootEnduranceState;var enemyOwnGas=enemyOwnState!.Gas;var enemyOwnCooldown=enemy.Client.BladeCooldownFor(1038);
var enemyHit=enemy.EnemyWitness(1,8,92);enemy.EnemyControl(enemyHit);
Check(enemy.Client.Presentation.CurrentHp==100&&enemy.Client.BladeEnemyCombatEvents.Count==0,"2966_authorizes_no_predicted_hp_or_animation");
Reject(()=>enemy.EnemyHurt(enemyHit with{Damage=9}),"blade_enemy_hurt_witness_mismatch","176_must_match_exact_committed_damage");enemy.EnemyHurt(enemyHit);
Check(enemy.Client.BladeEnemyCombatEvents.Count==1&&enemy.Client.Presentation.CurrentHp==100,"actual176_emits_one_receipt_without_writing_hp");
Reject(()=>enemy.EnemyHurt(enemyHit),"blade_enemy_hurt_without_witness","duplicate176_cannot_reuse_authority");enemy.HeroHealth(92);
Check(enemy.Client.Presentation.CurrentHp==92&&enemy.Client.CanMutateLivingHero,"actual85_independently_updates_same_hero_creation");
enemy.EnemyControl(enemyHit);Reject(()=>enemy.EnemyHurt(enemyHit),"blade_enemy_hurt_without_witness","duplicate_publication_never_rearms");
var enemyZero=enemy.EnemyWitness(2,0,92) with{AttackResult=1};enemy.EnemyControl(enemyZero);enemy.EnemyHurt(enemyZero);
Check(enemy.Client.BladeEnemyCombatEvents.Count==2&&enemy.Client.BladeEnemyCombatEvents[^1].Witness.Damage==0,"miss_zero_consumes_exact_witness_once");
var enemyWrong=enemy.EnemyWitness(3,1,91) with{NpcCreationGeneration=2};enemy.EnemyControl(enemyWrong);
Reject(()=>enemy.EnemyHurt(enemyWrong),"blade_enemy_hurt_without_witness","same_npc_entry_cannot_change_server_generation");
// A real accepted owner root ends before the fatal NPC transaction; no cost refund or private-state reset.
var enemyCast=await enemy.Cast(1038);enemy.Accept(enemyCast);enemy.Stop(enemyCast,true);
var enemyFatal=enemy.EnemyWitness(4,92,0);enemy.EnemyControl(enemyFatal);enemy.EnemyHurt(enemyFatal);var enemyFatalEvent=enemy.Client.BladeEnemyCombatEvents[^1];enemy.HeroHealth(0);enemy.PlayerLife(enemy.Hero,true);
Check(enemy.Client.HeroLife.State==MobileHeroLifeState.Dead&&!enemy.Client.CanMutateLivingHero&&enemy.Client.CanRequestDefaultRevive&&!enemy.HasHeldRoot,"cancel197_then_fatal176_85_171_stops_root_and_arms_explicit_revive");
Check(enemy.Client.CurrentBladeEnemyCombatEvent(enemyFatalEvent)&&ReferenceEquals(enemy.Client.BladeRootEnduranceState,enemyOwnState)&&enemy.Client.BladeRootEnduranceState!.Gas==enemyOwnGas&&enemy.Client.BladeCooldownFor(1038)==enemyOwnCooldown&&enemy.Client.Presentation.CurrentMp==100,"same_creation_death_preserves_confirmed_tail_private_Gas_CD_and_MP");
Check(!enemy.Client.TryCastBladeRootEndurance(enemy.Target,1038)&&!enemy.Client.CanRefillBladeTestGas&&!enemy.Client.RequestRepeatedStop(),"dead_hero_cannot_cast_supply_or_move");
Check(enemy.Client.TryRequestDefaultRevive()&&!enemy.Client.TryRequestDefaultRevive(),"explicit159_one_current_death_request_only");var enemyReviveWire=await enemy.ReadWire();var enemyReviveReader=new PacketReader(enemyReviveWire.Payload);
Check(enemyReviveWire.Opcode==159&&enemyReviveReader.I8()==2&&enemyReviveReader.Remaining==0,"revive_sends_original159_method2");
enemy.HeroHealth(50);Check(!enemy.Client.CanMutateLivingHero,"root_revive_cannot_use_legacy50_health");enemy.HeroHealth(53);Check(enemy.Client.HeroLife.State==MobileHeroLifeState.Reviving&&!enemy.Client.CanMutateLivingHero,"positive85_alone_cannot_complete_revive");enemy.PlayerLife(enemy.Hero,false);
Check(enemy.Client.HeroLife.State==MobileHeroLifeState.Alive&&enemy.Client.CanMutateLivingHero&&enemy.Client.Presentation.CurrentHp==53&&enemy.Client.Presentation.CurrentMaxHp==105&&!enemy.Client.CurrentBladeEnemyCombatEvent(enemyFatalEvent),"current172_plus_exact53_85_complete_original_idle_life");
var enemyRefresh=await enemy.ReadWire();Check(enemyRefresh.Opcode==MobileTumoDemoOp.StateRequest,"revive_requests_current_root_state_without_recasting");
// Remote recipients receive public percentage HP, never the target owner's resource state.
enemy.RemoteHealth(100);var enemyRemote=enemy.EnemyWitness(5,8,92,remote:true);enemy.EnemyControl(enemyRemote);enemy.EnemyHurt(enemyRemote);
Check(enemy.Client.BladeEnemyCombatEvents[^1].RemoteTarget==enemy.ObserverCaster&&enemy.Client.Presentation.CurrentHp==53&&ReferenceEquals(enemy.Client.BladeRootEnduranceState,enemyOwnState),"remote176_targets_current_other_player_without_mutating_local_hp_or_state");
enemy.RemoteHealth(0);enemy.PlayerLife(enemy.ObserverGuid,true);var enemyRemoteEvent=enemy.Client.BladeEnemyCombatEvents[^1];
Check(enemy.ObserverCaster.Snapshot().Body.Unit.IsDead&&enemy.Client.CurrentBladeEnemyCombatEvent(enemyRemoteEvent),"remote171_preserves_same_creation_confirmed_receipt");
enemy.World(MobileWorldCodec.EncodeRemoveObject(enemy.ObserverGuid));enemy.CreateObserverCaster(dead:true,percent:true);
Check(!enemy.Client.CurrentBladeEnemyCombatEvent(enemyRemoteEvent)&&enemy.ObserverCaster.Snapshot().Body.Unit.IsDead,"remote83_new_dead82_replaces_creation_and_clears_old_receipt");
enemy.World(MobileWorldCodec.EncodeRemoveObject(enemy.ObserverGuid));enemy.CreateObserverCaster(percent:true);
var enemyLate=enemy.EnemyWitness(6,8,92,remote:true);enemy.EnemyControl(enemyLate);Reject(()=>enemy.EnemyHurt(enemyLate),"blade_enemy_hurt_without_witness","new_player82_cannot_reuse_old_server_creation");
var enemyFresh=enemyLate with{PublicationId=Guid.NewGuid().ToString("N"),TargetCreationGeneration=2};enemy.EnemyControl(enemyFresh);enemy.EnemyHurt(enemyFresh);
Check(enemy.Client.CurrentBladeEnemyCombatEvent(enemy.Client.BladeEnemyCombatEvents[^1]),"fresh_player_creation_accepts_only_new_bound_generation");
await using var enemyOld=await Harness.Create();enemyOld.Ready();enemyOld.EnableObserver();enemyOld.CreateObserverCaster(dead:true,percent:true);
Check(enemyOld.ObserverCaster.Snapshot().Body.Unit.IsDead&&!enemyOld.Client.HeroLifeEnabled,"old_observer_cap_can_receive_dead_fresh82_without_new171_or2966");
enemyOld.World(MobileWorldCodec.EncodeRemoveObject(enemyOld.ObserverGuid));enemyOld.CreateObserverCaster(percent:true);
Check(!enemyOld.ObserverCaster.Snapshot().Body.Unit.IsDead,"old_observer_revive83_alive82_uses_new_creation");
await using var enemyCold=await Harness.Create();enemyCold.Ready();enemyCold.EnableObserver();enemyCold.Field("_bladeRootEnemyCombatAccepted",true);enemyCold.ReceiveMp(100);enemyCold.HeroHealth(0);enemyCold.Call("InstallHeroLife",true);
Check(enemyCold.Client.HeroLife.State==MobileHeroLifeState.Dead&&enemyCold.Client.CanRequestDefaultRevive&&enemyCold.Client.BladeEnemyCombatEvents.Count==0,"cold_dead82_installs_death_without_replaying_counter");
var enemyLast=enemy.Client.BladeEnemyCombatEvents[^1];enemy.Call("RetireTumoDemo");enemy.Field("<Phase>k__BackingField",MobileBootstrapPhase.Leaving);enemy.EnemyControl(enemyFresh with{PublicationId=Guid.NewGuid().ToString("N"),CounterSequence=7});
Check(!enemy.Client.CurrentBladeEnemyCombatEvent(enemyLast)&&enemy.Client.BladeEnemyCombatEvents.Count==0,"scope_retirement_discards_enemy_witness_and_feedback");
//153: actual original215/217 data path; no predicted attack, cost or new NPC creation.
await using var chase=await Harness.Create(chase:true);chase.Ready();chase.ReceiveMp(100);
var chaseInitial=chase.Target.Snapshot().Body.Locatable.Position;
var chaseEndpoint=new Vector3f(chaseInitial.X-8,0,chaseInitial.Z);
var chasePath=Harness.ChasePath(chase.Npc,chaseInitial,chaseEndpoint);
Check(!chase.Client.CanUseBladeRootEnemyChase&&chase.Scope.Project(chase.Target).Health64==1440,"chase_is_not_enabled_by_mode_or_speed_alone");
Reject(()=>chase.World(chasePath),"mobile_profile_forbids_world_opcode","unaccepted_chase215_fails_closed");
Reject(()=>chase.Call("AcceptTumoDemoAuthentication",new AuthResult{BladeRootEnduranceAccepted=true,BladeRootObserverAccepted=true,BladeRootEnemyChaseAccepted=true}),"blade_enemy_chase_unrequested_capability","chase_requires_confirmed_enemy_life_parent");
chase.Call("AcceptTumoDemoAuthentication",new AuthResult{BladeRootEnduranceAccepted=true,BladeRootObserverAccepted=true,BladeRootEnemyCombatAccepted=true,BladeRootEnemyChaseAccepted=true});chase.Call("InstallHeroLife",false);
Check(chase.Client.CanUseBladeRootEnemyChase&&chase.Scope.AllowsBladeEnemyChase(chase.Npc)&&!chase.Scope.AllowPathMotion&&!chase.Scope.AllowCombatWander&&!chase.Scope.AllowsBladeEnemyChase(ObjGuid.Create(28782,10)),"single28732_chase_does_not_enable_wander_or_Field29");
var chaseOwnState=chase.Client.BladeRootEnduranceState;var chaseOwnCd=chase.Client.BladeCooldownFor(1038);var chaseOwnHp=chase.Client.Presentation.CurrentHp;var chaseOwnMp=chase.Client.Presentation.CurrentMp;
chase.World(chasePath);
Check(chase.Scope.Project(chase.Target).Moving&&chase.Target.Snapshot().Body.Locatable.Position==chaseInitial,"215_installs_real_path_without_teleport_or_attack");
chase.Scope.AdvanceStopCorrections(.5f);var chaseMoved=chase.Scope.Project(chase.Target);
Check(chaseMoved.Moving&&Math.Abs(chaseMoved.Position.X-(chaseInitial.X-2))<.0001f&&chaseMoved.Position.Z==chaseInitial.Z&&chase.Client.BladeTargetLocallyInRange(chase.Target)==false,"received_speed4_path_advances_real_projection_and_local_range");
Check(ReferenceEquals(chaseOwnState,chase.Client.BladeRootEnduranceState)&&chase.Client.BladeCooldownFor(1038)==chaseOwnCd&&chase.Client.Presentation.CurrentHp==chaseOwnHp&&chase.Client.Presentation.CurrentMp==chaseOwnMp&&chase.Client.BladeEnemyCombatEvents.Count==0&&chase.Client.BladeRootEnduranceEvents.Count==0&&!chase.Client.BladeRootEndurancePending,"movement_changes_no_private_resource_cd_pending_or_feedback");
Reject(()=>chase.World(Harness.ChasePath(ObjGuid.Create(28782,10),chaseMoved.Position,chaseEndpoint)),"blade_enemy_chase_target","another_known_source1183_uid_is_not_authorized");
Reject(()=>chase.World(Harness.ChasePath(chase.Npc,chaseMoved.Position,chaseEndpoint,216)),"mobile_profile_forbids_world_opcode","chase_does_not_open_original216_sync");
Reject(()=>chase.World(Harness.ChasePath(chase.Npc,chaseMoved.Position,new(chaseEndpoint.X,1,chaseEndpoint.Z))),"ordinary_path_vector","nonhorizontal_path_rejected_before_mutation");
var chaseTurn=new PacketWriter();chaseTurn.Guid(chase.Npc);chaseTurn.Vec3(chaseMoved.Position);chaseTurn.Vec3(new(-1,0,0));
Reject(()=>chase.World(new(220,chaseTurn.ToArray())),"mobile_unit_turn_scope","chase_does_not_open_NPC219_220_221");
var chaseStop=new Vector3f(chaseInitial.X-2.5f,0,chaseInitial.Z);chase.World(Harness.ChaseStop(chase.Npc,chaseStop));
Check(!chase.Scope.Project(chase.Target).Moving&&chase.Target.StopCorrectionActive,"actual217_stops_path_and_keeps_original_smooth_correction");chase.Scope.AdvanceStopCorrections(.31f);
Check(chase.Scope.Project(chase.Target).Position==chaseStop&&!chase.Target.StopCorrectionActive,"217_reaches_exact_received_stop_without_extra_movement_request");
chase.World(Harness.ChasePath(chase.Npc,chaseStop,chaseEndpoint));chase.Die();var chaseDeadPosition=chase.Scope.Project(chase.Target).Position;chase.Scope.AdvanceStopCorrections(.5f);chase.World(chasePath);
Check(chase.Target.Snapshot().Body.Unit.IsDead&&!chase.Scope.Project(chase.Target).Moving&&chase.Scope.Project(chase.Target).Position==chaseDeadPosition,"171_stops_path_and_late215_cannot_restart_dead_creation");
chase.World(Harness.ChaseStop(chase.Npc,new(chaseDeadPosition.X-4,0,chaseDeadPosition.Z)));chase.Scope.AdvanceStopCorrections(.5f);
Check(!chase.Target.StopCorrectionActive&&chase.Scope.Project(chase.Target).Position==chaseDeadPosition,"late217_cannot_start_correction_or_drag_same_creation_corpse");
var chaseOldTarget=chase.Target;chase.World(MobileWorldCodec.EncodeRemoveObject(chase.Npc));chase.World(chasePath);
Check(!chase.Scope.Current(chaseOldTarget)&&chase.Scope.Registry.Count==0,"83_discards_path_and_late215_never_creates_target");chase.Recreate();
Check(!ReferenceEquals(chaseOldTarget.CreationIdentity,chase.Target.CreationIdentity)&&!chase.Scope.Project(chase.Target).Moving&&chase.Scope.Project(chase.Target).Position==chaseInitial,"same_uid_new82_has_no_retired_route_or_death");
var chaseMoving82=MobileWorldCodec.DecodeCreateObject(chase.CreateNpc(),chase.Hero);chaseMoving82.Body.Unit.Move=new(){IsMoving=true,FacePosition=new(0,float.MaxValue,0),TargetPosition=chaseEndpoint,Points=[chaseEndpoint]};
chase.World(MobileWorldCodec.EncodeCreateObject(chaseMoving82,chase.Hero));Check(chase.Scope.Project(chase.Target).Moving,"current_cap_moving82_restores_received_route_not_a_synthetic_replay");
await using var chaseOld=await Harness.Create();var chaseIdle82=MobileWorldCodec.DecodeCreateObject(chaseOld.CreateNpc(),chaseOld.Hero);chaseIdle82.Body.Values32[9]=BitConverter.SingleToInt32Bits(4);chaseOld.World(MobileWorldCodec.EncodeCreateObject(chaseIdle82,chaseOld.Hero));
Check(!chaseOld.Scope.Project(chaseOld.Target).Moving&&BitConverter.Int32BitsToSingle(chaseOld.Target.Snapshot().Body.Values32[9])==4,"old_cap_idle82_accepts_speed4_with_original_static_fields");
Reject(()=>chaseOld.World(MobileWorldCodec.EncodeCreateObject(chaseMoving82,chaseOld.Hero)),"ordinary_render_unsupported_state","old_cap_still_rejects_moving82");
chaseIdle82.Body.Locatable.Direction=new(0,0,1);
Reject(()=>chaseOld.World(MobileWorldCodec.EncodeCreateObject(chaseIdle82,chaseOld.Hero)),"ordinary_render_canonical_direction","old_cap_retains_static_heading_gate_Host_must_fence_post_chase_world");
chase.Field("<Phase>k__BackingField",MobileBootstrapPhase.Leaving);
Reject(()=>chase.World(chasePath),"blade_enemy_chase_scope","retired_phase_cannot_apply215_to_old_scope");
chase.Scope.Retire();Check(!chase.Scope.Current(chase.Target)&&!chase.Client.CanUseBladeRootEnemyChase,"retired_scope_and_phase_revoke_chase");
var chaseRequest=(AuthRequest)chase.Call("PrepareTumoDemoAuthentication",Op.AuthLogin,new AuthRequest())!;
var chaseResume=(ResumeRequest)chase.Call("PrepareTumoDemoAuthentication",Op.AuthResume,new ResumeRequest())!;
Check(chaseRequest.BladeRootEnemyChase&&chaseRequest.BladeRootEnemyCombat&&chaseResume.BladeRootEnemyChase&&chaseResume.BladeRootEnemyCombat,"Root_login_resume_implicitly_request_chase_with_parent_no_extra_CLI");
chase.Call("AcceptTumoDemoAuthentication",new AuthResult{BladeRootEnduranceAccepted=true,BladeRootObserverAccepted=true,BladeRootEnemyCombatAccepted=true});
Check(!chase.Client.CanUseBladeRootEnemyChase,"old_server_missing_chase_acceptance_keeps_stationary_mode");
//154 Independent innate action: real equipment mutation, no selected K definition.
await using var basic=await Harness.Create();basic.Ready();
Check(!basic.Client.CanUseBladeRootBasicAttack&&!basic.Client.TryCastBladeRootBasicAttack(basic.Target),"old_server_omitted_basic_cap_never_adds_ordinary_attack");
basic.EnableBasic();
var basicEquipment=basic.Client.EquipmentState;basic.Field("<EquipmentState>k__BackingField",null);
Check(basic.Client.BladeRootBasicAttackUnavailableReason(basic.Target)=="blade_root_basic_attack_waiting_for_state"&&!basic.Client.TryCastBladeRootBasicAttack(basic.Target),"unknown_equipment_waits_for_sync_instead_of_claiming_armed");basic.Field("<EquipmentState>k__BackingField",basicEquipment);
Check(basic.Client.CanUseBladeRootBasicAttack&&basic.Client.BladeRootBasicAttackUnavailableReason(basic.Target)==MobileBladeBasicAttackContract.WeaponRequiredError&&!basic.Client.TryCastBladeRootBasicAttack(basic.Target),"actual_equipped1001_cannot_borrow_empty_slot_GS1");
Check(await basic.Swap(1001,false)==100&&basic.Client.EquipmentState!.HasEquippedWeapon==false,"original100_101_417_true_unequip_reaches_empty_slot");
basic.BasicReady();basic.ReceiveMp(0);
basic.PublishState(basic.StateValue with{StateSequence=basic.StateValue.StateSequence+1,Gas=basic.StateValue.Gas! with{Current=0,Revision=2}});
var basicPrivate=basic.Client.BladeRootEnduranceState!;
Check(basic.Client.CanCastBladeRootBasicAttack(basic.Target)&&!basic.Client.CanCastBladeRootEndurance(basic.Target,11001)&&basicPrivate.Definitions.Length==13&&!basicPrivate.Definitions.Any(d=>d.DisplaySkillId==11001),"empty_GS1_has_zero_MP_Gas_and_is_not_K_catalog14th");
var basicPos=basic.Target.Snapshot().Body.Locatable.Position;basic.PlaceHero(new(basicPos.X-2.5f,basicPos.Y,basicPos.Z));
Check(basic.Client.CanCastBladeRootBasicAttack(basic.Target)&&basic.Client.BladeTargetLocallyInRange(basic.Target)==false,"basic3m_preflight_is_independent_of_K1_2m");
basic.PlaceHero(new(basicPos.X-3.1f,basicPos.Y,basicPos.Z));Check(!basic.Client.TryCastBladeRootBasicAttack(basic.Target)&&!basic.PacketWaiting,"basic_outside3m_does_not_autochase_or_send187");basic.PlaceNearTarget();
var basicCast=await basic.BasicCast();Check(basicCast.SpellId==11001&&basic.Client.BladeRootEndurancePending,"dedicated_explicit187_freezes11001_not_selected_K_skill");
var basicWitness=basic.Witness(basicCast,2,5,1440,1435);
Reject(()=>basic.Publish(basicWitness),"mobile_blade_root_impact_witness","basic_cannot_consume_witness_before_actual188_193");
basic.World(MobileWorldCodec.EncodeSpellCastResponse(new(basicCast.SpellSerial,1000UL+basicCast.SpellSerial,0)));
basic.World(basic.StagePacket(193,basicCast,0));basic.Publish(basicWitness);basic.Hurt(basicWitness,basicCast);
Check(basic.Client.BladeRootEnduranceEvents.Last() is{Kind:MobileTumoDemoEventKind.Hurt,ImpactOrdinal:1,Damage:5}&&basic.Client.Presentation.CurrentMp==0&&basic.Client.BladeRootEnduranceState!.Gas!.Current==0,"exact_source74_176_after193_before194_195_consumes_once_without_resources");
Reject(()=>basic.Hurt(basicWitness,basicCast),"mobile_blade_root_hurt_without_witness","duplicate_early176_never_replays");
basic.World(basic.StagePacket(194,basicCast,667));Reject(()=>basic.Stop(basicCast),"mobile_tumo_demo_stop_order","early176_does_not_allow_normal197_before195");
basic.CastStage(basicCast);basic.Stop(basicCast);basic.BasicReady();
Check(!basic.Client.BladeRootEndurancePending,"basic_one_collision_normal197_closes_same_root");
var basicNone=await basic.BasicCast();basic.Accept(basicNone);basic.CastStage(basicNone);int basicHurtCount=basic.Client.BladeRootEnduranceEvents.Count(e=>e.Kind==MobileTumoDemoEventKind.Hurt);basic.Stop(basicNone);basic.BasicReady();
Check(basic.Client.BladeRootEnduranceEvents.Count(e=>e.Kind==MobileTumoDemoEventKind.Hurt)==basicHurtCount&&!basic.Client.BladeRootEnduranceEvents.Last().IsCanceled,"source_retired_no_collision_normal197_has_zero_fake176");
var basicZero=await basic.BasicCast();basic.Accept(basicZero);var basicZeroWitness=basic.Witness(basicZero,1,0,1435,1435);basic.Publish(basicZeroWitness);basic.Hurt(basicZeroWitness,basicZero);basic.CastStage(basicZero);basic.Stop(basicZero);basic.BasicReady();
Check(basic.Client.BladeRootEnduranceEvents.Any(e=>e.Kind==MobileTumoDemoEventKind.Hurt&&e.CastSerial==basicZero.SpellSerial&&e.Damage==0),"basic_miss_zero_is_one_consumed_ordinal");
basic.BasicReady(1167,100);Check(!basic.Client.CanCastBladeRootBasicAttack(basic.Target),"confirmed_basic_deadline_blocks_new_click");basic.ClockMs=1067;
Check(basic.Client.CanCastBladeRootBasicAttack(basic.Target)&&basic.Client.BladeCooldownFor(1038).RemainingMs==0,"basic_estimate_reaches_zero_without_altering13_cooldowns");
Reject(()=>basic.BasicReady(1166,100),"blade_basic_cooldown_regression","basic_deadline_regression_rejected");
var basicRepeat=basic.StateValue;basic.ReplayState(basicRepeat);Check(basic.Client.CanCastBladeRootBasicAttack(basic.Target),"duplicate_state_sequence_never_restarts_basic_countdown");
basic.BasicReady(1167,200);basic.BasicReady(1167,190);Check(!basic.Client.CanCastBladeRootBasicAttack(basic.Target),"new_sequence_UTC_rollback_reanchors_basic_precheck");basic.ClockMs+=1077;
// Fresh ordinary scope for exact fatal/current creation and old life retirement.
await using var basicFatal=await Harness.Create();basicFatal.Ready();basicFatal.EnableBasic();await basicFatal.Swap(1001,false);basicFatal.BasicReady();
var basicFatalCast=await basicFatal.BasicCast();basicFatal.Accept(basicFatalCast);var basicFatalWitness=basicFatal.Witness(basicFatalCast,2,1440,1440,0);basicFatal.Publish(basicFatalWitness,false);basicFatal.Hurt(basicFatalWitness,basicFatalCast);basicFatal.Health(0);basicFatal.Die();basicFatal.CastStage(basicFatalCast);basicFatal.Stop(basicFatalCast);
Check(basicFatal.Client.CurrentBladeRootEnduranceEvent(basicFatal.Client.BladeRootEnduranceEvents.Single(e=>e.Kind==MobileTumoDemoEventKind.Hurt)),"early_lethal_same_creation171_keeps_confirmed176_then195_197");
var oldBasicEvent=basicFatal.Client.BladeRootEnduranceEvents.Single(e=>e.Kind==MobileTumoDemoEventKind.Hurt);basicFatal.Recreate();basicFatal.BasicReady();Check(!basicFatal.Client.CurrentBladeRootEnduranceEvent(oldBasicEvent),"83_new82_never_rebinds_basic_hurt_to_new_life");
var basicLeaving=await basicFatal.BasicCast();basicFatal.Accept(basicLeaving);var basicLeavingWitness=basicFatal.Witness(basicLeaving,2,5,1440,1435);var basicLeavingState=basicFatal.PendingState(basicLeavingWitness);
var basicPrefix=basicFatal.Call("CaptureTumoLeavingPrefix");basicFatal.Call("RetireScope");basicFatal.Field("_tumoRetiredPrefix",basicPrefix);basicFatal.Field("<Phase>k__BackingField",MobileBootstrapPhase.Leaving);basicFatal.Field("_bladeRootEnduranceAccepted",false);
Check(basicFatal.DrainState(basicLeavingState)&&basicFatal.Drain(basicFatal.HurtPacket(basicLeavingWitness,basicLeaving)),"Leaving_exact_Basic_prefix_drains_early_witness176_without_presentation");
Check(basicFatal.Drain(basicFatal.StagePacket(195,basicLeaving,400))&&basicFatal.Drain(MobileWorldCodec.EncodeSpellStop(basicFatal.StopValue(basicLeaving))),"Leaving_basic_normal197_preserves_actual_stage_and_one_consumption");
// Public v4 uses current remote empty417, independent of observer's own equipment/resources.
await using var basicObserver=await Harness.Create();basicObserver.PublishState(basicObserver.StateValue with{StateSequence=1,MovementSession=new string('a',32)});basicObserver.EnableObserver();basicObserver.CreateObserverCaster();var basicPublic=basicObserver.ObserverStart(800,11001);
Reject(()=>basicObserver.ObserverControl(basicPublic),"blade_observer_basic_capability","v1_v2_v3_caps_do_not_silently_authorize_basic_v4");basicObserver.EnableBasic();
var basicObserverPrivate=basicObserver.Client.BladeRootEnduranceState;var basicObserverCd=basicObserver.Client.BladeCooldownFor(1038);int basicOwnerEvents=basicObserver.Client.BladeRootEnduranceEvents.Count;
basicObserver.ObserverControl(basicPublic with{PublicationId=801.ToString("x32"),CastSerial=801,CastInstance=(43UL<<32)|801});basicObserver.ObserverStage(basicPublic,193);
Check(basicObserver.Client.BladeObserverEvents.Count==0,"public_empty_root_rejects_remote_true_equipped1005");
basicObserver.ObserverEquip(0);basicPublic=basicObserver.ObserverStart(802,11001);basicObserver.ObserverControl(basicPublic);basicObserver.ObserverStage(basicPublic,193);
var basicPublicHit=basicObserver.ObserverImpact(basicPublic,2,5,1440,1435);basicObserver.ObserverControl(basicPublicHit);basicObserver.ObserverHurt(basicPublicHit);
basicObserver.ObserverStage(basicPublic,194);basicObserver.ObserverStage(basicPublic,195);basicObserver.ObserverStop(basicPublic);
Check(basicObserver.Client.BladeObserverEvents.Count(e=>e.Kind==MobileTumoDemoEventKind.Hurt)==1&&basicObserver.Client.BladeObserverEvents.Last().Kind==MobileTumoDemoEventKind.Stop,"v4_exact_empty_remote_early176_and_normal197");
Check(ReferenceEquals(basicObserverPrivate,basicObserver.Client.BladeRootEnduranceState)&&basicObserver.Client.BladeCooldownFor(1038)==basicObserverCd&&basicObserver.Client.Presentation.CurrentMp==100&&basicObserver.Client.BladeRootEnduranceState!.Gas!.Current==10&&basicObserver.Client.BladeRootEnduranceEvents.Count==basicOwnerEvents&&!basicObserver.Client.BladeRootEndurancePending,"public_basic_never_mutates_actual_owner_private_state_resources_CD_events_pending");
var publicNone=basicObserver.ObserverStart(803,11001);basicObserver.ObserverControl(publicNone);basicObserver.ObserverStage(publicNone,193);basicObserver.ObserverStage(publicNone,194);basicObserver.ObserverStage(publicNone,195);basicObserver.ObserverStop(publicNone);
Check(basicObserver.Client.BladeObserverEvents.Count(e=>e.Kind==MobileTumoDemoEventKind.Hurt)==1,"v4_source_retired_without_collision_adds_no_hurt");
var basicAuth=(AuthRequest)basicObserver.Call("PrepareTumoDemoAuthentication",Op.AuthLogin,new AuthRequest())!;var basicResume=(ResumeRequest)basicObserver.Call("PrepareTumoDemoAuthentication",Op.AuthResume,new ResumeRequest())!;
Check(basicAuth.BladeRootBasicAttack&&basicResume.BladeRootBasicAttack,"Root_login_resume_requests_basic_without_new_CLI");
Reject(()=>basicObserver.Call("AcceptTumoDemoAuthentication",new AuthResult{BladeRootEnduranceAccepted=true,BladeRootBasicAttackAccepted=true}),"blade_basic_unrequested_capability","basic_acceptance_requires_existing_public_parent_cap");
basicObserver.Call("AcceptTumoDemoAuthentication",new AuthResult{BladeRootEnduranceAccepted=true,BladeRootObserverAccepted=true});Check(!basicObserver.Client.CanUseBladeRootBasicAttack,"old_server_keeps_original13_without_basic_capability");
//155 Exact source3/71 + real1001, separate confirmed state and publicv5.
await using var bladeBasic=await Harness.Create();bladeBasic.Ready();bladeBasic.EnableBasic();
Check(!bladeBasic.Client.CanUseBladeRootBladeBasicAttack&&!bladeBasic.Client.CanCastBladeRootBasicAttack(bladeBasic.Target),"legacy_basic_cap_still_only_admits_true_empty_slot");
Reject(()=>bladeBasic.BladeBasicReady(),"mobile_tumo_demo_state_domain","new_blade_state_without_new_cap_is_rejected");bladeBasic.EnableBladeBasic();
bladeBasic.ReceiveMp(0);bladeBasic.PublishState(bladeBasic.StateValue with{StateSequence=bladeBasic.StateValue.StateSequence+1,Gas=bladeBasic.StateValue.Gas! with{Current=0,Revision=2}});
Check(bladeBasic.Client.CanUseBladeRootBladeBasicAttack&&bladeBasic.Client.CanCastBladeRootBasicAttack(bladeBasic.Target)&&!bladeBasic.Client.CanCastBladeRootEndurance(bladeBasic.Target,11017)&&bladeBasic.Client.BladeRootEnduranceState!.Definitions.Length==13,"true1001_zero_MP_Gas_ordinary_is_not_fourteenth_K_skill");
var bladePosition=bladeBasic.Target.Snapshot().Body.Locatable.Position;bladeBasic.PlaceHero(new(bladePosition.X-3.5f,bladePosition.Y,bladePosition.Z));
Check(bladeBasic.Client.CanCastBladeRootBasicAttack(bladeBasic.Target)&&bladeBasic.Client.BladeTargetLocallyInRange(bladeBasic.Target)==false,"blade_exact3_5_admission_distinct_from_empty3_and_skill1_2");
bladeBasic.PlaceHero(new(bladePosition.X-3.51f,bladePosition.Y,bladePosition.Z));Check(!bladeBasic.Client.TryCastBladeRootBasicAttack(bladeBasic.Target)&&!bladeBasic.PacketWaiting,"blade_beyond3_5_does_not_send_or_chase");bladeBasic.PlaceNearTarget();
var bladeCast=await bladeBasic.BasicCast();Check(bladeCast.SpellId==11017&&bladeBasic.Client.BladeRootEndurancePending,"dedicated_187_chooses_confirmed_blade11017_from_real_slot");
var bladeHit=bladeBasic.Witness(bladeCast,2,30,1440,1410);Reject(()=>bladeBasic.Publish(bladeHit),"mobile_blade_root_impact_witness","blade_witness_before193_has_no_authority");
bladeBasic.World(MobileWorldCodec.EncodeSpellCastResponse(new(bladeCast.SpellSerial,1000UL+bladeCast.SpellSerial,0)));bladeBasic.World(bladeBasic.StagePacket(193,bladeCast,0));bladeBasic.Publish(bladeHit);bladeBasic.Hurt(bladeHit,bladeCast);
Check(bladeBasic.Client.BladeRootEnduranceEvents.Last() is{Kind:MobileTumoDemoEventKind.Hurt,ImpactOrdinal:1,Damage:30}&&bladeBasic.Client.Presentation.CurrentMp==0&&bladeBasic.Client.BladeRootEnduranceState!.Gas!.Current==0,"source71_synthetic_early176_consumes_without_resource_prediction");
Reject(()=>bladeBasic.Hurt(bladeHit,bladeCast),"mobile_blade_root_hurt_without_witness","blade_duplicate_early176_rejected");
bladeBasic.World(bladeBasic.StagePacket(194,bladeCast,500));Reject(()=>bladeBasic.Stop(bladeCast),"mobile_tumo_demo_stop_order","blade_normal197_still_requires195_after_early_hit");bladeBasic.CastStage(bladeCast);bladeBasic.Stop(bladeCast);bladeBasic.BladeBasicReady();
var bladeNone=await bladeBasic.BasicCast();bladeBasic.Accept(bladeNone);bladeBasic.CastStage(bladeNone);int bladeHits=bladeBasic.Client.BladeRootEnduranceEvents.Count(e=>e.Kind==MobileTumoDemoEventKind.Hurt);bladeBasic.Stop(bladeNone);bladeBasic.BladeBasicReady();
Check(bladeBasic.Client.BladeRootEnduranceEvents.Count(e=>e.Kind==MobileTumoDemoEventKind.Hurt)==bladeHits&&!bladeBasic.Client.BladeRootEnduranceEvents.Last().IsCanceled,"source71_no_collision_normal197_has_no_fake_hurt");
var bladeMiss=await bladeBasic.BasicCast();bladeBasic.Accept(bladeMiss);var bladeMissHit=bladeBasic.Witness(bladeMiss,1,0,1410,1410);bladeBasic.Publish(bladeMissHit);bladeBasic.Hurt(bladeMissHit,bladeMiss);bladeBasic.CastStage(bladeMiss);bladeBasic.Stop(bladeMiss);bladeBasic.BladeBasicReady();
Check(bladeBasic.Client.BladeRootEnduranceEvents.Any(e=>e.CastSerial==bladeMiss.SpellSerial&&e.Kind==MobileTumoDemoEventKind.Hurt&&e.Damage==0),"blade_miss_zero_consumes_single_ordinal");
var originalEmpty=bladeBasic.Client.BladeRootEnduranceState!.BasicAttack;var originalSkillCd=bladeBasic.Client.BladeCooldownFor(1038);bladeBasic.BladeBasicReady(1100,100);
Check(!bladeBasic.Client.CanCastBladeRootBasicAttack(bladeBasic.Target)&&bladeBasic.Client.BladeRootEnduranceState!.BasicAttack==originalEmpty&&bladeBasic.Client.BladeCooldownFor(1038)==originalSkillCd,"blade1000_deadline_does_not_modify_empty1067_or_K_cooldowns");
Reject(()=>bladeBasic.BladeBasicReady(1099,100),"blade_blade_basic_cooldown_regression","blade_deadline_regression_rejected");bladeBasic.ClockMs=1000;
Check(bladeBasic.Client.CanCastBladeRootBasicAttack(bladeBasic.Target),"blade1000_local_estimate_only_releases_precheck");bladeBasic.ReplayState(bladeBasic.StateValue);Check(bladeBasic.Client.CanCastBladeRootBasicAttack(bladeBasic.Target),"duplicate_sequence_does_not_reanchor_blade_deadline");
bladeBasic.BladeBasicReady(1100,200);bladeBasic.BladeBasicReady(1100,190);Check(!bladeBasic.Client.CanCastBladeRootBasicAttack(bladeBasic.Target),"new_sequence_UTC_rollback_reanchors_blade_deadline");
await bladeBasic.Swap(1001,false);bladeBasic.BasicReady();Check(bladeBasic.Client.CanCastBladeRootBasicAttack(bladeBasic.Target),"true_unequip_selects_independent_ready_GS1_during_blade_cooldown");
var switchedEmpty=await bladeBasic.BasicCast();Check(switchedEmpty.SpellId==11001,"same_dedicated_API_selects_GS1_after_original_unequip");bladeBasic.Accept(switchedEmpty);bladeBasic.CastStage(switchedEmpty);bladeBasic.Stop(switchedEmpty);bladeBasic.BasicReady();
foreach(uint unsupported in new uint[]{1005,1010}){await bladeBasic.Swap(unsupported);Check(!bladeBasic.Client.TryCastBladeRootBasicAttack(bladeBasic.Target)&&bladeBasic.Client.BladeRootBasicAttackUnavailableReason(bladeBasic.Target)==MobileBladeBladeBasicAttackContract.WeaponRequiredError&&!bladeBasic.PacketWaiting,"unsupported_real_default_weapon_is_not_GS1_or_GS3_"+unsupported);}
await bladeBasic.Swap(1001);bladeBasic.ClockMs+=1010;Check(bladeBasic.Client.CanCastBladeRootBasicAttack(bladeBasic.Target),"actual_requip1001_restores_only_confirmed_blade_ordinary");
// New ordinary capability remains default-off for older observer peers.
await using var bladeObserver=await Harness.Create();bladeObserver.PublishState(bladeObserver.StateValue with{StateSequence=1,MovementSession=new string('a',32)});bladeObserver.EnableObserver();bladeObserver.EnableBasic();bladeObserver.CreateObserverCaster();
var bladePublic=bladeObserver.ObserverStart(900,11017);Reject(()=>bladeObserver.ObserverControl(bladePublic),"blade_observer_blade_basic_capability","public_v4_does_not_silently_authorize_blade_v5");bladeObserver.EnableBladeBasic();
bladeObserver.ObserverControl(bladePublic);bladeObserver.ObserverStage(bladePublic,193);Check(bladeObserver.Client.BladeObserverEvents.Count==0,"blade_v5_requires_remote_real1001_not_glove");bladeObserver.ObserverEquip(1001);
var bladePrivate=bladeObserver.Client.BladeRootEnduranceState;var bladePrivateCd=bladeObserver.Client.BladeCooldownFor(1038);int bladePrivateEvents=bladeObserver.Client.BladeRootEnduranceEvents.Count;
bladePublic=bladeObserver.ObserverStart(901,11017);bladeObserver.ObserverControl(bladePublic);bladeObserver.ObserverStage(bladePublic,193);var bladePublicHit=bladeObserver.ObserverImpact(bladePublic,2,30,1440,1410);bladeObserver.ObserverControl(bladePublicHit);bladeObserver.ObserverHurt(bladePublicHit);bladeObserver.ObserverStage(bladePublic,194);bladeObserver.ObserverStage(bladePublic,195);bladeObserver.ObserverStop(bladePublic);
Check(bladeObserver.Client.BladeObserverEvents.Count(e=>e.Kind==MobileTumoDemoEventKind.Hurt)==1&&bladeObserver.Client.BladeObserverEvents.Last().Kind==MobileTumoDemoEventKind.Stop,"v5_exact_blade_early176_and_normal197");
Check(ReferenceEquals(bladePrivate,bladeObserver.Client.BladeRootEnduranceState)&&bladeObserver.Client.BladeCooldownFor(1038)==bladePrivateCd&&bladeObserver.Client.Presentation.CurrentMp==100&&bladeObserver.Client.BladeRootEnduranceState!.Gas!.Current==10&&bladeObserver.Client.BladeRootEnduranceEvents.Count==bladePrivateEvents&&!bladeObserver.Client.BladeRootEndurancePending,"v5_does_not_mutate_actual_owner_private_state_resources_CD_events_pending");
var bladePublicEvent=bladeObserver.Client.BladeObserverEvents.Single(e=>e.Kind==MobileTumoDemoEventKind.Hurt);bladeObserver.Recreate();Check(!bladeObserver.Client.CurrentBladeObserverEvent(bladePublicEvent),"v5_target83_new82_retires_old_confirmed_feedback");
await using var bladeLeaving=await Harness.Create();bladeLeaving.Ready();bladeLeaving.EnableBasic();bladeLeaving.EnableBladeBasic();var bladeLeavingCast=await bladeLeaving.BasicCast();bladeLeaving.Accept(bladeLeavingCast);var bladeLeavingHit=bladeLeaving.Witness(bladeLeavingCast,2,30,1440,1410);var bladeLeavingState=bladeLeaving.PendingState(bladeLeavingHit);var bladeLeavingPrefix=bladeLeaving.Call("CaptureTumoLeavingPrefix");bladeLeaving.Call("RetireScope");bladeLeaving.Field("_tumoRetiredPrefix",bladeLeavingPrefix);bladeLeaving.Field("<Phase>k__BackingField",MobileBootstrapPhase.Leaving);bladeLeaving.Field("_bladeRootEnduranceAccepted",false);
Check(!bladeLeaving.DrainState(bladeLeavingState with{BladeBasicAttack=bladeLeavingState.BladeBasicAttack! with{Definition=bladeLeaving.Basic}}),"Leaving_blade_prefix_rejects_GS1_relabel");
Check(bladeLeaving.DrainState(bladeLeavingState)&&bladeLeaving.Drain(bladeLeaving.HurtPacket(bladeLeavingHit,bladeLeavingCast))&&bladeLeaving.Drain(bladeLeaving.StagePacket(195,bladeLeavingCast,500))&&bladeLeaving.Drain(MobileWorldCodec.EncodeSpellStop(bladeLeaving.StopValue(bladeLeavingCast))),"Leaving_exact_blade_prefix_drains_early176_and_normal197");
var bladeAuth=(AuthRequest)bladeObserver.Call("PrepareTumoDemoAuthentication",Op.AuthLogin,new AuthRequest())!;var bladeResume=(ResumeRequest)bladeObserver.Call("PrepareTumoDemoAuthentication",Op.AuthResume,new ResumeRequest())!;Check(bladeAuth.BladeRootBladeBasicAttack&&bladeResume.BladeRootBladeBasicAttack,"Root_requests_new_blade_basic_cap_without_extra_CLI");
Reject(()=>bladeObserver.Call("AcceptTumoDemoAuthentication",new AuthResult{BladeRootEnduranceAccepted=true,BladeRootObserverAccepted=true,BladeRootBladeBasicAttackAccepted=true}),"blade_blade_basic_unrequested_capability","new_blade_cap_requires_old_Basic_parent");bladeObserver.Call("AcceptTumoDemoAuthentication",new AuthResult{BladeRootEnduranceAccepted=true,BladeRootObserverAccepted=true,BladeRootBasicAttackAccepted=true});Check(!bladeObserver.Client.CanUseBladeRootBladeBasicAttack,"old_server_response_keeps_only_original_empty_basic");
//160 NEW role1011/real1005 bridge, GS2 retains its own definition despite shared11001.
await using var gloveBasic=await Harness.Create();gloveBasic.Ready();gloveBasic.EnableBasic();gloveBasic.EnableBladeBasic();await gloveBasic.Swap(1005);
Check(!gloveBasic.Client.CanUseBladeRootGloveBasicAttack&&!gloveBasic.Client.TryCastBladeRootBasicAttack(gloveBasic.Target)&&!gloveBasic.PacketWaiting,"old_basic_blade_caps_never_admit_real1005_as_GS1");
Reject(()=>gloveBasic.GloveBasicReady(),"mobile_tumo_demo_state_domain","new_glove_state_without_new_cap_is_rejected");gloveBasic.EnableGloveBasic();
gloveBasic.ReceiveMp(0);gloveBasic.PublishState(gloveBasic.StateValue with{StateSequence=gloveBasic.StateValue.StateSequence+1,Gas=gloveBasic.StateValue.Gas! with{Current=0,Revision=2}});
Check(gloveBasic.Client.CanUseBladeRootGloveBasicAttack&&gloveBasic.Client.CanCastBladeRootBasicAttack(gloveBasic.Target)&&!gloveBasic.Client.CanCastBladeRootEndurance(gloveBasic.Target,11001)&&gloveBasic.Client.BladeRootEnduranceState!.Definitions.Length==13,"true1005_GS2_zero_MP_Gas_ordinary_stays_outside_K13");
var glovePos=gloveBasic.Target.Snapshot().Body.Locatable.Position;gloveBasic.PlaceHero(new(glovePos.X-3,glovePos.Y,glovePos.Z));Check(gloveBasic.Client.CanCastBladeRootBasicAttack(gloveBasic.Target),"glove_exact3m_admission");
gloveBasic.PlaceHero(new(glovePos.X-3.01f,glovePos.Y,glovePos.Z));Check(!gloveBasic.Client.TryCastBladeRootBasicAttack(gloveBasic.Target)&&!gloveBasic.PacketWaiting,"glove_outside3m_no_packet_or_autoapproach");gloveBasic.PlaceNearTarget();
var gloveCast=await gloveBasic.BasicCast();Check(gloveCast.SpellId==11001&&gloveBasic.Client.BladeRootEndurancePending,"real1005_187_uses_original11001_display");
var gs2GloveHit=gloveBasic.Witness(gloveCast,2,12,1440,1428) with{DefinitionId=gloveBasic.GloveBasic.DefinitionId};
Reject(()=>gloveBasic.Publish(gs2GloveHit),"mobile_blade_root_impact_witness","GS2_witness_cannot_precede188_193");
gloveBasic.World(MobileWorldCodec.EncodeSpellCastResponse(new(gloveCast.SpellSerial,1000UL+gloveCast.SpellSerial,0)));gloveBasic.World(gloveBasic.StagePacket(193,gloveCast,0));
Reject(()=>gloveBasic.Publish(gs2GloveHit with{DefinitionId=gloveBasic.Basic.DefinitionId}),"mobile_blade_action_pending_definition","same11001_GS1_witness_cannot_authorize_GS2_held_root");
gloveBasic.Publish(gs2GloveHit);gloveBasic.Hurt(gs2GloveHit,gloveCast);
Check(gloveBasic.Client.BladeRootEnduranceEvents.Last() is{Kind:MobileTumoDemoEventKind.Hurt,ImpactOrdinal:1,Definition.SourceSkillId:2}&&gloveBasic.Client.Presentation.CurrentMp==0&&gloveBasic.Client.BladeRootEnduranceState!.Gas!.Current==0,"GS2_early176_retains_source2_and_no_resource_prediction");
Reject(()=>gloveBasic.Hurt(gs2GloveHit,gloveCast),"mobile_blade_root_hurt_without_witness","GS2_duplicate_early176_rejected");gloveBasic.World(gloveBasic.StagePacket(194,gloveCast,667));
Reject(()=>gloveBasic.Stop(gloveCast),"mobile_tumo_demo_stop_order","GS2_early176_does_not_replace195");gloveBasic.CastStage(gloveCast);gloveBasic.Stop(gloveCast);gloveBasic.GloveBasicReady();
var gloveNone=await gloveBasic.BasicCast();gloveBasic.Accept(gloveNone);gloveBasic.CastStage(gloveNone);int gloveHurtCount=gloveBasic.Client.BladeRootEnduranceEvents.Count(e=>e.Kind==MobileTumoDemoEventKind.Hurt);gloveBasic.Stop(gloveNone);gloveBasic.GloveBasicReady();
Check(gloveBasic.Client.BladeRootEnduranceEvents.Count(e=>e.Kind==MobileTumoDemoEventKind.Hurt)==gloveHurtCount&&!gloveBasic.Client.BladeRootEnduranceEvents.Last().IsCanceled,"GS2_source74_no_collision_normal197_no_fake176");
var gloveZero=await gloveBasic.BasicCast();gloveBasic.Accept(gloveZero);var gloveZeroHit=gloveBasic.Witness(gloveZero,1,0,1428,1428) with{DefinitionId=gloveBasic.GloveBasic.DefinitionId};gloveBasic.Publish(gloveZeroHit);gloveBasic.Hurt(gloveZeroHit,gloveZero);gloveBasic.CastStage(gloveZero);gloveBasic.Stop(gloveZero);gloveBasic.GloveBasicReady();
Check(gloveBasic.Client.BladeRootEnduranceEvents.Last(e=>e.Kind==MobileTumoDemoEventKind.Hurt) is{Damage:0,Definition.SourceSkillId:2},"GS2_zero_damage_consumes_one_ordinal");
var gloveEmptySaved=gloveBasic.Client.BladeRootEnduranceState!.BasicAttack;var gloveBladeSaved=gloveBasic.Client.BladeRootEnduranceState!.BladeBasicAttack;var gloveKCd=gloveBasic.Client.BladeCooldownFor(1038);gloveBasic.GloveBasicReady(1167,100);
Check(!gloveBasic.Client.CanCastBladeRootBasicAttack(gloveBasic.Target)&&gloveBasic.Client.BladeRootEnduranceState!.BasicAttack==gloveEmptySaved&&gloveBasic.Client.BladeRootEnduranceState!.BladeBasicAttack==gloveBladeSaved&&gloveBasic.Client.BladeCooldownFor(1038)==gloveKCd,"GS2_1067_deadline_independent_of_GS1_GS3_K13");
Reject(()=>gloveBasic.GloveBasicReady(1166,100),"blade_glove_basic_cooldown_regression","GS2_deadline_never_regresses");gloveBasic.ClockMs=1067;Check(gloveBasic.Client.CanCastBladeRootBasicAttack(gloveBasic.Target),"GS2_monotonic_estimate_only_releases_precheck");
gloveBasic.GloveBasicReady(1167,200);gloveBasic.GloveBasicReady(1167,190);Check(!gloveBasic.Client.CanCastBladeRootBasicAttack(gloveBasic.Target),"GS2_new_sequence_valid_UTC_rollback_reanchors");
await gloveBasic.Swap(1005,false);gloveBasic.BasicReady();var gloveEmptyCast=await gloveBasic.BasicCast();gloveBasic.Accept(gloveEmptyCast);Check(gloveBasic.Client.BladeRootEnduranceEvents.Last().Definition.SourceSkillId==1,"actual1005_unequip_same11001_reselects_independent_GS1");gloveBasic.CastStage(gloveEmptyCast);gloveBasic.Stop(gloveEmptyCast);gloveBasic.BasicReady();
await gloveBasic.Swap(1001);var gloveBladeCast=await gloveBasic.BasicCast();Check(gloveBladeCast.SpellId==11017,"actual1001_switch_selects_original_GS3");gloveBasic.Accept(gloveBladeCast);gloveBasic.CastStage(gloveBladeCast);gloveBasic.Stop(gloveBladeCast);gloveBasic.BladeBasicReady();
await gloveBasic.Swap(1010);Check(!gloveBasic.Client.TryCastBladeRootBasicAttack(gloveBasic.Target)&&gloveBasic.Client.BladeRootBasicAttackUnavailableReason(gloveBasic.Target)==MobileBladeGloveBasicAttackContract.WeaponRequiredError&&!gloveBasic.PacketWaiting,"real1010_default_still_not_admitted_by_glove_cap");
await gloveBasic.Swap(1005);gloveBasic.ClockMs+=1077;Check(gloveBasic.Client.CanCastBladeRootBasicAttack(gloveBasic.Target),"actual1005_requip_restores_confirmed_GS2_after_own_deadline");
Reject(()=>gloveBasic.PublishState(gloveBasic.StateValue with{StateSequence=gloveBasic.StateValue.StateSequence+1,GloveBasicAttack=gloveBasic.StateValue.GloveBasicAttack! with{Definition=gloveBasic.GloveBasic with{ConfigurationDigest=new string('8',64)}}}),"blade_glove_basic_definition_changed","same_shape_GS2_digest_cannot_change_in_scope");
await using var gs2GloveObserver=await Harness.Create();gs2GloveObserver.PublishState(gs2GloveObserver.StateValue with{StateSequence=1,MovementSession=new string('a',32)});gs2GloveObserver.EnableObserver();gs2GloveObserver.EnableBasic();gs2GloveObserver.CreateObserverCaster();var glovePublic=gs2GloveObserver.ObserverGloveStart(1000);
Reject(()=>gs2GloveObserver.ObserverControl(glovePublic),"blade_observer_glove_basic_capability","old_public_v4_never_grants_GS2_v6");gs2GloveObserver.EnableGloveBasic();
gs2GloveObserver.ObserverEquip(0);gs2GloveObserver.ObserverControl(glovePublic);gs2GloveObserver.ObserverStage(glovePublic,193);Check(gs2GloveObserver.Client.BladeObserverEvents.Count==0,"public_GS2_requires_remote_real1005_even_with_same11001");gs2GloveObserver.ObserverEquip(1005);
var glovePrivate=gs2GloveObserver.Client.BladeRootEnduranceState;var glovePrivateCd=gs2GloveObserver.Client.BladeCooldownFor(1038);int glovePrivateEvents=gs2GloveObserver.Client.BladeRootEnduranceEvents.Count;
glovePublic=gs2GloveObserver.ObserverGloveStart(1001);gs2GloveObserver.ObserverControl(glovePublic);gs2GloveObserver.ObserverStage(glovePublic,193);var glovePublicHit=gs2GloveObserver.ObserverImpact(glovePublic,2,12,1440,1428);
Reject(()=>gs2GloveObserver.ObserverControl(glovePublicHit with{Witness=glovePublicHit.Witness! with{DefinitionId=gs2GloveObserver.Basic.DefinitionId}}),"blade_observer_impact_witness","public_v6_GS1_witness_cannot_replace_GS2");
gs2GloveObserver.ObserverControl(glovePublicHit);gs2GloveObserver.ObserverHurt(glovePublicHit);gs2GloveObserver.ObserverStage(glovePublic,194);gs2GloveObserver.ObserverStage(glovePublic,195);gs2GloveObserver.ObserverStop(glovePublic);
Check(gs2GloveObserver.Client.BladeObserverEvents.Last(e=>e.Kind==MobileTumoDemoEventKind.Hurt).Start.Definition!.SourceSkillId==2&&gs2GloveObserver.Client.BladeObserverEvents.Last().Kind==MobileTumoDemoEventKind.Stop,"public_v6_GS2_early176_through_normal197");
Check(ReferenceEquals(glovePrivate,gs2GloveObserver.Client.BladeRootEnduranceState)&&gs2GloveObserver.Client.BladeCooldownFor(1038)==glovePrivateCd&&gs2GloveObserver.Client.Presentation.CurrentMp==100&&gs2GloveObserver.Client.BladeRootEnduranceState!.Gas!.Current==10&&gs2GloveObserver.Client.BladeRootEnduranceEvents.Count==glovePrivateEvents&&!gs2GloveObserver.Client.BladeRootEndurancePending,"public_v6_preserves_actual_private_state_MP_Gas_CD_events_pending");
var gs2GloveOldEvent=gs2GloveObserver.Client.BladeObserverEvents.Last(e=>e.Kind==MobileTumoDemoEventKind.Hurt);gs2GloveObserver.Recreate();Check(!gs2GloveObserver.Client.CurrentBladeObserverEvent(gs2GloveOldEvent),"public_v6_target83_new82_invalidates_old_creation");
var gloveLeavingCast=await gloveBasic.BasicCast();gloveBasic.Accept(gloveLeavingCast);var gloveLeavingHit=gloveBasic.Witness(gloveLeavingCast,2,12,1428,1416) with{DefinitionId=gloveBasic.GloveBasic.DefinitionId};var gloveLeavingState=gloveBasic.PendingState(gloveLeavingHit);var gloveLeavingPrefix=gloveBasic.Call("CaptureTumoLeavingPrefix");gloveBasic.Call("RetireScope");gloveBasic.Field("_tumoRetiredPrefix",gloveLeavingPrefix);gloveBasic.Field("<Phase>k__BackingField",MobileBootstrapPhase.Leaving);gloveBasic.Field("_bladeRootEnduranceAccepted",false);
Check(!gloveBasic.DrainState(gloveLeavingState with{GloveBasicAttack=gloveLeavingState.GloveBasicAttack! with{Definition=gloveBasic.Basic}}),"Leaving_GS2_rejects_same11001_GS1_descriptor");
Check(gloveBasic.DrainState(gloveLeavingState)&&gloveBasic.Drain(gloveBasic.HurtPacket(gloveLeavingHit,gloveLeavingCast))&&gloveBasic.Drain(gloveBasic.StagePacket(195,gloveLeavingCast,400))&&gloveBasic.Drain(MobileWorldCodec.EncodeSpellStop(gloveBasic.StopValue(gloveLeavingCast))),"Leaving_GS2_exact_early176_and_normal197_drain");
var gs2GloveAuth=(AuthRequest)gs2GloveObserver.Call("PrepareTumoDemoAuthentication",Op.AuthLogin,new AuthRequest())!;var gs2GloveResume=(ResumeRequest)gs2GloveObserver.Call("PrepareTumoDemoAuthentication",Op.AuthResume,new ResumeRequest())!;Check(gs2GloveAuth.BladeRootGloveBasicAttack&&gs2GloveResume.BladeRootGloveBasicAttack,"Root_requests_glove_cap_without_extra_CLI");
Reject(()=>gs2GloveObserver.Call("AcceptTumoDemoAuthentication",new AuthResult{BladeRootEnduranceAccepted=true,BladeRootObserverAccepted=true,BladeRootGloveBasicAttackAccepted=true}),"blade_glove_basic_unrequested_capability","GS2_cap_requires_existing_Basic_parent");
gs2GloveObserver.Call("AcceptTumoDemoAuthentication",new AuthResult{BladeRootEnduranceAccepted=true,BladeRootObserverAccepted=true,BladeRootBasicAttackAccepted=true,BladeRootGloveBasicAttackAccepted=true});Check(gs2GloveObserver.Client.CanUseBladeRootGloveBasicAttack&&!gs2GloveObserver.Client.CanUseBladeRootBladeBasicAttack,"GS2_cap_does_not_require_or_grant_blade_GS3");
gs2GloveObserver.Call("AcceptTumoDemoAuthentication",new AuthResult{BladeRootEnduranceAccepted=true,BladeRootObserverAccepted=true,BladeRootBasicAttackAccepted=true});Check(!gs2GloveObserver.Client.CanUseBladeRootGloveBasicAttack,"old_server_missing_GS2_cap_retains_old_cap_scope");
//161 NEW role1011/real1010 bridge to original role1021/default11277 and source1.
await using var ordinary6_staffBasic=await Harness.Create();ordinary6_staffBasic.Ready();ordinary6_staffBasic.EnableBasic();ordinary6_staffBasic.EnableBladeBasic();await ordinary6_staffBasic.Swap(1010);
Check(!ordinary6_staffBasic.Client.CanUseBladeRootStaffBasicAttack&&!ordinary6_staffBasic.Client.TryCastBladeRootBasicAttack(ordinary6_staffBasic.Target)&&!ordinary6_staffBasic.PacketWaiting,"old_basic_blade_caps_never_admit_real1010_as_GS1");
Reject(()=>ordinary6_staffBasic.StaffBasicReady(),"mobile_tumo_demo_state_domain","new_staff_state_without_new_cap_is_rejected");ordinary6_staffBasic.EnableStaffBasic();
ordinary6_staffBasic.ReceiveMp(0);ordinary6_staffBasic.PublishState(ordinary6_staffBasic.StateValue with{StateSequence=ordinary6_staffBasic.StateValue.StateSequence+1,Gas=ordinary6_staffBasic.StateValue.Gas! with{Current=0,Revision=2}});
Check(ordinary6_staffBasic.Client.CanUseBladeRootStaffBasicAttack&&ordinary6_staffBasic.Client.CanCastBladeRootBasicAttack(ordinary6_staffBasic.Target)&&!ordinary6_staffBasic.Client.CanCastBladeRootEndurance(ordinary6_staffBasic.Target,11277)&&ordinary6_staffBasic.Client.BladeRootEnduranceState!.Definitions.Length==13,"true1010_GS6_zero_MP_Gas_ordinary_stays_outside_K13");
var ordinary6_staffPos=ordinary6_staffBasic.Target.Snapshot().Body.Locatable.Position;ordinary6_staffBasic.PlaceHero(new(ordinary6_staffPos.X-4.5f,ordinary6_staffPos.Y,ordinary6_staffPos.Z));Check(ordinary6_staffBasic.Client.CanCastBladeRootBasicAttack(ordinary6_staffBasic.Target),"staff_exact4_5m_admission");
ordinary6_staffBasic.PlaceHero(new(ordinary6_staffPos.X-4.51f,ordinary6_staffPos.Y,ordinary6_staffPos.Z));Check(!ordinary6_staffBasic.Client.TryCastBladeRootBasicAttack(ordinary6_staffBasic.Target)&&!ordinary6_staffBasic.PacketWaiting,"staff_outside4_5m_no_packet_or_autoapproach");ordinary6_staffBasic.PlaceNearTarget();
var ordinary6_staffCast=await ordinary6_staffBasic.BasicCast();Check(ordinary6_staffCast.SpellId==11277&&ordinary6_staffBasic.Client.BladeRootEndurancePending,"real1010_187_uses_original11277_display");
var ordinary6_staff6StaffHit=ordinary6_staffBasic.Witness(ordinary6_staffCast,2,12,1440,1428) with{DefinitionId=ordinary6_staffBasic.StaffBasic.DefinitionId};
Reject(()=>ordinary6_staffBasic.Publish(ordinary6_staff6StaffHit),"mobile_blade_root_impact_witness","GS6_witness_cannot_precede188_193");
ordinary6_staffBasic.World(MobileWorldCodec.EncodeSpellCastResponse(new(ordinary6_staffCast.SpellSerial,1000UL+ordinary6_staffCast.SpellSerial,0)));ordinary6_staffBasic.World(ordinary6_staffBasic.StagePacket(193,ordinary6_staffCast,0));
Reject(()=>ordinary6_staffBasic.Publish(ordinary6_staff6StaffHit with{DefinitionId=ordinary6_staffBasic.Basic.DefinitionId}),"mobile_blade_action_pending_definition","independent11277_GS1_witness_cannot_authorize_GS6_held_root");
ordinary6_staffBasic.Publish(ordinary6_staff6StaffHit);ordinary6_staffBasic.Hurt(ordinary6_staff6StaffHit,ordinary6_staffCast);
Check(ordinary6_staffBasic.Client.BladeRootEnduranceEvents.Last() is{Kind:MobileTumoDemoEventKind.Hurt,ImpactOrdinal:1,Definition.SourceSkillId:6}&&ordinary6_staffBasic.Client.Presentation.CurrentMp==0&&ordinary6_staffBasic.Client.BladeRootEnduranceState!.Gas!.Current==0,"GS6_early176_retains_source6_and_no_resource_prediction");
Reject(()=>ordinary6_staffBasic.Hurt(ordinary6_staff6StaffHit,ordinary6_staffCast),"mobile_blade_root_hurt_without_witness","GS6_duplicate_early176_rejected");ordinary6_staffBasic.World(ordinary6_staffBasic.StagePacket(194,ordinary6_staffCast,500));
Reject(()=>ordinary6_staffBasic.Stop(ordinary6_staffCast),"mobile_tumo_demo_stop_order","GS6_early176_does_not_replace195");ordinary6_staffBasic.CastStage(ordinary6_staffCast);ordinary6_staffBasic.Stop(ordinary6_staffCast);ordinary6_staffBasic.StaffBasicReady();
var ordinary6_staffNone=await ordinary6_staffBasic.BasicCast();ordinary6_staffBasic.Accept(ordinary6_staffNone);ordinary6_staffBasic.CastStage(ordinary6_staffNone);int ordinary6_staffHurtCount=ordinary6_staffBasic.Client.BladeRootEnduranceEvents.Count(e=>e.Kind==MobileTumoDemoEventKind.Hurt);ordinary6_staffBasic.Stop(ordinary6_staffNone);ordinary6_staffBasic.StaffBasicReady();
Check(ordinary6_staffBasic.Client.BladeRootEnduranceEvents.Count(e=>e.Kind==MobileTumoDemoEventKind.Hurt)==ordinary6_staffHurtCount&&!ordinary6_staffBasic.Client.BladeRootEnduranceEvents.Last().IsCanceled,"GS6_source1_no_collision_normal197_no_fake176");
var ordinary6_staffZero=await ordinary6_staffBasic.BasicCast();ordinary6_staffBasic.Accept(ordinary6_staffZero);var ordinary6_staffZeroHit=ordinary6_staffBasic.Witness(ordinary6_staffZero,1,0,1428,1428) with{DefinitionId=ordinary6_staffBasic.StaffBasic.DefinitionId};ordinary6_staffBasic.Publish(ordinary6_staffZeroHit);ordinary6_staffBasic.Hurt(ordinary6_staffZeroHit,ordinary6_staffZero);ordinary6_staffBasic.CastStage(ordinary6_staffZero);ordinary6_staffBasic.Stop(ordinary6_staffZero);ordinary6_staffBasic.StaffBasicReady();
Check(ordinary6_staffBasic.Client.BladeRootEnduranceEvents.Last(e=>e.Kind==MobileTumoDemoEventKind.Hurt) is{Damage:0,Definition.SourceSkillId:6},"GS6_zero_damage_consumes_one_ordinal");
var ordinary6_staffEmptySaved=ordinary6_staffBasic.Client.BladeRootEnduranceState!.BasicAttack;var ordinary6_staffBladeSaved=ordinary6_staffBasic.Client.BladeRootEnduranceState!.BladeBasicAttack;var ordinary6_staffKCd=ordinary6_staffBasic.Client.BladeCooldownFor(1038);ordinary6_staffBasic.StaffBasicReady(1100,100);
Check(!ordinary6_staffBasic.Client.CanCastBladeRootBasicAttack(ordinary6_staffBasic.Target)&&ordinary6_staffBasic.Client.BladeRootEnduranceState!.BasicAttack==ordinary6_staffEmptySaved&&ordinary6_staffBasic.Client.BladeRootEnduranceState!.BladeBasicAttack==ordinary6_staffBladeSaved&&ordinary6_staffBasic.Client.BladeCooldownFor(1038)==ordinary6_staffKCd,"GS6_1000_deadline_independent_of_GS1_GS3_K13");
Reject(()=>ordinary6_staffBasic.StaffBasicReady(1099,100),"blade_staff_basic_cooldown_regression","GS6_deadline_never_regresses");ordinary6_staffBasic.ClockMs=1000;Check(ordinary6_staffBasic.Client.CanCastBladeRootBasicAttack(ordinary6_staffBasic.Target),"GS6_monotonic_estimate_only_releases_precheck");
ordinary6_staffBasic.StaffBasicReady(1100,200);ordinary6_staffBasic.StaffBasicReady(1100,190);Check(!ordinary6_staffBasic.Client.CanCastBladeRootBasicAttack(ordinary6_staffBasic.Target),"GS6_new_sequence_valid_UTC_rollback_reanchors");
await ordinary6_staffBasic.Swap(1010,false);ordinary6_staffBasic.BasicReady();var ordinary6_staffEmptyCast=await ordinary6_staffBasic.BasicCast();ordinary6_staffBasic.Accept(ordinary6_staffEmptyCast);Check(ordinary6_staffBasic.Client.BladeRootEnduranceEvents.Last().Definition.SourceSkillId==1,"actual1010_unequip_independent11277_reselects_independent_GS1");ordinary6_staffBasic.CastStage(ordinary6_staffEmptyCast);ordinary6_staffBasic.Stop(ordinary6_staffEmptyCast);ordinary6_staffBasic.BasicReady();
await ordinary6_staffBasic.Swap(1001);var ordinary6_staffBladeCast=await ordinary6_staffBasic.BasicCast();Check(ordinary6_staffBladeCast.SpellId==11017,"actual1001_switch_selects_original_GS3");ordinary6_staffBasic.Accept(ordinary6_staffBladeCast);ordinary6_staffBasic.CastStage(ordinary6_staffBladeCast);ordinary6_staffBasic.Stop(ordinary6_staffBladeCast);ordinary6_staffBasic.BladeBasicReady();
await ordinary6_staffBasic.Swap(1005);Check(!ordinary6_staffBasic.Client.TryCastBladeRootBasicAttack(ordinary6_staffBasic.Target)&&ordinary6_staffBasic.Client.BladeRootBasicAttackUnavailableReason(ordinary6_staffBasic.Target)==MobileBladeStaffBasicAttackContract.WeaponRequiredError&&!ordinary6_staffBasic.PacketWaiting,"real1005_without_its_cap_still_not_admitted_by_staff_cap");
await ordinary6_staffBasic.Swap(1010);ordinary6_staffBasic.ClockMs+=1010;Check(ordinary6_staffBasic.Client.CanCastBladeRootBasicAttack(ordinary6_staffBasic.Target),"actual1010_requip_restores_confirmed_GS6_after_own_deadline");
Reject(()=>ordinary6_staffBasic.PublishState(ordinary6_staffBasic.StateValue with{StateSequence=ordinary6_staffBasic.StateValue.StateSequence+1,StaffBasicAttack=ordinary6_staffBasic.StateValue.StaffBasicAttack! with{Definition=ordinary6_staffBasic.StaffBasic with{ConfigurationDigest=new string('8',64)}}}),"blade_staff_basic_definition_changed","same_shape_GS6_digest_cannot_change_in_scope");
await using var ordinary6_staff6StaffObserver=await Harness.Create();ordinary6_staff6StaffObserver.PublishState(ordinary6_staff6StaffObserver.StateValue with{StateSequence=1,MovementSession=new string('a',32)});ordinary6_staff6StaffObserver.EnableObserver();ordinary6_staff6StaffObserver.EnableBasic();ordinary6_staff6StaffObserver.CreateObserverCaster();var ordinary6_staffPublic=ordinary6_staff6StaffObserver.ObserverStaffStart(1000);
Reject(()=>ordinary6_staff6StaffObserver.ObserverControl(ordinary6_staffPublic),"blade_observer_staff_basic_capability","old_public_v4_never_grants_GS6_v7");ordinary6_staff6StaffObserver.EnableStaffBasic();
ordinary6_staff6StaffObserver.ObserverEquip(1005);ordinary6_staff6StaffObserver.ObserverControl(ordinary6_staffPublic);ordinary6_staff6StaffObserver.ObserverStage(ordinary6_staffPublic,193);Check(ordinary6_staff6StaffObserver.Client.BladeObserverEvents.Count==0,"public_GS6_requires_remote_real1010_even_with_independent11277");ordinary6_staff6StaffObserver.ObserverEquip(1010);
var ordinary6_staffPrivate=ordinary6_staff6StaffObserver.Client.BladeRootEnduranceState;var ordinary6_staffPrivateCd=ordinary6_staff6StaffObserver.Client.BladeCooldownFor(1038);int ordinary6_staffPrivateEvents=ordinary6_staff6StaffObserver.Client.BladeRootEnduranceEvents.Count;
ordinary6_staffPublic=ordinary6_staff6StaffObserver.ObserverStaffStart(1001);ordinary6_staff6StaffObserver.ObserverControl(ordinary6_staffPublic);ordinary6_staff6StaffObserver.ObserverStage(ordinary6_staffPublic,193);var ordinary6_staffPublicHit=ordinary6_staff6StaffObserver.ObserverImpact(ordinary6_staffPublic,2,12,1440,1428);
Reject(()=>ordinary6_staff6StaffObserver.ObserverControl(ordinary6_staffPublicHit with{Witness=ordinary6_staffPublicHit.Witness! with{DefinitionId=ordinary6_staff6StaffObserver.Basic.DefinitionId}}),"blade_observer_impact_witness","public_v7_GS1_witness_cannot_replace_GS6");
ordinary6_staff6StaffObserver.ObserverControl(ordinary6_staffPublicHit);ordinary6_staff6StaffObserver.ObserverHurt(ordinary6_staffPublicHit);ordinary6_staff6StaffObserver.ObserverStage(ordinary6_staffPublic,194);ordinary6_staff6StaffObserver.ObserverStage(ordinary6_staffPublic,195);ordinary6_staff6StaffObserver.ObserverStop(ordinary6_staffPublic);
Check(ordinary6_staff6StaffObserver.Client.BladeObserverEvents.Last(e=>e.Kind==MobileTumoDemoEventKind.Hurt).Start.Definition!.SourceSkillId==6&&ordinary6_staff6StaffObserver.Client.BladeObserverEvents.Last().Kind==MobileTumoDemoEventKind.Stop,"public_v7_GS6_early176_through_normal197");
Check(ReferenceEquals(ordinary6_staffPrivate,ordinary6_staff6StaffObserver.Client.BladeRootEnduranceState)&&ordinary6_staff6StaffObserver.Client.BladeCooldownFor(1038)==ordinary6_staffPrivateCd&&ordinary6_staff6StaffObserver.Client.Presentation.CurrentMp==100&&ordinary6_staff6StaffObserver.Client.BladeRootEnduranceState!.Gas!.Current==10&&ordinary6_staff6StaffObserver.Client.BladeRootEnduranceEvents.Count==ordinary6_staffPrivateEvents&&!ordinary6_staff6StaffObserver.Client.BladeRootEndurancePending,"public_v7_preserves_actual_private_state_MP_Gas_CD_events_pending");
var ordinary6_staff6StaffOldEvent=ordinary6_staff6StaffObserver.Client.BladeObserverEvents.Last(e=>e.Kind==MobileTumoDemoEventKind.Hurt);ordinary6_staff6StaffObserver.Recreate();Check(!ordinary6_staff6StaffObserver.Client.CurrentBladeObserverEvent(ordinary6_staff6StaffOldEvent),"public_v7_target83_new82_invalidates_old_creation");
var ordinary6_staffLeavingCast=await ordinary6_staffBasic.BasicCast();ordinary6_staffBasic.Accept(ordinary6_staffLeavingCast);var ordinary6_staffLeavingHit=ordinary6_staffBasic.Witness(ordinary6_staffLeavingCast,2,12,1428,1416) with{DefinitionId=ordinary6_staffBasic.StaffBasic.DefinitionId};var ordinary6_staffLeavingState=ordinary6_staffBasic.PendingState(ordinary6_staffLeavingHit);var ordinary6_staffLeavingPrefix=ordinary6_staffBasic.Call("CaptureTumoLeavingPrefix");ordinary6_staffBasic.Call("RetireScope");ordinary6_staffBasic.Field("_tumoRetiredPrefix",ordinary6_staffLeavingPrefix);ordinary6_staffBasic.Field("<Phase>k__BackingField",MobileBootstrapPhase.Leaving);ordinary6_staffBasic.Field("_bladeRootEnduranceAccepted",false);
Check(!ordinary6_staffBasic.DrainState(ordinary6_staffLeavingState with{StaffBasicAttack=ordinary6_staffLeavingState.StaffBasicAttack! with{Definition=ordinary6_staffBasic.Basic}}),"Leaving_GS6_rejects_independent11277_GS1_descriptor");
Check(ordinary6_staffBasic.DrainState(ordinary6_staffLeavingState)&&ordinary6_staffBasic.Drain(ordinary6_staffBasic.HurtPacket(ordinary6_staffLeavingHit,ordinary6_staffLeavingCast))&&ordinary6_staffBasic.Drain(ordinary6_staffBasic.StagePacket(195,ordinary6_staffLeavingCast,433))&&ordinary6_staffBasic.Drain(MobileWorldCodec.EncodeSpellStop(ordinary6_staffBasic.StopValue(ordinary6_staffLeavingCast))),"Leaving_GS6_exact_early176_and_normal197_drain");
var ordinary6_staff6StaffAuth=(AuthRequest)ordinary6_staff6StaffObserver.Call("PrepareTumoDemoAuthentication",Op.AuthLogin,new AuthRequest())!;var ordinary6_staff6StaffResume=(ResumeRequest)ordinary6_staff6StaffObserver.Call("PrepareTumoDemoAuthentication",Op.AuthResume,new ResumeRequest())!;Check(ordinary6_staff6StaffAuth.BladeRootStaffBasicAttack&&ordinary6_staff6StaffResume.BladeRootStaffBasicAttack,"Root_requests_staff_cap_without_extra_CLI");
Reject(()=>ordinary6_staff6StaffObserver.Call("AcceptTumoDemoAuthentication",new AuthResult{BladeRootEnduranceAccepted=true,BladeRootObserverAccepted=true,BladeRootStaffBasicAttackAccepted=true}),"blade_staff_basic_unrequested_capability","GS6_cap_requires_existing_Basic_parent");
ordinary6_staff6StaffObserver.Call("AcceptTumoDemoAuthentication",new AuthResult{BladeRootEnduranceAccepted=true,BladeRootObserverAccepted=true,BladeRootBasicAttackAccepted=true,BladeRootStaffBasicAttackAccepted=true});Check(ordinary6_staff6StaffObserver.Client.CanUseBladeRootStaffBasicAttack&&!ordinary6_staff6StaffObserver.Client.CanUseBladeRootBladeBasicAttack&&!ordinary6_staff6StaffObserver.Client.CanUseBladeRootGloveBasicAttack,"GS6_cap_does_not_require_or_grant_blade_GS3_or_glove_GS2");
ordinary6_staff6StaffObserver.Call("AcceptTumoDemoAuthentication",new AuthResult{BladeRootEnduranceAccepted=true,BladeRootObserverAccepted=true,BladeRootBasicAttackAccepted=true});Check(!ordinary6_staff6StaffObserver.Client.CanUseBladeRootStaffBasicAttack,"old_server_missing_GS6_cap_retains_old_cap_scope");
// Root medicine: original inventory/resource packets with one correlated88 authorization.
await using var rootmed_h=await Harness.Create();
rootmed_h.PublishState(rootmed_h.StateValue with{StateSequence=1,MovementSession=new string('e',32)});rootmed_h.Field("_selectingCharacter",42u);rootmed_h.ReceiveMp(10);rootmed_h.HeroHealth(40);
Check(!rootmed_h.Client.CanUseBladeRootMedicine&&!rootmed_h.Client.TryRequestRootMedicineState()&&!rootmed_h.PacketWaiting,"root_medicine_old_server_missing_cap_is_closed");
var rootmed_auth=(AuthRequest)rootmed_h.Call("PrepareRootMedicineAuthentication",Op.AuthLogin,new AuthRequest())!;
var rootmed_resume=(ResumeRequest)rootmed_h.Call("PrepareRootMedicineAuthentication",Op.AuthResume,new ResumeRequest())!;
Check(rootmed_auth.BladeRootMedicine&&rootmed_resume.BladeRootMedicine,"root_medicine_auth_resume_request_independent_cap");
rootmed_h.Call("AcceptRootMedicineAuthentication",new AuthResult{BladeRootMedicineAccepted=true});
Check(rootmed_h.Client.CanUseBladeRootMedicine&&!rootmed_h.Client.CanUseCombatMedicine&&!rootmed_h.Client.CanSupplyRootMedicine,"root_medicine_does_not_enable_old_Practice_learning_or_guess_inventory");
void rootmed_control(Versioned value)=>rootmed_h.Call("ReceiveRootMedicineControl",new Wire(value is MobileRootMedicineState?MobileRootMedicineContract.State:MobileRootMedicineContract.Reply,WireJson.Encode((object)value)));
async Task<MobileRootMedicineRequest> rootmed_read(){var wire=await rootmed_h.ReadWire();Check(wire.Opcode==MobileRootMedicineContract.Request,"root_medicine_actual2967_request");return WireJson.Decode<MobileRootMedicineRequest>(wire.Payload);}
MobileRootMedicineState rootmed_state(long seq,long rev,bool granted,MobileRootMedicineItem[] items,int hpUsed=0,int mpUsed=0)=>new(){CharacterId=42,Generation=1,MovementSession=new string('e',32),MapId=8,StateSequence=seq,Revision=rev,PlayerRevision=rev+1,PositionRevision=1,Granted=granted,Saved=true,CanSupply=!granted,Hp=40,MaxHp=105,Mp=10,MaxMp=110,HpUsed=hpUsed,MpUsed=mpUsed,Items=items};
MobileRootMedicineReply rootmed_reply(MobileRootMedicineRequest request,string stage)=>new(){RequestId=request.RequestId,CharacterId=42,Generation=1,MovementSession=request.MovementSession,MapId=8,Action=request.Action,Stage=stage,Accepted=true,Saved=true};
MobileRootMedicineAuthorization rootmed_authorize(MobileRootMedicineRequest request)=>new(MobileRootMedicineContract.OperationIdFor(request),MobileRootMedicineContract.RequestHashFor(request),request.ExpectedMedicineRevision,request.Item!,5000);
ItemInSlot rootmed_wire(MobileRootMedicineItem item)=>new(){Slot=item.Slot,Item=new(){Guid=item.WireGuid,SerialNumber=item.SerialNumber,TypeId=item.DisplayTypeId,Count=item.Count,Owner=42,Creator=42}};
Check(rootmed_h.Client.TryRequestRootMedicineState()&&!rootmed_h.Client.TryRequestRootMedicineState(),"root_medicine_one_state_request_pending");var rootmed_query=await rootmed_read();
var rootmed_empty=rootmed_state(1,0,false,[]) with{RequestId=rootmed_query.RequestId};rootmed_control(rootmed_empty);
Check(rootmed_h.Client.CanSupplyRootMedicine&&rootmed_h.Client.RootMedicine.Value!.Items.Length==0,"root_medicine_confirmed_null_legacy_owner_may_claim_once");
Check(rootmed_h.Client.TrySupplyRootMedicine()&&!rootmed_h.Client.TrySupplyRootMedicine(),"root_medicine_supply_explicit_single_pending");var rootmed_supply=await rootmed_read();
var rootmed_private=rootmed_h.Client.BladeRootEnduranceState;var rootmed_cd=rootmed_h.Client.BladeCooldownFor(1038);
Check(!rootmed_h.Client.TryCastBladeRootEndurance(rootmed_h.Target,1038)&&!rootmed_h.Client.RequestEquipment(rootmed_h.Client.EquipmentState!,rootmed_h.Client.EquipmentState!.Items[0])&&!rootmed_h.PacketWaiting,"medicine_pending_blocks_cast_and_equipment_without_new_packets");
var rootmed_items=new[]{4L,5L,6L,7L}.Select((instance,index)=>new MobileRootMedicineItem(instance,1,MobileRootMedicineContract.WireGuid(42,instance),MobileRootMedicineContract.WireGuid(42,instance),1,new uint[]{1,3,4,5}[index],MobileRootMedicineContract.InitialQuantity(instance),MobileRootMedicineContract.IsHp(instance)?34501u:34511u)).ToArray();
Check(rootmed_items.Select(i=>i.Count).SequenceEqual(new uint[]{99,1,99,1})&&rootmed_items.Select(i=>i.WireGuid>>24).SequenceEqual(new uint[]{0x67,0x68,0x69,0x6a}),"root_medicine_four_source_stacks_respect_original_max99");
foreach(var rootmed_item in rootmed_items)rootmed_h.World(MobileWorldCodec.EncodeInventoryCreate(new(1,rootmed_wire(rootmed_item))));
Check(rootmed_h.Client.RootMedicine.Value!.Items.Length==0&&rootmed_h.Client.RootMedicine.Pending,"four102_do_not_publish_unreceipted_supply");
var rootmed_grant=new MobileRootMedicineGrantReceipt(MobileRootMedicineContract.PolicyId,1,MobileRootMedicineContract.OperationIdFor(rootmed_supply),MobileRootMedicineContract.RequestHashFor(rootmed_supply),42,1,rootmed_supply.MovementSession,8,100,2,2,2,rootmed_items);
var rootmed_granted=rootmed_state(2,1,true,rootmed_items);var rootmed_supplyReply=rootmed_reply(rootmed_supply,"completed") with{Grant=rootmed_grant,State=rootmed_granted};
Reject(()=>rootmed_control(rootmed_supplyReply with{Grant=rootmed_grant with{RequestHash=new string('f',64)}}),"root_medicine_grant_receipt","root_medicine_grant_exact_typed_request_hash");
rootmed_control(rootmed_supplyReply);rootmed_control(rootmed_supplyReply);
Check(rootmed_h.Client.RootMedicine.Value!.Items.Length==4&&!rootmed_h.Client.CanSupplyRootMedicine&&!rootmed_h.Client.RootMedicine.Pending&&rootmed_h.Client.Presentation.CurrentHp==40&&rootmed_h.Client.Presentation.CurrentMp==10,"grant_receipt_confirms_four_stacks_without_resource_restore");
Check(ReferenceEquals(rootmed_private,rootmed_h.Client.BladeRootEnduranceState)&&rootmed_h.Client.BladeCooldownFor(1038)==rootmed_cd&&rootmed_h.Client.BladeRootEnduranceState!.Gas!.Current==10,"medicine_supply_leaves_K13_Gas_and_cooldown_unchanged");
await rootmed_h.Swap(1001,false);Check(rootmed_h.Client.EquipmentState!.Items.Single(i=>i.TypeId==1001).Slot==6,"actual_unequip_skips_all_four_dynamic_medicine_slots");await rootmed_h.Swap(1001);
var rootmed_one=rootmed_items.Single(i=>i.SourceInstanceId==5);Check(rootmed_h.Client.CanUseRootMedicine(rootmed_one)&&rootmed_h.Client.TryUseRootMedicine(rootmed_one),"explicit_use_binds_real_one_count_stack");var rootmed_use=await rootmed_read();
var rootmed_authReply=rootmed_reply(rootmed_use,"authorized") with{Authorization=rootmed_authorize(rootmed_use)};
Reject(()=>rootmed_control(rootmed_authReply with{Authorization=rootmed_authReply.Authorization! with{Item=rootmed_items[0]}}),"root_medicine_authorization","authorization_cannot_switch_to_other_same_kind_stack");
rootmed_control(rootmed_authReply);var rootmed_wire88=await rootmed_h.ReadWire();var rootmed_use88=MobileWorldCodec.DecodeItemUse(new(rootmed_wire88.Opcode,rootmed_wire88.Payload));
Check(rootmed_wire88.Opcode==88&&rootmed_use88==new ItemUseRequest(1,3,1),"one_authorization_emits_exact_original88_slot_and_count");rootmed_control(rootmed_authReply);
Check(!rootmed_h.PacketWaiting&&rootmed_h.Client.RootMedicine.Value!.Items.Length==4&&rootmed_h.Client.Presentation.CurrentHp==40,"duplicate_authorization_never_resends88_or_predicts_quantity_HP");
Reject(()=>rootmed_h.World(new(89,[])),"root_medicine_ack_order:q=False;r=False;a=False;len=0;last85=none","original89_cannot_complete_before_quantity_and85");
rootmed_h.World(MobileWorldCodec.EncodeInventoryDelete(new(1,3)));
Reject(()=>rootmed_h.World(MobileWorldCodec.EncodeInventoryDelete(new(1,3))),"root_medicine_quantity_duplicate","duplicate103_cannot_consume_second_item");
rootmed_h.HeroHealth(103);rootmed_h.World(new(89,[]));
var rootmed_used=new MobileRootMedicineUseReceipt(MobileRootMedicineContract.PolicyId,1,1,MobileRootMedicineContract.OperationIdFor(rootmed_use),MobileRootMedicineContract.RequestHashFor(rootmed_use),42,1,rootmed_use.MovementSession,8,200,1,2,rootmed_one,null,40,103,105,10,10,110,3,3,3);
var rootmed_afterItems=rootmed_items.Where(i=>i.SourceInstanceId!=5).ToArray();var rootmed_after=rootmed_state(3,2,true,rootmed_afterItems,1) with{Hp=103};
var rootmed_final=rootmed_reply(rootmed_use,"completed") with{Use=rootmed_used,State=rootmed_after};
Reject(()=>rootmed_control(rootmed_final with{Use=rootmed_used with{HpAfter=104}}),"root_medicine_use_receipt_or_wire","final_receipt_requires_source63_and_actual85");
rootmed_h.HeroHealth(104);rootmed_control(rootmed_final);
Check(!rootmed_h.Client.RootMedicine.Pending&&rootmed_h.Client.RootMedicine.Value!.HpUsed==1&&rootmed_h.Client.RootMedicine.Value.Items.Length==3&&rootmed_h.Client.Presentation.CurrentHp==104,"final_receipt_uses_frozen85_not_later_regeneration_and_does_not_rewrite_HP");
rootmed_control(rootmed_final);Check(!rootmed_h.PacketWaiting&&rootmed_h.Client.RootMedicine.Value!.Revision==2,"duplicate_final_receipt_cannot_reconsume_or_rearm");
await rootmed_h.Swap(1001,false);Check(rootmed_h.Client.EquipmentState!.Items.Single(i=>i.TypeId==1001).Slot==3,"exhausted103_releases_actual_bag_slot_for_equipment");await rootmed_h.Swap(1001);
var rootmed_mp=rootmed_afterItems.Single(i=>i.SourceInstanceId==6);Check(rootmed_h.Client.TryUseRootMedicine(rootmed_mp),"MP_use_chooses_real_remaining99_stack");var rootmed_mpReq=await rootmed_read();rootmed_control(rootmed_reply(rootmed_mpReq,"authorized") with{Authorization=rootmed_authorize(rootmed_mpReq)});await rootmed_h.ReadWire();
Reject(()=>rootmed_h.World(MobileWorldCodec.EncodeInventoryCount(new(1,rootmed_mp.Slot,97,1))),"root_medicine_quantity_change","109_exact_one_decrement_only");rootmed_h.World(MobileWorldCodec.EncodeInventoryCount(new(1,rootmed_mp.Slot,98,1)));rootmed_h.ReceiveMp(76);rootmed_h.World(new(89,[]));
var rootmed_mpReceipt=new MobileRootMedicineUseReceipt(MobileRootMedicineContract.PolicyId,1,2,MobileRootMedicineContract.OperationIdFor(rootmed_mpReq),MobileRootMedicineContract.RequestHashFor(rootmed_mpReq),42,1,rootmed_mpReq.MovementSession,8,300,2,3,rootmed_mp,rootmed_mp with{Count=98},104,104,105,10,76,110,4,4,4);
var rootmed_mpAfter=rootmed_state(4,3,true,rootmed_afterItems.Select(i=>i.SourceInstanceId==6?i with{Count=98}:i).ToArray(),1,1) with{Hp=104,Mp=76};rootmed_control(rootmed_reply(rootmed_mpReq,"completed") with{Use=rootmed_mpReceipt,State=rootmed_mpAfter});
Check(rootmed_h.Client.RootMedicine.Value!.MpUsed==1&&rootmed_h.Client.Presentation.CurrentMp==76&&rootmed_h.Client.Presentation.CurrentHp==104,"MP66_bounded_recovery_uses_real85_preserves_HP");
rootmed_h.HeroHealth(105);rootmed_h.ReceiveMp(110);Check(!rootmed_h.Client.TryUseRootMedicine(rootmed_items[0])&&!rootmed_h.Client.TryUseRootMedicine(rootmed_mp with{Count=98})&&!rootmed_h.PacketWaiting,"full105_110_reject_without_authorization_or88");
Check(!MobileRootMedicineContract.IsStateValid(rootmed_mpAfter with{Items=[rootmed_mp with{Count=100}]})&&!MobileRootMedicineContract.IsStateValid(rootmed_mpAfter with{MaxHp=100}),"shape_rejects_stack100_and_legacy_max100");
var rootmed_coldBody=rootmed_h.EquipmentBody(true);foreach(var rootmed_coldItem in rootmed_mpAfter.Items)rootmed_coldBody.Hero.Inventory.Bag.Add(rootmed_wire(rootmed_coldItem));
var rootmed_remaining=(IReadOnlyList<ItemInSlot>)rootmed_h.Call("ExtractRootMedicineInventory",rootmed_h.Hero,rootmed_coldBody)!;
var rootmed_coldEquipment=new MobileEquipmentState(rootmed_h.Hero,rootmed_coldBody,rootmed_remaining,tumoDemo:true,luohanRoot:true);
Check(rootmed_coldEquipment.Items.Count==3&&rootmed_coldBody.Hero.Inventory.Bag.Where(i=>i.Item.TypeId is 34501 or 34511).Sum(i=>(long)i.Item.Count)==198,"cold82_inventory_split_preserves_three_real_weapons_and198_medicines");
rootmed_h.ReceiveMp(20);Check(rootmed_h.Client.TryUseRootMedicine(rootmed_mp with{Count=98}),"next_use_can_start_after_completed_receipt");var rootmed_deathRequest=await rootmed_read();
rootmed_h.EnableObserver();rootmed_h.Field("_bladeRootEnemyCombatAccepted",true);rootmed_h.Call("InstallHeroLife",false);rootmed_h.HeroHealth(0);rootmed_h.PlayerLife(rootmed_h.Hero,true);
rootmed_control(rootmed_reply(rootmed_deathRequest,"authorized") with{Authorization=rootmed_authorize(rootmed_deathRequest)});
Check(!rootmed_h.Client.RootMedicine.Pending&&!rootmed_h.Client.TryUseRootMedicine(rootmed_mp with{Count=98})&&!rootmed_h.PacketWaiting&&rootmed_h.Client.Presentation.CurrentHp==0,"real171_retires_unconsumed_authorization_and_medicine_cannot_revive");
rootmed_h.Call("RetireScope");rootmed_h.Field("<Phase>k__BackingField",MobileBootstrapPhase.Leaving);rootmed_control(rootmed_final);
Check(rootmed_h.Client.RootMedicine.Value is null&&!rootmed_h.Client.RootMedicine.Pending,"scope_exit_cannot_replay_completed_medicine_receipt");

await using var rootmed_leaving=await Harness.Create();rootmed_leaving.PublishState(rootmed_leaving.StateValue with{StateSequence=1,MovementSession=new string('c',32)});rootmed_leaving.Field("_rootMedicineAccepted",true);
Check(rootmed_leaving.Client.TryRequestRootMedicineState(),"medicine_current_scope_state_request_before_logout");var rootmed_leavingWire=await rootmed_leaving.ReadWire();var rootmed_leavingRequest=WireJson.Decode<MobileRootMedicineRequest>(rootmed_leavingWire.Payload);
rootmed_leaving.Client.SendControl(Op.Logout,new EmptyRequest());await rootmed_leaving.ReadWire();
var rootmed_retiredState=rootmed_state(1,0,false,[]) with{RequestId=rootmed_leavingRequest.RequestId,MovementSession=rootmed_leavingRequest.MovementSession};
Check((bool)rootmed_leaving.Call("TryDrainRootMedicinePacket",new Wire(MobileRootMedicineContract.State,WireJson.Encode(rootmed_retiredState)))!&&rootmed_leaving.Client.RootMedicine.Value is null&&!rootmed_leaving.Client.CanUseBladeRootMedicine,"logout_clears_cap_and_drains_only_exact_retired_request_without_restoring_state");
Check(!(bool)rootmed_leaving.Call("TryDrainRootMedicinePacket",new Wire(MobileRootMedicineContract.State,WireJson.Encode(rootmed_retiredState with{Generation=2})))!,"retired_medicine_reply_cannot_change_owner_generation");
//164 Committed counter facing reuses original63; no animation/HP from heading alone.
await using var enemyface_h=await Harness.Create(chase:true);enemyface_h.PublishState(enemyface_h.StateValue with{StateSequence=1,MovementSession=new string('a',32)});enemyface_h.EnableObserver();enemyface_h.ReceiveMp(100);
var enemyface_start=enemyface_h.Target.Snapshot().Body.Locatable.Position;
var enemyface_initialHeading=enemyface_h.Scope.Project(enemyface_h.Target).HeadingDegrees;
var enemyface_packet=MobileWorldCodec.EncodeObjectFace(new(enemyface_h.Npc,new(1,0,0)));
Reject(()=>enemyface_h.World(enemyface_packet),"blade_enemy_face_target","Root63_requires_confirmed_enemy_capability");
enemyface_h.Field("_bladeRootEnemyCombatAccepted",true);enemyface_h.Field("_bladeRootEnemyChaseAccepted",true);enemyface_h.Call("InstallHeroLife",false);
var enemyface_state=enemyface_h.Client.BladeRootEnduranceState;var enemyface_cd=enemyface_h.Client.BladeCooldownFor(1038);var enemyface_gas=enemyface_state!.Gas;
var enemyface_creation=enemyface_h.Target.CreationIdentity;var enemyface_events=enemyface_h.Client.BladeEnemyCombatEvents.Count;
enemyface_h.World(enemyface_packet);
Check(enemyface_h.Scope.Project(enemyface_h.Target).HeadingDegrees==90&&enemyface_h.Scope.Project(enemyface_h.Target).Position==enemyface_start&&!enemyface_h.Scope.Project(enemyface_h.Target).Moving,"Root63_changes_only_current28732_presentation_heading");
enemyface_h.Scope.AdvanceStopCorrections(.5f);enemyface_h.World(enemyface_packet);
Check(enemyface_h.Scope.Project(enemyface_h.Target).HeadingDegrees==90&&ReferenceEquals(enemyface_creation,enemyface_h.Target.CreationIdentity),"idle_and_duplicate63_preserve_heading_without_new_creation");
enemyface_h.World(MobileWorldCodec.EncodeObjectFace(new(enemyface_h.Npc,new(0,0,0))));
Check(enemyface_h.Scope.Project(enemyface_h.Target).HeadingDegrees==0,"original63_zero_direction_still_means_heading0_Host_zero_omission_is_separate_NEW_policy");enemyface_h.World(enemyface_packet);
Reject(()=>enemyface_h.World(MobileWorldCodec.EncodeObjectFace(new(enemyface_h.Npc,new(1,1,0)))),"blade_enemy_face_direction","Root_counter_direction_must_be_horizontal");
Reject(()=>enemyface_h.World(MobileWorldCodec.EncodeObjectFace(new(ObjGuid.Create(28782,10),new(1,0,0)))),"blade_enemy_face_target","Root63_does_not_authorize_other_creatures");
Check(ReferenceEquals(enemyface_state,enemyface_h.Client.BladeRootEnduranceState)&&enemyface_h.Client.BladeRootEnduranceState!.Gas==enemyface_gas&&enemyface_h.Client.BladeCooldownFor(1038)==enemyface_cd&&enemyface_h.Client.Presentation.CurrentHp==100&&enemyface_h.Client.Presentation.CurrentMp==100&&!enemyface_h.Client.BladeRootEndurancePending&&enemyface_h.Client.BladeEnemyCombatEvents.Count==enemyface_events,"63_alone_preserves_HP_MP_Gas_CD_pending_and_combat_events");
var enemyface_witness=enemyface_h.EnemyWitness(1,8,92);enemyface_h.EnemyControl(enemyface_witness);enemyface_h.EnemyHurt(enemyface_witness);enemyface_h.HeroHealth(92);
Check(enemyface_h.Client.BladeEnemyCombatEvents.Count==enemyface_events+1&&enemyface_h.Client.Presentation.CurrentHp==92&&enemyface_h.Scope.Project(enemyface_h.Target).HeadingDegrees==90,"63_then2966_176_85_retains_original_once_committed_feedback");
var enemyface_end=new Vector3f(enemyface_start.X-4,0,enemyface_start.Z);
enemyface_h.World(Harness.ChasePath(enemyface_h.Npc,enemyface_start,enemyface_end));enemyface_h.Scope.AdvanceStopCorrections(.25f);
Check(enemyface_h.Scope.Project(enemyface_h.Target).Moving&&enemyface_h.Scope.Project(enemyface_h.Target).HeadingDegrees==-90,"next215_real_path_overwrites_counter_facing");
var enemyface_moved=enemyface_h.Scope.Project(enemyface_h.Target).Position;enemyface_h.World(Harness.ChaseStop(enemyface_h.Npc,enemyface_moved));enemyface_h.Scope.AdvanceStopCorrections(.31f);
enemyface_h.World(enemyface_packet);enemyface_h.World(Harness.ChaseStop(enemyface_h.Npc,enemyface_moved));enemyface_h.Scope.AdvanceStopCorrections(.31f);
Check(!enemyface_h.Scope.Project(enemyface_h.Target).Moving&&enemyface_h.Scope.Project(enemyface_h.Target).HeadingDegrees==-90,"next217_actual_stop_direction_overwrites_counter_facing");
enemyface_h.World(enemyface_packet);enemyface_h.World(enemyface_h.CreateNpc());
Check(ReferenceEquals(enemyface_creation,enemyface_h.Target.CreationIdentity)&&enemyface_h.Scope.Project(enemyface_h.Target).HeadingDegrees==enemyface_initialHeading,"same_creation82_refresh_clears_old63_overlay");
enemyface_h.Die();var enemyface_dead=enemyface_h.Scope.Project(enemyface_h.Target);enemyface_h.World(enemyface_packet);
Check(enemyface_h.Target.Snapshot().Body.Unit.IsDead&&enemyface_h.Scope.Project(enemyface_h.Target).HeadingDegrees==enemyface_dead.HeadingDegrees&&enemyface_h.Scope.Project(enemyface_h.Target).Position==enemyface_dead.Position,"late63_never_turns_or_moves_same_creation_corpse");
var enemyface_old=enemyface_h.Target;enemyface_h.World(MobileWorldCodec.EncodeRemoveObject(enemyface_h.Npc));enemyface_h.World(enemyface_packet);
Check(!enemyface_h.Scope.Current(enemyface_old)&&enemyface_h.Scope.Registry.Count==0,"63_after83_does_not_create_or_restore_retired_actor");enemyface_h.Recreate();
Check(!ReferenceEquals(enemyface_creation,enemyface_h.Target.CreationIdentity)&&enemyface_h.Scope.Project(enemyface_h.Target).HeadingDegrees==enemyface_initialHeading&&!enemyface_h.Target.Snapshot().Body.Unit.IsDead,"new82_same_uid_starts_without_old_counter_facing_or_death");
// Raw63 has no generation field. Do not claim it can recognize arbitrary reordered
// old63 after new82; the Host current-lease FIFO and publication fence own that case.
enemyface_h.Field("<Phase>k__BackingField",MobileBootstrapPhase.Leaving);
Reject(()=>enemyface_h.World(enemyface_packet),"ordinary_face_phase","retired_phase_cannot_apply63_to_old_scope");

// Current25 nearby Camp is separately negotiated; no menu24 or client AI is enabled.
await using var camp_h=await Harness.Create(camp:true);camp_h.Ready();camp_h.ReceiveMp(100);
var camp_entries=camp_h.Scope.Entries.Where(e=>MobileBladeEnduranceCampContract.IsTarget(e.Guid.Uid)).OrderBy(e=>e.Guid.Uid).ToArray();
var camp_a=camp_entries.Single(e=>e.Guid.Uid==MobileBladeEnduranceCampContract.TargetCatalog[0].SpawnId);var camp_b=camp_entries.Single(e=>e.Guid.Uid==MobileBladeEnduranceCampContract.TargetCatalog[1].SpawnId);
Check(camp_h.Client.CanUseBladeRootEnduranceCamp&&camp_h.Client.CanUseBladeRootEndurance&&!camp_h.Client.CanUseBladeRootField&&camp_entries.Length==MobileBladeEnduranceCampContract.MaximumTargets&&camp_entries.All(e=>camp_h.Client.IsBladeRootEnduranceTarget(e)&&camp_h.Scope.Project(e).MaximumHealth64==1440),"camp_exact_catalog_current25_targets_share1440_without_menu24");
Check(camp_h.StateValue.PolicyId==MobileBladeRootEnduranceContract.PolicyId&&camp_h.StateValue.TargetHealth==MobileBladeRootEnduranceContract.TargetHealth&&!camp_h.Scope.AllowPathMotion&&!camp_h.Scope.AllowCombatWander&&MobileBladeEnduranceCampContract.TargetCatalog.All(d=>!camp_h.Scope.AllowsBladeEnemyChase(ObjGuid.Create(d.SpawnId,10))),"camp_preserves_original_policy_health_and_no_new_AI_or_walk");
camp_h.EnableBasic();camp_h.EnableBladeBasic();camp_h.EnableGloveBasic();camp_h.EnableStaffBasic();
foreach(var weapon in new uint[]{1001,1005,1010})
{
    if(camp_h.StateValue.Weapon!.Type!=weapon)await camp_h.Swap(weapon);
    foreach(var target in camp_entries)
    {
        var pos=camp_h.Scope.Project(target).Position;camp_h.PlaceHero(new(pos.X-.5f,0,pos.Z));
        Check(camp_h.Client.CanCastBladeRootBasicAttack(target)&&camp_h.StateValue.Definitions.Where(d=>d.Requirement!.WeaponType==weapon).All(d=>camp_h.Client.CanCastBladeRootEndurance(target,d.DisplaySkillId)),"camp_each_target_accepts_matching_ordinary_and_original_skill_preflight_"+weapon+"_"+target.Guid.Uid);
    }
}
await camp_h.Swap(1001);var camp_posA=camp_h.Scope.Project(camp_a).Position;camp_h.PlaceHero(new(camp_posA.X-.5f,0,camp_posA.Z));
var camp_castA=await camp_h.Cast(1038,camp_a);camp_h.Accept(camp_castA);
Check(camp_castA.Target==camp_a.Guid&&!camp_h.Client.TryCastBladeRootEndurance(camp_b,1038)&&camp_h.Client.BladeRootEnduranceEvents[^1].Target==camp_a,"camp_accepted_A_root_never_retargets_to_B");
camp_h.CastStage(camp_castA);var camp_hit=camp_h.Witness(camp_castA,2,1,1440,1439);
Check(MobileBladeEnduranceCampContract.IsWitnessShapeValid(camp_hit)&&!MobileBladeRootEnduranceContract.IsWitnessShapeValid(camp_hit),"camp_witness_uses_explicit_catalog_not_old_single_contract");
camp_h.Publish(camp_hit);camp_h.Hurt(camp_hit,camp_castA);camp_h.Stop(camp_castA);camp_h.Ready();
Check(camp_h.Client.BladeRootEnduranceEvents.Any(e=>e.Kind==MobileTumoDemoEventKind.Hurt&&e.Target==camp_a)&&camp_h.Scope.Project(camp_b).Health64==1440,"camp_A_receipt_is_real_held_target_and_does_not_change_B_health");
var camp_posB=camp_h.Scope.Project(camp_b).Position;camp_h.PlaceHero(new(camp_posB.X-.5f,0,camp_posB.Z));var camp_basic=await camp_h.BasicCast(camp_b);camp_h.Accept(camp_basic);camp_h.CastStage(camp_basic);camp_h.Stop(camp_basic);camp_h.BladeBasicReady();
Check(camp_basic.Target==camp_b.Guid&&camp_basic.SpellId==11017,"camp_real_ordinary187_targets_selected_B_with_existing_weapon_source");
Reject(()=>camp_h.PublishState(camp_h.StateValue with{StateSequence=camp_h.StateValue.StateSequence+1,Targets=[new(99999,1)]}),"mobile_tumo_demo_state_domain","camp_rejects_arbitrary_target_directory");
var camp_originalDead=new PacketWriter();camp_originalDead.Guid(camp_h.Npc);camp_originalDead.String16("");camp_h.World(new(171,camp_originalDead.ToArray()));
camp_h.PublishState(camp_h.StateValue with{StateSequence=camp_h.StateValue.StateSequence+1,TargetKnown=false,TargetCreationGeneration=0,Targets=camp_h.StateValue.Targets!.Where(t=>t.Uid!=28732).ToArray()});
Check(!camp_h.Client.IsBladeRootEnduranceTarget(camp_h.Target)&&camp_h.Client.IsBladeRootEnduranceTarget(camp_a)&&camp_h.Client.IsBladeRootEnduranceTarget(camp_b),"camp_survives_original28732_death_with_remaining_targets");
camp_h.World(MobileWorldCodec.EncodeRemoveObject(camp_a.Guid));Check(!camp_h.Client.IsBladeRootEnduranceTarget(camp_a)&&camp_h.Client.IsBladeRootEnduranceTarget(camp_b),"camp_A83_retires_only_A_selection");
camp_h.World(camp_h.CreateNpc(camp_a.Guid.Uid));var camp_freshA=camp_h.Scope.Registry.FindController(camp_a.Guid)!;
Check(!camp_h.Client.IsBladeRootEnduranceTarget(camp_freshA),"camp_same_UID_new82_waits_for_fresh_directory");
Reject(()=>camp_h.PublishState(camp_h.StateValue with{StateSequence=camp_h.StateValue.StateSequence+1}),"mobile_blade_root_field_target_generation","camp_old_server_generation_cannot_bind_replacement");
camp_h.PublishState(camp_h.StateValue with{StateSequence=camp_h.StateValue.StateSequence+1,Targets=camp_h.StateValue.Targets!.Select(t=>t.Uid==camp_a.Guid.Uid?t with{CreationGeneration=2}:t).ToArray()});
Check(camp_h.Client.IsBladeRootEnduranceTarget(camp_freshA),"camp_new_generation_rebinds_only_replacement_A");
await using var camp_leaving=await Harness.Create(camp:true);camp_leaving.Ready();camp_leaving.ReceiveMp(100);var camp_leaveTarget=camp_leaving.Scope.Registry.FindController(camp_a.Guid)!;var camp_leavePos=camp_leaving.Scope.Project(camp_leaveTarget).Position;camp_leaving.PlaceHero(new(camp_leavePos.X-.5f,0,camp_leavePos.Z));
var camp_leaveCast=await camp_leaving.Cast(1038,camp_leaveTarget);camp_leaving.Accept(camp_leaveCast);camp_leaving.CastStage(camp_leaveCast);var camp_leaveHit=camp_leaving.Witness(camp_leaveCast,2,1,1440,1439);var camp_leaveState=camp_leaving.PendingState(camp_leaveHit);var camp_prefix=camp_leaving.Call("CaptureTumoLeavingPrefix");camp_leaving.Call("RetireScope");camp_leaving.Field("_tumoRetiredPrefix",camp_prefix);camp_leaving.Field("<Phase>k__BackingField",MobileBootstrapPhase.Leaving);camp_leaving.Field("_bladeRootEnduranceCampAccepted",false);
Check(!camp_leaving.DrainState(camp_leaveState with{RootImpact=camp_leaveHit with{TargetUid=28732}})&&camp_leaving.DrainState(camp_leaveState)&&camp_leaving.Drain(camp_leaving.HurtPacket(camp_leaveHit,camp_leaveCast)),"camp_retired_prefix_captures_capability_and_drains_only_held_target_receipt");
var camp_login=(AuthRequest)camp_h.Call("PrepareTumoDemoAuthentication",Op.AuthLogin,new AuthRequest())!;var camp_resume=(ResumeRequest)camp_h.Call("PrepareTumoDemoAuthentication",Op.AuthResume,new ResumeRequest())!;
Check(camp_login.BladeRootEnduranceCamp&&camp_resume.BladeRootEnduranceCamp&&!camp_login.BladeRootField,"camp_requested_on_current25_login_and_resume_only");
await using var camp_old=await Harness.Create();camp_old.Ready();camp_old.Call("AcceptTumoDemoAuthentication",new AuthResult{BladeRootEnduranceAccepted=true});
Check(!camp_old.Client.CanUseBladeRootEnduranceCamp&&camp_old.Client.IsBladeRootEnduranceTarget(camp_old.Target),"old_server_falls_back_to_original_single_target25");
Reject(()=>camp_old.PublishState(camp_old.StateValue with{StateSequence=camp_old.StateValue.StateSequence+1,Targets=[new(28732,1)]}),"mobile_tumo_demo_state_domain","old_server_domain_does_not_silently_admit_camp_directory");
await using var camp_wrong=await Harness.Create(endurance:false);
Reject(()=>camp_wrong.Call("AcceptTumoDemoAuthentication",new AuthResult{BladeRootCombatAccepted=true,BladeRootEnduranceCampAccepted=true}),"blade_endurance_camp_unrequested_capability","camp_is_not_granted_to_other_Root_modes");

Console.WriteLine($"FINALPASS {checks} Root client checks including bounded public observer v1/v2/v3 controls; synthetic wire, no Host or Store claim");


});

// Match the production main-thread ownership across loopback awaits and final disposal.
sealed class FixtureThread : SynchronizationContext, IDisposable
{
    private readonly System.Collections.Concurrent.BlockingCollection<(SendOrPostCallback Callback, object? State)> _queue = new();
    public override void Post(SendOrPostCallback callback, object? state) => _queue.Add((callback,state));
    public static void Run(Func<Task> body)
    {
        var prior=Current;using var context=new FixtureThread();SetSynchronizationContext(context);
        try
        {
            var task=body();
            _ = task.ContinueWith(_ => context._queue.CompleteAdding(),CancellationToken.None,TaskContinuationOptions.ExecuteSynchronously,TaskScheduler.Default);
            foreach(var work in context._queue.GetConsumingEnumerable())work.Callback(work.State);
            task.GetAwaiter().GetResult();
        }
        finally {SetSynchronizationContext(prior);}
    }
    public void Dispose() => _queue.Dispose();
}

sealed class Harness : IAsyncDisposable
{
    public MobileBootstrapClient Client { get; }
    public ObjGuid Hero { get; } = ObjGuid.Create(42, 11);
    public ObjGuid Npc { get; } = ObjGuid.Create(28732, 10);
    private InstGuid Map { get; } = InstGuid.Create(1, 8, 1);
    public New_OrdinaryRenderScope Scope { get; private set; } = null!;
    public New_OrdinaryObject Target { get; private set; } = null!;
    public MobileBladeActionDefinition Tumo { get; }
    public MobileBladeActionDefinition Wubu { get; }
    public MobileBladeActionDefinition Zhanmo { get; }
    public MobileBladeActionDefinition Ranmu { get; }
    public MobileBladeActionDefinition Fengmo { get; }
    public MobileBladeActionDefinition Wuchang { get; }
    public MobileBladeActionDefinition Damo { get; }
    public MobileBladeActionDefinition Luohan { get; }
    public MobileBladeActionDefinition Jiaye { get; }
    public MobileBladeActionDefinition Weituo { get; }
    public MobileBladeActionDefinition Wenshu { get; }
    public MobileBladeActionDefinition Daxumi { get; }
    public MobileBladeActionDefinition Fuhu { get; }
    public MobileBladeActionDefinition Basic { get; } = new(){DefinitionId=MobileBladeBasicAttackContract.DefinitionId,ConfigurationDigest=new string('d',64),SourceSkillId=1,DisplaySkillId=11001,Level=1,ManaCost=0,ChantMilliseconds=0,ChannelMilliseconds=667,CastMilliseconds=400,NormalStopMilliseconds=1067,Requirement=MobileBladeBasicAttackContract.Requirement,Cooldown=MobileBladeBasicAttackContract.Cooldown};
    public MobileBladeActionDefinition BladeBasic { get; } = new(){DefinitionId=MobileBladeBladeBasicAttackContract.DefinitionId,ConfigurationDigest=new string('b',64),SourceSkillId=3,DisplaySkillId=11017,Level=1,ManaCost=0,ChantMilliseconds=0,ChannelMilliseconds=500,CastMilliseconds=500,NormalStopMilliseconds=1000,Requirement=MobileBladeBladeBasicAttackContract.Requirement,Cooldown=MobileBladeBladeBasicAttackContract.Cooldown};
    public MobileBladeActionDefinition GloveBasic { get; } = new(){DefinitionId=MobileBladeGloveBasicAttackContract.DefinitionId,ConfigurationDigest=new string('9',64),SourceSkillId=2,DisplaySkillId=11001,Level=1,ManaCost=0,ChantMilliseconds=0,ChannelMilliseconds=667,CastMilliseconds=400,NormalStopMilliseconds=1067,Requirement=MobileBladeGloveBasicAttackContract.Requirement,Cooldown=MobileBladeGloveBasicAttackContract.Cooldown};
    public MobileBladeActionDefinition StaffBasic { get; } = new(){DefinitionId=MobileBladeStaffBasicAttackContract.DefinitionId,ConfigurationDigest=new string('6',64),SourceSkillId=6,DisplaySkillId=11277,Level=1,ManaCost=0,ChantMilliseconds=0,ChannelMilliseconds=500,CastMilliseconds=433,NormalStopMilliseconds=1000,Requirement=MobileBladeStaffBasicAttackContract.Requirement,Cooldown=MobileBladeStaffBasicAttackContract.Cooldown};
    public MobileBladeActionDefinition Definition(int display) => display switch {11277=>StaffBasic,11017=>BladeBasic,11001=>Basic,1038=>Tumo,11027=>Wubu,11036=>Zhanmo,11037=>Ranmu,11040=>Fengmo,11041=>Wuchang,11038=>Damo,11069=>Luohan,11070=>Jiaye,11072=>Weituo,11073=>Wenshu,11075=>Daxumi,11046=>Fuhu,_=>throw new InvalidDataException("fixture_definition")};
    private MobileTumoDemoState _state = new();
    private TcpListener _listener = null!; private TcpClient _peer = null!;
    private long _generation = 1;
    public int MaximumHp { get; }
    public long ClockMs { get; set; }
    public MobileTumoDemoState StateValue => _state;
    private readonly bool _chase, _camp;
    private Harness(bool endurance,bool chase,bool camp)
    {
        _chase=chase; _camp=camp; MaximumHp = endurance ? 1440 : 144;
        Client = new(requireGodotPresentation: true, monotonicMilliseconds: () => ClockMs, enableRepeatedPath: true, enableNativeClock: true, enableOrdinaryCreature: true, enableEquipmentCrossMap: true, enableMultiCornerPath: true, enableBladeRootCombat: !endurance, enableBladeRootEndurance: endurance);
        Tumo = new() { DefinitionId = MobileBladeRootCombatContract.TumoDefinitionId, ConfigurationDigest = new string(endurance ? 'c' : 'a', 64), SourceSkillId = 2359, DisplaySkillId = 1038, Level = 1, ManaCost = 1, ChantMilliseconds = 0, ChannelMilliseconds = 666, CastMilliseconds = 266, NormalStopMilliseconds = 1000 };
        Tumo = Tumo with { Cooldown = MobileBladeCooldownContract.ForDefinitionId(Tumo.DefinitionId), Requirement = MobileLuohanRootContract.RequirementForDefinitionId(Tumo.DefinitionId) };
        Wubu = Tumo with { DefinitionId = MobileBladeRootCombatContract.WubuDefinitionId, ConfigurationDigest = new string(endurance ? 'd' : 'b', 64), SourceSkillId = 2360, DisplaySkillId = 11027, ChannelMilliseconds = 500, CastMilliseconds = 500 };
        Wubu = Wubu with { Cooldown = MobileBladeCooldownContract.ForDefinitionId(Wubu.DefinitionId), Requirement = MobileLuohanRootContract.RequirementForDefinitionId(Wubu.DefinitionId) };
        Zhanmo = Tumo with {DefinitionId=MobileBladeRootCombatContract.ZhanmoDefinitionId, ConfigurationDigest=new string('f',64),SourceSkillId=24,DisplaySkillId=11036,ManaCost=2,CastMilliseconds=333};
        Zhanmo = Zhanmo with { Cooldown = MobileBladeCooldownContract.ForDefinitionId(Zhanmo.DefinitionId), Requirement = MobileLuohanRootContract.RequirementForDefinitionId(Zhanmo.DefinitionId) };
        Ranmu = Zhanmo with {DefinitionId=MobileBladeRootCombatContract.RanmuDefinitionId, ConfigurationDigest=new string('a',64),SourceSkillId=27,DisplaySkillId=11037,ManaCost=5,NormalStopMilliseconds=1034};
        Ranmu = Ranmu with { Cooldown = MobileBladeCooldownContract.ForDefinitionId(Ranmu.DefinitionId), Requirement = MobileLuohanRootContract.RequirementForDefinitionId(Ranmu.DefinitionId) };
        Fengmo = Zhanmo with {DefinitionId=MobileBladeRootCombatContract.FengmoDefinitionId, ConfigurationDigest=new string('b',64),SourceSkillId=25,DisplaySkillId=11040,ManaCost=3,ChannelMilliseconds=600,CastMilliseconds=433,NormalStopMilliseconds=1034};
        Fengmo = Fengmo with { Cooldown = MobileBladeCooldownContract.ForDefinitionId(Fengmo.DefinitionId), Requirement = MobileLuohanRootContract.RequirementForDefinitionId(Fengmo.DefinitionId) };
        Wuchang = Zhanmo with {DefinitionId=MobileBladeRootCombatContract.WuchangDefinitionId,ConfigurationDigest=new string('9',64),SourceSkillId=28,DisplaySkillId=11041,ManaCost=6,ChannelMilliseconds=600,CastMilliseconds=266,NormalStopMilliseconds=1000,Followup=MobileBladeRootCombatContract.WuchangFollowup};
        Wuchang = Wuchang with { Cooldown = MobileBladeCooldownContract.ForDefinitionId(Wuchang.DefinitionId), Requirement = MobileLuohanRootContract.RequirementForDefinitionId(Wuchang.DefinitionId) };
        Damo = Zhanmo with {DefinitionId=MobileBladeRootCombatContract.DamoDefinitionId,ConfigurationDigest=new string('8',64),SourceSkillId=31,DisplaySkillId=11038,ManaCost=14,ChannelMilliseconds=466,CastMilliseconds=400,NormalStopMilliseconds=1301,Followup=MobileBladeRootCombatContract.DamoFollowup};
        Damo = Damo with { Cooldown = MobileBladeCooldownContract.ForDefinitionId(Damo.DefinitionId), Requirement = MobileLuohanRootContract.RequirementForDefinitionId(Damo.DefinitionId) };
        Luohan = Tumo with {DefinitionId=MobileBladeRootCombatContract.LuohanDefinitionId,ConfigurationDigest=new string('7',64),SourceSkillId=35,DisplaySkillId=11069,ManaCost=0,ChannelMilliseconds=166,CastMilliseconds=300,NormalStopMilliseconds=1000,Followup=null};
        Luohan = Luohan with {Cooldown=MobileBladeCooldownContract.ForDefinitionId(Luohan.DefinitionId),Requirement=MobileLuohanRootContract.RequirementForDefinitionId(Luohan.DefinitionId)};
        Jiaye = Luohan with {DefinitionId=MobileBladeRootCombatContract.JiayeDefinitionId,ConfigurationDigest=new string('8',64),SourceSkillId=36,DisplaySkillId=11070};
        Jiaye = Jiaye with {Cooldown=MobileBladeCooldownContract.ForDefinitionId(Jiaye.DefinitionId),Requirement=MobileLuohanRootContract.RequirementForDefinitionId(Jiaye.DefinitionId)};
        Weituo = Jiaye with {DefinitionId=MobileBladeRootCombatContract.WeituoDefinitionId,ConfigurationDigest=new string('9',64),SourceSkillId=38,DisplaySkillId=11072};
        Weituo = Weituo with {Cooldown=MobileBladeCooldownContract.ForDefinitionId(Weituo.DefinitionId),Requirement=MobileLuohanRootContract.RequirementForDefinitionId(Weituo.DefinitionId)};
        Wenshu = Weituo with {DefinitionId=MobileBladeRootCombatContract.WenshuDefinitionId,ConfigurationDigest=new string('a',64),SourceSkillId=39,DisplaySkillId=11073};
        Wenshu = Wenshu with {Cooldown=MobileBladeCooldownContract.ForDefinitionId(Wenshu.DefinitionId),Requirement=MobileLuohanRootContract.RequirementForDefinitionId(Wenshu.DefinitionId)};
        Daxumi = Wenshu with {DefinitionId=MobileBladeRootCombatContract.DaxumiDefinitionId,ConfigurationDigest=new string('b',64),SourceSkillId=41,DisplaySkillId=11075,ChannelMilliseconds=433,CastMilliseconds=266};
        Daxumi = Daxumi with {Cooldown=MobileBladeCooldownContract.ForDefinitionId(Daxumi.DefinitionId),Requirement=MobileLuohanRootContract.RequirementForDefinitionId(Daxumi.DefinitionId)};
        Fuhu = Tumo with {DefinitionId=MobileBladeRootCombatContract.FuhuDefinitionId,ConfigurationDigest=new string('c',64),SourceSkillId=46,DisplaySkillId=11046,ManaCost=8,ChantMilliseconds=633,ChannelMilliseconds=0,CastMilliseconds=433,NormalStopMilliseconds=1067};
        Fuhu = Fuhu with {Cooldown=MobileBladeCooldownContract.ForDefinitionId(Fuhu.DefinitionId),Requirement=MobileLuohanRootContract.RequirementForDefinitionId(Fuhu.DefinitionId)};
    }
    public bool HasHeldRoot=>typeof(MobileBootstrapClient).GetField("_tumoRoot",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(Client) is not null;
    public uint IssuedSerial => (uint)typeof(MobileBootstrapClient).GetField("_tumoSerial",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(Client)!;
    public bool PacketWaiting => _peer.Available != 0;
    public void PlaceHero(Vector3f position) => Field("<RepeatedPath>k__BackingField",new MobileRepeatedPathState(Hero,position,new(0,0,1)));
    public void PlaceNearTarget()
    { var position=Target.Snapshot().Body.Locatable.Position;PlaceHero(new(position.X-0.5f,0,position.Z)); }
    public void SetMp(int mp) => Field("<Presentation>k__BackingField", new MobileBootstrapSnapshot(Client.Presentation.Map, Client.Presentation.Entered, Client.Presentation.Hero! with {Mp=mp}, Client.Presentation.Npcs));
    public void ReceiveMp(int mp)
    {
        // Unlike the pre-cast SetMp fixture, a real85 retains this Hero creation.
        var hero=Client.Presentation.Hero ?? throw new InvalidDataException("fixture_hero");
        if(Client.HeroAttributes is null)
        {
            var initial=new long[AttributeCodec.GetShape(85,ObjectPropertyType.Hero).ValueCount];
            initial[3]=hero.Hp;initial[4]=hero.MaxHp;initial[5]=hero.Mp ?? 0;initial[6]=hero.MaxMp ?? 110;
            var initial32=new int[38];initial32[4]=hero.Level;
            Field("<HeroAttributes>k__BackingField",new MobileAttributeState(new(Client.InstanceId,Client.ConnectionGeneration,Client.ScopeEpoch,Hero,hero),ObjectPropertyType.Hero,initial,initial32));
        }
        World(AttributeCodec.Encode(AttributeCodec.CreateMasked(85,Hero,ObjectPropertyType.Hero,new AttributeValue[]{new(5,checked((ulong)mp)),new(6,110)})));
        if(!ReferenceEquals(hero,Client.Presentation.Hero))throw new InvalidDataException("fixture85_replaced_creation");
    }
    public static async Task<Harness> Create(bool endurance = true,bool chase = false,bool camp = false)
    {
        if(camp&&!endurance)throw new ArgumentException("fixture_camp_requires_endurance");
        var h = new Harness(endurance,chase,camp); h._listener = new(IPAddress.Loopback, 0); h._listener.Start(); var incoming = h._listener.AcceptTcpClientAsync();
        if (!await Task.Run(() => h.Client.Connection.ConnectAsync("127.0.0.1", ((IPEndPoint)h._listener.LocalEndpoint).Port))) throw new IOException("loopback_connect");
        h._peer = await incoming;
        h.Scope = new(h.Hero, h.Map, camp?2+MobileBladeEnduranceCampContract.TargetCatalog.Count:2, OrdinaryAdmissionPolicy.CanonicalCreatureV1, crossMapEntries: true, allowCombatNpc: true, allowBladeEnemyChase:chase,allowBladeEnduranceCamp:camp); h.Scope.Receive(h.CreateNpc()); h.Target = h.Scope.Registry.FindController(h.Npc)!;
        if(camp){foreach(var d in MobileBladeEnduranceCampContract.TargetCatalog)h.Scope.Receive(h.CreateNpc(d.SpawnId));h.Field("_bladeRootEnduranceCampAccepted",true);}
        h.Field("<Phase>k__BackingField", MobileBootstrapPhase.InMap); h.Field("<EnteredMap>k__BackingField", new PlayerEnterMap(h.Hero, h.Map, default, new(0, 0, 1)));
        h.Field("<RepeatedPath>k__BackingField", new MobileRepeatedPathState(h.Hero, default, new(0, 0, 1))); h.Field("<OrdinaryScope>k__BackingField", h.Scope);
        h.Field("<Presentation>k__BackingField", new MobileBootstrapSnapshot(new MobileMapPresentation(h.Client.InstanceId, h.Client.ConnectionGeneration, h.Client.ScopeEpoch, h.Hero, h.Map, default) { PortalTravel = true }, true, new MobileHeroPresentation(h.Hero, h.Map, default, 1011, "fixture", 1, 100, 105, 0, false) { Mp = 100, MaxMp = 110 }, new Dictionary<ObjGuid, MobileNpcPresentation>()));
        var owner = typeof(MobileBootstrapClient).GetNestedType("SelectedWorldOwner", BindingFlags.NonPublic)!;
        h.Field("_worldOwner", Activator.CreateInstance(owner, h.Client.InstanceId, 0L, 0L, h.Hero)); h.Field("_combatHasSpeed", true); h.Field(endurance ? "_bladeRootEnduranceAccepted" : "_bladeRootCombatAccepted", true);
        uint id = MobileTumoWeaponCatalog.WireGuid(42);
        ItemInSlot Blade() => new() { Slot = 10, Item = new() { Guid = id, SerialNumber = id, TypeId = 1001, Count = 1, Creator = 42, Owner = 42 } };
        var body = new HeroCreateBody(); body.Hero.Inventory.BagCapacity = 64; body.Hero.Inventory.Equipment.Add(Blade()); body.Player.VisibleEquipment.Add(Blade());
        uint gloveId=MobileLuohanWeaponCatalog.WireGuid(42);
        body.Hero.Inventory.Bag.Add(new(){Slot=0,Item=new(){Guid=gloveId,SerialNumber=gloveId,TypeId=1005,Count=1,Creator=42,Owner=42}});
        uint staffId=MobileFuhuWeaponCatalog.WireGuid(42);
        body.Hero.Inventory.Bag.Add(new(){Slot=2,Item=new(){Guid=staffId,SerialNumber=staffId,TypeId=1010,Count=1,Creator=42,Owner=42}});
        h.Field("<EquipmentState>k__BackingField", new MobileEquipmentState(h.Hero, body, tumoDemo: true, luohanRoot: true));
        ((Dictionary<ObjGuid, CreateObjectMessage>)typeof(MobileBootstrapClient).GetField("_objects", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(h.Client)!).Add(h.Hero, new(h.Hero, body));
        h._state = new() { PolicyId = endurance ? MobileBladeRootEnduranceContract.PolicyId : MobileBladeRootCombatContract.PolicyId, ActionCatalogVersion = MobileBladeRootCombatContract.ActionCatalogVersion, DachengPassive = MobileDachengPassiveContract.Grant, Definitions = [h.Tumo, h.Wubu, h.Zhanmo, h.Ranmu, h.Fengmo, h.Wuchang, h.Damo, h.Luohan, h.Jiaye, h.Weituo, h.Wenshu, h.Daxumi, h.Fuhu], Enabled = true, Saved = true, CharacterId = 42, Generation = 1, MovementSession = "root-fixture", MapId = 8, StateSequence = 0, PlayerRevision = 1, Revision = 0, ServerTimeMs = 100, NextCastSequence = 1, TargetUid = 28732, TargetKnown = true, TargetCreationGeneration = 1, TargetHealth = endurance ? MobileBladeRootEnduranceContract.TargetHealth : null, Status = "ready", Available = true, Weapon = new() { Known = true, Approved = true, WireGuid = id, Serial = id, Type = 1001, SourceInstanceId = 1, SourceGeneration = 1, BagSlot = -1, InventoryRevision = 1 } };
        if(camp)h._state=h._state with{Targets=h.Scope.Entries.Where(e=>MobileBladeEnduranceCampContract.IsTarget(e.Guid.Uid)).OrderBy(e=>e.Guid.Uid).Select(e=>new MobileBladeRootFieldTarget(e.Guid.Uid,1)).ToArray()};
        h.PlaceNearTarget(); // Existing casts now satisfy the actual Host range precondition.
        h._state = h._state with { Cooldowns=h._state.Definitions.Select(d=>new MobileBladeCooldownState(d.DefinitionId,0)).ToArray(),CooldownClockValid=true,Gas=new(MobileLuohanRootContract.GasPolicyId,1,10,10,1) };
        return h;
    }
    public void Field(string name, object? value) => typeof(MobileBootstrapClient).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(Client, value);
    public object? Call(string name, params object?[] args)
    { try { return typeof(MobileBootstrapClient).GetMethod(name, BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(Client, args); } catch (TargetInvocationException e) when (e.InnerException is not null) { System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(e.InnerException).Throw(); throw; } }
    public void World(Mobile p) => Call("HandleWorld", p);
    public Mobile CreateNpc(uint uid = 28732)
    {
        var d = _camp&&uid!=28732 ? MobileBladeEnduranceCampContract.TargetCatalog.Single(d=>d.SpawnId==uid) : MobileOrdinaryDefinitions.ForMap(8,true,true,true).Single(d => d.SpawnId == uid);
        var body = new CreatureCreateBody { Locatable = new() { InstanceGuidConsumedDiscarded = Map, Position = new(d.X, d.Y, d.Z), Direction = d.HeadingDegrees switch { 0 => new(0,0,1), 90 => new(1,0,0), 180 => new(0,0,-1), 270 => new(-1,0,0), _ => throw new InvalidDataException("fixture_heading") }, ModelId = d.ModelId, LifeTimeMilliseconds = -1 }, Unit = new() { CharPrototypeId = d.PrototypeId }, Creature = new() { SpawnId = uid, NameOverride = d.Name } };
        if(_chase){body.Values32[9]=BitConverter.SingleToInt32Bits(4);body.Values32[10]=BitConverter.SingleToInt32Bits(360);}
        body.Values32[4] = 1; body.Values64[3] = body.Values64[4] = MaximumHp; return MobileWorldCodec.EncodeCreateObject(new(ObjGuid.Create(uid, 10), body), Hero);
    }
    public static Mobile ChasePath(ObjGuid guid,Vector3f start,Vector3f end,ushort opcode=215)
    {
        var w=new PacketWriter();w.Guid(guid);w.Vec3(start);w.Vec3(new(-1,0,0));
        if(opcode==215){w.Vec3(new(0,float.MaxValue,0));w.Vec3(end);w.F32(0);w.U32(0);w.U32(1);w.Vec3(end);}else w.U32(0);
        return new(opcode,w.ToArray());
    }
    public static Mobile ChaseStop(ObjGuid guid,Vector3f position)
    {var w=new PacketWriter();w.Guid(guid);w.Vec3(position);w.Vec3(new(-1,0,0));return new(217,w.ToArray());}
    private void State(MobileTumoDemoState state) => Call("ReceiveTumoDemoState", new Wire(MobileTumoDemoOp.State, WireJson.Encode(state)));
    public void PublishState(MobileTumoDemoState value) { State(value); _state = value; }
    public void ReplayState(MobileTumoDemoState value) => State(value);
    public MobileBladeCooldownState[] Deadlines(int display,long until) => _state.Cooldowns!.Select(d=>d.DefinitionId==Definition(display).DefinitionId?d with{ReadyAtMs=until}:d).ToArray();
    public void Ready() { PublishState(_state with { StateSequence = _state.StateSequence + 1, RootImpact = null,
        TargetKnown = true, TargetCreationGeneration = _generation,
        PendingCastSerial = 0, PendingCastInstance = 0, PendingDefinitionId = "", Status = "ready", Available = true }); }
    public async Task<ushort> Swap(uint type,bool equip=true)
    {
        var equipment=Client.EquipmentState!;var item=equipment.Items.Single(i=>i.TypeId==type);
        if(!Client.RequestEquipment(equipment,item))throw new InvalidDataException("fixture_equipment_request");
        using var timeout=new CancellationTokenSource(3000);
        var wire=await FrameCodec.ReadAsync(_peer.GetStream(),timeout.Token)??throw new IOException("closed");
        if(wire.Opcode!=(equip?98:100))throw new InvalidDataException("fixture_equipment_opcode");
        var reader=new PacketReader(wire.Payload);uint source=reader.U32(),target=reader.U32();reader.EnsureEnd();
        World(MobileWorldCodec.EncodeInventorySwap(new(equip?1:0,source,equip?0:1,equip?10u:target)));
        World(new((ushort)(equip?99:101),Array.Empty<byte>()));
        World(MobileWorldCodec.EncodeEquipmentReload(new(Hero,equipment.Equipment)));
        var actual=equipment.Items.SingleOrDefault(i=>i.Storage==0)??equipment.Items.Single(i=>i.TypeId==1001);
        PublishState(_state with{StateSequence=_state.StateSequence+1,BasicAttack=_state.BasicAttack is {} basic ? basic with{EmptyWeapon=actual.Storage!=0}:null,BladeBasicAttack=_state.BladeBasicAttack is {} bladeBasic ? bladeBasic with{WeaponEquipped=actual.Storage==0&&actual.TypeId==1001}:null,GloveBasicAttack=_state.GloveBasicAttack is {} gloveBasic ? gloveBasic with{WeaponEquipped=actual.Storage==0&&actual.TypeId==1005}:null,StaffBasicAttack=_state.StaffBasicAttack is {} staffBasic ? staffBasic with{WeaponEquipped=actual.Storage==0&&actual.TypeId==1010}:null,Weapon=new(){Known=true,Approved=actual.Storage==0,WireGuid=actual.Guid,Serial=actual.SerialNumber,Type=actual.TypeId,SourceInstanceId=actual.TypeId==1010?3:actual.TypeId==1005?2:1,SourceGeneration=1,BagSlot=actual.Storage==0?-1:checked((int)actual.Slot),InventoryRevision=(_state.Weapon ?? throw new InvalidDataException("fixture_weapon_state")).InventoryRevision+1}});
        return wire.Opcode;
    }
    public HeroCreateBody EquipmentBody(bool includeGlove)
    {
        var body=new HeroCreateBody();body.Hero.Inventory.BagCapacity=64;
        foreach(var item in Client.EquipmentState!.Items.Where(i=>includeGlove||i.TypeId==1001))
            if(item.Storage==0){body.Hero.Inventory.Equipment.Add(item.Wire());body.Player.VisibleEquipment.Add(item.Wire());}else body.Hero.Inventory.Bag.Add(item.Wire());
        return body;
    }
    public void EnableBasic()
    {
        Field("_bladeRootBasicAttackAccepted",true);
        PublishState(_state with{StateSequence=_state.StateSequence+1,BasicAttack=new(MobileBladeBasicAttackContract.PolicyId,1,Basic,Client.EquipmentState!.HasEquippedWeapon==false,0)});
    }
    public void BasicReady(long deadline=0,long serverTime=100)
    { PublishState(_state with{StateSequence=_state.StateSequence+1,ServerTimeMs=serverTime,RootImpact=null,TargetKnown=true,TargetCreationGeneration=_generation,
        PendingCastSerial=0,PendingCastInstance=0,PendingDefinitionId="",Status="weapon_required",Available=false,
        BasicAttack=new(MobileBladeBasicAttackContract.PolicyId,1,Basic,Client.EquipmentState!.HasEquippedWeapon==false,deadline)}); }
    public void EnableBladeBasic()
    {
        Field("_bladeRootBladeBasicAttackAccepted",true);
        BladeBasicReady();
    }
    public void BladeBasicReady(long deadline=0,long serverTime=100)
    { PublishState(_state with{StateSequence=_state.StateSequence+1,ServerTimeMs=serverTime,RootImpact=null,TargetKnown=true,TargetCreationGeneration=_generation,
        PendingCastSerial=0,PendingCastInstance=0,PendingDefinitionId="",Status="ready",Available=true,
        BladeBasicAttack=new(MobileBladeBladeBasicAttackContract.PolicyId,1,BladeBasic,Client.EquipmentState!.Equipment.Any(i=>i.Item.TypeId==1001),deadline)}); }
    public void EnableGloveBasic()
    {
        Field("_bladeRootGloveBasicAttackAccepted",true);
        GloveBasicReady();
    }
    public void GloveBasicReady(long deadline=0,long serverTime=100)
    { PublishState(_state with{StateSequence=_state.StateSequence+1,ServerTimeMs=serverTime,RootImpact=null,TargetKnown=true,TargetCreationGeneration=_generation,
        PendingCastSerial=0,PendingCastInstance=0,PendingDefinitionId="",Status="ready",Available=true,
        GloveBasicAttack=new(MobileBladeGloveBasicAttackContract.PolicyId,1,GloveBasic,Client.EquipmentState!.Equipment.Any(i=>i.Item.TypeId==1005),deadline)}); }
    public MobileBladeObserverStart ObserverGloveStart(uint serial)=>ObserverStart(serial,11001) with{PolicyId=MobileBladeObserverContract.PolicyIdFor(GloveBasic),PolicyVersion=MobileBladeObserverContract.VersionFor(GloveBasic),Definition=GloveBasic};
    public void EnableStaffBasic()
    {
        Field("_bladeRootStaffBasicAttackAccepted",true);
        StaffBasicReady();
    }
    public void StaffBasicReady(long deadline=0,long serverTime=100)
    { PublishState(_state with{StateSequence=_state.StateSequence+1,ServerTimeMs=serverTime,RootImpact=null,TargetKnown=true,TargetCreationGeneration=_generation,
        PendingCastSerial=0,PendingCastInstance=0,PendingDefinitionId="",Status="ready",Available=true,
        StaffBasicAttack=new(MobileBladeStaffBasicAttackContract.PolicyId,1,StaffBasic,Client.EquipmentState!.Equipment.Any(i=>i.Item.TypeId==1010),deadline)}); }
    public MobileBladeObserverStart ObserverStaffStart(uint serial)=>ObserverStart(serial,11277) with{PolicyId=MobileBladeObserverContract.PolicyIdFor(StaffBasic),PolicyVersion=MobileBladeObserverContract.VersionFor(StaffBasic),Definition=StaffBasic};
    public async Task<MobileSpellCastRequest> BasicCast(New_OrdinaryObject? target = null)
    {
        if(!Client.TryCastBladeRootBasicAttack(target ?? Target))throw new InvalidDataException("fixture_basic_cast_"+Client.BladeRootBasicAttackUnavailableReason(Target));
        var packet=await ReadWire();if(packet.Opcode!=187)throw new InvalidDataException("fixture_basic187");
        return MobileWorldCodec.DecodeSpellCastRequest(new(packet.Opcode,packet.Payload));
    }
    public async Task<MobileSpellCastRequest> Cast(int display, New_OrdinaryObject? target = null)
    {
        if (!Client.TryCastBladeRootEndurance(target ?? Target, display)) throw new Exception("actual187_not_admitted");
        using var timeout = new CancellationTokenSource(3000); var p = await FrameCodec.ReadAsync(_peer.GetStream(), timeout.Token) ?? throw new IOException("closed");
        if (p.Opcode != 187) throw new InvalidDataException("not187"); return MobileWorldCodec.DecodeSpellCastRequest(new(p.Opcode, p.Payload));
    }
    private static ulong Instance(MobileSpellCastRequest cast) => 1000UL + cast.SpellSerial;
    public Mobile StagePacket(ushort opcode, MobileSpellCastRequest cast, uint duration, Vector3f? targetPosition = null) => MobileWorldCodec.EncodeSpellStage(opcode, new(Hero, default, cast.Direction, Instance(cast), checked((uint)cast.SpellId), 1, cast.Target, targetPosition ?? cast.TargetPosition, cast.SpellSerial, 0, duration, 0, 1));
    public void Accept(MobileSpellCastRequest cast) { World(MobileWorldCodec.EncodeSpellCastResponse(new(cast.SpellSerial, Instance(cast), 0))); World(StagePacket(193, cast, Definition(cast.SpellId).ChantMilliseconds)); World(StagePacket(194, cast, Definition(cast.SpellId).ChannelMilliseconds)); }
    public void CastStage(MobileSpellCastRequest cast, Vector3f? targetPosition = null) => World(StagePacket(195, cast, Definition(cast.SpellId).CastMilliseconds, targetPosition));
    public MobileBladeRootImpactWitness Witness(MobileSpellCastRequest cast, int result, long damage, long before, long after, int ordinal = 1, string? skip = null) => new() { CastSerial = cast.SpellSerial, CastInstance = Instance(cast), DefinitionId = Definition(cast.SpellId).DefinitionId, TargetUid = cast.Target.Uid, TargetCreationGeneration = _generation, Ordinal = ordinal, FollowupSkipReason = skip, AttackResult = result, Damage = damage, HpBefore = before, HpAfter = after, MaximumHp = MaximumHp, TargetHealth = Client.EnableBladeRootEndurance ? MobileBladeRootEnduranceContract.TargetHealth : null };
    public MobileTumoDemoState PendingState(MobileBladeRootImpactWitness w, bool known = true) => _state with { StateSequence = _state.StateSequence + 1, RootImpact = w, TargetKnown = known, TargetCreationGeneration = known ? _generation : 0, PendingCastSerial = w.CastSerial, PendingCastInstance = w.CastInstance, PendingDefinitionId = w.DefinitionId, Status = "busy", Available = false };
    public void Publish(MobileBladeRootImpactWitness w, bool known = true) { var next = PendingState(w, known); State(next); _state = next; }
    public Mobile HurtPacket(MobileBladeRootImpactWitness w, MobileSpellCastRequest cast) => MobileWorldCodec.EncodeUnitHurt(new(cast.Target, Hero, w.AttackResult, w.Damage, w.HpAfter, checked((uint)cast.SpellId)));
    public void Hurt(MobileBladeRootImpactWitness w, MobileSpellCastRequest cast) => World(HurtPacket(w, cast));
    public MobileSpellStop StopValue(MobileSpellCastRequest cast, bool canceled = false) => new(Hero, default, cast.Direction, Instance(cast), checked((uint)cast.SpellId), 1, cast.Target, cast.TargetPosition, cast.SpellSerial, 0, canceled, 0);
    public void Stop(MobileSpellCastRequest cast, bool canceled = false) => World(MobileWorldCodec.EncodeSpellStop(StopValue(cast, canceled)));
    public void Health(ulong hp) => World(AttributeCodec.Encode(AttributeCodec.CreateMasked(85, Npc, ObjectPropertyType.Creature, new AttributeValue[] { new(3, hp), new(4, (ulong)MaximumHp) })));
    public void Die() { var writer = new PacketWriter(); writer.Guid(Npc); writer.String16(""); World(new(171, writer.ToArray())); }
    public void Recreate(uint uid = 28732) { World(MobileWorldCodec.EncodeRemoveObject(ObjGuid.Create(uid, 10))); World(CreateNpc(uid)); Target = Scope.Registry.FindController(Npc)!; _generation++; }
    public bool Drain(Mobile p) => (bool)Call("TryDrainRetiredTumoPacket", new Wire(p.Opcode, p.Payload))!;
    public bool DrainState(MobileTumoDemoState state) => (bool)Call("TryDrainRetiredTumoPacket", new Wire(MobileTumoDemoOp.State, WireJson.Encode(state)))!;

    public async Task<MobileBladeGasSupplyRequest> SupplyRequest()
    {
        if(!Client.TryRefillBladeTestGas())throw new InvalidDataException("fixture_supply_not_admitted");
        using var timeout=new CancellationTokenSource(3000);
        var wire=await FrameCodec.ReadAsync(_peer.GetStream(),timeout.Token)??throw new IOException("closed");
        if(wire.Opcode!=MobileBladeGasSupplyContract.Request)throw new InvalidDataException("fixture_supply_opcode");
        return WireJson.Decode<MobileBladeGasSupplyRequest>(wire.Payload);
    }
    public MobileBladeGasSupplyReply SupplyReplyFor(MobileBladeGasSupplyRequest request,long sequence)
    {
        var before=_state.Gas??throw new InvalidDataException("fixture_supply_gas");
        var receipt=new MobileBladeGasSupplyReceipt(MobileBladeGasSupplyContract.PolicyId,1,sequence,
            MobileBladeGasSupplyContract.OperationIdFor(request.RequestId,request.MovementSession),MobileBladeGasSupplyContract.RequestHashFor(request),
            request.CharacterId,request.Generation,request.MovementSession,request.MapId,100,_state.NextCastSequence-1,
            request.ExpectedOwnerRevision,request.ExpectedOwnerRevision+1,before,10-before.Current,
            new(MobileBladeGasSupplyContract.GasPolicyId,1,10,10,before.Revision+1));
        return new(){RequestId=request.RequestId,PolicyId=MobileBladeGasSupplyContract.PolicyId,CharacterId=request.CharacterId,
            Generation=request.Generation,MovementSession=request.MovementSession,MapId=request.MapId,Accepted=true,Saved=true,Receipt=receipt};
    }
    public void SupplyReply(MobileBladeGasSupplyReply reply)=>Call("ReceiveBladeGasSupplyReply",new Wire(MobileBladeGasSupplyContract.Reply,WireJson.Encode(reply)));
    public bool DrainSupplyReply(MobileBladeGasSupplyReply reply)=>(bool)Call("TryDrainRetiredTumoPacket",new Wire(MobileBladeGasSupplyContract.Reply,WireJson.Encode(reply)))!;
    public ObjGuid ObserverGuid => ObjGuid.Create(43,11);
    public New_OrdinaryObject ObserverCaster => Client.RemotePlayerScope!.Registry.FindController(ObserverGuid)!;
    public void EnableObserver()
    {
        Field("_bladeObserverAccepted",true);
        Field("<RemotePlayerScope>k__BackingField",new New_OrdinaryRenderScope(Hero,Map,1,OrdinaryAdmissionPolicy.RemotePlayerV1,allowPathMotion:true,allowCrossMapRemote:true,allowEquipment:true));
    }
    public ItemInSlot ObserverItem(uint type,bool wrongIdentity=false)
    {
        uint id=type switch{1001=>MobileTumoWeaponCatalog.WireGuid(43),1005=>MobileLuohanWeaponCatalog.WireGuid(43),1010=>MobileFuhuWeaponCatalog.WireGuid(43),_=>0};
        return new(){Slot=10,Item=new(){Guid=wrongIdentity?id-1:id,SerialNumber=id,TypeId=type,Count=1,Creator=43,Owner=43}};
    }
    public void CreateObserverCaster(bool dead=false,bool percent=false)
    {
        var body=new PlayerCreateBody{Locatable=new(){InstanceGuidConsumedDiscarded=Map,Position=Target.Snapshot().Body.Locatable.Position,Direction=new(0,0,1)},Unit=new(){CharPrototypeId=900,IsDead=dead}};
        body.Player.CreateConfigId=1011;body.Player.Name="observer-caster";body.Player.VisibleEquipment.Add(ObserverItem(1005));
        body.Values32[4]=1;body.Values32[9]=BitConverter.SingleToInt32Bits(2);body.Values64[3]=dead?0:100;body.Values64[4]=percent?100:105;
        World(MobileWorldCodec.EncodeCreateObject(new(ObserverGuid,body),Hero));
    }
    public void ObserverEquip(uint type)=>World(MobileWorldCodec.EncodeEquipmentReload(new(ObserverGuid,type==0?Array.Empty<ItemInSlot>():[ObserverItem(type)])));
    public MobileBladeObserverStart ObserverStart(uint serial,int display=11069)=>new(){PolicyId=MobileBladeObserverContract.PolicyIdFor(Definition(display)),PolicyVersion=MobileBladeObserverContract.VersionFor(Definition(display)),
        PublicationId=serial.ToString("x32"),ObserverCharacterId=42,ObserverGeneration=1,ObserverMovementSession=_state.MovementSession,MapId=8,
        RuntimeMode=MobileBladeRootEnduranceContract.RuntimeMode,CasterUid=43,CasterCharacterGeneration=1,CasterCreationGeneration=1,
        TargetSessionEpoch=new string('f',32),TargetUid=28732,TargetCreationGeneration=1,CastSerial=serial,CastInstance=(43UL<<32)|serial,
        Definition=Definition(display),TargetHealth=MobileBladeRootEnduranceContract.TargetHealth,MaximumHp=1440};
    public void ObserverControl(MobileBladeObserverStart start)=>Call("ReceiveBladeObserverControl",new Wire(MobileBladeObserverContract.Start,WireJson.Encode(start)));
    public void ObserverControl(MobileBladeObserverImpact impact)=>Call("ReceiveBladeObserverControl",new Wire(MobileBladeObserverContract.Impact,WireJson.Encode(impact)));
    public void ObserverStage(MobileBladeObserverStart start,ushort opcode,Vector3f? targetPosition=null)
    {
        var definition=start.Definition!;uint duration=opcode switch{193=>definition.ChantMilliseconds,194=>definition.ChannelMilliseconds,_=>definition.CastMilliseconds};var position=Target.Snapshot().Body.Locatable.Position;
        World(MobileWorldCodec.EncodeSpellStage(opcode,new(ObserverGuid,position,new(1,0,0),start.CastInstance,checked((uint)definition.DisplaySkillId),1,Npc,targetPosition ?? position,start.CastSerial,0,duration,0,1)));
    }
    public MobileBladeObserverImpact ObserverImpact(MobileBladeObserverStart start,int result,long damage,long before,long after,int ordinal=1,bool fatalSkip=false)=>new(){
        PolicyId=start.PolicyId,PolicyVersion=start.PolicyVersion,PublicationId=start.PublicationId,ObserverCharacterId=start.ObserverCharacterId,
        ObserverGeneration=start.ObserverGeneration,ObserverMovementSession=start.ObserverMovementSession,MapId=start.MapId,CasterUid=start.CasterUid,
        CasterCreationGeneration=start.CasterCreationGeneration,TargetSessionEpoch=start.TargetSessionEpoch,
        Witness=new(){CastSerial=start.CastSerial,CastInstance=start.CastInstance,DefinitionId=start.Definition!.DefinitionId,TargetUid=start.TargetUid,
            TargetCreationGeneration=start.TargetCreationGeneration,Ordinal=ordinal,FollowupSkipReason=fatalSkip?"first-impact-lethal":null,AttackResult=result,Damage=damage,HpBefore=before,HpAfter=after,MaximumHp=1440,
            TargetHealth=MobileBladeRootEnduranceContract.TargetHealth}};
    public void ObserverHurt(MobileBladeObserverImpact impact){var w=impact.Witness!;World(MobileWorldCodec.EncodeUnitHurt(new(Npc,ObserverGuid,w.AttackResult,w.Damage,w.HpAfter,checked((uint)(w.DefinitionId==Basic.DefinitionId?Basic:w.DefinitionId==BladeBasic.DefinitionId?BladeBasic:w.DefinitionId==GloveBasic.DefinitionId?GloveBasic:w.DefinitionId==StaffBasic.DefinitionId?StaffBasic:_state.Definitions.Single(d=>d.DefinitionId==w.DefinitionId)).DisplaySkillId))));}
    public void ObserverStop(MobileBladeObserverStart start,bool canceled=false)
    {var position=Target.Snapshot().Body.Locatable.Position;World(MobileWorldCodec.EncodeSpellStop(new(ObserverGuid,position,new(1,0,0),start.CastInstance,checked((uint)start.Definition!.DisplaySkillId),1,Npc,position,start.CastSerial,0,canceled,0)));}

    public MobileBladeEnemyImpactWitness EnemyWitness(long sequence,long damage,long finalHp,bool remote=false)=>new(){PolicyId=MobileBladeEnemyCombatContract.PolicyId,PolicyVersion=1,PublicationId=Guid.NewGuid().ToString("N"),RecipientCharacterId=42,RecipientGeneration=1,RecipientMovementSession=_state.MovementSession,MapId=8,NpcUid=28732,PrototypeId=1183,ModelId=4058,WorldEpoch=new string('f',32),NpcCreationGeneration=1,TargetCharacterId=remote?43u:42u,TargetCharacterGeneration=1,TargetCreationGeneration=1,CounterSequence=sequence,OwnerExactHealth=!remote,AttackResult=2,Damage=damage,FinalHp=finalHp,MaximumHp=remote?100:105,SkillId=0};
    public void EnemyControl(MobileBladeEnemyImpactWitness w)=>Call("ReceiveBladeEnemyImpact",new Wire(MobileBladeEnemyCombatContract.Impact,WireJson.Encode(w)));
    public void EnemyHurt(MobileBladeEnemyImpactWitness w)=>World(MobileWorldCodec.EncodeUnitHurt(new(ObjGuid.Create(w.TargetCharacterId,11),Npc,w.AttackResult,w.Damage,w.FinalHp,0)));
    public void HeroHealth(ulong hp)=>World(AttributeCodec.Encode(AttributeCodec.CreateMasked(85,Hero,ObjectPropertyType.Hero,new AttributeValue[]{new(3,hp),new(4,105)})));
    public void RemoteHealth(ulong hp)=>World(AttributeCodec.Encode(AttributeCodec.CreateMasked(85,ObserverGuid,ObjectPropertyType.Player,new AttributeValue[]{new(3,hp),new(4,100)})));
    public void PlayerLife(ObjGuid who,bool dead){var writer=new PacketWriter();writer.Guid(who);if(dead)writer.String16("");World(new((ushort)(dead?171:172),writer.ToArray()));}
    public async Task<Wire> ReadWire(){using var timeout=new CancellationTokenSource(3000);return await FrameCodec.ReadAsync(_peer.GetStream(),timeout.Token)??throw new IOException("fixture_closed");}
    public ValueTask DisposeAsync() { Client.Dispose(); _peer.Dispose(); _listener.Stop(); return ValueTask.CompletedTask; }
}

using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.Shared;
using GsFoundation.PlayerZeroAttackSource;
using SourceAttack=GsFoundation.PlayerZeroAttackSource.PlayerZeroAttackSource;

int checks=0;
void Check(bool value,string name){if(!value)throw new InvalidOperationException(name);checks++;Console.WriteLine("PASS WUYING_JOURNAL "+name);}
void Reject(Action action,string name)
{
 bool rejected=false;try{action();}catch(Exception e)when(e is InvalidDataException or InvalidOperationException or NotSupportedException or ArgumentException or JsonException){rejected=true;}
 Check(rejected,name);
}
if(args.Length!=1)throw new ArgumentException("fixture directory required");
const uint itemSeed=12345,creation=6789,uid=28732;
var item=GsFoundation.EquipmentAttackSource.EquipmentAttackSource.RebuildOrdinaryWeapon(MobileTumoEquipmentPolicy.GloveTemplate,itemSeed,creation);
var attrs=BladeRootCombatArithmetic.ProjectTestAttributes(1,0);
var domain=ExplicitZeroAttackDomain.Require(ExplicitZeroAttackDomain.RequiredOwnerByteOffsets.ToArray().ToDictionary(x=>x,_=>0),true);
var projection=SourceAttack.Project(new(5,0,attrs,new(true,1,true,0,70,1,item.PhysicalPacked,item.MagicPacked),item.Series),domain);
var snapshot=new LuohanMagicAttackSnapshot(1,1,23456,23456,2,1,itemSeed,creation,0,70,item.PhysicalPacked,item.MagicPacked,item.Series,1,0,attrs,projection.Physical,projection.Magic);
var health=MobileBladeRootEnduranceContract.TargetHealth;var grant=MobileDachengPassiveContract.Grant;
var cast=new StoredMobileTumoCast{DefinitionId=MobilePlayerRootBatch2Contract.WuyingDefinitionId,SourceSkillId=42,DisplaySkillId=11076,SkillLevel=1,
 MagicAttack=snapshot,WeaponGuid=snapshot.WeaponGuid,WeaponSerial=snapshot.WeaponSerial,TargetUid=uid,TargetCreation=9,
 TargetSessionEpoch=new string('a',32),TargetHealth=health,AcceptedMs=10_000,Status="pending",Reason="",EndedMs=0,
 DachengPassive=grant,Sequence=1,Serial=23,OperationId=new string('b',64),CooldownReadyAtMs=14_000};
void Validate(StoredMobileWuyingThreePlan? p,StoredMobileTumoCast? c=null)=>MobileWuyingThreePolicy.Validate(c??cast,p,uid,health);
BladeRootCombatTrace Trace(int ordinal,int hp,uint seed,uint external)=>WuyingThreeImpactCombatArithmetic.Resolve(ordinal,snapshot,hp,seed,external,health,grant);
List<BladeRootCombatTrace> Chain(uint seed)
{
 var a=new List<BladeRootCombatTrace>();uint ext=12345;int hp=health.MaxHp;
 for(int i=1;i<=3;i++){var t=Trace(i,hp,seed,ext);a.Add(t);seed=t.SeedAfter;ext=t.MagicAttack!.ExternalSeedAfter;hp=t.HpAfter;if(hp==0)break;}
 return a;
}
var chain=Enumerable.Range(0,4096).Select(x=>Chain((uint)x)).First(c=>c.Count==3&&c.All(t=>t.Outcome=="hit"));
StoredMobileBladeRootImpact Hit(BladeRootCombatTrace t,int ordinal,long revision=0)=>new(){ResolvedMs=10_100+(ordinal-1)*10,Frame=(uint)(10+ordinal),
 TargetSessionEpoch=cast.TargetSessionEpoch!,MapId=8,TargetUid=uid,TargetCreation=9,TargetRevision=revision==0?ordinal:revision,
 MaximumHp=health.MaxHp,TargetHealth=health,Trace=t};
StoredMobileWuyingThreePlan Add(StoredMobileWuyingThreePlan p,int ord,long ms,StoredMobileBladeRootImpact h,StoredMobileTumoCast? c=null)=>MobileWuyingThreePolicy.Append(c??cast,p,ord,ms,h,uid,health);
var empty=MobileWuyingThreePolicy.Create();Validate(empty);
Check(empty.Impacts.Count==0&&!MobileWuyingThreePolicy.Complete(empty)&&!MobileWuyingThreePolicy.Complete(null),"accepted_empty_plan_not_complete");
Check(!MobileWuyingThreePolicy.Complete(empty with{Impacts=[null!,null!,null!]})&&
 !MobileWuyingThreePolicy.Complete(empty with{Impacts=null!}),"malformed_journal_never_reports_complete");
Check(Enumerable.Range(1,3).Select(i=>(MobileWuyingThreePolicy.SourceFor(i),MobileWuyingThreePolicy.DelayFor(i))).SequenceEqual(new[]{(42,0),(188,300),(189,600)}),"exact_closed_source_and_elapsed_plan");
Reject(()=>MobileWuyingThreePolicy.SourceFor(0),"source_ordinal0_rejected");Reject(()=>MobileWuyingThreePolicy.DelayFor(4),"delay_ordinal4_rejected");
Reject(()=>Validate(null),"v2_null_plan_rejected");
Reject(()=>Validate(empty with{Version=2}),"unknown_plan_version_rejected");
Reject(()=>Validate(empty with{PolicyId="old-single"}),"wrong_plan_policy_rejected");
Reject(()=>Validate(empty with{Impacts=null!}),"null_impacts_rejected");
Reject(()=>Validate(empty with{Impacts=[null!]}),"null_entry_rejected");
Reject(()=>Validate(empty,cast with{SourceSkillId=188}),"child_cannot_be_player_root");
Reject(()=>Validate(empty,cast with{DisplaySkillId=11075}),"wrong_client_identity_rejected");
Reject(()=>Validate(empty,cast with{MagicAttack=null}),"accepted_snapshot_required");
Reject(()=>Validate(empty,cast with{WeaponGuid=1}),"accepted_weapon_identity_required");
Reject(()=>Validate(empty,cast with{RootImpact=Hit(chain[0],1)}),"old_root_slot_forbidden_in_v2");
Reject(()=>Validate(empty,cast with{FollowupImpact=Hit(chain[0],1)}),"old_followup_slot_forbidden_in_v2");
Reject(()=>Validate(empty,cast with{FirstImpactAcceptedCoreFrame=1}),"old_native_frame_anchor_forbidden");
Reject(()=>Validate(empty,cast with{FollowupSkipReason="lethal"}),"old_followup_skip_forbidden");
Reject(()=>Validate(empty,cast with{TargetSessionEpoch="not-an-epoch"}),"invalid_accepted_epoch_rejected");
Reject(()=>Validate(empty,cast with{TargetCreation=0}),"invalid_accepted_creation_rejected");
Reject(()=>MobileWuyingThreePolicy.Validate(cast,empty,uid+1,health),"wrong_resolved_target_uid_rejected");
Reject(()=>Validate(empty,cast with{TargetHealth=null}),"health_policy_not_inferred_from_high_HP");
Reject(()=>Validate(empty,cast with{Status="pending",EndedMs=10_001}),"pending_cannot_have_terminal_timestamp");
Reject(()=>Validate(empty,cast with{Status="resolved",EndedMs=10_999,Reason="stage-end"}),"empty_cannot_claim_resolved");

var prefixes=new List<StoredMobileWuyingThreePlan>{empty};var plan=empty;
for(int ordinal=1;ordinal<=3;ordinal++)
{
 var before=JsonSerializer.Serialize(plan);var old=plan;
 plan=Add(plan,ordinal,(ordinal-1)*300,Hit(chain[ordinal-1],ordinal));prefixes.Add(plan);
 Check(JsonSerializer.Serialize(old)==before&&old.Impacts.Count==ordinal-1&&!ReferenceEquals(old.Impacts,plan.Impacts),"append"+ordinal+"_does_not_mutate_original_journal");
 Check(plan.Impacts.Count==ordinal&&plan.Impacts[^1].Ordinal==ordinal&&plan.Impacts[^1].SourceSkillId==chain[ordinal-1].SourceSkillId,"ordinal"+ordinal+"_separate_record_with_real_source");
 var json=JsonSerializer.Serialize(plan);var cold=JsonSerializer.Deserialize<StoredMobileWuyingThreePlan>(json)!;Validate(cold);
 Check(JsonSerializer.Serialize(cold)==json&&cold.Impacts[^1].Impact.Trace==chain[ordinal-1],"ordinal"+ordinal+"_serialized_trace_exact_cold_replay");
 Reject(()=>Add(plan,ordinal,(ordinal-1)*300,Hit(chain[ordinal-1],ordinal)),"duplicate_ordinal"+ordinal+"_cannot_append_again");
}
Check(MobileWuyingThreePolicy.Complete(plan)&&plan.Impacts.Sum(x=>x.Impact.Trace.DrawCount)==15&&plan.Impacts.Sum(x=>x.Impact.Trace.MagicAttack!.ExternalDrawCount)==6,"three_distinct_impacts_fifteen_plus_six_draws");
Check(plan.Impacts[2].ElapsedFromFirstMs==600&&plan.Impacts[2].Impact.ResolvedMs-plan.Impacts[0].Impact.ResolvedMs==20&&plan.Impacts[2].Impact.Frame-plan.Impacts[0].Impact.Frame==2,"elapsed_UTC_and_source_frame_are_independent_not_converted");
var resolved=cast with{Status="resolved",EndedMs=10_120,Reason="stage-end"};Validate(plan,resolved);
Check(true,"resolved_three_plan_accepted");Reject(()=>Add(plan,4,900,Hit(chain[2],3)),"fourth_ordinal_forbidden");
Reject(()=>Validate(plan,resolved with{EndedMs=10_119}),"terminal_timestamp_before_last_impact_rejected");
Reject(()=>Validate(prefixes[1],resolved),"nonlethal_prefix1_cannot_claim_resolved");Reject(()=>Validate(prefixes[2],resolved),"nonlethal_prefix2_cannot_claim_resolved");

foreach(var (at,count) in new[]{(10_000L,0),(10_100L,1),(10_299L,1),(10_300L,1),(10_301L,2),(10_599L,2),(10_600L,2)})
{
 var p=prefixes[count];string old=JsonSerializer.Serialize(p);var cancelled=cast with{Status="cancelled",EndedMs=at,Reason="cancelled"};Validate(p,cancelled);
 Check(JsonSerializer.Serialize(p)==old&&cancelled.CooldownReadyAtMs==14_000,"cancel"+at+"_preserves_prefix_cost_and_cooldown");
 Reject(()=>Add(p,count+1,1000,Hit(chain[count],count+1),cancelled),"cancel"+at+"_late_timer_cannot_append");
 var cold=JsonSerializer.Deserialize<StoredMobileWuyingThreePlan>(old)!;Validate(cold,cancelled);
 Reject(()=>Add(cold,count+1,1000,Hit(chain[count],count+1),cancelled),"cancel"+at+"_cold_deserialization_does_not_resume");
}
for(int count=0;count<3;count++)
{
 // The public Store owns StageEnd. This fixture supplies its explicit terminal
 // result; the helper neither turns a cold receipt into a timer nor mutates it.
 var cancelled=cast with{Status="cancelled",EndedMs=20_000,Reason="cold-reopen"};Validate(prefixes[count],cancelled);
 Reject(()=>Add(prefixes[count],count+1,20_000,Hit(chain[count],count+1),cancelled),"cold_prefix"+count+"_cannot_append_after_Store_termination");
}
var first=prefixes[1];var h2=Hit(chain[1],2);
Reject(()=>Add(empty,2,300,h2),"ordinal2_requires_prefix1");Reject(()=>Add(first,3,600,Hit(chain[2],3)),"ordinal3_cannot_skip_second");
Reject(()=>Add(empty,1,1,Hit(chain[0],1)),"first_elapsed_must_be_zero");Reject(()=>Add(empty,1,-1,Hit(chain[0],1)),"negative_elapsed_rejected");
Reject(()=>Add(first,2,299,h2),"second_299_is_early");Reject(()=>Add(prefixes[2],3,599,Hit(chain[2],3)),"third_599_is_early");
var lateSecond=Add(first,2,999,h2);Reject(()=>Add(lateSecond,3,600,Hit(chain[2],3)),"elapsed_nondecreasing_after_late_second");
Check(Add(lateSecond,3,999,Hit(chain[2],3)).Impacts.Count==3,"late_tick_can_commit_one_next_ordinal_per_call");
foreach(var (bad,name) in new[]{(h2 with{TargetCreation=10},"respawn"),(h2 with{TargetUid=uid+1},"UID"),(h2 with{TargetSessionEpoch=new string('c',32)},"epoch"),(h2 with{MapId=25},"map"),
 (h2 with{MaximumHp=checked(health.MaxHp+1)},"maximumHP"),(h2 with{TargetHealth=null},"healthPolicy"),(h2 with{TargetRevision=1},"revision_after_positive"),
 (h2 with{ResolvedMs=10_099},"UTC_backwards"),(h2 with{Frame=1},"frame_backwards"),(h2 with{AcceptedCoreFrame=300},"invented_nativeframe"),
 (h2 with{Trace=chain[1] with{Damage=chain[1].Damage+1}},"tampered_damage"),(h2 with{Trace=chain[0]},"root_trace_as_child"),
 (h2 with{Trace=chain[1] with{HpBefore=0}},"dead_HP"),(h2 with{Trace=chain[1] with{SeedAfter=chain[1].SeedAfter+1}},"tampered_rng")})
 Reject(()=>Add(first,2,300,bad),"append_rejects_"+name);
var regenerated=Trace(2,health.MaxHp,chain[0].SeedAfter,chain[0].MagicAttack!.ExternalSeedAfter);
var regenPlan=Add(first,2,300,Hit(regenerated,2,7));
Check(regenPlan.Impacts[1].Impact.Trace.HpBefore>first.Impacts[0].Impact.Trace.HpAfter,"legitimate_health_regeneration_between_ordinals_is_allowed");
var damaged=Trace(2,20,chain[0].SeedAfter,chain[0].MagicAttack!.ExternalSeedAfter);
Check(Add(first,2,300,Hit(damaged,2,8)).Impacts[1].Impact.Trace.HpBefore==20,"other_damage_between_ordinals_uses_current_HP_not_cached");
var lethal1=Trace(1,1,chain[0].SeedBefore,12345);var firstDead=Add(empty,1,0,Hit(lethal1,1));
Check(MobileWuyingThreePolicy.Complete(firstDead)&&firstDead.Impacts.Count==1,"first_lethal_complete_without_fake_remaining_entries");Validate(firstDead,resolved);
Reject(()=>Add(firstDead,2,300,h2),"first_lethal_cannot_hit_respawn");
var lethal2=Trace(2,1,chain[1].SeedBefore,chain[1].MagicAttack!.ExternalSeedBefore);var secondDead=Add(first,2,300,Hit(lethal2,2));
Check(MobileWuyingThreePolicy.Complete(secondDead)&&secondDead.Impacts.Count==2,"second_lethal_complete_without_fake_third_entry");Validate(secondDead,resolved);
Reject(()=>Add(secondDead,3,600,Hit(chain[2],3)),"second_lethal_cannot_hit_respawn");
var miss=Enumerable.Range(0,4096).Select(x=>Trace(1,health.MaxHp,(uint)x,12345)).First(t=>t.Outcome=="miss");
var missPlan=Add(empty,1,0,Hit(miss,1));var afterMiss=Trace(2,health.MaxHp,miss.SeedAfter,miss.MagicAttack!.ExternalSeedAfter);
Check(Add(missPlan,2,300,Hit(afterMiss,2,1)).Impacts.Count==2,"miss_consumes_ordinal_and_allows_same_revision_next_impact");
var altered=plan with{Impacts=[plan.Impacts[1],plan.Impacts[0],plan.Impacts[2]]};Reject(()=>Validate(altered),"saved_ordinal_reordering_rejected");
Reject(()=>Validate(plan with{Impacts=[..plan.Impacts,plan.Impacts[2]]}),"saved_four_entries_rejected");
Reject(()=>Validate(first with{Impacts=[first.Impacts[0] with{SourceSkillId=188}]}),"saved_source_identity_rejected");
var node=JsonNode.Parse(JsonSerializer.Serialize(first))!.AsObject();node.Remove("PolicyId");Reject(()=>JsonSerializer.Deserialize<StoredMobileWuyingThreePlan>(node.ToJsonString()),"required_policy_missing_rejected_by_JSON");
node=JsonNode.Parse(JsonSerializer.Serialize(first))!.AsObject();node["Impacts"]![0]!.AsObject().Remove("ElapsedFromFirstMs");Reject(()=>JsonSerializer.Deserialize<StoredMobileWuyingThreePlan>(node.ToJsonString()),"required_elapsed_missing_rejected_by_JSON");

// Real frozen production v1 fixtures, no new journal and no rewritten history.
foreach(string name in new[]{"v1-resolved-owner.json","v1-cancelled-owner.json"})
{
 var owner=JsonSerializer.Deserialize<StoredMobileTumoCasts>(File.ReadAllBytes(Path.Combine(args[0],name)),BusinessStore.Json)!;
 string before=JsonSerializer.Serialize(owner,BusinessStore.Json);MobilePlayerRootExtensionPolicy.Validate(owner);
 foreach(var old in owner.Casts)
 {
  var oldHealth=old.TargetHealth??MobileBladeRootEnduranceContract.StandardHealth;uint oldUid=old.TargetUid??MobileBladeRootCombatContract.TargetUid;
  MobileWuyingThreePolicy.Validate(old,null,oldUid,oldHealth);
  Reject(()=>MobileWuyingThreePolicy.Validate(old,empty,oldUid,oldHealth),"real_"+name+"_seq"+old.Sequence+"_nonv2_cannot_receive_journal");
  if(old.SourceSkillId!=42)continue;
  var def=MobileTumoDemoPolicy.DefinitionFor(old);
  Check(def.DefinitionId==MobilePlayerRootExtensionContract.WuyingDefinitionId&&MobileBladeRootCombatContract.ExpectedImpactCount(def)==1&&old.FollowupImpact is null,"real_v1_seq"+old.Sequence+"_old_definition_remains_single");
  if(old.RootImpact is{} hit)
  {
   var t=hit.Trace;
   if(MobileBladeRootEnduranceContract.IsKnownHealthPolicy(oldHealth))
   {
    var again=WuyingRootCombatArithmetic.Resolve(old.MagicAttack!,t.HpBefore,t.SeedBefore,t.MagicAttack!.ExternalSeedBefore,oldHealth,old.DachengPassive);
    Check(t==again,"real_v1_seq"+old.Sequence+"_old_single_X30_trace_replays_unchanged");
   }
   else
   {
    Reject(()=>WuyingRootCombatArithmetic.Resolve(old.MagicAttack!,t.HpBefore,t.SeedBefore,t.MagicAttack!.ExternalSeedBefore,oldHealth,old.DachengPassive),
      "real_v1_seq"+old.Sequence+"_historical_health_not_replayed_under_current_policy");
   }
  }
 }
 Check(before==JsonSerializer.Serialize(owner,BusinessStore.Json),"real_"+name+"_cold_validation_preserves_exact_typed_receipts");
}
Console.WriteLine("WUYING_THREE_JOURNAL_PASS "+checks);

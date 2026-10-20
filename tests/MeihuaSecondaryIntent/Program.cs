using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost.ActiveSkills;
if(args.Length!=2)throw new ArgumentException("read-only Meihua resource directory and native skills.txt");
int checks=0;void Check(bool ok,string label){if(!ok)throw new Exception(label);checks++;Console.WriteLine("PASS MEIHUA_SECONDARY_INTENT "+label);}
void Reject(Action action,string code){try{action();throw new Exception("not_rejected_"+code);}catch(Exception e)when(e is InvalidDataException or InvalidOperationException&&e.Message==code){Check(true,"reject_"+code);}}
var a=new MeihuaSecondaryAcceptance(1,MeihuaSecondaryIntentPolicy.PolicyId,MeihuaSecondaryIntentPolicy.PolicyHash,
 MeihuaSecondaryIntentPolicy.CandidateDefinitionId,new('A',64),5,2,19,new('B',64),new('c',64),27,new('D',32),28732,new('e',32),2147483659,
 "NEW-bounded-world",new('f',64),new('9',64),103,10000);
var p=new MeihuaSecondaryPrimary(MeihuaSecondaryIntentPolicy.AcceptanceDigest(a),1,2374,11063,new('8',64),MeihuaSecondaryOutcome.Hit,144,94,50,108,3,10133);
var live=new MeihuaSecondaryWholeCommitFence(a.Character,a.CharacterGeneration,a.CastSequence,a.OperationId,a.CastSerial,a.MovementSession,a.TargetUid,a.TargetEpoch,a.TargetCreation,p.PlayerRevisionBefore,p.TargetRevisionBefore,MeihuaSecondaryCommitPhase.CommittingFirstPrimary,true,true,true);
var before=JsonSerializer.Serialize(new{a,p,live});MeihuaSecondaryIntentPolicy.ValidateSource(args[0],args[1]);Check(true,"three_pinned_original_source_hashes");
Check(MeihuaSecondaryIntentPolicy.SourceNextWaitRaw==3&&MeihuaSecondaryIntentPolicy.NextImmediateVector=="imme_agggas_point,0,0,0,0,0,0,0,0,0,1,0,0,0,100,100","exact2377_Z1_nextwait3_not_ms");
var created=MeihuaSecondaryIntentPolicy.Propose(a,p,live);var intent=created.Intent;
Check(!created.IsExecutable&&created.RequiresNewResourcePolicy&&created.RequiresSameWholeTransition&&created.RequestsNewOwnerEvent&&!created.IsReplay,"pure_non_executable_future_owner_same_whole_commit_proposal");
Check(intent.RequestedGain==1&&intent.RootSourceSkillId==2374&&intent.NextSourceSkillId==2377,"independent_source_edge_and_gain_request");
Check(intent.Accepted.MovementSession==new string('D',32)&&intent.Accepted.TargetCreation>int.MaxValue,"exact_uppercase_session_and_int64_creation_preserved");
Check(JsonSerializer.Serialize(new{a,p,live})==before,"immutable_inputs_not_mutated");
MeihuaSecondaryIntentPolicy.ValidateIntent(intent);Check(true,"strict_intent_roundtrip_shape");
var round=JsonSerializer.Deserialize<MeihuaSecondaryIntent>(JsonSerializer.Serialize(intent))!;Check(round==intent,"JSON_roundtrip_full_nested_identity");
foreach(var field in JsonSerializer.SerializeToNode(intent)!.AsObject().Select(x=>x.Key).ToArray())
{
 var node=JsonSerializer.SerializeToNode(intent)!.AsObject();node.Remove(field);try{_ = JsonSerializer.Deserialize<MeihuaSecondaryIntent>(node.ToJsonString());throw new Exception("missing_"+field);}catch(JsonException){Check(true,"JSON_required_"+field);}
}
foreach(var field in JsonSerializer.SerializeToNode(a)!.AsObject().Select(x=>x.Key).ToArray())
{
 var node=JsonSerializer.SerializeToNode(a)!.AsObject();node.Remove(field);try{_ = JsonSerializer.Deserialize<MeihuaSecondaryAcceptance>(node.ToJsonString());throw new Exception("missing_"+field);}catch(JsonException){Check(true,"JSON_acceptance_required_"+field);}
}
foreach(var field in JsonSerializer.SerializeToNode(p)!.AsObject().Select(x=>x.Key).ToArray())
{
 var node=JsonSerializer.SerializeToNode(p)!.AsObject();node.Remove(field);try{_ = JsonSerializer.Deserialize<MeihuaSecondaryPrimary>(node.ToJsonString());throw new Exception("missing_"+field);}catch(JsonException){Check(true,"JSON_primary_required_"+field);}
}
Reject(()=>MeihuaSecondaryIntentPolicy.Propose(a with{DefinitionId=MeihuaSecondaryIntentPolicy.LegacyPrimaryDefinitionId},p,live),"meihua_secondary_legacy_definition_forbidden");
foreach(var bad in new[]{a with{Version=0},a with{PolicyId="old-policy"},a with{PolicyHash=new('0',64)},a with{DefinitionId="gs2458"},a with{ConfigurationDigest=""},a with{Character=0},a with{CharacterGeneration=0},a with{CastSequence=0},a with{OperationId="0"},a with{RequestHash="0"},a with{CastSerial=0},a with{MovementSession=""},a with{TargetUid=0},a with{TargetEpoch=""},a with{TargetCreation=0},a with{WorldPolicy=""},a with{WorldHash=""},a with{FullAcceptedSnapshotDigest=""},a with{AcceptedPlayerRevisionBefore=0},a with{AcceptedPlayerRevisionBefore=long.MaxValue},a with{AcceptedMs=-1}})
 Reject(()=>MeihuaSecondaryIntentPolicy.Propose(bad,p,live),"meihua_secondary_acceptance_shape");
foreach(var bad in new[]{p with{AcceptanceDigest=new('0',64)},p with{RootOrdinal=2},p with{SourceSkillId=2377},p with{DisplaySkillId=11076},p with{FullValidatedImpactDigest=""},p with{Outcome=(MeihuaSecondaryOutcome)99},p with{HpBefore=0},p with{Damage=-1},p with{Damage=145},p with{HpAfter=51},p with{Outcome=MeihuaSecondaryOutcome.Miss},p with{PlayerRevisionBefore=103},p with{PlayerRevisionBefore=long.MaxValue},p with{ResolvedMs=9999},p with{TargetRevisionBefore=-1},p with{TargetRevisionBefore=long.MaxValue}})
 Reject(()=>MeihuaSecondaryIntentPolicy.Propose(a,bad,live),"meihua_secondary_primary_shape");
foreach(var phase in new[]{MeihuaSecondaryCommitPhase.BeforePrimary,MeihuaSecondaryCommitPhase.Cancelled,MeihuaSecondaryCommitPhase.ScopeRetired,MeihuaSecondaryCommitPhase.ColdPending})
 Reject(()=>MeihuaSecondaryIntentPolicy.Propose(a,p,live with{Phase=phase}),"meihua_secondary_no_current_primary_transition");
foreach(var bad in new[]{live with{CasterAlive=false},live with{TargetAliveBeforePrimary=false},live with{TargetIsNpc=false}})
 Reject(()=>MeihuaSecondaryIntentPolicy.Propose(a,p,bad),"meihua_secondary_parent_not_live_before_commit");
foreach(var bad in new[]{live with{Character=6},live with{CharacterGeneration=3},live with{MovementSession=live.MovementSession.ToLowerInvariant()},live with{TargetUid=28733},live with{TargetEpoch=new('F',32)},live with{TargetCreation=live.TargetCreation+1},live with{PlayerRevisionBefore=109},live with{TargetRevisionBefore=4},live with{CastSequence=20},live with{OperationId=new('0',64)},live with{CastSerial=28}})
 Reject(()=>MeihuaSecondaryIntentPolicy.Propose(a,p,bad),"meihua_secondary_whole_commit_fence");
var lethal=MeihuaSecondaryIntentPolicy.Propose(a,p with{Damage=144,HpAfter=0},live);Check(lethal.Intent.Primary.HpAfter==0,"source_parent_lethal_after_commit_allowed_not_new_life");
var miss=MeihuaSecondaryIntentPolicy.Propose(a,p with{Outcome=MeihuaSecondaryOutcome.Miss,Damage=0,HpAfter=144},live);Check(miss.Intent.RequestedGain==1,"explicit_NEW_legal_miss_requests_one_not_original_trigger_claim");
var zero=MeihuaSecondaryIntentPolicy.Propose(a,p with{Damage=0,HpAfter=144},live);Check(zero.Intent.RequestedGain==1,"explicit_NEW_zero_damage_hit_no_added_random_draw");
foreach(var badLive in new[]{live with{Phase=MeihuaSecondaryCommitPhase.Cancelled},live with{Phase=MeihuaSecondaryCommitPhase.ColdPending,CasterAlive=false},live with{MovementSession=new('0',32),TargetCreation=live.TargetCreation+1,PlayerRevisionBefore=999}})
{
 var replay=MeihuaSecondaryIntentPolicy.Propose(a,p,badLive,intent);Check(replay.IsReplay&&!replay.RequestsNewOwnerEvent&&!replay.IsExecutable&&replay.Intent==intent,"exact_past_replay_no_grant_before_current_fences");
}
Reject(()=>MeihuaSecondaryIntentPolicy.Propose(a,p with{ResolvedMs=p.ResolvedMs+1},live,intent),"meihua_secondary_replay_conflict");
foreach(var bad in new[]{intent with{Version=2},intent with{PolicyId="old"},intent with{PolicyHash=new('0',64)},intent with{RootSourceSkillId=35},intent with{NextSourceSkillId=2481},intent with{RootSourceSha256=new('0',64)},intent with{NextSourceSha256=new('0',64)},intent with{RequestedGain=2},intent with{IntentDigest=new('0',64)}})
 Reject(()=>MeihuaSecondaryIntentPolicy.ValidateIntent(bad),"meihua_secondary_intent_shape");
Check(typeof(MeihuaSecondaryIntent).GetProperties().All(x=>!new[]{"Current","Capacity","ResourceRevision","OwnerPolicyId","DueMilliseconds"}.Contains(x.Name)),"no_second_owner_balance_or_fake_wait_scheduler");
#if FROZEN_QI_OWNER_BOUNDARY
// Link the exact frozen reducer read-only for a negative compatibility proof.
// The candidate never adds an enum value or calls it for a positive resource.
var activation=new AggregatedQiActivation(a.Character,a.CharacterGeneration,a.CastSequence,a.OperationId,AggregatedQiReducer.YangyanDefinition);
var qi=AggregatedQiReducer.Activate(null,activation);
Reject(()=>AggregatedQiReducer.Activate(null,activation with{ParentDefinitionId=a.DefinitionId}),"aggregated_qi_activation_shape");
var witness=new AggregatedQiWitness(new('6',64),a.DefinitionId,a.CastSequence+1,1,a.Character,a.CharacterGeneration,a.MovementSession,a.TargetUid,a.TargetCreation,a.TargetEpoch,AggregatedQiParentPhase.CommittedPrimary,AggregatedQiPrimaryOutcome.Hit,intent.IntentDigest,p.PlayerRevisionBefore,p.ResolvedMs);
Reject(()=>AggregatedQiReducer.Stage(qi,activation,AggregatedQiReason.YangyanPrimaryCommittedGain,witness,qi.Revision),"aggregated_qi_parent_phase");
Check(qi.Current==1&&qi.Revision==0&&qi.Receipts.Length==0,"frozen_qi_owner_not_changed_or_expanded");
#endif
Console.WriteLine("MEIHUA_SECONDARY_INTENT_PASS "+checks);

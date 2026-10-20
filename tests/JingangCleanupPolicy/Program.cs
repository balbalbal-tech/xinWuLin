using Jianxia2.BusinessHost.ActiveSkills;
using System.Text.Json;
int checks=0;
void Check(bool v,string label){if(!v)throw new Exception(label);checks++;Console.WriteLine("PASS JINGANG_CLEANUP "+label);}
var a=new JingangAcceptedFence(JingangCleanupPolicy.CandidateDefinitionId,42,2,7,new string('B',64),123,new string('A',32),9,28732,new string('C',32),5000000001,new string('a',64),10,20,10000);
var l=new JingangCleanupLiveFence(42,2,new string('A',32),9,28732,new string('C',32),5000000001,new string('a',64),10,20,true,true,true,true,true,false,true);
var c=new JingangCostAdapterFact("AggregatedQi",2,"NEW-test-owner-not-production",new string('b',64),7,new string('B',64),new string('c',64),true);
JingangCleanupDecision Decide(long ms=866,int ordinal=0)=>JingangCleanupPolicy.Decide(a,l,c,ms,ordinal);
var before=JsonSerializer.Serialize(new{a,l,c});
foreach(long ms in new[]{0L,1,265,266,267,600,865}) Check(Decide(ms).Kind==JingangCleanupKind.Wait,"not_due_at_"+ms);
foreach(long ms in new[]{866L,867,1000,5000,long.MaxValue}){
 var d=Decide(ms);Check(d.Kind==JingangCleanupKind.DueCleanup&&d.Ordinal==1&&d.SourceSkill==2376&&d.SourcePhase==3&&d.DueMilliseconds==866&&!d.GrantsExecutionAuthority,"one_cleanup3_primary_due_at_"+ms);
}
Check(Decide(866,1).Kind==JingangCleanupKind.AlreadyCommitted,"duplicate_ordinal1_never_reissued");
Check(Decide(10000,1).Kind==JingangCleanupKind.AlreadyCommitted,"late_duplicate_no_repeat");
void Stop(JingangAcceptedFence? aa,JingangCleanupLiveFence? ll,JingangCostAdapterFact? cc,string reason,long ms=866,int ordinal=0){var d=JingangCleanupPolicy.Decide(aa,ll,cc,ms,ordinal);Check(d.Kind==JingangCleanupKind.Stop&&d.Reason==reason&&!d.GrantsExecutionAuthority,"stop_"+reason);}
Stop(null,l,c,"missing_owner_fence");Stop(a,null,c,"missing_owner_fence");
foreach(var aa in new[]{a with{DefinitionId="gs2374-mobile11063-l1-root-primary-v1"},a with{Character=0},a with{Generation=0},a with{Serial=0},a with{RuntimeClockToken=0},a with{TargetCreation=0},a with{TargetEpoch=""},a with{HealthPolicyHash="bad"},a with{PlayerRevision=0},a with{TargetRevision=0},a with{Operation=""},a with{CastSequence=0},a with{AcceptedMilliseconds=-1}})Stop(aa,l,c,"invalid_accepted_fence");
Stop(a,l,c,"negative_monotonic_elapsed",-1);Stop(a,l,c,"invalid_committed_ordinal",866,-1);Stop(a,l,c,"invalid_committed_ordinal",866,2);
foreach(var ll in new[]{l with{Character=43},l with{Generation=3},l with{MovementSession=new string('a',32)},l with{RuntimeClockToken=10},l with{Target=28733},l with{TargetEpoch=new string('D',32)},l with{TargetEpoch=new string('c',32)},l with{TargetCreation=5000000002},l with{HealthPolicyHash=new string('d',64)}})Stop(a,ll,c,"identity_scope_or_target_generation_changed");
Stop(a,l with{PlayerRevision=19},c,"owner_revision_regressed");Stop(a,l with{TargetRevision=9},c,"owner_revision_regressed");
foreach(long ms in new[]{0L,265,266,300,600,865,866,1000})Stop(a,l with{Cancelled=true},c,"cancelled_before_primary",ms);
Stop(a,l with{RuntimeClockPresent=false},c,"cold_pending_never_resumed");
Stop(a,l with{ScopeCurrent=false},c,"scope_retired");Stop(a,l with{CasterAlive=false},c,"caster_dead");Stop(a,l with{TargetAlive=false},c,"target_dead_before_primary");Stop(a,l with{TargetIsNpc=false},c,"source_monster_only");
foreach(var cc in new JingangCostAdapterFact?[]{null,c with{ResourceKind="ShaolinGas"},c with{AcceptedAmount=0},c with{AcceptedAmount=1},c with{PolicyId=""},c with{PolicyHash="bad"},c with{AcceptedReceiptDigest="bad"},c with{CastSequence=8},c with{Operation="other"},c with{ValidatedInWholeStoreByCaller=false}})Stop(a,l,cc,"source_cost2_owner_fact_missing_or_mismatched");
Check(JingangCleanupPolicy.Decide(a,l with{CastStageCommitted=false},c,1000,0).Kind==JingangCleanupKind.Wait,"elapsed_does_not_skip_uncommitted_authoritative_cast_stage");
Check(JingangCleanupPolicy.Decide(a,l with{PlayerRevision=30,TargetRevision=50},c,866,0).Kind==JingangCleanupKind.DueCleanup,"legal_intervening_regen_or_revision_allowed_same_epoch");
foreach(var ll in new[]{l with{Cancelled=true},l with{RuntimeClockPresent=false},l with{ScopeCurrent=false},l with{CasterAlive=false},l with{TargetAlive=false}})Check(JingangCleanupPolicy.Decide(a,ll,null,5000,1).Kind==JingangCleanupKind.AlreadyCommitted,"past_receipt_no_new_commit_after_later_retirement");
Check(before==JsonSerializer.Serialize(new{a,l,c}),"immutable_inputs_no_HP_cost_clock_or_save_mutation");
Check(JsonSerializer.Deserialize<JingangAcceptedFence>(JsonSerializer.Serialize(a))==a,"fixture_fence_long_creation_and_case_exact_roundtrip_not_save_contract");
Check(JingangCleanupPolicy.PolicyHash.Length==64&&JingangCleanupPolicy.CanonicalRules.Contains("not-Cast2-at266")&&JingangCleanupPolicy.CanonicalRules.Contains("candidate-only"),"candidate_policy_hash_binds_source_phase_and_non_authority_boundary");
#if FROZEN_QI_BOUNDARY
void RejectOwner(Action f,string reason){try{f();throw new Exception("expected_owner_rejection");}catch(InvalidOperationException e)when(e.Message==reason){Check(true,"frozen_owner_reject_"+reason);}}
var activation=new AggregatedQiActivation(42,2,7,new string('A',64),AggregatedQiReducer.YangyanDefinition);
var owner=AggregatedQiReducer.Activate(null,activation);
RejectOwner(()=>AggregatedQiReducer.Activate(null,activation with{ParentDefinitionId=a.DefinitionId}),"aggregated_qi_activation_shape");
var costWitness=new AggregatedQiWitness(new string('B',64),a.DefinitionId,8,0,42,2,new string('C',32),28732,5000000001,new string('D',32),AggregatedQiParentPhase.AcceptedProposal,AggregatedQiPrimaryOutcome.NotApplicable,new string('E',64),20,10000);
RejectOwner(()=>AggregatedQiReducer.Stage(owner,activation,AggregatedQiReason.LieyangAcceptedCost,costWitness,0),"aggregated_qi_parent_phase");
RejectOwner(()=>AggregatedQiReducer.Stage(owner,activation,(AggregatedQiReason)3,costWitness,0),"aggregated_qi_parent_phase");
Check(owner.Current==1&&owner.Revision==0&&owner.Receipts.Length==0,"actual_frozen_owner_balance_receipts_permissions_unchanged");
#endif
Console.WriteLine("JINGANG_CLEANUP_POLICY_PASS "+checks);

using System.Text.Json;
using System.Text.Json.Nodes;
using System.Collections.Immutable;
using Jianxia2.BusinessHost.ActiveSkills;
using C=Jianxia2.Shared.MobileAggregatedQiExtensionContract;
int checks=0;void Check(bool v,string n){if(!v)throw new Exception(n);checks++;Console.WriteLine("PASS QI_EXTENSION "+n);}
void Reject(Action f,string code){try{f();throw new Exception("not_rejected_"+code);}catch(Exception e)when(e is InvalidOperationException or InvalidDataException&&e.Message==code){Check(true,"reject_"+code);}}
string Hex(long n)=>n.ToString("x64");
AggregatedQiExtensionUpgrade Upgrade(AggregatedQiOwner? old,long seq=10,string? d=null)=>new(42,2,seq,Hex(seq),d??C.MeihuaDefinitionId,AggregatedQiExtensionReducer.Anchor(old));
AggregatedQiWitness Witness(long seq,string d,bool cost=false,long rev=100)=>new(Hex(seq),d,seq,cost?0:1,42,2,new('A',32),28732,5000000001,new('b',32),cost?AggregatedQiParentPhase.AcceptedProposal:AggregatedQiParentPhase.CommittedPrimary,cost?AggregatedQiPrimaryOutcome.NotApplicable:AggregatedQiPrimaryOutcome.Hit,new('C',64),rev,seq*1000);
var fresh=AggregatedQiExtensionReducer.Activate(null,null,Upgrade(null));
Check(fresh.Current==1&&fresh.Revision==0&&fresh.OpeningCurrent==1&&fresh.OpeningRevision==0&&fresh.Receipts.Length==0,"fresh_initial_once_no_event");
var before=JsonSerializer.Serialize(fresh);
Reject(()=>AggregatedQiExtensionReducer.Stage(fresh,null,AggregatedQiExtensionReason.JingangAcceptedCost,Witness(11,C.JingangDefinitionId,true),0),"aggregated_qi_insufficient");
Check(before==JsonSerializer.Serialize(fresh),"insufficient_pure_proposal_no_marker_or_owner_mutation");
var gain=AggregatedQiExtensionReducer.Stage(fresh,null,AggregatedQiExtensionReason.MeihuaPrimaryCommittedGain,Witness(10,C.MeihuaDefinitionId),0);
Check(gain.After.Current==2&&gain.After.Revision==1&&gain.Receipt.RequestedDelta==1&&gain.Receipt.ExtensionSequence==1&&!gain.GrantsExecutionAuthority,"new_Meihua_committed_gain_one_not_old_primary");
var cost=AggregatedQiExtensionReducer.Stage(gain.After,null,AggregatedQiExtensionReason.JingangAcceptedCost,Witness(11,C.JingangDefinitionId,true,101),1);
Check(cost.After.Current==0&&cost.After.Revision==2&&cost.Receipt.RequestedDelta==-2&&cost.Receipt.AppliedDelta==-2,"Jingang_exact_accepted_cost_two");
var repeat=AggregatedQiExtensionReducer.Stage(cost.After,null,AggregatedQiExtensionReason.JingangAcceptedCost,Witness(11,C.JingangDefinitionId,true,101),0);
Check(repeat.IsReplay&&repeat.After==cost.After&&repeat.Receipt==cost.Receipt,"exact_replay_before_stale_revision_no_second_debit");
Reject(()=>AggregatedQiExtensionReducer.Stage(cost.After,null,AggregatedQiExtensionReason.JingangAcceptedCost,Witness(11,C.JingangDefinitionId,true,101) with{TargetCreation=5000000002},2),"aggregated_qi_extension_replay_conflict");
Reject(()=>AggregatedQiExtensionReducer.Stage(cost.After,null,AggregatedQiExtensionReason.YangyanPrimaryCommittedGain,Witness(12,C.YangyanDefinitionId,false,102),1),"aggregated_qi_extension_stale_revision");
var full=cost.After;
foreach(var seq in new[]{12L,13,14,15})full=AggregatedQiExtensionReducer.Stage(full,null,AggregatedQiExtensionReason.YangyanPrimaryCommittedGain,Witness(seq,C.YangyanDefinitionId,false,seq+100),full.Revision).After;
Check(full.Current==3&&full.Revision==6&&full.Receipts[^1].AppliedDelta==0&&full.Receipts[^1].RequestedDelta==1,"cap_zero_gain_still_one_journal_revision");
var miss=AggregatedQiExtensionReducer.Stage(full,null,AggregatedQiExtensionReason.MeihuaPrimaryCommittedGain,Witness(16,C.MeihuaDefinitionId,false,116) with{Outcome=AggregatedQiPrimaryOutcome.Miss},full.Revision);
Check(miss.After.Current==3&&miss.Receipt.Parent.Outcome==AggregatedQiPrimaryOutcome.Miss,"NEW_committed_miss_gain_is_explicit_and_capped");
var oldActivation=new AggregatedQiActivation(42,2,1,Hex(1),AggregatedQiReducer.YangyanDefinition);
var old=AggregatedQiReducer.Activate(null,oldActivation);
old=AggregatedQiReducer.Stage(old,oldActivation,AggregatedQiReason.YangyanPrimaryCommittedGain,Witness(1,AggregatedQiReducer.YangyanDefinition,false,1),0).After;
old=AggregatedQiReducer.Stage(old,oldActivation,AggregatedQiReason.LieyangAcceptedCost,Witness(2,AggregatedQiReducer.LieyangDefinition,true,2),1).After;
string oldBytes=JsonSerializer.Serialize(old);
var upgraded=AggregatedQiExtensionReducer.Activate(null,old,Upgrade(old));
Check(upgraded.OpeningCurrent==1&&upgraded.OpeningRevision==2&&upgraded.Revision==2&&upgraded.Receipts.Length==0,"legacy_opening_balance_revision_not_reinitialized");
var inherited=AggregatedQiExtensionReducer.Stage(upgraded,old,AggregatedQiExtensionReason.MeihuaPrimaryCommittedGain,Witness(10,C.MeihuaDefinitionId),2);
Check(inherited.After.Revision==3&&inherited.Receipt.ResourceSequence==3&&inherited.Receipt.ExtensionSequence==1&&inherited.After.Current==2,"independent_suffix_continues_global_revision");
Check(JsonSerializer.Serialize(old)==oldBytes,"legacy_owner_activation_prefix_bytes_unchanged");
Check(AggregatedQiExtensionReducer.Activate(inherited.After,old,inherited.After.Upgrade)==inherited.After,"repeat_activation_no_refill");
Reject(()=>AggregatedQiExtensionReducer.Activate(null,null,Upgrade(old)),"aggregated_qi_extension_legacy_anchor");
Reject(()=>AggregatedQiExtensionReducer.Activate(null,old,Upgrade(null)),"aggregated_qi_extension_legacy_anchor");
foreach(var anchor in new[]{upgraded.Upgrade.Legacy! with{Current=2},upgraded.Upgrade.Legacy! with{Revision=1},upgraded.Upgrade.Legacy! with{ReceiptCount=1},upgraded.Upgrade.Legacy! with{CanonicalSha256=new('0',64)},upgraded.Upgrade.Legacy! with{Activation=oldActivation with{CharacterGeneration=3}}})
 Reject(()=>AggregatedQiExtensionReducer.Activate(null,old,Upgrade(old) with{Legacy=anchor}),"aggregated_qi_extension_legacy_anchor");
Reject(()=>AggregatedQiExtensionReducer.Activate(null,old,Upgrade(old,2)),"aggregated_qi_extension_legacy_order");
Reject(()=>AggregatedQiExtensionReducer.Activate(null,old,Upgrade(old) with{Operation=Hex(1)}),"aggregated_qi_extension_legacy_order");
var oldChanged=AggregatedQiReducer.Stage(old,oldActivation,AggregatedQiReason.YangyanPrimaryCommittedGain,Witness(3,AggregatedQiReducer.YangyanDefinition,false,3),2).After;
Reject(()=>AggregatedQiExtensionReducer.Validate(inherited.After,oldChanged),"aggregated_qi_extension_upgrade_shape");
foreach(var legacyId in new[]{AggregatedQiReducer.YangyanDefinition,AggregatedQiReducer.LieyangDefinition,Jianxia2.Shared.MobileMeihuaRootContract.DefinitionId})
 Reject(()=>AggregatedQiExtensionReducer.Activate(null,null,Upgrade(null,d:legacyId)),"aggregated_qi_extension_upgrade_identity");
foreach(var pair in new[]{(AggregatedQiExtensionReason.MeihuaPrimaryCommittedGain,Jianxia2.Shared.MobileMeihuaRootContract.DefinitionId,false),(AggregatedQiExtensionReason.YangyanPrimaryCommittedGain,AggregatedQiReducer.YangyanDefinition,false),(AggregatedQiExtensionReason.LieyangAcceptedCost,AggregatedQiReducer.LieyangDefinition,true),(AggregatedQiExtensionReason.JingangAcceptedCost,C.MeihuaDefinitionId,true)})
 Reject(()=>AggregatedQiExtensionReducer.Stage(full,null,pair.Item1,Witness(30,pair.Item2,pair.Item3,130),full.Revision),"aggregated_qi_extension_parent_phase");
foreach(var w in new[]{Witness(30,C.JingangDefinitionId,true,130) with{RootOrdinal=1},Witness(30,C.JingangDefinitionId,true,130) with{Phase=AggregatedQiParentPhase.CommittedPrimary},Witness(30,C.JingangDefinitionId,true,130) with{Outcome=AggregatedQiPrimaryOutcome.Hit}})
 Reject(()=>AggregatedQiExtensionReducer.Stage(full,null,AggregatedQiExtensionReason.JingangAcceptedCost,w,full.Revision),"aggregated_qi_extension_parent_phase");
foreach(var w in new[]{Witness(30,C.MeihuaDefinitionId,false,130) with{TargetCreation=0},Witness(30,C.MeihuaDefinitionId,false,130) with{CharacterGeneration=3},Witness(30,C.MeihuaDefinitionId,false,130) with{MovementSession="bad"},Witness(30,C.MeihuaDefinitionId,false,130) with{ParentWitnessDigest="bad"}})
 Reject(()=>AggregatedQiExtensionReducer.Stage(full,null,AggregatedQiExtensionReason.MeihuaPrimaryCommittedGain,w,full.Revision),"aggregated_qi_extension_parent_identity");
Reject(()=>AggregatedQiExtensionReducer.Stage(full,null,AggregatedQiExtensionReason.MeihuaPrimaryCommittedGain,Witness(30,C.MeihuaDefinitionId,false,1),full.Revision),"aggregated_qi_extension_parent_order");
Reject(()=>AggregatedQiExtensionReducer.Stage(full,null,AggregatedQiExtensionReason.MeihuaPrimaryCommittedGain,Witness(30,C.MeihuaDefinitionId,false,130) with{CommittedAtMilliseconds=1},full.Revision),"aggregated_qi_extension_parent_order");
foreach(var bad in new[]{inherited.After with{Current=3},inherited.After with{Revision=1},inherited.After with{PolicySha256=new('0',64)},inherited.After with{OpeningCurrent=2},inherited.After with{OpeningRevision=0}})
{try{AggregatedQiExtensionReducer.Validate(bad,old);throw new Exception("bad_owner_accepted");}catch(InvalidDataException){Check(true,"tampered_owner_rejected");}}
foreach(var badReceipt in new[]{inherited.Receipt with{CurrentBefore=3},inherited.Receipt with{ResourceSequence=1},inherited.Receipt with{ExtensionSequence=3},inherited.Receipt with{RequestedDelta=2},inherited.Receipt with{ChangeDigest=new('0',64)},inherited.Receipt with{WholeOwnerRevisionAfter=1}})
 Reject(()=>AggregatedQiExtensionReducer.Validate(inherited.After with{Receipts=ImmutableArray.Create(badReceipt)},old),"aggregated_qi_extension_receipt_history");
string roundJson=JsonSerializer.Serialize(inherited.After);var round=JsonSerializer.Deserialize<AggregatedQiExtensionOwner>(roundJson)!;AggregatedQiExtensionReducer.Validate(round,old);Check(JsonSerializer.Serialize(round)==roundJson,"cold_pure_roundtrip_no_refill_or_repair");
foreach(var field in JsonNode.Parse(roundJson)!.AsObject().Select(x=>x.Key).ToArray())
{var node=JsonNode.Parse(roundJson)!.AsObject();node.Remove(field);try{_ = node.Deserialize<AggregatedQiExtensionOwner>();throw new Exception("missing_owner_"+field);}catch(JsonException){Check(true,"required_owner_"+field);}}
foreach(var field in JsonSerializer.SerializeToNode(inherited.Receipt)!.AsObject().Select(x=>x.Key).ToArray())
{var node=JsonSerializer.SerializeToNode(inherited.Receipt)!.AsObject();node.Remove(field);try{_ = node.Deserialize<AggregatedQiExtensionReceipt>();throw new Exception("missing_receipt_"+field);}catch(JsonException){Check(true,"required_receipt_"+field);}}
Check(new[]{C.Yangyan(),C.Lieyang(),C.Meihua(),C.Jingang()}.All(C.MatchesDefinition)&&C.Jingang().AggregatedQiCost!.Amount==2&&C.JingangCleanupMilliseconds==866,"four_new_typed_identities_exact_source_cost_and_cleanup");
Check(!C.IsResourceDefinition(AggregatedQiReducer.YangyanDefinition)&&!C.IsResourceDefinition(Jianxia2.Shared.MobileMeihuaRootContract.DefinitionId),"no_legacy_identity_silently_uses_extension");
Console.WriteLine("AGGREGATED_QI_EXTENSION_POLICY_PASS "+checks);

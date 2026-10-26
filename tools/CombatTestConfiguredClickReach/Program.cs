using System.Text;
using System.Text.Json;
using System.Security.Cryptography;
using Jianxia2.Shared;
using Jianxia2.Client.Business;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.CombatTest;
using Jianxia2.BusinessHost.CombatTestMap;
using Jianxia2.BusinessHost.Adventure;
int count=0;void Check(bool yes,string name){if(!yes)throw new Exception(name);Console.WriteLine("PASS "+name);count++;}
var baseline=new CombatTestReply{RequestId=new string('a',32),RequestOpcode=CombatTestOp.StateRequest,Accepted=true,Saved=true,State=new CombatTestState()};
Check(WireJson.Encode(baseline).SequenceEqual(File.ReadAllBytes(args[1])),"legacy_v1_wire_bytes_identical_to_original_shared");
Check(!Encoding.UTF8.GetString(WireJson.Encode(baseline)).Contains("combatApproachReach"),"null_field_omitted");
var state=new OnlineState{CombatTestWorld=new()};state.CombatTestWorld.Players[1]=new(){Learned=[]};
var narrow=new CombatTestCombatRules{TargetRange=new(){Minimum=.1,Maximum=.3}};narrow.Validate();
Check(BusinessServer.CombatTestGuaranteedApproachReach(state,1,narrow) is null,"empty_learned_no_hint");
state.CombatTestWorld.Players[1].Learned[999999]=1;state.CombatTestWorld.Players[1].Learned[45]=1;
Check(BusinessServer.CombatTestGuaranteedApproachReach(state,1,narrow) is null,"unknown_and_passive_do_not_admit_hint");
state.CombatTestWorld.Players[1].Learned[38]=1;
Check(BusinessServer.CombatTestGuaranteedApproachReach(state,1,new()) is null,"default_server_hint_null");
Check(BusinessServer.CombatTestGuaranteedApproachReach(state,1,narrow)==.3,"actual_learned_range_floor_is_consumed");
Check(BusinessServer.CombatTestGuaranteedApproachReach(state,1,narrow with{TargetRange=new(){Minimum=.1,Maximum=.1}})==.1,"tiny_server_range_kept_not_widened");
var town=new CombatTestState{CharacterId=1,Generation=1,ActorRevision=1,PlayerRevision=1,Enabled=true,Level=1,Hp=100,MaxHp=100,
 Map=100,SkillPageCount=1,SkillCatalogSha256=new string('0',64),LearnedSkillsSha256=new string('0',64),ItemCatalogSha256=new string('0',64),
 InventoryFreeCells=64,InventoryMaximumWeight=10000,Menu=CombatTestEnvelope.TownActions.Select(a=>new CombatTestMenuOption(a,a,false)).ToArray()};
CombatTestReply Reply(double? reach)=>baseline with{State=town with{CombatApproachReach=reach}};
Packet PacketOf(CombatTestReply r)=>new(CombatTestOp.Reply,WireJson.Encode(r));
var v1=BusinessServer.PrepareCombatTestWorldReply(Reply(null),null,false);
Check(v1.Version==1&&CombatTestEnvelope.TryReply(PacketOf(v1),out _)&&LegacyCombatTestEnvelope.TryReply(PacketOf(v1),out _),"legacy_and_new_client_accept_default_v1");
var v2=BusinessServer.PrepareCombatTestWorldReply(Reply(.3),null,false);
Check(v2.Version==2&&CombatTestEnvelope.TryReply(PacketOf(v2),out _),"narrow_v2_full_envelope_admitted");
Check(!LegacyCombatTestEnvelope.TryReply(PacketOf(v2),out _),"old_client_v2_explicit_fail_closed_boundary");
Check(!CombatTestEnvelope.TryReply(PacketOf(v2 with{Version=1}),out _),"v1_with_reach_rejected");
Check(!CombatTestEnvelope.TryReply(PacketOf(v1 with{Version=2}),out _),"v2_without_reach_rejected");
Check(!CombatTestEnvelope.TryReply(PacketOf(v2 with{Version=3}),out _),"unknown_reply_version_rejected");
foreach(double x in new[]{double.NaN,double.PositiveInfinity,double.NegativeInfinity,.099,.5,1})
{
 Check(!CombatTestApproachReachContract.Valid(x)&&!CombatTestAttackPlanner.CanPlan(x),"invalid_hint_"+x);
 try{BusinessServer.PrepareCombatTestWorldReply(Reply(x),null,false);throw new Exception("server invalid hint allowed");}
 catch(InvalidDataException){Check(true,"server_rejects_invalid_hint_"+x);}
}
foreach(string value in new[]{"null","\"0.3\"","1e999","-1","0.5"})
{
 string json=Encoding.UTF8.GetString(WireJson.Encode(v2)).Replace("\"combatApproachReach\":0.3","\"combatApproachReach\":"+value);
 Check(!CombatTestEnvelope.TryReply(new(CombatTestOp.Reply,Encoding.UTF8.GetBytes(json)),out _),"malformed_reach_wire_"+value);
}
string duplicate=Encoding.UTF8.GetString(WireJson.Encode(v2)).Replace("\"combatApproachReach\":0.3","\"combatApproachReach\":0.3,\"combatApproachReach\":0.2");
Check(!CombatTestEnvelope.TryReply(new(CombatTestOp.Reply,Encoding.UTF8.GetBytes(duplicate)),out _),"duplicate_reach_wire_rejected");
// Strict transport cache must not reuse old rows across a changed planning hint.
var owner=new CombatTestWorldSyncBuffer.Owner(1,new(1,1,1,1,"s","m",100,10025));
var buffer=new CombatTestWorldSyncBuffer();var full=v2 with{SkillsDetached=true,WorldSync=CombatTestWorldSyncCodec.Snapshot(v2.State!)};
Check(buffer.TryPrepare(owner,full,out var candidate),"world_sync_v2_snapshot");buffer.Commit(candidate);
var same=BusinessServer.PrepareCombatTestWorldReply(full,buffer.Request(owner),true);
Check(same.Version==2&&buffer.TryPrepare(owner,same,out _),"world_sync_v2_unchanged_same_reach");
var changed=same with{State=same.State! with{CombatApproachReach=.25}};
Check(!buffer.TryPrepare(owner,changed,out _),"world_sync_reach_change_cannot_reuse_rows");
Check(!buffer.TryPrepare(owner,full with{Version=1},out _),"world_sync_direct_wrong_version_rejected");
byte[] raw=File.ReadAllBytes(args[0]);Check(Convert.ToHexString(SHA256.HashData(raw)).ToLowerInvariant()=="554b8fee65899f0d2719b07ccbf88c0ef31923591c63219510ca8590ba57bb47","original_nav_bytes_verified");
using var doc=JsonDocument.Parse(NavigationMesh.DecodePayload(raw,true));var nav=NavigationMesh.FromJson(doc.RootElement.GetProperty("navigation"));
Vec3 from=new(43.047934f,0,50.666993f),target=new(42.62778f,0,48.605556f);
Check(LegacyCombatTestAttackPlanner.TryChoose(nav,from,target,out var oldPoint)&&CombatTestAttackPlanner.TryChoose(nav,from,target,out var defaultPoint)&&oldPoint==defaultPoint,"default_original_nav_endpoint_parity");
int parity=0;
for(int dx=-2;dx<=2;dx++)for(int dz=-2;dz<=2;dz++)
{
 Vec3 origin=new(from.X+dx,0,from.Z+dz);bool a=LegacyCombatTestAttackPlanner.TryChoose(nav,origin,target,out var x),b=CombatTestAttackPlanner.TryChoose(nav,origin,target,out var y);
 if(a!=b||a&&x!=y)throw new Exception("default grid changed");parity++;
}
Check(parity==25,"default_25_nav_vectors_identical");
Check(CombatTestAttackPlanner.TryChoose(nav,from,target,out var narrowPoint,.3),"narrow_positive_nav_plan");
Check(CombatTestAttackPlanner.DistanceSquared(narrowPoint,target)<.3*.3&&CombatTestAttackPlanner.InRange(narrowPoint,target,.3)&&nav.ContainsSegment(narrowPoint,target),"narrow_endpoint_inside_real_server_cap_and_los");
Check(!CombatTestAttackPlanner.InRange(oldPoint,target,.3),"old_stop_would_be_outside_new_planner_range");
Check(!CombatTestAttackPlanner.CanPlan(.1)&&!CombatTestAttackPlanner.TryChoose(nav,from,target,out _,.1),"tiny_range_safe_center_gap_explicit_reject");
var reference=new CombatTestTargetRef(1,1,"s","m","e",105001,1,1,1,1);var choice=new CombatTestAttackChoice(38,1,"fixture","test");
CombatTestClickAttackIntent Intent()
{
 var intent=new CombatTestClickAttackIntent();intent.Click(reference);intent.Click(reference);
 Check(intent.Begin(reference,target,narrowPoint,choice,-1,1,1,true,1000,.3),"narrow_intent_accepted");return intent;
}
Check(CombatTestMapProfile.TryQuantize(narrowPoint.X,narrowPoint.Z,out var fixedArrival),"planned_endpoint_quantizes_in_real_server_profile");
var quantizedArrival=CombatTestMapProfile.Project(fixedArrival);
Check(AdventureNavigation.Distance(quantizedArrival,target)<narrow.TargetRangeLimit(96),"quantized_arrival_remains_inside_authoritative_server_range");
var movement=new AdventureMovementState{CharacterId=1,CharacterGeneration=1,Session="s",GsMap=105,ClientMap=10008,
 LastSequence=1,PositionRevision=1,Position=quantizedArrival,Destination=quantizedArrival,Saved=true};
var intent=Intent();
Check(intent.Poll(reference,target,movement with{Moving=true},-1,true,false,false,true,1001,out _,.3)==CombatTestAttackPoll.Waiting,"wait_for_saved_stopped_position");
Check(intent.Poll(reference,target,movement,-1,true,false,false,true,1002,out var dispatch,.3)==CombatTestAttackPoll.Ready&&dispatch?.Choice==choice&&!intent.PendingAttack,"narrow_planned_arrival_dispatches_once");
Check(intent.Poll(reference,target,movement,-1,true,false,false,true,1003,out _,.3)==CombatTestAttackPoll.None,"dispatch_not_repeated");
var changedIntent=Intent();Check(changedIntent.Poll(reference,target,movement,-1,true,false,false,true,1001,out _,.25)==CombatTestAttackPoll.Retired,"reach_change_retires_pending_intent");
var wrongArrival=Intent();Check(wrongArrival.Poll(reference,target,movement with{Position=oldPoint},-1,true,false,false,true,1001,out _,.3)==CombatTestAttackPoll.Retired,"legacy_distance_arrival_not_sent_as_narrow_attack");
Console.WriteLine($"checks={count}; pure navigation/protocol/intent only; no cast/network/engine/save");

using System.Text.Json;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
using Jianxia2.Client.World;
using Jianxia2.Client.Business;
int checks=0;void Check(bool ok,string s){if(!ok)throw new Exception(s);Console.WriteLine("PASS "+s);checks++;}
var dir=args[0];byte[] Read(string p)=>File.ReadAllBytes(Path.Combine(dir,p));
NewGuide1206BindingInput Load()=>NewGuide1206BindingInput.Compile(Read("ordinary-guide1206-source-deployment.v1.json"),Read("npc-readonly-source.v1.json.gz"),Read("talk-family-source-dialogue.v1.json"),Read("talk-kill-source-dialogue.v1.json"));
var binding=Load();var target=binding.GuideDefinitions.Single().Target;
NavigationMesh Rect(float x0,float z0,float x1,float z1){using var d=JsonDocument.Parse(JsonSerializer.Serialize(new{kind="unity-native-navmesh-v16",vertices=new[]{x0,z0,x1,z0,x1,z1,x0,z1},polygons=new[]{new{vertices=new[]{0,1,2,3}}},portals=Array.Empty<int[]>()}));return NavigationMesh.FromJson(d.RootElement);}
var nav=Rect(-400,-400,400,400);var start=new NewConfiguredWorldPosition(1,1000001,2,7,target.X+10,target.Z);
Check(NewConfiguredGuideDestinationPlan.TryCreate(nav,binding,start,out var plan)&&plan is not null,"exact_source_route");
Check(plan!.Target==target&&ReferenceEquals(plan.Binding,binding)&&plan.PathDistance==10,"no_offset_or_substitute");
Check(!NewConfiguredGuideDestinationPlan.TryCreate(nav,binding,start with{ClientMapId=2,RuntimeMapId=1000002},out _),"wrong_map");
Check(!NewConfiguredGuideDestinationPlan.TryCreate(null,binding,start,out _),"no_native");
Check(!NewConfiguredGuideDestinationPlan.TryCreate(nav,null,start,out _),"no_source");
Check(!NewConfiguredGuideDestinationPlan.TryCreate(nav,binding,start with{X=double.NaN},out _),"nonfinite");
Check(!NewConfiguredGuideDestinationPlan.TryCreate(nav,binding,start with{X=target.X,Z=target.Z},out _),"already_endpoint_no_move");
Check(!NewConfiguredGuideDestinationPlan.TryCreate(Rect(0,0,20,20),binding,start,out _),"outside_no_snap");
Check(!NewConfiguredGuideDestinationPlan.TryCreate(nav,binding,start with{X=target.X+257},out _),"over256_rejected");
Check(NewConfiguredGuideDestinationPlan.TryCreate(nav,binding,start with{X=target.X+256},out _),"exact256_accepted");
using(var stream=File.OpenRead(args[1]))using(var gz=new System.IO.Compression.GZipStream(stream,System.IO.Compression.CompressionMode.Decompress))using(var doc=JsonDocument.Parse(gz))
{var actual=NavigationMesh.FromJson(doc.RootElement.GetProperty("navigation"));var sourceStart=new NewConfiguredWorldPosition(1,1000001,10,218,-23.27648162841797,-26.615549087524414);Check(NewConfiguredGuideDestinationPlan.TryCreate(actual,binding,sourceStart,out var sourcePlan),"actual_map1_final07_source_route");Check(sourcePlan!.Target==target&&sourcePlan.PathDistance<=256,"actual_target_exact_bounded");Console.WriteLine("ACTUAL_SOURCE_PATH distance="+sourcePlan.PathDistance+" corners="+sourcePlan.PathCorners);}
var time=new Clock();var intent=new NewConfiguredGuideDestinationIntent(time);var owner=new NewConfiguredGuideDestinationOwner(new(),1,1,1,new(),"character",1,new(),new("character",1,1,1000001,2,"instance"));
var end=start with{Revision=8,X=target.X,Z=target.Z};
NewConfiguredGuideDestinationStart Begin(){var s=intent.Begin(owner,start,plan,true);Check(s is not null&&intent.HasPending,"begin_pending");return s!;}
bool Observe(NewConfiguredGuideDestinationOwner? o=null,NewConfiguredWorldPosition? p=null,NewGuide1206BindingInput? b=null,bool allowed=true,bool pending=false,bool arrived=true)=>intent.Observe(o??owner,b??binding,p??end,allowed,pending,arrived);
Check(intent.Begin(owner,start,plan,false) is null,"not_active_denied");
Check(intent.Begin(owner with{CharacterId=""},start,plan,true) is null,"no_character_denied");
var issued=Begin();Check(issued.Request.TargetX==target.X&&issued.Request.TargetZ==target.Z&&issued.Request.Revision==7,"ordinary_exact_move_cas");
Check(!Observe(arrived:false)&&intent.HasPending,"position_without_owned_arrived_waits");
Check(!Observe(pending:true)&&intent.HasPending,"pending_ack_waits");
Check(!Observe(p:end with{X=target.X+.00001})&&intent.HasPending,"near_endpoint_not_exact_waits");
// A faithful startup freshness guard is deliberately separate from continuation.
long ledgerWorldRevision=7;bool FreshLedger(NewConfiguredWorldPosition p)=>ledgerWorldRevision==p.Revision;
Check(!FreshLedger(end),"self_move_world_advanced_before_ledger");
Check(!Observe(p:end with{X=target.X+1},arrived:false)&&intent.HasPending,"self_move_ledger_lag_retains_owned_intent");
var laterStart=end with{X=target.X+1};Check(NewConfiguredGuideDestinationPlan.TryCreate(nav,binding,laterStart,out var laterPlan),"new_start_route_otherwise_valid");
Check(intent.Begin(owner,laterStart,laterPlan,FreshLedger(laterStart)) is null,"new_start_still_rejects_stale_ledger");
Begin();Check(!Observe(p:end with{X=target.X+1},arrived:false)&&intent.HasPending,"continuation_not_fresh_start");
Check(Observe()&&!intent.HasPending&&intent.LastEnd==NewConfiguredGuideDestinationEnd.Arrived,"arrived_once_local_only");Check(!Observe(),"cannot_complete_twice");
foreach(var altered in new[]{owner with{Transport=new()},owner with{ReceiveGeneration=2},owner with{MainGeneration=2},owner with{ServerGeneration=2},owner with{World=new()},owner with{CharacterId="other"},owner with{LifeSequence=2},owner with{DisplayOwner=new()},owner with{LifeScope=owner.LifeScope with{InstanceId="new-instance"}},owner with{LifeScope=owner.LifeScope with{MapEpoch=3}},owner with{LifeScope=owner.LifeScope with{MapId=2}}}){Begin();Check(!Observe(o:altered)&&!intent.HasPending,"owner_scope_cancel");}
Begin();Check(!Observe(b:Load())&&!intent.HasPending,"rebound_same_bytes_owner_cancel");
Begin();Check(!Observe(p:end with{MapEpoch=3})&&!intent.HasPending,"map_epoch_cancel");
Check(!Observe()&&!intent.HasPending,"original_owner_return_does_not_revive_retired_intent");
Begin();Check(!Observe(p:end with{ClientMapId=2,RuntimeMapId=1000002})&&!intent.HasPending,"map_id_cancel");
Begin();Check(!Observe(p:end with{RuntimeMapId=1000002})&&!intent.HasPending,"runtime_map_cancel");
Begin();Check(!Observe(p:end with{Revision=9})&&!intent.HasPending,"foreign_revision_cancel");
Begin();Check(!Observe(allowed:false)&&!intent.HasPending,"modal_unknown_or_dead_cancel");
Begin();time.Seconds=44.999;Check(Observe(),"before45_arrival");Begin();time.Seconds+=45;Check(!Observe()&&intent.LastEnd==NewConfiguredGuideDestinationEnd.Timeout,"exact45_timeout");
Begin();intent.Cancel();Check(!Observe()&&!intent.HasPending,"new_input_cancel_no_restore");
Begin();time.Seconds-=1;Check(!Observe()&&intent.LastEnd==NewConfiguredGuideDestinationEnd.Clock,"clock_rollback");Check(intent.Begin(owner,start,plan,true) is null,"clock_fault_permanent");
var reads=new NewConfiguredGuideDestinationReadGate();
Check(!reads.TryRequest(owner,binding,start,true,false,true),"read_ack_clear_without_authoritative_arrival_waits");
Check(!reads.TryRequest(owner,binding,start,false,true,true),"read_modal_unknown_pending_guard");
Check(reads.TryRequest(owner,binding,start,true,true,true),"read_initial_owned_settled_once");
Check(!reads.TryRequest(owner,binding,start,true,true,true),"read_failed_same_scope_no_background_loop");
Check(!reads.TryRequest(owner,binding,end,true,false,true),"cancel_newground_ack_before_real_arrival_no_read");
Check(reads.TryRequest(owner,binding,end,true,true,true),"cancel_newground_real_arrival_newrev_read");
ledgerWorldRevision=end.Revision;Check(FreshLedger(end),"real_read_result_makes_startup_fresh_again");
Check(!reads.TryRequest(owner,binding,end,true,true,false),"fresh_ledger_no_read");
Check(!reads.TryRequest(owner,binding,end,false,true,true)&&!reads.TryRequest(owner,binding,end,true,true,true),"temporary_modal_does_not_reset_consumed_read_key");
var changedOwner=owner with{LifeSequence=2};Check(reads.TryRequest(changedOwner,binding,end,true,true,true),"full_life_scope_new_key_not_revision_only");
Check(reads.TryRequest(owner with{Transport=new()},binding,end,true,true,true),"full_transport_scope_new_key");
Check(!reads.TryRequest(null,binding,end,true,true,true),"retired_owner_no_read");
Check(reads.TryRequest(owner,binding,end,true,true,true),"read_scope_reset_after_owner_retirement");
Console.WriteLine("GUIDE_DESTINATION_PASS checks="+checks);
sealed class Clock:TimeProvider{public double Seconds;public override long TimestampFrequency=>1000000;public override long GetTimestamp()=>(long)(Seconds*TimestampFrequency);}

using Jianxia2.Shared;
using System.Reflection;
using Jianxia2.MobileMetric;
using Jianxia2.Server.GS.Actors;
using Jianxia2.Server.GS.WalkDispatch;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Server.GS.MobileRegionSampling;
using Jianxia2.Server.GS.Lifecycle;
int checks=0;
void Check(bool value,string label){if(!value)throw new Exception(label);checks++;}
object Field(object o,string name)=>o.GetType().GetField(name,BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic)!.GetValue(o)!;
var nav=MetricNavigation.Load(args[0],MobileMapDefinition.Resolve(25,true));
var point=new MetricPoint(nav.Map.SpawnX,nav.Map.SpawnZ);
MetricProjection.TryBusinessMirror(point,nav.Map,out var mirror);
var target=new[]{new MetricPoint(point.X+1,point.Z),new MetricPoint(point.X-1,point.Z),new MetricPoint(point.X,point.Z+1)}.First(p=>nav.ContainsSegment(point,p));
void Scenario(Known<int> flags,Known<int> action,string? rejection,bool stop)
{
 using var pool=new NewMobileRuntimeRegistry.SharedPlayerPool(1);using var r=pool.CreateRegistry(nav,1);
 var h=r.PrepareMetric(new("account","1",1,"player",1,77,100,mirror.XQ16,mirror.YQ16),point,new(1,0),1,new(77,100,31,100,12,100));
 var connection=new object();r.BindPlayerConnection(h,connection,1);r.Publish(h);
 var root=(Recovered_NpcFreshConstruction)r.InspectPlayerBacking(h).NpcLifetime;
 var bridge=Field(root,"currentAuthority");var state=(WalkState)Field(bridge,"state");
 var dataField=typeof(WalkState).GetField("Data",BindingFlags.Instance|BindingFlags.NonPublic)!;
 var data=(WalkInitialState)dataField.GetValue(state)!;
 // Test-only reflection changes the actual current owner storage, never a fake
 // observation argument or production debug setter. Production reads this root.
 dataField.SetValue(state,data with{Flags1448=flags,Action140=action});
 var before=state.Queue.Capture();var prior=r.InspectMetricQueue(h);
 var result=stop?r.EnqueueMetricStop(h,1):r.EnqueueMetricWalk(h,1,target);
 var after=state.Queue.Capture();var next=r.InspectMetricQueue(h);
 if(rejection is not null)
 {
  Check(!result.Accepted&&result.Code==rejection,"exact source/unknown rejection");
  Check(before.MutationVersion==after.MutationVersion&&before.Count==after.Count&&before.Pending.SequenceEqual(after.Pending),"refusal never writes FIFO");
  Check(prior==next,"refusal allocates no token or ledger entry");
  Check(((WalkInitialState)dataField.GetValue(state)!).C==data.C&&((WalkInitialState)dataField.GetValue(state)!).S==data.S,"refusal preserves raw C/S");
 }
 else
 {
  Check(result.Accepted&&result.Code=="queued_actual_source_fifo","known normal domain preserves existing admission");
  Check(after.Count==1&&after.MutationVersion==before.MutationVersion+1&&after.Pending[0].KindAt0x00==(stop?1:2),"actual source-kind queue insertion");
  Check(next.LastToken==prior.LastToken+1&&next.PendingCount==1,"ledger bound to actual FIFO");
  var clock=new Clock();var core=new KCoreServerShell(clock,new KSubWorldSet(Array.Empty<WorldLoop>()));core.Init();
  for(int i=0;i<32;i++)
  {
   clock.ElapsedMilliseconds+=100;var frame=core.Breathe();
   var tick=r.ContinueMetric(h,AcceptedCoreFrame.From(frame,clock.ElapsedMilliseconds));
   Check(tick.Heartbeat.FullHeartbeatCompleted,"normal admission reaches actual source heartbeat");
   if(stop||MetricPoint.Distance(tick.Snapshot.State.Position,target)<.001)break;
   if(i==31)throw new Exception("normal walk did not reach target");
  }
  Check(stop?!r.CaptureMetric(h).State.Moving:MetricPoint.Distance(r.CaptureMetric(h).State.Position,target)<.001,"normal standing/walk behavior remains live");
 }
 r.Retire(h);
}
foreach(bool stop in new[]{false,true})
{
 Scenario(Known<int>.Of(0x100000),default,"source_5aca8d_command_blocked",stop); // unknown action must not be read
 Scenario(default,Known<int>.Of(0),"metric_queued_prefix_unknown_1448",stop);
 Scenario(Known<int>.Of(0),default,"metric_queued_prefix_unknown_140",stop);
 Scenario(Known<int>.Of(0),Known<int>.Of(5),"source_5acd27_action_rejected",stop);
 Scenario(Known<int>.Of(0),Known<int>.Of(6),"source_5acd27_action_rejected",stop);
 Scenario(Known<int>.Of(0),Known<int>.Of(0),null,stop);
}
Console.WriteLine($"PASS {checks} actual root queued-admission prefix checks");

sealed class Clock:IFrameClock{public long ElapsedMilliseconds{get;set;}public long WallClockSeconds=>0;}

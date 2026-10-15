using System.Reflection;
using Jianxia2.Server.GS.WalkDispatch;
using System.Collections;
using Jianxia2.MobileMetric;
using Jianxia2.Shared;
using Jianxia2.MobileWorldRegions;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Server.GS.Lifecycle;
using Jianxia2.Server.GS.MobileRegionSampling;
int checks=0;
void Check(bool value,string label){if(!value)throw new Exception(label);checks++;}
void Reject(Action action,string label){try{action();}catch(Exception e)when(e is InvalidOperationException or ObjectDisposedException or TargetInvocationException){checks++;return;}throw new Exception(label);}
object Field(object o,string name)=>o.GetType().GetField(name,BindingFlags.NonPublic|BindingFlags.Public|BindingFlags.Instance)!.GetValue(o)!;
var east=MetricNavigation.Load(args[0],MobileMapDefinition.Resolve(25,true));var west=MetricNavigation.Load(args[1],MobileMapDefinition.Resolve(8,true));
byte[] mapList=Convert.FromBase64String("W0xpc3RdDQoxMDA9va3Ez8f4XMiq1t0NCjEwNT29rcTPx/hcyKrW3biuzvcNCg==");
byte[] eastWor=Convert.FromBase64String("W01BSU5dDQpjb2xvcj0yNTUsMjU1LDI1NSwyNTUNCmV2ZW50Pciq1t0NCnJlY3Q9NzYsODUsMTA1LDEwMg0KdmVyc29uPTANCndpbmRzcGVlZD0wLjEwMDAwMCwwLjAyMDAwMCwwLjAwMDAwMA0KDQo=");
byte[] westWor=Convert.FromBase64String("W01BSU5dDQpjb2xvcj0yNTUsMjU1LDI1NSwyNTUNCmV2ZW50PdW9trfXqrrNxr0NCnJlY3Q9ODUsODcsMTAxLDEwMQ0KdmVyc29uPTANCndpbmRzcGVlZD0wLjEwMDAwMCwwLjAwMDAwMCwwLjAwMDAwMA0KDQo=");
byte[] deployment="[WorldList]\nWorld_105=1\nWorld_100=1\n"u8.ToArray(); // NEW finite deployment, not historic server state.
using var set=New_MobileWorldRegionSet.Load(mapList,deployment,1,[1],[new(east,eastWor),new(west,westWor)]);
var eastWorld=set.FindBySourceMapId(100)!;var westWorld=set.FindBySourceMapId(105)!;
using var pool=new NewMobileRuntimeRegistry.SharedPlayerPool(2);using var a=pool.CreateRegistry(east,2);using var b=pool.CreateRegistry(west,2);
NewMobileAdmissionInput Input(NewMobileRuntimeHandle old,MetricNavigation nav,MetricPoint point)
{if(!MetricProjection.TryBusinessMirror(point,nav.Map,out var m))throw new Exception();return old.Input with {SelectionEpoch=old.Input.SelectionEpoch+1,XQ16=m.XQ16,YQ16=m.YQ16};}
(NewMobileRuntimeHandle,object) Prepare(NewMobileRuntimeRegistry r,MetricNavigation nav,uint id)
{
 var p=new MetricPoint(nav.Map.SpawnX,nav.Map.SpawnZ);MetricProjection.TryBusinessMirror(p,nav.Map,out var m);
 var h=r.PrepareMetric(new("a"+id,id.ToString(),1,"p"+id,1,77,100,m.XQ16,m.YQ16),p,new(1,0),1,new(77,100,31,100,12,100));
 var lease=new object();r.BindPlayerConnection(h,lease,(int)id);r.Publish(h);return(h,lease);
}
var (ha,la)=Prepare(a,east,1);var (hb,lb)=Prepare(b,west,2);
void CheckCompanion(NewMobileRuntimeRegistry r,NewMobileRuntimeHandle h)
{
 var address=r.InspectPlayerBacking(h).PlayerAddress;
 foreach(var pair in new[]{(0x5b2c,(byte)255),(0x5b2d,(byte)0),(0x5b2e,(byte)1),(0x5b38,(byte)0)})
  Check(r.ReadPlayer8(h,address+(ulong)pair.Item1)==pair.Item2,"actual companion constructor byte");
 foreach(int offset in new[]{0x5b20,0x5b24,0x5b28,0x5b3c})Check(r.ReadPlayer32(h,address+(ulong)offset)==0,"actual constructor DWORD");
 Check(r.ReadPlayer64(h,address+0x5b30)==0,"actual null companion pointer");
 foreach(int offset in new[]{0x5b2f,0x5b39,0x5b3a,0x5b3b})Reject(()=>r.ReadPlayer8(h,address+(ulong)offset),"padding remains unknown");
 var p=r.InspectPlayerBacking(h).PlayerLifetime;
 Check((byte)p.GetType().GetProperty("Companion",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(p)! ==255,"consumer uses actual companion byte");
}
CheckCompanion(a,ha);CheckCompanion(b,hb);
var actualPlayer=a.InspectPlayerBacking(ha).PlayerLifetime;
var put=actualPlayer.GetType().GetMethod("Put8",BindingFlags.Instance|BindingFlags.NonPublic)!;
put.Invoke(actualPlayer,new object[]{0x5b2c,(byte)254});
Check((byte)actualPlayer.GetType().GetProperty("Companion",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(actualPlayer)! ==254,"consumer is not constant FF");
put.Invoke(actualPlayer,new object[]{0x5b2c,(byte)255});

var clock=new Clock();var core=new KCoreServerShell(clock,new KSubWorldSet(Array.Empty<WorldLoop>()));core.Init();
void Step(NewMobileRuntimeRegistry r,NewMobileRuntimeHandle h)
{clock.ElapsedMilliseconds+=100;var accepted=core.Breathe();if(!accepted.Advanced)throw new Exception("clock");Check(r.ContinueMetric(h,AcceptedCoreFrame.From(accepted,clock.ElapsedMilliseconds)).Heartbeat.FullHeartbeatCompleted,"actual heartbeat");}
void WalkToIdle(NewMobileRuntimeRegistry r,NewMobileRuntimeHandle h,MetricNavigation nav,NewMobileRuntimeRegistry target,MetricNavigation targetNav)
{
 var old=r.CaptureMetric(h);var point=old.State.Position;MetricPoint? goal=null;
 foreach(var d in new[]{new MetricPoint(1,0),new(-1,0),new(0,1),new(0,-1)}){var p=new MetricPoint(point.X+d.X,point.Z+d.Z);if(nav.ContainsSegment(point,p)){goal=p;break;}}
 Check(goal.HasValue,"actual nav route available");var epoch=r.CaptureTransferReadiness(h).BindingEpoch.Value;
 Check(r.EnqueueMetricWalk(h,epoch,goal!.Value).Accepted,"actual walk enqueue");
 var arrival=new MetricPoint(targetNav.Map.SpawnX,targetNav.Map.SpawnZ);
 Reject(()=>r.PrepareBoundedTransfer(h,target,Input(h,targetNav,arrival),arrival,new(1,0),epoch+1),"pending FIFO cannot transfer");
 Step(r,h);if(r.CaptureMetric(h).State.Moving)Reject(()=>r.PrepareBoundedTransfer(h,target,Input(h,targetNav,arrival),arrival,new(1,0),epoch+1),"moving cannot transfer");
 for(int i=0;i<32&&r.CaptureMetric(h).State.Moving;i++)Step(r,h);
 Check(!r.CaptureMetric(h).State.Moving&&r.InspectMetricQueue(h).CurrentToken is not null,"natural walk completed with original current retained");
}
(NewMobileRuntimeHandle,object) Transfer(NewMobileRuntimeRegistry src,NewMobileRuntimeHandle h,object lease,NewMobileRuntimeRegistry dst,MetricNavigation nav)
{
 var sourceWorld=ReferenceEquals(src,a)?eastWorld:westWorld;var targetWorld=ReferenceEquals(dst,a)?eastWorld:westWorld;
 var reader=src.CreateSourcePointReader(h,sourceWorld);var priorPoint=reader.Capture();
 var priorMetric=src.CaptureMetric(h).State;var attributes=src.Capture(h).Root.Attributes.OrderBy(x=>x.Key).ToArray();
 var before=src.Inspect(h);var backing=src.InspectPlayerBacking(h);var data=Field(backing.PlayerLifetime,"data");var bytes=Field(backing.PlayerLifetime,"bytes");
 var children=new[]{"TaskStorage","LocalEvents","SaveEventNode","MissionCells","EventSwitches"}.Select(x=>Field(data,x)).ToArray();
 var mission=src.BindPlayerTaskMissionMapping(h);var mi=src.InspectPlayerMissionMapping(h);var ready=src.CaptureTransferReadiness(h);
 var npcIndex=src.ReadPlayer32(h,backing.PlayerAddress+0x178);var npcAddress=src.ReadPlayer64(h,backing.PlayerAddress+0x180);
 var arrival=new MetricPoint(nav.Map.SpawnX,nav.Map.SpawnZ);uint speed=ready.BindingEpoch.Value+1;
 using(var aborted=src.PrepareBoundedTransfer(h,dst,Input(h,nav,arrival),arrival,new(1,0),speed))
 {src.ValidateBoundedTransfer(aborted);Check(src.IsPlayerConnectionCurrent(h,lease,(int)uint.Parse(h.Input.CharacterId)),"prepare retains source lease");Reject(()=>src.CommitBoundedTransfer(aborted),"bound connection prevents commit");}
 Check(src.IsLive(h)&&src.CaptureTransferReadiness(h).BindingLifetime==ready.BindingLifetime,"abort preserves actual source binding");
 using var prepared=src.PrepareBoundedTransfer(h,dst,Input(h,nav,arrival),arrival,new(1,0),speed);src.ValidateBoundedTransfer(prepared);
 src.UnbindPlayerConnection(h,lease);var next=src.CommitBoundedTransfer(prepared);
 Check(!src.IsLive(h)&&!dst.IsLive(next),"source revoked and target unpublished");
 CheckCompanion(dst,next);
 var after=dst.Inspect(next);var current=dst.InspectPlayerBacking(next);
 Check(ReferenceEquals(before.RootLifetime,after.RootLifetime)&&ReferenceEquals(before.FifoLifetime,after.FifoLifetime),"same NPC and FIFO");
 Check(next.SourceId==h.SourceId&&current.PlayerAddress==backing.PlayerAddress&&current.PlayerPoolIndex==backing.PlayerPoolIndex&&current.NpcPoolIndex==backing.NpcPoolIndex,"persistent P and NPC identity");
 Check(!ReferenceEquals(current.PlayerLifetime,backing.PlayerLifetime)&&ReferenceEquals(Field(current.PlayerLifetime,"data"),data)&&ReferenceEquals(Field(current.PlayerLifetime,"bytes"),bytes),"new lease wrapper over same data");
 var nextChildren=new[]{"TaskStorage","LocalEvents","SaveEventNode","MissionCells","EventSwitches"}.Select(x=>Field(data,x)).ToArray();
 Check(children.Zip(nextChildren).All(x=>ReferenceEquals(x.First,x.Second)),"actual Player children persist");
 Check(dst.ReadPlayer32(next,current.PlayerAddress+0x178)==npcIndex&&dst.ReadPlayer64(next,current.PlayerAddress+0x180)==npcAddress,"P NPC fields unchanged");
 Reject(()=>mission.Map74401a(mi.MappingAddress,0,0),"old mission view revoked");
 Reject(()=>src.Inspect(h),"old handle cannot traverse same entity");Reject(()=>src.Retire(h),"old handle cannot destroy target");
 var newLease=new object();dst.BindPlayerConnection(next,newLease,(int)uint.Parse(h.Input.CharacterId));dst.Publish(next);prepared.Dispose();
 var now=dst.CaptureTransferReadiness(next);
 Check(!ReferenceEquals(now.BindingLifetime,ready.BindingLifetime)&&now.BindingEpoch.Value==speed,"new actual map binding and speed epoch");
 Check(now.SourceCurrent.Equals(ready.SourceCurrent)&&now.SourceSuccessful.Equals(ready.SourceSuccessful)&&now.SourceFifo.MutationVersion==ready.SourceFifo.MutationVersion,"raw C/S/FIFO untouched");
 Check(dst.CaptureMetric(next).State.Position==arrival&&dst.CaptureMetric(next).State.Lifetime.SelectionEpoch==(ulong)next.Input.SelectionEpoch,"target map state current");
 Check(((IDictionary)Field(ready.BindingLifetime!,"Members")).Count==0,"old map membership removed");
 Reject(()=>reader.Capture(),"old actual source-point reader revoked");
 var newPoint=dst.CreateSourcePointReader(next,targetWorld).Capture();
 Check(newPoint.Metric.State.Position==arrival&&ReferenceEquals(newPoint.ComputedPoint.Location.World,targetWorld),"new actual source-point reader belongs to target world");
 Check(attributes.SequenceEqual(dst.Capture(next).Root.Attributes.OrderBy(x=>x.Key)),"all original attributes including A99 preserved");
 Check(dst.CaptureMetric(next).State.LastAcceptedFrame==priorMetric.LastAcceptedFrame&&dst.CaptureMetric(next).State.LastCommandSequence==priorMetric.LastCommandSequence,"frame and command replay fences retained");
 Check(dst.IsLive(next),"postcommit old plan abort cannot revoke destination");return(next,newLease);
}
WalkToIdle(a,ha,east,b,west);(ha,la)=Transfer(a,ha,la,b,west);(hb,lb)=Transfer(b,hb,lb,a,east);
WalkToIdle(b,ha,west,a,east);(ha,la)=Transfer(b,ha,la,a,east);(hb,lb)=Transfer(a,hb,lb,b,west);
Check(a.IsLive(ha)&&b.IsLive(hb),"both players survive actual two-map round trips");

// Test-only fault injection writes the actual live backing, never a replacement state provider.
void StopCase(byte companion,bool matching,bool unknown,bool c2,bool flag2,bool forced)
{
 using var r=new NewMobileRuntimeRegistry(east,NewMobileAdmissionMode.MetricRepeatedV1,1);
 var (h,lease)=Prepare(r,east,3);
 var entry=((Array)Field(r,"roots")).GetValue(r.Inspect(h).RootSlot)!;
 var entity=Field(entry,"Entity");var authority=Field(entity,"Authority");var state=Field(authority,"state");
 var dataField=state.GetType().GetField("Data",BindingFlags.Instance|BindingFlags.NonPublic)!;
 WalkInitialState Data()=>(WalkInitialState)dataField.GetValue(state)!;
 void SetAttribute(int index,int value){var d=Data();var attrs=new Dictionary<int,int>(d.Attributes){[index]=value};dataField.SetValue(state,d with{Attributes=attrs});}
 var pos=r.CaptureMetric(h).State.Position;MetricPoint? goal=null;
 foreach(var delta in new[]{new MetricPoint(3,0),new(-3,0),new(0,3),new(0,-3)}){var candidate=new MetricPoint(pos.X+delta.X,pos.Z+delta.Z);if(east.ContainsSegment(pos,candidate)){goal=candidate;break;}}
 Check(goal.HasValue,"case route exists");Check(r.EnqueueMetricWalk(h,1,goal!.Value).Accepted,"case walk queued");Step(r,h);
 Check(r.CaptureMetric(h).State.Moving,"case truly moving");
 var p=r.InspectPlayerBacking(h).PlayerLifetime;
 p.GetType().GetMethod("Put8",BindingFlags.Instance|BindingFlags.NonPublic)!.Invoke(p,new object[]{0x5b2c,companion});
 p.GetType().GetMethod("Put32",BindingFlags.Instance|BindingFlags.NonPublic)!.Invoke(p,new object[]{0x5b24,matching?h.SourceId:0u});
 if(unknown)((BitArray)Field(p,"known"))[0x5b2c]=false;
 if(c2)SetAttribute(0xc2,1);
 if(flag2)p.GetType().GetMethod("Put32",BindingFlags.Instance|BindingFlags.NonPublic)!.Invoke(p,new object[]{0x8721c,2u});
 if(forced)SetAttribute(0xa8,2);else Check(r.EnqueueMetricStop(h,1).Accepted,"actual source stop queued");
 if(!forced)Check(r.EnqueueMetricStop(h,1).Accepted,"trailing FIFO command queued");
 var before=Data();var prior=(MetricState)Field(authority,"metric");
 bool active=companion!=255&&unchecked((sbyte)companion)<=3&&matching;
 bool fail=unknown||active||(c2&&flag2);
 clock.ElapsedMilliseconds+=100;var accepted=core.Breathe();
 if(fail)
 {
  bool rejected=false;try{r.ContinueMetric(h,AcceptedCoreFrame.From(accepted,clock.ElapsedMilliseconds));}catch(Exception e)when(e is InvalidOperationException or NotSupportedException){rejected=true;}
  Check(rejected,"unsupported actual branch rejected");Check((bool)Field(entry,"Frozen"),"failed stop freezes entry");
  Check(ReferenceEquals(Field(authority,"metric"),prior),"failed stop does not retire NEW route");
  var after=Data();
  if(c2&&flag2){Check(after.Action140.Value==0&&after.Attributes[0xc2]==0,"setter write retained before missing flag2 business");Check(after.DispatchFlag158.Value==0,"failed setter does not fabricate158");}
  else Check(after.Action140.Value==1,"companion failure before action mutation");
  Reject(()=>r.EnqueueMetricStop(h,1),"frozen entry cannot continue drifting");
 }
 else
 {
  var result=r.ContinueMetric(h,AcceptedCoreFrame.From(accepted,clock.ElapsedMilliseconds));
  Check(!result.Snapshot.State.Moving,"actual leaf and NEW stop committed");
  Check(result.Heartbeat.FullHeartbeatCompleted,$"stop heartbeat completed: {result.Heartbeat.Reason}");
  if(forced)Check(Data().Attributes[0xa8]==2&&r.IsLive(h),"forced A8 remains exactly2 and entry live");
  var after=Data();
  if(forced)Check(after.C==before.C&&after.S==before.S,"forced source stop preserves raw C/S");
  else Check(r.InspectMetricQueue(h).PendingCount==1,"source stop did not clear trailing FIFO/ledger");
  Check(after.Action140.Value==0&&after.Callback148.Value==0x5bc85e&&after.Callback150.Value==0&&after.DispatchFlag158.Value==1,"real action tuple and158");
  Check(after.Attributes[0x99]==before.Attributes[0x99],"source speed preserved");
  if(c2)Check(after.Attributes[0xc2]==0,"actual equalflag C2 setter completed");
  if(forced)
  {
   foreach(int modulus in new[]{9,18,180})
   {
    do {clock.ElapsedMilliseconds+=100;accepted=core.Breathe();}while(accepted.Frame%modulus!=0);
    var periodic=r.ContinueMetric(h,AcceptedCoreFrame.From(accepted,clock.ElapsedMilliseconds));
    Check(periodic.Heartbeat.FullHeartbeatCompleted&&r.IsLive(h),"actual forced-stop owner completes periodic maintenance");
    Check(Data().Attributes[0xa8]==2,"periodic maintenance does not clear A8");
    var plan=periodic.Heartbeat.Maintenance!;
    Check(plan.Trace.Any(x=>x.PC==0x5b0cd0&&x.Value==0),"actual A8 target20 short circuit");
    if(modulus%18==0)
    {
     Check(plan.Trace.Any(x=>x.PC==0x5b0c02&&x.Value==0),"actual signedshift6 does not call command18");
     Check(plan.Trace.Any(x=>x.PC==0x5b2158&&x.Value==0),"actual A8 HP20 short circuit");
    }
    Check(!plan.Effects.Any(x=>x.Target==Jianxia2.Server.GS.HeartbeatMaintenance.MaintenanceTarget.Attribute&&x.Index==0xa8),"no fabricated A8 effect");
   }
  }

 }
}
StopCase(255,false,false,false,false,false);
StopCase(255,false,false,false,false,true);
StopCase(4,true,false,false,false,false);
StopCase(127,true,false,false,false,false);
StopCase(128,true,false,false,false,false);
StopCase(254,true,false,false,false,false);
StopCase(128,false,false,false,false,false);
StopCase(255,false,true,false,false,false);
StopCase(255,false,false,true,false,false);
StopCase(255,false,false,true,true,false);

foreach(int? a8 in new int?[]{1,3,32,128,130,192,-1,int.MinValue,null})
{
 using var r=new NewMobileRuntimeRegistry(east,NewMobileAdmissionMode.MetricRepeatedV1,1);
 var (h,lease)=Prepare(r,east,3);var entry=((Array)Field(r,"roots")).GetValue(r.Inspect(h).RootSlot)!;
 var state=Field(Field(Field(entry,"Entity"),"Authority"),"state");
 var dataField=state.GetType().GetField("Data",BindingFlags.Instance|BindingFlags.NonPublic)!;
 var original=(WalkInitialState)dataField.GetValue(state)!;var attrs=new Dictionary<int,int>(original.Attributes);
 if(a8.HasValue)attrs[0xa8]=a8.Value;else attrs.Remove(0xa8);
 dataField.SetValue(state,original with{Attributes=attrs});clock.ElapsedMilliseconds+=100;var accepted=core.Breathe();
 var refused=r.ContinueMetric(h,AcceptedCoreFrame.From(accepted,clock.ElapsedMilliseconds));
 Check(refused.Heartbeat.Disposition==FiniteHeartbeatDisposition.UnsupportedMaintenance,"other A8 values or unknown rejected exactly");
 Check((bool)Field(entry,"Frozen"),"unsupported A8 freezes actual owner");
 var current=(WalkInitialState)dataField.GetValue(state)!;
 Check(a8.HasValue?current.Attributes[0xa8]==a8.Value:!current.Attributes.ContainsKey(0xa8),"unsupported A8 never cleared or invented");
}
Console.WriteLine($"PASS {checks} actual forced-stop maintenance and source-stop/transfer checks; A8 preserved, all other A8 domains rejected");
sealed class Clock:IFrameClock{public long ElapsedMilliseconds{get;set;}public long WallClockSeconds=>0;}

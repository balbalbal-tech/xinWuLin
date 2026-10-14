using System.Reflection;
using System.Text.Json;
using Jianxia2.MobileMetric;
using Jianxia2.Server.GS.Lifecycle;
using Jianxia2.Server.GS.MobileRegionSampling;
using Jianxia2.Server.GS.WalkDispatch;
using Jianxia2.Server.GS.WalkStep;

// Managed source-model integration, not original GS execution or host/TCP acceptance.
if(args.Length!=1)throw new ArgumentException("Pinned quanzhou navigation.json.gz path required");
var nav=MetricNavigation.Load(args[0]);int checks=0;var traces=new List<object>();
void Check(bool v,string text){checks++;if(!v)throw new Exception(text);}
void Refuse(Action a,string text){bool refused=false;try{a();}catch(InvalidOperationException){refused=true;}Check(refused,text);}
MetricPoint? found=null;
for(int x=20;x<150 && found is null;x++)for(int z=20;z<120 && found is null;z++)
{var p=new MetricPoint(x,z);if(nav.Contains(p)&&new[]{new MetricPoint(x+8,z),new(x,z+8),new(x+8,z+8)}.All(q=>nav.ContainsSegment(p,q)))found=p;}
Check(found.HasValue,"clear pinned navigation domain");var origin=found!.Value;
Fixture New(bool repeated=true)=>new(nav,origin,repeated);
MetricPoint Target(int i)=> (i%3) switch {0=>new(origin.X+7,origin.Z),1=>new(origin.X,origin.Z+7),_=>new(origin.X+6,origin.Z+6)};
void Walk(Fixture f,MetricPoint p)=>Check(f.Registry.EnqueueMetricWalk(f.Handle,1,p).Accepted,"walk admitted");
void Stop(Fixture f)=>Check(f.Registry.EnqueueMetricStop(f.Handle,1).Accepted,"stop admitted including duplicate/idle");
void Validate(Fixture f,NewMobileMetricHeartbeatResult result,int pending)
{
 Check(result.Heartbeat.FullHeartbeatCompleted,"full source heartbeat "+result.Heartbeat.Reason);
 var q=f.Registry.InspectMetricQueue(f.Handle);var raw=f.Registry.Capture(f.Handle);
 Check(q.PendingCount==pending&&raw.Root.QueueCount==pending,"ledger equals actual FIFO");
 Check((raw.Root.Action140.Value==1)==result.Snapshot.State.Moving,"canonical/source pair");
 Check(ReferenceEquals(f.Identity.RootLifetime,f.Registry.Inspect(f.Handle).RootLifetime)&&ReferenceEquals(f.Identity.FifoLifetime,f.Registry.Inspect(f.Handle).FifoLifetime),"single root/FIFO identity");
 Check(result.Snapshot.Resources.Hp==100&&result.Snapshot.Resources.Mp==100,"canonical shared resources");
 traces.Add(new{frame=f.Frame,raw.QueueHeadIndex,raw.QueueMutationVersion,raw.Root.C,raw.Root.D,raw.Root.S,raw.Root.Action140,raw.Root.Idle18C4,q,result.Snapshot.State.Position,result.Events});
}
foreach(bool moving in new[]{false,true})foreach(int n in new[]{3,5})
{
 using var f=New();if(moving){Walk(f,Target(0));Validate(f,f.Next(),0);}
 ulong first=f.Registry.InspectMetricQueue(f.Handle).LastToken+1;
 for(int i=0;i<n;i++)Walk(f,Target(i+1));
 for(int i=0;i<n;i++)
 {
  var before=f.Registry.CaptureMetric(f.Handle).State;var rawBefore=f.Registry.Capture(f.Handle);var result=f.Next();int remaining=n-i-1;Validate(f,result,remaining);
  var q=f.Registry.InspectMetricQueue(f.Handle);Check(q.CurrentToken==first+(ulong)i,"current FIFO head identity even if filtered");
  Check(f.Registry.Capture(f.Handle).QueueMutationVersion==rawBefore.QueueMutationVersion+1,"exactly one actual pop");
  Check(result.Events.Count(e=>e.Kind=="established")== (remaining>1?0:1),"remaining>1 establishment suppression");
  Check(result.Events.Where(e=>e.Kind=="established").All(e=>e.Position==before.Position),"establishment diagnostic before callback movement");
  if(before.Moving||remaining<=1)
  {
   Check(q.RouteToken==q.CurrentToken,"callback uses persistent current route");
   Check(nav.TryPlan(before.Position,Target(i+1),out var route,out _),"expected route");
   Check(MetricAction.TryReplace(before,new(before.Lifetime,before.LastCommandSequence+1,2),route!,false,out var replace,out _),"expected replacement");
   Check(MetricAction.TryAcceptedCallback(replace!.Proposed,new(before.Lifetime,(ulong)f.Frame),out var step,out _),"expected callback");
   Check(result.Snapshot.State.Position==step!.Proposed.Position,"filtered moving callback follows actual head target, never old/latest route");
  }
  else Check(result.Snapshot.State.Position==before.Position&&!result.Snapshot.State.Moving,"idle filtered stays idle");
  Check(MetricPoint.Distance(before.Position,result.Snapshot.State.Position)<=MetricAction.FrameBudget+1e-10,"one budget");
 }
 var current=f.Registry.InspectMetricQueue(f.Handle);var beforeEmpty=f.Registry.CaptureMetric(f.Handle).State;var tail=f.Next();Validate(f,tail,0);Check(f.Registry.InspectMetricQueue(f.Handle).CurrentToken==current.CurrentToken,"current survives empty queue frame");
 Check(MetricAction.TryAcceptedCallback(beforeEmpty,new(beforeEmpty.Lifetime,(ulong)f.Frame),out var expectedEmpty,out _),"expected no-head route continuation");
 Check(tail.Snapshot.State.Position==expectedEmpty!.Proposed.Position&&MetricPoint.Distance(beforeEmpty.Position,tail.Snapshot.State.Position)>0,"no-head frame actually continues persistent route target");
}
foreach(bool stopSixth in new[]{false,true})
{
 using var f=New();for(int i=0;i<5;i++)Walk(f,Target(i));var before=f.Registry.Capture(f.Handle);var q=f.Registry.InspectMetricQueue(f.Handle);
 var refusal=stopSixth?f.Registry.EnqueueMetricStop(f.Handle,1):f.Registry.EnqueueMetricWalk(f.Handle,1,Target(0));
 Check(!refusal.Accepted&&refusal.Code=="metric_fifo_full","sixth walk/stop returns explicit failure");
 Check(f.Registry.InspectMetricQueue(f.Handle)==q,"sixth leaves token/current/ledger unchanged");Check(!f.Registry.IsLive(f.Handle),"refusal freezes immediately");
 Refuse(()=>f.Next(),"frozen cannot heartbeat");Refuse(()=>f.Registry.EnqueueMetricStop(f.Handle,1),"buffered input cannot continue");
 var owner=f.Owner;var after=owner.Snapshot();Check(after.QueueMutationVersion==before.QueueMutationVersion&&after.QueueHeadIndex==before.QueueHeadIndex,"refusal/no later callback does not pop");
}
foreach(int[] sequence in new[]{new[]{1,2},new[]{2,1},new[]{2,1,2},new[]{1,2,1,2},new[]{1,1,1}})
{
 using var f=New();foreach(int k in sequence){if(k==1)Stop(f);else Walk(f,Target(1));}
 for(int i=0;i<sequence.Length;i++){var r=f.Next();Validate(f,r,sequence.Length-i-1);Check(f.Registry.Capture(f.Handle).Root.C.Value.KindAt0x00==sequence[i],"ordered stop/walk");if(sequence[i]==1)Check(!r.Snapshot.State.Moving&&f.Registry.Capture(f.Handle).Root.Idle18C4.Value==1,"command1 idle callback increments reset counter to1");}
}
// Test-only attribute injection changes the single bridged source Data; no production mutator added.
foreach(bool includeStop in new[]{false,true})
using(var f=New())
{
 Walk(f,Target(0));f.Next();for(int i=0;i<5;i++){if(includeStop&&i==3)Stop(f);else Walk(f,Target(i+1));}
 for(int i=0;i<8;i++)f.ForceStopBoundary();Check(!f.Registry.CaptureMetric(f.Handle).State.Moving,"test-only selected callback forced-stop boundary");
 ulong token=f.Registry.InspectMetricQueue(f.Handle).LastToken;Check(f.Registry.InspectMetricQueue(f.Handle).ExecutionSequence>token,"forced execution ordinal exceeds every pending FIFO identity");
 for(int i=4;i>=0;i--)Validate(f,f.Next(),i);
 Check(f.Registry.CaptureMetric(f.Handle).State.Moving&&f.Registry.InspectMetricQueue(f.Handle).LastToken==token,"forced stop does not poison or renumber queued tokens");
}
using(var f=New())
{
 Walk(f,Target(0));f.Next();for(int i=0;i<3;i++)Walk(f,Target(i));f.Attribute(0xa8,2);var r=f.Next();
 Check(!r.Heartbeat.FullHeartbeatCompleted&&!r.Snapshot.State.Moving&&!f.Registry.IsLive(f.Handle),"A8 source forced stop executes, then existing maintenance profile freezes");
 Check(f.Registry.InspectMetricQueue(f.Handle).PendingCount==2,"A8 maintenance failure preserves unconsumed FIFO");Refuse(()=>f.Next(),"A8 off-profile frame cannot replay");
}
using(var f=New())
{
 Walk(f,Target(0));f.Next();Walk(f,Target(1));f.Attribute(0x99,0);var r=f.Next();Validate(f,r,0);
 Check(!r.Events.Any(e=>e.Kind=="established")&&r.Snapshot.State.Moving,"speed prelude failure keeps selected walk without establish");Check(f.Registry.InspectMetricQueue(f.Handle).RouteToken==f.Registry.InspectMetricQueue(f.Handle).CurrentToken,"speed failure callback retargets current");
}
using(var f=New())
{
 Walk(f,Target(0));f.Next();Walk(f,Target(1));f.Attribute(0x177,1);var r=f.Next();Check(!r.Heartbeat.FullHeartbeatCompleted&&!f.Registry.IsLive(f.Handle),"unsupported prelude commits prefix then freezes");Check(f.Registry.InspectMetricQueue(f.Handle).PendingCount==0,"unsupported after-pop not replayed");Refuse(()=>f.Next(),"unsupported cannot retry");
}
using(var f=New())
{
 Walk(f,origin);var r=f.Next();Validate(f,r,0);Check(!r.Snapshot.State.Moving&&r.Snapshot.State.Position==origin,"zero target terminal");Stop(f);Stop(f);Validate(f,f.Next(),1);Validate(f,f.Next(),0);
 Walk(f,Target(0));f.Next();var p=f.Registry.CaptureMetric(f.Handle).State.Position;Walk(f,p);var same=f.Next();Validate(f,same,0);Check(MetricPoint.Distance(p,same.Snapshot.State.Position)<MetricNavigation.TargetQuantizationBound,"same position replacement retains wire quantization policy");
}
foreach(string corrupt in new[]{"missing","marker","kind"})
{
 using var f=New();Walk(f,Target(0));f.Next();
 if(corrupt=="missing")Fixture.Set(f.Owner,"metricCurrent",null);else {var d=f.Data;var raw=d.C.Value;raw=corrupt=="marker"?raw with {OperandAt0x10=0}:raw with {KindAt0x00=1};f.Data=d with {C=Known<Jianxia2.Server.GS.Actors.Recovered_RawNpcCommand>.Of(raw)};}
 Refuse(()=>f.Next(),"bad persistent metadata freezes "+corrupt);Check(!f.Registry.IsLive(f.Handle),"bad metadata frozen");
}
using(var f=New())
{
 Walk(f,Target(0));f.Next();var frame=f.Frame;Refuse(()=>f.Registry.ContinueMetric(f.Handle,AcceptedCoreFrame.From(new(true,frame),0)),"frame replay refused");Walk(f,Target(1));f.Registry.Retire(f.Handle);Refuse(()=>f.Registry.EnqueueMetricStop(f.Handle,1),"retired handle refused");
 var h=f.Prepare();f.Registry.Publish(h);Check(f.Registry.InspectMetricQueue(h).PendingCount==0&&f.Registry.InspectMetricQueue(h).CurrentToken is null&&!f.Registry.CaptureMetric(h).State.Moving,"reselect fresh queue/current idle");
}
foreach(bool epoch in new[]{false,true})
{
 using var f=New();var before=f.Registry.Capture(f.Handle);
 var refused=f.Registry.EnqueueMetricWalk(f.Handle,epoch?2u:1u,epoch?Target(0):new(double.NaN,0));
 Check(!refused.Accepted&&!f.Registry.IsLive(f.Handle),"bad epoch/nonfinite admission freezes repeated");
 Check(f.Owner.Snapshot().QueueMutationVersion==before.QueueMutationVersion&&f.Registry.InspectMetricQueue(f.Handle).LastToken==0,"bad admission no queue/token write");
}
using(var f=New(false))
{
 Check(f.Registry.Mode==NewMobileAdmissionMode.MetricV1,"default remains onepath");Walk(f,Target(0));f.Next();Check(!f.Registry.EnqueueMetricWalk(f.Handle,1,Target(1)).Accepted&&f.Registry.IsLive(f.Handle),"onepath overlap still refused without repeated freeze policy");
 var s=f.Registry.CaptureMetric(f.Handle).State;nav.TryPlan(s.Position,Target(1),out var route,out _);Check(!MetricAction.TryEstablish(s,new(s.Lifetime,2,2),route!,out _,out _),"old planner establish overlap unchanged");
}
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",checks,scope="isolated managed repeated authority; no TCP/save/wire acceptance claims",traces}));

sealed class Fixture:IDisposable
{
 public readonly NewMobileRuntimeRegistry Registry;public NewMobileRuntimeHandle Handle;public readonly NewMobileRuntimeInspection Identity;readonly MetricPoint origin;readonly Clock clock=new();readonly KCoreServerShell core;public long Frame=>core.Frame;
 public Fixture(MetricNavigation nav,MetricPoint origin,bool repeated){this.origin=origin;Registry=repeated?new(nav,NewMobileAdmissionMode.MetricRepeatedV1):new(nav);Handle=Prepare();Registry.Publish(Handle);Identity=Registry.Inspect(Handle);core=new(clock,new KSubWorldSet(Array.Empty<WorldLoop>()));core.Init();}
 public NewMobileRuntimeHandle Prepare(){MetricProjection.TryBusinessMirror(origin,out var m);return Registry.PrepareMetric(new("test","1",1,"peer",1,100,100,m.XQ16,m.YQ16),origin,new(0,1),1,new(100,100,100,100,100,100));}
 public NewMobileMetricHeartbeatResult Next(){clock.ElapsedMilliseconds+=100;var accepted=core.Breathe();if(!accepted.Advanced)throw new Exception("test frame must accept");return Registry.ContinueMetric(Handle,AcceptedCoreFrame.From(accepted,clock.ElapsedMilliseconds));}
 public static object Read(object o,string f)=>o.GetType().GetField(f,BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic)!.GetValue(o)!;
 public static void Set(object o,string f,object? v)=>o.GetType().GetField(f,BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic)!.SetValue(o,v);
 public FiniteWalkAuthority Owner=>(FiniteWalkAuthority)Read(((Array)Read(Registry,"roots")).GetValue(1)!,"Authority");
 object State=>Read(Owner,"state");public WalkInitialState Data{get=>(WalkInitialState)Read(State,"Data");set=>Set(State,"Data",value);}
 public void Attribute(int index,int value){var d=Data;var a=new Dictionary<int,int>(d.Attributes){[index]=value};Data=d with {Attributes=a};}
 // Explicit lower-boundary test only: never claim full heartbeat acceptance for injected A8.
 public void ForceStopBoundary()
 {
  var owner=Owner;var state=State;var adapter=Read(owner,"metricAdapter");var visit=new object();
  var gate=state.GetType().GetProperty("Gate",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(state)!;
  clock.ElapsedMilliseconds+=100;var frame=AcceptedCoreFrame.From(core.Breathe(),clock.ElapsedMilliseconds);
  lock(gate)
  {
   owner.GetType().GetMethod("ReserveMetricFrame",BindingFlags.Instance|BindingFlags.NonPublic)!.Invoke(owner,new object[]{frame});Set(owner,"busy",true);Set(state,"Visiting",true);
   try{adapter.GetType().GetMethod("ApplyForcedStop")!.Invoke(adapter,new object[]{state,visit,(Action<string>)(_=>{})});}
   finally{adapter.GetType().GetMethod("EndVisit")!.Invoke(adapter,new[]{state,visit});Set(state,"Visiting",false);Set(owner,"busy",false);Set(owner,"metricFrame",null);}
  }
 }
 public void Dispose()=>Registry.Dispose();
 sealed class Clock:IFrameClock{public long ElapsedMilliseconds{get;set;}public long WallClockSeconds=>0;}
}

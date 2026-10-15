using Jianxia2.Shared;
using Jianxia2.MobileMetric;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Server.GS.MobileRegionSampling;
using Jianxia2.Server.GS.Lifecycle;
int checks=0;
void Check(bool x,string m){if(!x)throw new Exception(m);checks++;}
var clock=new Clock();var core=new KCoreServerShell(clock,new KSubWorldSet(Array.Empty<WorldLoop>()));core.Init();
AcceptedCoreFrame Frame(){clock.ElapsedMilliseconds+=100;return AcceptedCoreFrame.From(core.Breathe(),clock.ElapsedMilliseconds);}
foreach(int kind in new[]{0,1,5})foreach(int flags in new[]{0,1,0x200,0x201})
{
 int reads=0,sends=0;bool updating=false,rejected=false;
 var subject=new StableSourceSubject(77,kind,()=>{Check(!updating,"no sampling-reader reentry during notification");reads++;return new(flags,0,0,0,0,new(1,1,0,0,100));});
 var sampler=new StableCurrentRegionSampler(0,0,0,1,0,new[]{subject},new[]{new SourceReceiver(1,77,1,false)});
 sampler.Visit(Frame(),_=>{},(s,f)=>{updating=true;try{sampler.VisitPlayerCommandReceivers(s,flags,_=>sends++);}catch(InvalidOperationException){rejected=true;}finally{updating=false;}});
 Check(reads==1,"only existing visit sampling read");Check(rejected==((flags&0x200)==0),"Player source flag independent of kind");Check(sends==((flags&0x200)!=0?1:0),"qualified receiver exactly once");
}
var nav=MetricNavigation.Load(args[0],MobileMapDefinition.Resolve(25,true));var point=new MetricPoint(nav.Map.SpawnX,nav.Map.SpawnZ);
MetricProjection.TryBusinessMirror(point,nav.Map,out var mirror);
var target=new[]{new MetricPoint(point.X+1,point.Z),new MetricPoint(point.X-1,point.Z)}.First(p=>nav.ContainsSegment(point,p));
using(var pool=new NewMobileRuntimeRegistry.SharedPlayerPool(1))using(var r=pool.CreateRegistry(nav,1))
{
 var h=r.PrepareMetric(new("account","1",1,"player",1,77,100,mirror.XQ16,mirror.YQ16),point,new(1,0),1,new(77,100,31,100,12,100));r.BindPlayerConnection(h,new object(),1);r.Publish(h);
 Check(r.EnqueueMetricWalk(h,1,target).Accepted,"actual queued walk accepted");int notifications=0;
 for(int i=0;i<32&&notifications==0;i++)
 {
  var result=r.ContinueMetric(h,Frame(),(kind,snapshot)=>{notifications++;Check(kind==2,"actual walk dispatch callback");Check((snapshot.HeldRootFlagsAt138&0x200)!=0,"actual event held-root Player flag captured");Check(!snapshot.State.Moving||snapshot.State.Position==point,"snapshot before movement action");});
  Check(result.Heartbeat.FullHeartbeatCompleted,"actual core heartbeat completes");
 }
 Check(notifications==1,"one real established notification");Check((r.CaptureMetric(h).HeldRootFlagsAt138&0x200)!=0,"ordinary capture preserves held flag");r.Retire(h);
}
Console.WriteLine($"PASS {checks} player-notification flag checks");
sealed class Clock:IFrameClock{public long ElapsedMilliseconds{get;set;}public long WallClockSeconds=>0;}

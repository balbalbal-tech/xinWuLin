using System.Reflection;
using Jianxia2.Shared;
using Jianxia2.MobileMetric;
using Jianxia2.Server.GS.Actors;
using Jianxia2.Server.GS.WalkDispatch;
using Jianxia2.Server.GS.WalkStep;
int checks=0;
void Check(bool condition,string label){if(!condition)throw new Exception(label);checks++;}
object Field(object o,string name)=>o.GetType().GetField(name,BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic)!.GetValue(o)!;
var nav=MetricNavigation.Load(args[0],MobileMapDefinition.Resolve(25,true));var point=new MetricPoint(nav.Map.SpawnX,nav.Map.SpawnZ);MetricProjection.TryBusinessMirror(point,nav.Map,out var mirror);
void Run(bool bound,int failAt=0,bool prefixRefusal=false,bool fill=false,bool legacyMode=false)
{
 int calls=0;bool active=false;
 uint ReadFrame(){if(!active)return 5;calls++;if(calls==failAt)throw new InvalidOperationException("clock_failure_"+failAt);return checked((uint)(40+calls));}
 using var pool=new NewMobileRuntimeRegistry.SharedPlayerPool(1);using var r=legacyMode?new NewMobileRuntimeRegistry(nav,NewMobileAdmissionMode.MetricV1,1,bound?ReadFrame:null):pool.CreateRegistry(nav,1,bound?ReadFrame:null);
 Check(r.HasQueuedSourceSuffixProvider==bound,"explicit bound/not-bound capability");
 var h=r.PrepareMetric(new("account","1",1,"player",1,77,100,mirror.XQ16,mirror.YQ16),point,new(1,0),1,new(77,100,31,100,12,100));
 r.BindPlayerConnection(h,new object(),1);r.Publish(h);
 var root=(Recovered_NpcFreshConstruction)r.InspectPlayerBacking(h).NpcLifetime;
 var state=(WalkState)Field(Field(root,"currentAuthority"),"state");var dataField=typeof(WalkState).GetField("Data",BindingFlags.Instance|BindingFlags.NonPublic)!;
 var original=(WalkInitialState)dataField.GetValue(state)!;
 dataField.SetValue(state,original with{Flags1448=Known<int>.Of(prefixRefusal?0x180000:0x80000)});
 uint oldD8=root.ReadKnownDword(0x18d8),oldE4=root.ReadKnownDword(0x18e4);var before=state.Queue.Capture();active=true;
 if(failAt!=0)
 {
  bool failed=false;try{if(legacyMode){var target=new[]{new MetricPoint(point.X+1,point.Z),new MetricPoint(point.X-1,point.Z)}.First(p=>nav.ContainsSegment(point,p));r.EnqueueMetricWalk(h,1,target);}else r.EnqueueMetricStop(h,1);}catch(InvalidOperationException e)when(e.Message=="clock_failure_"+failAt){failed=true;}
  Check(failed&&calls==failAt,"fresh clock failure propagated at exact read");
  var after=state.Queue.Capture();var ledger=r.InspectMetricQueue(h);
  Check(after.Count==1&&after.MutationVersion==before.MutationVersion+1&&ledger.PendingCount==1&&ledger.LastToken==1,"post-enqueue failure retains actual FIFO and ledger/token");
  Check(root.ReadKnownDword(0x1448)==0,"Player bit80000 clear retained before failed clock");
  Check(root.ReadKnownDword(0x18d8)==(failAt==1?oldD8:41)&&root.ReadKnownDword(0x18e4)==oldE4,"failure retains only preceding stamp writes");
  bool frozen=false;try{r.InspectPlayerBacking(h);}catch(InvalidOperationException){frozen=true;}Check(frozen,"Registry frozen after post-store exception");
  bool inputRejected=false;try{r.EnqueueMetricStop(h,1);}catch(InvalidOperationException){inputRejected=true;}Check(inputRejected&&calls==failAt,"next input rejected without further suffix reads");
 }
 else
 {
  var result=r.EnqueueMetricStop(h,1);
  if(prefixRefusal)
  {
   Check(!result.Accepted&&!result.SourceSuffixExecuted&&calls==0,"source prefix refusal does not execute suffix");
   Check(state.Queue.Capture().MutationVersion==before.MutationVersion&&root.ReadKnownDword(0x1448)==0x180000&&root.ReadKnownDword(0x18d8)==oldD8&&root.ReadKnownDword(0x18e4)==oldE4,"prefix refusal preserves queue and all suffix fields");
  }
  else
  {
   Check(result.Accepted&&result.SourceSuffixExecuted==bound,"actual execution result distinct from legacy compatibility acceptance");
   Check(calls==(bound?2:0),"two fresh source reads only when bound");
   Check(root.ReadKnownDword(0x18d8)==(bound?41:oldD8)&&root.ReadKnownDword(0x18e4)==(bound?42:oldE4),"actual root exact D8 then E4 stamps");
   Check(root.ReadKnownDword(0x1448)==(bound?0u:0x80000u),"actual Player clear only when suffix ran");
   if(fill)
   {
    for(int i=1;i<5;i++)Check(r.EnqueueMetricStop(h,1).SourceSuffixExecuted,"remaining actual slots have suffix");
    int priorCalls=calls;var full=state.Queue.Capture();var resultFull=r.EnqueueMetricStop(h,1);
    Check(!resultFull.Accepted&&!resultFull.SourceSuffixExecuted&&resultFull.Code=="metric_fifo_full"&&calls==priorCalls,"full FIFO never calls source clock");
    Check(full.MutationVersion==state.Queue.MutationVersion&&state.Queue.Count==5,"full FIFO preserves stored prefix");
   }
  }
 }
 r.Retire(h);
}
Run(true,1,legacyMode:true);Run(false);Run(true);Run(true,1);Run(true,2);Run(true,prefixRefusal:true);Run(true,fill:true);
// Pure recovered suffix non-Player path must never read or write1448.
var memory=new NonPlayerMemory();int reads=0;new Recovered_QueuedCommandSuffix(memory,()=>checked((uint)++reads)).RunAfterSuccessfulStore(0);
Check(reads==2&&memory.D8==1&&memory.E4==2,"nonPlayer retains two fresh writes without Player flags access");
Console.WriteLine($"PASS {checks} actual queued source suffix checks");
sealed class NonPlayerMemory:IExternal_QueuedCommandSuffixMemory
{
 public uint D8,E4;
 public uint Read32(ulong address)=>address==0x138?0u:throw new Exception("nonplayer read unexpected");
 public void Write32(ulong address,uint value){if(address==0x18d8)D8=value;else if(address==0x18e4)E4=value;else throw new Exception("nonplayer write unexpected");}
}

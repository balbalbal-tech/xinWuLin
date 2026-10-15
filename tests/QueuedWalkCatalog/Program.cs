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
void Scenario(Known<int> flags,Known<int> action,string? rejection,bool stop,int? a8=0,int? c1=0,uint playerFlags=0,int? type=null,bool checkHeartbeat=false,int? skill=0)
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
 var attrs=new Dictionary<int,int>(data.Attributes);
 if(a8 is {} av)attrs[0xa8]=av;else attrs.Remove(0xa8);
 if(c1 is {} cv)attrs[0xc1]=cv;else attrs.Remove(0xc1);
 dataField.SetValue(state,data with{Flags1448=flags,Action140=action,Attributes=attrs,Kind15C=type is {} t?Known<int>.Of(t):data.Kind15C});
 // Change only the held root's actual current WORD using its existing private store.
 var write=typeof(Recovered_NpcFreshConstruction).GetMethod("WriteCurrent",BindingFlags.Instance|BindingFlags.NonPublic)!;
 for(int i=0;i<2;i++)write.Invoke(root,new object[]{0x1388+i,new Recovered_NpcCurrentByte(0x1388+i,skill.HasValue,skill.HasValue?unchecked((byte)(skill.Value>>(8*i))):null,null,null)});
 var actualPlayer=r.InspectPlayerBacking(h).PlayerLifetime;
 actualPlayer.GetType().GetMethod("Put32",BindingFlags.Instance|BindingFlags.NonPublic)!.Invoke(actualPlayer,new object[]{0x8720c,playerFlags});
 Check(root.CopyCurrentRange(0x1360,1)[0].IsKnown,"byte1360 source initialized known");
 Check(data.Flags138.IsKnown&&(data.Flags138.Value&0x200)!=0,"actual Player classification initialized");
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
  if(!checkHeartbeat&&!stop&&skill==0&&type is null&&playerFlags==0&&action.Value==0&&a8==0)
  {
   write.Invoke(root,new object[]{0x1388,new Recovered_NpcCurrentByte(0x1388,true,151,null,null)});
   dataField.SetValue(state,((WalkInitialState)dataField.GetValue(state)!) with{Action140=Known<int>.Of(15)});
   var stale=r.EnqueueMetricWalk(h,1,target);
   Check(!stale.Accepted&&stale.Code=="source_5ad343_type14_action","skill and action read are current on repeated admission");
   Check(r.InspectMetricQueue(h)==next&&state.Queue.MutationVersion==after.MutationVersion,"type14 refusal retains already queued item");
  }
  if(checkHeartbeat)
  {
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
 }
 r.Retire(h);
}
foreach(bool stop in new[]{false,true})
{
 Scenario(Known<int>.Of(0x100000),default,"source_5aca8d_command_blocked",stop,null,null);
 Scenario(Known<int>.Of(0),Known<int>.Of(0),"source_5ace20_player1000",stop,null,null,0x1000);
 Scenario(Known<int>.Of(0),Known<int>.Of(0),"source_5ace66_A8_mode2",stop,128,null);
 Scenario(Known<int>.Of(0),Known<int>.Of(0),"source_5aceb7_C1_bit8",stop,0,8);
 Scenario(Known<int>.Of(0),Known<int>.Of(0),"source_5acf0f_A8_mode1or3",stop,64);
 Scenario(Known<int>.Of(0),Known<int>.Of(0),"source_5acf0f_A8_mode1or3",stop,192);
 Scenario(Known<int>.Of(0),Known<int>.Of(0),"metric_queued_prefix_unknown_A8",stop,null);
 Scenario(Known<int>.Of(0),Known<int>.Of(0),"metric_queued_prefix_unknown_C1",stop,0,null);
 Scenario(Known<int>.Of(0),Known<int>.Of(20),"source_5acf44_action20",stop);
 Scenario(Known<int>.Of(0),Known<int>.Of(0),null,stop,checkHeartbeat:true);
 Scenario(Known<int>.Of(0),Known<int>.Of(1),"source_5acb23_player40000",stop,playerFlags:0x40000);
}
Scenario(Known<int>.Of(0),Known<int>.Of(23),"source_5acf7e_action23_stop",true,playerFlags:0x40000);
Scenario(Known<int>.Of(0),Known<int>.Of(23),"source_5acb23_player40000",false,playerFlags:0x40000);
Scenario(Known<int>.Of(0),Known<int>.Of(0),"source_5ad2da_type3_walk",false,type:3);
Scenario(Known<int>.Of(0),Known<int>.Of(0),"source_5ad390_A8_bit2",false,a8:2); // restored kind2 tail now rejects
Scenario(Known<int>.Of(0),Known<int>.Of(0),null,false,a8:-64); // signed shift, not unsigned mode
Scenario(Known<int>.Of(0x400000),Known<int>.Of(0),"source_5ad390_flag400000",false);
Scenario(Known<int>.Of(0x400000),Known<int>.Of(0),"source_5ad390_A8_bit2",false,a8:2,playerFlags:0x40000);
Scenario(Known<int>.Of(0),Known<int>.Of(14),null,false);
Scenario(Known<int>.Of(0),Known<int>.Of(15),null,false);
Scenario(Known<int>.Of(0),Known<int>.Of(16),null,false);
Scenario(Known<int>.Of(0),Known<int>.Of(0),"metric_queued_skill_unknown_1388",false,skill:null);
Scenario(Known<int>.Of(0),Known<int>.Of(0),null,false);
foreach(int id in new[]{1,14,32767,32768,65535})
 Scenario(Known<int>.Of(0),Known<int>.Of(0),"source_5acb23_player40000",false,skill:id,playerFlags:0x40000);
Scenario(Known<int>.Of(0),Known<int>.Of(0),"source_5ad2da_type3_walk",false,type:3,skill:null);
Scenario(Known<int>.Of(0),Known<int>.Of(0),"metric_queued_walk_unknown_subworld74",false,type:5);
Scenario(Known<int>.Of(0),Known<int>.Of(0),null,true,skill:null);
Scenario(Known<int>.Of(0),Known<int>.Of(23),null,false,skill:null);
foreach(int action in new[]{14,15,16})
{
 Scenario(Known<int>.Of(0x400000),Known<int>.Of(action),"source_5ad343_type14_action",false,skill:151,a8:2,playerFlags:0x40000);
 Scenario(Known<int>.Of(0),Known<int>.Of(action),null,false,skill:1);
}
Scenario(Known<int>.Of(0),Known<int>.Of(0),null,false,skill:151);
Scenario(Known<int>.Of(0),Known<int>.Of(0),null,false,skill:65535);
Scenario(Known<int>.Of(0),Known<int>.Of(0),null,false,skill:32768);
Scenario(Known<int>.Of(0),Known<int>.Of(0),null,false,skill:30220);
Scenario(Known<int>.Of(0),Known<int>.Of(0),null,false,skill:1,checkHeartbeat:true);
var catalogType=typeof(FiniteWalkAuthority).Assembly.GetType("Jianxia2.Server.GS.WalkStep.NewActualSkillTypeCatalog")!;
var catalog=catalogType.GetProperty("Fixed",BindingFlags.Static|BindingFlags.NonPublic)!.GetValue(null)!;
var lookup=catalogType.GetMethod("Lookup",BindingFlags.Instance|BindingFlags.NonPublic)!;
var signedProjection=new byte[65536];
for(int i=short.MinValue;i<=short.MaxValue;i++)signedProjection[i-short.MinValue]=unchecked((byte)(int)lookup.Invoke(catalog,new object[]{(short)i})!);
Check(Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(signedProjection)).Equals("189abec673aae6025b3e6c65321cf807bee6de1a193907b6dcba1032c49011df",StringComparison.OrdinalIgnoreCase),"all 65536 signed WORD lookups match independently projected original table");
var domainType=typeof(FiniteWalkAuthority).Assembly.GetType("Jianxia2.Server.GS.WalkStep.NewFixedSkillTypeDomain")!;
var rootIdentity=new object();var authorityIdentity=new object();
var domain=Activator.CreateInstance(domainType,BindingFlags.Instance|BindingFlags.NonPublic,null,new object[]{rootIdentity,authorityIdentity},null)!;
var query=domainType.GetMethod("TryLookup",BindingFlags.Instance|BindingFlags.NonPublic)!;
Check(!(bool)query.Invoke(domain,new object[]{new object(),authorityIdentity,(short)151,0})!,"foreign root cannot use catalog capability");
Check(!(bool)query.Invoke(domain,new object[]{rootIdentity,new object(),(short)151,0})!,"foreign authority cannot use catalog capability");
object[] exact={rootIdentity,authorityIdentity,(short)151,0};
Check((bool)query.Invoke(domain,exact)!&&(int)exact[3]==14,"exact binding exposes actual type14");
Console.WriteLine($"PASS {checks} actual catalog and queued guard checks (includes exhaustive 65536 signed IDs)");

sealed class Clock:IFrameClock{public long ElapsedMilliseconds{get;set;}public long WallClockSeconds=>0;}

using Jianxia2.BusinessHost;
using Jianxia2.BusinessScripts;
using Jianxia2.MobileMetric;
using Jianxia2.Server.GS.WalkStep;
int checks=0;
void Check(bool ok,string why){if(!ok)throw new Exception(why);checks++;}
void Reject(Action a,string why){try{a();}catch(Exception e)when(e is InvalidOperationException or ObjectDisposedException){checks++;return;}throw new Exception(why);}
var nav=MetricNavigation.Load(args[0]);
using var registry=new NewMobileRuntimeRegistry(nav,NewMobileAdmissionMode.MetricRepeatedV1,1,()=>7);
NewMobileRuntimeHandle Prepare(uint id)
{
 var p=new MetricPoint(MetricProjection.AnchorX,MetricProjection.AnchorZ);if(!MetricProjection.TryBusinessMirror(p,out var m))throw new Exception();
 return registry.PrepareMetric(new("a"+id,id.ToString(),1,"p"+id,id,100,100,m.XQ16,m.YQ16),p,new(1,0),id,new(100,100,100,100,100,100));
}
using var definitions=new PlayerEventDefinitions(args[1],()=>1234);
var h=Prepare(1);var info=registry.InspectPlayerEventSwitches(h);
Check(!info.Initialized&&info.Length==0&&info.CellsAddress==0,"ctor only empty vector");
for(ulong offset=0;offset<24;offset+=8)Check(registry.ReadPlayer64(h,info.VectorAddress+offset)==0,"three actual empty pointers");
Reject(()=>registry.ReadPlayerEventSwitch(h,"event_kill_npc"),"uninitialized not fake0");
var bridge=new NewMobilePlayerEventSwitchBridge(registry,h,definitions);bridge.InitializeAtD6e97a();
info=registry.InspectPlayerEventSwitches(h);Check(info.Initialized&&info.Length==2,"actual current Lua switch count");
Check(registry.ReadPlayer64(h,info.VectorAddress)==info.CellsAddress&&registry.ReadPlayer64(h,info.VectorAddress+8)==info.CellsAddress+2,"vector same Player header");
Check(registry.ReadPlayer32(h,info.PlayerAddress+0x92e58)==uint.MaxValue,"source last tick reset");
foreach(var d in definitions.Inspect().Where(x=>x.PlayerSwitchIndex is not null))Check(bridge.Read(d.Name)==0,"explicit init default by actual dynamic name");
Check(bridge.Read("event_player_tick_minute")==-1,"known nonswitch distinct from disabled");
Reject(()=>bridge.Read("event_player_tick"),"undefined not fake0");
Check(bridge.Increment("event_kill_npc")==1&&bridge.Read("event_player_taskvalue_change")==0,"independent actual name binding");
for(int i=0;i<260;i++)bridge.Increment("event_kill_npc");Check(bridge.Read("event_kill_npc")==255,"increment saturates");
for(int i=0;i<260;i++)bridge.Decrement("event_kill_npc");Check(bridge.Read("event_kill_npc")==0,"decrement saturates");
Reject(()=>bridge.InitializeAtD6e97a(),"no accidental reset via repeated bind");
registry.Retire(h);var next=Prepare(2);var newInfo=registry.InspectPlayerEventSwitches(next);
Check(newInfo.PlayerAddress==info.PlayerAddress&&!newInfo.Initialized,"address reused without initialized state leakage");
Reject(()=>bridge.Increment("event_kill_npc"),"stale wrapper rejects");
var current=new NewMobilePlayerEventSwitchBridge(registry,next,definitions);current.InitializeAtD6e97a();
definitions.Dispose();Reject(()=>current.Read("event_kill_npc"),"disposed definitions owner rejects");
Console.WriteLine($"PASS {checks} actual Lua definitions / same Player switch checks; no watcher dispatch");

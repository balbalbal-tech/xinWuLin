using Jianxia2.Server.GS.EventCenterCalendar;
using Jianxia2.BusinessScripts;
int checks=0;
void Check(bool x){if(!x)throw new Exception($"check {checks+1}");++checks;}
void Throws<T>(Action a)where T:Exception{try{a();}catch(T){++checks;return;}throw new Exception("missing rejection");}
var p=new Recovered_EventCalendarProcessState();var d=new Dispatch();var t=new Tm();var o=new Recovered_EventCenterCalendar(p,d);
Check(p.Inspect()==(-1,-1,-1)&&o.Inspect()==(0u,0u,0u));
Throws<NotSupportedException>(()=>o.AdvanceAtD6ec8a(t));
Check(t.Reads.Count==0&&p.Inspect()==(-1,-1,-1));
d.Ready=true;o.AdvanceAtD6ec8a(t);
Check(d.Events.Select(x=>x.Name).SequenceEqual(new[]{"event_server_tick","event_server_time","event_server_new_day","event_server_new_week","event_server_new_month","event_server_new_year"}));
Check(o.Inspect()==(0u,20240101u,1u));
Check(d.Events[^3].Args[0]==202401&&d.Events[^2].Args[0]==202401&&d.Events[^1].Args[0]==2024);
Check(t.Reads.Count(x=>x==28)==2);
int n=d.Events.Count;o.AdvanceAtD6ec8a(t);Check(d.Events.Count==n&&o.Inspect().TickChanges==1);
t.Values[0]=1;d.Fail="event_server_tick";
Throws<InvalidOperationException>(()=>o.AdvanceAtD6ec8a(t));
Check(p.Inspect().Second==1&&o.Inspect().TickChanges==2&&o.Inspect().Time==0);
d.Fail=null;o.AdvanceAtD6ec8a(t);Check(o.Inspect().TickChanges==2); // already committed second, no retry
// Mutate original tm after first callback; later reads must observe the same mutable view.
t.Values[0]=2;d.AfterTick=()=>{t.Values[1]=7;t.Values[2]=9;};o.AdvanceAtD6ec8a(t);
Check(o.Inspect().Time==90702&&d.Events[^1].Name=="event_server_time"&&d.Events[^1].Args.SequenceEqual(new[]{9,7}));
d.AfterTick=null;
var p2=new Recovered_EventCalendarProcessState();var d2=new Dispatch{Ready=true};var t2=new Tm();t2.Values[2]=12;
var o2=new Recovered_EventCenterCalendar(p2,d2);
for(int i=0;i<3600;++i){t2.Values[0]=i%60;o2.AdvanceAtD6ec8a(t2);}
Check(o2.Inspect().TickChanges==3600);
Check(d2.Events.Count(x=>x.Name=="event_server_tick_minute")==60);
Check(d2.Events.Count(x=>x.Name=="event_server_tick_hour")==1);
Check(!d2.Events.Any(x=>x.Name=="event_server_new_day"));
Check(d2.Events[^3].Name=="event_server_tick"&&d2.Events[^2].Name=="event_server_tick_minute"&&d2.Events[^1].Name=="event_server_tick_hour");
// A second singleton-view wrapper shares process statics but not instance counters.
var o3=new Recovered_EventCenterCalendar(p2,d2);o3.AdvanceAtD6ec8a(t2);Check(o3.Inspect().TickChanges==0);
// Actual original definitions VM IDs; isolated timer sequence uses a recording dispatcher.
using var definitions = new PlayerEventDefinitions(args.Single(), () => TimeProvider.System.GetUtcNow().ToUnixTimeSeconds());
var bound = new New_DefinitionsCalendarStage(definitions, new Recovered_EventCalendarProcessState());
foreach (string name in d.Events.Select(x => x.Name).Distinct())
    Check(bound.ResolveCurrentDefinition(name).Id == definitions.Inspect().Single(x => x.Name == name).Id);
foreach (string name in new[]{"event_server_tick_minute","event_server_tick_hour"})
    Check(bound.ResolveCurrentDefinition(name).Id > 0);
var blockedTm = new Tm();
Throws<NotSupportedException>(() => bound.Advance(blockedTm));
Check(blockedTm.Reads.Count == 0 && bound.Inspect() == (0u,0u,0u));
definitions.Dispose();
Throws<ObjectDisposedException>(() => bound.ResolveCurrentDefinition("event_server_tick"));
Console.WriteLine($"PASS {checks} checks");
sealed class Tm:IExternal_LocalTimeView{
 public int[] Values={0,0,0,1,0,124,1,0,0};public List<int> Reads=new();
 public int ReadInt32(int offset){Reads.Add(offset);return Values[offset/4];}}
sealed class Dispatch:IExternal_EventCalendarDispatch{
 public bool Ready;public string? Fail;public Action? AfterTick;
 public List<(string Name,int[] Args)> Events=new();
 public void RequireGeneralFireReady(){if(!Ready)throw new NotSupportedException("generalFire unavailable");}
 public void ResolveAndFire(string name,ReadOnlySpan<int> args){Events.Add((name,args.ToArray()));if(name==Fail)throw new InvalidOperationException("event failure");if(name=="event_server_tick")AfterTick?.Invoke();}}

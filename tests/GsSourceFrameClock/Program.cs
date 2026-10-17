using Jianxia2.Server.GS.SourceFrameClock;
using Jianxia2.Server.GS.Lifecycle;
using S=Jianxia2.Server.GS.SourceFrameClock.Recovered_SourceFrameClock;
int checks=0,reads=0;
void Check(bool value,string label){if(!value)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
uint Read(uint x){reads++;return x;}
var h=new Recovered_FrameGateHistory(17,9);
Check(S.InitialRateAt4B000C==18,"source direct18 initialization");
Check(S.ElapsedMillisecondsAtF6299E(new(100,900000),new(100,900000))==900,"original elapsed baseline microseconds defect preserved");
Check(S.ElapsedMillisecondsAtF6299E(new(100,900000),new(101,1000))==1001,"second boundary uses only start.seconds");
Check(S.ElapsedMillisecondsAtF6299E(new(100,123),new(99,999999))==uint.MaxValue,"backward source time produces wrapped minus1");
Check(S.ElapsedMillisecondsAtF6299E(new(0,999999),new(0,-999))==0,"signed microsecond division truncates toward zero");
Check(S.ElapsedMillisecondsAtF6299E(new(long.MaxValue,0),new(long.MinValue,0))==1000,"64-bit second subtraction wraps before low32 multiply");
Check(S.ElapsedMillisecondsAtF6299E(new(0,0),new(4_294_968,0))==704,"32-bit elapsed arithmetic wraps");
var zero=S.EvaluateAt67B2E5(new(0,0,18,0),h,()=>throw new Exception("unexpected clock"));
Check(zero.Accepted&&!zero.ReadCpuClock&&zero.NextHistory==h,"wall equality accepts without CPU read or history writes");
var idle=S.EvaluateAt67B2E5(new(1,0,18,55),h,()=>Read(19));
Check(!idle.Accepted&&idle.SignedGateDifference==10&&reads==1,"55ms source gate rejects frame1 with one CPU read");
Check(idle.NextHistory==new Recovered_FrameGateHistory(19,55)&&idle.ElapsedDelta==46,"rejection updates both original static histories");
var due=S.EvaluateAt67B2E5(new(1,0,18,56),idle.NextHistory,()=>throw new Exception("unexpected clock"));
Check(due.Accepted&&due.SignedGateDifference==-8&&due.NextHistory==idle.NextHistory,"56ms wall acceptance preserves last gated history");
var noPrior=S.EvaluateAt67B2E5(new(10,0,18,0),default,()=>Read(2_000_000));
Check(!noPrior.Accepted,"large CPU delta cannot force with zero prior clock");
var below=S.EvaluateAt67B2E5(new(10,0,18,0),new(7,0),()=>Read(1_000_006));
Check(!below.Accepted&&below.CpuDelta==999_999,"CPU threshold excludes999999");
var exact=S.EvaluateAt67B2E5(new(10,0,18,0),new(7,0),()=>Read(1_000_007));
Check(exact.Decision==Recovered_FrameGateDecision.CpuForcedAccepted&&exact.CpuDelta==1_000_000,"CPU threshold includes exactly1000000");
Check(exact.NextHistory==new Recovered_FrameGateHistory(1_000_007,0),"forced branch commits new histories");
var wrap=S.EvaluateAt67B2E5(new(10,0,18,0),new(uint.MaxValue-499_999,9),()=>Read(500_000));
Check(wrap.Accepted&&wrap.CpuDelta==1_000_000&&wrap.ElapsedDelta==unchecked(0u-9u),"CPU and diagnostic elapsed differences wrap unsigned");
Check(S.EvaluateAt67B2E5(new(10,0,18,0),new(100,0),()=>Read(99)).Accepted,"negative CPU delta is an unsigned source force");
Check(S.EvaluateAt67B2E5(new(1,0,20,50),h,()=>throw new Exception()).Accepted,"gate consumes observed rate rather than hardcoding18");
Check(S.EvaluateAt67B2E5(new(2_147_484,0,18,0),h,()=>throw new Exception()).SignedGateDifference==-2_147_483_296,"frame product wraps before signed final test");
Check(S.EvaluateAt67B2E5(new(0,uint.MaxValue,18,56),h,()=>throw new Exception()).Accepted,"frame minus baseline wraps before gate");
Check(S.AcceptedFrameAt67B4D3(uint.MaxValue)==0&&S.AcceptedFrameAt67B4D3(40)==41,"accepted source caller increments once with wrap");
// Reuse the current Lifecycle seam to show ordinary-domain agreement without
// replacing its declared NEW monotonic provider or changing any Host profile.
var clock=new ObservedClock();var worlds=new ObservedWorlds();var core=new KCoreServerShell(clock,worlds);core.Init();
Check(core.Breathe() is {Advanced:true,Frame:1}&&worlds.MainFrames.SequenceEqual(new long[]{1}),"existing Lifecycle initial observation remains one accepted frame");
clock.ElapsedMilliseconds=55;Check(!core.Breathe().Advanced,"existing Lifecycle ordinary55ms matches source gate");
clock.ElapsedMilliseconds=56;Check(core.Breathe() is {Advanced:true,Frame:2},"existing Lifecycle ordinary56ms matches source gate");
clock.ElapsedMilliseconds=1000;Check(core.Breathe() is {Advanced:true,Frame:3},"one delayed Breathe still advances only one frame");
Check(core.Breathe() is {Advanced:true,Frame:4},"catch-up requires another call, not hidden multi-frame advance");
Console.WriteLine($"FINALPASS {checks} source frame gate/timer checks; no native execution or Host clock replacement");
sealed class ObservedClock:IFrameClock{public long ElapsedMilliseconds{get;set;}public long WallClockSeconds=>ElapsedMilliseconds/1000;}
sealed class ObservedWorlds:ICoreWorldSet{public List<long>MainFrames{get;}=[];public void MsgLoop(FrameContext c){}public void MainLoop(FrameContext c,IFrameClock clock)=>MainFrames.Add(c.Frame);}

using System.Reflection;
using Jianxia2.Server.GS.Lifecycle;
using Jianxia2.Server.GS.MobileRegionSampling;
using Jianxia2.Server.GS.WalkStep;
int checks=0;void Check(bool v,string label){if(!v)throw new Exception(label);checks++;}
void Set(object o,string field,object value)=>o.GetType().GetField(field,BindingFlags.NonPublic|BindingFlags.Instance)!.SetValue(o,value);
var time=new Clock();var world=new World();var core=new KCoreServerShell(time,world,enableSourceBaselineReset:true);core.Init();world.Core=core;
for(int i=1;i<=179;i++){time.Now+=56;if(!core.Breathe().Advanced)throw new Exception("first gate");}
Check(core.BaselineDiagnostics.StatisticsFrame==0,"179 strict threshold");time.Now+=56;core.Breathe();
Check(core.BaselineDiagnostics.StatisticsFrame==180&&core.BaselineDiagnostics.MeasuredFramesPerSecond==17,"statistics180 before reset check");
for(int i=181;i<=64799;i++){time.Now+=56;if(!core.Breathe().Advanced)throw new Exception("advance");}
Check(core.FrameBaseline==0&&core.BaselineDiagnostics.CompletedResets==0,"64799 no reset");
long before=time.Reads;time.Now+=56;core.Breathe();
Check(core.Frame==64800&&core.FrameBaseline==64800,"64800 reset baseline retains frame");
Check(core.BaselineDiagnostics.StatisticsFrame==64800&&core.BaselineDiagnostics.StatisticsElapsedMilliseconds==0,"statistics frame retained elapsed reset");
Check(time.Reads==before+3&&core.BaselineDiagnostics.TimerStopMilliseconds==time.Now,"gate + independent stop/start samples");
Check(world.LastFrame==64800&&world.BaselineSeen==64800,"reset before actual world stage");
time.Now+=56;core.Breathe();Check(core.Frame==64801,"next frame monotonic after reset");
// Accelerated real production Breathe invocations, no sleeps and no skipped resets.
while(time.Now<36L*60*60*1000){time.Now+=56;if(!core.Breathe().Advanced)throw new Exception("long advance");}
Check(time.Now>KCoreServerShell.MaximumElapsedMilliseconds&&core.Frame>KCoreServerShell.MaximumGateFrameDelta,"cross old33h limits");
Check(core.BaselineDiagnostics.CompletedResets>30&&world.LastFrame==core.Frame,"36h actual core remains live");
Check(world.SampleFrames.SequenceEqual(new long[]{64798,64800,64802}),"actual sampler cursor unaffected by reset");
Check(world.Stamps.SequenceEqual(new uint[]{64799,64799,64800,64800,64801,64801}),"production suffix two reads retain monotonic frames");
// Source native timeout predicate oracle, not a claim that PC timeout is bound to Host.
Check(unchecked((int)((uint)core.Frame-(uint)(core.Frame-2160)))==2160&&unchecked((int)((uint)core.Frame-(uint)(core.Frame-2161)))>2160,"frame difference preserves strict timeout boundary");
var plainTime=new Clock();var plain=new KCoreServerShell(plainTime,new World());plain.Init();plainTime.Now=KCoreServerShell.MaximumElapsedMilliseconds+1;bool overflow=false;try{plain.Breathe();}catch(OverflowException){overflow=true;}Check(overflow&&!plain.Fidelity.Automatic64799FrameBaselineResetImplemented,"default old policy unchanged");
// Required division failure happens after accepted Frame but before statistics/reset/world.
var t2=new Clock();var w2=new World();var c2=new KCoreServerShell(t2,w2,enableSourceBaselineReset:true);c2.Init();
Set(c2,"<Frame>k__BackingField",64799L);Set(c2,"_statisticsFrame",64620L);t2.Now=3_600_000;Set(c2,"_statisticsElapsed",t2.Now);
bool divide=false;try{c2.Breathe();}catch(DivideByZeroException){divide=true;}
Check(divide&&c2.Frame==64800&&c2.FrameBaseline==0&&c2.BaselineDiagnostics.StatisticsFrame==64620&&w2.LastFrame==0,"division failure retains accepted prefix without reset");
// Failure at each mandatory timer read preserves exactly its preceding writes.
foreach(int fail in new[]{2,3}){
 var t=new Clock();var w=new World();var c=new KCoreServerShell(t,w,enableSourceBaselineReset:true);c.Init();Set(c,"<Frame>k__BackingField",64799L);Set(c,"_statisticsFrame",64620L);t.Now=3_600_000;t.FailAt=t.Reads+fail;
 bool threw=false;try{c.Breathe();}catch(IOException){threw=true;}
 Check(threw&&c.Frame==64800&&c.FrameBaseline==64800&&c.BaselineDiagnostics.StatisticsElapsedMilliseconds==0&&c.BaselineDiagnostics.CompletedResets==0&&w.LastFrame==0,"timer failure prefix");
 Check(c.BaselineDiagnostics.TimerStopMilliseconds==(fail==3?t.Now:null),"stop/start distinct failed read prefix");
}
// Baseline threshold alone cannot bypass the enclosing180-frame statistics gate.
var t3=new Clock();var c3=new KCoreServerShell(t3,new World(),enableSourceBaselineReset:true);c3.Init();Set(c3,"<Frame>k__BackingField",64800L);Set(c3,"_statisticsFrame",64700L);t3.Now=3_600_000;c3.Breathe();
Check(c3.Frame==64801&&c3.FrameBaseline==0,"baseline reset only inside qualified statistics branch");
var t4=new Clock();var c4=new KCoreServerShell(t4,new World(),enableSourceBaselineReset:true);c4.Init();Set(c4,"<Frame>k__BackingField",64799L);Set(c4,"_statisticsFrame",64620L);t4.Now=3_600_000;t4.Step=1;c4.Breathe();
Check(c4.BaselineDiagnostics.TimerStopMilliseconds==3_600_001&&t4.Now==3_600_003,"stop/start take distinct fresh times");
c4.Breathe();Check(c4.Frame==64801,"new gate origin is fresh start not stop");
Console.WriteLine($"PASS {checks} source baseline reset checks; accelerated36h frame={core.Frame} resets={core.BaselineDiagnostics.CompletedResets}");
sealed class Clock:TimeProvider,IFrameClock{public long Now,Reads,Step,FailAt=-1;public override long TimestampFrequency=>1000;public override long GetTimestamp(){Reads++;if(Reads==FailAt)throw new IOException("clock");long value=Now;Now+=Step;return value;}public override DateTimeOffset GetUtcNow()=>DateTimeOffset.UnixEpoch.AddMilliseconds(Now);public long ElapsedMilliseconds=>GetTimestamp();public long WallClockSeconds=>GetUtcNow().ToUnixTimeSeconds();}
sealed class Memory:IExternal_QueuedCommandSuffixMemory{public List<uint> Stamps=[];public uint Read32(ulong a)=>0;public void Write32(ulong a,uint v)=>Stamps.Add(v);}
sealed class World:ICoreWorldSet{
 public KCoreServerShell? Core;public long LastFrame,BaselineSeen;public List<long> SampleFrames=[];public List<uint> Stamps=[];
 readonly StableCurrentRegionSampler sampler=new(0,0,0,19,0,[new StableSourceSubject(1,0,()=>new(0,0,0,0,0,new(1,1,0,0,255)))],[new SourceReceiver(1,2,1,false)]);
 public void MsgLoop(FrameContext c){}
 public void MainLoop(FrameContext c,IFrameClock clock){if(c.Frame<=LastFrame)throw new Exception("nonmonotonic");LastFrame=c.Frame;BaselineSeen=Core?.FrameBaseline??0;
 if(c.Frame is >=64797 and <=64802)sampler.Visit(AcceptedCoreFrame.FromCoreStage(c),s=>SampleFrames.Add(s.SourceLogicFrame),(_,_)=>{});
 if(Core is not null && c.Frame is >=64799 and <=64801){var m=new Memory();new Recovered_QueuedCommandSuffix(m,()=>checked((uint)Core!.Frame)).RunAfterSuccessfulStore(100);Stamps.AddRange(m.Stamps);}
 }
}

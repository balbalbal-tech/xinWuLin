using Jianxia2.Server.GS.SourceFrameClock;
using Jianxia2.Server.GS.SourceLoop;
using Jianxia2.Server.GS.Lifecycle;
int checks=0;
void Check(bool v,string label){if(!v)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
void Throws<T>(Action a,string label)where T:Exception{try{a();throw new Exception("did not throw: "+label);}catch(T){Check(true,label);}}
var utc=new InputTime{Now=DateTimeOffset.FromUnixTimeSeconds(-1).AddTicks(9_999_999)};int cpuReads=0;long cpuTicks=10_000_007;
using(var clock=new New_DotNetSourceClock(utc,()=>{cpuReads++;return TimeSpan.FromTicks(cpuTicks);}))
{
 Check(clock.ReadWallTime()==new Recovered_Timeval(-1,999999)&&utc.Reads==1,"one wall observation preserves pre-epoch seconds and microseconds");
 Check(cpuReads==0,"wall sampling never substitutes CPU observation");
 Check(clock.ReadCpuClockLow32()==1_000_000&&cpuReads==1,"CPU100ns ticks integer conversion to original microsecond units");
 cpuTicks=((long)uint.MaxValue+2)*10;Check(clock.ReadCpuClockLow32()==1,"CPU conversion truncates low32 after full duration conversion");
 cpuTicks=-1;Throws<InvalidOperationException>(()=>clock.ReadCpuClockLow32(),"negative CPU observation fails closed");
}
// No timing thresholds or sleep-based CPU pressure assertion: smoke samples the
// real current process once, keeping platform resolution explicitly unclaimed.
using(var real=new New_DotNetSourceClock())
{var sample=real.ReadWallTime();_ =real.ReadCpuClockLow32();Check(sample.Microseconds is >=0 and <1000000,"actual platform wall/CPU provider can be observed");}
var disposed=new New_DotNetSourceClock(utc,()=>TimeSpan.Zero);disposed.Dispose();Throws<ObjectDisposedException>(()=>disposed.ReadWallTime(),"disposed observation owner rejects reads");
object gate=new();var trace=new List<string>();int coreCalls=0;bool advanced=true;long frame=0;
var waiter=new InputWait((micro,ct)=>{Check(!Monitor.IsEntered(gate),"wait occurs outside service lock");trace.Add("wait"+micro);});
New_SourceLoopPump Make(New_SourceLoopOptions? options=null)=>new(gate,()=>{Check(Monitor.IsEntered(gate),"receive phase holds service lock");trace.Add("message");},()=>{coreCalls++;trace.Add("core");if(advanced)frame++;return new(advanced,frame);},r=>trace.Add("tail"+r.Frame),waiter,options);
var disabled=Make();Throws<InvalidOperationException>(()=>disabled.Step(),"source-loop opt-in defaults disabled");Check(coreCalls==0&&trace.Count==0,"disabled loop has no receive/core/wait side effects");
var pump=Make(new(true));Check(pump.Step() is {Advanced:true,Frame:1}&&coreCalls==1,"accepted outer step calls core exactly once");
Check(trace.SequenceEqual(new[]{"message","core","tail1","wait0"}),"accepted source order then yield0");
trace.Clear();advanced=false;Check(!pump.Step().Advanced&&coreCalls==2,"rejected outer step calls core exactly once");Check(trace.SequenceEqual(new[]{"message","core","wait1000"}),"rejected source order skips accepted tail then waits1ms");
trace.Clear();advanced=true;Check(pump.Step().Frame==2&&pump.Step().Frame==3&&coreCalls==4,"catch-up uses separate message/core/wait iterations without frame skip");
using(var stop=new CancellationTokenSource())
{stop.Cancel();int before=coreCalls;Throws<OperationCanceledException>(()=>pump.Step(stop.Token),"pre-cancel stops before receive");Check(coreCalls==before,"pre-cancel does not advance core");}
using(var stop=new CancellationTokenSource())
{
 int calls=0;var p=new New_SourceLoopPump(gate,stop.Cancel,()=>{calls++;return new(true,1);},_=>throw new Exception("tail"),waiter,new(true));
 Throws<OperationCanceledException>(()=>p.Step(stop.Token),"cancel during receive stops before core");Check(calls==0,"receive cancellation has no core side effect");
}
using(var stop=new CancellationTokenSource())
{
 int n=0;var p=new New_SourceLoopPump(gate,()=>{},()=>new(true,++n),_=>{},new InputWait((_,_)=>stop.Cancel()),new(true));
 Throws<OperationCanceledException>(()=>p.Run(stop.Token),"continuous loop observes cancellation between iterations");Check(n==1,"cancelled waiter cannot cause another core call");
}
var waitBridge=new New_DotNetSourceLoopWait();Throws<ArgumentOutOfRangeException>(()=>waitBridge.Wait(500,default),"wait bridge rejects invented delays");
using(var stop=new CancellationTokenSource()){stop.Cancel();Throws<OperationCanceledException>(()=>waitBridge.Wait(1000,stop.Token),"actual wait bridge immediately observes cancelled token");}
New_SourceLoopPump? recursive=null;recursive=new(gate,()=>recursive!.Step(),()=>new(true,1),_=>{},waiter,new(true));Throws<InvalidOperationException>(()=>recursive.Step(),"reentrant step rejected before nested phase");
// A foreign owner holds the monitor. The attempted step must terminate from
// cancellation before that owner releases it; no core or wait is permitted.
using(var stop=new CancellationTokenSource())
using(var started=new ManualResetEventSlim())
{
 object busy=new();int calls=0;var p=new New_SourceLoopPump(busy,()=>calls++,()=>new(true,1),_=>{},waiter,new(true));
 Monitor.Enter(busy);
 try
 {
  var task=Task.Run(()=>{started.Set();try{p.Step(stop.Token);return false;}catch(OperationCanceledException){return true;}});
  started.Wait();stop.Cancel();Check(task.Wait(2000)&&task.Result,"cancelled acquisition exits while foreign owner still holds monitor");
  Check(calls==0,"contended cancellation performs no phase");
 }
 finally{Monitor.Exit(busy);}
}
{
 int calls=0;var p=new New_SourceLoopPump(gate,()=>{},()=>{calls++;throw new InvalidOperationException("source test fault");},_=>{},waiter,new(true));
 Throws<InvalidOperationException>(()=>p.Run(default),"core exception escapes Run instead of retry spin");
 Check(calls==1&&!Monitor.IsEntered(gate),"fault releases service lock after one core attempt");
}
Console.WriteLine($"FINALPASS {checks} source-loop bridge checks; no Host mode or native binary execution");
sealed class InputTime:TimeProvider{public DateTimeOffset Now;public int Reads;public override DateTimeOffset GetUtcNow(){Reads++;return Now;}public override long GetTimestamp()=>throw new Exception("Stopwatch timestamp must not supply CPU or source wall time");}
sealed class InputWait(Action<int,CancellationToken> action):IExternal_SourceLoopWait{public void Wait(int requestedMicroseconds,CancellationToken cancellationToken)=>action(requestedMicroseconds,cancellationToken);}

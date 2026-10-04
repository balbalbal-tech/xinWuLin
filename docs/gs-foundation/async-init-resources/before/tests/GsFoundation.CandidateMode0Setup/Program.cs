using System.Net;
using System.Net.Sockets;
using System.Buffers.Binary;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.InteropServices;
using System.Text.Json;
using Jianxia2.Server.GS;

int checks=0,scenarios=0,connections=0,actualServiceReturns=0,completeWires=0,realSendFailures=0;
uint? expectedGenerator=null;
void Check(bool value,string why){checks++;if(!value)throw new Exception(why);}
void Equal<T>(T a,T b,string why)=>Check(EqualityComparer<T>.Default.Equals(a,b),$"{why}: {a} != {b}");
void Done(string name){scenarios++;Console.WriteLine("PASS "+name);}
int Fd(SafeSocketHandle h)=>checked((int)h.DangerousGetHandle());
bool Open(int fd)=>NativeRead.Fcntl(fd,1)!=-1;
(Recovered_KG_SocketServerAcceptor A,Socket Client,NewLinuxAcceptedCandidate C,NewAcceptCandidateProbe P) Pair(int mode=0)
{
 Equal(Recovered_KG_SocketServerAcceptor.Recovered_Init("127.0.0.1",0,8,8192,1048576,mode,2,out var a),1,"actual acceptor configured");
 var client=new Socket(AddressFamily.InterNetwork,SocketType.Stream,ProtocolType.Tcp){ReceiveTimeout=3000};
 try{client.Connect(a!.New_CopyLocalEndPoint());var p=new NewAcceptCandidateProbe();Equal(a.New_AcceptCandidate(out var c,out int error,p),NewAcceptCandidateStatus.Candidate,"actual candidate accepted");Equal(error,0,"actual accept no errno");connections++;return(a,client,c!,p);}catch{client.Dispose();a!.Dispose();throw;}
}
void End((Recovered_KG_SocketServerAcceptor A,Socket Client,NewLinuxAcceptedCandidate C,NewAcceptCandidateProbe P) p){p.C.Dispose();p.Client.Dispose();p.A.Dispose();}
void Closed(NewLinuxAcceptedCandidate c,NewAcceptCandidateProbe p,bool verifyCurrentFd=true)
{Check(c.New_SetupSnapshotForTest.Closed,"candidate actually retired");Equal(p.DisposeTransitions,1,"one original candidate retirement");Check(p.AcceptedHandle!.IsClosed,"same owning handle retired");if(verifyCurrentFd)Check(!Open(Fd(p.AcceptedHandle)),"actual owned fd closed");}
void BuffersEmpty()=>Equal(NewLinuxProcessMode0Setup.NewProducerForTest.NewBufferUsage.Buffers,0,"actual temporary KG_Buffer released");
uint Next(uint s)=>unchecked(s*0x343fdU+0x269ec3U);
void Track(Recovered_SetupStatePair states)
{
 var clock=NewLinuxFirstUseTime.NewObservationForTest;Equal(clock.ReturnedObservations,1L,"one persistent first-use clock observation");
 uint start=expectedGenerator??unchecked((uint)clock.LastSeconds);uint first=Next(start),second=Next(first);Equal(states,new Recovered_SetupStatePair(first,second),"independent full32 recurrence continues");expectedGenerator=second;actualServiceReturns++;BuffersEmpty();
}
uint Encode(uint x)=>unchecked((~((x>>24)|(x<<24)|(x&0x00ffff00U))+0x2e6d2399U)^0x2e6d23cfU);
void Wire(Socket client,Recovered_SetupStatePair states)
{
 var actual=new byte[44];int got=0;while(got<actual.Length){int n=client.Receive(actual.AsSpan(got),SocketFlags.None);Check(n>0,"actual own peer complete receive");got+=n;}
 var expected=new byte[44];BinaryPrimitives.WriteUInt16LittleEndian(expected,44);expected[2]=0x20;expected[3]=0;BinaryPrimitives.WriteUInt32LittleEndian(expected.AsSpan(19),Encode(states.Outgoing));BinaryPrimitives.WriteUInt32LittleEndian(expected.AsSpan(10),Encode(states.Incoming));Check(actual.SequenceEqual(expected),"actual44 bytes match independently constructed mode0 envelope");completeWires++;
}
List<(OpCode Op,object? Operand)> IL(MethodBase m)
{
 var t=typeof(OpCodes).GetFields(BindingFlags.Public|BindingFlags.Static).Where(f=>f.FieldType==typeof(OpCode)).Select(f=>(OpCode)f.GetValue(null)!).ToDictionary(x=>unchecked((ushort)x.Value));var b=m.GetMethodBody()!.GetILAsByteArray()!;int n=0;var rows=new List<(OpCode,object?)>();
 while(n<b.Length){ushort c=b[n++];if(c==0xfe)c=(ushort)(0xfe00|b[n++]);var op=t[c];object? v=null;int bytes=op.OperandType switch{OperandType.InlineNone=>0,OperandType.ShortInlineBrTarget or OperandType.ShortInlineI or OperandType.ShortInlineVar=>1,OperandType.InlineVar=>2,OperandType.InlineI8 or OperandType.InlineR=>8,OperandType.InlineSwitch=>4+4*BitConverter.ToInt32(b,n),_=>4};if(op.OperandType==OperandType.InlineMethod)v=m.Module.ResolveMethod(BitConverter.ToInt32(b,n));else if(op.OperandType==OperandType.InlineField)v=m.Module.ResolveField(BitConverter.ToInt32(b,n));rows.Add((op,v));n+=bytes;}
 return rows;
}
var entry=typeof(NewLinuxCandidateMode0Setup).GetMethods(BindingFlags.Public|BindingFlags.Static|BindingFlags.DeclaredOnly).Single();Equal(entry.Name,"SendOnce","single fixed public facade");Check(entry.GetParameters().Length==2&&entry.GetParameters()[0].ParameterType==typeof(NewLinuxAcceptedCandidate)&&entry.GetParameters()[1].IsOut,"only actual candidate and copied state output");
var core=IL(typeof(NewLinuxAcceptedCandidate).GetMethod("New_SendMode0SetupOnce",BindingFlags.Instance|BindingFlags.NonPublic)!);var services=core.Select((x,i)=>(x,i)).Where(x=>x.x.Operand is MethodBase m&&m.DeclaringType==typeof(NewLinuxProcessMode0Setup)&&m.Name=="Recovered_SetupMode0").ToArray();Check(services.Length==1,"one fixed real process service call site");var service=services[0];Check(core[service.i-1].Op==OpCodes.Ldflda&&core[service.i-1].Operand is FieldInfo field&&field.Name=="newSetupOutputs","direct ref to actual candidate state pair, no local rollback copy");
Check(core.Any(x=>x.Operand is FieldInfo f&&f.Name=="sourceSetupMode"),"immutable actual source selector is consulted");
Done("fixed public API and direct existing-service/ref-state composition");

Check(!NewLinuxProcessMode0Setup.NewOwnerCreatedForTest,"process producer starts uncreated");Equal(NewLinuxFirstUseTime.NewObservationForTest.ReturnedObservations,0L,"no initial clock sample");
foreach(int mode in new[]{-1,1,2,int.MinValue})
{
 var p=Pair(mode);try
 {
  Equal(p.C.New_SetupSnapshotForTest.SourceMode,mode,"actual acceptor selector captured, not guessed0");var states=new Recovered_SetupStatePair(9,8);bool rejected=false;
  try{NewLinuxCandidateMode0Setup.SendOnce(p.C,out states);}catch(InvalidOperationException){rejected=true;}
  Check(rejected,"non0 source mode is NEW exception, never source0");Equal(states,default,"first source output locals initialized0");Closed(p.C,p.P);Check(p.C.New_SetupSnapshotForTest.Attempted&&p.C.New_SetupSnapshotForTest.ActualSetupReturn is null,"refusal entered first attempt but actual service did not return");
  Check(!NewLinuxProcessMode0Setup.NewOwnerCreatedForTest,"mode refusal before fixed process producer creation");Equal(NewLinuxFirstUseTime.NewObservationForTest.ReturnedObservations,0L,"mode refusal consumes no clock");
 }finally{End(p);}
}
Done("captured mode0 domain: non0 first-attempt refusal closes its own actual candidate");

// Real existing-service precondition exception after acceptance, caused by
// disposing only the test's own private wrapped Socket, never a guessed integer.
{
 var p=Pair();try
 {
  p.P.WrappedSocket!.Dispose();Check(p.P.AcceptedHandle!.IsClosed,"fixture already retired its own actual handle");var states=new Recovered_SetupStatePair(9,8);bool rejected=false;
  try{NewLinuxCandidateMode0Setup.SendOnce(p.C,out states);}catch(ObjectDisposedException){rejected=true;}
  Check(rejected,"actual existing sender refuses already retired own socket");Equal(states,default,"no output committed before sender precondition failure");Closed(p.C,p.P,false);Equal(NewLinuxFirstUseTime.NewObservationForTest.ReturnedObservations,0L,"service precondition exception consumes no clock");BuffersEmpty();
 }finally{End(p);}
}
Done("existing-service managed exception closes owner without fabricating setup0 or consuming RNG");

{
 var p=Pair();try
 {
  p.A.Dispose(); // Already published candidate remains independent.
  int before=NativeRead.Fcntl(Fd(p.P.AcceptedHandle!),3);Check((before&0x800)==0,"candidate actually blocking before setup");
  Equal(NewLinuxCandidateMode0Setup.SendOnce(p.C,out var states),1,"real complete setup after acceptor disposal");Check(Open(Fd(p.P.AcceptedHandle!)),"actual success retains same live candidate before receiver reads");Track(states);Wire(p.Client,states);
  Equal(NativeRead.Fcntl(Fd(p.P.AcceptedHandle!),3),before,"native poll/send never adds NONBLOCK");
  var saved=p.C.New_SetupSnapshotForTest;Check(saved.Attempted&&!saved.Closed&&saved.ActualSetupReturn==1&&saved.Outputs==states,"same live candidate retains actual sent state, still uninstalled");
  Equal(p.P.DisposeTransitions,0,"successful setup retains actual owner");
  var outputSentinel=new Recovered_SetupStatePair(0x11223344,0x55667788);var repeated=outputSentinel;var clock=NewLinuxFirstUseTime.NewObservationForTest;bool refused=false;
  try{NewLinuxCandidateMode0Setup.SendOnce(p.C,out repeated);}catch(InvalidOperationException){refused=true;}
  Check(refused,"repeat is NEW admission refusal");Equal(repeated,outputSentinel,"repeat performs no new output write");Equal(p.C.New_SetupSnapshotForTest,saved,"repeat preserves prior candidate state and lifetime");Equal(NewLinuxFirstUseTime.NewObservationForTest,clock,"repeat does not resample");Check(Open(Fd(p.P.AcceptedHandle!))&&p.C.CopyPeerEndPoint().Equals(p.Client.LocalEndPoint),"repeat does not close or replace successful owner");Check(!p.Client.Poll(1000,SelectMode.SelectRead),"repeat sends no second envelope");Equal(p.P.DisposeTransitions,0,"repeat admission never enters first-attempt cleanup");
 }finally{End(p);}
}
Done("actual44-byte setup, unchanged blocking fd, acceptor-independent lifetime and non-destructive repeat refusal");

{
 var p=Pair();try
 {
  p.P.WrappedSocket!.Shutdown(SocketShutdown.Send);
  Equal(NewLinuxCandidateMode0Setup.SendOnce(p.C,out var states),0,"actual native send failure maps source setup0");realSendFailures++;Track(states);Closed(p.C,p.P);var snapshot=p.C.New_SetupSnapshotForTest;Check(snapshot.ActualSetupReturn==0&&snapshot.Outputs==states,"failure preserves actual committed outputs");
  var sentinel=new Recovered_SetupStatePair(6,7);var again=sentinel;bool refused=false;try{NewLinuxCandidateMode0Setup.SendOnce(p.C,out again);}catch(ObjectDisposedException){refused=true;}Check(refused,"failed retired candidate cannot retry");Equal(again,sentinel,"retired admission writes no output");Equal(p.P.DisposeTransitions,1,"failed candidate not retired twice");
 }finally{End(p);}
}
Done("real native shutdown-send failure retires candidate and retains source state prefix");

{
 var p=Pair();try
 {
  var probe=new NewCandidateSetupProbe{Fault=NewCandidateSetupFault.BeforeService};var states=new Recovered_SetupStatePair(7,8);var clock=NewLinuxFirstUseTime.NewObservationForTest;bool failed=false;
  try{p.C.New_SendMode0SetupOnce(out states,probe);}catch(NewCandidateSetupInjectedException){failed=true;}
  Check(failed,"labelled NEW pre-service fault remains exception");Equal(states,default,"first local pair0 when service never ran");Equal(probe.ServiceReturns,0,"no synthetic service return");Equal(NewLinuxFirstUseTime.NewObservationForTest,clock,"before-service failure preserves clock");Closed(p.C,p.P);
 }finally{End(p);}
}
{
 var p=Pair();try
 {
  var probe=new NewCandidateSetupProbe{PauseAfterService=true,Fault=NewCandidateSetupFault.AfterService};
  var task=Task.Run(()=>{var states=default(Recovered_SetupStatePair);try{return(Result:p.C.New_SendMode0SetupOnce(out states,probe),States:states,Error:(Exception?)null);}catch(Exception e){return(Result:-99,States:states,Error:(Exception?)e);}});
  Check(probe.AfterReached.Wait(5000),"actual service returned before injected later fault");Equal(probe.ActualReturn,1,"actual completed service return observed");Wire(p.Client,probe.ActualOutputs);probe.ContinueAfter.Set();Check(task.Wait(5000),"post-send exception completes");var result=task.Result;Check(result.Error is NewCandidateSetupInjectedException,"post-send NEW exception preserved");Equal(result.States,probe.ActualOutputs,"finally copies actual committed states despite exception");Track(result.States);Closed(p.C,p.P);Equal(probe.ServiceReturns,1,"one real service return counted");
 }finally{End(p);}
}
Done("before-service and after-real-send failures preserve actual prefixes and clean the same owner");

{
 var p=Pair();try
 {
  var probe=new NewCandidateSetupProbe{PauseBeforeService=true,PauseAfterService=true};var first=Task.Run(()=>{int r=p.C.New_SendMode0SetupOnce(out var o,probe);return(r,o);});Check(probe.BeforeReached.Wait(5000),"first attempt holds candidate gate before actual service");
  var started=new ManualResetEventSlim();var marker=new Recovered_SetupStatePair(1,2);var second=Task.Run(()=>{var o=marker;started.Set();try{int r=NewLinuxCandidateMode0Setup.SendOnce(p.C,out o);return(r,o,(Exception?)null);}catch(Exception e){return(-99,o,(Exception?)e);}});
  Check(started.Wait(5000)&&!second.Wait(50),"concurrent duplicate waits for same candidate gate");probe.ContinueBefore.Set();Check(probe.AfterReached.Wait(5000),"real first service completes while gate retained");Wire(p.Client,probe.ActualOutputs);probe.ContinueAfter.Set();Check(first.Wait(5000)&&second.Wait(5000),"both concurrent callers complete");Equal(first.Result.r,1,"one actual setup succeeds");Track(first.Result.o);Check(second.Result.Item3 is InvalidOperationException,"concurrent loser is admission refusal");Equal(second.Result.o,marker,"duplicate no output mutation");Check(Open(Fd(p.P.AcceptedHandle!))&&!p.C.New_SetupSnapshotForTest.Closed,"concurrent repeat retains successful owner");Equal(p.P.DisposeTransitions,0,"concurrent repeat never retires it");Check(!p.Client.Poll(1000,SelectMode.SelectRead),"concurrent duplicate sends no extra bytes");
 }finally{End(p);}
}
Done("concurrent one-shot admission preserves one successful live candidate and one envelope");

{
 var p=Pair();try
 {
  var probe=new NewCandidateSetupProbe{PauseBeforeService=true,PauseAfterService=true};var task=Task.Run(()=>{int r=p.C.New_SendMode0SetupOnce(out var o,probe);return(r,o);});Check(probe.BeforeReached.Wait(5000),"Dispose fixture inside setup gate");
  object actualGate=typeof(NewLinuxAcceptedCandidate).GetField("gate",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(p.C)!;bool entered=Monitor.TryEnter(actualGate);if(entered)Monitor.Exit(actualGate);Check(!entered,"actual candidate gate held");
  var began=new ManualResetEventSlim();var dispose=Task.Run(()=>{began.Set();p.C.Dispose();});Check(began.Wait(5000)&&!dispose.Wait(50),"Dispose waits for setup's true lifetime lock");probe.ContinueBefore.Set();Check(probe.AfterReached.Wait(5000),"service has released temporary buffer/handle borrow before outer disposal");Wire(p.Client,probe.ActualOutputs);BuffersEmpty();probe.ContinueAfter.Set();Check(task.Wait(5000)&&dispose.Wait(5000),"setup returns and waiting Dispose completes");Equal(task.Result.r,1,"completed send result retained despite later Dispose");Track(task.Result.o);Closed(p.C,p.P);
 }finally{End(p);}
}
Done("Dispose serialization closes only after real setup and inner borrow/buffer release");

for(int i=0;i<4;i++){var p=Pair();try{Equal(NewLinuxCandidateMode0Setup.SendOnce(p.C,out var o),1,"warm setup");Track(o);Wire(p.Client,o);}finally{End(p);}}
var producer=NewLinuxProcessMode0Setup.NewProducerForTest;int countBefore=Directory.GetFiles("/proc/self/fd").Length;
for(int i=0;i<24;i++)
{
 var p=Pair();try
 {
  if(i%3==0){p.P.WrappedSocket!.Shutdown(SocketShutdown.Send);Equal(NewLinuxCandidateMode0Setup.SendOnce(p.C,out var o),0,"loop real send failure");realSendFailures++;Track(o);Closed(p.C,p.P);}
  else{Equal(NewLinuxCandidateMode0Setup.SendOnce(p.C,out var o),1,"loop actual complete send");Track(o);Wire(p.Client,o);}
  Check(ReferenceEquals(producer,NewLinuxProcessMode0Setup.NewProducerForTest),"one persistent process producer across native candidates");
 }finally{End(p);}
}
int countAfter=Directory.GetFiles("/proc/self/fd").Length;Equal(countAfter,countBefore,"actual candidate/setup/failure repetition no fd growth");BuffersEmpty();Equal(NewLinuxFirstUseTime.NewObservationForTest.ReturnedObservations,1L,"all candidate setups share one seed observation");
Done("24 real successful/failed native candidates retain shared recurrence and stable resources");
Console.WriteLine($"RESULT scenarios={scenarios} assertions={checks}");Console.WriteLine(JsonSerializer.Serialize(new{scenarios,checks,connections,actualServiceReturns,completeWires,realSendFailures,countBefore,countAfter,firstUseClockReturns=NewLinuxFirstUseTime.NewObservationForTest.ReturnedObservations,actualMode=0,downstreamMode2Installed=false,epollRegistrations=0,asyncInstalls=0,readyTokens=0,signalMutations=0,originalExecuted=false}));

internal static class NativeRead
{[DllImport("libc.so.6",EntryPoint="fcntl",CallingConvention=CallingConvention.Cdecl,SetLastError=true)]internal static extern int Fcntl(int fd,int command);}

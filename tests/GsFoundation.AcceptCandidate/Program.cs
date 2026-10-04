using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.InteropServices;
using System.Text.Json;
using Jianxia2.Server.GS;

int checks=0,scenarios=0,realAccepted=0,realWouldBlock=0,newFailures=0;
void Check(bool v,string reason){checks++;if(!v)throw new Exception(reason);}
void Equal<T>(T a,T b,string reason)=>Check(EqualityComparer<T>.Default.Equals(a,b),$"{reason}: {a} != {b}");
void Done(string name){scenarios++;Console.WriteLine("PASS "+name);}
int Fd(SafeSocketHandle h)=>checked((int)h.DangerousGetHandle());
bool Open(int fd)=>NativeRead.Fcntl(fd,1)!=-1;
Recovered_KG_SocketServerAcceptor Create()
{ Equal(Recovered_KG_SocketServerAcceptor.Recovered_Init("127.0.0.1",0,10,8192,8192,0,2,out var a),1,"actual listener/epoll startup");return a!; }
Socket Connect(Recovered_KG_SocketServerAcceptor a)
{var s=new Socket(AddressFamily.InterNetwork,SocketType.Stream,ProtocolType.Tcp);try{s.Connect(a.New_CopyLocalEndPoint());return s;}catch{s.Dispose();throw;}}
NewLinuxAcceptedCandidate Accept(Recovered_KG_SocketServerAcceptor a,NewAcceptCandidateProbe p)
{Equal(a.New_AcceptCandidate(out var c,out int error,p),NewAcceptCandidateStatus.Candidate,"actual native accepted candidate");Equal(error,0,"successful accept errno not stale");realAccepted++;return c!;}
void AssertClosed(NewAcceptCandidateProbe p)
{
 Equal(p.DisposeTransitions,1,"one candidate retirement decision");Check(p.HandleClosed,"single SafeSocketHandle disposed");
 if(p.AcceptedHandle is not null)Check(p.AcceptedHandle.IsClosed&&!Open(Fd(p.AcceptedHandle)),"actual accepted fd closed");
 if(p.WrappedSocket is not null)Check(p.WrappedSocket.SafeHandle.IsClosed,"wrapper shares closed handle");
}
List<(OpCode Op,object? Operand,int Offset)> IL(MethodBase m)
{
 var table=typeof(OpCodes).GetFields(BindingFlags.Public|BindingFlags.Static).Where(f=>f.FieldType==typeof(OpCode)).Select(f=>(OpCode)f.GetValue(null)!).ToDictionary(o=>unchecked((ushort)o.Value));
 var b=m.GetMethodBody()!.GetILAsByteArray()!;int o=0;var rows=new List<(OpCode,object?,int)>();
 while(o<b.Length){int at=o;ushort code=b[o++];if(code==0xfe)code=(ushort)(0xfe00|b[o++]);var op=table[code];object? operand=null;int n=op.OperandType switch{OperandType.InlineNone=>0,OperandType.ShortInlineBrTarget or OperandType.ShortInlineI or OperandType.ShortInlineVar=>1,OperandType.InlineVar=>2,OperandType.InlineI8 or OperandType.InlineR=>8,OperandType.InlineSwitch=>4+4*BitConverter.ToInt32(b,o),_=>4};
 if(op.OperandType==OperandType.InlineMethod)operand=m.Module.ResolveMethod(BitConverter.ToInt32(b,o));else if(op.OperandType==OperandType.InlineField)operand=m.Module.ResolveField(BitConverter.ToInt32(b,o));else if(op.OperandType==OperandType.InlineI)operand=BitConverter.ToInt32(b,o);else if(op.OperandType==OperandType.InlineString)operand=m.Module.ResolveString(BitConverter.ToInt32(b,o));rows.Add((op,operand,at));o+=n;}
 return rows;
}
var native=typeof(NewNativeAccept).GetMethod("NativeAccept",BindingFlags.Static|BindingFlags.NonPublic)!;var import=native.GetCustomAttribute<DllImportAttribute>()!;
Check(native.IsPrivate&&native.ReturnType==typeof(int)&&import.CallingConvention==CallingConvention.Cdecl&&import.SetLastError&&import.EntryPoint=="accept"&&import.Value=="libc.so.6","exact private native accept ABI");
Check(native.GetParameters().Select(p=>p.ParameterType).SequenceEqual(new[]{typeof(int),typeof(NewNativePeer).MakeByRefType(),typeof(uint).MakeByRefType()}),"sockaddr16 reference and unsigned32 length reference");
Equal(Marshal.SizeOf<NewNativePeer>(),16,"native sockaddr size16");Equal(Marshal.OffsetOf<NewNativePeer>(nameof(NewNativePeer.PortNetworkOrder)).ToInt32(),2,"native port offset2");
var acquire=IL(typeof(NewLinuxAcceptedCandidate).GetMethod("Acquire",BindingFlags.Static|BindingFlags.NonPublic)!);
int acceptCall=acquire.FindIndex(x=>x.Operand is MethodBase m&&m.DeclaringType==typeof(NewNativeAccept)&&m.Name=="Accept");
int install=acquire.FindIndex(x=>x.Operand is MethodBase m&&m.DeclaringType==typeof(Marshal)&&m.Name=="InitHandle");
Check(acceptCall>=0&&install>acceptCall,"real acquisition before same-handle install");
Check(acquire.Take(acceptCall).Any(x=>x.Op==OpCodes.Newobj&&x.Operand is ConstructorInfo c&&c.DeclaringType==typeof(NewLinuxAcceptedCandidate)),"candidate with owning handle allocated before native accept");
var between=acquire.Skip(acceptCall+1).Take(install-acceptCall-1).ToArray();
Check(between.Where(x=>x.Operand is MethodBase).All(x=>x.Operand is MethodBase m&&m.DeclaringType==typeof(Marshal)&&m.Name=="GetLastPInvokeError"),"only immediate errno capture can be called before installation");
Check(between.All(x=>x.Op!=OpCodes.Newobj&&x.Op!=OpCodes.Newarr),"no acquisition-to-install allocation");
Check(!acquire.Any(x=>x.Op==OpCodes.Newobj&&x.Operand is ConstructorInfo c&&c.DeclaringType==typeof(SafeSocketHandle)),"no second SafeSocketHandle created around accepted integer");
Check(acquire.Take(acceptCall).Any(x=>x.Operand is MethodBase m&&m.Name=="Reset"),"actual call resets native arguments");
var constructor=IL(typeof(NewLinuxAcceptedCandidate).GetConstructors(BindingFlags.Instance|BindingFlags.NonPublic).Single());
Check(constructor.Any(x=>x.Op==OpCodes.Newobj&&x.Operand is ConstructorInfo c&&c.DeclaringType==typeof(SafeSocketHandle)&&c.GetParameters().Length==0),"preallocated default owning SafeSocketHandle");
var candidateType=typeof(NewLinuxAcceptedCandidate);Check(candidateType.IsSealed&&candidateType.GetConstructors().Length==0,"no public candidate fabrication");
Check(candidateType.GetMethods(BindingFlags.Public|BindingFlags.Instance|BindingFlags.DeclaredOnly).All(m=>m.Name is "CopyLocalEndPoint" or "CopyPeerEndPoint" or "Dispose"),"public endpoints/dispose only");
Check(typeof(NewLinuxAcceptCandidate).GetMethods(BindingFlags.Public|BindingFlags.Static|BindingFlags.DeclaredOnly).Single().Name=="TryAccept","bounded NEW facade");
Done("native ABI, allocation/install IL sequence and private ownership surface");

using(var a=Create())
{
 var start=a.New_SnapshotForTest;
 var p=new NewAcceptCandidateProbe();Equal(a.New_AcceptCandidate(out var c,out int error,p),NewAcceptCandidateStatus.WouldBlock,"real empty native accept");realWouldBlock++;
 Equal(error,11,"actual errno EAGAIN11");Check(c is null&&p.AcceptedHandle is null,"no fabricated candidate or fd");Equal(p.Attempts,1,"one actual empty accept");Check(p.AllAttemptsReset,"actual attempted sockaddr zeroed/length16");AssertClosed(p);
 Check(Open(start.Field14!.Value)&&Open(start.Field20!.Value),"empty accept retains real listener and epoll");Equal(a.New_SnapshotForTest,start,"source startup fields unchanged by NEW split accept");
 Check(p.Steps.Take(p.Count).SequenceEqual(new[]{NewAcceptCandidateStep.ListenerRetained,NewAcceptCandidateStep.BeforeAccept,NewAcceptCandidateStep.NativeError,NewAcceptCandidateStep.Disposed,NewAcceptCandidateStep.ListenerReleased}),"empty attempt lifetime order");
}
Done("actual EAGAIN with no accepted owner, listener state and borrowing preserved");

int flagsBefore=0,flagsAfter=0,fdFlagsBefore=0,fdFlagsAfter=0;
using(var a=Create())using(var client=Connect(a))
{
 var p=new NewAcceptCandidateProbe{PauseAfterInstall=true,PauseAfterWrapper=true};var work=Task.Run(()=>Accept(a,p));
 Check(p.Installed.Wait(5000),"actual fd installed before wrapper barrier");var h=p.AcceptedHandle!;int descriptor=Fd(h);flagsBefore=NativeRead.Fcntl(descriptor,3);fdFlagsBefore=NativeRead.Fcntl(descriptor,1);
 Check(flagsBefore>=0&&(flagsBefore&0x800)==0,"native accept returned blocking actual fd");Check(Open(descriptor),"actual installed fd open");
 Equal(p.ActualLength,16u,"actual returned peer length16");Equal(p.ActualPeer.Family,(ushort)2,"actual returned AF_INET");
 p.ContinueInstall.Set();Check(p.Wrapped.Wait(5000),"wrapper constructed on same live handle");flagsAfter=NativeRead.Fcntl(descriptor,3);fdFlagsAfter=NativeRead.Fcntl(descriptor,1);
 Equal(flagsAfter,flagsBefore,"F_GETFL unchanged by real Socket wrapper");Equal(fdFlagsAfter,fdFlagsBefore,"F_GETFD unchanged by wrapper");Check(ReferenceEquals(h,p.WrappedSocket!.SafeHandle),"wrapper uses same owning SafeSocketHandle object");
 Equal(p.WrappedSocket.AddressFamily,AddressFamily.InterNetwork,"actual wrapper IPv4 metadata");Equal(p.WrappedSocket.SocketType,SocketType.Stream,"actual wrapper stream metadata");Equal(p.WrappedSocket.ProtocolType,ProtocolType.Tcp,"actual wrapper TCP metadata");
 Check(Equals(p.WrappedSocket.LocalEndPoint,client.RemoteEndPoint)&&Equals(p.WrappedSocket.RemoteEndPoint,client.LocalEndPoint),"actual wrapper endpoints match own client");
 p.ContinueWrapper.Set();Check(work.Wait(5000),"wrapper candidate publication completes");using var c=work.Result;
 Equal(c.CopyPeerEndPoint(),(IPEndPoint)client.LocalEndPoint!,"copied actual peer");Equal(c.CopyLocalEndPoint(),(IPEndPoint)client.RemoteEndPoint!,"copied actual local");
 var edited=c.CopyPeerEndPoint();edited.Port=1;edited.Address=IPAddress.Any;Check(c.CopyPeerEndPoint().Equals(client.LocalEndPoint),"copy cannot mutate actual peer");
 Check(!client.Poll(1000,SelectMode.SelectRead),"candidate sends no setup payload or other bytes");
 c.Dispose();c.Dispose();AssertClosed(p);
}
Done("actual wrapper preserves blocking flags and owns exact TCP peer without setup bytes");

using(var a=Create())
{
 var clients=Enumerable.Range(0,5).Select(_=>Connect(a)).ToArray();var candidates=new List<(NewLinuxAcceptedCandidate,NewAcceptCandidateProbe)>();
 try
 {
  var expected=clients.Select(s=>(IPEndPoint)s.LocalEndPoint!).ToHashSet();
  for(int i=0;i<clients.Length;i++){var p=new NewAcceptCandidateProbe();var c=Accept(a,p);candidates.Add((c,p));Check(expected.Remove(c.CopyPeerEndPoint()),"each queued own client accepted exactly once");Check(p.AllAttemptsReset,"each real accept starts cleared length16");}
  Equal(expected.Count,0,"all queued own client endpoints consumed");Equal(NewLinuxAcceptCandidate.TryAccept(a,out var none,out int error),NewAcceptCandidateStatus.WouldBlock,"queue really drained");realWouldBlock++;Check(none is null&&error==11,"drain preserves actual errno");
  a.Dispose();foreach(var (c,p) in candidates){Check(Open(Fd(p.AcceptedHandle!)),"published candidate survives listener+epoll disposal");Check(c.CopyPeerEndPoint().Port>0,"independent candidate remains readable");}
 }
 finally {foreach(var (c,p) in candidates){c.Dispose();AssertClosed(p);}foreach(var s in clients)s.Dispose();}
}
Done("five actual own clients and NEW independent candidate lifetime after acceptor disposal");

foreach(var point in Enum.GetValues<NewAcceptCandidateFault>().Where(x=>x!=NewAcceptCandidateFault.None))
using(var a=Create())using(var client=Connect(a))
{
 var p=new NewAcceptCandidateProbe{Fault=point};bool caught=false;
 try{a.New_AcceptCandidate(out var c,out int error,p);}catch(NewAcceptCandidateInjectedException){caught=true;newFailures++;}
 Check(caught,"NEW managed boundary exception not native status");AssertClosed(p);
 Equal(p.AcceptedHandle is null,point==NewAcceptCandidateFault.BeforeAccept,"only pre-accept fault acquired nothing");Check(p.Steps[p.Count-1]==NewAcceptCandidateStep.ListenerReleased,"listener borrow released after fault");
 Check(Open(a.New_SnapshotForTest.Field14!.Value),"fault keeps listener alive");
}
foreach(var kind in Enum.GetValues<NewAcceptMetadataFault>().Where(x=>x!=NewAcceptMetadataFault.None))
using(var a=Create())using(var client=Connect(a))
{
 var p=new NewAcceptCandidateProbe{MetadataFault=kind};bool caught=false;
 try{a.New_AcceptCandidate(out var c,out int error,p);}catch(InvalidOperationException){caught=true;newFailures++;}
 Check(caught,"labelled NEW malformed metadata refusal");Equal(p.ActualLength,16u,"actual OS metadata retained separately from NEW injected corrupt view");Equal(p.ActualPeer.Family,(ushort)2,"actual kernel AF_INET not fabricated fault");AssertClosed(p);
}
Done("managed installation/wrapper/publication faults and explicit NEW metadata refusals close real candidates");

// Cause a real Socket(handle) validation failure by retiring our own accepted
// handle at the safe after-install barrier. A different owner then naturally
// reuses the integer. Cleanup must not close that unrelated new lifetime.
using(var a=Create())using(var client=Connect(a))
{
 var p=new NewAcceptCandidateProbe{PauseAfterInstall=true};var work=Task.Run(()=>a.New_AcceptCandidate(out var c,out int error,p));
 Check(p.Installed.Wait(5000),"constructor-failure fixture installed");int oldFd=Fd(p.AcceptedHandle!);p.AcceptedHandle!.Dispose();Check(!Open(oldFd),"test retired only its own candidate handle");
 var held=new List<Socket>();bool reused=false;
 try
 {
  for(int i=0;i<64&&!reused;i++){var replacement=new Socket(AddressFamily.InterNetwork,SocketType.Stream,ProtocolType.Tcp);held.Add(replacement);reused=Fd(replacement.SafeHandle)==oldFd;}
  Check(reused,"natural fd reuse after own handle retirement");p.ContinueInstall.Set();bool thrown=false;try{work.GetAwaiter().GetResult();}catch(ArgumentException){thrown=true;}
  Check(thrown,"real Socket constructor rejects same retired handle");Check(Open(oldFd),"wrapper-failure cleanup never raw-closes reused integer");Equal(p.DisposeTransitions,1,"one candidate retirement on actual wrapper failure");Check(p.WrappedSocket is null&&p.HandleClosed,"same closed handle remains consumed");
 }
 finally {p.ContinueInstall.Set();foreach(var s in held)s.Dispose();}
}
Done("actual Socket wrapper failure and naturally reused fd avoid double close");

using(var a=Create())using(var client=Connect(a))
{
 var p=new NewAcceptCandidateProbe{PauseAfterInstall=true};var accepting=Task.Run(()=>Accept(a,p));Check(p.Installed.Wait(5000),"concurrent fixture acquired inside acceptor gate");
 var actualGate=typeof(Recovered_KG_SocketServerAcceptor).GetField("gate",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(a)!;bool entered=Monitor.TryEnter(actualGate);if(entered)Monitor.Exit(actualGate);Check(!entered,"real acceptor gate is held across candidate acquisition/publication");
 var began=new ManualResetEventSlim();var disposing=Task.Run(()=>{began.Set();a.Dispose();});Check(began.Wait(5000),"concurrent Dispose started");Check(!disposing.Wait(50),"acceptor Dispose cannot pass locked acquisition/publication");
 p.ContinueInstall.Set();Check(accepting.Wait(5000)&&disposing.Wait(5000),"accept and Dispose both finish");var c=accepting.Result;Check(Open(Fd(p.AcceptedHandle!)),"published connection outlives disposed acceptor");
 Parallel.For(0,32,_=>c.Dispose());AssertClosed(p);bool rejected=false;try{NewLinuxAcceptCandidate.TryAccept(a,out var absent,out int error);}catch(ObjectDisposedException){rejected=true;}Check(rejected,"disposed acceptor refuses before native access");
}
Done("outer gate and handle borrow serialize acceptor disposal; candidate disposal is independent");

foreach(int error in new[]{4,11,0,9,12,23,24,103,104,113})
{
 var expected=error==4?NewAcceptErrorDisposition.Retry:error==11?NewAcceptErrorDisposition.WouldBlock:NewAcceptErrorDisposition.Fatal;
 Equal(NewNativeAccept.ClassifyError(error),expected,"labelled error model preserves source retry distinction");
}
var dirty=new NewNativePeer{Family=2,PortNetworkOrder=123,AddressNetworkOrder=456,Zero=789};uint dirtyLength=999;
foreach(int error in new[]{4,4,11})
{
 NewNativeAccept.Reset(out dirty,out dirtyLength);Check(dirty.Family==0&&dirty.PortNetworkOrder==0&&dirty.AddressNetworkOrder==0&&dirty.Zero==0&&dirtyLength==16,"model each EINTR-loop attempt clears16 and resets length16");
 if(NewNativeAccept.ClassifyError(error)==NewAcceptErrorDisposition.Retry){dirty.Zero=ulong.MaxValue;dirtyLength=uint.MaxValue;}
}
Done("labelled model-only EINTR/rare native errors and per-attempt reset");

for(int i=0;i<8;i++)using(var a=Create())using(var client=Connect(a)){var p=new NewAcceptCandidateProbe();using var c=Accept(a,p);}
var libBefore=NewPinnedSystemLibc.NewCountsForTest;int countBefore=Directory.GetFiles("/proc/self/fd").Length;
for(int i=0;i<64;i++)using(var a=Create())using(var client=Connect(a))
{
 var p=new NewAcceptCandidateProbe();var c=Accept(a,p);c.Dispose();AssertClosed(p);
 Equal(NewLinuxAcceptCandidate.TryAccept(a,out var absent,out int error),NewAcceptCandidateStatus.WouldBlock,"repeated actual drained queue");realWouldBlock++;Check(absent is null&&error==11,"repeated errno11");
}
int countAfter=Directory.GetFiles("/proc/self/fd").Length;Equal(countAfter,countBefore,"no growth after64 actual accepted/drained lifetimes");Equal(NewPinnedSystemLibc.NewCountsForTest,libBefore,"accept export uses existing held libc without extra loads");
Done("real lifetime repetition keeps fd inventory and held libc ownership stable");
Console.WriteLine($"RESULT scenarios={scenarios} assertions={checks}");
Console.WriteLine(JsonSerializer.Serialize(new{scenarios,checks,realAccepted,realWouldBlock,newFailures,flagsBeforeWrapper=flagsBefore,flagsAfterWrapper=flagsAfter,fdFlagsBeforeWrapper=fdFlagsBefore,fdFlagsAfterWrapper=fdFlagsAfter,countBefore,countAfter,sourceHelperCompleted=false,setupSends=0,epollRegistrations=0,asyncInstalls=0,signalMutations=0,originalExecuted=false,rareErrorsModelOnly=true}));

internal static class NativeRead
{
 [DllImport("libc.so.6",EntryPoint="fcntl",CallingConvention=CallingConvention.Cdecl,SetLastError=true)]
 internal static extern int Fcntl(int descriptor,int command);
}

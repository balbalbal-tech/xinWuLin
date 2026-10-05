using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.InteropServices;
using System.Text.Json;
using Jianxia2.Server.GS;

int checks = 0, scenarios = 0, actualOwners = 0, occupiedErrors = 0, injected = 0;
void Check(bool value, string why) { checks++; if (!value) throw new Exception(why); }
void Equal<T>(T a, T b, string why) => Check(EqualityComparer<T>.Default.Equals(a,b), $"{why}: {a} != {b}");
void Done(string name) { scenarios++; Console.WriteLine("PASS " + name); }
int Start(NewAcceptorProbe p, out Recovered_KG_SocketServerAcceptor? owner, int port = 0)
{ int r = Recovered_KG_SocketServerAcceptor.New_InitForTest("127.0.0.1", port, 11, 12, 13, int.MinValue, int.MaxValue, out owner, p); if (r == 1) actualOwners++; return r; }
bool Open(int fd) => NativeReadOnly.FcntlGetFd(fd,1) != -1;
void Closed(NewAcceptorProbe p)
{
    if (p.Listener.ActualDescriptor is int l) Check(!Open(l), "actual listener fd closed");
    if (p.EpollDescriptor is int e && e != -1) Check(!Open(e), "actual epoll fd closed");
}
int Index(NewAcceptorProbe p, NewAcceptorStep step) => Array.IndexOf(p.Steps, step, 0, p.Count);
void CheckCleanup(NewAcceptorProbe p)
{
    Equal(p.Listener.CloseCount,1,"one listener cleanup");
    Equal(p.Candidate!.New_SnapshotForTest.Field14,-1,"source listener cleanup value");
    if (p.EpollDescriptor is int ep && ep != -1)
    {
        Equal(p.CloseCalls,1,"one actual epoll close"); Equal(p.CloseResult,0,"ordinary real close result"); Equal(p.CloseError,0,"ordinary close has no error");
        Check(Index(p,NewAcceptorStep.EpollClosed) < Index(p,NewAcceptorStep.ListenerCleanup),"actual epoll close precedes listener cleanup");
    }
    Closed(p);
}

if (args.Length != 0)
{
    if (args[0] == "--resolver-conflict") NativeLibrary.SetDllImportResolver(typeof(Recovered_KG_SocketServerAcceptor).Assembly, (_,_,_)=>0);
    else if (args[0] == "--binding-failure") NewPinnedSystemLibc.NewFailAfterLoadForTest = true;
    else throw new Exception("Unknown isolated mode");
    var p = new NewAcceptorProbe(); bool rejected=false;
    try { Start(p,out var unused); } catch (PlatformNotSupportedException) { rejected=true; }
    Check(rejected,"isolated real binding failure refused"); Check(p.Candidate is null,"no candidate constructed before failed binding");
    Equal(NewPinnedSystemLibc.NewCountsForTest,(1,1,0),"failed load reference freed and no owner published");
    Console.WriteLine($"RESULT isolatedBinding assertions={checks}"); return;
}

List<(OpCode Op,object? Operand)> Instructions(MethodInfo method)
{
    var table=typeof(OpCodes).GetFields(BindingFlags.Public|BindingFlags.Static).Where(f=>f.FieldType==typeof(OpCode)).Select(f=>(OpCode)f.GetValue(null)!).ToDictionary(o=>unchecked((ushort)o.Value));
    var bytes=method.GetMethodBody()!.GetILAsByteArray()!;var output=new List<(OpCode,object?)>();int offset=0;
    while(offset<bytes.Length)
    {
        ushort value=bytes[offset++];if(value==0xfe)value=(ushort)(0xfe00|bytes[offset++]);var op=table[value];object? operand=null;
        int count=op.OperandType switch
        { OperandType.InlineNone=>0,OperandType.ShortInlineBrTarget or OperandType.ShortInlineI or OperandType.ShortInlineVar=>1,
          OperandType.InlineVar=>2,OperandType.InlineI8 or OperandType.InlineR=>8,OperandType.InlineSwitch=>checked(4+4*BitConverter.ToInt32(bytes,offset)),_=>4 };
        if(op.OperandType==OperandType.InlineMethod)operand=method.Module.ResolveMethod(BitConverter.ToInt32(bytes,offset));
        else if(op.OperandType==OperandType.InlineI)operand=BitConverter.ToInt32(bytes,offset);
        else if(op.OperandType==OperandType.ShortInlineBrTarget)operand=(int)unchecked((sbyte)bytes[offset]);
        else if(op.OperandType==OperandType.InlineBrTarget)operand=BitConverter.ToInt32(bytes,offset);
        else if(op.OperandType==OperandType.InlineField)operand=method.Module.ResolveField(BitConverter.ToInt32(bytes,offset));
        output.Add((op,operand));offset+=count;
    }
    return output;
}
var ownedType=typeof(NewOwnedEpoll);
var acquire=Instructions(ownedType.GetMethod("Acquire",BindingFlags.NonPublic|BindingFlags.Static)!);
int createIndex=acquire.FindIndex(x=>x.Operand is MethodBase m&&m.Name=="EpollCreate");
Check(createIndex>0&&acquire[createIndex-1].Op==OpCodes.Ldc_I4&&Equals(acquire[createIndex-1].Operand,256),"compiled actual epoll_create argument256");
Check(acquire.FindIndex(x=>x.Op==OpCodes.Newobj&&x.Operand is ConstructorInfo c&&c.DeclaringType==ownedType)<createIndex,"invalid SafeHandle wrapper allocated before real epoll_create");
var release=Instructions(ownedType.GetMethod("ReleaseHandle",BindingFlags.NonPublic|BindingFlags.Instance)!);
int closeIndex=release.FindIndex(x=>x.Operand is MethodBase m&&m.Name=="Close");
Check(release.FindIndex(x=>x.Op==OpCodes.Stfld&&x.Operand is FieldInfo f&&f.Name=="handle")<closeIndex,"compiled handle retirement precedes native close");
Equal(release.Count(x=>x.Operand is MethodBase m&&m.Name=="Close"),1,"one compiled close invocation");
Check(!release.Any(x=>(x.Op.FlowControl is FlowControl.Branch or FlowControl.Cond_Branch&&x.Operand is int delta&&delta<0)||x.Op==OpCodes.Newobj),"no close retry loop or release allocation");
Check(Instructions(ownedType.GetProperty("IsInvalid")!.GetMethod!).Any(x=>x.Op==OpCodes.Ldc_I4_M1),"invalid sentinel exactly -1, not fd0");
foreach(var name in new[]{"EpollCreate","Close"})
{
    var method=ownedType.GetMethod(name,BindingFlags.NonPublic|BindingFlags.Static)!;var import=method.GetCustomAttribute<DllImportAttribute>()!;
    Check(method.IsPrivate&&method.ReturnType==typeof(int)&&method.GetParameters().Single().ParameterType==typeof(int),"private int(int) ABI");
    Check(import.CallingConvention==CallingConvention.Cdecl&&import.SetLastError&&import.Value=="libc.so.6","pinned Cdecl import with immediate error support");
}
var initInstructions=Instructions(typeof(Recovered_KG_SocketServerAcceptor).GetMethod("Init",BindingFlags.NonPublic|BindingFlags.Static)!);
int clearCall=initInstructions.FindIndex(x=>x.Operand is MethodBase m&&m.DeclaringType==typeof(NewAcceptorContainer)&&m.Name=="Clear");
int signalRead=initInstructions.FindIndex(x=>x.Operand is MethodBase m&&m.DeclaringType==typeof(File)&&m.Name=="ReadAllText");
int acquireCall=initInstructions.FindIndex(x=>x.Operand is MethodBase m&&m.DeclaringType==ownedType&&m.Name=="Acquire");
Check(clearCall>=0&&clearCall<signalRead&&signalRead<acquireCall,"compiled real Clear then self-status read then epoll acquire");
Done("compiled native ABI, epoll size, preallocated owner, -1 sentinel and one-shot close");

var api=typeof(Recovered_KG_SocketServerAcceptor);
Check(api.IsSealed && api.GetConstructors().Length==0,"public fresh-only sealed owner");
Check(!api.GetFields(BindingFlags.Public|BindingFlags.Instance|BindingFlags.Static).Any(),"no public fields");
foreach(var m in api.GetMethods(BindingFlags.Public|BindingFlags.DeclaredOnly|BindingFlags.Instance|BindingFlags.Static))
{
    Check(m.Name is "Recovered_Init" or "Recovered_UnInit" or "Dispose" or "New_CopyLocalEndPoint","bounded public API");
    Check(m.ReturnType!=typeof(Socket)&&m.ReturnType!=typeof(SafeHandle)&&!typeof(Delegate).IsAssignableFrom(m.ReturnType),"no borrowed socket/handle/callback");
}
int stdinBefore=NativeReadOnly.FcntlGetFd(0,1);
using(var ctor=Recovered_KG_SocketServerAcceptor.New_ConstructorForTest())
{
    var s=ctor.New_SnapshotForTest;
    Check(s.Field14 is null&&s.Field20 is null&&s.Field40 is null&&s.Field08 is null,"constructor source scalars Unknown");
    Equal(s.Count,0,"constructor empty vector"); Equal(s.Capacity,0,"constructor no vector capacity");
    Equal(ctor.Recovered_UnInit(),1,"empty owner uninit success");
    Check(ctor.New_SnapshotForTest.Field14 is null&&ctor.New_SnapshotForTest.Field20 is null,"empty actual ownership never invents fd source writes");
}
Equal(NativeReadOnly.FcntlGetFd(0,1),stdinBefore,"unknown source fd never closes stdin");
var vector=new NewAcceptorContainer { Storage=[new(){Events=111,Key=0x1111222233334444},new(){Events=222,Key=0x5555666677778888},new(){Events=333,Key=0x9999aaaabbbbcccc},new(){Events=444,Key=0xddddeeeeffff0000}], Count=3 };var storage=vector.Storage;var retainedBytes=MemoryMarshal.AsBytes(storage.AsSpan()).ToArray();
vector.Clear(); Equal(vector.Count,0,"Clear end equals begin"); Equal(vector.Capacity,4,"Clear retains capacity"); Check(ReferenceEquals(storage,vector.Storage)&&MemoryMarshal.AsBytes(vector.Storage.AsSpan()).SequenceEqual(retainedBytes),"trivial Clear retains allocation and element bytes");
Done("private fresh owner, source Unknown, safe empty cleanup and retained-capacity Clear");

var success=new NewAcceptorProbe();Equal(Start(success,out var live),1,"real init succeeds");
using(live!)
{
    var s=live!.New_SnapshotForTest;
    Equal(s.Field08,11,"parameter08 copied");Equal(s.Field0c,12,"parameter0c copied");Equal(s.Field10,13,"parameter10 copied");
    Equal(s.Field18,int.MinValue,"mode18 unrestricted source copy");Equal(s.Field1c,int.MaxValue,"mode1c unrestricted source copy");Equal(s.Field40,0,"success field40 zero");
    Check(s.Field14 is >=0&&s.Field20 is >=0&&s.Field14!=s.Field20,"distinct actual listener and epoll descriptors");
    Check(Open(s.Field14!.Value)&&Open(s.Field20!.Value),"both actual fds open");
    Equal(new FileInfo($"/proc/self/fd/{s.Field20}").LinkTarget,"anon_inode:[eventpoll]","actual epoll identity");
    Check(new FileInfo($"/proc/self/fd/{s.Field14}").LinkTarget!.StartsWith("socket:["),"actual socket identity");
    Check(success.Listener.NonblockingSucceeded,"real nonblocking completed");
    var seq=success.Listener.Steps.Take(success.Listener.Count).ToArray();
    Check(seq.SequenceEqual(new[]{NewListenerSourceStep.InitialZero,NewListenerSourceStep.FactoryOutput,NewListenerSourceStep.BeforeNonblocking,NewListenerSourceStep.NonblockingCompleted}),"factory fd output before nonblock exact prefix");
    Check(Index(success,NewAcceptorStep.Clear)<Index(success,NewAcceptorStep.SigIgnObserved)&&Index(success,NewAcceptorStep.SigIgnObserved)<Index(success,NewAcceptorStep.EpollReturned)&&Index(success,NewAcceptorStep.EpollReturned)<Index(success,NewAcceptorStep.Field40Zero),"Clear, signal observation, epoll, zero order");
    var ep=live.New_CopyLocalEndPoint();Check(ep.Port>0&&ep.Address.Equals(IPAddress.Loopback),"own actual ephemeral endpoint");
    ep.Port=1;ep.Address=IPAddress.Any;var copy=live.New_CopyLocalEndPoint();Check(copy.Port!=1&&copy.Address.Equals(IPAddress.Loopback),"endpoint copy cannot mutate listener");
    // Real kernel occupied-bind failure, no accept/client setup operation.
    var failed=new NewAcceptorProbe();Equal(Start(failed,out var absent,copy.Port),0,"actual occupied bind maps to0");occupiedErrors++;
    Check(absent is null,"actual failure publishes no owner");Equal(failed.Candidate!.New_SnapshotForTest.Field20,null,"factory failure retains source epoll Unknown");
    Equal(failed.Listener.BeforeCloseValue,0,"factory failure before output leaves initial zero until local close");Check(failed.Listener.FactoryOutput is null,"failed factory never writes real output");
    Check(failed.Listener.Steps.Take(failed.Listener.Count).SequenceEqual(new[]{NewListenerSourceStep.InitialZero,NewListenerSourceStep.BeforeClose,NewListenerSourceStep.Closed,NewListenerSourceStep.FactoryFailureMinusOne}),"local cleanup before factory -1 output");
    CheckCleanup(failed);Check(Open(s.Field14!.Value)&&Open(s.Field20!.Value),"failure never closes existing owner");
}
CheckCleanup(success);Equal(success.Candidate!.Recovered_UnInit(),1,"repeated UnInit returns1");success.Candidate.Dispose();Equal(success.CloseCalls,1,"repeat no native close");
bool disposed=false;try{success.Candidate.New_CopyLocalEndPoint();}catch(ObjectDisposedException){disposed=true;}Check(disposed,"disposed endpoint refuses");
Done("actual own loopback and epoll acquisition, source prefix, occupied port, copied endpoint and cleanup");

foreach(var point in new[]{NewListenerFailurePoint.BeforeSocketCreate,NewListenerFailurePoint.AfterSocketCreate,NewListenerFailurePoint.AfterReuseAddress,NewListenerFailurePoint.AfterBind,NewListenerFailurePoint.AfterListen,NewListenerFailurePoint.AfterNonblocking,NewListenerFailurePoint.BeforeOwnershipPublication})
{
    var p=new NewAcceptorProbe();p.Listener.FactoryFault=point;bool caught=false;
    try{Start(p,out var unused);}catch(NewInjectedListenerFailure){caught=true;injected++;}
    Check(caught,"NEW managed listener failure remains exception");Equal(p.Candidate!.New_SnapshotForTest.Field20,null,"no invented epoll value before return from listener");Equal(p.Candidate.New_SnapshotForTest.Field40,null,"no invented field40 on failure");
    if(point!=NewListenerFailurePoint.BeforeSocketCreate)CheckCleanup(p);else Equal(p.Listener.CloseCount,0,"unacquired resource not closed");
    bool factory=point is not (NewListenerFailurePoint.AfterNonblocking or NewListenerFailurePoint.BeforeOwnershipPublication);
    Equal(p.Listener.FactoryOutput is null,factory,"only successful factory publishes fd");
    Equal(p.Listener.Steps[p.Listener.Count-1],factory?NewListenerSourceStep.FactoryFailureMinusOne:NewListenerSourceStep.CallerCleanupMinusOne,"distinct terminal source write reason");
}
var nonblock=new NewAcceptorProbe();nonblock.Listener.FailBeforeNonblocking=true;bool nonblockCaught=false;
try{Start(nonblock,out var unused);}catch(NewAcceptorListenerInjectedException){nonblockCaught=true;injected++;}
Check(nonblockCaught,"NEW nonblock boundary exception preserved");Check(nonblock.Listener.FactoryOutput is >=0,"real factory fd already written");Equal(nonblock.Listener.BeforeCloseValue,nonblock.Listener.FactoryOutput,"nonblock failure retains actual fd until caller cleanup");Check(nonblock.Listener.BeforeCloseBlocking&&!nonblock.Listener.NonblockingSucceeded,"failed-before-nonblock actual blocking prefix");
Check(nonblock.Listener.Steps.Take(nonblock.Listener.Count).SequenceEqual(new[]{NewListenerSourceStep.InitialZero,NewListenerSourceStep.FactoryOutput,NewListenerSourceStep.BeforeNonblocking,NewListenerSourceStep.BeforeClose,NewListenerSourceStep.Closed,NewListenerSourceStep.CallerCleanupMinusOne}),"nonblock prefix never collapsed into factory -1 prefix");
Equal(nonblock.Candidate!.New_SnapshotForTest.Field20,null,"nonblock failure leaves epoll Unknown");CheckCleanup(nonblock);
Done("real listener acquisition and NEW injected factory/nonblock/publication prefixes");

foreach(var point in Enum.GetValues<NewAcceptorFailure>().Where(x=>x!=NewAcceptorFailure.None))
{
    var p=new NewAcceptorProbe{Failure=point};bool caught=false;
    try{Start(p,out var unused);}catch(NewAcceptorInjectedException){caught=true;injected++;}
    Check(caught,"NEW acceptor managed failure distinct from0");CheckCleanup(p);
    Equal(p.Candidate!.New_SnapshotForTest.Field20,-1,"epoll initialized or retired after successful nonblock");
    Equal(p.Candidate.New_SnapshotForTest.Field40,point==NewAcceptorFailure.BeforePublication?0:null,"field40 only written after acquired epoll, before publication");
    Equal(p.CloseCalls,point==NewAcceptorFailure.BeforeEpollAcquire?0:1,"real acquisition count before failure");
}
var signal=new NewAcceptorProbe{RejectSigIgn=true};bool signalCaught=false;
try{Start(signal,out var unused);}catch(InvalidOperationException){signalCaught=true;}
Check(signalCaught,"NEW read-only signal refusal exception");CheckCleanup(signal);Equal(signal.EpollDescriptor,null,"refusal before epoll creation");Equal(signal.Candidate!.New_SnapshotForTest.Field20,-1,"signal refusal after source -1 and Clear");Equal(signal.Candidate.New_SnapshotForTest.Field40,null,"signal refusal before source40 zero");
Check(Recovered_LinuxMode0SetupSender.NewSigIgnHasPipeIgnore(File.ReadAllText("/proc/self/status")),"actual self signal observation still ignored");
Done("post-Clear signal refusal and epoll acquisition/publication fault cleanup");

foreach(var values in new[]{(0,2,3),(1,0,3),(1,2,0),(-1,2,3)})
{
    var p=new NewAcceptorProbe();bool caught=false;
    try{Recovered_KG_SocketServerAcceptor.New_InitForTest("127.0.0.1",0,values.Item1,values.Item2,values.Item3,0,0,out var unused,p);}catch(ArgumentOutOfRangeException){caught=true;}
    Check(caught&&p.Candidate is null,"NEW source parameter refusal before owner");
}
foreach(var address in new[]{"0.0.0.0","localhost","127.1"})
{
    var p=new NewAcceptorProbe();bool caught=false;
    try{Recovered_KG_SocketServerAcceptor.New_InitForTest(address,0,1,2,3,0,0,out var unused,p);}catch(ArgumentException){caught=true;}
    Check(caught,"NEW endpoint refusal distinct from0");Equal(p.Listener.CloseCount,0,"invalid endpoint opens nothing");Equal(p.Candidate!.New_SnapshotForTest.Field20,null,"invalid endpoint leaves epoll Unknown");
}
Done("NEW parameter and endpoint refusals remain exceptions without descriptor ownership");

var concurrent=new NewAcceptorProbe();Equal(Start(concurrent,out var shared),1,"concurrent fixture acquired");
Parallel.For(0,64,_=>shared!.Dispose());CheckCleanup(concurrent);Equal(concurrent.CloseCalls,1,"concurrent Dispose exactly one epoll close");
var old=new NewAcceptorProbe();Equal(Start(old,out var former),1,"reuse old owner acquired");int oldFd=old.EpollDescriptor!.Value;former!.Dispose();
bool reused=false;
for(int i=0;i<256&&!reused;i++)
{
    var current=new NewAcceptorProbe();Equal(Start(current,out var replacement),1,"natural reuse owner acquired");using(replacement!)
    {
        if(current.EpollDescriptor==oldFd||current.Listener.ActualDescriptor==oldFd)
        {reused=true;Parallel.For(0,32,_=>former.Dispose());Check(Open(oldFd),"old owner cannot reclose naturally reused integer");Equal(old.CloseCalls,1,"old epoll close count never grows");}
    }
    CheckCleanup(current);
}
Check(reused,"observed natural fd reuse without closing stdin or selecting fd");
Done("concurrent Dispose and actual natural fd reuse preserve new owner's fd");

// Pure model only: native -1 is invalid,0 is valid; failed close still retires.
// This never installs a modeled descriptor into a live SafeHandle or calls close.
foreach(int fd in new[]{-1,0,17})foreach(int error in new[]{0,4,9,5})
{
    var model=new RetirementModel(fd);model.Dispose(error);model.Dispose(error);Equal(model.Calls,fd==-1?0:1,"model close once including fd0 and EINTR");Equal(model.LastError,fd==-1?0:error,"model preserves real-call-shaped error");Check(model.Retired,"model permanently retired");
}
Done("labelled model-only fd0 and rare close errors; no fabricated live resources");

for(int i=0;i<8;i++){Equal(Start(new(),out var warm),1,"warm");warm!.Dispose();}
int before=Directory.GetFiles("/proc/self/fd").Length;
for(int i=0;i<64;i++)
{
    var p=new NewAcceptorProbe();Equal(Start(p,out var owner),1,"loop actual acquired");owner!.Dispose();CheckCleanup(p);
    var f=new NewAcceptorProbe{Failure=NewAcceptorFailure.AfterEpollAcquire};try{Start(f,out var unused);}catch(NewAcceptorInjectedException){injected++;}CheckCleanup(f);
}
int after=Directory.GetFiles("/proc/self/fd").Length;Equal(after,before,"real repeated success and post-epoll-failure no fd growth");
Done("128 repeated real resource lifetimes keep descriptor inventory stable");
Console.WriteLine($"RESULT scenarios={scenarios} assertions={checks}");
Console.WriteLine(JsonSerializer.Serialize(new{scenarios,checks,actualOwners,occupiedErrors,injected,descriptorCountBefore=before,descriptorCountAfter=after,naturalDescriptorReuse=reused,ownLoopbackOnly=true,acceptCalls=0,epollCtlCalls=0,signalMutations=0,originalExecuted=false,modelOnlyFd0AndCloseErrors=true}));

internal static class NativeReadOnly
{
    [DllImport("libc.so.6",EntryPoint="fcntl",CallingConvention=CallingConvention.Cdecl,SetLastError=true)]
    internal static extern int FcntlGetFd(int descriptor,int command);
}
internal sealed class RetirementModel(int descriptor)
{
    internal bool Retired;internal int Calls,LastError;
    internal void Dispose(int returnedError){if(Retired)return;Retired=true;if(descriptor==-1)return;Calls++;LastError=returnedError;}
}

using System.Net;
using System.Buffers.Binary;
using System.Net.Sockets;
using System.Text.Json;
using System.Reflection;
using System.Reflection.Emit;
using Jianxia2.Server.GS;

int checks=0,scenarios=0,actualCreated=0,actualAccepted=0,closeReadbacks=0,actualOsErrors=0,injectedFailures=0;
void Check(bool value,string description){checks++;if(!value)throw new Exception(description);}
void Equal<T>(T a,T b,string why)=>Check(EqualityComparer<T>.Default.Equals(a,b),$"{why}: {a} != {b}");
Equal(Recovered_LinuxX64LoopbackListener.SourceListenBacklogArgument,8,"source listen argument constant");
void Done(string name){scenarios++;Console.WriteLine("PASS "+name);}
int ReadRawInt(Socket socket,int option)
{
    Span<byte> raw=stackalloc byte[4];Equal(socket.GetRawSocketOption(1,option,raw),4,"actual raw option size");return BinaryPrimitives.ReadInt32LittleEndian(raw);
}
void ObserveClose(Socket socket)
{
    Check(!socket.SafeHandle.IsClosed,"real descriptor still open before close");
    Span<byte> raw=stackalloc byte[8];Equal(socket.GetRawSocketOption(1,13,raw),8,"raw SO_LINGER bytes");
    Check(BinaryPrimitives.ReadInt32LittleEndian(raw)==1&&BinaryPrimitives.ReadInt32LittleEndian(raw[4..])==0,"actual raw SO_LINGER(1,0) readback before close");closeReadbacks++;
}
void WouldBlock(Socket socket)
{
    bool blocked=false;
    try { using var unexpected=socket.Accept();throw new Exception("No own peer was pending"); }
    catch(SocketException e){Equal(e.SocketErrorCode,SocketError.WouldBlock,"actual nonblocking Accept error");blocked=true;}
    Check(blocked,"empty Accept must not block or synthesize a connection");
}
async Task ExerciseOwnClient(Socket listener)
{
    using var deadline=new CancellationTokenSource(TimeSpan.FromSeconds(5));
    var endpoint=(IPEndPoint)listener.LocalEndPoint!;
    using var client=new Socket(AddressFamily.InterNetwork,SocketType.Stream,ProtocolType.Tcp);
    await client.ConnectAsync(endpoint,deadline.Token);
    using var accepted=await listener.AcceptAsync(deadline.Token);actualAccepted++;
    Equal(accepted.ProtocolType,ProtocolType.Tcp,"real accepted Socket retains normalized TCP metadata");
    Check(Equals(accepted.RemoteEndPoint,client.LocalEndPoint)&&Equals(accepted.LocalEndPoint,client.RemoteEndPoint),"actual accepted socket is own peer");
    byte[] sent=[1,2,3,4,5,6,7,8,9];int n=0;
    while(n<sent.Length)n+=await client.SendAsync(sent.AsMemory(n),SocketFlags.None,deadline.Token);
    var observed=new byte[sent.Length];n=0;while(n<observed.Length){int r=await accepted.ReceiveAsync(observed.AsMemory(n),SocketFlags.None,deadline.Token);Check(r>0,"actual receive progress");n+=r;}
    Check(sent.SequenceEqual(observed),"actual own-peer bytes unchanged");
}

List<(OpCode Op,object? Operand)> Instructions(MethodInfo method)
{
    var table=typeof(OpCodes).GetFields(BindingFlags.Public|BindingFlags.Static).Where(f=>f.FieldType==typeof(OpCode)).Select(f=>(OpCode)f.GetValue(null)!).ToDictionary(o=>unchecked((ushort)o.Value));
    var bytes=method.GetMethodBody()!.GetILAsByteArray()!;var output=new List<(OpCode,object?)>();int offset=0;
    while(offset<bytes.Length)
    {
        ushort value=bytes[offset++];if(value==0xfe)value=(ushort)(0xfe00|bytes[offset++]);var op=table[value];object? operand=null;
        int count=op.OperandType switch
        {
            OperandType.InlineNone=>0,OperandType.ShortInlineBrTarget or OperandType.ShortInlineI or OperandType.ShortInlineVar=>1,
            OperandType.InlineVar=>2,OperandType.InlineI8 or OperandType.InlineR=>8,
            OperandType.InlineSwitch=>checked(4+4*BitConverter.ToInt32(bytes,offset)),_=>4
        };
        if(op.OperandType==OperandType.InlineMethod)operand=method.Module.ResolveMethod(BitConverter.ToInt32(bytes,offset));
        else if(op.OperandType==OperandType.InlineI)operand=BitConverter.ToInt32(bytes,offset);
        output.Add((op,operand));offset+=count;
    }
    return output;
}
var creation=Instructions(typeof(Recovered_LinuxX64LoopbackListener).GetMethod("CreateCore",BindingFlags.Static|BindingFlags.NonPublic)!);
var listen=creation.Select((x,i)=>(x,i)).Single(x=>x.x.Operand is MethodBase m&&m.DeclaringType==typeof(Socket)&&m.Name==nameof(Socket.Listen));
Equal(creation[listen.i-1].Op,OpCodes.Ldc_I4_8,"actual compiled Listen argument is8");
var close=Instructions(typeof(Recovered_LinuxX64LoopbackListener).GetMethod("CloseOwnedSocket",BindingFlags.Static|BindingFlags.NonPublic)!);
int rawSet=close.FindIndex(x=>x.Operand is MethodBase m&&m.DeclaringType==typeof(Socket)&&m.Name==nameof(Socket.SetRawSocketOption));
int actualDispose=close.FindIndex(x=>x.Operand is MethodBase m&&m.Name==nameof(IDisposable.Dispose));
Check(rawSet>=0&&actualDispose>rawSet,"compiled raw linger call precedes actual Dispose finally");
Done("compiled Listen(8) argument and raw-linger-before-close order");

int mappedReuseAddress,mappedReusePort;
foreach(var requested in new[]{ProtocolType.Unspecified,ProtocolType.Tcp})
{
    using var actual=new Socket(AddressFamily.InterNetwork,SocketType.Stream,requested);
    Equal(ReadRawInt(actual,38),6,"source-default and explicit protocol both select actual kernel TCP");
    Equal(actual.ProtocolType,requested,"managed metadata preserves requested protocol value");
}

using(var mapped=new Socket(AddressFamily.InterNetwork,SocketType.Stream,ProtocolType.Tcp))
{
    mapped.SetSocketOption(SocketOptionLevel.Socket,SocketOptionName.ReuseAddress,true);
    mappedReuseAddress=ReadRawInt(mapped,2);mappedReusePort=ReadRawInt(mapped,15);
    Console.WriteLine(JsonSerializer.Serialize(new{Framework=System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription,MappedReuseAddress=mappedReuseAddress,MappedReusePort=mappedReusePort,ObservationOnly=true}));
}

foreach(string address in new[]{"127.0.0.1","127.0.0.2","127.4.5.6"})
{
    Socket? held=null;
    using var owner=Recovered_LinuxX64LoopbackListener.New_CreateWithFault(address,0,NewListenerFailurePoint.None,s=>{held=s;actualCreated++;},ObserveClose);
    var socket=owner.NewBorrowedSocket;Check(ReferenceEquals(held,socket),"same actual socket transferred to owner");
    Equal(socket.AddressFamily,AddressFamily.InterNetwork,"IPv4");Equal(socket.SocketType,SocketType.Stream,"stream");
    Equal(socket.ProtocolType,ProtocolType.Tcp,"managed accepted-stream metadata normalization");
    Equal(ReadRawInt(socket,38),6,"actual kernel protocol remains TCP");
    Equal(ReadRawInt(socket,2),1,"exact raw SO_REUSEADDR readback");
    Equal(ReadRawInt(socket,15),0,"SO_REUSEPORT remains off; no guessed extra option written");
    var endpoint=(IPEndPoint)socket.LocalEndPoint!;Equal(endpoint.Address,IPAddress.Parse(address),"exact requested loopback bind");Check(endpoint.Port>0,"actual ephemeral port assigned");Check(!socket.Blocking,"nonblocking public state");WouldBlock(socket);
    await ExerciseOwnClient(socket);WouldBlock(socket);
    int port=endpoint.Port;owner.Dispose();owner.Dispose();Check(socket.SafeHandle.IsClosed,"success lifetime closed");
    bool disposed=false;try{_=owner.NewBorrowedSocket;}catch(ObjectDisposedException){disposed=true;}Check(disposed,"no post-dispose borrowing");
    using var rebound=Recovered_LinuxX64LoopbackListener.Recovered_Create(address,port);Equal(((IPEndPoint)rebound.NewBorrowedSocket.LocalEndPoint!).Port,port,"actual post-disposal rebind");
}
Done("actual IPv4 socket/options/bind/listen/nonblocking, own accept and post-close rebind");

string?[] invalid=[null,""," ","0.0.0.0","255.255.255.255","192.168.1.1","10.0.0.1","localhost","127.1","2130706433","0x7f000001","0177.0.0.1","127.00.0.1","127.0.0.01","127.0.0.256","127.0.0.-1","127.0.0.+1","127.0.0.1 "," 127.0.0.1","127.0.0.1\0","127.0.0.1.extra","::1","::ffff:127.0.0.1","127.０.0.1",new string('x',1000000)];
foreach(string? address in invalid)
{
    int created=0;bool refused=false;
    try{using var unexpected=Recovered_LinuxX64LoopbackListener.New_CreateWithFault(address!,0,NewListenerFailurePoint.BeforeSocketCreate,_=>created++,_=>throw new Exception("invalid input opened a socket"));}
    catch(ArgumentException){refused=true;}
    Check(refused,"invalid/non-loopback input refused before factory");Equal(created,0,"invalid input no actual descriptor");
}
foreach(int port in new[]{int.MinValue,-1,65536,int.MaxValue})
{
    bool refused=false;try{using var x=Recovered_LinuxX64LoopbackListener.New_CreateWithFault("127.0.0.1",port,NewListenerFailurePoint.BeforeSocketCreate,null,null);}catch(ArgumentOutOfRangeException){refused=true;}Check(refused,"out-of-domain port refused without low16 truncation");
}
foreach(int port in new[]{0,1,65535})
{
    bool valid=false;try{using var x=Recovered_LinuxX64LoopbackListener.New_CreateWithFault("127.0.0.1",port,NewListenerFailurePoint.BeforeSocketCreate,null,null);}catch(NewInjectedListenerFailure e){Equal(e.Point,NewListenerFailurePoint.BeforeSocketCreate,"representable port reaches deliberate pre-create stop");valid=true;}Check(valid,"port boundary validation only, no occupied/privileged port opened");
}
Done("strict bounded address/port domain with no DNS, numeric reinterpretation or all-interface fallback");

foreach(var point in Enum.GetValues<NewListenerFailurePoint>().Where(p=>p!=NewListenerFailurePoint.None))
for(int iteration=0;iteration<12;iteration++)
{
    Socket? created=null;int port=0;int observedClose=0;bool caught=false;
    try
    {
        using var x=Recovered_LinuxX64LoopbackListener.New_CreateWithFault("127.0.0.1",0,point,s=>{created=s;actualCreated++;},s=>
        {
            ObserveClose(s);observedClose++;
            if(point != NewListenerFailurePoint.AfterSocketCreate)
            {
                Equal(ReadRawInt(s,2),1,"source reuse option is already enabled at this operation boundary");
                Equal(ReadRawInt(s,15),0,"source option never enables port sharing at any boundary");
            }
            if(s.LocalEndPoint is IPEndPoint bound)port=bound.Port;
            if(point is NewListenerFailurePoint.AfterNonblocking or NewListenerFailurePoint.BeforeOwnershipPublication){Check(!s.Blocking,"completed nonblocking effect before injected later failure");WouldBlock(s);}
        });
    }
    catch(NewInjectedListenerFailure e){Equal(e.Point,point,"failure preserves NEW injection identity");caught=true;injectedFailures++;}
    Check(caught,"injected boundary did not publish owner");
    if(point==NewListenerFailurePoint.BeforeSocketCreate){Check(created is null,"pre-create no descriptor");Equal(observedClose,0,"no close on uncreated resource");}
    else{Check(created is not null&&created.SafeHandle.IsClosed,"same actual partially constructed socket is closed");Equal(observedClose,1,"one linger-before-close observation");}
    if(port!=0){using var retry=Recovered_LinuxX64LoopbackListener.Recovered_Create("127.0.0.1",port);Equal(((IPEndPoint)retry.NewBorrowedSocket.LocalEndPoint!).Port,port,"failed socket relinquished actual bound endpoint");}
}
Done("84 visibly NEW injected failures after real completed operations, exact cleanup and retry");

using(var first=Recovered_LinuxX64LoopbackListener.Recovered_Create("127.0.0.1",0))
{
    var original=first.NewBorrowedSocket;int port=((IPEndPoint)original.LocalEndPoint!).Port;
    for(int i=0;i<12;i++)
    {
        Socket? failed=null;int closeCount=0;bool actualFailure=false;
        try{using var x=Recovered_LinuxX64LoopbackListener.New_CreateWithFault("127.0.0.1",port,NewListenerFailurePoint.None,s=>{failed=s;actualCreated++;},s=>{ObserveClose(s);closeCount++;});}
        catch(SocketException e){Equal(e.SocketErrorCode,SocketError.AddressAlreadyInUse,"real occupied-port OS error, not injection");actualFailure=true;actualOsErrors++;}
        Check(actualFailure,"second live listener refused");Check(failed is not null&&failed.SafeHandle.IsClosed,"actual OS failure closes its own candidate");Equal(closeCount,1,"actual error has linger before close");Check(!original.SafeHandle.IsClosed,"other owned listener remains live");
    }
    await ExerciseOwnClient(original);WouldBlock(original);
}
Done("12 actual occupied-port OS errors preserve original listener and dispose failed descriptors");

Socket? observed=null;int calls=0;
{
    using var owner=Recovered_LinuxX64LoopbackListener.New_CreateWithFault("127.0.0.1",0,NewListenerFailurePoint.None,s=>{observed=s;actualCreated++;},s=>{ObserveClose(s);calls++;throw new IOException("NEW observer-only test failure");});
    bool caught=false;try{owner.Dispose();}catch(IOException){caught=true;}Check(caught,"test observer failure is visible");Check(observed!.SafeHandle.IsClosed,"observer failure cannot bypass actual close");owner.Dispose();Equal(calls,1,"idempotent disposal after observer failure");
}
Done("NEW observation callback failure still closes in finally and cannot replay disposal");

// Warm the CLR/socket engine before comparing local process descriptor inventory.
for(int i=0;i<8;i++){using var x=Recovered_LinuxX64LoopbackListener.Recovered_Create("127.0.0.1",0);WouldBlock(x.NewBorrowedSocket);}
int before=Directory.GetFiles("/proc/self/fd").Length;
for(int i=0;i<100;i++)
{
    Socket? success=null;using(var x=Recovered_LinuxX64LoopbackListener.New_CreateWithFault("127.0.0.1",0,NewListenerFailurePoint.None,s=>{success=s;actualCreated++;},ObserveClose)){WouldBlock(x.NewBorrowedSocket);}
    Check(success!.SafeHandle.IsClosed,"loop success actual handle closed");
    Socket? failure=null;try{using var x=Recovered_LinuxX64LoopbackListener.New_CreateWithFault("127.0.0.1",0,NewListenerFailurePoint.AfterBind,s=>{failure=s;actualCreated++;},ObserveClose);}catch(NewInjectedListenerFailure){injectedFailures++;}
    Check(failure is not null&&failure.SafeHandle.IsClosed,"loop failure actual handle closed");
}
int after=Directory.GetFiles("/proc/self/fd").Length;Equal(after,before,"actual process descriptor count unchanged after100 success/failure cycles");
Done("200 real success/failure lifetimes leave descriptor inventory unchanged");

Console.WriteLine(JsonSerializer.Serialize(new {scenarios,checks,actualInstrumentedSockets=actualCreated,actualAcceptedOwnPeers=actualAccepted,actualOccupiedPortErrors=actualOsErrors,newInjectedFailures=injectedFailures,lingerReadbacksBeforeActualClose=closeReadbacks,descriptorCountBefore=before,descriptorCountAfter=after,SourceListenBacklogArgument=Recovered_LinuxX64LoopbackListener.SourceListenBacklogArgument,EffectiveKernelBacklogClaimed=false,NativeSetupImplemented=false,NativeExecuted=false}));

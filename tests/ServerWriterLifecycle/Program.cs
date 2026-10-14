using System.Net;
using System.Net.Sockets;
using System.Reflection;
using Jianxia2.BusinessHost;
using Jianxia2.Shared;

bool baseline = args.Contains("--expect-vulnerable");
int checks=0;
void Check(bool value,string name){if(!value)throw new InvalidOperationException(name);checks++;}
foreach(Exception error in new Exception[]{new IOException("injected_partial_write"),new OperationCanceledException("unexpected_writer_cancel"),new ObjectDisposedException("injected_writer"),new InvalidOperationException("unexpected_writer_fault")})
{
    using var fixture=await Fixture.Create(error);
    Task closing=fixture.CallTask("CloseLoop");
    Task reader=FrameCodec.ReadAsync(fixture.Stream,fixture.Stop.Token);
    fixture.Enqueue(FrameCodec.Encode(Op.Pong,[1,2,3]));
    fixture.Enqueue(FrameCodec.Encode(Op.Pong,[4,5,6]));
    Task writer=fixture.CallTask("WriteLoop",fixture.Stop.Token);
    Exception? caught=null;try{await writer.WaitAsync(TimeSpan.FromSeconds(3));}catch(Exception e){caught=e;}
    Check(ReferenceEquals(caught,error),"original writer fault preserved");
    Check(fixture.Stream.Writes==1,"single writer never advances queued frame after partial failure");
    if(baseline)
    {
        Check(!fixture.Stop.IsCancellationRequested&&!closing.IsCompleted&&!reader.IsCompleted,"baseline dead writer leaves reader/socket active");
        fixture.Call("Close");
    }
    await closing.WaitAsync(TimeSpan.FromSeconds(3));
    Check(fixture.Stop.IsCancellationRequested,"writer termination signals connection cancellation");
    try{await reader.WaitAsync(TimeSpan.FromSeconds(3));}catch(Exception e)when(e is OperationCanceledException or IOException or ObjectDisposedException){}
    Check(reader.IsCompleted,"pending server read terminates without client input or timeout");
    byte[] bytes=await fixture.ReadToClose();
    Check(bytes.SequenceEqual(FrameCodec.Encode(Op.Pong,[1,2,3])[..2]),"peer gets only failed frame prefix then EOF");
    fixture.Call("Close");fixture.Call("Close");
    Check(closing.IsCompletedSuccessfully,"repeated close remains idempotent");
}
// Normal cancellation and channel completion are not writer faults, but still
// terminate the peer. Neither may leave a reader alive or send queued bytes.
foreach(bool completeChannel in new[]{false,true})
{
    using var f=await Fixture.Create(null);
    Task closing=f.CallTask("CloseLoop");
    using var stop=new CancellationTokenSource();
    Task writer=f.CallTask("WriteLoop",stop.Token);
    if(completeChannel)f.CompleteChannel();else stop.Cancel();
    try{await writer.WaitAsync(TimeSpan.FromSeconds(3));}catch(OperationCanceledException)when(!completeChannel){}
    if(baseline)f.Call("Close");
    await closing.WaitAsync(TimeSpan.FromSeconds(3));
    Check(f.Stop.IsCancellationRequested,"normal writer exit retires socket");
    Check((await f.ReadToClose()).Length==0,"normal shutdown writes no phantom bytes");
    Check(completeChannel?writer.IsCompletedSuccessfully:writer.IsCanceled,"normal completion/cancellation status preserved");
}
Console.WriteLine($"{(baseline?"REPRODUCED":"PASS")} ServerWriterLifecycle: {checks} checks; real TCP, explicitly injected writer failures, real private Peer methods; no GS execution");

sealed class Fixture:IDisposable
{
    private static readonly Type PeerType=typeof(BusinessServer).GetNestedType("Peer",BindingFlags.NonPublic)!;
    private const BindingFlags Flags=BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance;
    private readonly TcpClient server,remote;
    private readonly object peer;
    internal readonly FailureStream Stream;
    internal CancellationTokenSource Stop=>(CancellationTokenSource)PeerType.GetField("Stop",Flags)!.GetValue(peer)!;
    private Fixture(TcpClient server,TcpClient remote,Exception? error)
    {
        this.server=server;this.remote=remote;
        Func<ushort,CancellationToken,Task> hook=(_,_)=>Task.CompletedTask;
        peer=Activator.CreateInstance(PeerType,Flags,null,[1L,server,(Func<bool>)(()=>false),hook,hook,(Func<long>)(()=>0L),false],null)!;
        Stream=new FailureStream(server.Client,error);
        PeerType.GetField("Stream",Flags)!.SetValue(peer,Stream);
    }
    internal static async Task<Fixture> Create(Exception? error)
    {
        using var listener=new TcpListener(IPAddress.Loopback,0);listener.Start();
        var remote=new TcpClient();await remote.ConnectAsync(IPAddress.Loopback,((IPEndPoint)listener.LocalEndpoint).Port);
        return new(await listener.AcceptTcpClientAsync(),remote,error);
    }
    internal object? Call(string name,params object[] args)=>PeerType.GetMethod(name,Flags)!.Invoke(peer,args);
    internal Task CallTask(string name,params object[] args)=>(Task)Call(name,args)!;
    internal void Enqueue(byte[] frame)=>Call("Enqueue",frame,false,false,false);
    internal void CompleteChannel()
    {
        object channel=PeerType.GetField("_out",Flags)!.GetValue(peer)!;
        object writer=channel.GetType().GetProperty("Writer")!.GetValue(channel)!;
        _=writer.GetType().GetMethod("TryComplete")!.Invoke(writer,[null]);
    }
    internal async Task<byte[]> ReadToClose()
    {
        using var deadline=new CancellationTokenSource(TimeSpan.FromSeconds(3));using var bytes=new MemoryStream();
        await remote.GetStream().CopyToAsync(bytes,deadline.Token);return bytes.ToArray();
    }
    public void Dispose(){Call("Close");server.Dispose();remote.Dispose();Stream.Dispose();Stop.Dispose();}
}
sealed class FailureStream(Socket socket,Exception? error):NetworkStream(socket,ownsSocket:false)
{
    internal int Writes;
    public override async ValueTask WriteAsync(ReadOnlyMemory<byte> bytes,CancellationToken ct=default)
    {
        Interlocked.Increment(ref Writes);
        if(error is null){await base.WriteAsync(bytes,ct);return;}
        await base.WriteAsync(bytes[..2],ct);throw error;
    }
}

using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Text.Json;
using Jianxia2.Client.Networking;
using Jianxia2.Shared;
using static Test;

bool baseline=args.Contains("--expect-vulnerable");
if(args.Contains("--expect-release-race")){QueuedFaultChecks.Run(true);Console.WriteLine(JsonSerializer.Serialize(new{status="REPRODUCED_RELEASE_RACE",checks=Count}));return;}
// A real TCP connection with a deliberately injected NetworkStream writer failure.
// Reflection is test-only: no test seam or new interface is added to production.
foreach(var error in new Exception?[]{new IOException("injected_partial_write"),new OperationCanceledException("injected_write_cancel"),null})
{
 using var pair=new Pair();using var scope=new CancellationTokenSource();
 using var fault=FaultStream.Install(pair.Connection,error);
 var packet=new Packet(47,[1,2,3,4]);var sent=pair.Connection.SendPacketAsync(packet,scope.Token);
 fault.Entered.Task.WaitAsync(TimeSpan.FromSeconds(3)).GetAwaiter().GetResult();scope.Cancel();fault.Release.TrySetResult();sent.GetAwaiter().GetResult();
 if(error is not null)
 {
  if(baseline)
  {
   Check(pair.Connection.Connected&&pair.Connection.Notices.IsEmpty,"baseline retains partial-frame connection after retired-scope fault");
   var next=FrameCodec.Encode(77,[9,8]);pair.Connection.SendPacketAsync(new(77,[9,8])).GetAwaiter().GetResult();
   var got=pair.ReadBytes(2+next.Length);Check(got.SequenceEqual(FrameCodec.Encode(47,packet.Payload)[..2].Concat(next)),"baseline sends new frame after truncated prefix on same TCP stream");
  }
  else
  {
   Until(()=>!pair.Connection.Connected);Check(pair.Connection.CloseReason=="binary_send_io_error","write failure closes captured connection despite scope retirement");
   var bytes=pair.ReadToClose();Check(bytes.SequenceEqual(FrameCodec.Encode(47,packet.Payload)[..2]),"failed stream ends after injected prefix, no subsequent frame");
   Check(pair.Connection.Notices.Count==1,"exactly one disconnect notice");
  }
 }
 else
 {
  Check(pair.Connection.Connected,"scope retirement alone does not cancel started whole frame");
  Check(pair.ReadBytes(8).SequenceEqual(FrameCodec.Encode(47,packet.Payload)),"started frame completes intact after scope cancellation");
 }
}
if(baseline){Console.WriteLine(JsonSerializer.Serialize(new{status="REPRODUCED",checks=Count,issue="retired scope swallows IOException and unexpected write OperationCanceledException; actual TCP receives truncated prefix followed by new frame"}));return;}
// Before-write cancellation is normal and must keep the connection usable.
using(var pair=new Pair())
{
 var gate=SendGate(pair.Connection);gate.Wait();using var scope=new CancellationTokenSource();
 Task cancelled=pair.Connection.SendPacketAsync(new(47,[1]),scope.Token);scope.Cancel();cancelled.GetAwaiter().GetResult();gate.Release();
 Check(pair.Connection.Connected&&pair.Connection.Notices.IsEmpty,"queued scope cancellation is not a network fault");
 pair.Connection.SendPacketAsync(new(49,[2])).GetAwaiter().GetResult();Check(pair.ReadBytes(5).SequenceEqual(FrameCodec.Encode(49,[2])),"cancelled queued frame absent before next-scope packet");
}
// Reconnect retires all old writes; late old-socket failure must not touch new one.
using(var old=new Pair())
{
 using var fault=FaultStream.Install(old.Connection,new IOException("late_old_generation"));
 Task sending=old.Connection.SendPacketAsync(new(47,[1,2,3]));fault.Entered.Task.WaitAsync(TimeSpan.FromSeconds(3)).GetAwaiter().GetResult();
 using var next=new Pair(old.Connection);fault.Release.TrySetResult();sending.GetAwaiter().GetResult();
 Check(old.Connection.Connected&&old.Connection.Notices.IsEmpty,"old writer failure cannot close/notifiy reconnected socket");
 old.Connection.SendPacketAsync(new(49,[4])).GetAwaiter().GetResult();Check(next.ReadBytes(5).SequenceEqual(FrameCodec.Encode(49,[4])),"new generation writer survives old failure");
 Check(old.ReadToClose().Length==2,"old socket contains only old partial frame");
}
using(var old=new Pair())
{
 var gate=SendGate(old.Connection);gate.Wait();Task pending=old.Connection.SendPacketAsync(new(47,[7]));
 using var next=new Pair(old.Connection);Task current=old.Connection.SendPacketAsync(new(49,[8]));gate.Release();Task.WhenAll(pending,current).GetAwaiter().GetResult();
 Check(next.ReadBytes(5).SequenceEqual(FrameCodec.Encode(49,[8])),"old queued bytes cannot enter replacement socket");
}
// Fragmented header/payload, coalesced frames and maximum-size frame use real TCP.
using(var pair=new Pair())
{
 var packets=new[]{new Packet(42,[]),new Packet(49,[1,2,3,4,5]),new Packet(82,Enumerable.Range(0,FrameCodec.MaxPayload).Select(i=>(byte)(i%251)).ToArray())};
 byte[] stream=packets.SelectMany(p=>FrameCodec.Encode(p.Opcode,p.Payload)).ToArray();
 foreach(var chunk in new[]{stream[..1],stream[1..3],stream[3..9],stream[9..]})pair.Send(chunk);
 Until(()=>pair.Connection.Incoming.Count==3);var received=pair.Connection.Incoming.ToArray();
 Check(received.Zip(packets).All(x=>x.First.Opcode==x.Second.Opcode&&x.First.Payload.SequenceEqual(x.Second.Payload)),"TCP fragmentation/coalescing preserves all exact ordered frames");
}
foreach(byte[] incomplete in new[]{new byte[]{8,0},new byte[]{8,0,47,0,1}})
{
 using var pair=new Pair();pair.Send(incomplete);pair.CloseRemote();Until(()=>!pair.Connection.Notices.IsEmpty);
 Check(!pair.Connection.Connected&&pair.Connection.Incoming.IsEmpty,"partial header/payload EOF never publishes an incomplete packet");
}
QueuedFaultChecks.Run();
FacadeChecks.Run();
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",checks=Count,scope="real TCP framing/reconnect plus explicitly injected writer faults; synthetic protocol peer for facade lifecycle; no Host/GS/correction producer claim"}));

internal static class Test
{
 internal static int Count;
 internal static void Check(bool ok,string text){if(!ok)throw new Exception(text);Count++;}
 internal static void Until(Func<bool> check){long end=Environment.TickCount64+5000;while(!check()){if(Environment.TickCount64>end)throw new TimeoutException("condition");Thread.Sleep(1);}}
 internal static SemaphoreSlim SendGate(GameConnection c)=>(SemaphoreSlim)typeof(GameConnection).GetField("_sendLock",BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(c)!;
}
internal sealed class Pair:IDisposable
{
 private readonly TcpListener listener=new(IPAddress.Loopback,0);
 private readonly bool owns;
 internal GameConnection Connection{get;}
 internal TcpClient Remote{get;}
 internal Pair(GameConnection? reuse=null)
 {
  owns=reuse is null;Connection=reuse??new();listener.Start();var accept=listener.AcceptTcpClientAsync();
  if(!Connection.ConnectAsync("127.0.0.1",((IPEndPoint)listener.LocalEndpoint).Port).GetAwaiter().GetResult())throw new IOException("connect");Remote=accept.GetAwaiter().GetResult();
 }
 internal byte[] ReadBytes(int count){byte[] bytes=new byte[count];using var timeout=new CancellationTokenSource(5000);Remote.GetStream().ReadExactlyAsync(bytes,timeout.Token).AsTask().GetAwaiter().GetResult();return bytes;}
 internal byte[] ReadToClose(){using var timeout=new CancellationTokenSource(5000);using var bytes=new MemoryStream();Remote.GetStream().CopyToAsync(bytes,timeout.Token).GetAwaiter().GetResult();return bytes.ToArray();}
 internal void Send(byte[] bytes)=>Remote.GetStream().Write(bytes);
 internal void CloseRemote()=>Remote.Dispose();
 public void Dispose(){if(owns)Connection.Dispose();Remote.Dispose();listener.Stop();}
}
internal sealed class FaultStream:NetworkStream
{
 internal readonly TaskCompletionSource Entered=new(TaskCreationOptions.RunContinuationsAsynchronously);
 internal readonly TaskCompletionSource Release=new(TaskCreationOptions.RunContinuationsAsynchronously);
 private readonly Exception? error;private int writes;
 private FaultStream(Socket socket,Exception? error):base(socket,ownsSocket:true){this.error=error;}
 internal static FaultStream Install(GameConnection connection,Exception? error)
 {
  var tcp=(TcpClient)typeof(GameConnection).GetField("_client",BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(connection)!;
  // Explicit .NET8 test instrumentation: fail loudly if this implementation detail changes.
  var field=typeof(TcpClient).GetFields(BindingFlags.NonPublic|BindingFlags.Instance).Single(x=>x.FieldType==typeof(NetworkStream));
  var replacement=new FaultStream(tcp.Client,error);field.SetValue(tcp,replacement);return replacement;
 }
 public override async ValueTask WriteAsync(ReadOnlyMemory<byte> bytes,CancellationToken ct=default)
 {
  if(Interlocked.Increment(ref writes)!=1){await base.WriteAsync(bytes,ct);return;}
  await base.WriteAsync(bytes[..2],ct);Entered.TrySetResult();await Release.Task;
  if(error is not null)throw error;await base.WriteAsync(bytes[2..],ct);
 }
}

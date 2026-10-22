using System.Collections.Concurrent;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using Jianxia2.Shared;
using PacketReader = Jianxia2.MobileWorldProtocol.PacketReader;
// Test-only transparent actual TCP observer. Capture only relevant public
// packets and187, never captures authentication/token traffic. Test-only one-shot
// negative transforms are applied to a real outgoing request before it reaches Host.
// Keep85 only for the actual Hero and the one selected target; all frames are
// otherwise relayed unchanged. One source540 wait retains a finite32768-frame/
// 8MiB observation budget; this is not the production writer budget.
internal sealed class BladeRootWireProbe:IDisposable
{
 internal sealed record Observation(bool Upload,Packet Packet,long Timestamp);
 private readonly TcpListener listener=new(IPAddress.Loopback,0);
 private readonly CancellationTokenSource stop=new();
 private readonly SemaphoreSlim upstreamWrites=new(1,1);
 private TcpClient? client,upstream;private readonly Task run;private long capturedBytes;
 internal readonly ConcurrentQueue<Observation> Observations=new();
 internal volatile Func<Packet,Packet>? Next187;
 internal volatile Func<Packet,Packet>? NextAuth;
 internal int Port=>((IPEndPoint)listener.LocalEndpoint).Port;
 internal BladeRootWireProbe(int port){listener.Start();run=Run(port);}
 private async Task Run(int port)
 {
  try
  {
   client=await listener.AcceptTcpClientAsync(stop.Token);upstream=new();await upstream.ConnectAsync(IPAddress.Loopback,port,stop.Token);
   async Task Copy(NetworkStream from,NetworkStream to,bool upload)
   {
    while(true)
    {
     var packet=await FrameCodec.ReadAsync(from,stop.Token);if(packet is null)return;
     if(upload&&packet.Opcode==Op.AuthRegister&&NextAuth is{} authTransform){NextAuth=null;packet=authTransform(packet);}
     if(upload&&packet.Opcode==187&&Next187 is{} transform){Next187=null;packet=transform(packet);}
     if((upload?packet.Opcode==187:packet.Opcode is 82 or 83 or 85 or 171 or 172 or 176 or 188 or 193 or 194 or 195 or 197 or 99 or 101 or 106 or 417 or 2961 or 2964 or 2965) && (packet.Opcode!=85||new PacketReader(packet.Payload).Guid() is var guid&&(guid.TypeId==11||MobileConfiguredSpawnCatalog.IsMonster(guid.Uid))))
     {if(Observations.Count>=32768||Interlocked.Add(ref capturedBytes,packet.Payload.Length)>8*1024*1024)throw new InvalidDataException("bounded_blade_root_probe_capacity");Observations.Enqueue(new(upload,packet,Stopwatch.GetTimestamp()));}
     if(upload)await upstreamWrites.WaitAsync(stop.Token);
     try{await FrameCodec.WriteAsync(to,packet.Opcode,packet.Payload,stop.Token);}
     finally{if(upload)upstreamWrites.Release();}
    }
   }
   var a=Copy(client.GetStream(),upstream.GetStream(),true);var b=Copy(upstream.GetStream(),client.GetStream(),false);
   try{await await Task.WhenAny(a,b);}finally{stop.Cancel();client.Dispose();upstream.Dispose();try{await Task.WhenAll(a,b);}catch(Exception e)when(e is OperationCanceledException or IOException or ObjectDisposedException&&stop.IsCancellationRequested){}}
  }
  catch(Exception e)when(e is OperationCanceledException or ObjectDisposedException or SocketException&&stop.IsCancellationRequested){}
 }
 internal async Task ReplayAsync(Packet packet)
 {
  if(packet.Opcode!=187||upstream is null)throw new InvalidOperationException("only captured public cast187");
  await upstreamWrites.WaitAsync(stop.Token);
  try{await FrameCodec.WriteAsync(upstream.GetStream(),packet.Opcode,packet.Payload,stop.Token);}finally{upstreamWrites.Release();}
 }
 public void Dispose(){stop.Cancel();listener.Stop();client?.Dispose();upstream?.Dispose();run.GetAwaiter().GetResult();stop.Dispose();}
}

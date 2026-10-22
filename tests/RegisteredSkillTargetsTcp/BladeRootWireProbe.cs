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
// otherwise relayed unchanged. The five-root A/B plus repeated native540 cases retain a finite65536-frame/
// 32MiB observation budget; this is not the production writer budget.
internal sealed class BladeRootWireProbe:IDisposable
{
 internal sealed record Observation(bool Upload,Packet Packet,long Timestamp);
 private readonly TcpListener listener=new(IPAddress.Loopback,0);
 private readonly CancellationTokenSource stop=new();
 private readonly SemaphoreSlim upstreamWrites=new(1,1),downstreamWrites=new(1,1);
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
     {if(Observations.Count>=65536||Interlocked.Add(ref capturedBytes,packet.Payload.Length)>32*1024*1024)throw new InvalidDataException("bounded_blade_root_probe_capacity");Observations.Enqueue(new(upload,packet,Stopwatch.GetTimestamp()));}
     var writes=upload?upstreamWrites:downstreamWrites;await writes.WaitAsync(stop.Token);
     try{await FrameCodec.WriteAsync(to,packet.Opcode,packet.Payload,stop.Token);}
     finally{writes.Release();}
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
 // Client-negative tests only: replay bounded public observer frames, never
 // auth, save state, owner controls or server inputs. Serializes with relay.
 internal async Task ReplayObserverFramesAsync(IReadOnlyList<Packet> packets)
 {
  if(client is null||packets.Count is <1 or >32||packets.Any(p=>p.Opcode is not(193 or 194 or 195 or 176 or 197 or 2964 or 2965)))throw new InvalidOperationException("only bounded public observer frames");
  await downstreamWrites.WaitAsync(stop.Token);
  try{foreach(var p in packets)await FrameCodec.WriteAsync(client.GetStream(),p.Opcode,p.Payload,stop.Token);}finally{downstreamWrites.Release();}
 }
 public void Dispose(){Console.WriteLine($"CAPTURE frames={Observations.Count} bytes={Interlocked.Read(ref capturedBytes)} frameLimit=65536 byteLimit=33554432");stop.Cancel();listener.Stop();client?.Dispose();upstream?.Dispose();run.GetAwaiter().GetResult();stop.Dispose();}
}

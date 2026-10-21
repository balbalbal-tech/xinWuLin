using System.Collections.Concurrent;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using Jianxia2.Shared;
using PacketReader = Jianxia2.MobileWorldProtocol.PacketReader;
// Test-only transparent actual TCP observer. Capture only relevant public
// packets plus exact45 learning2432/2433/2434, never authentication/session traffic.
// Learning contact tokens are transient60s NPC proof, not account credentials. No injection or delaying.
// Keep85 only for the actual Hero and the one selected target; all frames are
// relayed unchanged. One source540 wait retain a finite32768-frame/
// 8MiB observation budget; this is not the production writer budget.
internal sealed class BladeRootWireProbe:IDisposable
{
 internal sealed record Observation(bool Upload,Packet Packet,long Timestamp);
 private readonly TcpListener listener=new(IPAddress.Loopback,0);
 private readonly CancellationTokenSource stop=new();
 private TcpClient? client,upstream;private readonly Task run;private long capturedBytes;
 internal readonly ConcurrentQueue<Observation> Observations=new();
 private uint heroUid;
 internal void SetTrackedHero(uint value){if(value==0)throw new ArgumentOutOfRangeException(nameof(value));Volatile.Write(ref heroUid,value);}
 private bool CapturedObject(Packet packet)
 {
  if(packet.Opcode is not(82 or 83 or 85 or 171 or 172))return true;
  var guid=new PacketReader(packet.Payload).Guid();
  return guid.TypeId==10&&guid.Uid==28732||guid.TypeId==11&&guid.Uid==Volatile.Read(ref heroUid)&&guid.Uid!=0;
 }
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
     if((upload?packet.Opcode is 187 or 47 or 49 or 98 or 100 or 2432 or 2433 or 2967:packet.Opcode is 82 or 83 or 85 or 171 or 172 or 176 or 188 or 193 or 194 or 195 or 197 or 99 or 101 or 106 or 417 or 2961 or 2434 or 2968 or 2969) && CapturedObject(packet))
     {if(Observations.Count>=32768||Interlocked.Add(ref capturedBytes,packet.Payload.Length)>8*1024*1024)throw new InvalidDataException("bounded_blade_root_probe_capacity");Observations.Enqueue(new(upload,packet,Stopwatch.GetTimestamp()));}
     await FrameCodec.WriteAsync(to,packet.Opcode,packet.Payload,stop.Token);
    }
   }
   var a=Copy(client.GetStream(),upstream.GetStream(),true);var b=Copy(upstream.GetStream(),client.GetStream(),false);
   try{await await Task.WhenAny(a,b);}finally{stop.Cancel();client.Dispose();upstream.Dispose();try{await Task.WhenAll(a,b);}catch(Exception e)when(e is OperationCanceledException or IOException or ObjectDisposedException&&stop.IsCancellationRequested){}}
  }
  catch(Exception e)when(e is OperationCanceledException or ObjectDisposedException or SocketException&&stop.IsCancellationRequested){}
 }
 public void Dispose(){stop.Cancel();listener.Stop();client?.Dispose();upstream?.Dispose();run.GetAwaiter().GetResult();stop.Dispose();}
}

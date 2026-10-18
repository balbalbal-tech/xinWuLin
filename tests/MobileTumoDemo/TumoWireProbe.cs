using System.Collections.Concurrent;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using Jianxia2.Shared;
// Test-only transparent actual TCP observer. Capture only relevant public
// packets and187, never authentication/token traffic. No injection or delaying.
internal sealed class TumoWireProbe:IDisposable
{
 internal sealed record Observation(bool Upload,Packet Packet,long Timestamp);
 private readonly TcpListener listener=new(IPAddress.Loopback,0);
 private readonly CancellationTokenSource stop=new();
 private TcpClient? client,upstream;private readonly Task run;
 internal readonly ConcurrentQueue<Observation> Observations=new();
 internal int Port=>((IPEndPoint)listener.LocalEndpoint).Port;
 internal TumoWireProbe(int port){listener.Start();run=Run(port);}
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
     if(upload?packet.Opcode==187:packet.Opcode is 85 or 176 or 188 or 193 or 194 or 195 or 197 or 99 or 101 or 106 or 417 or 2961)
     {if(Observations.Count>=2048)throw new InvalidDataException("bounded_tumo_probe_capacity");Observations.Enqueue(new(upload,packet,Stopwatch.GetTimestamp()));}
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

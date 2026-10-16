using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using Jianxia2.Shared;

// Transparent actual-Host transport observer. No generated, delayed or dropped packets.
internal sealed class AttributeCaptureProxy : IDisposable
{
 private readonly TcpListener listener=new(IPAddress.Loopback,0);
 private readonly CancellationTokenSource stop=new();
 private TcpClient? client,upstream;
 private readonly Task run;
 internal readonly ConcurrentQueue<Packet> Attributes=new();
 internal int Port=>((IPEndPoint)listener.LocalEndpoint).Port;
 internal AttributeCaptureProxy(int port){listener.Start();run=Run(port);}
 private async Task Run(int port)
 {
  try
  {
   client=await listener.AcceptTcpClientAsync(stop.Token);upstream=new TcpClient();
   await upstream.ConnectAsync(IPAddress.Loopback,port,stop.Token);
   var upload=client.GetStream().CopyToAsync(upstream.GetStream(),stop.Token);
   async Task Download(){while(true){var packet=await FrameCodec.ReadAsync(upstream.GetStream(),stop.Token);if(packet is null)return;
    if(packet.Opcode is 82 or 83 or 85 or 171 or 172 or 2431)Attributes.Enqueue(packet);
    await FrameCodec.WriteAsync(client.GetStream(),packet.Opcode,packet.Payload,stop.Token);}}
   var download=Download();
   try{await await Task.WhenAny(upload,download);}
   finally{stop.Cancel();client.Dispose();upstream.Dispose();try{await Task.WhenAll(upload,download);}catch(OperationCanceledException)when(stop.IsCancellationRequested){}catch(IOException)when(stop.IsCancellationRequested){}}
  }
  catch(OperationCanceledException)when(stop.IsCancellationRequested){}
  catch(ObjectDisposedException)when(stop.IsCancellationRequested){}
  catch(SocketException)when(stop.IsCancellationRequested){}
 }
 public void Dispose(){stop.Cancel();listener.Stop();client?.Dispose();upstream?.Dispose();run.GetAwaiter().GetResult();stop.Dispose();}
}

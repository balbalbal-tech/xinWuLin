using System.Net;
using System.Net.Sockets;
using Jianxia2.Shared;
internal sealed record WireObservation(long Sequence,string Direction,ushort Opcode,int Bytes,string? AttributeFrameHex);
internal sealed class WireTap:IAsyncDisposable
{
 readonly TcpListener listener=new(IPAddress.Loopback,0);readonly CancellationTokenSource stop=new();readonly int hostPort;
 readonly List<Task> connections=[];readonly List<TcpClient> sockets=[];readonly List<WireObservation> frames=[];readonly object gate=new();readonly Task accept;long sequence;
 public int Port=>((IPEndPoint)listener.LocalEndpoint).Port;
 public WireObservation[] Frames{get{lock(gate)return frames.ToArray();}}
 public WireTap(int host){hostPort=host;listener.Start();accept=Accept();}
 async Task Accept(){try{while(!stop.IsCancellationRequested){var c=await listener.AcceptTcpClientAsync(stop.Token);lock(gate){sockets.Add(c);connections.Add(Proxy(c));}}}catch(Exception e)when(e is OperationCanceledException or SocketException or ObjectDisposedException){}}
 async Task Proxy(TcpClient c)
 {
  using(c)using(var h=new TcpClient())using(var linked=CancellationTokenSource.CreateLinkedTokenSource(stop.Token))
  {
   lock(gate)sockets.Add(h);
   try{await h.ConnectAsync(IPAddress.Loopback,hostPort,linked.Token);var a=Copy(c.GetStream(),h.GetStream(),"client_to_host",linked.Token);var b=Copy(h.GetStream(),c.GetStream(),"host_to_client",linked.Token);await Task.WhenAny(a,b);linked.Cancel();c.Close();h.Close();await Task.WhenAll(a,b);}
   catch(Exception e)when(e is OperationCanceledException or IOException or SocketException or ObjectDisposedException){}
  }
 }
 async Task Copy(Stream a,Stream b,string direction,CancellationToken ct)
 {
  while(!ct.IsCancellationRequested)
  {
   var p=await FrameCodec.ReadAsync(a,ct);if(p is null)return;string? hex=null;
   if(p.Opcode==85){var raw=new byte[p.Payload.Length+4];System.Buffers.Binary.BinaryPrimitives.WriteUInt16LittleEndian(raw,checked((ushort)raw.Length));System.Buffers.Binary.BinaryPrimitives.WriteUInt16LittleEndian(raw.AsSpan(2),85);p.Payload.CopyTo(raw,4);hex=Convert.ToHexString(raw).ToLowerInvariant();}
   lock(gate)frames.Add(new(++sequence,direction,p.Opcode,p.Payload.Length,hex));
   await FrameCodec.WriteAsync(b,p.Opcode,p.Payload,ct);
  }
 }
 public async ValueTask DisposeAsync(){stop.Cancel();listener.Stop();lock(gate)foreach(var c in sockets)c.Dispose();await accept;Task[] tasks;lock(gate)tasks=connections.ToArray();await Task.WhenAll(tasks);stop.Dispose();}
}

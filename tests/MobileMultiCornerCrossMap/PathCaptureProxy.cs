using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using Jianxia2.Shared;

// Transparent real TCP capture. No ACK, route, epoch or clock packet is fabricated.
internal sealed class PathCaptureProxy : IDisposable
{
    private readonly TcpListener listener=new(IPAddress.Loopback,0);
    private readonly CancellationTokenSource stop=new();
    private readonly Task run;
    private TcpClient? client,server;
    internal readonly ConcurrentQueue<Packet> Upload=new(),Download=new();
    internal int Port=>((IPEndPoint)listener.LocalEndpoint).Port;
    internal PathCaptureProxy(int port){listener.Start();run=Run(port);}
    private async Task Run(int port)
    {
        try
        {
            client=await listener.AcceptTcpClientAsync(stop.Token);server=new();
            await server.ConnectAsync(IPAddress.Loopback,port,stop.Token);
            async Task Copy(NetworkStream from,NetworkStream to,ConcurrentQueue<Packet> capture)
            {
                while(true)
                {
                    var packet=await FrameCodec.ReadAsync(from,stop.Token);if(packet is null)return;
                    if(packet.Opcode is 42 or 43 or 44 or 47 or 48 or 49 or 56 or 82 or 83)capture.Enqueue(packet);
                    await FrameCodec.WriteAsync(to,packet.Opcode,packet.Payload,stop.Token);
                }
            }
            var upload=Copy(client.GetStream(),server.GetStream(),Upload);
            var download=Copy(server.GetStream(),client.GetStream(),Download);
            try{await await Task.WhenAny(upload,download);}
            finally
            {
                stop.Cancel();client.Dispose();server.Dispose();
                try{await Task.WhenAll(upload,download);}
                catch(OperationCanceledException)when(stop.IsCancellationRequested){}
                catch(IOException)when(stop.IsCancellationRequested){}
                catch(ObjectDisposedException)when(stop.IsCancellationRequested){}
            }
        }
        catch(OperationCanceledException)when(stop.IsCancellationRequested){}
        catch(ObjectDisposedException)when(stop.IsCancellationRequested){}
        catch(SocketException)when(stop.IsCancellationRequested){}
        catch(IOException)when(stop.IsCancellationRequested){}
    }
    public void Dispose(){stop.Cancel();listener.Stop();client?.Dispose();server?.Dispose();run.GetAwaiter().GetResult();stop.Dispose();}
}

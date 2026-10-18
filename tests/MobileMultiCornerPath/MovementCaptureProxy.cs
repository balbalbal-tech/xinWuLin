using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using Jianxia2.Shared;

// Actual transport, unchanged packets. Captures C2S47/49, not synthetic ACKs.
internal sealed class MovementCaptureProxy : IDisposable
{
    private readonly TcpListener listener=new(IPAddress.Loopback,0);
    private readonly CancellationTokenSource stop=new();
    private readonly Task run;
    private TcpClient? client,server;
    internal readonly ConcurrentQueue<Packet> Sent=new();
    internal int Port=>((IPEndPoint)listener.LocalEndpoint).Port;
    internal MovementCaptureProxy(int port){listener.Start();run=Run(port);}
    private async Task Run(int port)
    {
        try
        {
            client=await listener.AcceptTcpClientAsync(stop.Token);server=new();
            await server.ConnectAsync(IPAddress.Loopback,port,stop.Token);
            async Task Upload()
            {
                while(true)
                {
                    var p=await FrameCodec.ReadAsync(client.GetStream(),stop.Token);if(p is null)return;
                    if(p.Opcode is 47 or 49)Sent.Enqueue(p);
                    await FrameCodec.WriteAsync(server.GetStream(),p.Opcode,p.Payload,stop.Token);
                }
            }
            var upload=Upload();var download=server.GetStream().CopyToAsync(client.GetStream(),stop.Token);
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

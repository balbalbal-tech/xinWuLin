using System.Net;
using System.Net.Sockets;
using Jianxia2.Shared;

// Fixture transport fault only: forwards the real Host conversation, optionally
// withholding an actual client603. It never invents character or skill payloads.
internal sealed class QueryDelayProxy : IDisposable
{
    private readonly TcpListener listener=new(IPAddress.Loopback,0);
    private readonly CancellationTokenSource stop=new();
    private TcpClient? client,upstream;
    private readonly Task run;
    internal volatile bool WithholdQuery;
    internal Jianxia2.MobileWorldProtocol.LifeSkillInfoRequest? LastQuery;
    internal int LastQueryBytes;
    private int withheld;
    internal int Withheld=>Volatile.Read(ref withheld);
    internal int Port=>((IPEndPoint)listener.LocalEndpoint).Port;
    internal QueryDelayProxy(int hostPort){listener.Start();run=Run(hostPort);}
    private async Task Run(int hostPort)
    {
        try
        {
            client=await listener.AcceptTcpClientAsync(stop.Token);
            upstream=new TcpClient();await upstream.ConnectAsync(IPAddress.Loopback,hostPort,stop.Token);
            var downstream=upstream.GetStream().CopyToAsync(client.GetStream(),stop.Token);
            try
            {
                while(!stop.IsCancellationRequested)
                {
                    var packet=await FrameCodec.ReadAsync(client.GetStream(),stop.Token);
                    if(packet is null)break;
                    if(packet.Opcode==603)
                    {
                        LastQuery=Jianxia2.MobileWorldProtocol.MobileWorldCodec.DecodeLifeSkillInfoRequest(new(603,packet.Payload));
                        Volatile.Write(ref LastQueryBytes,packet.Payload.Length);
                    }
                    if(packet.Opcode==603&&WithholdQuery){Interlocked.Increment(ref withheld);continue;}
                    await FrameCodec.WriteAsync(upstream.GetStream(),packet.Opcode,packet.Payload,stop.Token);
                }
            }
            finally{stop.Cancel();try{await downstream;}catch(OperationCanceledException){}catch(IOException){}}
        }
        catch(OperationCanceledException)when(stop.IsCancellationRequested){}
        catch(IOException)when(stop.IsCancellationRequested){}
        catch(SocketException)when(stop.IsCancellationRequested){}
        catch(ObjectDisposedException)when(stop.IsCancellationRequested){}
    }
    public void Dispose(){stop.Cancel();listener.Stop();client?.Dispose();upstream?.Dispose();run.GetAwaiter().GetResult();stop.Dispose();}
}

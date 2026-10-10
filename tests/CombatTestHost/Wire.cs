using System.Net.Sockets;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Shared;

internal sealed class Clock(long unixMs) : TimeProvider
{
    private long ticks = checked(unixMs * TimeSpan.TicksPerMillisecond);
    public override long TimestampFrequency => TimeSpan.TicksPerSecond;
    public override long GetTimestamp() => Interlocked.Read(ref ticks);
    public override DateTimeOffset GetUtcNow(){return DateTimeOffset.UnixEpoch.AddTicks(GetTimestamp());}
    internal void Advance(int ms) => Interlocked.Add(ref ticks, checked((long)ms * TimeSpan.TicksPerMillisecond));
}
internal sealed class Wire : IAsyncDisposable
{
    private readonly TcpClient socket = new();
    internal readonly List<Packet> Observed = [];
    internal Action? Sending {get;set;}
    internal static async Task<Wire> Connect(int port)
    { var w = new Wire(); await w.socket.ConnectAsync("127.0.0.1",port); w.socket.NoDelay=true; return w; }
    internal async Task SendOnly(ushort op, Versioned request)
    {
        Sending?.Invoke();
        using var c = new CancellationTokenSource(TimeSpan.FromSeconds(8));
        await FrameCodec.WriteAsync(socket.GetStream(),op,WireJson.Encode((object)request),c.Token);
    }
    internal async Task SendRaw(ushort op,byte[] payload)
    {
        using var c=new CancellationTokenSource(TimeSpan.FromSeconds(8));
        await FrameCodec.WriteAsync(socket.GetStream(),op,payload,c.Token);
    }
    internal async Task<Packet> Receive(string id)
    {
        using var c = new CancellationTokenSource(TimeSpan.FromSeconds(8));
        for(;;)
        {
            var p=await FrameCodec.ReadAsync(socket.GetStream(),c.Token)??throw new IOException("test_peer_closed");Observed.Add(p);
            using var doc=JsonDocument.Parse(p.Payload);
            if(doc.RootElement.TryGetProperty("requestId",out var value)&&value.GetString()==id)return p;
        }
    }
    internal async Task<Packet?> CallWithin(ushort op,Versioned request,int milliseconds=1500)
    {
        if(request.RequestId.Length==0)request=request with{RequestId=Guid.NewGuid().ToString("N")};
        await SendOnly(op,request);var watch=System.Diagnostics.Stopwatch.StartNew();
        // Do not cancel a network read to observe an intentionally absent frame:
        // FrameCodec closes a cancelled transport. Poll readiness before reading,
        // so one missing response does not destroy the next independent request.
        while(watch.ElapsedMilliseconds<milliseconds)
        {
            if(socket.Available==0){await Task.Delay(5);continue;}
            using var c=new CancellationTokenSource(TimeSpan.FromSeconds(8));
            var p=await FrameCodec.ReadAsync(socket.GetStream(),c.Token)??throw new IOException("test_peer_closed");Observed.Add(p);
            using var doc=JsonDocument.Parse(p.Payload);
            if(doc.RootElement.TryGetProperty("requestId",out var value)&&value.GetString()==request.RequestId)return p;
        }
        return null;
    }
    internal async Task<Packet> Call(ushort op,Versioned request)
    {if(request.RequestId.Length==0)request=request with{RequestId=Guid.NewGuid().ToString("N")};await SendOnly(op,request);return await Receive(request.RequestId);}
    public ValueTask DisposeAsync(){socket.Dispose();return ValueTask.CompletedTask;}
}

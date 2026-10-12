using System.Net.Sockets;
using System.Text.Json;
using Jianxia2.Shared;

// Extracted from tests/CombatTestHost/Wire.cs. Admission is deliberately not
// frozen: every sent owner RPC waits >=25ms real time and advances the supplied
// monotonic/UTC clock 25ms. FrameCodec, authentication and replies are unchanged.
internal sealed class TcpClock(long unixMs) : TimeProvider
{
    private long ticks = checked(unixMs * TimeSpan.TicksPerMillisecond);
    public override long TimestampFrequency => TimeSpan.TicksPerSecond;
    public override long GetTimestamp() => Interlocked.Read(ref ticks);
    public override DateTimeOffset GetUtcNow() => DateTimeOffset.UnixEpoch.AddTicks(GetTimestamp());
    internal long UnixMs => GetUtcNow().ToUnixTimeMilliseconds();
    internal void Advance(int ms)
    {
        if(ms < 0) throw new ArgumentOutOfRangeException(nameof(ms));
        Interlocked.Add(ref ticks, checked((long)ms * TimeSpan.TicksPerMillisecond));
    }
    internal void SetForward(long unixMs)
    {
        long target=checked(unixMs*TimeSpan.TicksPerMillisecond);
        long before=Interlocked.Read(ref ticks);
        if(target<before) throw new InvalidOperationException("fixture_clock_rewind_forbidden");
        Interlocked.Exchange(ref ticks,target);
    }
}
internal sealed class Wire(TcpClock clock,CancellationToken deadline) : IAsyncDisposable
{
    private readonly TcpClient socket = new();
    internal readonly List<Packet> Observed = [];
    internal static async Task<Wire> Connect(int port,TcpClock clock,CancellationToken deadline)
    {
        var w=new Wire(clock,deadline);
        await w.socket.ConnectAsync("127.0.0.1",port,deadline);
        w.socket.NoDelay=true;return w;
    }
    internal async Task<Packet> Call(ushort opcode,Versioned request)
    {
        if(request.RequestId.Length==0)request=request with {RequestId=Guid.NewGuid().ToString("N")};
        await Task.Delay(25,deadline);clock.Advance(25);
        using var timeout=CancellationTokenSource.CreateLinkedTokenSource(deadline);
        timeout.CancelAfter(TimeSpan.FromSeconds(8));
        await FrameCodec.WriteAsync(socket.GetStream(),opcode,WireJson.Encode((object)request),timeout.Token);
        for(;;)
        {
            var p=await FrameCodec.ReadAsync(socket.GetStream(),timeout.Token)??throw new IOException("tcp_fixture_peer_closed");
            Observed.Add(p);
            using var doc=JsonDocument.Parse(p.Payload);
            if(doc.RootElement.TryGetProperty("requestId",out var value)&&value.GetString()==request.RequestId)return p;
        }
    }
    public ValueTask DisposeAsync(){socket.Dispose();return ValueTask.CompletedTask;}
}

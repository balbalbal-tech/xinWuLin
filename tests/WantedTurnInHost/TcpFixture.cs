using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using Jianxia2.Shared;

internal sealed class TcpFixture : IAsyncDisposable
{
    private readonly TcpClient _client = new();
    internal List<Packet> Observed { get; } = [];
    internal static async Task<TcpFixture> Connect(int port)
    {
        var client = new TcpFixture(); await client._client.ConnectAsync("127.0.0.1", port); client._client.NoDelay = true; return client;
    }
    internal Task<Packet> Call(ushort opcode, Versioned value)
    {
        if (value.RequestId.Length == 0) value = value with { RequestId = Guid.NewGuid().ToString("N") };
        return Send(opcode, WireJson.Encode((object)value), value.RequestId);
    }
    internal Task<Packet> Raw(ushort opcode, string value)
    {
        using var document = JsonDocument.Parse(value);
        string id = document.RootElement.TryGetProperty("requestId", out var property) ? property.GetString() ?? "" : "";
        return Send(opcode, Encoding.UTF8.GetBytes(value), id);
    }
    private async Task<Packet> Send(ushort opcode, byte[] bytes, string requestId)
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(15));
        await FrameCodec.WriteAsync(_client.GetStream(), opcode, bytes, timeout.Token);
        for (;;)
        {
            var packet = await FrameCodec.ReadAsync(_client.GetStream(), timeout.Token) ?? throw new IOException("wanted_fixture_server_disconnected");
            Observed.Add(packet);
            using var document = JsonDocument.Parse(packet.Payload);
            string id = document.RootElement.GetProperty("requestId").GetString() ?? "";
            if (id == requestId || (id == "" && packet.Opcode == Op.Result && packet.Json<ActionResult>().RequestOpcode == opcode && packet.Json<ActionResult>().Error is "duplicate_json_key" or "unsupported_version")) return packet;
        }
    }
    public ValueTask DisposeAsync() { _client.Dispose(); return ValueTask.CompletedTask; }
}

internal sealed class ManualClock : TimeProvider
{
    private DateTimeOffset _now = DateTimeOffset.Parse("2026-10-06T04:00:00Z");
    private long _ticks;
    public override DateTimeOffset GetUtcNow() => _now;
    public override long TimestampFrequency => 1000;
    public override long GetTimestamp() => _ticks;
    internal void Advance(TimeSpan duration) { _now += duration; _ticks += (long)duration.TotalMilliseconds; }
}

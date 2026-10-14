using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Text.Json;
using Jianxia2.Client.Networking;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
using Packet = Jianxia2.Shared.Packet;
using MobilePacket = Jianxia2.MobileWorldProtocol.Packet;

// Production facade and TCP writer; synthetic peer only. Reflection holds the
// private writer semaphore as a deterministic schedule barrier, not a mock send.
var passed = new List<string>();
void Check(bool ok, string label) { if (!ok) throw new InvalidOperationException(label); passed.Add(label); }
foreach (ushort lifecycle in new[] { Op.CharacterLeave, Op.Logout })
{
    await using var f = await Fixture.Open(); var c = f.Client;
    await f.Authenticate(); await f.Loading();
    long oldEpoch = c.ScopeEpoch;
    var gate = (SemaphoreSlim)typeof(GameConnection).GetField("_sendLock", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(c.Connection)!;
    await gate.WaitAsync();
    string id;
    try
    {
        Check(c.CompleteMapLoad(oldEpoch), "geometry_completion_admitted_" + lifecycle);
        Check(c.Phase == MobileBootstrapPhase.AwaitingEnter, "ready45_waiting_behind_writer_" + lifecycle);
        id = c.SendControl(lifecycle, new EmptyRequest());
        Check(c.Phase == MobileBootstrapPhase.Leaving && c.Presentation.Map is null, "map_retires_before_writer_release_" + lifecycle);
        Check(!c.CompleteMapLoad(oldEpoch), "retired_geometry_callback_rejected_" + lifecycle);
    }
    finally { gate.Release(); }
    // Read through the lifecycle frame, proving all earlier admitted ready45
    // writes either completed or were cancelled. No sleeps or packet-count guess.
    Packet packet;
    do { packet = await f.Read(); } while (packet.Opcode != lifecycle);
    Check(!f.Received.Any(p => p.Opcode == 45), "retired_queued45_never_reaches_wire_" + lifecycle);
    await f.Send(Op.Result, new ActionResult { RequestId = id, RequestOpcode = lifecycle, Success = true });
    var reply = await f.Reply();
    Check(reply.RequestOpcode == lifecycle, "lifecycle_reply_stays_correlated_" + lifecycle);
    if (lifecycle == Op.Logout) await f.Authenticate();
    await f.Loading();
    Check(c.ScopeEpoch > oldEpoch && !c.CompleteMapLoad(oldEpoch), "replacement_map_rejects_previous_epoch_" + lifecycle);
    Check(c.CompleteMapLoad(c.ScopeEpoch), "replacement_map_accepts_current_epoch_" + lifecycle);
    var ready = await f.Read();
    Check(ready.Opcode == 45 && ready.Payload.Length == 0, "replacement_scope_sends_exact_empty45_" + lifecycle);
    await f.EnterHero();
    Check(c.Phase == MobileBootstrapPhase.InMap && c.Presentation.Hero is not null, "replacement_map_enters_normally_" + lifecycle);
}

// A delayed authentication response after logout must not authenticate the
// retired pending owner or appear as a fresh UI reply.
await using (var f = await Fixture.Open())
{
    var c = f.Client;
    string oldAuth = c.SendControl(Op.AuthLogin, new AuthRequest { Username = "fixture", Password = "fixture_only" });
    _ = await f.Read();
    string logout = c.SendControl(Op.Logout, new EmptyRequest()); _ = await f.Read();
    c.Connection.Incoming.Enqueue(new(Op.AuthResult, WireJson.Encode(new AuthResult { RequestId = oldAuth, RuntimeMode = MobileBootstrapClient.ExpectedRuntimeMode, Success = true })));
    c.Pump();
    Check(c.Phase == MobileBootstrapPhase.Leaving && c.ControlReplies.IsEmpty, "delayed_auth_during_logout_cannot_revive_session");
    await f.Send(Op.Result, new ActionResult { RequestId = logout, RequestOpcode = Op.Logout, Success = true });
    _ = await f.Reply();
    c.Connection.Incoming.Enqueue(new(Op.AuthResult, WireJson.Encode(new AuthResult { RequestId = oldAuth, RuntimeMode = MobileBootstrapClient.ExpectedRuntimeMode, Success = true })));
    c.Pump();
    Check(c.Phase == MobileBootstrapPhase.Connected && c.ControlReplies.IsEmpty, "delayed_auth_after_logout_cannot_revive_session");
    await f.Authenticate();
    Check(c.Phase == MobileBootstrapPhase.Authenticated, "new_auth_owner_unaffected_by_retired_reply");
}
Console.WriteLine(JsonSerializer.Serialize(new { status = "PASS", kind = "DETERMINISTIC_FACADE_MAP_SCOPE_SYNTHETIC_TCP", tests = passed.Count, passed,
    productionHostRun = false, godotRun = false, visualAcceptance = false }));

internal sealed class Fixture : IAsyncDisposable
{
    private readonly TcpListener _listener = new(IPAddress.Loopback, 0);
    private readonly CancellationTokenSource _deadline = new(TimeSpan.FromSeconds(15));
    private TcpClient _remote = null!;
    internal readonly MobileBootstrapClient Client;
    internal readonly List<Packet> Received = [];
    internal long Now = 0;
    internal static ObjGuid HeroGuid => ObjGuid.Create(77, 11);
    internal static InstGuid Instance => InstGuid.Create(1, 25, 1);
    internal static Vector3f Position => new(20, 0, 30);
    private Fixture() { Client = new(true, () => Now); }
    internal static async Task<Fixture> Open()
    {
        var f = new Fixture(); f._listener.Start();
        var accepted = f._listener.AcceptTcpClientAsync(f._deadline.Token).AsTask();
        int port = ((IPEndPoint)f._listener.LocalEndpoint).Port;
        if (!await f.Client.ConnectAsync("127.0.0.1", port)) throw new IOException("fixture_connect_failed");
        f._remote = await accepted; f.Client.Pump(); return f;
    }
    internal async Task<Packet> Read()
    {
        var p = await FrameCodec.ReadAsync(_remote.GetStream(), _deadline.Token) ?? throw new IOException("fixture_peer_closed");
        Received.Add(p); return p;
    }
    internal async Task DrainClosed()
    {
        while (await FrameCodec.ReadAsync(_remote.GetStream(), _deadline.Token) is { } packet) Received.Add(packet);
    }
    internal Task Send<T>(ushort op, T value) where T : Versioned => FrameCodec.WriteAsync(_remote.GetStream(), op, WireJson.Encode(value), _deadline.Token);
    internal Task SendBytes(ushort op, byte[] payload) => FrameCodec.WriteAsync(_remote.GetStream(), op, payload, _deadline.Token);
    internal Task SendWorld(MobilePacket packet) => SendBytes(packet.Opcode, packet.Payload);
    internal async Task WaitIncoming()
    { while (Client.Connection.Incoming.IsEmpty) { _deadline.Token.ThrowIfCancellationRequested(); await Task.Delay(1, _deadline.Token); } }
    internal async Task Until(Func<bool> condition)
    {
        while (!condition())
        {
            _deadline.Token.ThrowIfCancellationRequested(); Client.Pump();
            if (Client.Phase == MobileBootstrapPhase.Failed && !condition()) throw new InvalidOperationException("unexpected_fixture_failure:" + Client.Failure);
            await Task.Delay(1, _deadline.Token);
        }
    }
    internal async Task<MobileControlReply> Reply()
    {
        await Until(() => !Client.ControlReplies.IsEmpty);
        return Client.ControlReplies.TryDequeue(out var reply) ? reply : throw new InvalidOperationException("missing_typed_reply");
    }
    internal async Task<MobileControlReply> Authenticate()
    {
        string id = Client.SendControl(Op.AuthRegister, new AuthRequest { Username = "independent_fixture", Password = "synthetic_peer_only" });
        _ = await Read(); await Send(Op.AuthResult, new AuthResult { RequestId = id, RuntimeMode = MobileBootstrapClient.ExpectedRuntimeMode, Success = true, Username = "independent_fixture" });
        var reply = await Reply(); Client.Pump(); return reply;
    }
    internal async Task Loading()
    {
        string id = Client.SendControl(Op.CharacterSelect, new CharacterSelectRequest { CharacterId = 77 }); _ = await Read();
        await Send(Op.Result, new ActionResult { RequestId = id, RequestOpcode = Op.CharacterSelect, Success = true });
        await SendWorld(MobileWorldCodec.EncodeLoadMap(new(HeroGuid, Instance, new(20, 0, 30, 0))));
        await Until(() => Client.Phase == MobileBootstrapPhase.Loading);
        while (Client.ControlReplies.TryDequeue(out _)) { }
        Client.Pump();
    }
    internal async Task EnterHero()
    {
        await SendWorld(MobileWorldCodec.EncodeEnterMap(new(HeroGuid, Instance, Position, new(0, 0, 1))));
        await SendWorld(MobileWorldCodec.EncodeCreateObject(new(HeroGuid, Hero()), HeroGuid));
        await Until(() => Client.Presentation.Hero is not null);
    }
    internal static HeroCreateBody Hero()
    {
        var b = new HeroCreateBody {
            Locatable = new() { InstanceGuidConsumedDiscarded = Instance, Position = Position, Direction = new(0, 0, 1), ModelId = 0 },
            Unit = new() { CharPrototypeId = 900 }, Player = new() { Name = "协议核验", CreateConfigId = 1011 },
            Hero = new() { Inventory = new() { BagCapacity = 40 } }
        }; b.Values32[4] = 1; b.Values64[3] = b.Values64[4] = 100; return b;
    }
    internal static CreatureCreateBody Npc()
    {
        var b = new CreatureCreateBody {
            Locatable = new() { InstanceGuidConsumedDiscarded = Instance, Position = MobileBootstrapPresentation.NpcSourcePosition, Direction = new(0, 0, 1), ModelId = 4075 },
            Unit = new() { CharPrototypeId = 1116 }, Creature = new() { SpawnId = 24849, NameOverride = "野叟" }
        }; b.Values32[4] = 80; return b;
    }
    public ValueTask DisposeAsync()
    { Client.Dispose(); _remote?.Dispose(); _listener.Stop(); _deadline.Dispose(); return ValueTask.CompletedTask; }
}

using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using Jianxia2.Client.Networking;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
using Packet = Jianxia2.Shared.Packet;
using MobilePacket = Jianxia2.MobileWorldProtocol.Packet;

namespace Jianxia2.Client.QA;

// Synthetic, loopback-only protocol peer. No production Host or original GS claim.
internal sealed class OrdinaryRepeatedFixture : IAsyncDisposable
{
    private readonly TcpListener _listener = new(IPAddress.Loopback, 0);
    private readonly CancellationTokenSource _deadline = new(TimeSpan.FromSeconds(90));
    private TcpClient _remote = null!;
    internal readonly MobileBootstrapClient Client;
    internal readonly List<Packet> Received = [];
    internal long Now = 0;
    internal static ObjGuid HeroGuid => ObjGuid.Create(77, 11);
    internal static InstGuid Instance { get; set; } = InstGuid.Create(1, 25, 1);
    internal static Vector3f Position { get; set; } = new(20, 0, 30);
    private OrdinaryRepeatedFixture(bool ordinary, bool repeated, bool cross) { Client = new(true, () => Now, enableOrdinaryCreature: ordinary, enableRepeatedPath: repeated, enableCrossMap: cross, enableNpcDialogue: cross); }
    internal static async Task<OrdinaryRepeatedFixture> Open(bool ordinary = true, bool repeated = true, bool cross = false)
    {
        var f = new OrdinaryRepeatedFixture(ordinary, repeated, cross); f._listener.Start();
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
    internal async Task Reconnect()
    {
        var accepted=_listener.AcceptTcpClientAsync(_deadline.Token).AsTask();
        if(!await Client.ConnectAsync("127.0.0.1",((IPEndPoint)_listener.LocalEndpoint).Port))throw new IOException("reconnect_failed");
        _remote=await accepted;
    }
    internal int Available => _remote.Available;
    internal void ClosePeer() => _remote.Dispose();
    internal async Task DrainClosed()
    {
        while (await FrameCodec.ReadAsync(_remote.GetStream(), _deadline.Token) is { } packet) Received.Add(packet);
    }
    internal Task Send<T>(ushort op, T value) where T : Versioned => FrameCodec.WriteAsync(_remote.GetStream(), op, WireJson.Encode(value), _deadline.Token);
    internal Task SendBytes(ushort op, byte[] payload) => FrameCodec.WriteAsync(_remote.GetStream(), op, payload, _deadline.Token);
    internal Task SendWorld(MobilePacket packet) => SendBytes(packet.Opcode, packet.Payload);
    internal async Task WaitIncoming()
    { long end=System.Environment.TickCount64+10000; while (Client.Connection.Incoming.IsEmpty) { if(System.Environment.TickCount64>end)throw new TimeoutException("fixture incoming deadline"); _deadline.Token.ThrowIfCancellationRequested(); await Task.Delay(1, _deadline.Token); } }
    internal async Task Until(Func<bool> condition)
    {
        long end=System.Environment.TickCount64+10000;
        while (!condition())
        {
            if(System.Environment.TickCount64>end)throw new TimeoutException("fixture phase deadline:"+Client.Phase);
            _deadline.Token.ThrowIfCancellationRequested(); Client.Pump();
            if (Client.Phase is MobileBootstrapPhase.Failed or MobileBootstrapPhase.Disconnected && !condition()) throw new InvalidOperationException("unexpected_fixture_failure:" + Client.Failure);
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
        _ = await Read(); await Send(Op.AuthResult, new AuthResult { RequestId = id, RuntimeMode = Client.EnableCrossMap ? MobileBootstrapClient.CrossMapRuntimeMode : Client.EnableOrdinaryCreature ? (Client.EnableRepeatedPath ? MobileBootstrapClient.OrdinaryCreatureRepeatedRuntimeMode : MobileBootstrapClient.OrdinaryCreatureRuntimeMode) : "new-mobile-repeated-v1", Success = true, Username = "independent_fixture" });
        var reply = await Reply(); Client.Pump(); return reply;
    }
    internal async Task Loading()
    {
        string id = Client.SendControl(Op.CharacterSelect, new CharacterSelectRequest { CharacterId = 77 }); _ = await Read();
        await Send(Op.Result, new ActionResult { RequestId = id, RequestOpcode = Op.CharacterSelect, Success = true });
        await SendWorld(MobileWorldCodec.EncodeLoadMap(new(HeroGuid, Instance, new(Position.X, Position.Y, Position.Z, 0))));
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
            Locatable = new() { InstanceGuidConsumedDiscarded = Instance, Position = MobileBootstrapPresentation.NpcSourcePosition, Direction = new(-1, 0, 0), ModelId = 4075, LifeTimeMilliseconds = -1, SpawnElapsedMilliseconds = 1234 },
            Unit = new() { CharPrototypeId = 1116 }, Creature = new() { SpawnId = 24849, NameOverride = "野叟" }
        }; b.Values32[4] = 80; b.Values32[5] = 1; b.Values32[18] = -1; b.Values32[24] = 3035; b.Values64[3] = 75; b.Values64[4] = 100; return b;
    }
    public ValueTask DisposeAsync()
    { Client.Dispose(); _remote?.Dispose(); _listener.Stop(); _deadline.Dispose(); return ValueTask.CompletedTask; }
}

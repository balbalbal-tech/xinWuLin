using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Shared;

internal sealed class AdventureClock : TimeProvider
{
    private long _ticks;
    public override long TimestampFrequency => TimeSpan.TicksPerSecond;
    public override long GetTimestamp() => Interlocked.Read(ref _ticks);
    public override DateTimeOffset GetUtcNow() => DateTimeOffset.UnixEpoch.AddTicks(GetTimestamp());
    internal void Advance(TimeSpan duration) => Interlocked.Add(ref _ticks, duration.Ticks);
}

// Real production framing over real loopback TCP. No response synthesis, bypassed
// authentication, source fixture import, direct movement, or direct scheduler calls.
internal sealed class AdventureWire : IAsyncDisposable
{
    private readonly TcpClient _client = new();
    internal List<Packet> Observed { get; } = [];
    internal static async Task<AdventureWire> Connect(int port)
    {
        var client = new AdventureWire();
        await client._client.ConnectAsync("127.0.0.1", port); client._client.NoDelay = true;
        return client;
    }
    internal Task<Packet> Call(ushort opcode, Versioned request)
    {
        if (request.RequestId.Length == 0) request = request with { RequestId = Guid.NewGuid().ToString("N") };
        return Send(opcode, WireJson.Encode((object)request), request.RequestId);
    }
    internal Task<Packet> Raw(ushort opcode, string json, string? expectedId = null)
    {
        using var document = JsonDocument.Parse(json);
        string id = expectedId ?? (document.RootElement.ValueKind == JsonValueKind.Object &&
            document.RootElement.TryGetProperty("requestId", out var value) && value.ValueKind == JsonValueKind.String ? value.GetString()! : "");
        return Send(opcode, Encoding.UTF8.GetBytes(json), id);
    }
    private async Task<Packet> Send(ushort opcode, byte[] payload, string id)
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(12));
        await FrameCodec.WriteAsync(_client.GetStream(), opcode, payload, timeout.Token);
        return await Receive(p =>
        {
            using var document = JsonDocument.Parse(p.Payload);
            string replyId = document.RootElement.GetProperty("requestId").GetString() ?? "";
            return (id.Length > 0 && replyId == id) || (p.Opcode == Op.Result && replyId.Length == 0 && p.Json<ActionResult>().RequestOpcode == opcode);
        }, timeout.Token);
    }
    private async Task<Packet> Receive(Func<Packet, bool> predicate, CancellationToken cancellation)
    {
        for (;;)
        {
            var packet = await FrameCodec.ReadAsync(_client.GetStream(), cancellation) ?? throw new IOException("adventure_test_peer_closed");
            Observed.Add(packet); if (predicate(packet)) return packet;
        }
    }
    internal async Task<AdventureMovementState> ChangedAfter(long revision)
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(6));
        return (await Receive(p => p.Opcode == AdventureMovementOp.Changed &&
            p.Json<AdventureMovementReply>().State!.PositionRevision > revision, timeout.Token)).Json<AdventureMovementReply>().State!;
    }
    internal Task<Packet> PathCall(PathWireMessage message)
    {var packet=PathMovementCodec.Encode(message);return Send(packet.Opcode,packet.Payload,message.RequestId);}
    internal async Task<PathWireMessage> PathUpdate(ushort opcode)
    {using var timeout=new CancellationTokenSource(TimeSpan.FromSeconds(6));return PathMovementCodec.DecodeServerUpdate(await Receive(p=>p.Opcode==opcode,timeout.Token));}
    internal async Task<PathCorrection> PathCorrectionAfter(long revision)
    {using var timeout=new CancellationTokenSource(TimeSpan.FromSeconds(6));return (PathCorrection)PathMovementCodec.DecodeServerUpdate(await Receive(p=>p.Opcode==PathMovementOp.Correction&&((PathCorrection)PathMovementCodec.DecodeServerUpdate(p)).Cursor.PositionRevision>revision,timeout.Token));}
    internal async Task<bool> Closed()
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(4));
        try { for (;;) { if (await FrameCodec.ReadAsync(_client.GetStream(), timeout.Token) is null) return true; } }
        catch (Exception e) when (e is IOException or SocketException or ObjectDisposedException) { return true; }
        catch (OperationCanceledException) { return false; }
    }
    public ValueTask DisposeAsync() { _client.Dispose(); return ValueTask.CompletedTask; }
}

internal sealed class AdventureFixture : IAsyncDisposable
{
    internal string Root { get; }
    internal string Maps { get; }
    internal string Save { get; }
    internal string StoreFile => Path.Combine(Save, "business-world.json");
    internal AdventureClock Clock { get; } = new();
    internal BusinessServer Host { get; }
    internal AdventureNavigation Navigation { get; }
    internal AdventureFixture(string root, string maps, string save, bool enabled = true, bool legacyServices = false,bool pathEnabled=false)
    {
        Root = root; Maps = maps; Save = save;
        string nav = Path.Combine(root, "server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz");
        Navigation = AdventureNavigation.Load(nav);
        Host = new(new(Path.Combine(root, "server-business/ModernLua/data/npc-learning"), save, maps, 0,
            WantedLifecycleRoot: legacyServices ? Path.Combine(root, "server-business/Online/WantedQuest") : null,
            WantedCombatConfig: legacyServices ? Path.Combine(root, "config/wanted-combat-v1.json") : null,
            WantedDeathSourceRoot: legacyServices ? Path.Combine(root, "server-business/Online/WantedCombat/DeathSources") : null,
            AdventureNavigationPath: enabled ? nav : null,AdventurePathEnabled:pathEnabled), Clock);
    }
    internal static AuthRequest Credentials() => new()
    {
        Username = "a" + Convert.ToHexString(RandomNumberGenerator.GetBytes(8)).ToLowerInvariant(),
        Password = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32))
    };
    internal async Task<AdventureWire> Register(AuthRequest credentials)
    {
        var client = await AdventureWire.Connect(Host.Port);
        var result = (await client.Call(Op.AuthRegister, credentials)).Json<AuthResult>();
        if (!result.Success || result.Characters.Count != 0) throw new InvalidOperationException("adventure_test_fresh_registration");
        return client;
    }
    internal async Task<AdventureWire> Login(AuthRequest credentials)
    {
        var client = await AdventureWire.Connect(Host.Port);
        if (!(await client.Call(Op.AuthLogin, credentials)).Json<AuthResult>().Success) throw new InvalidOperationException("adventure_test_login");
        return client;
    }
    internal static AdventureCreateRequest Intent(string name = "江湖新客") => new()
    {
        CreationId = Guid.NewGuid().ToString("N"), Name = name, AppearanceId = AdventureInitialPolicy.AppearanceId,
        Gender = "male", PolicyId = AdventureInitialPolicy.Id, PolicyVersion = AdventureInitialPolicy.Version
    };
    internal static async Task<AdventureCreateResult> Create(AdventureWire client, AdventureCreateRequest intent) =>
        (await client.Call(AdventureOp.Create, intent)).Json<AdventureCreateResult>();
    internal static async Task<AdventureMovementState> Select(AdventureWire client, uint id)
    {
        if (!(await client.Call(Op.CharacterSelect, new CharacterSelectRequest { CharacterId = id })).Json<ActionResult>().Success)
            throw new InvalidOperationException("adventure_test_select");
        return await State(client);
    }
    internal static async Task<AdventureMovementState> State(AdventureWire client) =>
        (await client.Call(AdventureMovementOp.StateRequest, new EmptyRequest())).Json<AdventureMovementReply>().State ?? throw new InvalidOperationException("adventure_test_no_movement_state");
    internal static async Task<AdventureWorldState> World(AdventureWire client) =>
        (await client.Call(AdventureOp.WorldRequest, new EmptyRequest())).Json<AdventureWorldState>();
    internal static AdventureMoveRequest Move(AdventureMovementState state, Vec3 target, long? sequence = null) => new()
    {
        CharacterId = state.CharacterId, CharacterGeneration = state.CharacterGeneration, Session = state.Session,
        Sequence = sequence ?? state.LastSequence + 1, PolicyId = state.PolicyId, PolicyVersion = state.PolicyVersion,
        TargetX = target.X, TargetZ = target.Z
    };
    internal static AdventureStopRequest Stop(AdventureMovementState state, long? sequence = null) => new()
    {
        CharacterId = state.CharacterId, CharacterGeneration = state.CharacterGeneration, Session = state.Session,
        Sequence = sequence ?? state.LastSequence + 1, PolicyId = state.PolicyId, PolicyVersion = state.PolicyVersion
    };
    internal static Vec3 Target(string key) => AdventureNavigation.Npcs.Single(n => n.Key == key).Position;
    internal async Task<AdventureMovementState> Step(AdventureWire client, AdventureMovementState previous)
    {
        Clock.Advance(TimeSpan.FromMilliseconds(100));
        return await client.ChangedAfter(previous.PositionRevision);
    }
    // Fault hooks are armed/cleared by a real Ping dispatch under the server gate.
    // They affect the real store write only, never replies or player state.
    internal async Task Fault(AdventureWire client, bool enabled, bool npcBeforeSave = false)
    {
        string id = Guid.NewGuid().ToString("N");
        Host.BeforeHandle = packet =>
        {
            if (packet.Opcode != Op.Ping || packet.Json<EmptyRequest>().RequestId != id) return;
            if (npcBeforeSave) Host.Npc.BeforeSave = enabled ? () => throw new IOException("adventure_test_controlled_npc_save_failure") : null;
            else Host.Store.BeforeReplace = enabled ? () => throw new IOException("adventure_test_controlled_save_failure") : null;
            Host.BeforeHandle = null;
        };
        await client.Call(Op.Ping, new EmptyRequest { RequestId = id });
    }
    internal string StateJson() => JsonSerializer.Serialize(Host.Store.State, BusinessStore.Json);
    public ValueTask DisposeAsync() => Host.DisposeAsync();
}

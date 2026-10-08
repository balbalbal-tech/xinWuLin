using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Shared;

internal sealed class MergedHostClock : TimeProvider
{
    private long _ticks;
    public override long TimestampFrequency => TimeSpan.TicksPerSecond;
    public override long GetTimestamp() => Interlocked.Read(ref _ticks);
    public override DateTimeOffset GetUtcNow() => DateTimeOffset.UnixEpoch.AddTicks(GetTimestamp());
    internal void Advance(TimeSpan duration) => Interlocked.Add(ref _ticks, duration.Ticks);
}

// Real production framing over real loopback TCP. No response synthesis, bypassed
// authentication, direct movement, or direct scheduler calls. Suite preparation
// separately establishes explicitly marked isolated QA actor conditions.
internal sealed class MergedHostWire : IAsyncDisposable
{
    private readonly TcpClient _client = new();
    internal List<Packet> Observed { get; } = [];
    internal static async Task<MergedHostWire> Connect(int port)
    {
        var client = new MergedHostWire();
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
            var packet = await FrameCodec.ReadAsync(_client.GetStream(), cancellation) ?? throw new IOException("starter_host_test_peer_closed");
            Observed.Add(packet); if (predicate(packet)) return packet;
        }
    }
    internal async Task<AdventureMovementState> ChangedAfter(long revision)
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(6));
        return (await Receive(p => p.Opcode == AdventureMovementOp.Changed &&
            p.Json<AdventureMovementReply>().State!.PositionRevision > revision, timeout.Token)).Json<AdventureMovementReply>().State!;
    }
    internal async Task<ActiveSkillState> ActiveChangedAfter(int observedIndex,Func<ActiveSkillState,bool> predicate)
    {
        bool Match(Packet packet)=>packet.Opcode==ActiveSkillOp.Changed&&predicate(packet.Json<ActiveSkillState>());
        var already=Observed.Skip(observedIndex).FirstOrDefault(Match);
        if(already is not null)return already.Json<ActiveSkillState>();
        using var timeout=new CancellationTokenSource(TimeSpan.FromSeconds(8));
        return (await Receive(Match,timeout.Token)).Json<ActiveSkillState>();
    }
    internal async Task<bool> Closed()
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(4));
        try { for (;;) { if (await FrameCodec.ReadAsync(_client.GetStream(), timeout.Token) is null) return true; } }
        catch (Exception e) when (e is IOException or SocketException or ObjectDisposedException) { return true; }
        catch (OperationCanceledException) { return false; }
    }
    public ValueTask DisposeAsync() { _client.Dispose(); return ValueTask.CompletedTask; }
}

internal sealed class MergedHostFixture : IAsyncDisposable
{
    internal string Root { get; }
    internal string Maps { get; }
    internal string Save { get; }
    internal string StoreFile => Path.Combine(Save, "business-world.json");
    internal MergedHostClock Clock { get; } = new();
    internal BusinessServer Host { get; }
    internal AdventureNavigation Navigation { get; }
    internal MergedHostFixture(string root, string maps, string save, bool enabled = true, bool includeData = true, uint seed = 35)
    {
        Root = root; Maps = maps; Save = save;
        string nav = Path.Combine(root, "server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz");
        Navigation = AdventureNavigation.Load(nav);
        Host = new(new(Path.Combine(root, "server-business/ModernLua/data/npc-learning"), save, maps, 0,
            AdventureNavigationPath: nav,
            StarterStoryRoot: includeData ? Path.Combine(root, "server-business/Online/StarterStory/Resources") : null,
            StarterStoryEnabled: enabled, CityTourRoot: Path.Combine(root, "server-business/Online/CityTour/Resources"),
            CombatSkillRoot: Path.Combine(root, "server-business/Online/CombatSkills/Resources"),
            CombatIsolatedQaEnabled: true, CombatQaInitialSeed: 1228,
            ActiveSkillQaEnabled: true, ActiveSkillQaInitialSeed: seed,
            StarterTrainingRoot: Path.Combine(root, "server-business/Online/StarterTraining/Resources")), Clock);
    }
    internal static AuthRequest Credentials() => new()
    {
        Username = "qa35_" + Convert.ToHexString(RandomNumberGenerator.GetBytes(8)).ToLowerInvariant(),
        Password = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32))
    };
    internal async Task<MergedHostWire> Register(AuthRequest credentials)
    {
        var client = await MergedHostWire.Connect(Host.Port);
        var result = (await client.Call(Op.AuthRegister, credentials)).Json<AuthResult>();
        if (!result.Success || result.Characters.Count != 0) throw new InvalidOperationException("starter_host_test_fresh_registration");
        return client;
    }
    internal async Task<MergedHostWire> Login(AuthRequest credentials)
    {
        var client = await MergedHostWire.Connect(Host.Port);
        if (!(await client.Call(Op.AuthLogin, credentials)).Json<AuthResult>().Success) throw new InvalidOperationException("starter_host_test_login");
        return client;
    }
    internal static AdventureCreateRequest Intent(string name = "蝶恋花测试") => new()
    {
        CreationId = Guid.NewGuid().ToString("N"), Name = name, AppearanceId = AdventureInitialPolicy.AppearanceId,
        Gender = "male", PolicyId = AdventureInitialPolicy.Id, PolicyVersion = AdventureInitialPolicy.Version
    };
    internal static async Task<AdventureCreateResult> Create(MergedHostWire client, AdventureCreateRequest intent) =>
        (await client.Call(AdventureOp.Create, intent)).Json<AdventureCreateResult>();
    internal static async Task<AdventureMovementState> Select(MergedHostWire client, uint id)
    {
        if (!(await client.Call(Op.CharacterSelect, new CharacterSelectRequest { CharacterId = id })).Json<ActionResult>().Success)
            throw new InvalidOperationException("starter_host_test_select");
        return await State(client);
    }
    internal static async Task<AdventureMovementState> State(MergedHostWire client) =>
        (await client.Call(AdventureMovementOp.StateRequest, new EmptyRequest())).Json<AdventureMovementReply>().State ?? throw new InvalidOperationException("starter_host_test_no_movement_state");
    internal static async Task<AdventureWorldState> World(MergedHostWire client) =>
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
    internal async Task<AdventureMovementState> Step(MergedHostWire client, AdventureMovementState previous)
    {
        Clock.Advance(TimeSpan.FromMilliseconds(100));
        return await client.ChangedAfter(previous.PositionRevision);
    }
    // Fault hooks are armed/cleared by a real Ping dispatch under the server gate.
    // They affect the real store write only, never replies or player state.
    internal async Task Fault(MergedHostWire client, bool enabled, bool npcBeforeSave = false)
    {
        string id = Guid.NewGuid().ToString("N");
        Host.BeforeHandle = packet =>
        {
            if (packet.Opcode != Op.Ping || packet.Json<EmptyRequest>().RequestId != id) return;
            if (npcBeforeSave) Host.Npc.BeforeSave = enabled ? () => throw new IOException("starter_host_test_controlled_npc_save_failure") : null;
            else Host.Store.BeforeReplace = enabled ? () => throw new IOException("starter_host_test_controlled_save_failure") : null;
            Host.BeforeHandle = null;
        };
        await client.Call(Op.Ping, new EmptyRequest { RequestId = id });
    }
    internal string StateJson() => JsonSerializer.Serialize(Host.Store.State, BusinessStore.Json);
    public ValueTask DisposeAsync() => Host.DisposeAsync();
}

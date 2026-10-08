using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.CityTour;
using Jianxia2.Shared;

internal sealed class CompositeClock : TimeProvider
{
    private long _ticks;
    public override long TimestampFrequency => TimeSpan.TicksPerSecond;
    public override long GetTimestamp() => Interlocked.Read(ref _ticks);
    public override DateTimeOffset GetUtcNow() => DateTimeOffset.UnixEpoch.AddTicks(GetTimestamp());
    internal void Advance(TimeSpan duration) => Interlocked.Add(ref _ticks, duration.Ticks);
}

// Real production framing over real loopback TCP. No response synthesis, bypassed
// authentication, source fixture import, direct movement, or direct scheduler calls.
internal sealed class CompositeWire : IAsyncDisposable
{
    private readonly TcpClient _client = new();
    internal List<Packet> Observed { get; } = [];
    internal static async Task<CompositeWire> Connect(int port)
    {
        var client = new CompositeWire();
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
            var packet = await FrameCodec.ReadAsync(_client.GetStream(), cancellation) ?? throw new IOException("city_host_test_peer_closed");
            Observed.Add(packet); if (predicate(packet)) return packet;
        }
    }
    internal async Task<AdventureMovementState> ChangedAfter(AdventureMovementState previous)
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(6));
        return (await Receive(p =>
        {
            if (p.Opcode != AdventureMovementOp.Changed || p.Json<AdventureMovementReply>().State is not { } state) return false;
            // A route already at its destination legitimately halts without a
            // canonical position write/revision increment. Match the exact live
            // session/sequence and terminal state, not an older queued event.
            return state.CharacterId == previous.CharacterId && state.CharacterGeneration == previous.CharacterGeneration &&
                state.Session == previous.Session && state.LastSequence == previous.LastSequence &&
                (state.PositionRevision > previous.PositionRevision || state.PositionRevision == previous.PositionRevision && !state.Moving);
        }, timeout.Token)).Json<AdventureMovementReply>().State!;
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

internal sealed class CompositeFixture : IAsyncDisposable
{
    internal string Root { get; }
    internal string Maps { get; }
    internal string Save { get; }
    internal string StoreFile => Path.Combine(Save, "business-world.json");
    internal CompositeClock Clock { get; } = new();
    internal BusinessServer Host { get; }
    internal AdventureNavigation Navigation { get; }
    internal CompositeFixture(string root, string maps, string save, bool enabled = true, bool includeData = true, bool city = true)
    {
        Root = root; Maps = maps; Save = save;
        string nav = Path.Combine(root, "server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz");
        Navigation = AdventureNavigation.Load(nav);
        Host = new(new(Path.Combine(root, "server-business/ModernLua/data/npc-learning"), save, maps, 0,
            AdventureNavigationPath: nav,
            StarterStoryRoot: includeData ? Path.Combine(root, "server-business/Online/StarterStory/Resources") : null,
            StarterStoryEnabled: enabled, CityTourRoot: city ? Path.Combine(root, "server-business/Online/CityTour/Resources") : null,
            CombatSkillRoot: Path.Combine(root,"server-business/Online/CombatSkills/Resources"),
            CombatIsolatedQaEnabled: true, CombatQaInitialSeed: 1228), Clock);
    }
    internal static AuthRequest Credentials() => new()
    {
        Username = "a" + Convert.ToHexString(RandomNumberGenerator.GetBytes(8)).ToLowerInvariant(),
        Password = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32))
    };
    internal async Task<CompositeWire> Register(AuthRequest credentials)
    {
        var client = await CompositeWire.Connect(Host.Port);
        var result = (await client.Call(Op.AuthRegister, credentials)).Json<AuthResult>();
        if (!result.Success || result.Characters.Count != 0) throw new InvalidOperationException("city_host_test_fresh_registration");
        return client;
    }
    internal async Task<CompositeWire> Login(AuthRequest credentials)
    {
        var client = await CompositeWire.Connect(Host.Port);
        if (!(await client.Call(Op.AuthLogin, credentials)).Json<AuthResult>().Success) throw new InvalidOperationException("city_host_test_login");
        return client;
    }
    internal static AdventureCreateRequest Intent(string name = "剧情新客") => new()
    {
        CreationId = Guid.NewGuid().ToString("N"), Name = name, AppearanceId = AdventureInitialPolicy.AppearanceId,
        Gender = "male", PolicyId = AdventureInitialPolicy.Id, PolicyVersion = AdventureInitialPolicy.Version
    };
    internal static async Task<AdventureCreateResult> Create(CompositeWire client, AdventureCreateRequest intent) =>
        (await client.Call(AdventureOp.Create, intent)).Json<AdventureCreateResult>();
    internal static async Task<AdventureMovementState> Select(CompositeWire client, uint id)
    {
        if (!(await client.Call(Op.CharacterSelect, new CharacterSelectRequest { CharacterId = id })).Json<ActionResult>().Success)
            throw new InvalidOperationException("city_host_test_select");
        return await State(client);
    }
    internal static async Task<AdventureMovementState> State(CompositeWire client) =>
        (await client.Call(AdventureMovementOp.StateRequest, new EmptyRequest())).Json<AdventureMovementReply>().State ?? throw new InvalidOperationException("city_host_test_no_movement_state");
    internal static async Task<AdventureWorldState> World(CompositeWire client) =>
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
    internal static Vec3 Target(string key) => CityTourContacts.AllNpcs.Single(n => n.Key == key).Position;
    internal async Task<AdventureMovementState> Step(CompositeWire client, AdventureMovementState previous)
    {
        Clock.Advance(TimeSpan.FromMilliseconds(100));
        return await client.ChangedAfter(previous);
    }
    // Fault hooks are armed/cleared by a real Ping dispatch under the server gate.
    // They affect the real store write only, never replies or player state.
    internal async Task Fault(CompositeWire client, bool enabled, bool npcBeforeSave = false)
    {
        string id = Guid.NewGuid().ToString("N");
        Host.BeforeHandle = packet =>
        {
            if (packet.Opcode != Op.Ping || packet.Json<EmptyRequest>().RequestId != id) return;
            if (npcBeforeSave) Host.Npc.BeforeSave = enabled ? () => throw new IOException("city_host_test_controlled_npc_save_failure") : null;
            else Host.Store.BeforeReplace = enabled ? () => throw new IOException("city_host_test_controlled_save_failure") : null;
            Host.BeforeHandle = null;
        };
        await client.Call(Op.Ping, new EmptyRequest { RequestId = id });
    }
    internal string StateJson() => JsonSerializer.Serialize(Host.Store.State, BusinessStore.Json);
    public ValueTask DisposeAsync() => Host.DisposeAsync();
}

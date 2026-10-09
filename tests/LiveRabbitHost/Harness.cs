using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.CityTour;
using Jianxia2.Shared;

internal sealed class TrainingHostClock : TimeProvider
{
    private long _ticks;
    private long _utcOffset;
    public override long TimestampFrequency => TimeSpan.TicksPerSecond;
    public override long GetTimestamp() => Interlocked.Read(ref _ticks);
    public override DateTimeOffset GetUtcNow() => DateTimeOffset.UnixEpoch.AddTicks(checked(GetTimestamp() + Interlocked.Read(ref _utcOffset)));
    internal void Advance(TimeSpan duration) => Interlocked.Add(ref _ticks, duration.Ticks);
    internal void AdjustUtcOnly(TimeSpan duration) => Interlocked.Add(ref _utcOffset, duration.Ticks);
}

// Real production framing over real loopback TCP. No response synthesis, bypassed
// authentication, source fixture import, direct movement, or direct scheduler calls.
internal sealed class TrainingHostWire : IAsyncDisposable
{
    private readonly TcpClient _client = new();
    internal List<Packet> Observed { get; } = [];
    // Attack bytes stay private in memory so a retry can be proven identical.
    // Never persist these bytes: they contain the opaque interaction token.
    internal List<(string Id, byte[] Payload)> TrainingRequests { get; } = [];
    internal static async Task<TrainingHostWire> Connect(int port)
    {
        var client = new TrainingHostWire();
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
        if (opcode == StarterTrainingOp.Attack) TrainingRequests.Add((id, payload.ToArray()));
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(12));
        await FrameCodec.WriteAsync(_client.GetStream(), opcode, payload, timeout.Token);
        return await Receive(p =>
        {
            using var document = JsonDocument.Parse(p.Payload);
            string replyId = document.RootElement.GetProperty("requestId").GetString() ?? "";
            return (id.Length > 0 && replyId == id) || (id.Length == 0 && p.Opcode == Op.Result && replyId.Length == 0 && p.Json<ActionResult>().RequestOpcode == opcode);
        }, timeout.Token);
    }
    private async Task<Packet> Receive(Func<Packet, bool> predicate, CancellationToken cancellation)
    {
        for (;;)
        {
            var packet = await FrameCodec.ReadAsync(_client.GetStream(), cancellation) ?? throw new IOException("training_host_test_peer_closed");
            Observed.Add(packet);
            if(packet.Opcode is NoviceHuntingOp.Reply or NoviceHuntingOp.Changed)
                if(!Jianxia2.Client.Business.NoviceHuntingEnvelope.TryReply(packet,out _))throw new InvalidDataException("real_hunting_packet_rejected_by_client:"+packet.Opcode);
            if(packet.Opcode is OrdinaryCombatOp.State or OrdinaryCombatOp.Reply or OrdinaryCombatOp.Changed)
                if(!Jianxia2.Client.Business.OrdinaryCombatEnvelope.TryRead(packet,out _,out _))throw new InvalidDataException("real_ordinary_packet_rejected_by_client:"+packet.Opcode);
            if(packet.Opcode is ActiveSkillOp.State or ActiveSkillOp.Reply or ActiveSkillOp.Changed)
                if(!Jianxia2.Client.Business.ActiveSkillEnvelope.TryRead(packet,out _,out _))throw new InvalidDataException("real_active_packet_rejected_by_client:"+packet.Opcode);
            if (predicate(packet)) return packet;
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

internal sealed class TrainingHostFixture : IAsyncDisposable
{
    internal string Root { get; }
    internal string Maps { get; }
    internal string Save { get; }
    internal string StoreFile => Path.Combine(Save, "business-world.json");
    internal TrainingHostClock Clock { get; } = new();
    internal BusinessServer Host { get; }
    internal AdventureNavigation Navigation { get; }
    internal TrainingHostFixture(string root, string maps, string save, bool enabled = true, bool includeData = true, bool city = true, bool training = true, long initialClockTicks = 0, bool town = true, bool storage = true)
    {
        Root = root; Maps = maps; Save = save;
        Clock.Advance(TimeSpan.FromTicks(initialClockTicks));
        string nav = Path.Combine(root, "server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz");
        Navigation = AdventureNavigation.Load(nav);
        Host = new(new(Path.Combine(root, "server-business/ModernLua/data/npc-learning"), save, maps, 0,
            AdventureNavigationPath: nav,
            StarterStoryRoot: includeData ? Path.Combine(root, "server-business/Online/StarterStory/Resources") : null,
            StarterStoryEnabled: enabled, CityTourRoot: city ? Path.Combine(root, "server-business/Online/CityTour/Resources") : null,
            StarterTrainingRoot: training ? Path.Combine(root, "server-business/Online/StarterTraining/Resources") : null,
            StarterTownRoot: town ? Path.Combine(root, "server-business/Online/StarterTown/Resources") : null,
            StarterTownTeacherGuardPolicy: town ? "new-local-teacher-anti-enthrallment0-v1" : null,NoviceHuntingRoot: town ? Path.Combine(root,"server-business/Online/NoviceHunting/Resources"):null,OrdinaryCraftingRoot:Path.Combine(root,"server-business/Online/OrdinaryCrafting/Resources"),OrdinaryGrowthRoot:Path.Combine(root,"server-business/ModernLua/data/player-growth"),OrdinaryGrowthExperienceRoot:Path.Combine(root,"server-business/Online/WantedCombat/ExperienceSources"),OrdinaryStorageEnabled:storage,OrdinaryCombatEnabled:true), Clock);
    }
    internal static AuthRequest Credentials() => new()
    {
        Username = "a" + Convert.ToHexString(RandomNumberGenerator.GetBytes(8)).ToLowerInvariant(),
        Password = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32))
    };
    internal async Task<TrainingHostWire> Register(AuthRequest credentials)
    {
        var client = await TrainingHostWire.Connect(Host.Port);
        var result = (await client.Call(Op.AuthRegister, credentials)).Json<AuthResult>();
        if (!result.Success || result.Characters.Count != 0) throw new InvalidOperationException("training_host_test_fresh_registration");
        return client;
    }
    internal async Task<TrainingHostWire> Login(AuthRequest credentials)
    {
        var client = await TrainingHostWire.Connect(Host.Port);
        if (!(await client.Call(Op.AuthLogin, credentials)).Json<AuthResult>().Success) throw new InvalidOperationException("training_host_test_login");
        return client;
    }
    internal static AdventureCreateRequest Intent(string name = "剧情新客") => new()
    {
        CreationId = Guid.NewGuid().ToString("N"), Name = name, AppearanceId = AdventureInitialPolicy.AppearanceId,
        Gender = "male", PolicyId = AdventureInitialPolicy.Id, PolicyVersion = AdventureInitialPolicy.Version
    };
    internal static async Task<AdventureCreateResult> Create(TrainingHostWire client, AdventureCreateRequest intent) =>
        (await client.Call(AdventureOp.Create, intent)).Json<AdventureCreateResult>();
    internal static async Task<AdventureMovementState> Select(TrainingHostWire client, uint id)
    {
        var reply=(await client.Call(Op.CharacterSelect, new CharacterSelectRequest { CharacterId = id })).Json<ActionResult>();
        if (!reply.Success) throw new InvalidOperationException("storage_host_test_select:"+reply.Error);
        return await State(client);
    }
    internal static async Task<AdventureMovementState> State(TrainingHostWire client) =>
        (await client.Call(AdventureMovementOp.StateRequest, new EmptyRequest())).Json<AdventureMovementReply>().State ?? throw new InvalidOperationException("training_host_test_no_movement_state");
    internal static async Task<AdventureWorldState> World(TrainingHostWire client)
    {
        var packet=await client.Call(AdventureOp.WorldRequest,new EmptyRequest());
        if(!Jianxia2.Client.Business.AdventureEnvelope.TryWorld(packet,out var world))throw new InvalidOperationException("novice_production_world_decoder");
        if(world.Npcs.Count!=Jianxia2.BusinessHost.NoviceHunting.NoviceContacts.ForGender(world.Self.Gender).Count+(world.Npcs.Any(n=>n.Key==OrdinaryStorageNpcIdentity.NorthKey)?1:0)+(world.Npcs.Any(n=>n.Key==OrdinaryStorageNpcIdentity.EastKey)?1:0))throw new InvalidOperationException("novice_world_catalog_count");
        if(world.Npcs.Count==15) {var invalid=world with{Npcs=world.Npcs.Append(world.Npcs[0] with{Key="unexpected16"}).ToArray()};if(Jianxia2.Client.Business.AdventureEnvelope.TryWorld(new(AdventureOp.World,WireJson.Encode(invalid)),out _))throw new InvalidOperationException("novice_world16_admitted");}
        return world;
    }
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
    internal static Vec3 Target(string key) => CityTourContacts.ExtendedNpcs.Single(n => n.Key == key).Position;
    internal async Task<AdventureMovementState> Step(TrainingHostWire client, AdventureMovementState previous)
    {
        Clock.Advance(TimeSpan.FromMilliseconds(100));
        return await client.ChangedAfter(previous);
    }
    // Fault hooks are armed/cleared by a real Ping dispatch under the server gate.
    // They affect the real store write only, never replies or player state.
    internal async Task Fault(TrainingHostWire client, bool enabled, bool npcBeforeSave = false)
    {
        string id = Guid.NewGuid().ToString("N");
        Host.BeforeHandle = packet =>
        {
            if (packet.Opcode != Op.Ping || packet.Json<EmptyRequest>().RequestId != id) return;
            if (npcBeforeSave) Host.Npc.BeforeSave = enabled ? () => throw new IOException("training_host_test_controlled_npc_save_failure") : null;
            else Host.Store.BeforeReplace = enabled ? () => throw new IOException("training_host_test_controlled_save_failure") : null;
            Host.BeforeHandle = null;
        };
        await client.Call(Op.Ping, new EmptyRequest { RequestId = id });
    }
    internal string StateJson() => JsonSerializer.Serialize(Host.Store.State, BusinessStore.Json);
    public ValueTask DisposeAsync() { Host.Store.BeforeReplace=null;Host.Store.AfterWholeTransitionReplace=null;Host.BeforeLifecycleTick=null;Host.Npc.BeforeSave=null;return Host.DisposeAsync(); }
}

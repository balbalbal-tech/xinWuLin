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

// Real production GameConnection to a SYNTHETIC protocol peer. No production
// Host, Lua, original GS or Godot rendering claim. Separate from frozen 37+21.
var passed = new List<string>();
void Check(bool ok, string label) { if (!ok) throw new InvalidOperationException(label); passed.Add(label); }
void Reject(Action action, string label)
{
    bool rejected = false; try { action(); } catch (InvalidOperationException) { rejected = true; }
    Check(rejected, label);
}

await using (var f = await Fixture.Open())
{
    var c = f.Client;
    Reject(() => c.SendControl(Op.Ping, new EmptyRequest()), "ui_cannot_create_second_ping_owner");
    Reject(() => c.SendControl(Op.CharacterSelect, new CharacterSelectRequest { CharacterId = 77 }), "selection_before_auth_rejected");
    long before = c.ControlDecodeCount;
    var auth = await f.Authenticate();
    Check(auth.Opcode == Op.AuthResult && auth.RequestOpcode == Op.AuthRegister && auth.Value is AuthResult { Success: true }, "typed_auth_has_original_request_opcode");
    Check(c.ControlDecodeCount == before + 1 && c.ControlReplies.IsEmpty, "auth_control_decoded_once_and_consumed_once");
    string listId = c.SendControl(Op.CharacterList, new EmptyRequest()); var listRequest = await f.Read();
    Check(listRequest.Opcode == Op.CharacterList && listRequest.Json<EmptyRequest>().RequestId == listId, "typed_owner_preserves_existing_list_wire_schema");
    await f.Send(Op.CharacterListResult, new CharacterListResult { RequestId = "unmatched", Characters = [] });
    await f.Until(() => c.ControlDecodeCount == before + 2);
    Check(c.ControlReplies.IsEmpty, "unmatched_typed_control_not_published");
    await f.Send(Op.CharacterListResult, new CharacterListResult { RequestId = listId, Characters = [new() { Id = 77, Name = "测试侠客" }] });
    var list = await f.Reply();
    Check(list.RequestOpcode == Op.CharacterList && list.Value is CharacterListResult { Characters.Count: 1 }, "typed_list_correlated_without_raw_packet");
    string catId = c.SendControl(AdventureOp.CreationCatalogRequest, new EmptyRequest()); _ = await f.Read();
    await f.Send(AdventureOp.CreationCatalog, new AdventureCreationCatalog { RequestId = catId, Enabled = true, CanCreate = true,
        PolicyId = "source-policy", PolicyVersion = 1, Choices = [new(1011, "male", "男侠")] });
    Check((await f.Reply()).Value is AdventureCreationCatalog { Choices.Count: 1 }, "typed_creation_catalog_preserved");
    string createId = c.SendControl(AdventureOp.Create, new AdventureCreateRequest { AppearanceId = 1011, Gender = "male", Name = "测试侠客", CreationId = new string('c', 32) });
    var createdWire = await f.Read();
    Check(createdWire.Json<AdventureCreateRequest>().CreationId == new string('c', 32), "creation_id_transmitted_unchanged");
    await f.Send(AdventureOp.CreateResult, new AdventureCreateResult { RequestId = createId, Accepted = true, Saved = true, CharacterId = 77,
        Characters = [new() { Id = 77, Name = "测试侠客" }] });
    Check((await f.Reply()).Value is AdventureCreateResult { Accepted: true, Saved: true }, "typed_create_result_preserved");
    string select = c.SendControl(Op.CharacterSelect, new CharacterSelectRequest { CharacterId = 77 }); _ = await f.Read();
    await f.Send(Op.Result, new ActionResult { RequestId = select, RequestOpcode = Op.CharacterList, Success = true });
    long mismatchedCount = c.ControlDecodeCount; await f.Until(() => c.ControlDecodeCount > mismatchedCount);
    Check(c.ControlReplies.IsEmpty && c.Phase == MobileBootstrapPhase.Selecting, "wrong_request_opcode_does_not_consume_pending_selection");
    await f.Send(Op.Result, new ActionResult { RequestId = select, RequestOpcode = Op.CharacterSelect, Success = false, Error = "profile_unsupported" });
    Check((await f.Reply()).Value is ActionResult { Success: false } && c.Phase == MobileBootstrapPhase.Authenticated, "selection_refusal_retains_typed_reason_and_auth_state");
}

await using (var f = await Fixture.Open())
{
    var c = f.Client; await f.Authenticate(); await f.Loading();
    Check(c.Presentation.Map is not null && c.Presentation.Hero is null && c.Presentation.Npcs.Count == 0 && c.Objects.Count == 0,
        "44_commits_geometry_descriptor_without_entities");
    var map = c.Presentation.Map!;
    Check(map.FacadeId == c.InstanceId && map.ConnectionGeneration == c.ConnectionGeneration && map.ScopeEpoch == c.ScopeEpoch,
        "map_projection_contains_full_facade_generation_binding");
    f.Now = 999; c.Pump(); Check(c.KeepaliveSentCount == 0, "slow_geometry_waits_one_second_before_ping");
    f.Now = 1000; c.Pump(); var ping = await f.Read(); string pingId = ping.Json<EmptyRequest>().RequestId;
    Check(ping.Opcode == Op.Ping && c.KeepaliveAttempts == 1 && c.KeepalivePendingRequestId == pingId, "keepalive_active_while_geometry_loading");
    await f.Send(Op.Pong, new ActionResult { RequestId = new string('f', 32), RequestOpcode = Op.Ping, Success = true });
    await f.Until(() => c.ControlDecodeCount >= 3);
    Check(c.KeepalivePendingRequestId == pingId && c.KeepaliveAckCount == 0, "wrong_id_pong_cannot_ack_loading_owner");
    await f.Send(Op.Result, new ActionResult { RequestId = pingId, RequestOpcode = Op.Ping, Success = true });
    long seen = c.ControlDecodeCount; await f.Until(() => c.ControlDecodeCount > seen);
    Check(c.KeepalivePendingRequestId == pingId && c.KeepaliveAckCount == 0 && c.ControlReplies.IsEmpty, "success_result_is_not_pong_or_ui_control");
    f.Now = 5999; c.Pump(); Check(c.KeepaliveSentCount == 1, "ping_retry_not_early");
    f.Now = 6000; c.Pump(); var retry = await f.Read();
    Check(retry.Opcode == Op.Ping && retry.Json<EmptyRequest>().RequestId == pingId && c.KeepaliveAttempts == 2 && c.KeepaliveSentCount == 2,
        "same_id_single_retry_uses_same_production_socket");
    long beforeAck = c.ControlDecodeCount;
    await f.Send(Op.Pong, new ActionResult { RequestId = pingId, RequestOpcode = Op.Ping, Success = true });
    await f.Until(() => c.KeepaliveAckCount == 1);
    Check(c.ControlDecodeCount == beforeAck + 1 && c.ControlReplies.IsEmpty, "correlated_pong_decoded_once_and_never_replayed_to_ui");
    long epoch = c.ScopeEpoch;
    Check(!c.CompleteMapLoad(epoch - 1) && c.CompleteMapLoad(epoch) && !c.CompleteMapLoad(epoch), "geometry_completion_exact_epoch_and_once_only");
    var ready = await f.Read();
    Check(ready.Opcode == 45 && ready.Payload.Length == 0 && c.Objects.Count == 0 && c.Presentation.Npcs.Count == 0,
        "empty45_does_not_require_hero_or_npc");
    await f.EnterHero();
    Check(c.Phase == MobileBootstrapPhase.InMap && c.Presentation.Entered && c.Presentation.Hero is not null && c.Presentation.Npcs.Count == 0,
        "hero82_ready_without_delayed_npc82");
    var beforeNpc = c.Presentation;
    await f.SendWorld(MobileWorldCodec.EncodeCreateObject(new(ObjGuid.Create(24849, 10), Fixture.Npc()), Fixture.HeroGuid));
    await f.Until(() => c.Presentation.Npcs.Count == 1);
    var withNpc = c.Presentation;
    Check(beforeNpc.Npcs.Count == 0 && withNpc.Npcs.Count == 1, "older_snapshot_not_mutated_by_later_npc");
    await f.SendWorld(MobileWorldCodec.EncodeRemoveObject(ObjGuid.Create(24849, 10, 1)));
    long beforeWrongRemoval = c.ObservedOpcodes.Count; await f.Until(() => c.ObservedOpcodes.Count > beforeWrongRemoval);
    Check(c.Presentation.Npcs.Count == 1 && c.Presentation.Hero is not null && c.RemoveCount == 0, "foreign_server83_does_not_alias_current_npc");
    await f.SendWorld(MobileWorldCodec.EncodeRemoveObject(ObjGuid.Create(24849, 10)));
    await f.Until(() => c.Presentation.Npcs.Count == 0);
    Check(c.Presentation.Hero is not null && withNpc.Npcs.Count == 1 && c.RemoveCount == 1, "npc83_updates_new_snapshot_only_and_preserves_hero");
}

await using (var f = await Fixture.Open())
{
    var c = f.Client; await f.Authenticate();
    for (int i = 0; i < 32; i++) { c.SendControl(Op.CharacterList, new EmptyRequest { RequestId = "pending_" + i }); _ = await f.Read(); }
    Reject(() => c.SendControl(Op.CharacterList, new EmptyRequest()), "ordinary_pending_capacity_is_still_bounded");
    f.Now = 1000; c.Pump(); var ping = await f.Read();
    Check(ping.Opcode == Op.Ping && c.KeepaliveSentCount == 1, "full_control_pending_capacity_does_not_block_keepalive");
    f.Now = 6000; c.Pump(); var retry = await f.Read();
    Check(retry.Json<EmptyRequest>().RequestId == ping.Json<EmptyRequest>().RequestId, "full_capacity_same_id_keepalive_retry_succeeds");
    f.Now = 10999; c.Pump(); Check(c.Phase != MobileBootstrapPhase.Failed, "deadline_not_before_total_ten_seconds");
    f.Now = 11000; c.Pump();
    Check(c.Phase == MobileBootstrapPhase.Failed && c.Failure == "keepalive_ack_timeout" && !c.Connection.Connected && c.ControlReplies.IsEmpty,
        "total_ten_second_keepalive_deadline_fails_closed");
}

await using (var f = await Fixture.Open())
{
    var c = f.Client; await f.Authenticate(); f.Now = 1000; c.Pump(); var ping = await f.Read();
    await f.Send(Op.Pong, new ActionResult { RequestId = ping.Json<EmptyRequest>().RequestId, RequestOpcode = Op.Ping, Success = true });
    await f.WaitIncoming(); f.Now = 11000; c.Pump();
    Check(c.Phase == MobileBootstrapPhase.Failed && c.KeepaliveAckCount == 0, "queued_late_pong_cannot_revive_expired_owner");
}

await using (var f = await Fixture.Open())
{
    var c = f.Client;
    f.Now = 1000; c.Pump(); string oldPing = (await f.Read()).Json<EmptyRequest>().RequestId;
    long generation = c.AuthenticationGeneration; await f.Authenticate(); c.Pump();
    Check(c.AuthenticationGeneration > generation && c.KeepalivePendingRequestId is null, "auth_success_retires_pre_auth_probe");
    f.Now = 2000; c.Pump(); string currentPing = (await f.Read()).Json<EmptyRequest>().RequestId;
    await f.Send(Op.Pong, new ActionResult { RequestId = oldPing, RequestOpcode = Op.Ping, Success = true });
    await f.Until(() => c.ControlDecodeCount >= 2);
    Check(c.KeepalivePendingRequestId == currentPing && c.KeepaliveAckCount == 0, "old_auth_pong_does_not_ack_new_auth_owner");
    await f.Send(Op.Pong, new ActionResult { RequestId = currentPing, RequestOpcode = Op.Ping, Success = true });
    await f.Until(() => c.KeepaliveAckCount == 1);
    Check(c.KeepalivePendingRequestId is null, "new_auth_probe_accepts_only_current_pong");
}

foreach (ushort lifecycle in new[] { Op.CharacterLeave, Op.Logout })
{
    await using var f = await Fixture.Open(); var c = f.Client; await f.Authenticate(); await f.Loading();
    long retiredEpoch = c.ScopeEpoch; string request = c.SendControl(lifecycle, new EmptyRequest()); _ = await f.Read();
    Check(c.Phase == MobileBootstrapPhase.Leaving && c.Presentation.Map is null && !c.CompleteMapLoad(retiredEpoch), "lifecycle_local_retire_before_reply_" + lifecycle);
    await f.SendWorld(MobileWorldCodec.EncodeCreateObject(new(Fixture.HeroGuid, Fixture.Hero()), Fixture.HeroGuid));
    long oldSeen = c.ObservedOpcodes.Count; await f.Until(() => c.ObservedOpcodes.Count > oldSeen);
    Check(c.Objects.Count == 0 && c.Presentation.Hero is null && c.Phase == MobileBootstrapPhase.Leaving, "stale_known82_after_local_retire_ignored_" + lifecycle);
    await f.Send(Op.Result, new ActionResult { RequestId = request, RequestOpcode = lifecycle, Success = false, Error = "temporary_failure" });
    await f.Until(() => c.Phase == MobileBootstrapPhase.Failed);
    Check(c.Failure == "mobile_lifecycle_control_failed" && !c.Connection.Connected && c.Objects.Count == 0 && c.ControlReplies.IsEmpty,
        "failed_lifecycle_closes_without_invisible_selection_reuse_" + lifecycle);
}

await using (var f = await Fixture.Open())
{
    var c = f.Client; await f.Authenticate(); await f.Loading(); long oldEpoch = c.ScopeEpoch;
    string leave = c.SendControl(Op.CharacterLeave, new EmptyRequest()); _ = await f.Read();
    await f.Send(Op.Result, new ActionResult { RequestId = leave, RequestOpcode = Op.CharacterLeave, Success = true });
    var reply = await f.Reply();
    Check(reply.RequestOpcode == Op.CharacterLeave && c.Phase == MobileBootstrapPhase.Authenticated, "successful_leave_returns_to_authenticated_list_phase");
    await f.Loading();
    Check(c.ScopeEpoch > oldEpoch && !c.CompleteMapLoad(oldEpoch), "rapid_reselect_rejects_old_geometry_epoch");
    c.FailPresentation("mobile_geometry_missing");
    Check(c.Phase == MobileBootstrapPhase.Failed && !c.CompleteMapLoad(c.ScopeEpoch) && c.Presentation.Map is null, "failed_geometry_never_sends45");
    await f.DrainClosed();
    Check(!f.Received.Any(p => p.Opcode == 45), "failed_geometry_socket_has_zero45");
}

await using (var a = await Fixture.Open())
await using (var b = await Fixture.Open())
{
    await a.Authenticate(); await b.Authenticate(); await a.Loading(); await b.Loading();
    var oldMap = a.Client.Presentation.Map!; var newMap = b.Client.Presentation.Map!;
    Check(a.Client.ScopeEpoch == b.Client.ScopeEpoch && oldMap.FacadeId != newMap.FacadeId && oldMap != newMap,
        "replacement_facade_equal_numeric_epoch_has_distinct_binding");
    a.Client.Disconnect();
    Check(a.Client.Presentation.Map is null && !a.Client.CompleteMapLoad(oldMap.ScopeEpoch), "disconnected_facade_callback_cannot_send45");
}

foreach (ushort forbidden in new ushort[] { 2005, 2013, 2014, 2703, 1901, 65500 })
{
    foreach (bool leaving in new[] { false, true })
    {
        await using var f = await Fixture.Open(); var c = f.Client; await f.Authenticate();
        if (leaving) { await f.Loading(); c.SendControl(Op.CharacterLeave, new EmptyRequest()); _ = await f.Read(); }
        await f.SendBytes(forbidden, Encoding.UTF8.GetBytes("{}")); await f.Until(() => c.Phase == MobileBootstrapPhase.Failed);
        Check(c.Failure == "mobile_profile_forbids_world_opcode" && !c.Connection.Connected,
            "legacy_opcode_fails_closed_" + forbidden + "_" + (leaving ? "leaving" : "authenticated"));
    }
}

foreach (string kind in new[] { "unknown", "duplicate", "null_error", "string_success", "wrong_version" })
{
    await using var f = await Fixture.Open(); var c = f.Client;
    f.Now = 1000; c.Pump(); string id = (await f.Read()).Json<EmptyRequest>().RequestId;
    string json = Encoding.UTF8.GetString(WireJson.Encode(new ActionResult { RequestId = id, RequestOpcode = Op.Ping, Success = true }));
    json = kind switch {
        "unknown" => json[..^1] + ",\"extra\":1}",
        "duplicate" => json[..^1] + ",\"version\":1}",
        "null_error" => json.Replace("\"error\":\"\"", "\"error\":null"),
        "string_success" => json.Replace("\"success\":true", "\"success\":\"true\""),
        "wrong_version" => json.Replace("\"version\":1", "\"version\":2"), _ => throw new InvalidOperationException()
    };
    await f.SendBytes(Op.Pong, Encoding.UTF8.GetBytes(json)); await f.Until(() => c.Phase == MobileBootstrapPhase.Failed);
    Check(c.KeepaliveAckCount == 0 && c.ControlReplies.IsEmpty, "strict_malformed_pong_never_acknowledges_" + kind);
}

await using (var f = await Fixture.Open())
{
    var c = f.Client; await f.Authenticate();
    string create = c.SendControl(AdventureOp.Create, new AdventureCreateRequest { Name = "创建核验", AppearanceId = 1011, Gender = "male", CreationId = new string('a', 32) }); _ = await f.Read();
    await f.Send(AdventureOp.CreateResult, new AdventureCreateResult { RequestId = create, RequestOpcode = Op.CharacterList, Accepted = true, Saved = true, CharacterId = 77 });
    await f.Until(() => c.Phase == MobileBootstrapPhase.Failed);
    Check(c.Failure == "mobile_control_request_opcode_invalid" && c.ControlReplies.IsEmpty, "create_result_embedded_request_opcode_checked");
}

await using (var f = await Fixture.Open())
{
    var c = f.Client; await f.Authenticate(); await f.Loading();
    await f.Send(Op.Result, new ActionResult { RequestId = "", Error = "session_replaced", RequestOpcode = Op.AuthLogin, Success = false });
    await f.Until(() => c.Phase == MobileBootstrapPhase.Failed);
    Check(c.Failure == "mobile_session_replaced" && c.Presentation.Map is null && !c.Connection.Connected, "session_replacement_retires_map_and_connection");
}

// Legacy helper regression oracle: wrapper and decoded seam preserve exact consume
// semantics, identity generations and bounded retry without any TCP fixture timing.
var helper = new ConnectionKeepalive(); helper.Update(0, 1, 1, true); var first = helper.Update(1000, 1, 1, true)!;
var valid = new ActionResult { RequestId = first.RequestId, RequestOpcode = Op.Ping, Success = true };
Check(!helper.HandleDecoded(Op.Result, valid, 1001, 1, 1) && helper.Pending == first, "legacy_decoded_success_result_not_pong");
Check(helper.HandleDecoded(Op.Pong, valid, 1002, 9, 1) && helper.Pending == first, "decoded_old_connection_generation_rejected");
Check(helper.HandleDecoded(Op.Pong, valid, 1003, 1, 9) && helper.Pending == first, "decoded_old_auth_generation_rejected");
Check(ReferenceEquals(first, helper.Update(6000, 1, 1, true)), "legacy_helper_retry_same_object_and_id");
helper.Handle(new Packet(Op.Pong, WireJson.Encode(valid)), 6001, 1, 1);
Check(helper.Pending is null && helper.AckCount == 1 && helper.LastRttMs == -1, "legacy_packet_wrapper_accepts_retry_ack_without_ambiguous_rtt");
Console.WriteLine(JsonSerializer.Serialize(new { status = "PASS", kind = "CLIENT_GODOT_PROTOCOL_FIXTURE_ONLY", tests = passed.Count, passed,
    productionHostRun = false, godotRun = false, visualAcceptance = false }));

internal sealed class Fixture : IAsyncDisposable
{
    private readonly TcpListener _listener = new(IPAddress.Loopback, 0);
    private readonly CancellationTokenSource _deadline = new(TimeSpan.FromSeconds(15));
    private TcpClient _remote = null!;
    internal readonly MobileBootstrapClient Client;
    internal readonly List<Packet> Received = [];
    internal long Now;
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

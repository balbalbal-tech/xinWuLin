using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.Shared;
using Jianxia2.Shared.SourceVisuals;
using Jianxia2.Shared.SourceWorld;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.Client.Networking.MobileBootstrap;
using Packet = Jianxia2.MobileWorldProtocol.Packet;

// This is a controlled protocol-peer test, NOT the real GS/server population
// acceptance and NOT a Godot, visual or performance result.
if (args.Length is < 1 or > 3) throw new ArgumentException("SourceWorldClient <source-root-with-config> [server-public-contract-json] [private-real-auth-result-json]");
string root = Path.GetFullPath(args[0]); int checks = 0;
void Check(bool value, string label) { if (!value) throw new Exception("FAIL " + label); checks++; }
void Reject(Action action, string label) { try { action(); } catch (Exception error) when (error is InvalidDataException or JsonException or ArgumentException or InvalidOperationException) { checks++; return; } throw new Exception("accepted invalid " + label); }
string Hash(string value) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value))).ToLowerInvariant();
var visual = SourceVisualCatalog.Load(File.ReadAllBytes(Path.Combine(root, "config/source-monster-visual-adapter-v1.json")), File.ReadAllBytes(Path.Combine(root, "config/source-monster-visual-evidence-v1.json")));
// Deliberately synthetic protocol-peer public pins; source HP/native root
// correctness belongs to SourceWorldPlan/SourceNpcRuntime and server TCP tests.
var identity = new SourceWorldIdentity(1, SourceWorldWire.Profile, Hash("inventory-test"), Hash("plan-test"), visual.ConfigurationSha256, Hash("placement-test"), Hash("display-test"));
var templates = visual.Bindings.Select((binding, i) => new SourceNpcWireTemplate(i, Hash("source-" + i), Hash("bound-" + i), binding.Source.Identity.SourceTemplateLookupHash,
    binding.Client.DescriptorId, binding.Client.PrototypeId, binding.Client.ModelId, binding.Client.ClientName, i + 2, 50 + i * 31)).ToArray();
var configuration = new SourceNpcClientConfiguration(new(identity, templates), visual);
var hero = ObjGuid.Create(42, 11); var map = InstGuid.Create(1, 8, 1); string world = Guid.NewGuid().ToString("N");
SourceNpcWireInstance[] Rows(int count) => Enumerable.Range(0, count).Select(i => new SourceNpcWireInstance((uint)(100000 + i), i % templates.Length, i + 1, Hash("attempt-" + i), 1000 + i, 2000 + i, 20 + i / 10f, 0, 40 + i / 10f, 0)).ToArray();
Packet[] Controls(SourceNpcWireInstance[] rows, long selection = 1, InstGuid? instance = null, SourceNpcWireTemplate[]? values = null)
{
    var m = instance ?? map; var ts = values ?? templates; string digest = SourceWorldWire.Digest(identity, world, selection, m.Raw, ts, rows); int n = (rows.Length + 15) / 16;
    var packets = new List<Packet> { new(SourceWorldWire.RosterBegin, WireJson.Encode(new SourceNpcRosterBegin(1, identity, world, selection, m.Raw, rows.Length, n, digest, ts))) };
    for (int i = 0; i < n; i++) packets.Add(new(SourceWorldWire.RosterChunk, WireJson.Encode(new SourceNpcRosterChunk(1, world, selection, m.Raw, i, rows.Skip(i * 16).Take(16).ToArray()))));
    packets.Add(new(SourceWorldWire.RosterCommit, WireJson.Encode(new SourceNpcRosterCommit(1, world, selection, m.Raw, rows.Length, n, digest)))); return packets.ToArray();
}
SourceNpcRoster Roster(Func<bool>? current = null, Func<string, long, bool>? epoch = null, InstGuid? instance = null) => new(configuration, instance ?? map, current ?? (() => true), epoch ?? ((_, _) => true));
Packet Create(SourceNpcWireInstance row, Action<CreatureCreateBody>? mutate = null)
{
    var t = templates[row.TemplateOrdinal];
    var body = new CreatureCreateBody { Locatable = new() { InstanceGuidConsumedDiscarded = map, Position = new(row.X, row.Y, row.Z), Direction = new(0, 0, 1), ModelId = t.ModelId, LifeTimeMilliseconds = -1 },
        Unit = new() { CharPrototypeId = t.PrototypeId }, Creature = new() { SpawnId = row.RuntimeUid, NameOverride = t.DisplayName } };
    body.Values32[4] = t.Level; body.Values32[18] = -1; body.Values64[3] = body.Values64[4] = t.InitialHp; mutate?.Invoke(body);
    return MobileWorldCodec.EncodeCreateObject(new(ObjGuid.Create(row.RuntimeUid, 10), body), hero);
}
var actual = Rows(35); var controls = Controls(actual); var roster = Roster();
foreach (var packet in controls[..^1]) { Check(!roster.Receive(packet), "no partial commit"); Check(roster.Count == 0 && roster.Find(ObjGuid.Create(actual[0].RuntimeUid, 10)) is null, "partial roster never authorizes UID"); }
Check(roster.Receive(controls[^1]) && roster.Count == 35, "atomic actual count not plan count");
var scope = new New_OrdinaryRenderScope(hero, map, roster.Count, OrdinaryAdmissionPolicy.SourceNpcDisplayV1, sourceRoster: roster);
foreach (var row in actual)
{
    scope.Receive(Create(row)); var entry = scope.Registry.FindController(ObjGuid.Create(row.RuntimeUid, 10))!; var projection = scope.Project(entry);
    Check(projection.Asset == OrdinaryAssetContract.SourceNpc && ReferenceEquals(projection.SourceNpc, roster.Find(entry.Guid)), "one generic source presentation identity");
    Check(projection.Health64 == templates[row.TemplateOrdinal].InitialHp && projection.Level == templates[row.TemplateOrdinal].Level && projection.SourceNpc!.Instance.NativeX == row.NativeX, "wire HP level and native identity retained");
}
Check(scope.Entries.Count() == actual.Length, "all actual roots admitted");
Check(scope.Entries.Select(x => scope.Project(x).SourceNpc!.PresentationDescriptor.DescriptorId).Distinct().Count() == 5, "five bridges not five enums");
Reject(() => scope.Receive(Create(actual[0])), "duplicate82");
var other = actual[0] with { RuntimeUid = 999999 }; Reject(() => scope.Receive(Create(other)), "uncommitted_uid");
var cases = new (string, Action<CreatureCreateBody>)[] {
    ("hp", b => b.Values64[3]++), ("max_hp", b => b.Values64[4]++), ("level", b => b.Values32[4]++),
    ("prototype", b => b.Unit.CharPrototypeId++), ("model", b => b.Locatable.ModelId++), ("name", b => b.Creature.NameOverride += "x"),
    ("spawn_uid", b => b.Creature.SpawnId++), ("position", b => b.Locatable.Position = new(99, 0, 99)),
    ("native0_not_x", b => b.Locatable.Direction = new(1, 0, 0)), ("moving", b => b.Unit.Move.IsMoving = true),
    ("turning", b => b.Unit.Move.IsTurning = true), ("dead", b => b.Unit.IsDead = true), ("combat", b => b.Unit.IsInCombat = true),
    ("life", b => b.Locatable.LifeTimeMilliseconds = 0), ("master", b => b.Locatable.MasterGuid = hero),
    ("weapon", b => b.Values32[23] = 1001), ("speed", b => b.Values32[9] = BitConverter.SingleToInt32Bits(1)),
    ("nan_speed", b => b.Values32[9] = BitConverter.SingleToInt32Bits(float.NaN)), ("infinite_run", b => b.Values32[10] = BitConverter.SingleToInt32Bits(float.PositiveInfinity)),
    ("nan_double", b => b.Values64[15] = BitConverter.DoubleToInt64Bits(double.NaN)),
    ("mp", b => b.Values64[6] = 2), ("team", b => b.Values32[18] = 1)
};
foreach (var row in actual.Take(5)) foreach (var (label, mutate) in cases)
    Reject(() => New_OrdinaryRenderProjection.Project(MobileWorldCodec.DecodeCreateObject(Create(row, mutate), hero), hero, map, OrdinaryAdmissionPolicy.SourceNpcDisplayV1, sourceNpc: roster.Find(ObjGuid.Create(row.RuntimeUid, 10))), label);
var first = scope.Entries.First(); var oldSource = scope.Project(first).SourceNpc!;
scope.Receive(MobileWorldCodec.EncodeRemoveObject(first.Guid));
Check(!scope.Current(first) && !oldSource.Current, "remove revokes actor identity"); Reject(() => scope.Receive(Create(actual[0])), "removed UID cannot respawn");
scope.Retire(); Check(!roster.Active && !scope.Registry.Active && !oldSource.Current, "retire invalidates roster and pending actors");

void BadSequence(IEnumerable<Packet> packets, string label)
{ var r = Roster(); Reject(() => { foreach (var p in packets) r.Receive(p); }, label); Check(!r.Active && !r.IsCommitted && r.Count == 0, "failed assembler publishes nothing:" + label); }
BadSequence(new[] { controls[1] }, "chunk_before_begin"); BadSequence(new[] { controls[^1] }, "commit_before_begin");
BadSequence(new[] { controls[0], controls[0] }, "duplicate_begin"); BadSequence(new[] { controls[0], controls[2] }, "out_of_order");
BadSequence(new[] { controls[0], controls[1], controls[1] }, "duplicate_chunk"); BadSequence(new[] { controls[0], controls[^1] }, "early_commit");
BadSequence(controls.Concat(new[] { controls[^1] }), "duplicate_commit");
var badBegin = SourceNpcRoster.Decode<SourceNpcRosterBegin>(controls[0].Payload);
foreach (var bad in new[] { badBegin with { Version = 2 }, badBegin with { Identity = identity with { PlanSha256 = Hash("other") } }, badBegin with { InstanceRaw = InstGuid.Create(1, 25, 1).Raw }, badBegin with { InstanceCount = 1801 }, badBegin with { ChunkCount = 1 }, badBegin with { RosterSha256 = "x" } })
    BadSequence(new[] { new Packet(SourceWorldWire.RosterBegin, WireJson.Encode(bad)) }, "bad_begin");
var wrongTemplates = (SourceNpcWireTemplate[])templates.Clone(); wrongTemplates[0] = wrongTemplates[0] with { InitialHp = 900 };
BadSequence(Controls(actual, values: wrongTemplates), "untrusted_template_HP");
var badRows = (SourceNpcWireInstance[])actual.Clone(); badRows[1] = badRows[1] with { RuntimeUid = badRows[0].RuntimeUid }; BadSequence(Controls(badRows), "duplicate_uid");
badRows = (SourceNpcWireInstance[])actual.Clone(); badRows[1] = badRows[1] with { AttemptIdentitySha256 = badRows[0].AttemptIdentitySha256 }; BadSequence(Controls(badRows), "duplicate_attempt");
foreach (var bad in new[] { actual[0] with { Generation = 0 }, actual[0] with { NativeX = -1 }, actual[0] with { Y = 1 }, actual[0] with { NativeDirection64 = 16 }, actual[0] with { TemplateOrdinal = 99 } })
{ badRows = (SourceNpcWireInstance[])actual.Clone(); badRows[0] = bad; BadSequence(Controls(badRows), "bad_instance"); }
var badCommit = SourceNpcRoster.Decode<SourceNpcRosterCommit>(controls[^1].Payload) with { RosterSha256 = Hash("wrong") };
BadSequence(controls[..^1].Concat(new[] { new Packet(SourceWorldWire.RosterCommit, WireJson.Encode(badCommit)) }), "digest_commit");
BadSequence(new[] { new Packet(SourceWorldWire.RosterBegin, new byte[32769]) }, "frame_budget");
string originalJson = Encoding.UTF8.GetString(controls[0].Payload);
BadSequence(new[] { new Packet(SourceWorldWire.RosterBegin, Encoding.UTF8.GetBytes("{\"version\":1," + originalJson[1..])) }, "duplicate_json");
BadSequence(new[] { new Packet(SourceWorldWire.RosterBegin, Encoding.UTF8.GetBytes(originalJson.Replace("\"version\":1,", ""))) }, "missing_version");
BadSequence(new[] { new Packet(SourceWorldWire.RosterBegin, Encoding.UTF8.GetBytes(originalJson[..^1] + ",\"unknown\":0}")) }, "unknown_member");
var replay = Roster(epoch: (_, _) => false); Reject(() => replay.Receive(controls[0]), "stale_selection"); Check(!replay.Active, "stale fails closed");
bool live = true; var retired = Roster(() => live); retired.Receive(controls[0]); live = false; Reject(() => retired.Receive(controls[1]), "retired generation");
var empty = Roster(instance: InstGuid.Create(1, 25, 1)); foreach (var p in Controls([], instance: InstGuid.Create(1, 25, 1))) empty.Receive(p);
Check(empty.IsCommitted && empty.Count == 0, "empty25 still requires commit");
var max = Roster(); foreach (var p in Controls(Rows(1800))) max.Receive(p); Check(max.Count == 1800, "budget boundary1800 not255");
Reject(() => new MobileBootstrapClient(sourceWorldConfiguration: configuration, enableCombatBasicAttack: true), "combat profile cannot mix");
using (var sourceClient = new MobileBootstrapClient(sourceWorldConfiguration: configuration))
{ Check(sourceClient.EnableTwoPlayerCrossMap && sourceClient.EnableRepeatedPath && !sourceClient.EnableEquipmentPreview && !sourceClient.CanUseCombatBasicAttack && !sourceClient.EnableRegisteredSkillTargets, "source display capability not attacks"); }

// Actual GameConnection/Pump + facade dispatch against a bounded controlled
// TCP peer. Not a substitute for a real host process and actual-root receipts.
using (var harness = Harness.Create(configuration))
{
    var client = harness.Client; string id = client.SendControl(Op.AuthLogin, new AuthRequest { Username = "fixture", Password = "test-only" });
    var request = harness.Read(Op.AuthLogin); Check(WireJson.Decode<AuthRequest>(request.Payload).SourceWorld == identity, "actual outbound auth identity");
    harness.SendJson(Op.AuthResult, new AuthResult { RequestId = id, Success = true, RuntimeMode = SourceWorldWire.Profile, SourceWorldAccepted = identity });
    harness.Until(() => client.Phase == MobileBootstrapPhase.Authenticated); Check(client.SourceWorldAccepted, "actual auth commits source identity");
    string select = client.SendControl(Op.CharacterSelect, new CharacterSelectRequest { CharacterId = hero.Uid }); harness.Read(Op.CharacterSelect);
    harness.SendJson(Op.Result, new ActionResult { RequestId = select, RequestOpcode = Op.CharacterSelect, Success = true });
    harness.Send(MobileWorldCodec.EncodeLoadMap(new(hero, map, new(20, 0, 40, 0)))); harness.Until(() => client.Phase == MobileBootstrapPhase.Loading);
    Check(client.SourceWorldRoster is not null && client.OrdinaryScope is null, "44 cannot activate expected plan roster");
    Check(client.CompleteMapLoad(client.ScopeEpoch), "normal45 load completion"); harness.Read(45);
    harness.Send(MobileWorldCodec.EncodeEnterMap(new(hero, map, new(20, 0, 40), new(0, 0, 1))));
    var body = new HeroCreateBody { Locatable = new() { InstanceGuidConsumedDiscarded = map, Position = new(20, 0, 40), Direction = new(0, 0, 1) }, Unit = new() { CharPrototypeId = 900 }, Player = new() { Name = "fixture", CreateConfigId = 1011 } };
    body.Values32[4] = 1; body.Values64[3] = body.Values64[4] = 50;
    harness.Send(MobileWorldCodec.EncodeCreateObject(new(hero, body), hero)); harness.Until(() => client.Objects.ContainsKey(hero));
    foreach (var packet in controls[..^1]) harness.Send(packet);
    harness.Until(() => client.ObservedOpcodes.Count(x => x == SourceWorldWire.RosterChunk) == 3);
    Check(client.OrdinaryScope is null && !client.SourceWorldRoster!.IsCommitted, "real facade has no partial scope");
    harness.Send(controls[^1]); harness.Until(() => client.OrdinaryScope is not null);
    foreach (var row in actual.Take(5)) harness.Send(Create(row)); harness.Until(() => client.OrdinaryScope!.Registry.Count == 5);
    Check(client.OrdinaryScope!.Entries.All(e => !client.IsConfiguredBasicTarget(e.Guid) && !client.CanCastCombatBasicAttack(e)), "real source objects never basic targets");
    var heldScope = client.OrdinaryScope; var held = heldScope.Entries.First();
    harness.Send(MobileWorldCodec.EncodeLeaveMap(new(hero, map))); harness.Until(() => client.Phase == MobileBootstrapPhase.AwaitingLoad);
    Check(!heldScope.Registry.Active && !heldScope.Current(held) && client.OrdinaryScope is null && client.SourceWorldRoster is null, "43 retires pending and shown source identity before44");
    client.Disconnect(); Check(!client.SourceWorldAccepted, "disconnect clears source authentication");
}
using (var harness = Harness.Create(configuration))
{
    var client = harness.Client; string id = client.SendControl(Op.AuthLogin, new AuthRequest { Username = "fixture", Password = "test-only" }); harness.Read(Op.AuthLogin);
    harness.SendJson(Op.AuthResult, new AuthResult { RequestId = id, Success = true, RuntimeMode = SourceWorldWire.Profile, SourceWorldAccepted = identity with { PlanSha256 = Hash("wrong") } });
    harness.Until(() => client.Phase == MobileBootstrapPhase.Failed);
    Check(!client.SourceWorldAccepted && client.ControlReplies.Count == 0 && client.Failure == "source_world_not_accepted", "auth mismatch no publication");
}
foreach (string mutation in new[] { "unknown", "duplicate", "numeric-string" })
{
    using var h = Harness.Create(configuration); string id = h.Client.SendControl(Op.AuthLogin, new AuthRequest { Username = "fixture", Password = "test-only" }); h.Read(Op.AuthLogin);
    string valid = Encoding.UTF8.GetString(WireJson.Encode(new AuthResult { RequestId = id, Success = true, RuntimeMode = SourceWorldWire.Profile, SourceWorldAccepted = identity }));
    string raw = mutation switch {
        "unknown" => valid.Replace("\"sourceWorldAccepted\":{", "\"sourceWorldAccepted\":{\"unknown\":0,"),
        "duplicate" => valid.Replace("\"sourceWorldAccepted\":{", "\"sourceWorldAccepted\":{\"version\":1,"),
        _ => valid.Replace("\"sourceWorldAccepted\":{\"version\":1", "\"sourceWorldAccepted\":{\"version\":\"1\"") };
    Check(raw != valid, "auth negative fixture actually differs");
    h.Send(new(Op.AuthResult, Encoding.UTF8.GetBytes(raw))); h.Until(() => h.Client.Phase == MobileBootstrapPhase.Failed);
    Check(!h.Client.SourceWorldAccepted && h.Client.ControlReplies.Count == 0, "strict source AuthResult rejects " + mutation);
}
Harness EnterFixture()
{
    var h = Harness.Create(configuration); var client = h.Client;
    string id = client.SendControl(Op.AuthLogin, new AuthRequest { Username = "fixture", Password = "test-only" }); h.Read(Op.AuthLogin);
    h.SendJson(Op.AuthResult, new AuthResult { RequestId = id, Success = true, RuntimeMode = SourceWorldWire.Profile, SourceWorldAccepted = identity }); h.Until(() => client.Phase == MobileBootstrapPhase.Authenticated);
    string select = client.SendControl(Op.CharacterSelect, new CharacterSelectRequest { CharacterId = hero.Uid }); h.Read(Op.CharacterSelect);
    h.SendJson(Op.Result, new ActionResult { RequestId = select, RequestOpcode = Op.CharacterSelect, Success = true });
    h.Send(MobileWorldCodec.EncodeLoadMap(new(hero, map, new(20, 0, 40, 0)))); h.Until(() => client.Phase == MobileBootstrapPhase.Loading);
    client.CompleteMapLoad(client.ScopeEpoch); h.Read(45);
    h.Send(MobileWorldCodec.EncodeEnterMap(new(hero, map, new(20, 0, 40), new(0, 0, 1))));
    var b = new HeroCreateBody { Locatable = new() { InstanceGuidConsumedDiscarded = map, Position = new(20, 0, 40), Direction = new(0, 0, 1) }, Unit = new() { CharPrototypeId = 900 }, Player = new() { Name = "fixture", CreateConfigId = 1011 } };
    b.Values32[4] = 1; b.Values64[3] = b.Values64[4] = 50; h.Send(MobileWorldCodec.EncodeCreateObject(new(hero, b), hero)); h.Until(() => client.Objects.ContainsKey(hero)); return h;
}
string rawChunk = Encoding.UTF8.GetString(controls[1].Payload);
foreach (var value in new[] { "1e999", "\"NaN\"", "\"Infinity\"", "\"3\"" })
{
    using var h = EnterFixture(); var prior = h.Client.SourceWorldRoster!;
    h.Send(controls[0]);
    string bad = new System.Text.RegularExpressions.Regex("\"x\":[^,}]+").Replace(rawChunk, "\"x\":" + value, 1);
    h.Send(new(SourceWorldWire.RosterChunk, Encoding.UTF8.GetBytes(bad)));
    h.Until(() => h.Client.Phase == MobileBootstrapPhase.Failed);
    Check(!prior.Active && h.Client.OrdinaryScope is null && h.Client.SourceWorldRoster is null && !h.Client.SourceWorldAccepted, "Pump rejects malformed number and retires:" + value);
}
using (var h = EnterFixture())
{
    h.Send(controls[0]); h.Send(new(SourceWorldWire.RosterChunk, Encoding.UTF8.GetBytes(rawChunk.Replace("\"sequence\":0", "\"sequence\":\"0\""))));
    h.Until(() => h.Client.Phase == MobileBootstrapPhase.Failed); Check(h.Client.OrdinaryScope is null, "Pump numeric-string sequence fails closed");
}
using (var h = EnterFixture())
{
    var prior = h.Client.SourceWorldRoster!; h.Send(Create(actual[0])); h.Until(() => h.Client.Phase == MobileBootstrapPhase.Failed);
    Check(!prior.Active && h.Client.OrdinaryScope is null, "82 before actual commit rejected by real Pump");
}
foreach (ushort leaveOp in new[] { Op.CharacterLeave, Op.Logout })
{
    using var h = EnterFixture(); var prior = h.Client.SourceWorldRoster!;
    // Start assembling, then local retirement races a prefix already emitted by
    // the peer. These exact controls may be drained, never committed.
    h.Send(controls[0]); h.Until(() => h.Client.ObservedOpcodes.Contains(SourceWorldWire.RosterBegin));
    string id = h.Client.SendControl(leaveOp, new EmptyRequest()); h.Read(leaveOp);
    Check(!prior.Active && h.Client.SourceWorldRoster is null && h.Client.Phase == MobileBootstrapPhase.Leaving, "local leave immediately revokes source");
    foreach (var p in controls[1..]) h.Send(p);
    h.SendJson(Op.Result, new ActionResult { RequestId = id, RequestOpcode = leaveOp, Success = true });
    h.Until(() => h.Client.Phase == (leaveOp == Op.Logout ? MobileBootstrapPhase.Connected : MobileBootstrapPhase.Authenticated));
    Check(h.Client.Failure.Length == 0 && h.Client.OrdinaryScope is null && !prior.IsCommitted, "late roster prefix drains without authorization or disconnect");
}
var overBudget = Controls(Rows(1800)).Select(p => p.Opcode != SourceWorldWire.RosterChunk ? p : new Packet(p.Opcode, p.Payload.Concat(Enumerable.Repeat((byte)' ', 20000 - p.Payload.Length)).ToArray()));
BadSequence(overBudget, "total_roster_budget");
Check(MobileSourceWorldLaunchOptions.Parse([], true) is null, "source CLI default off");
Reject(() => MobileSourceWorldLaunchOptions.Parse([MobileSourceWorldLaunchOptions.ProfileFlag, SourceWorldWire.Profile], true), "missing contract CLI");
Reject(() => MobileSourceWorldLaunchOptions.Parse([MobileSourceWorldLaunchOptions.ProfileFlag, SourceWorldWire.Profile, MobileSourceWorldLaunchOptions.ProfileFlag, SourceWorldWire.Profile], true), "duplicate source CLI");
if (args.Length >= 2)
{
    string contractPath = Path.GetFullPath(args[1]);
    var actualContract = SourceNpcRoster.Decode<SourceWorldPublicContract>(File.ReadAllBytes(contractPath));
    var actualConfiguration = new SourceNpcClientConfiguration(actualContract, visual);
    Check(actualConfiguration.Templates.Count == 5 && actualConfiguration.Identity == actualContract.Identity, "real server public contract binds all five without granting runtime UID");
    string[] flags = [MobileSourceWorldLaunchOptions.ProfileFlag, SourceWorldWire.Profile, MobileSourceWorldLaunchOptions.ContractFlag, contractPath,
        MobileSourceWorldLaunchOptions.CatalogFlag, Path.Combine(root, "config/source-monster-visual-adapter-v1.json"), MobileSourceWorldLaunchOptions.EvidenceFlag, Path.Combine(root, "config/source-monster-visual-evidence-v1.json")];
    Check(MobileSourceWorldLaunchOptions.Parse(flags, true)?.Identity == actualContract.Identity, "actual server export accepted by exact client CLI");
    Reject(() => MobileSourceWorldLaunchOptions.Parse(flags.Append("--mobile-combat-basic-attack").ToArray(), true), "source profile CLI rejects combat mix");
    Reject(() => MobileSourceWorldLaunchOptions.Parse(flags, false), "source CLI requires mobile world");
}
if (args.Length == 3)
{
    // Internal isolated-fixture token remains only in this process and loopback
    // peer. Never print or copy this private raw payload into the deliverable.
    var actualContract = SourceNpcRoster.Decode<SourceWorldPublicContract>(File.ReadAllBytes(Path.GetFullPath(args[1])));
    var actualConfiguration = new SourceNpcClientConfiguration(actualContract, visual);
    byte[] privatePayload = File.ReadAllBytes(Path.GetFullPath(args[2]));
    var realReply = SourceNpcRoster.Decode<AuthResult>(privatePayload);
    using var h = Harness.Create(actualConfiguration);
    h.Client.SendControl(Op.AuthLogin, new AuthRequest { RequestId = realReply.RequestId, Username = realReply.Username, Password = "controlled-loopback-not-real-login" }); h.Read(Op.AuthLogin);
    h.Send(new(Op.AuthResult, privatePayload)); h.Until(() => h.Client.Phase == MobileBootstrapPhase.Authenticated);
    Check(h.Client.SourceWorldAccepted && h.Client.Failure.Length == 0, "actual server raw AuthResult accepted by strict facade Pump");
}
Console.WriteLine($"PASS {checks} source client protocol/projection assertions. Controlled TCP peer only; actual host and Godot GUI UNRUN.");

sealed class Harness : IDisposable
{
    public MobileBootstrapClient Client { get; }
    private readonly TcpListener listener = new(IPAddress.Loopback, 0); private TcpClient peer = null!;
    private Harness(SourceNpcClientConfiguration configuration) { Client = new(monotonicMilliseconds: () => 0, sourceWorldConfiguration: configuration); }
    public static Harness Create(SourceNpcClientConfiguration configuration)
    { var h = new Harness(configuration); h.listener.Start(); var accept = h.listener.AcceptTcpClientAsync(); if (!h.Client.ConnectAsync("127.0.0.1", ((IPEndPoint)h.listener.LocalEndpoint).Port).GetAwaiter().GetResult()) throw new IOException("connect"); h.peer = accept.GetAwaiter().GetResult(); return h; }
    public Jianxia2.Shared.Packet Read(ushort opcode)
    { using var stop = new CancellationTokenSource(3000); while (true) { var packet = FrameCodec.ReadAsync(peer.GetStream(), stop.Token).GetAwaiter().GetResult() ?? throw new IOException("closed"); if (packet.Opcode == opcode) return packet; } }
    public void Send(Packet packet) => peer.GetStream().Write(FrameCodec.Encode(packet.Opcode, packet.Payload));
    public void SendJson<T>(ushort opcode, T value) => FrameCodec.WriteJsonAsync(peer.GetStream(), opcode, value).GetAwaiter().GetResult();
    public void Until(Func<bool> done)
    { var deadline = DateTime.UtcNow.AddSeconds(5); while (!done() && DateTime.UtcNow < deadline) { Client.Pump(); if (Client.Phase == MobileBootstrapPhase.Failed && !done()) throw new Exception("facade:" + Client.Failure); Thread.Sleep(5); } if (!done()) throw new TimeoutException("facade:" + Client.Phase + ":" + Client.Failure); }
    public void Dispose() { Client.Dispose(); peer.Dispose(); listener.Stop(); }
}

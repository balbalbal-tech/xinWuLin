using System.Reflection;
using System.Net;
using System.Net.Sockets;
using Jianxia2.Shared;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.MobileAttributeProtocol;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.Client.SkillVisual;
using Jianxia2.Client.SkillVisual.Tumo;
using Wire = Jianxia2.Shared.Packet;
using Mobile = Jianxia2.MobileWorldProtocol.Packet;

int checks = 0;
void Check(bool ok, string label) { if (!ok) throw new Exception("FAIL " + label); checks++; Console.WriteLine("PASS " + label); }
void Reject(Action action, string code, string label)
{ bool caught = false; try { action(); } catch (Exception e) when (e is InvalidDataException or ArgumentException) { caught = e.Message == code; } Check(caught, label); }
string[] flags = ["--mobile-blade-root-combat", "true", "--mobile-repeated-v1", "--mobile-ordinary-creature-v1", "--mobile-equipment-crossmap-v1", "--mobile-multicorner-path", "true"];
Check(!MobileBladeRootCombatLaunchOptions.Parse([], true, true) && MobileBladeRootCombatLaunchOptions.Parse(flags, true, true), "explicit_isolated_profile_defaults_off");
Reject(() => MobileBladeRootCombatLaunchOptions.Parse([..flags, "--mobile-blade-action-demo", "true"], true, true), "mobile_blade_root_combat_isolated_profile_required", "demo_flag_cannot_join_combat");
Reject(() => new MobileBootstrapClient(enableBladeActionDemo: true, enableBladeRootCombat: true), "mobile_blade_modes_are_mutually_exclusive", "one_executor_mode_at_a_time");

await using var h = await Harness.Create();
Check(h.Client.CanUseBladeRootCombat && !h.Client.CanUseBladeActionDemo && h.Client.BladeActionDemoState is null, "negotiated_root_cap_does_not_grant_demo_API");
var auth = (AuthRequest)h.Call("PrepareTumoDemoAuthentication", Op.AuthLogin, new AuthRequest())!;
Check(auth.BladeRootCombat && !auth.BladeActionDemo && !auth.TumoDemo, "new_auth_sends_only_root_cap");
h.Field("_bladeRootCombatAccepted", true);
h.Ready();
Check(h.Client.IsBladeRootCombatTarget(h.Target) && h.Client.CanCastBladeRootCombat(h.Target, 1038), "known_target_true_blade_and_catalog3_ready");

var first = await h.Cast(1038); h.Accept(first);
var w = h.Witness(first, 2, 40, 144, 104);
Reject(() => h.Publish(w), "mobile_blade_root_impact_witness", "witness_cannot_precede_actual195");
h.CastStage(first);
Reject(() => h.Stop(first), "mobile_blade_root_stop_before_hurt", "normal197_requires_actual176_even_before_witness");
Reject(() => h.Publish(w with { CastInstance = w.CastInstance + 1 }), "mobile_blade_action_pending_definition", "other_instance_cannot_arm176");
Reject(() => h.Publish(w with { TargetCreationGeneration = 2 }), "mobile_blade_root_impact_witness", "other_generation_cannot_arm176");
Reject(() => h.Publish(w with { DefinitionId = h.Wubu.DefinitionId }), "mobile_blade_action_pending_definition", "other_definition_cannot_arm176");
h.Publish(w);
Reject(() => h.Stop(first), "mobile_blade_root_stop_before_hurt", "normal197_cannot_overtake_armed176");
Reject(() => h.Hurt(w with { Damage = 39 }, first), "mobile_blade_root_hurt_without_witness", "all_actual176_fields_must_match");
var hpBefore = h.Scope.Project(h.Target).Health64;
h.Hurt(w, first);
var firstHit = h.Client.BladeRootCombatEvents[^1];
Check(firstHit.Kind == MobileTumoDemoEventKind.Hurt && firstHit.Damage == 40 && firstHit.FinalHp == 104 && firstHit.DefinitionId == h.Tumo.DefinitionId && h.Client.CurrentBladeRootCombatEvent(firstHit), "actual176_emits_frozen_current_root_receipt");
Check(h.Scope.Project(h.Target).Health64 == hpBefore && !h.Target.Snapshot().Body.Unit.IsDead, "176_does_not_write_HP_or_death");
Reject(() => h.Hurt(w, first), "mobile_blade_root_hurt_without_witness", "same176_cannot_consume_twice");
Reject(() => h.Publish(w), "mobile_blade_root_impact_witness", "higher_state_cannot_rearm_consumed_root");
h.Stop(first); Check(h.Client.BladeRootCombatPending, "197_waits_for_fresh_state"); h.Ready();

var second = await h.Cast(11027); h.Accept(second); h.CastStage(second);
var same = h.Witness(second, 2, 40, 144, 104); h.Publish(same); h.Hurt(same, second); h.Stop(second); h.Ready();
Check(h.Client.BladeRootCombatEvents.Count(e => e.Kind == MobileTumoDemoEventKind.Hurt && e.Damage == 40) == 2, "equal_damage_two_roots_are_two_events");
var queue = new MobileCombatNumberQueue(); object queueOwner = new(), queueScope = new();
foreach (var e in h.Client.BladeRootCombatEvents.Where(e => e.Kind == MobileTumoDemoEventKind.Hurt))
    Check(queue.Observe(0, queueOwner, queueScope, e.Sequence, h.Target, e.AttackResult, e.Damage, () => h.Client.CurrentBladeRootCombatEvent(e)), "original_number_queue_accepts_each_real_event");
Check(queue.Entries.Count == 2 && queue.Entries.All(e => e.Style.Text == "40"), "original_queue_keeps_equal_values");

foreach (int result in new[] { 1, 2 })
{
    var cast = await h.Cast(1038); h.Accept(cast); h.CastStage(cast);
    var zero = h.Witness(cast, result, 0, 144, 144); h.Publish(zero); h.Hurt(zero, cast);
    var e = h.Client.BladeRootCombatEvents[^1];
    Check(e.AttackResult == result && e.Damage == 0 && MobileCombatNumberStyle.From176(result, 0)?.Text == (result == 1 ? "闪避" : "0"), "zero_or_miss_preserves_original_result_semantics");
    Reject(() => h.Hurt(zero, cast), "mobile_blade_root_hurt_without_witness", "zero_also_consumes_once"); h.Stop(cast); h.Ready();
}

var lethal = await h.Cast(11027); h.Accept(lethal); h.CastStage(lethal);
var death = h.Witness(lethal, 2, 144, 144, 0); h.Publish(death, known: false); h.Hurt(death, lethal);
var corpseReceipt = h.Client.BladeRootCombatEvents[^1];
h.Health(0); h.Die();
Check(h.Scope.Project(h.Target).Health64 == 0 && h.Target.Snapshot().Body.Unit.IsDead && h.Client.CurrentBladeRootCombatEvent(corpseReceipt), "synthetic176_then85_171_preserves_same_creation_receipt");
Check(!h.Client.IsBladeRootCombatTarget(h.Target), "dead_current_target_is_not_input_eligible");
h.Stop(lethal); Check(h.Target.Snapshot().Body.Unit.IsDead, "197_does_not_revive_or_replace_dead_target");
var retired = h.Target; h.Recreate(); queue.Advance(.01);
Check(!h.Client.CurrentBladeRootCombatEvent(corpseReceipt) && !ReferenceEquals(h.Target.CreationIdentity, retired.CreationIdentity) && queue.Entries.Count == 0, "83_new82_drops_old_events_and_numbers"); h.Ready();

var stale = await h.Cast(1038); h.Accept(stale); h.CastStage(stale);
var staleWitness = h.Witness(stale, 2, 40, 144, 104); h.Publish(staleWitness);
h.Recreate();
Reject(() => h.Hurt(staleWitness, stale), "mobile_blade_root_hurt_without_witness", "armed_old_witness_cannot_attach_to_new_creation");
h.Stop(stale, canceled: true); h.Ready();
var refreshed = await h.Cast(1038); h.Accept(refreshed); h.CastStage(refreshed);
var refreshWitness = h.Witness(refreshed, 2, 40, 144, 104); h.Publish(refreshWitness); h.World(h.CreateNpc());
Reject(() => h.Hurt(refreshWitness, refreshed), "mobile_blade_root_hurt_without_witness", "full82_refresh_invalidates_old_witness");
h.Stop(refreshed, canceled: true); h.Ready();

var leaving = await h.Cast(11027); h.Accept(leaving);
var prefix = h.Call("CaptureTumoLeavingPrefix"); h.Call("RetireScope"); h.Field("<Phase>k__BackingField", MobileBootstrapPhase.Leaving); h.Field("_tumoRetiredPrefix", prefix);
Check(h.Drain(h.StagePacket(195, leaving, 500)), "old_scope_can_drain_matching195");
var leaveWitness = h.Witness(leaving, 2, 40, 144, 104);
var leaveState = h.PendingState(leaveWitness);
Check(h.DrainState(leaveState) && h.Drain(h.HurtPacket(leaveWitness, leaving)) && h.Drain(MobileWorldCodec.EncodeSpellStop(h.StopValue(leaving))), "exact_retired_witness176197_prefix_drains_without_scene_rebind");
Check(h.Client.BladeRootCombatEvents.Count == 0 && h.Client.OrdinaryScope is null, "retired_prefix_never_replays_visual_or_registry");
h.Field("<ConnectionGeneration>k__BackingField", h.Client.ConnectionGeneration + 1);
Check(!h.DrainState(leaveState), "new_connection_cannot_consume_retired_prefix");

await using var old = await Harness.Create(root: false); old.Ready();
Reject(() => old.Publish(old.Witness(new(1038, 1, old.Npc, default, 0, default, new(0, 0, 1)), 2, 40, 144, 104)), "mobile_tumo_demo_state_domain", "old_demo_rejects_nonnull_witness");
Reject(() => old.World(MobileWorldCodec.EncodeUnitHurt(new(old.Npc, old.Hero, 2, 40, 104, 1038))), "mobile_profile_forbids_world_opcode", "old_demo_still_cannot_receive176");
var sequence = new TumoDemoReceiptSequence(); var proof = new TumoDemoVisualIdentity(new(), new(), new(), 1, 70, h.Tumo, true);
Check(!sequence.BindAccepted188(1, proof with { RootCombat = false }) && sequence.BindAccepted188(1, proof), "root_visual_definition_requires_explicit_mode_proof");
Check(sequence.Observe(1, proof, 1, 193, 1038, 1) == TumoDemoVisualAction.Chant && sequence.Observe(1, proof, 2, 194, 1038, 1, 666) == TumoDemoVisualAction.ChannelSound && sequence.Observe(1, proof, 3, 195, 1038, 1, 266) == TumoDemoVisualAction.CastWithoutReplay && sequence.Observe(1, proof, 4, 176, 1038, 1) == TumoDemoVisualAction.None && sequence.Observe(1, proof, 5, 197, 1038, 1) == TumoDemoVisualAction.Stop, "shared_sampler_sequence_does_not_invent_hitFX_or_damage");
Console.WriteLine($"FINALPASS {checks} bounded RootCombat consumer checks; synthetic inbound plus actual loopback187; no Host or GUI claim");

sealed class Harness : IAsyncDisposable
{
    public MobileBootstrapClient Client { get; }
    public ObjGuid Hero { get; } = ObjGuid.Create(42, 11);
    public ObjGuid Npc { get; } = ObjGuid.Create(28732, 10);
    private InstGuid Map { get; } = InstGuid.Create(1, 8, 1);
    public New_OrdinaryRenderScope Scope { get; private set; } = null!;
    public New_OrdinaryObject Target { get; private set; } = null!;
    public MobileBladeActionDefinition Tumo { get; }
    public MobileBladeActionDefinition Wubu { get; }
    private MobileTumoDemoState _state = new();
    private TcpListener _listener = null!; private TcpClient _peer = null!;
    private long _generation = 1;
    private Harness(bool root)
    {
        Client = new(requireGodotPresentation: true, monotonicMilliseconds: () => 0, enableRepeatedPath: true, enableNativeClock: true, enableOrdinaryCreature: true, enableEquipmentCrossMap: true, enableMultiCornerPath: true, enableBladeActionDemo: !root, enableBladeRootCombat: root);
        Tumo = new() { DefinitionId = root ? MobileBladeRootCombatContract.TumoDefinitionId : MobileBladeActionContract.TumoDefinitionId, ConfigurationDigest = new string('a', 64), SourceSkillId = 2359, DisplaySkillId = 1038, Level = 1, ManaCost = 1, ChantMilliseconds = 0, ChannelMilliseconds = 666, CastMilliseconds = 266, NormalStopMilliseconds = 1000 };
        Wubu = Tumo with { DefinitionId = root ? MobileBladeRootCombatContract.WubuDefinitionId : MobileBladeActionContract.WubuDefinitionId, ConfigurationDigest = new string('b', 64), SourceSkillId = 2360, DisplaySkillId = 11027, ChannelMilliseconds = 500, CastMilliseconds = 500 };
    }
    public static async Task<Harness> Create(bool root = true)
    {
        var h = new Harness(root); h._listener = new(IPAddress.Loopback, 0); h._listener.Start(); var incoming = h._listener.AcceptTcpClientAsync();
        if (!await h.Client.Connection.ConnectAsync("127.0.0.1", ((IPEndPoint)h._listener.LocalEndpoint).Port)) throw new IOException("loopback_connect");
        h._peer = await incoming;
        h.Scope = new(h.Hero, h.Map, 2, OrdinaryAdmissionPolicy.CanonicalCreatureV1, crossMapEntries: true, allowCombatNpc: true); h.Scope.Receive(h.CreateNpc()); h.Target = h.Scope.Registry.FindController(h.Npc)!;
        h.Field("<Phase>k__BackingField", MobileBootstrapPhase.InMap); h.Field("<EnteredMap>k__BackingField", new PlayerEnterMap(h.Hero, h.Map, default, new(0, 0, 1)));
        h.Field("<RepeatedPath>k__BackingField", new MobileRepeatedPathState(h.Hero, default, new(0, 0, 1))); h.Field("<OrdinaryScope>k__BackingField", h.Scope);
        h.Field("<Presentation>k__BackingField", new MobileBootstrapSnapshot(new MobileMapPresentation(h.Client.InstanceId, h.Client.ConnectionGeneration, h.Client.ScopeEpoch, h.Hero, h.Map, default) { PortalTravel = true }, true, new MobileHeroPresentation(h.Hero, h.Map, default, 1011, "fixture", 1, 100, 100, 0, false) { Mp = 20, MaxMp = 20 }, new Dictionary<ObjGuid, MobileNpcPresentation>()));
        var owner = typeof(MobileBootstrapClient).GetNestedType("SelectedWorldOwner", BindingFlags.NonPublic)!;
        h.Field("_worldOwner", Activator.CreateInstance(owner, h.Client.InstanceId, 0L, 0L, h.Hero)); h.Field("_combatHasSpeed", true); h.Field(root ? "_bladeRootCombatAccepted" : "_tumoDemoAccepted", true);
        uint id = MobileTumoWeaponCatalog.WireGuid(42);
        ItemInSlot Blade() => new() { Slot = 10, Item = new() { Guid = id, SerialNumber = id, TypeId = 1001, Count = 1, Creator = 42, Owner = 42 } };
        var body = new HeroCreateBody(); body.Hero.Inventory.BagCapacity = 64; body.Hero.Inventory.Equipment.Add(Blade()); body.Player.VisibleEquipment.Add(Blade());
        h.Field("<EquipmentState>k__BackingField", new MobileEquipmentState(h.Hero, body, tumoDemo: true));
        ((Dictionary<ObjGuid, CreateObjectMessage>)typeof(MobileBootstrapClient).GetField("_objects", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(h.Client)!).Add(h.Hero, new(h.Hero, body));
        h._state = new() { PolicyId = root ? MobileBladeRootCombatContract.PolicyId : MobileBladeActionContract.PolicyId, ActionCatalogVersion = root ? 3 : 2, Definitions = [h.Tumo, h.Wubu], Enabled = true, Saved = true, CharacterId = 42, Generation = 1, MovementSession = "root-fixture", MapId = 8, StateSequence = 0, PlayerRevision = 1, Revision = 0, ServerTimeMs = 100, NextCastSequence = 1, TargetUid = 28732, TargetKnown = true, TargetCreationGeneration = 1, Status = "ready", Available = true, Weapon = new() { Known = true, Approved = true, WireGuid = id, Serial = id, Type = 1001, SourceInstanceId = 1, SourceGeneration = 1, BagSlot = -1, InventoryRevision = 1 } };
        return h;
    }
    public void Field(string name, object? value) => typeof(MobileBootstrapClient).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(Client, value);
    public object? Call(string name, params object?[] args)
    { try { return typeof(MobileBootstrapClient).GetMethod(name, BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(Client, args); } catch (TargetInvocationException e) when (e.InnerException is not null) { System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(e.InnerException).Throw(); throw; } }
    public void World(Mobile p) => Call("HandleWorld", p);
    public Mobile CreateNpc()
    {
        var d = MobileOrdinaryDefinitions.ForMap(8, true, includeCombatNpc: true).Single(d => d.SpawnId == Npc.Uid);
        var body = new CreatureCreateBody { Locatable = new() { InstanceGuidConsumedDiscarded = Map, Position = new(d.X, d.Y, d.Z), Direction = new(-1, 0, 0), ModelId = d.ModelId, LifeTimeMilliseconds = -1 }, Unit = new() { CharPrototypeId = d.PrototypeId }, Creature = new() { SpawnId = Npc.Uid, NameOverride = d.Name } };
        body.Values32[4] = 1; body.Values64[3] = body.Values64[4] = 144; return MobileWorldCodec.EncodeCreateObject(new(Npc, body), Hero);
    }
    private void State(MobileTumoDemoState state) => Call("ReceiveTumoDemoState", new Wire(MobileTumoDemoOp.State, WireJson.Encode(state)));
    public void Ready() { _state = _state with { StateSequence = _state.StateSequence + 1, RootImpact = null, TargetKnown = true, TargetCreationGeneration = _generation, PendingCastSerial = 0, PendingCastInstance = 0, PendingDefinitionId = "", Status = "ready", Available = true }; State(_state); }
    public async Task<MobileSpellCastRequest> Cast(int display)
    {
        if (!Client.TryCastBladeRootCombat(Target, display)) throw new Exception("actual187_not_admitted");
        using var timeout = new CancellationTokenSource(3000); var p = await FrameCodec.ReadAsync(_peer.GetStream(), timeout.Token) ?? throw new IOException("closed");
        if (p.Opcode != 187) throw new InvalidDataException("not187"); return MobileWorldCodec.DecodeSpellCastRequest(new(p.Opcode, p.Payload));
    }
    private static ulong Instance(MobileSpellCastRequest cast) => 1000UL + cast.SpellSerial;
    public Mobile StagePacket(ushort opcode, MobileSpellCastRequest cast, uint duration) => MobileWorldCodec.EncodeSpellStage(opcode, new(Hero, default, cast.Direction, Instance(cast), checked((uint)cast.SpellId), 1, Npc, cast.TargetPosition, cast.SpellSerial, 0, duration, 0, 1));
    public void Accept(MobileSpellCastRequest cast) { World(MobileWorldCodec.EncodeSpellCastResponse(new(cast.SpellSerial, Instance(cast), 0))); World(StagePacket(193, cast, 0)); World(StagePacket(194, cast, cast.SpellId == 1038 ? 666u : 500u)); }
    public void CastStage(MobileSpellCastRequest cast) => World(StagePacket(195, cast, cast.SpellId == 1038 ? 266u : 500u));
    public MobileBladeRootImpactWitness Witness(MobileSpellCastRequest cast, int result, long damage, long before, long after) => new() { CastSerial = cast.SpellSerial, CastInstance = Instance(cast), DefinitionId = cast.SpellId == 1038 ? Tumo.DefinitionId : Wubu.DefinitionId, TargetUid = Npc.Uid, TargetCreationGeneration = _generation, Ordinal = 1, AttackResult = result, Damage = damage, HpBefore = before, HpAfter = after, MaximumHp = 144 };
    public MobileTumoDemoState PendingState(MobileBladeRootImpactWitness w, bool known = true) => _state with { StateSequence = _state.StateSequence + 1, RootImpact = w, TargetKnown = known, TargetCreationGeneration = known ? _generation : 0, PendingCastSerial = w.CastSerial, PendingCastInstance = w.CastInstance, PendingDefinitionId = w.DefinitionId, Status = "busy", Available = false };
    public void Publish(MobileBladeRootImpactWitness w, bool known = true) { var next = PendingState(w, known); State(next); _state = next; }
    public Mobile HurtPacket(MobileBladeRootImpactWitness w, MobileSpellCastRequest cast) => MobileWorldCodec.EncodeUnitHurt(new(Npc, Hero, w.AttackResult, w.Damage, w.HpAfter, checked((uint)cast.SpellId)));
    public void Hurt(MobileBladeRootImpactWitness w, MobileSpellCastRequest cast) => World(HurtPacket(w, cast));
    public MobileSpellStop StopValue(MobileSpellCastRequest cast, bool canceled = false) => new(Hero, default, cast.Direction, Instance(cast), checked((uint)cast.SpellId), 1, Npc, cast.TargetPosition, cast.SpellSerial, 0, canceled, 0);
    public void Stop(MobileSpellCastRequest cast, bool canceled = false) => World(MobileWorldCodec.EncodeSpellStop(StopValue(cast, canceled)));
    public void Health(ulong hp) => World(AttributeCodec.Encode(AttributeCodec.CreateMasked(85, Npc, ObjectPropertyType.Creature, new AttributeValue[] { new(3, hp), new(4, 144) })));
    public void Die() { var writer = new PacketWriter(); writer.Guid(Npc); writer.String16(""); World(new(171, writer.ToArray())); }
    public void Recreate() { World(MobileWorldCodec.EncodeRemoveObject(Npc)); World(CreateNpc()); Target = Scope.Registry.FindController(Npc)!; _generation++; }
    public bool Drain(Mobile p) => (bool)Call("TryDrainRetiredTumoPacket", new Wire(p.Opcode, p.Payload))!;
    public bool DrainState(MobileTumoDemoState state) => (bool)Call("TryDrainRetiredTumoPacket", new Wire(MobileTumoDemoOp.State, WireJson.Encode(state)))!;
    public ValueTask DisposeAsync() { Client.Dispose(); _peer.Dispose(); _listener.Stop(); return ValueTask.CompletedTask; }
}

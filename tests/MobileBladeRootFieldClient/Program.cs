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
string[] flags = ["--mobile-blade-root-field", "true", "--mobile-repeated-v1", "--mobile-ordinary-creature-v1", "--mobile-equipment-crossmap-v1", "--mobile-multicorner-path", "true"];
Check(!MobileBladeRootFieldLaunchOptions.Parse([], true, true) && MobileBladeRootFieldLaunchOptions.Parse(flags, true, true), "new_field_profile_is_explicit_default_off");
Reject(() => MobileBladeRootFieldLaunchOptions.Parse([..flags, "--mobile-blade-root-combat", "true"], true, true), "mobile_blade_root_field_isolated_profile_required", "single_target_profile_cannot_mix");
Reject(() => new MobileBootstrapClient(enableBladeRootCombat: true, enableBladeRootField: true), "mobile_blade_modes_are_mutually_exclusive", "only_one_executor_mode");
Check(MobileBladeRootFieldContract.TargetCatalog.Count == 29 && !MobileBladeRootFieldContract.IsTarget(45132), "bounded_source1183_catalog_excludes_learning_NPC");
await using var h = await Harness.Create();
Check(h.Client.CanUseBladeRootField && !h.Client.CanUseBladeRootCombat && !h.Client.CanUseBladeActionDemo, "field_cap_does_not_grant_old_public_API");
var auth = (AuthRequest)h.Call("PrepareTumoDemoAuthentication", Op.AuthLogin, new AuthRequest())!;
Check(auth.BladeRootField && !auth.BladeRootCombat && !auth.BladeActionDemo && !auth.TumoDemo, "auth_only_new_field_cap");
h.Field("_bladeRootFieldAccepted", true); h.Ready();
Check(h.Client.IsBladeRootFieldTarget(h.Target) && h.Client.IsBladeRootFieldTarget(h.Other) && h.Client.CanCastBladeRootField(h.Other, 1038), "two_actual_known_entries_are_selectable");
Reject(() => h.PublishState(h.StateValue with { StateSequence=2, Targets=[new(28733,1),new(28732,1)] }), "mobile_tumo_demo_state_domain", "directory_order_is_strict");
Reject(() => h.PublishState(h.StateValue with { StateSequence=2, Targets=[new(28732,1),new(28732,1)] }), "mobile_tumo_demo_state_domain", "duplicate_directory_UID_rejected");
Reject(() => h.PublishState(h.StateValue with { StateSequence=2, Targets=[new(45132,1)] }), "mobile_tumo_demo_state_domain", "non_enemy_directory_UID_rejected");
Reject(() => h.PublishState(h.StateValue with { StateSequence=2, Targets=[new(28734,1)] }), "mobile_blade_root_field_target_not_created", "configured_but_unknown_actor_not_admitted");
Reject(() => h.PublishState(h.StateValue with { StateSequence=2, TargetUid=28732,TargetKnown=true,TargetCreationGeneration=1 }), "mobile_tumo_demo_state_domain", "new_directory_cannot_borrow_old_scalar_authority");
Reject(() => h.PublishState(h.StateValue with { StateSequence=2, Targets=[new(28732,2),new(28733,1)] }), "mobile_blade_root_field_target_generation", "new_generation_requires_actual_new_creation");
var map8=h.Client.EnteredMap!;
h.Field("<EnteredMap>k__BackingField",new PlayerEnterMap(h.Hero,InstGuid.Create(1,25,1),default,new(0,0,1)));
h.Call("ValidateTumoDemoState",h.StateValue with {MapId=25,Targets=[],Status="wrong_map",Available=false});
Check(true,"map25_empty_directory_is_valid");
Reject(()=>h.Call("ValidateTumoDemoState",h.StateValue with {MapId=25,Status="wrong_map",Available=false}),"mobile_tumo_demo_state_domain","map25_cannot_authorize_field_rows");
h.Field("<EnteredMap>k__BackingField",map8);
var a = await h.Cast(1038); h.Accept(a); h.CastStage(a);
var aw = h.Witness(a,2,40,144,104);
Check(h.Client.IsBladeRootFieldTarget(h.Other) && !h.Client.CanCastBladeRootField(h.Other,11027), "changing_selection_does_not_change_pending_root");
Reject(() => h.Publish(aw with { TargetUid=28733 }), "mobile_blade_root_impact_witness", "same_serial_other_target_cannot_arm176");
h.Publish(aw); h.Hurt(aw,a); var oldReceipt=h.Client.BladeRootFieldEvents[^1]; h.Stop(a); h.Ready();
var b = await h.Cast(11027,h.Other); h.Accept(b); h.CastStage(b); var bw=h.Witness(b,2,40,144,104);
var oldA=h.Target; h.Recreate();
Check(!h.Client.IsBladeRootFieldTarget(h.Target) && h.Client.IsBladeRootFieldTarget(h.Other), "A_recreate_only_invalidates_A_directory_binding");
Reject(() => h.Publish(bw), "mobile_blade_root_field_target_generation", "old_directory_generation_cannot_bind_new_A");
h.PublishState(h.PendingState(bw) with { Targets=[new(28732,2),new(28733,1)] }); h.Hurt(bw,b);
Check(h.Client.BladeRootFieldEvents[^1].Target==h.Other && h.Client.CurrentBladeRootFieldEvent(h.Client.BladeRootFieldEvents[^1]), "A83_does_not_retire_B_frozen_root");
Check(!h.Client.CurrentBladeRootFieldEvent(oldReceipt) && !ReferenceEquals(oldA.CreationIdentity,h.Target.CreationIdentity), "old_A_receipt_cannot_attach_new_A");
h.Stop(b); h.Ready();
var c=await h.Cast(1038,h.Other); h.Accept(c); h.CastStage(c);
Reject(() => h.Publish(aw), "mobile_blade_root_impact_witness", "old_root_witness_cannot_arm_new_pending");
var zero=h.Witness(c,2,0,144,144); h.Publish(zero); h.Hurt(zero,c);
Check(h.Client.BladeRootFieldEvents[^1].Damage==0, "zero_actual176_consumes_selected_root");
Reject(() => h.Hurt(zero,c), "mobile_blade_root_hurt_without_witness", "duplicate176_cannot_replay"); h.Stop(c);h.Ready();
var lethal=await h.Cast(11027);h.Accept(lethal);h.CastStage(lethal);var death=h.Witness(lethal,2,144,144,0);
h.Publish(death,known:false);h.Hurt(death,lethal);h.Health(0);h.Die();
var deadReceipt=h.Client.BladeRootFieldEvents[^1];
Check(!h.Client.IsBladeRootFieldTarget(h.Target) && h.Client.CurrentBladeRootFieldEvent(deadReceipt), "own_lethal_directory_removal_preserves_same_creation176_tail");
h.Stop(lethal);h.Recreate();h.Ready();
Check(!h.Client.CurrentBladeRootFieldEvent(deadReceipt) && h.Client.IsBladeRootFieldTarget(h.Target), "next_creation_needs_fresh_directory_and_drops_old_tail");
var stale=await h.Cast(1038,h.Other);h.Accept(stale);h.CastStage(stale);var staleWitness=h.Witness(stale,2,40,144,104);h.Publish(staleWitness);h.Recreate(28733);
Reject(() => h.Hurt(staleWitness,stale), "mobile_blade_root_hurt_without_witness", "armed_B_witness_rejected_after_B83_new82");h.Stop(stale,canceled:true);h.Ready();
var leave=await h.Cast(11027,h.Other);h.Accept(leave);
var prefix=h.Call("CaptureTumoLeavingPrefix");h.Call("RetireScope");h.Field("<Phase>k__BackingField",MobileBootstrapPhase.Leaving);h.Field("_tumoRetiredPrefix",prefix);
Check(h.Drain(h.StagePacket(195,leave,500)), "retired_field_prefix_matches_held_B195");
var lw=h.Witness(leave,2,40,144,104);var ls=h.PendingState(lw);
Check(h.DrainState(ls)&&h.Drain(h.HurtPacket(lw,leave))&&h.Drain(MobileWorldCodec.EncodeSpellStop(h.StopValue(leave))), "retired_field_witness176197_drains_exact_B_without_rebind");
Check(h.Client.BladeRootFieldEvents.Count==0 && h.Client.OrdinaryScope is null, "retired_directory_and_events_clear");
h.Field("<ConnectionGeneration>k__BackingField",h.Client.ConnectionGeneration+1);Check(!h.DrainState(ls),"new_connection_rejects_retired_prefix");
await using var old=await Harness.Create(root:false);old.Ready();
Reject(()=>old.PublishState(old.StateValue with {StateSequence=2,Targets=[new(28732,1)]}),"mobile_tumo_demo_state_domain","old_single_target_mode_rejects_directory");
Check(!old.Client.CanUseBladeRootField && old.Client.BladeRootFieldState is null,"old_mode_does_not_gain_field_API");
Console.WriteLine($"FINALPASS {checks} bounded Field29 consumer checks; two synthetic targets and actual loopback187; no Host or GUI claim");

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
    private readonly Dictionary<uint, long> _generations = new() { [28732] = 1, [28733] = 1 };
    public New_OrdinaryObject Other => Scope.Registry.FindController(ObjGuid.Create(28733, 10))!;
    public MobileTumoDemoState StateValue => _state;
    private Harness(bool root)
    {
        Client = new(requireGodotPresentation: true, monotonicMilliseconds: () => 0, enableRepeatedPath: true, enableNativeClock: true, enableOrdinaryCreature: true, enableEquipmentCrossMap: true, enableMultiCornerPath: true, enableBladeRootCombat: !root, enableBladeRootField: root);
        Tumo = new() { DefinitionId = MobileBladeRootCombatContract.TumoDefinitionId, ConfigurationDigest = new string('a', 64), SourceSkillId = 2359, DisplaySkillId = 1038, Level = 1, ManaCost = 1, ChantMilliseconds = 0, ChannelMilliseconds = 666, CastMilliseconds = 266, NormalStopMilliseconds = 1000 };
        Wubu = Tumo with { DefinitionId = MobileBladeRootCombatContract.WubuDefinitionId, ConfigurationDigest = new string('b', 64), SourceSkillId = 2360, DisplaySkillId = 11027, ChannelMilliseconds = 500, CastMilliseconds = 500 };
    }
    public static async Task<Harness> Create(bool root = true)
    {
        var h = new Harness(root); h._listener = new(IPAddress.Loopback, 0); h._listener.Start(); var incoming = h._listener.AcceptTcpClientAsync();
        if (!await h.Client.Connection.ConnectAsync("127.0.0.1", ((IPEndPoint)h._listener.LocalEndpoint).Port)) throw new IOException("loopback_connect");
        h._peer = await incoming;
        h.Scope = new(h.Hero, h.Map, root ? 30 : 2, OrdinaryAdmissionPolicy.CanonicalCreatureV1, crossMapEntries: true, allowCombatNpc: true, allowCombatDensity: root, allowCombatField: root); h.Scope.Receive(h.CreateNpc()); if (root) h.Scope.Receive(h.CreateNpc(28733)); h.Target = h.Scope.Registry.FindController(h.Npc)!;
        h.Field("<Phase>k__BackingField", MobileBootstrapPhase.InMap); h.Field("<EnteredMap>k__BackingField", new PlayerEnterMap(h.Hero, h.Map, default, new(0, 0, 1)));
        h.Field("<RepeatedPath>k__BackingField", new MobileRepeatedPathState(h.Hero, default, new(0, 0, 1))); h.Field("<OrdinaryScope>k__BackingField", h.Scope);
        h.Field("<Presentation>k__BackingField", new MobileBootstrapSnapshot(new MobileMapPresentation(h.Client.InstanceId, h.Client.ConnectionGeneration, h.Client.ScopeEpoch, h.Hero, h.Map, default) { PortalTravel = true }, true, new MobileHeroPresentation(h.Hero, h.Map, default, 1011, "fixture", 1, 100, 100, 0, false) { Mp = 20, MaxMp = 20 }, new Dictionary<ObjGuid, MobileNpcPresentation>()));
        var owner = typeof(MobileBootstrapClient).GetNestedType("SelectedWorldOwner", BindingFlags.NonPublic)!;
        h.Field("_worldOwner", Activator.CreateInstance(owner, h.Client.InstanceId, 0L, 0L, h.Hero)); h.Field("_combatHasSpeed", true); h.Field(root ? "_bladeRootFieldAccepted" : "_bladeRootCombatAccepted", true);
        uint id = MobileTumoWeaponCatalog.WireGuid(42);
        ItemInSlot Blade() => new() { Slot = 10, Item = new() { Guid = id, SerialNumber = id, TypeId = 1001, Count = 1, Creator = 42, Owner = 42 } };
        var body = new HeroCreateBody(); body.Hero.Inventory.BagCapacity = 64; body.Hero.Inventory.Equipment.Add(Blade()); body.Player.VisibleEquipment.Add(Blade());
        h.Field("<EquipmentState>k__BackingField", new MobileEquipmentState(h.Hero, body, tumoDemo: true));
        ((Dictionary<ObjGuid, CreateObjectMessage>)typeof(MobileBootstrapClient).GetField("_objects", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(h.Client)!).Add(h.Hero, new(h.Hero, body));
        h._state = new() { PolicyId = root ? MobileBladeRootFieldContract.PolicyId : MobileBladeRootCombatContract.PolicyId, ActionCatalogVersion = 3, Definitions = [h.Tumo, h.Wubu], Enabled = true, Saved = true, CharacterId = 42, Generation = 1, MovementSession = "root-fixture", MapId = 8, StateSequence = 0, PlayerRevision = 1, Revision = 0, ServerTimeMs = 100, NextCastSequence = 1, TargetUid = root ? 0u : 28732u, TargetKnown = !root, TargetCreationGeneration = root ? 0 : 1, Targets = root ? [new(28732, 1), new(28733, 1)] : null, Status = "ready", Available = true, Weapon = new() { Known = true, Approved = true, WireGuid = id, Serial = id, Type = 1001, SourceInstanceId = 1, SourceGeneration = 1, BagSlot = -1, InventoryRevision = 1 } };
        return h;
    }
    public void Field(string name, object? value) => typeof(MobileBootstrapClient).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(Client, value);
    public object? Call(string name, params object?[] args)
    { try { return typeof(MobileBootstrapClient).GetMethod(name, BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(Client, args); } catch (TargetInvocationException e) when (e.InnerException is not null) { System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(e.InnerException).Throw(); throw; } }
    public void World(Mobile p) => Call("HandleWorld", p);
    public Mobile CreateNpc(uint uid = 28732)
    {
        var d = MobileBladeRootFieldContract.TargetCatalog.Single(d => d.SpawnId == uid);
        var body = new CreatureCreateBody { Locatable = new() { InstanceGuidConsumedDiscarded = Map, Position = new(d.X, d.Y, d.Z), Direction = d.HeadingDegrees switch { 0 => new(0,0,1), 90 => new(1,0,0), 180 => new(0,0,-1), 270 => new(-1,0,0), _ => throw new InvalidDataException("fixture_heading") }, ModelId = d.ModelId, LifeTimeMilliseconds = -1 }, Unit = new() { CharPrototypeId = d.PrototypeId }, Creature = new() { SpawnId = uid, NameOverride = d.Name } };
        body.Values32[4] = 1; body.Values64[3] = body.Values64[4] = 144; return MobileWorldCodec.EncodeCreateObject(new(ObjGuid.Create(uid, 10), body), Hero);
    }
    private void State(MobileTumoDemoState state) => Call("ReceiveTumoDemoState", new Wire(MobileTumoDemoOp.State, WireJson.Encode(state)));
    public void PublishState(MobileTumoDemoState value) { State(value); _state = value; }
    public void Ready() { PublishState(_state with { StateSequence = _state.StateSequence + 1, RootImpact = null,
        Targets = Client.EnableBladeRootField ? _generations.Select(p => new MobileBladeRootFieldTarget(p.Key,p.Value)).OrderBy(r => r.Uid).ToArray() : null,
        PendingCastSerial = 0, PendingCastInstance = 0, PendingDefinitionId = "", Status = "ready", Available = true }); }
    public async Task<MobileSpellCastRequest> Cast(int display, New_OrdinaryObject? target = null)
    {
        if (!Client.TryCastBladeRootField(target ?? Target, display)) throw new Exception("actual187_not_admitted");
        using var timeout = new CancellationTokenSource(3000); var p = await FrameCodec.ReadAsync(_peer.GetStream(), timeout.Token) ?? throw new IOException("closed");
        if (p.Opcode != 187) throw new InvalidDataException("not187"); return MobileWorldCodec.DecodeSpellCastRequest(new(p.Opcode, p.Payload));
    }
    private static ulong Instance(MobileSpellCastRequest cast) => 1000UL + cast.SpellSerial;
    public Mobile StagePacket(ushort opcode, MobileSpellCastRequest cast, uint duration) => MobileWorldCodec.EncodeSpellStage(opcode, new(Hero, default, cast.Direction, Instance(cast), checked((uint)cast.SpellId), 1, cast.Target, cast.TargetPosition, cast.SpellSerial, 0, duration, 0, 1));
    public void Accept(MobileSpellCastRequest cast) { World(MobileWorldCodec.EncodeSpellCastResponse(new(cast.SpellSerial, Instance(cast), 0))); World(StagePacket(193, cast, 0)); World(StagePacket(194, cast, cast.SpellId == 1038 ? 666u : 500u)); }
    public void CastStage(MobileSpellCastRequest cast) => World(StagePacket(195, cast, cast.SpellId == 1038 ? 266u : 500u));
    public MobileBladeRootImpactWitness Witness(MobileSpellCastRequest cast, int result, long damage, long before, long after) => new() { CastSerial = cast.SpellSerial, CastInstance = Instance(cast), DefinitionId = cast.SpellId == 1038 ? Tumo.DefinitionId : Wubu.DefinitionId, TargetUid = cast.Target.Uid, TargetCreationGeneration = _generations[cast.Target.Uid], Ordinal = 1, AttackResult = result, Damage = damage, HpBefore = before, HpAfter = after, MaximumHp = 144 };
    public MobileTumoDemoState PendingState(MobileBladeRootImpactWitness w, bool known = true) => _state with { StateSequence = _state.StateSequence + 1, RootImpact = w, Targets = known ? _state.Targets : _state.Targets!.Where(r => r.Uid != w.TargetUid).ToArray(), PendingCastSerial = w.CastSerial, PendingCastInstance = w.CastInstance, PendingDefinitionId = w.DefinitionId, Status = "busy", Available = false };
    public void Publish(MobileBladeRootImpactWitness w, bool known = true) { var next = PendingState(w, known); State(next); _state = next; }
    public Mobile HurtPacket(MobileBladeRootImpactWitness w, MobileSpellCastRequest cast) => MobileWorldCodec.EncodeUnitHurt(new(cast.Target, Hero, w.AttackResult, w.Damage, w.HpAfter, checked((uint)cast.SpellId)));
    public void Hurt(MobileBladeRootImpactWitness w, MobileSpellCastRequest cast) => World(HurtPacket(w, cast));
    public MobileSpellStop StopValue(MobileSpellCastRequest cast, bool canceled = false) => new(Hero, default, cast.Direction, Instance(cast), checked((uint)cast.SpellId), 1, cast.Target, cast.TargetPosition, cast.SpellSerial, 0, canceled, 0);
    public void Stop(MobileSpellCastRequest cast, bool canceled = false) => World(MobileWorldCodec.EncodeSpellStop(StopValue(cast, canceled)));
    public void Health(ulong hp) => World(AttributeCodec.Encode(AttributeCodec.CreateMasked(85, Npc, ObjectPropertyType.Creature, new AttributeValue[] { new(3, hp), new(4, 144) })));
    public void Die() { var writer = new PacketWriter(); writer.Guid(Npc); writer.String16(""); World(new(171, writer.ToArray())); }
    public void Recreate(uint uid = 28732) { World(MobileWorldCodec.EncodeRemoveObject(ObjGuid.Create(uid, 10))); World(CreateNpc(uid)); Target = Scope.Registry.FindController(Npc)!; _generations[uid]++; }
    public bool Drain(Mobile p) => (bool)Call("TryDrainRetiredTumoPacket", new Wire(p.Opcode, p.Payload))!;
    public bool DrainState(MobileTumoDemoState state) => (bool)Call("TryDrainRetiredTumoPacket", new Wire(MobileTumoDemoOp.State, WireJson.Encode(state)))!;
    public ValueTask DisposeAsync() { Client.Dispose(); _peer.Dispose(); _listener.Stop(); return ValueTask.CompletedTask; }
}

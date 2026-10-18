using System.Reflection;
using System.Net;
using System.Net.Sockets;
using Jianxia2.Shared;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.MobileAttributeProtocol;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.Client.SkillVisual;
using Jianxia2.Client.World;
using Wire = Jianxia2.Shared.Packet;
using Mobile = Jianxia2.MobileWorldProtocol.Packet;

int checks = 0;
void Check(bool ok, string label) { if (!ok) throw new Exception("FAIL " + label); checks++; Console.WriteLine("PASS " + label); }
void Reject(Action action, string code, string label)
{ bool caught = false; try { action(); } catch (Exception e) when (e is InvalidDataException or ArgumentException) { caught = e.Message == code; } Check(caught, label); }
string[] flags = ["--mobile-blade-root-endurance", "true", "--mobile-repeated-v1", "--mobile-ordinary-creature-v1", "--mobile-equipment-crossmap-v1", "--mobile-multicorner-path", "true"];
Check(!MobileBladeRootEnduranceLaunchOptions.Parse([], true, true) && MobileBladeRootEnduranceLaunchOptions.Parse(flags, true, true), "default_off_exact_parent_flags");
Reject(() => MobileBladeRootEnduranceLaunchOptions.Parse([..flags,"--mobile-blade-root-field","true"],true,true),"mobile_blade_root_endurance_isolated_profile_required","cannot_mix_field_runtime");
Reject(() => new MobileBootstrapClient(enableBladeRootCombat:true,enableBladeRootEndurance:true),"mobile_blade_modes_are_mutually_exclusive","one_executor_mode_only");
await using var h=await Harness.Create();
Check(h.Client.CanUseBladeRootEndurance && !h.Client.CanUseBladeRootCombat && !h.Client.CanUseBladeRootField && !h.Client.CanUseBladeActionDemo,"new_cap_not_old_API");
var auth=(AuthRequest)h.Call("PrepareTumoDemoAuthentication",Op.AuthLogin,new AuthRequest())!;
Check(auth.BladeRootEndurance && !auth.BladeRootCombat && !auth.BladeRootField && !auth.BladeActionDemo,"auth_explicit_new_cap_only");
h.Field("_bladeRootEnduranceAccepted",true);h.Ready();
Check(h.Client.IsBladeRootEnduranceTarget(h.Target) && h.Client.CanCastBladeRootEndurance(h.Target,1038),"known_single_target_and_true_equipment");
Check(h.Scope.Project(h.Target).Health64==1440 && h.Scope.Project(h.Target).MaximumHealth64==1440,"full82_original_long_projection_accepts1440");
Reject(()=>h.PublishState(h.StateValue with {StateSequence=2,TargetHealth=null}),"mobile_tumo_demo_state_domain","new_mode_requires_explicit_health_policy");
Reject(()=>h.PublishState(h.StateValue with {StateSequence=2,TargetHealth=MobileBladeRootEnduranceContract.TargetHealth with {MaxHp=144}}),"mobile_tumo_demo_state_domain","cannot_claim_144_as_new_policy");
Reject(()=>h.PublishState(h.StateValue with {StateSequence=2,Targets=[new(28732,1)]}),"mobile_tumo_demo_state_domain","single_target_cannot_borrow_field_directory");
Reject(()=>h.PublishState(h.StateValue with {StateSequence=2,Definitions=[h.Tumo with {ConfigurationDigest=new string('e',64)},h.Wubu]}),"mobile_blade_action_catalog_changed_in_scope","same_ID_cannot_replace_frozen_configuration_digest");
var a=await h.Cast(1038);h.Accept(a);h.CastStage(a);
Reject(()=>h.Stop(a),"mobile_blade_root_stop_before_hurt","normal_stop_requires_actual_impact");
var aw=h.Witness(a,2,140,1440,1300);
Check(MobileBladeRootEnduranceContract.IsWitnessShapeValid(aw) && !MobileBladeRootCombatContract.IsWitnessShapeValid(aw) && !MobileBladeRootFieldContract.IsWitnessShapeValid(aw),"1440_only_new_exact_witness_contract");
Reject(()=>h.Publish(aw with {TargetHealth=null}),"mobile_tumo_demo_state_domain","witness_requires_its_own_exact_policy");
Reject(()=>h.Publish(aw with {MaximumHp=144}),"mobile_tumo_demo_state_domain","new_mode_rejects_old_maximum");
Reject(()=>h.Publish(aw with {TargetCreationGeneration=2}),"mobile_blade_root_impact_witness","wrong_generation_cannot_arm176");
h.Publish(aw);h.Hurt(aw,a);var first=h.Client.BladeRootEnduranceEvents[^1];
Check(first.Damage==140 && first.FinalHp==1300 && h.Scope.Project(h.Target).Health64==1440,"176_actual_numbers_do_not_write_HP");
h.Health(1300);
Check(h.Scope.Project(h.Target).Health64==1300 && h.Scope.Project(h.Target).MaximumHealth64==1440,"actual85_updates_HP_and_max_independently");
h.Stop(a);h.Ready();
var b=await h.Cast(11027);h.Accept(b);h.CastStage(b);var bw=h.Witness(b,2,140,1300,1160);
Reject(()=>h.Publish(aw),"mobile_blade_root_impact_witness","old_root_witness_cannot_arm_second_root");
h.Publish(bw);h.Hurt(bw,b);var second=h.Client.BladeRootEnduranceEvents[^1];h.Health(1160);
Check(first.Sequence!=second.Sequence && first.Damage==second.Damage && h.Client.CurrentBladeRootEnduranceEvent(first) && h.Client.CurrentBladeRootEnduranceEvent(second),"equal_damage_two_roots_remain_distinct_current_receipts");
var queue=new MobileCombatNumberQueue();var marker=new object();
Check(queue.Observe(0,h.Client,h.Scope,first.Sequence,marker,first.AttackResult,first.Damage,()=>h.Client.CurrentBladeRootEnduranceEvent(first)) && queue.Observe(0,h.Client,h.Scope,second.Sequence,marker,second.AttackResult,second.Damage,()=>h.Client.CurrentBladeRootEnduranceEvent(second)) && queue.Entries.Count==2,"original_number_queue_keeps_equal_damage_events");
var bar=new OverheadHealthState(28732,1);
Check(bar.TryApply(28732,1,0,1440,1440) && bar.TryApply(28732,1,1,1160,1440) && bar.Fraction>0.8f && bar.ColorName=="green","existing_headbar_model_accepts_real1440_ratio");
h.Stop(b);h.Ready();
var miss=await h.Cast(1038);h.Accept(miss);h.CastStage(miss);var mw=h.Witness(miss,1,0,1160,1160);h.Publish(mw);h.Hurt(mw,miss);
Check(h.Client.BladeRootEnduranceEvents[^1].AttackResult==1 && MobileCombatNumberStyle.From176(1,0)?.Text=="闪避","actual_miss_consumes_once_and_uses_original_text");
Reject(()=>h.Hurt(mw,miss),"mobile_blade_root_hurt_without_witness","duplicate176_is_not_replayed");h.Stop(miss);h.Ready();
var zero=await h.Cast(11027);h.Accept(zero);h.CastStage(zero);var zw=h.Witness(zero,2,0,1160,1160);h.Publish(zw);h.Hurt(zw,zero);
Check(h.Client.BladeRootEnduranceEvents[^1].Damage==0 && MobileCombatNumberStyle.From176(2,0)?.Text=="0","result2_zero_remains_a_real_event");h.Stop(zero);h.Ready();
var lethal=await h.Cast(1038);h.Accept(lethal);h.CastStage(lethal);var lw=h.Witness(lethal,2,1160,1160,0);h.Publish(lw,known:false);h.Hurt(lw,lethal);h.Health(0);h.Die();var tail=h.Client.BladeRootEnduranceEvents[^1];
Check(h.Client.CurrentBladeRootEnduranceEvent(tail) && !h.Client.IsBladeRootEnduranceTarget(h.Target) && tail.FinalHp==0,"same_creation171_preserves_confirmed_lethal_numeric_tail");h.Stop(lethal);
var oldCreation=h.Target.CreationIdentity;h.Recreate();
Check(!h.Client.CurrentBladeRootEnduranceEvent(tail) && !h.Client.IsBladeRootEnduranceTarget(h.Target) && !ReferenceEquals(oldCreation,h.Target.CreationIdentity),"83_new82_retires_old_receipt_and_selection");h.Ready();
Check(h.Client.IsBladeRootEnduranceTarget(h.Target) && h.Scope.Project(h.Target).Health64==1440,"fresh_state_authorizes_new_creation_with_real_reset_HP");
queue.Advance(0);Check(queue.Entries.Count==0,"new_creation_clears_old_numeric_queue");
var refreshed=await h.Cast(11027);h.Accept(refreshed);h.CastStage(refreshed);var rw=h.Witness(refreshed,2,140,1440,1300);h.Publish(rw);h.Recreate();
Reject(()=>h.Hurt(rw,refreshed),"mobile_blade_root_hurt_without_witness","armed_witness_does_not_follow_recreated_UID");h.Stop(refreshed,canceled:true);h.Ready();
var leave=await h.Cast(1038);h.Accept(leave);var prefix=h.Call("CaptureTumoLeavingPrefix");h.Call("RetireScope");h.Field("<Phase>k__BackingField",MobileBootstrapPhase.Leaving);h.Field("_tumoRetiredPrefix",prefix);h.Field("_bladeRootEnduranceAccepted",false);
Check(h.Drain(h.StagePacket(195,leave,266)),"retired_195_uses_held_root");var ew=h.Witness(leave,2,140,1440,1300);var es=h.PendingState(ew);
Check(!h.DrainState(es with {TargetHealth=null}) && !h.DrainState(es with {TargetHealth=MobileBladeRootEnduranceContract.StandardHealth}),"retired_prefix_requires_held_endurance_policy");
Check(h.DrainState(es) && h.Drain(h.HurtPacket(ew,leave)) && h.Drain(MobileWorldCodec.EncodeSpellStop(h.StopValue(leave))),"retired_exact1440_witness176197_drains_without_rebind");
h.Field("<ConnectionGeneration>k__BackingField",h.Client.ConnectionGeneration+1);Check(!h.DrainState(es),"new_connection_rejects_retired_prefix");
await using var old=await Harness.Create(endurance:false);old.Ready();
Reject(()=>old.PublishState(old.StateValue with {StateSequence=2,TargetHealth=MobileBladeRootEnduranceContract.TargetHealth}),"mobile_tumo_demo_state_domain","old_mode_rejects_new_health_policy");
Check(!old.Client.CanUseBladeRootEndurance && old.Client.BladeRootEnduranceState is null && old.Scope.Project(old.Target).Health64==144,"old_mode_keeps144_and_old_API");
Console.WriteLine($"FINALPASS {checks} bounded Endurance client checks; actual loopback187 with synthetic incoming frames; no Host or GUI claim");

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
    public int MaximumHp { get; }
    public MobileTumoDemoState StateValue => _state;
    private Harness(bool endurance)
    {
        MaximumHp = endurance ? 1440 : 144;
        Client = new(requireGodotPresentation: true, monotonicMilliseconds: () => 0, enableRepeatedPath: true, enableNativeClock: true, enableOrdinaryCreature: true, enableEquipmentCrossMap: true, enableMultiCornerPath: true, enableBladeRootCombat: !endurance, enableBladeRootEndurance: endurance);
        Tumo = new() { DefinitionId = MobileBladeRootCombatContract.TumoDefinitionId, ConfigurationDigest = new string(endurance ? 'c' : 'a', 64), SourceSkillId = 2359, DisplaySkillId = 1038, Level = 1, ManaCost = 1, ChantMilliseconds = 0, ChannelMilliseconds = 666, CastMilliseconds = 266, NormalStopMilliseconds = 1000 };
        Wubu = Tumo with { DefinitionId = MobileBladeRootCombatContract.WubuDefinitionId, ConfigurationDigest = new string(endurance ? 'd' : 'b', 64), SourceSkillId = 2360, DisplaySkillId = 11027, ChannelMilliseconds = 500, CastMilliseconds = 500 };
    }
    public static async Task<Harness> Create(bool endurance = true)
    {
        var h = new Harness(endurance); h._listener = new(IPAddress.Loopback, 0); h._listener.Start(); var incoming = h._listener.AcceptTcpClientAsync();
        if (!await h.Client.Connection.ConnectAsync("127.0.0.1", ((IPEndPoint)h._listener.LocalEndpoint).Port)) throw new IOException("loopback_connect");
        h._peer = await incoming;
        h.Scope = new(h.Hero, h.Map, 2, OrdinaryAdmissionPolicy.CanonicalCreatureV1, crossMapEntries: true, allowCombatNpc: true); h.Scope.Receive(h.CreateNpc()); h.Target = h.Scope.Registry.FindController(h.Npc)!;
        h.Field("<Phase>k__BackingField", MobileBootstrapPhase.InMap); h.Field("<EnteredMap>k__BackingField", new PlayerEnterMap(h.Hero, h.Map, default, new(0, 0, 1)));
        h.Field("<RepeatedPath>k__BackingField", new MobileRepeatedPathState(h.Hero, default, new(0, 0, 1))); h.Field("<OrdinaryScope>k__BackingField", h.Scope);
        h.Field("<Presentation>k__BackingField", new MobileBootstrapSnapshot(new MobileMapPresentation(h.Client.InstanceId, h.Client.ConnectionGeneration, h.Client.ScopeEpoch, h.Hero, h.Map, default) { PortalTravel = true }, true, new MobileHeroPresentation(h.Hero, h.Map, default, 1011, "fixture", 1, 100, 100, 0, false) { Mp = 20, MaxMp = 20 }, new Dictionary<ObjGuid, MobileNpcPresentation>()));
        var owner = typeof(MobileBootstrapClient).GetNestedType("SelectedWorldOwner", BindingFlags.NonPublic)!;
        h.Field("_worldOwner", Activator.CreateInstance(owner, h.Client.InstanceId, 0L, 0L, h.Hero)); h.Field("_combatHasSpeed", true); h.Field(endurance ? "_bladeRootEnduranceAccepted" : "_bladeRootCombatAccepted", true);
        uint id = MobileTumoWeaponCatalog.WireGuid(42);
        ItemInSlot Blade() => new() { Slot = 10, Item = new() { Guid = id, SerialNumber = id, TypeId = 1001, Count = 1, Creator = 42, Owner = 42 } };
        var body = new HeroCreateBody(); body.Hero.Inventory.BagCapacity = 64; body.Hero.Inventory.Equipment.Add(Blade()); body.Player.VisibleEquipment.Add(Blade());
        h.Field("<EquipmentState>k__BackingField", new MobileEquipmentState(h.Hero, body, tumoDemo: true));
        ((Dictionary<ObjGuid, CreateObjectMessage>)typeof(MobileBootstrapClient).GetField("_objects", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(h.Client)!).Add(h.Hero, new(h.Hero, body));
        h._state = new() { PolicyId = endurance ? MobileBladeRootEnduranceContract.PolicyId : MobileBladeRootCombatContract.PolicyId, ActionCatalogVersion = 3, Definitions = [h.Tumo, h.Wubu], Enabled = true, Saved = true, CharacterId = 42, Generation = 1, MovementSession = "root-fixture", MapId = 8, StateSequence = 0, PlayerRevision = 1, Revision = 0, ServerTimeMs = 100, NextCastSequence = 1, TargetUid = 28732, TargetKnown = true, TargetCreationGeneration = 1, TargetHealth = endurance ? MobileBladeRootEnduranceContract.TargetHealth : null, Status = "ready", Available = true, Weapon = new() { Known = true, Approved = true, WireGuid = id, Serial = id, Type = 1001, SourceInstanceId = 1, SourceGeneration = 1, BagSlot = -1, InventoryRevision = 1 } };
        return h;
    }
    public void Field(string name, object? value) => typeof(MobileBootstrapClient).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(Client, value);
    public object? Call(string name, params object?[] args)
    { try { return typeof(MobileBootstrapClient).GetMethod(name, BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(Client, args); } catch (TargetInvocationException e) when (e.InnerException is not null) { System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(e.InnerException).Throw(); throw; } }
    public void World(Mobile p) => Call("HandleWorld", p);
    public Mobile CreateNpc(uint uid = 28732)
    {
        var d = MobileOrdinaryDefinitions.ForMap(8,true,true,true).Single(d => d.SpawnId == uid);
        var body = new CreatureCreateBody { Locatable = new() { InstanceGuidConsumedDiscarded = Map, Position = new(d.X, d.Y, d.Z), Direction = d.HeadingDegrees switch { 0 => new(0,0,1), 90 => new(1,0,0), 180 => new(0,0,-1), 270 => new(-1,0,0), _ => throw new InvalidDataException("fixture_heading") }, ModelId = d.ModelId, LifeTimeMilliseconds = -1 }, Unit = new() { CharPrototypeId = d.PrototypeId }, Creature = new() { SpawnId = uid, NameOverride = d.Name } };
        body.Values32[4] = 1; body.Values64[3] = body.Values64[4] = MaximumHp; return MobileWorldCodec.EncodeCreateObject(new(ObjGuid.Create(uid, 10), body), Hero);
    }
    private void State(MobileTumoDemoState state) => Call("ReceiveTumoDemoState", new Wire(MobileTumoDemoOp.State, WireJson.Encode(state)));
    public void PublishState(MobileTumoDemoState value) { State(value); _state = value; }
    public void Ready() { PublishState(_state with { StateSequence = _state.StateSequence + 1, RootImpact = null,
        TargetKnown = true, TargetCreationGeneration = _generation,
        PendingCastSerial = 0, PendingCastInstance = 0, PendingDefinitionId = "", Status = "ready", Available = true }); }
    public async Task<MobileSpellCastRequest> Cast(int display, New_OrdinaryObject? target = null)
    {
        if (!Client.TryCastBladeRootEndurance(target ?? Target, display)) throw new Exception("actual187_not_admitted");
        using var timeout = new CancellationTokenSource(3000); var p = await FrameCodec.ReadAsync(_peer.GetStream(), timeout.Token) ?? throw new IOException("closed");
        if (p.Opcode != 187) throw new InvalidDataException("not187"); return MobileWorldCodec.DecodeSpellCastRequest(new(p.Opcode, p.Payload));
    }
    private static ulong Instance(MobileSpellCastRequest cast) => 1000UL + cast.SpellSerial;
    public Mobile StagePacket(ushort opcode, MobileSpellCastRequest cast, uint duration) => MobileWorldCodec.EncodeSpellStage(opcode, new(Hero, default, cast.Direction, Instance(cast), checked((uint)cast.SpellId), 1, cast.Target, cast.TargetPosition, cast.SpellSerial, 0, duration, 0, 1));
    public void Accept(MobileSpellCastRequest cast) { World(MobileWorldCodec.EncodeSpellCastResponse(new(cast.SpellSerial, Instance(cast), 0))); World(StagePacket(193, cast, 0)); World(StagePacket(194, cast, cast.SpellId == 1038 ? 666u : 500u)); }
    public void CastStage(MobileSpellCastRequest cast) => World(StagePacket(195, cast, cast.SpellId == 1038 ? 266u : 500u));
    public MobileBladeRootImpactWitness Witness(MobileSpellCastRequest cast, int result, long damage, long before, long after) => new() { CastSerial = cast.SpellSerial, CastInstance = Instance(cast), DefinitionId = cast.SpellId == 1038 ? Tumo.DefinitionId : Wubu.DefinitionId, TargetUid = cast.Target.Uid, TargetCreationGeneration = _generation, Ordinal = 1, AttackResult = result, Damage = damage, HpBefore = before, HpAfter = after, MaximumHp = MaximumHp, TargetHealth = Client.EnableBladeRootEndurance ? MobileBladeRootEnduranceContract.TargetHealth : null };
    public MobileTumoDemoState PendingState(MobileBladeRootImpactWitness w, bool known = true) => _state with { StateSequence = _state.StateSequence + 1, RootImpact = w, TargetKnown = known, TargetCreationGeneration = known ? _generation : 0, PendingCastSerial = w.CastSerial, PendingCastInstance = w.CastInstance, PendingDefinitionId = w.DefinitionId, Status = "busy", Available = false };
    public void Publish(MobileBladeRootImpactWitness w, bool known = true) { var next = PendingState(w, known); State(next); _state = next; }
    public Mobile HurtPacket(MobileBladeRootImpactWitness w, MobileSpellCastRequest cast) => MobileWorldCodec.EncodeUnitHurt(new(cast.Target, Hero, w.AttackResult, w.Damage, w.HpAfter, checked((uint)cast.SpellId)));
    public void Hurt(MobileBladeRootImpactWitness w, MobileSpellCastRequest cast) => World(HurtPacket(w, cast));
    public MobileSpellStop StopValue(MobileSpellCastRequest cast, bool canceled = false) => new(Hero, default, cast.Direction, Instance(cast), checked((uint)cast.SpellId), 1, cast.Target, cast.TargetPosition, cast.SpellSerial, 0, canceled, 0);
    public void Stop(MobileSpellCastRequest cast, bool canceled = false) => World(MobileWorldCodec.EncodeSpellStop(StopValue(cast, canceled)));
    public void Health(ulong hp) => World(AttributeCodec.Encode(AttributeCodec.CreateMasked(85, Npc, ObjectPropertyType.Creature, new AttributeValue[] { new(3, hp), new(4, (ulong)MaximumHp) })));
    public void Die() { var writer = new PacketWriter(); writer.Guid(Npc); writer.String16(""); World(new(171, writer.ToArray())); }
    public void Recreate(uint uid = 28732) { World(MobileWorldCodec.EncodeRemoveObject(ObjGuid.Create(uid, 10))); World(CreateNpc(uid)); Target = Scope.Registry.FindController(Npc)!; _generation++; }
    public bool Drain(Mobile p) => (bool)Call("TryDrainRetiredTumoPacket", new Wire(p.Opcode, p.Payload))!;
    public bool DrainState(MobileTumoDemoState state) => (bool)Call("TryDrainRetiredTumoPacket", new Wire(MobileTumoDemoOp.State, WireJson.Encode(state)))!;
    public ValueTask DisposeAsync() { Client.Dispose(); _peer.Dispose(); _listener.Stop(); return ValueTask.CompletedTask; }
}

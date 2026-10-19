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
using Jianxia2.Client.SkillVisual.Tumo;
using Wire = Jianxia2.Shared.Packet;
using Mobile = Jianxia2.MobileWorldProtocol.Packet;
int checks=0;
void Check(bool ok,string label){if(!ok)throw new Exception("FAIL "+label);checks++;Console.WriteLine("PASS "+label);}
void Reject(Action action,string code,string label){bool caught=false;try{action();}catch(Exception e)when(e is InvalidDataException or ArgumentException){caught=e.Message==code;}Check(caught,label);}
await using var h=await Harness.Create();h.Ready();
Check(MobileBladeRootCombatContract.ActionCatalogVersion==8&&MobileBladeRootCombatContract.IsCatalogShapeValid(h.StateValue.Definitions),"catalog8_exact_seven_ordered_definitions");
Check(h.Damo.SourceSkillId==31&&h.Damo.DisplaySkillId==11038&&h.Damo.ManaCost==14&&h.Damo.ChannelMilliseconds==466&&h.Damo.CastMilliseconds==400&&h.Damo.NormalStopMilliseconds==1301,"damo_original_identity_MP14_and_explicit_NEW_1301_stop");
Check(!MobileBladeRootCombatContract.IsDefinitionShapeValid(h.Damo with{ManaCost=13})&&!MobileBladeRootCombatContract.IsDefinitionShapeValid(h.Damo with{NormalStopMilliseconds=1300})&&!MobileBladeRootCombatContract.IsCatalogShapeValid([h.Tumo,h.Wubu,h.Zhanmo,h.Ranmu,h.Fengmo,h.Wuchang]),"wrong_cost_short_stop_and_old_six_rows_rejected");
var demoTumo=h.Tumo with{DefinitionId=MobileBladeActionContract.TumoDefinitionId};var demoWubu=h.Wubu with{DefinitionId=MobileBladeActionContract.WubuDefinitionId};
Check(MobileBladeActionContract.ActionCatalogVersion==2&&MobileBladeActionContract.IsCatalogShapeValid([demoTumo,demoWubu])&&!MobileBladeActionContract.IsDefinitionShapeValid(h.Damo),"demo22_remains_catalog2_without_damo");
Reject(()=>h.PublishState(h.StateValue with{StateSequence=2,ActionCatalogVersion=7}),"mobile_tumo_demo_state_domain","old_catalog7_cannot_grant_current_cast");
Reject(()=>h.PublishState(h.StateValue with{StateSequence=2,Definitions=[h.Tumo,h.Wubu,h.Zhanmo,h.Ranmu,h.Fengmo,h.Wuchang,h.Damo with{ConfigurationDigest=new string('e',64)}]}),"mobile_blade_action_catalog_changed_in_scope","damo_digest_frozen_for_scope");
h.SetMp(13);Check(!h.Client.CanCastBladeRootEndurance(h.Target,11038)&&h.Client.CanCastBladeRootEndurance(h.Target,11036),"current_MP13_rejects_damo_but_allows_original_MP2_zhanmo");
h.SetMp(14);Check(h.Client.CanCastBladeRootEndurance(h.Target,11038),"current_MP14_admits_explicit_damo");
var first=await h.Cast(11038);Check(first.SpellId==11038&&first.Target==h.Npc&&first.SpellSerial!=0,"actual_loopback187_explicit_damo_current_target_serial");
h.Accept(first);Check(h.Client.BladeRootEnduranceEvents.Count==2&&h.Client.BladeRootEnduranceEvents.All(e=>e.SkillId==11038&&e.DefinitionId==h.Damo.DefinitionId),"188193194_freeze_seventh_definition");
h.CastStage(first);Reject(()=>h.Stop(first),"mobile_blade_root_stop_before_hurt","normal197_requires_actual176");
var witness=h.Witness(first,2,200,1440,1240);Reject(()=>h.Publish(witness with{DefinitionId=h.Zhanmo.DefinitionId}),"mobile_blade_action_pending_definition","other_definition_cannot_authorize_damo176");
h.Publish(witness);h.Hurt(witness,first);var hit=h.Client.BladeRootEnduranceEvents[^1];
Check(hit.Kind==MobileTumoDemoEventKind.Hurt&&hit.SkillId==11038&&hit.Damage==200&&hit.FinalHp==1240&&h.Scope.Project(h.Target).Health64==1440,"synthetic176_preserves_exact_numbers_without_HP_inference");
Reject(()=>h.Hurt(witness,first),"mobile_blade_root_hurt_without_witness","one_witness_one176");h.Health(1240);h.Stop(first);h.Ready();
var second=await h.Cast(11036);h.Accept(second);h.CastStage(second);var old=h.Witness(second,2,180,1240,1060);h.Publish(old);h.Hurt(old,second);
Check(h.Client.BladeRootEnduranceEvents[^1].SkillId==11036&&h.Client.BladeRootEnduranceEvents[^1].DefinitionId==h.Zhanmo.DefinitionId,"same_executor_preserves_previous_zhanmo_definition");h.Stop(second);h.Ready();
var refresh=await h.Cast(11038);h.Accept(refresh);h.CastStage(refresh);var armed=h.Witness(refresh,2,200,1060,860);h.Publish(armed);h.Recreate();
Reject(()=>h.Hurt(armed,refresh),"mobile_blade_root_hurt_without_witness","old_damo_witness_cannot_bind_new_target_creation");h.Stop(refresh,canceled:true);h.Ready();
var leave=await h.Cast(11038);h.Accept(leave);var prefix=h.Call("CaptureTumoLeavingPrefix");h.Call("RetireScope");h.Field("<Phase>k__BackingField",MobileBootstrapPhase.Leaving);h.Field("_tumoRetiredPrefix",prefix);h.Field("_bladeRootEnduranceAccepted",false);
Check(h.Drain(h.StagePacket(195,leave,400)),"retired_damo_root_matches_actual400_stage");var leaving=h.Witness(leave,2,200,1440,1240);var state=h.PendingState(leaving);
Check(!h.DrainState(state with{ActionCatalogVersion=7}),"retired_root_rejects_old_catalog7");
Check(h.DrainState(state)&&h.Drain(h.HurtPacket(leaving,leave))&&h.Drain(MobileWorldCodec.EncodeSpellStop(h.StopValue(leave))),"retired_catalog8_witness176197_drains_exact_held_root");
Check(!h.Drain(h.HurtPacket(leaving,leave)),"retired_root_cannot_replay_damage");
var sequence=new TumoDemoReceiptSequence();var identity=new TumoDemoVisualIdentity(new object(),new object(),new object(),1,1,h.Damo,true);
Check(sequence.BindAccepted188(1,identity)&&sequence.Observe(1,identity,1,193,11038,1)==TumoDemoVisualAction.Chant,"renderer_sequence_starts_only_from_actual193");
Check(sequence.Observe(1,identity,2,194,11038,1,466)==TumoDemoVisualAction.ChannelSound&&sequence.Observe(1,identity,3,195,11038,1,400)==TumoDemoVisualAction.CastWithoutReplay,"194_consumes_channel_stage_195_has_no_local_hit_authority");
Check(sequence.Observe(1,identity with{Definition=h.Zhanmo},4,197,11036,1,0,true)==TumoDemoVisualAction.None&&sequence.Active,"other_definition_stop_cannot_retire_damo");
Check(sequence.Observe(1,identity,4,197,11038,1)==TumoDemoVisualAction.Stop&&!sequence.Active,"matching197_retires_damo_sequence");
Check(!sequence.BindAccepted188(2,identity with{RootCombat=false}),"demo_sequence_rejects_damo");
Console.WriteLine($"FINALPASS {checks} Damo client checks; outgoing187 actual loopback, incoming frames synthetic; no formula or Host claim");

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
    public MobileBladeActionDefinition Zhanmo { get; }
    public MobileBladeActionDefinition Ranmu { get; }
    public MobileBladeActionDefinition Fengmo { get; }
    public MobileBladeActionDefinition Wuchang { get; }
    public MobileBladeActionDefinition Damo { get; }
    public MobileBladeActionDefinition Definition(int display) => display switch {1038=>Tumo,11027=>Wubu,11036=>Zhanmo,11037=>Ranmu,11040=>Fengmo,11041=>Wuchang,11038=>Damo,_=>throw new InvalidDataException("fixture_definition")};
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
        Zhanmo = Tumo with {DefinitionId=MobileBladeRootCombatContract.ZhanmoDefinitionId, ConfigurationDigest=new string('f',64),SourceSkillId=24,DisplaySkillId=11036,ManaCost=2,CastMilliseconds=333};
        Ranmu = Zhanmo with {DefinitionId=MobileBladeRootCombatContract.RanmuDefinitionId, ConfigurationDigest=new string('a',64),SourceSkillId=27,DisplaySkillId=11037,ManaCost=5,NormalStopMilliseconds=1034};
        Fengmo = Zhanmo with {DefinitionId=MobileBladeRootCombatContract.FengmoDefinitionId, ConfigurationDigest=new string('b',64),SourceSkillId=25,DisplaySkillId=11040,ManaCost=3,ChannelMilliseconds=600,CastMilliseconds=433,NormalStopMilliseconds=1034};
        Wuchang = Zhanmo with {DefinitionId=MobileBladeRootCombatContract.WuchangDefinitionId,ConfigurationDigest=new string('9',64),SourceSkillId=28,DisplaySkillId=11041,ManaCost=6,ChannelMilliseconds=600,CastMilliseconds=266,NormalStopMilliseconds=1000};
        Damo = Zhanmo with {DefinitionId=MobileBladeRootCombatContract.DamoDefinitionId,ConfigurationDigest=new string('8',64),SourceSkillId=31,DisplaySkillId=11038,ManaCost=14,ChannelMilliseconds=466,CastMilliseconds=400,NormalStopMilliseconds=1301};
    }
    public void SetMp(int mp) => Field("<Presentation>k__BackingField", new MobileBootstrapSnapshot(Client.Presentation.Map, Client.Presentation.Entered, Client.Presentation.Hero! with {Mp=mp}, Client.Presentation.Npcs));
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
        h._state = new() { PolicyId = endurance ? MobileBladeRootEnduranceContract.PolicyId : MobileBladeRootCombatContract.PolicyId, ActionCatalogVersion = MobileBladeRootCombatContract.ActionCatalogVersion, Definitions = [h.Tumo, h.Wubu, h.Zhanmo, h.Ranmu, h.Fengmo, h.Wuchang, h.Damo], Enabled = true, Saved = true, CharacterId = 42, Generation = 1, MovementSession = "root-fixture", MapId = 8, StateSequence = 0, PlayerRevision = 1, Revision = 0, ServerTimeMs = 100, NextCastSequence = 1, TargetUid = 28732, TargetKnown = true, TargetCreationGeneration = 1, TargetHealth = endurance ? MobileBladeRootEnduranceContract.TargetHealth : null, Status = "ready", Available = true, Weapon = new() { Known = true, Approved = true, WireGuid = id, Serial = id, Type = 1001, SourceInstanceId = 1, SourceGeneration = 1, BagSlot = -1, InventoryRevision = 1 } };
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
    public void Accept(MobileSpellCastRequest cast) { World(MobileWorldCodec.EncodeSpellCastResponse(new(cast.SpellSerial, Instance(cast), 0))); World(StagePacket(193, cast, 0)); World(StagePacket(194, cast, Definition(cast.SpellId).ChannelMilliseconds)); }
    public void CastStage(MobileSpellCastRequest cast) => World(StagePacket(195, cast, Definition(cast.SpellId).CastMilliseconds));
    public MobileBladeRootImpactWitness Witness(MobileSpellCastRequest cast, int result, long damage, long before, long after) => new() { CastSerial = cast.SpellSerial, CastInstance = Instance(cast), DefinitionId = Definition(cast.SpellId).DefinitionId, TargetUid = cast.Target.Uid, TargetCreationGeneration = _generation, Ordinal = 1, AttackResult = result, Damage = damage, HpBefore = before, HpAfter = after, MaximumHp = MaximumHp, TargetHealth = Client.EnableBladeRootEndurance ? MobileBladeRootEnduranceContract.TargetHealth : null };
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

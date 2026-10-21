using System.Reflection;
using System.Net;
using System.Net.Sockets;
using Jianxia2.Shared;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.MobileAttributeProtocol;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Wire=Jianxia2.Shared.Packet;
using Mobile=Jianxia2.MobileWorldProtocol.Packet;
int checks=0;
void Check(bool b,string label){if(!b)throw new Exception(label);Console.WriteLine("PASS "+label);checks++;}
void Reject(Action a,string label){try{a();}catch(InvalidDataException){Check(true,label);return;}throw new Exception("accepted "+label);}
await using var h=await Harness.Create();
h.Field("_combatSpeedEpoch",1u);
h.WuxiangState(new(){Granted=true,Available=true,Status="ready"});
Check(h.Client.CanCastWuxiang,"self Wuxiang ready without selected target");
var cast=await h.WuxiangCast();
Check(cast.SpellId==11057&&cast.Target==h.Hero&&cast.TargetPosition==cast.Position,"actual loopback187 targets hero never NPC");
Check(h.Client.WuxiangVisualEvents.Count==0,"request_alone_produces_no_visual_event");
Check(h.Client.WuxiangPending&&!h.Client.TryCastWuxiang(),"inflight double click rejected");
var instance=((ulong)42<<32)|0x40000001u;
h.World(MobileWorldCodec.EncodeSpellCastResponse(new(cast.SpellSerial,instance,0)));
Check(h.Client.WuxiangVisualEvents.Count==0,"188_acceptance_alone_produces_no_visual_event");
Mobile Stage(ushort op,ObjGuid target,uint duration)=>MobileWorldCodec.EncodeSpellStage(op,new(h.Hero,cast.Position,cast.Direction,instance,11057,1,target,cast.Position,cast.SpellSerial,0,duration,0,1));
Reject(()=>h.World(Stage(193,h.Npc,0)),"NPC target cannot bind self Wuxiang");
Reject(()=>h.World(Stage(194,h.Hero,0)),"out of order stage rejected");
Check(h.Client.WuxiangVisualEvents.Count==0,"rejected_foreign_and_out_of_order_stage_emit_nothing");
h.World(Stage(193,h.Hero,0));h.World(Stage(194,h.Hero,0));h.World(Stage(195,h.Hero,500));
Check(h.Client.WuxiangVisualEvents.Select(e=>e.Opcode).SequenceEqual(new ushort[]{193,194,195}),"validated_stages_emit_exact_self_lane");
Check(h.Client.WuxiangVisualEvents.All(e=>e.Caster==h.Hero&&e.Serial==cast.SpellSerial&&e.Instance==instance&&ReferenceEquals(e.Hero,h.Client.Presentation.Hero)),"visual_events_preserve_current_hero_serial_instance");
Check(h.Client.TumoDemoEvents.Count==0,"self Wuxiang creates no fake NPC action or damage events");
var stop=MobileWorldCodec.EncodeSpellStop(new(h.Hero,cast.Position,cast.Direction,instance,11057,1,h.Hero,cast.Position,cast.SpellSerial,0,false,0));
h.World(stop);Check(h.Client.WuxiangVisualEvents.Last() is{Opcode:197,Cancelled:false},"matching_stop_emits_uncancelled_terminal");
Check(!h.Client.WuxiangPending&&h.Client.BladeRootCombatPending,"197 consumes action but waits for fresh authoritative state");
h.Field("_tumoAwaitFresh",false);h.WuxiangState(new(){Granted=true,Available=false,Status="cooldown",Revision=1,LastAcceptedMs=100,ReadyAtMs=120100});
Check(!h.Client.CanCastWuxiang,"server cooldown cannot be bypassed locally");
h.WuxiangState(null);Check(!h.Client.CanCastWuxiang,"old server without capability grants nothing");
h.WuxiangState(new(){Granted=true,Available=true,Status="ready"});
var late=await h.WuxiangCast();h.Call("RetireWuxiang");
Check((bool)h.Call("TryReceiveMobileWuxiangWorld",MobileWorldCodec.EncodeSpellCastResponse(new(late.SpellSerial,instance+1,0)))!,"retired response drains without rebind");
Check(h.Client.WuxiangVisualEvents.Count==0,"scope_retirement_discards_buffered_visuals");
Check(!h.Client.WuxiangPending,"retirement cannot resurrect a pending action");
Reject(()=>h.Call("ObserveWuxiangState",new MobileTumoDemoState{Saved=true,Wuxiang=new(){Granted=true,Available=true,Status="ready",SourceSkillId=27}}),"forged support identity rejected");
var state=new MobileWuxiangState{Granted=true,Available=false,Status="cooldown",Revision=3,LastAcceptedMs=100,ReadyAtMs=120100,ActiveUntilMs=30600,RemainingPool=1030};
Check(MobileWuxiangState.Valid(state),"exact authoritative state domain");
Check(!MobileWuxiangState.Valid(state with{ManaCost=0}),"zero-cost state cannot replace MP100");
Check(!MobileWuxiangState.Valid(state with{SourceSkillId=26}),"GS26 identity cannot enter53 state");
Check(!MobileWuxiangState.Valid(state with{ReadyAtMs=100}),"cooldown cannot be reinterpreted");
Check(!MobileWuxiangState.Valid(state with{RemainingPool=1031}),"pool cap strict");
Check(!MobileWuxiangState.Valid(state with{ActiveUntilMs=0}),"pool and expiry paired");
Check(!MobileWuxiangState.Valid(state with{PendingSerial=1}),"pending serial and instance paired");
Console.WriteLine("WUXIANG_RECEIPT_CLIENT_FINALPASS "+checks+"; real loopback187 plus synthetic inbound, no Host or GUI claim");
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
        h.Field("<Presentation>k__BackingField", new MobileBootstrapSnapshot(new MobileMapPresentation(h.Client.InstanceId, h.Client.ConnectionGeneration, h.Client.ScopeEpoch, h.Hero, h.Map, default) { PortalTravel = true }, true, new MobileHeroPresentation(h.Hero, h.Map, default, 1011, "fixture", 1, 100, 100, 0, false) { Mp = 100, MaxMp = 110 }, new Dictionary<ObjGuid, MobileNpcPresentation>()));
        var owner = typeof(MobileBootstrapClient).GetNestedType("SelectedWorldOwner", BindingFlags.NonPublic)!;
        h.Field("_worldOwner", Activator.CreateInstance(owner, h.Client.InstanceId, 0L, 0L, h.Hero)); h.Field("_combatHasSpeed", true); h.Field(root ? "_bladeRootCombatAccepted" : "_tumoDemoAccepted", true);
        uint id = MobileFuhuWeaponCatalog.WireGuid(42);
        ItemInSlot Blade() => new() { Slot = 10, Item = new() { Guid = id, SerialNumber = id, TypeId = 1010, Count = 1, Creator = 42, Owner = 42 } };
        var body = new HeroCreateBody(); body.Hero.Inventory.BagCapacity = 64; body.Hero.Inventory.Equipment.Add(Blade()); body.Player.VisibleEquipment.Add(Blade());
        ItemInSlot Bag(uint type,uint guid,uint slot)=>new(){Slot=slot,Item=new(){Guid=guid,SerialNumber=guid,TypeId=type,Count=1,Creator=42,Owner=42}};
        body.Hero.Inventory.Bag.Add(Bag(1001,MobileTumoWeaponCatalog.WireGuid(42),0));
        body.Hero.Inventory.Bag.Add(Bag(1005,MobileLuohanWeaponCatalog.WireGuid(42),1));
        h.Field("<EquipmentState>k__BackingField", new MobileEquipmentState(h.Hero, body, tumoDemo: true,luohanRoot:true));
        ((Dictionary<ObjGuid, CreateObjectMessage>)typeof(MobileBootstrapClient).GetField("_objects", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(h.Client)!).Add(h.Hero, new(h.Hero, body));
        h._state = new() { PolicyId = root ? MobileBladeRootCombatContract.PolicyId : MobileBladeActionContract.PolicyId, ActionCatalogVersion = root ? MobileBladeRootCombatContract.ActionCatalogVersion : MobileBladeActionContract.ActionCatalogVersion, Definitions = [h.Tumo, h.Wubu], Enabled = true, Saved = true, CharacterId = 42, Generation = 1, MovementSession = "root-fixture", MapId = 8, StateSequence = 0, PlayerRevision = 1, Revision = 0, ServerTimeMs = 100, NextCastSequence = 1, TargetUid = 28732, TargetKnown = true, TargetCreationGeneration = 1, Status = "ready", Available = true, Weapon = new() { Known = true, Approved = true, WireGuid = id, Serial = id, Type = 1010, SourceInstanceId = 3, SourceGeneration = 1, BagSlot = -1, InventoryRevision = 1 } };
        return h;
    }
    public void Field(string name, object? value) => typeof(MobileBootstrapClient).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(Client, value);
    public object? Call(string name, params object?[] args)
    { try { return typeof(MobileBootstrapClient).GetMethod(name, BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(Client, args); } catch (TargetInvocationException e) when (e.InnerException is not null) { System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(e.InnerException).Throw(); throw; } }
    public void WuxiangState(MobileWuxiangState? support){_state=_state with{Wuxiang=support};Field("_tumoState",_state);}
    public async Task<MobileSpellCastRequest> WuxiangCast()
    {
        if(!Client.TryCastWuxiang())throw new Exception("support preflight failed");
        using var timeout=new CancellationTokenSource(3000);
        var p=await FrameCodec.ReadAsync(_peer.GetStream(),timeout.Token)??throw new IOException("closed");
        if(p.Opcode!=187)throw new Exception("not187");return MobileWorldCodec.DecodeSpellCastRequest(new(p.Opcode,p.Payload));
    }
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

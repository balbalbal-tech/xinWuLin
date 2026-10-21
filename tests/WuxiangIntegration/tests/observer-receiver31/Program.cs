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
void Check(bool ok,string label){if(!ok)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
void Reject(Action action,string label){try{action();}catch(InvalidDataException){Check(true,label);return;}throw new Exception("accepted "+label);}
await using var h=await Harness.Create();h.SetupObserver();
var caster=ObjGuid.Create(43,11);
MobileWuxiangObserverStart NewStart()=>new(){PublicationId=Guid.NewGuid().ToString("N"),ObserverCharacterId=42,ObserverGeneration=1,ObserverMovementSession=new string('b',32),MapId=8,CasterUid=43,CasterCharacterGeneration=1,CasterCreationGeneration=1,CasterDeathGeneration=0,TargetUid=43,CastSerial=7,CastInstance=(43UL<<32)|0x40000001UL};
var start=NewStart();
bool Control(MobileWuxiangObserverStart s)=>(bool)h.Call("TryReceiveWuxiangObserverControl",new Wire(2964,WireJson.Encode(s)))!;
MobileSpellStage Value(ushort op)=>new(caster,default,new(0,0,1),start.CastInstance,11057,1,caster,default,start.CastSerial,0,op==195?500u:0u,0,1);
void Stage(ushort op,MobileSpellStage? value=null)=>h.Call("TryReceiveWuxiangObserverWorld",MobileWorldCodec.EncodeSpellStage(op,value??Value(op)));
Check(h.Client.CanUseWuxiangObserver,"synthetic negotiated known remote actor ready");
Stage(193);Check(h.Client.WuxiangObservedRootCount==0&&h.Client.WuxiangObserverEvents.Count==0,"legacy stage without public Start ignored");
Check(!(bool)h.Call("TryReceiveWuxiangObserverControl",new Wire(2964,WireJson.Encode(new MobileBladeObserverStart())))!,"old attack policy remains separate parser");
h.Field("_wuxiangObserverAccepted",false);Reject(()=>Control(start),"unnegotiated own policy rejected before old schema");h.Field("_wuxiangObserverAccepted",true);
Reject(()=>h.Call("AcceptWuxiangObserverAuthentication",new AuthResult{BladeRootObserverAccepted=true,WuxiangObserverAcceptedVersion=1,WuxiangObserverSha256=new string('0',64)}),"wrong accepted capability digest rejected");
Reject(()=>Control(start with{TargetUid=28732}),"NPC target cannot enter self observer lane");
Control(start with{ObserverMovementSession=new string('c',32)});Check(h.Client.WuxiangObservedRootCount==0,"wrong observer movement session ignored");
Control(start);Control(start);Check(h.Client.WuxiangObservedRootCount==1&&h.Client.WuxiangObserverEvents.Count==0,"exact duplicate Start cannot emit action or second root");
Stage(193,Value(193) with{SpellSerial=8});Stage(193,Value(193) with{InstanceId=start.CastInstance+1});Check(h.Client.WuxiangObserverEvents.Count==0,"wrong serial and instance ignored");
Reject(()=>Stage(195),"out of order Go rejected");
foreach(var invalid in new[]{Value(193) with{Target=ObjGuid.Create(28732,10)},Value(193) with{Level=2},Value(193) with{AnimationTime=1},Value(193) with{Flags=1},Value(193) with{CastSpeed=2},Value(193) with{SubSkillId=1},Value(193) with{TargetPosition=new(1,0,0)},Value(193) with{Direction=default}})
 Reject(()=>Stage(193,invalid),"strict original self stage variant "+checks);
Stage(193);var e=h.Client.WuxiangObserverEvents.Single();Check(e.Caster.Guid==caster&&!ReferenceEquals(e.ObserverHero,e.Creation)&&h.Client.CurrentWuxiangObserverEvent(e),"accepted193 binds remote actor creation not owner Hero");
Reject(()=>Stage(193),"duplicate193 cannot replay animation");
Stage(194);Reject(()=>Stage(195,Value(195) with{AnimationTime=499}),"exact500ms Go only");Stage(195);
var stop=new MobileSpellStop(caster,default,new(0,0,1),start.CastInstance,11057,1,caster,default,start.CastSerial,0,false,0);
void Stop(MobileSpellStop s)=>h.Call("TryReceiveWuxiangObserverWorld",MobileWorldCodec.EncodeSpellStop(s));
Reject(()=>Stop(stop with{Target=h.Hero}),"foreign terminal target rejected");Stop(stop);
Check(h.Client.WuxiangObserverEvents.Select(x=>x.Opcode).SequenceEqual(new ushort[]{193,194,195,197})&&h.Client.WuxiangObservedRootCount==0,"exact public four stages terminate one root");
Control(start);Stage(193);Stop(stop);Check(h.Client.WuxiangObserverEvents.Count==4,"late Start and stages cannot replay completed root");
Check(!h.Client.WuxiangPending&&h.Client.WuxiangVisualEvents.Count==0&&h.Client.TumoDemoEvents.Count==0,"public events never mutate owner or fake NPC lanes");
h.SetupObserver(false);start=NewStart();Control(start);h.AddRemote();Control(start);Stage(193);Check(h.Client.WuxiangObserverEvents.Count==0&&h.Client.WuxiangObservedRootCount==0,"unknown actor Start never delays until later82");
h.SetupObserver();start=NewStart();Control(start);Stage(193);e=h.Client.WuxiangObserverEvents.Single();
var old=h.Client.RemotePlayerScope!.Registry.FindController(caster)!.CreationIdentity;
var remove=MobileWorldCodec.EncodeRemoveObject(caster);h.Call("ObserveWuxiangObserverLifecycle",remove);h.Client.RemotePlayerScope.Receive(remove);h.AddRemote();
Check(!h.Client.CurrentWuxiangObserverEvent(e)&&!ReferenceEquals(old,h.Client.RemotePlayerScope.Registry.FindController(caster)!.CreationIdentity),"actual registry83 and82 replace same GUID creation");
start=NewStart();Control(start);Stage(193);Check(h.Client.WuxiangObservedRootCount==0&&h.Client.WuxiangObserverEvents.Count==0,"old generation cannot bind new same GUID actor");
start=start with{PublicationId=Guid.NewGuid().ToString("N"),CasterCreationGeneration=2};Control(start);Stage(193);Check(h.Client.WuxiangObservedRootCount==1,"strictly newer public creation binds actual replacement");
h.Client.RemotePlayerScope.Retire();Check(!h.Client.CurrentWuxiangObserverEvent(h.Client.WuxiangObserverEvents.Single()),"retired remote scope fences retained event");
h.Call("RetireWuxiangObserver");Check(h.Client.WuxiangObservedRootCount==0&&h.Client.WuxiangObserverEvents.Count==0,"scope retirement clears public roots and events");
Console.WriteLine("WUXIANG_OBSERVER_RECEIPT_CLIENT_FINALPASS "+checks+"; production client assembly with explicit synthetic receipts, no live Host or GUI claim");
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
    public void SetupObserver(bool known=true)
    {
        Call("RetireWuxiangObserver");Field("_bladeObserverAccepted",true);Field("_wuxiangObserverAccepted",true);
        _state=_state with{MovementSession=new string('b',32)};Field("_tumoState",_state);
        Field("<RemotePlayerScope>k__BackingField",new New_OrdinaryRenderScope(Hero,Map,1,OrdinaryAdmissionPolicy.RemotePlayerV1,true,allowCrossMapRemote:true,allowEquipment:true));
        if(known)AddRemote();
    }
    public void AddRemote()
    {
        var id=ObjGuid.Create(43,11);var body=new PlayerCreateBody{Locatable=new(){InstanceGuidConsumedDiscarded=Map,Direction=new(0,0,1)},Unit=new(){CharPrototypeId=900},Player=new(){CreateConfigId=1011,Name="fixture"}};
        body.Values32[4]=1;body.Values32[9]=BitConverter.SingleToInt32Bits(4);body.Values64[3]=90;body.Values64[4]=100;
        uint guid=MobileFuhuWeaponCatalog.WireGuid(43);body.Player.VisibleEquipment.Add(new(){Slot=10,Item=new(){TypeId=1010,Guid=guid,SerialNumber=guid,Count=1,Owner=43,Creator=43}});
        Client.RemotePlayerScope!.Receive(MobileWorldCodec.EncodeCreateObject(new(id,body),Hero));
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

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
void Check(bool value,string label){if(!value)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
void Reject(Action run,string label){try{run();}catch(InvalidDataException){Check(true,label);return;}throw new Exception("accepted "+label);}
MobileChanyuanLearningReply Reply(MobileChanyuanLearningRequest q,long sequence,bool contact=false,bool learned=false)=>new()
{
 RequestId=q.RequestId,RequestOpcode=q.Action=="learn"?(ushort)2433:(ushort)2432,Action=q.Action,
 CharacterId=q.CharacterId,Generation=q.Generation,MovementSession=q.MovementSession,MapId=q.MapId,Accepted=true,Saved=true,
 State=new(){Sequence=sequence,EquipmentRevision=1,PlayerRevision=1,ActorRevision=1,MetricRevision=learned?1:0,Learned=learned,CanLearn=contact,
 Status=learned?"learned":"unlearned",ContactToken=contact?new('b',64):"",ContactExpiresMs=contact?60000:0,TeacherCreation=contact?1:0}
};
await using(var h=await Harness.Create())
{
 Check(h.Client.CanRequestChanyuanLearning,"real production facade idle1010 admission with explicit synthetic world");
 Check(h.Client.TryOpenChanyuan(24849),"actual loopback request starts state refresh");
 var q=await h.Read(2432);Check(q.Action=="state"&&q.SkillId==45&&q.TargetSourceUid==24849,"exact state request not active187 or legacylesson");
 Check(h.Client.ChanyuanLearning.Pending&&!h.Client.TryOpenChanyuan(24849)&&!h.Client.TryLearnChanyuan(),"pending double open or learn rejected");
 Check(h.Reply(Reply(q,2)),"synthetic correlated state accepted");
 var open=await h.Read(2432);Check(open.Action=="open"&&h.Client.ChanyuanLearning.Pending,"state reply only submits contact not learning");
 var accepted=Reply(open,3,true);
 Reject(()=>h.Reply(accepted with{CharacterId=43}),"foreign character reply rejected");
 Reject(()=>h.Reply(accepted with{MovementSession=new('c',32)}),"foreign scope reply rejected");
 Reject(()=>h.Reply(accepted with{PolicyId="legacy35"}),"legacy identity cannot enter exact45");
 Reject(()=>h.Reply(accepted with{CapabilitySha256=new('0',64)}),"wrong capability reply rejected");
 Check(h.Reply(accepted)&&!h.Client.ChanyuanLearning.Pending&&h.Client.ChanyuanLearning.Value is{CanLearn:true,Learned:false},"contact alone never learns");
 Check(h.Client.TryLearnChanyuan(),"explicit second request required");var learn=await h.Read(2433);
 Check(learn.Action=="learn"&&learn.ContactToken==accepted.State!.ContactToken&&MobileChanyuanLearningContract.Request(2433,learn),"actual learn carries exact held contact and metadata");
 Check(!h.Client.TryLearnChanyuan(),"double learning blocked immediately");
 Check(h.Reply(Reply(learn,4,learned:true)),"correlated durable learning response accepted");
 Check(h.Client.ChanyuanLearning.Value is{Learned:true}&&!h.Client.CanRequestChanyuanLearning&&!h.Client.TryOpenChanyuan(24849),"learned facade cannot open or learn again");
 Check(h.Client.Presentation.CurrentMp==100&&h.Client.TumoDemoEvents.Count==0&&h.Client.WuxiangVisualEvents.Count==0,"learning receipt never forges MP or active visual stages");
 Reject(()=>h.Reply(Reply(learn,5,learned:true)),"unsolicited duplicate after completion rejected");
 h.Call("RetireChanyuan");Check(h.Client.ChanyuanLearning.Value is null&&!h.Client.ChanyuanLearning.Pending,"retire clears passive state and pending");
 Reject(()=>h.Reply(Reply(learn,6,learned:true)),"late old reply cannot resurrect retired state");
 h.Field("_chanyuanAccepted",false);
 Reject(()=>h.Call("AcceptChanyuanTumoState",new MobileTumoDemoState{Saved=true,Chanyuan=accepted.State}),"unnegotiated state rejected");
}
await using(var h=await Harness.Create())
{
 Check(h.Client.TryRequestChanyuanState(),"second fresh request");var q=await h.Read(2432);
 Reject(()=>h.Reply(Reply(q,1)),"nonincreasing state sequence rejected");
 Check(h.Client.ChanyuanLearning.Value is{Sequence:1,Learned:false},"invalid sequence did not replace valid state");
}
await using(var h=await Harness.Create())
{
 Check(h.Client.TryRequestChanyuanState(),"leaving test has real pending control");var q=await h.Read(2432);
 h.Client.SendControl(Op.CharacterLeave,new EmptyRequest());
 Check(h.Client.Phase==MobileBootstrapPhase.Leaving&&h.Client.ChanyuanLearning.Value is null,"actual leave retires visible state");
 Check(h.Reply(Reply(q,2))&&!h.Client.ChanyuanLearning.Pending&&h.Client.ChanyuanLearning.Value is null,"exact old leaving prefix drains without rebind");
 Reject(()=>h.Reply(Reply(q,3)),"old leaving prefix can drain only once");
}
Console.WriteLine("CHANYUAN_CLIENT_RECEIVER_FINALPASS "+checks+"; production Client assembly, actual loopback outgoing plus explicit synthetic inbound/world; no Host or GUI claim");
sealed class Harness : IAsyncDisposable
{
    public MobileBootstrapClient Client { get; }
    public ObjGuid Hero { get; } = ObjGuid.Create(42, 11);
    public ObjGuid Npc { get; } = ObjGuid.Create(28732, 10);
    private InstGuid Map { get; } = InstGuid.Create(1, 25, 1);
    public New_OrdinaryRenderScope Scope { get; private set; } = null!;
    public New_OrdinaryObject Target { get; private set; } = null!;
    public MobileBladeActionDefinition Tumo { get; }
    public MobileBladeActionDefinition Wubu { get; }
    private MobileTumoDemoState _state = new();
    private TcpListener _listener = null!; private TcpClient _peer = null!;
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
        h.Scope = new(h.Hero, h.Map, MobileOrdinaryDefinitions.ForMap(25,true,includeLearningNpc:true,includeCombatNpc:true).Count, OrdinaryAdmissionPolicy.CanonicalCreatureV1, crossMapEntries: true, allowCombatNpc: true); // No NPC simulation is used for passive learning receiver checks.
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
        h._state = new() { PolicyId = root ? MobileBladeRootCombatContract.PolicyId : MobileBladeActionContract.PolicyId, ActionCatalogVersion = root ? MobileBladeRootCombatContract.ActionCatalogVersion : MobileBladeActionContract.ActionCatalogVersion, Definitions = [h.Tumo, h.Wubu], Enabled = true, Saved = true, CharacterId = 42, Generation = 1, MovementSession = new string('a',32), MapId = 25, StateSequence = 0, PlayerRevision = 1, Revision = 0, ServerTimeMs = 100, NextCastSequence = 1, TargetUid = 28732, TargetKnown = true, TargetCreationGeneration = 1, Status = "ready", Available = true, Weapon = new() { Known = true, Approved = true, WireGuid = id, Serial = id, Type = 1010, SourceInstanceId = 3, SourceGeneration = 1, BagSlot = -1, InventoryRevision = 1 } };
        h.Field("_tumoState",h._state);h.Field("_chanyuanAccepted",true);
        h.Field("_chanyuanState",new MobileChanyuanLearningState{Sequence=1,EquipmentRevision=1,PlayerRevision=1,ActorRevision=1,MetricRevision=0,Status="unlearned"});
        return h;
    }
    public void Field(string name, object? value) => typeof(MobileBootstrapClient).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(Client, value);
    public object? Call(string name, params object?[] args)
    { try { return typeof(MobileBootstrapClient).GetMethod(name, BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(Client, args); } catch (TargetInvocationException e) when (e.InnerException is not null) { System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(e.InnerException).Throw(); throw; } }
    public async Task<MobileChanyuanLearningRequest> Read(ushort op)
    {
        using var timeout=new CancellationTokenSource(3000);
        var p=await FrameCodec.ReadAsync(_peer.GetStream(),timeout.Token)??throw new IOException("closed");
        if(p.Opcode!=op)throw new Exception("unexpected opcode"+p.Opcode);
        return WireJson.Decode<MobileChanyuanLearningRequest>(p.Payload);
    }
    public bool Reply(MobileChanyuanLearningReply reply)=>(bool)Call("TryReceiveChanyuanControl",new Wire(2434,WireJson.Encode(reply)))!;
    public ValueTask DisposeAsync(){Client.Dispose();_peer.Dispose();_listener.Stop();return ValueTask.CompletedTask;}
}

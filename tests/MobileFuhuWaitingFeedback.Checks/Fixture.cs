namespace Jianxia2.Client.Networking.MobileBootstrap;

// Local controlled prerequisites, not a production authenticated facade.
// Actual FuhuTiming file, RequireCombatTarget/AddCombatEvent and ordinary objects are used.
public sealed partial class MobileBootstrapClient : IDisposable
{
    public bool Capability { get; set; } = true;
    public bool Living { get; set; } = true;
    public bool Learned { get; set; } = true;
    public bool StopEnabled { get; set; }
    private bool CanUseCombatPractice => Capability;
    private bool CanUseCombatFuhu => Capability;
    private bool CanMutateLivingHero => Living;
    private bool CanUseCombatFuhuStop => StopEnabled;
    private bool OwnsCombatSkill(int skill) => skill == 46 && Learned;
    public long Now { get; set; } = 1000;
    private readonly Func<long> _milliseconds;
    private int _combatPendingRoot = 46;
    private uint _combatPendingDisplay = 11046, _combatPendingSerial = 7;
    private ulong _combatInstance = 55;
    private New_OrdinaryObject? _combatTarget;
    private long _combatEventSequence;
    private readonly List<MobileCombatPracticeEvent> _combatEvents = [];
    public ObjGuid HeroGuid => ObjGuid.Create(101,11);
    public long ScopeEpoch => 17;
    public InstGuid Map => InstGuid.Create(1,8,0);
    public New_OrdinaryRenderScope OrdinaryScope { get; }
    public uint Pending => _combatPendingSerial;
    public ulong Instance => _combatInstance;
    public New_OrdinaryObject? Target => _combatTarget;
    public IReadOnlyList<MobileCombatPracticeEvent> Events => _combatEvents;
    public MobileBootstrapClient()
    {
        _milliseconds=()=>Now;EnableCombatFuhuTiming=true;_combatFuhuTimingAccepted=true;
        var defs=MobileOrdinaryDefinitions.ForMap(8,true,includeLearningNpc:true,includeCombatNpc:true,includeCombatDensity:true);
        OrdinaryScope=new(HeroGuid,Map,defs.Count,OrdinaryAdmissionPolicy.CanonicalCreatureV1,crossMapEntries:true,allowCombatNpc:true,allowCombatDensity:true);
        CreateOrRefresh(28732);_combatTarget=Find(28732);
    }
    public MobileSpellStage Stage(ushort opcode) => new(HeroGuid,default,new(1,0,0),Instance,11046,1,Find(28732).Guid,default,Pending,0,MobileFuhuTiming.Stage(opcode,0).AnimationTimeMs,0,1);
    public void ReceiveStage(ushort opcode,MobileSpellStage? stage=null) => ReceiveFuhuTimingStage(MobileWorldCodec.EncodeSpellStage(opcode,stage??Stage(opcode)));
    public void Terminal(bool saved=true) => ObserveFuhuTimingTerminal(new(){Enabled=true,Saved=saved,Combat=new(){Saved=saved,PendingCastId=""}});
    // Actual cleanup method only; does not claim a full197/retire dispatch.
    public void ClearTiming() => ClearFuhuTiming();
    public void Dispose() => OrdinaryScope.Retire();
    public New_OrdinaryObject Find(uint uid) => OrdinaryScope.Registry.FindController(ObjGuid.Create(uid,10)) ?? throw new InvalidOperationException("missing target");
    public void CreateOrRefresh(uint uid)
    {
        var d=MobileOrdinaryDefinitions.ForMap(8,true,includeLearningNpc:true,includeCombatNpc:true,includeCombatDensity:true).Single(x=>x.SpawnId==uid);
        var body=new CreatureCreateBody();
        body.Locatable.InstanceGuidConsumedDiscarded=Map;body.Locatable.ModelId=d.ModelId;
        body.Locatable.LifeTimeMilliseconds=-1;body.Locatable.Position=new(d.X,d.Y,d.Z);
        body.Locatable.Direction=d.HeadingDegrees switch {0=>new(0,0,1),90=>new(1,0,0),180=>new(0,0,-1),270=>new(-1,0,0),_=>throw new InvalidOperationException("heading")};
        body.Unit.CharPrototypeId=d.PrototypeId;body.Creature.SpawnId=d.SpawnId;body.Creature.NameOverride=d.Name;
        body.Values32[4]=9;body.Values32[23]=d.LeftWeapon;body.Values32[24]=d.RightWeapon;
        body.Values64[3]=144;body.Values64[4]=144;
        OrdinaryScope.Receive(MobileWorldCodec.EncodeCreateObject(new(ObjGuid.Create(uid,10),body),HeroGuid));
    }
    public void Remove(uint uid) => OrdinaryScope.Receive(MobileWorldCodec.EncodeRemoveObject(ObjGuid.Create(uid,10)));
}

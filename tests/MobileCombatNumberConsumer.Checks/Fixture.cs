namespace Jianxia2.Client.Networking.MobileBootstrap;

// This local partial has NO production client ctor/transport/auth session.
// Feature/admission booleans below are controlled local test preconditions.
// They are not trusted/authentication fields of a real client. No reflection.
public sealed partial class MobileBootstrapClient : IDisposable
{
    public bool BoundaryEnabled { get; set; } = true;
    public bool LivingPrecondition { get; set; } = true;
    public bool CanUseCombatPractice => BoundaryEnabled;
    private bool CanMutateLivingHero => LivingPrecondition;
    private bool EnableEquipmentCombat => false;
    private bool EnableGsNpcHealthV2 => false;
    private bool EnableCombatDensity => true;
    private bool _combatDensityAccepted => true; // local fixture option, not auth
    private bool EnableCombatField => false;
    private bool _combatFieldAccepted => false;
    private bool EnableCombatSecond => false;
    private bool _combatSecondAccepted => false;
    private bool EnableCombatFuhu => false;
    private bool _combatFuhuAccepted => false;
    private bool EnableCombatWenshu => true;
    private bool _combatWenshuAccepted => true;
    private bool EnableCombatWeituo => true;
    private bool _combatWeituoAccepted => true;
    private bool EnableCombatDaxumi => true;
    private bool _combatDaxumiAccepted => true;
    private bool CanUseCombatSecond => false;
    private bool CanUseCombatFuhu => false;
    private bool CanUseCombatWenshu => BoundaryEnabled;
    private bool CanUseCombatWeituo => BoundaryEnabled;
    private bool CanUseCombatDaxumi => BoundaryEnabled;
    private bool CanUseCombatBasicAttack => false;
    private bool CanUseCombatFuhuTiming => false;
    private bool CanUseCombatLuohanTiming => false;
    private bool CanUseCombatJiayeTiming => false;
    private bool CanUseCombatRetaliation => false;
    private bool EnableCombatRevive => false;
    private bool _combatReviveAccepted => false;
    private bool AwaitingPracticeStop => false;

    private int _combatPendingRoot;
    private uint _combatSerial, _combatPendingSerial, _combatPendingDisplay;
    private ulong _combatInstance;
    private New_OrdinaryObject? _combatTarget;
    private readonly Queue<(OrdinaryCombatMissileImpact Item,New_OrdinaryObject Target,object Creation)> _combatMissileImpacts = [];
    private long _combatImpactOrdinal, _combatEventSequence;
    private bool _combatImpactTerminal, _combatWenshuCastConfirmed, _combatHasSpeed;
    private readonly Dictionary<uint,(New_OrdinaryObject Target,long Generation)> _combatRebuildTargets = [];
    private readonly List<MobileCombatPracticeEvent> _combatEvents = [];
    private readonly List<MobileCombatRetaliationEvent> _combatRetaliationEvents = [];
    private string? _combatPending = null;
    private OrdinaryCombatState? _combatLesson;
    private MobileCombatPracticeLoadState _combatState;
    private string _combatError = "";
    private CancellationTokenSource _combatCancellation = new();
    private readonly Dictionary<string,ushort> _pending = [];
    private sealed class Deadline { public void Complete(string id) => throw Outside("control deadline"); }
    private readonly Deadline _controlDeadline = new();

    private uint _selectingCharacter => 101;
    public ObjGuid HeroGuid => ObjGuid.Create(_selectingCharacter,11);
    public long ScopeEpoch => 17;
    public InstGuid Map => InstGuid.Create(1,8,0);
    public PlayerEnterMap? EnteredMap => new(HeroGuid,Map,default,default);
    public New_OrdinaryRenderScope OrdinaryScope { get; }
    // Public immutable value constructors only. This is controlled presentation input,
    // not a production Hero82/authenticated facade or actor publication.
    public MobileBootstrapSnapshot Presentation { get; }
    public bool HealthWorldCurrent { get; set; } = true;
    private bool WorldOwnerCurrent => HealthWorldCurrent;
    private bool EnableOrdinaryCreature => true;
    public MobileBootstrapPhase Phase { get; set; } = MobileBootstrapPhase.InMap;
    // The complete NumberAdmission file also contains a remote overload. It is
    // compiled unchanged but never exercised; accidental remote entry must fail.
    public IReadOnlyList<MobileRemoteCombatEvent> RemoteCombatEvents => throw Outside("remote numbers");
    public bool CurrentRemoteCombatEvent(MobileRemoteCombatEvent receipt) => throw Outside("remote numbers");
    private static Exception Outside(string name) => new NotSupportedException("fixture_outside_scope:"+name);

    // These are ancillary observers, not validators providing successful authority.
    // Unsupported payloads fail instead of being treated as validated.
    public List<string> ObserverCalls { get; } = [];
    private void ValidateCombatDaxumiWindow(OrdinaryCombatState s) { if(s.DaxumiAvailableUntilUnixMs!=0)throw Outside("Daxumi window outside controlled consumed grant"); }
    private void ValidateBasicAttackState(OrdinaryCombatState s) { if(s.BasicAttack is not null)throw Outside("basic state"); }
    private void ValidateEquipmentInspection(OrdinaryCombatState s) { if(s.EquipmentInspection is not null)throw Outside("equipment inspection"); }
    private void ObserveCombatPracticeCooldown(OrdinaryCombatState s) => ObserverCalls.Add(nameof(ObserveCombatPracticeCooldown));
    private void ObserveCombatDaxumiWindow(OrdinaryCombatState s) => ObserverCalls.Add(nameof(ObserveCombatDaxumiWindow));
    private void ObserveFuhuTimingTerminal(OrdinaryCombatState s) => ObserverCalls.Add(nameof(ObserveFuhuTimingTerminal));
    private void ObserveLuohanTimingTerminal(OrdinaryCombatState s) => ObserverCalls.Add(nameof(ObserveLuohanTimingTerminal));
    private void ObserveJiayeTimingTerminal(OrdinaryCombatState s) => ObserverCalls.Add(nameof(ObserveJiayeTimingTerminal));
    private void ObserveBasicAttackState(OrdinaryCombatState s) => ObserverCalls.Add(nameof(ObserveBasicAttackState));
    private void ObserveBasicAttackTerminal(OrdinaryCombatState s) => ObserverCalls.Add(nameof(ObserveBasicAttackTerminal));
    private void ClearPracticeStopRoot() => ObserverCalls.Add(nameof(ClearPracticeStopRoot));
    private void DismissEquipmentInspection() => ObserverCalls.Add(nameof(DismissEquipmentInspection));
    private void ClearCombatPracticeCooldown() => ObserverCalls.Add(nameof(ClearCombatPracticeCooldown));
    private void ClearCombatDaxumiWindow() => ObserverCalls.Add(nameof(ClearCombatDaxumiWindow));
    private void ClearFuhuTiming() => ObserverCalls.Add(nameof(ClearFuhuTiming));
    private void ClearLuohanTiming() => ObserverCalls.Add(nameof(ClearLuohanTiming));
    private void ClearJiayeTiming() => ObserverCalls.Add(nameof(ClearJiayeTiming));
    private void RetireBasicAttack() => ObserverCalls.Add(nameof(RetireBasicAttack));
    private void RetireLethalRetaliation() => ObserverCalls.Add(nameof(RetireLethalRetaliation));
    private void CaptureAcceptedPracticeStop() => ObserverCalls.Add(nameof(CaptureAcceptedPracticeStop));
    private bool ConsumeBasicAttackRejection(MobileSpellCastResponse response) { if(_combatPendingRoot==1)throw Outside("basic rejection");return false; }
    private bool ConsumeDeadCombatFrame(MobilePacket packet) { if(EnableCombatRevive)throw Outside("dead-frame");return false; }
    private void ReceiveBasicAttackStage(MobilePacket packet) => throw Outside("basic stage");
    private void ReceiveLuohanTimingStage(MobilePacket packet) => throw Outside("luohan stage");
    private void ReceiveJiayeTimingStage(MobilePacket packet) => throw Outside("jiaye stage");
    private void ReceiveFuhuTimingStage(MobilePacket packet) => throw Outside("fuhu stage");
    private void ReceiveBasicAttackHurt(MobileUnitHurt value) => throw Outside("basic hurt");
    private void AdmitBasicAttackImpact(OrdinaryCombatState state,OrdinaryCombatMissileImpactBatch batch) => throw Outside("basic impact");
    private bool IsConfiguredBasicTarget(ObjGuid guid) => throw Outside("configured target");
    private void RecordMobileRetaliation(MobileCombatRetaliationEvent value) => throw Outside("retaliation");
    private int _fuhuTimingStage => throw Outside("fuhu timing");
    private int _luohanTimingStage => throw Outside("luohan timing");
    private int _jiayeTimingStage => throw Outside("jiaye timing");
    private bool _luohanTimingReceivedHurt { set => throw Outside("luohan hurt"); }
    private bool _jiayeTimingReceivedHurt { set => throw Outside("jiaye hurt"); }

    // Actual Shared JSON decoding, but not the production full control ingress:
    // no claim about request IDs, capability auth, network or Pump.
    private T ReadControl<T>(Jianxia2.Shared.Packet packet) where T:Versioned => packet.Json<T>();
    public void Changed(OrdinaryCombatState state) => ReceiveChangedExcerpt(new(OrdinaryCombatOp.Changed,WireJson.Encode(state)));
    public void World(MobilePacket packet) => ReceiveCombatPracticeWorld(packet);
    public void RetireLocal() => RetireCombatPractice();
    public void HealthWorld(MobilePacket packet) => ReceiveCreatureHealthExcerpt(packet);
    public void Dispose() { _combatCancellation.Dispose(); OrdinaryScope.Retire(); }

    public IReadOnlyList<MobileCombatPracticeEvent> Events => _combatEvents;
    public uint Pending => _combatPendingSerial;
    public uint Issued => _combatSerial;
    public ulong Instance => _combatInstance;
    public uint Display => _combatPendingDisplay;
    public bool Confirmed => _combatWenshuCastConfirmed;
    public bool Terminal => _combatImpactTerminal;
    public long Ordinal => _combatImpactOrdinal;
    public int Queued => _combatMissileImpacts.Count;
    public New_OrdinaryObject? Target => _combatTarget;
    public OrdinaryCombatState Lesson => _combatLesson ?? throw Outside("no lesson");
    public string Error => _combatError;
    public bool Retired => _combatPendingSerial==0 && _combatInstance==0 && _combatTarget is null &&
        _combatPendingRoot==0 && _combatPendingDisplay==0 && _combatMissileImpacts.Count==0 &&
        _combatImpactOrdinal==0 && !_combatImpactTerminal && !_combatWenshuCastConfirmed &&
        _combatLesson is null && _combatEvents.Count==0 && _combatState==MobileCombatPracticeLoadState.Unknown;
    public New_OrdinaryObject Find(uint uid) => OrdinaryScope.Registry.FindController(ObjGuid.Create(uid,10)) ?? throw Outside("missing target");

    public MobileBootstrapClient(int root)
    {
        Presentation = new(null, true, new MobileHeroPresentation(HeroGuid, Map, default, 900, "controlled hero projection", 9, 100, 100, 0, false),
            new Dictionary<ObjGuid,MobileNpcPresentation>());
        var definitions=MobileOrdinaryDefinitions.ForMap(8,true,includeLearningNpc:true,includeCombatNpc:true,includeCombatDensity:true);
        OrdinaryScope=new(HeroGuid,Map,definitions.Count,OrdinaryAdmissionPolicy.CanonicalCreatureV1,
            crossMapEntries:true,allowCombatNpc:true,allowCombatDensity:true);
        CreateOrRefresh(28732); CreateOrRefresh(28733);
        BeginControlledCast(root,7);
    }
    // Local state input, not a public cast, authenticated acceptance or learning.
    public void BeginControlledCast(int root,uint serial)
    {
        if(root is not (38 or 39 or 41)||serial<=_combatSerial||Queued!=0)throw Outside("fixture cast setup");
        _combatPendingRoot=root; _combatSerial=_combatPendingSerial=serial;
        _combatPendingDisplay=root switch {38=>11072u,39=>11073u,41=>11075u,_=>throw Outside("root")};
        _combatTarget=Find(28732);_combatInstance=0;_combatWenshuCastConfirmed=false;
        _combatImpactOrdinal=0;_combatImpactTerminal=false;_combatState=MobileCombatPracticeLoadState.Ready;_combatError="";
        _combatLesson=State("pending"); ValidateCombatLesson(_combatLesson);BindCombatRebuildTarget(_combatLesson);
    }
    public OrdinaryCombatState State(string pending="pending") => new() {
        CharacterId=_selectingCharacter,Generation=3,MovementSession="fixture-session",ActorRevision=4,PlayerRevision=5,
        Enabled=true,Saved=true,DaxumiAvailableUntilUnixMs=0,PolicyId="new-mobile-l2-practice-gs35-v1",CombatNamespace="new-mobile-practice/gs35-v1",
        Learned=[new(35,1,1),new(38,1,1),new(39,1,1),new(41,1,1)],
        TargetCreationGeneration=11,Targets=[new(28732,11),new(28733,12)],
        Combat=new() { CharacterId=_selectingCharacter,Generation=3,SkillId=35,SkillLevel=1,Gas=8,MaxGas=10,PendingCastId=pending,Enabled=true,Saved=true,ServerTimeMs=2000 }
    };
    public OrdinaryCombatMissileImpact Item(uint uid=28732,long ordinal=1) =>
        new(101,12,ordinal,uid,uid==28732?11:12,7,137,2);
    public OrdinaryCombatState Batch(params OrdinaryCombatMissileImpact[] items) => State() with {
        MissileImpacts=new(Pending,Instance,3,"fixture-session",Display,items)
    };
    public MobileSpellStage Stage() => new(HeroGuid,default,new(1,0,0),Instance,Display,1,Find(28732).Guid,default,Pending,0,0,0,1);
    public void Accept() => World(MobileWorldCodec.EncodeSpellCastResponse(new(Pending,55,0)));
    public void CastStage() => World(MobileWorldCodec.EncodeSpellStage(195,Stage()));
    public void Confirm() { Accept(); CastStage(); }
    public MobileUnitHurt Hurt(OrdinaryCombatMissileImpact item) => new(ObjGuid.Create(item.TargetUid,10),HeroGuid,item.AttackResult,item.Damage,item.FinalHp,Display);
    public void Hit(OrdinaryCombatMissileImpact item) => World(MobileWorldCodec.EncodeUnitHurt(Hurt(item)));
    public void CreateOrRefresh(uint uid)
    {
        var d=MobileOrdinaryDefinitions.ForMap(8,true,includeLearningNpc:true,includeCombatNpc:true,includeCombatDensity:true).Single(x=>x.SpawnId==uid);
        var body=new CreatureCreateBody();
        body.Locatable.InstanceGuidConsumedDiscarded=Map;body.Locatable.ModelId=d.ModelId;
        body.Locatable.LifeTimeMilliseconds=-1;body.Locatable.Position=new(d.X,d.Y,d.Z);
        body.Locatable.Direction=d.HeadingDegrees switch {0=>new(0,0,1),90=>new(1,0,0),180=>new(0,0,-1),270=>new(-1,0,0),_=>throw Outside("heading")};
        body.Unit.CharPrototypeId=d.PrototypeId;body.Creature.SpawnId=d.SpawnId;body.Creature.NameOverride=d.Name;
        body.Values32[4]=9;body.Values32[23]=d.LeftWeapon;body.Values32[24]=d.RightWeapon;
        body.Values64[3]=144;body.Values64[4]=144;
        OrdinaryScope.Receive(MobileWorldCodec.EncodeCreateObject(new(ObjGuid.Create(uid,10),body),HeroGuid));
    }
    public void Remove(uint uid) => OrdinaryScope.Receive(MobileWorldCodec.EncodeRemoveObject(ObjGuid.Create(uid,10)));
}


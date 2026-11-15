using System.Text.Json.Serialization;
namespace Jianxia2.Shared;

// NEW local practice lesson. Combat ownership is intentionally separate from
// BusinessActorState.Skills, which is the original life-skill adapter.
public static class OrdinaryCombatContract
{
    public const string Policy="new-ordinary-gs35-training-v1", Namespace="new-local-training/gs35-v1", Contact="martial-teacher";
    public const int LearningTokenBytes=32, TokenHexLength=64, MovementSessionHexLength=32, SkillId=35, SkillLevel=1;
}
public static class OrdinaryCombatOp
{
    public const ushort StateRequest=2430,State=2431,Open=2432,Learn=2433,Reply=2434,Changed=2435,Supply=2436,Rebuild=2437;
}
public record OrdinaryCombatOpenRequest:Versioned
{
    // Omitted means the original GS35 lesson. Only explicit36 selects the NEW second lesson.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public int? LessonSkillId{get;init;}
    [JsonRequired] public int Generation{get;init;}
    [JsonRequired] public string MovementSession{get;init;}="";
    [JsonRequired] public long PositionRevision{get;init;}
}
public sealed record OrdinaryCombatLearnRequest:OrdinaryCombatOpenRequest
{
    [JsonRequired] public string LearningToken{get;init;}="";
    [JsonRequired] public long ExpectedActorRevision{get;init;}
    [JsonRequired] public long ExpectedPlayerRevision{get;init;}
}
// Explicit NEW mobile practice supply, using a fresh teacher contact token.
public sealed record OrdinaryCombatSupplyRequest:OrdinaryCombatOpenRequest
{
    [JsonRequired] public string LearningToken{get;init;}="";
    [JsonRequired] public long ExpectedActorRevision{get;init;}
    [JsonRequired] public long ExpectedPlayerRevision{get;init;}
}
// Explicit NEW replacement of the currently known, dead practice target.
public sealed record OrdinaryCombatTargetState(uint TargetUid,long CreationGeneration);
public sealed record OrdinaryCombatRebuildRequest:Versioned
{
    [JsonRequired] public int Generation{get;init;}
    [JsonRequired] public string MovementSession{get;init;}="";
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public uint? TargetUid{get;init;}
    [JsonRequired] public long TargetCreationGeneration{get;init;}
}
// NEW transient authorization: only a Changed(2435), never a replayable State/Reply.
public sealed record OrdinaryCombatMissileImpact(long MissileIdentity,long ActualFrame,long Ordinal,uint TargetUid,long TargetCreationGeneration,long Damage,long FinalHp,int AttackResult);
public sealed record OrdinaryCombatMissileImpactBatch(uint CastSerial,ulong CastInstance,int Generation,string MovementSession,uint DisplaySkillId,IReadOnlyList<OrdinaryCombatMissileImpact> Items);
public sealed record OrdinaryBasicAttackState
{
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public MobileNpcHealthDomainV2? NpcHealthDomainV2{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? ConfiguredPopulationDigest{get;init;}
    public string PolicyId{get;init;}="";
    public bool Innate{get;init;}
    public bool Available{get;init;}
    public long Revision{get;init;}
    public long ServerTimeMs{get;init;}
    public long NextCastSequence{get;init;}
    public string PendingCastId{get;init;}="";
    public long CooldownUntilMs{get;init;}
    public long OccupiedUntilMs{get;init;}
    public string Status{get;init;}="";
}
public sealed record OrdinaryCombatState:Versioned
{
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public Ordinary35UpgradeView? Upgrade35{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public Ordinary36UpgradeView? Upgrade36{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public MobileEquipmentInspection? EquipmentInspection{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public OrdinaryBasicAttackState? BasicAttack{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public int? OfferedSkillId{get;init;}
    // NEW server-authoritative, live-scope-only resolved38 chain window.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public long? DaxumiAvailableUntilUnixMs{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public OrdinaryCombatMissileImpactBatch? MissileImpacts{get;init;}
    public uint CharacterId{get;init;}
    public int Generation{get;init;}
    public long ActorRevision{get;init;}
    public long PlayerRevision{get;init;}
    public bool Enabled{get;init;}
    public bool Saved{get;init;}
    public bool CanLearn{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public long? TargetCreationGeneration{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public IReadOnlyList<OrdinaryCombatTargetState>? Targets{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public bool CanSupply{get;init;}
    public string Code{get;init;}="";
    public string PolicyId{get;init;}="";
    public string CombatNamespace{get;init;}="";
    public string Provenance{get;init;}="";
    public string ContactKey{get;init;}="martial-teacher";
    public string LearningToken{get;init;}="";
    public long ContactExpiresUnixMs{get;init;}
    public string MovementSession{get;init;}="";
    public long PositionRevision{get;init;}
    public IReadOnlyList<CombatLearnedSkill> Learned{get;init;}=[];
    public ActiveSkillState? Combat{get;init;}
}
public sealed record OrdinaryCombatReply:Versioned
{
    public ushort RequestOpcode{get;init;}
    public bool Accepted{get;init;}
    public bool Saved{get;init;}
    public bool WasReplay{get;init;}
    public string Code{get;init;}="";
    public OrdinaryCombatState? State{get;init;}
}

// NEW finite paid local lesson, not the original Route4 teacher path.

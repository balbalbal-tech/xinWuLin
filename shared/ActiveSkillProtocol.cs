using System.Text.Json.Serialization;
namespace Jianxia2.Shared;

// NEW authenticated host protocol, not original GS wire. Client supplies intent
// and concurrency fences only; never HP, damage, gas, random draws or deadlines.
public static class ActiveSkillOp
{
    public const ushort StateRequest=2140,State=2141,Cast=2142,Reply=2143,Changed=2144;
}
public sealed record OwnedRabbitTargetRef(string PolicyId,string Kind,uint CharacterId,int CharacterGeneration,
    long Admission279Revision,int LocalId,int TargetGeneration,int GsMap,int ClientMap);

public sealed record ActiveSkillCastRequest:Versioned
{
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public PracticeTargetRef? PracticeTarget{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public OwnedRabbitTargetRef? RabbitTarget{get;init;}
    // Preserve historical QA intent hashes when these optional ordinary fences
    // were absent. Real ordinary casts must provide both through host admission.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? MovementSession{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public long PositionRevision{get;init;}
    [JsonRequired] public long CastSequence{get;init;}
    [JsonRequired] public long ExpectedRevision{get;init;}
    [JsonRequired] public int CasterGeneration{get;init;}
    [JsonRequired] public long TargetId{get;init;}
    [JsonRequired] public int TargetGeneration{get;init;}
    [JsonRequired] public long TargetRevision{get;init;}
    [JsonRequired] public int SkillId{get;init;}
    [JsonRequired] public int SkillLevel{get;init;}
}
// Read-only current snapshot projection; never cast authorization or persisted history.
public sealed record ActiveSkillRootRangeHint(int TargetKind,int TargetIndex,int SkillId,int SkillLevel,int UseRange,bool InRange);
public sealed record ActiveSkillTarget(long EntityId,int Generation,long Revision,int ModelResource,
    int Hp,int MaxHp,string Lifecycle,Vec3 Position,int FetterCount,int StateFlags,long FetterDeadlineMs)
{
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public PracticeTargetRef? PracticeTarget{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public OwnedRabbitTargetRef? RabbitTarget{get;init;}
}

// A Damage event is the sole numerical HP result. Hurt is a distinct cue with
// the SAME result, never an additional subtraction. Death requires terminal HP0.
// State/Historical replay is reconciliation; consumers deduplicate EventId and
// require an admitted live Cast before playing its later effects.
public sealed record ActiveSkillEvent(long EventId,string CastId,string Kind,
    int RootSkillId,int StageSkillId,int SkillLevel,int SourcePresentationId,
    uint CasterId,int CasterGeneration,long TargetId,int TargetGeneration,
    long Revision,string Lifecycle,long ServerTimeMs,
    int Damage,int HpBefore,int HpAfter,int GasBefore,int GasAfter,
    int FetterCount,int StateFlags,long FetterDeadlineMs,string CompatibilityPolicy)
{
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public PracticeTargetRef? PracticeTarget{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public OwnedRabbitTargetRef? RabbitTarget{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public long PlayerRevision{get;init;}
    public string ImpactId { get; init; } = "";
    public int StageSlot { get; init; }
    public string TerminalReason { get; init; } = "";
}

public sealed record ActiveSkillState:Versioned
{
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public IReadOnlyList<ActiveSkillRootRangeHint>? RootRanges{get;init;}

    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public IReadOnlyList<OrdinaryDummyRenewalView>? DummyRenewals{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public IReadOnlyList<OrdinaryGasRecoveryView>? GasRecoveries{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public OrdinaryEarlyGasRecoveryView? EarlyGasRecovery{get;init;}
    // Absent retains the v1 singleton SkillId/SkillLevel contract.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public IReadOnlyList<CombatLearnedSkill>? LearnedSkills{get;init;}
    public string MovementSession{get;init;}="";
    public long PositionRevision{get;init;}
    public uint CharacterId{get;init;}
    public int Generation{get;init;}
    public long Revision{get;init;}
    public long PlayerRevision{get;init;}
    public bool Enabled{get;init;}
    public bool IsolatedQaProfile{get;init;}
    public bool Saved{get;init;}
    public string Code{get;init;}="";
    public string CompatibilityPolicy{get;init;}="";
    public string Provenance{get;init;}="";
    public int Hp{get;init;}
    public int MaxHp{get;init;}
    public int? Gas{get;init;}
    public int? MaxGas{get;init;}
    public int SkillId{get;init;}
    public int SkillLevel{get;init;}
    public Vec3 CasterPosition{get;init;}=new();
    public long NextCastSequence{get;init;}
    public long CooldownUntilMs{get;init;}
    public long ServerTimeMs{get;init;}
    public string PendingCastId{get;init;}="";
    public long PendingImpactAtMs{get;init;}
    public long LastEventId{get;init;}
    public ActiveSkillTarget? Target{get;init;}
    public IReadOnlyList<ActiveSkillTarget> RabbitTargets{get;init;}=[];
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public IReadOnlyList<ActiveSkillTarget>? PracticeTargets{get;init;}
    public IReadOnlyList<ActiveSkillEvent> Events{get;init;}=[];
}
public sealed record ActiveSkillReply:Versioned
{
    public ushort RequestOpcode{get;init;}
    public bool Accepted{get;init;}
    public bool Saved{get;init;}
    public bool WasReplay{get;init;}
    public string Code{get;init;}="";
    public ActiveSkillState? State{get;init;}
    public IReadOnlyList<ActiveSkillEvent> Events{get;init;}=[];
}

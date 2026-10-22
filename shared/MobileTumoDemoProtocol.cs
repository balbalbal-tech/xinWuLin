namespace Jianxia2.Shared;

// NEW isolated action demonstration. 2960/2961 are explicit application-control
// messages, not recovered original packets. The cast path uses original187/188
// and193/194/195/197 layouts; this capability never authorizes176 or a skill book.
public static class MobileTumoDemoContract
{
    public const string RuntimeMode="new-mobile-tumo-demo-25-8-v1";
    public const string PolicyId="new-tumo-gs2359-mobile1038-action-demo-v1";
    public const int SourceSkillId=2359,DisplaySkillId=1038,Level=1,ManaCost=1;
    public const uint TargetUid=28732;
    public const uint ChantMilliseconds=0,ChannelMilliseconds=666,CastMilliseconds=266;
    // NEW server scheduling, with the final68ms retained to cover the original
    // serialized1s clip. This is not an original GS frame-to-millisecond result.
    public const int NormalStopMilliseconds=1000;
}
public static class MobileTumoDemoOp
{
    public const ushort StateRequest=2960,State=2961;
}
public sealed record MobileTumoDemoState:Versioned
{
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)] public RegisteredTargetRef[]? RegisteredTargets {get;init;}

    public string PolicyId{get;init;}="";
    public int ActionCatalogVersion{get;init;}
    public MobileBladeActionDefinition[] Definitions{get;init;}=[];
    public string PendingDefinitionId{get;init;}="";
    public bool Enabled{get;init;}
    public bool Saved{get;init;}
    public uint CharacterId{get;init;}
    public int Generation{get;init;}
    public string MovementSession{get;init;}="";
    public long PositionRevision{get;init;}
    public long PlayerRevision{get;init;}
    public long Revision{get;init;}
    public long StateSequence{get;init;}
    public long ServerTimeMs{get;init;}
    public int MapId{get;init;}
    // Legacy v1 scalar fields are zero in v2; only Definitions grants skill identity.
    public int SourceSkillId{get;init;}
    public int DisplaySkillId{get;init;}
    public int Level{get;init;}
    public int ManaCost{get;init;}
    // Read-only qualification projected from HP's one authoritative inventory.
    public MobileTumoWeaponState? Weapon{get;init;}
    // Only the separately negotiated Field29 profile uses this bounded current-known directory.
    public MobileBladeRootFieldTarget[]? Targets{get;init;}
    // Exact negotiated endurance policy; null in every previously sealed mode.
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public MobileBladeTargetHealthPolicy? TargetHealth{get;init;}
    // Only catalog10 root worlds confirm this exact NEW fresh grant. Demo22 omits it.
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public MobileDachengPassiveGrant? DachengPassive{get;init;}
    // Root catalog12: fixed definition order, derived from accepted receipts.
    // The same ServerTimeMs is used for every row; Demo22 omits both fields.
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public MobileBladeCooldownState[]? Cooldowns{get;init;}
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public bool? CooldownClockValid{get;init;}
    // Root catalog13: committed independent test Gas, never inferred from MP.
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public MobileBladeGasState? Gas{get;init;}
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public MobileAggregatedQiView? AggregatedQi{get;init;}
    // Exact optional capability; legacy catalog18 servers omit it.
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public MobileBladeGasSupplyPolicy? GasSupplyPolicy{get;init;}
    // Independently negotiated innate action; never part of the thirteen-item K catalog.
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public MobileBladeBasicAttackState? BasicAttack{get;init;}
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public MobileBladeBladeBasicAttackState? BladeBasicAttack{get;init;}
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public MobileBladeGloveBasicAttackState? GloveBasicAttack{get;init;}
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public MobileBladeStaffBasicAttackState? StaffBasicAttack{get;init;}
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public MobileSelfSupportState? SelfSupport{get;init;}
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public MobileWuxiangState? Wuxiang { get; init; }
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public MobileChanyuanLearningState? Chanyuan { get; init; }
    public uint TargetUid{get;init;}
    public bool TargetKnown{get;init;}
    public long TargetCreationGeneration{get;init;}
    public bool Available{get;init;}
    public string Status{get;init;}="";
    public string Code{get;init;}="";
    public long NextCastSequence{get;init;}
    public uint PendingCastSerial{get;init;}
    public ulong PendingCastInstance{get;init;}
    // Only the independently negotiated root-combat producer emits this once,
    // immediately before its single176. Queries and later snapshots leave null.
    public MobileBladeRootImpactWitness? RootImpact{get;init;}
}

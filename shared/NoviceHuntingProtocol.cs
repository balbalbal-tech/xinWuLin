namespace Jianxia2.Shared;
public static class NoviceHuntingOp { public const ushort StateRequest=2160,Attack=2161,Pickup=2162,Reply=2163,Changed=2164; }
public sealed record NoviceHuntingAttackRequest:Versioned { public string Session {get;init;}=""; public long ExpectedRevision {get;init;} public int TargetId {get;init;} public int TargetGeneration {get;init;} }
public sealed record NoviceHuntingTarget(int TargetId,int Generation,string Name,int GsMap,int ClientMap,Vec3 Position,int Hp,int MaxHp,bool LootAvailable,bool PickedUp)
{ [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)] public PracticeTargetRef? PracticeTarget{get;init;} }
public sealed record NoviceHuntingState {
 [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)] public OrdinaryPracticeState? Practice {get;init;}
 public uint CharacterId {get;init;} public int CharacterGeneration {get;init;} public long Revision {get;init;} public long PositionRevision {get;init;}
 public string MovementSession {get;init;}=""; public string Session {get;init;}=""; public long SessionExpiresUnixMs {get;init;}
 public string DamagePolicyId {get;init;}=""; public long CombatPromotionRevision {get;init;} public long Admission279Revision {get;init;}
 public string PolicyId {get;init;}=""; public string SourceCatalogSha256 {get;init;}=""; public bool Adopted {get;init;} public bool QuestAccepted {get;init;} public bool QuestCompleted {get;init;}
 public int AttackDamage {get;init;} public int AttackCooldownMs {get;init;} public double AttackRange {get;init;} public long ServerUnixMs {get;init;} public long NextAttackUnixMs {get;init;}
 public IReadOnlyList<NoviceHuntingTarget> Targets {get;init;}=[];
}
public sealed record NoviceHuntingRecovery(int Version,string PolicyId,OwnedRabbitTargetRef Target,long ExpectedPlayerRevision)
{ public const string ContractPolicy="new-novice279-basic-recovery-v2"; }
public sealed record NoviceHuntingReply:Versioned {
 [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)] public NoviceHuntingRecovery? Recovery {get;init;}
 public ushort RequestOpcode {get;init;} public bool Enabled {get;init;} public bool Accepted {get;init;} public bool Saved {get;init;} public bool WasReplay {get;init;} public string Code {get;init;}=""; public NoviceHuntingState? State {get;init;} }

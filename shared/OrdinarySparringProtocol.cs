using System.Text.Json.Serialization;
namespace Jianxia2.Shared;

// NEW standalone finite basic sparring. Not a rabbit/dummy skill authority.
public static class OrdinarySparringOp
{ public const ushort Read=2457,Begin=2458,Attack=2459,Reply=2460; }
public static class OrdinarySparringContract
{
 public const int Version=1,MaximumHits=5,TargetMaxHp=50,AttackDamage=10,CounterDamage=5,CooldownMs=700;
 public const double AttackRange=1.5;
 public const string Policy="new-ordinary-nonlethal-basic-sparring-v1";
}
public sealed record OrdinarySparringRequest:Versioned
{
 [JsonRequired] public int Generation{get;init;}
 [JsonRequired] public string MovementSession{get;init;}="";
 [JsonRequired] public long ExpectedActorRevision{get;init;}
 [JsonRequired] public long ExpectedPlayerRevision{get;init;}
 [JsonRequired] public long PositionRevision{get;init;}
 [JsonRequired] public string EncounterId{get;init;}="";
 [JsonRequired] public int ExpectedHitCount{get;init;}
}
public sealed record OrdinarySparringTarget(string EncounterId,int Generation,Vec3 Position,int Hp,int MaxHp);
public sealed record OrdinarySparringState
{
 [JsonRequired] public uint CharacterId{get;init;}
 [JsonRequired] public int Generation{get;init;}
 [JsonRequired] public long ActorRevision{get;init;}
 [JsonRequired] public long PlayerRevision{get;init;}
 [JsonRequired] public long PositionRevision{get;init;}
 [JsonRequired] public string MovementSession{get;init;}="";
 [JsonRequired] public int Version{get;init;}=OrdinarySparringContract.Version;
 [JsonRequired] public string PolicyId{get;init;}=OrdinarySparringContract.Policy;
 [JsonRequired] public bool Saved{get;init;}
 [JsonRequired] public bool Enrolled{get;init;}
 [JsonRequired] public bool Completed{get;init;}
 [JsonRequired] public bool CanBegin{get;init;}
 [JsonRequired] public bool CanAttack{get;init;}
 [JsonRequired] public string Code{get;init;}="";
 [JsonRequired] public int HitCount{get;init;}
 // Sum of authenticated healing receipts, not an independent HP authority.
 public int RecoveredHpTotal{get;init;}
 // Paired authenticated family totals. Both absent retain the legacy no-retaliation projection.
 [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public int? SparringCounterDamageTotal{get;init;}
 [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public int? RetaliationDamageTotal{get;init;}
 [JsonRequired] public OrdinaryLethalHealthProjection? LethalHealth{get;init;}
 [JsonRequired] public int PlayerHp{get;init;}
 [JsonRequired] public int PlayerMaxHp{get;init;}
 [JsonRequired] public long ServerUnixMs{get;init;}
 [JsonRequired] public long NextAttackUnixMs{get;init;}
 public OrdinarySparringTarget? Target{get;init;}
}
public sealed record OrdinarySparringReply:Versioned
{
 [JsonRequired] public ushort RequestOp{get;init;}
 [JsonRequired] public bool Accepted{get;init;}
 [JsonRequired] public bool Saved{get;init;}
 [JsonRequired] public bool WasReplay{get;init;}
 [JsonRequired] public string Code{get;init;}="";
 public OrdinarySparringState? State{get;init;}
}

// Current authenticated health projection only; never stored in legacy receipts.
// Null on the state means no lethal-training ledger. Every non-null member is required.
public sealed record OrdinaryLethalHealthProjection(
 [property:JsonRequired] int SparringDamageTotal,[property:JsonRequired] int RetaliationDamageTotal,
 [property:JsonRequired] int BandageRecoveredHpTotal,[property:JsonRequired] int LethalDamageTotal,
 [property:JsonRequired] int RevivedHpTotal,[property:JsonRequired] int LifeSequence)
{
 public bool MatchesHp(int hp)=>SparringDamageTotal is>=0 and<=20&&RetaliationDamageTotal is>=0 and<=320&&
  BandageRecoveredHpTotal is>=0 and<=2560&&LethalDamageTotal is>=0 and<=100&&RevivedHpTotal is>=0 and<=1&&
  LifeSequence==1+RevivedHpTotal&&(RevivedHpTotal==0||LethalDamageTotal>0&&hp>0)&&hp is>=0 and<=100&&
  hp==100L-SparringDamageTotal-RetaliationDamageTotal-LethalDamageTotal+BandageRecoveredHpTotal+RevivedHpTotal;
 public bool Follows(OrdinaryLethalHealthProjection? old)=>old is null||
  SparringDamageTotal>=old.SparringDamageTotal&&RetaliationDamageTotal>=old.RetaliationDamageTotal&&
  BandageRecoveredHpTotal>=old.BandageRecoveredHpTotal&&LethalDamageTotal>=old.LethalDamageTotal&&
  RevivedHpTotal>=old.RevivedHpTotal&&LifeSequence>=old.LifeSequence;
}

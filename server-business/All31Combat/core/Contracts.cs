using System.Security.Cryptography;
using System.Collections.Immutable;
using System.Text.Json;
using System.Text.Json.Serialization;
namespace XinWuLin.All31Combat;

public static class NewCombatPolicy
{
    public const string Id="NEW-all31-source-gated-fixed-combat-v1";
    public const int MaximumHp=100,Damage=25,CooldownMilliseconds=750,RespawnMilliseconds=30_000;
    public const int MaximumMutations=4096;
    public const long MaximumLogicalMilliseconds=315_360_000_000L; // NEW ten-year bound, not wall-clock time.
    public const double Range=1.5;
    public static string Hash<T>(T value)=>Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(value))).ToLowerInvariant();
}
// Entire pinned source identity, including both hash domains and all source flags.
public sealed record RuntimeMonsterObservation(MonsterRow Identity,long Generation,bool Alive);
public sealed record TargetState(MonsterRow Identity,long Generation,long Revision,int Hp,long? DiedAtMilliseconds);
public sealed record CombatSnapshot(string PolicyId,string InstanceId,uint MapId,uint RuntimeMapId,long MapEpoch,long Revision,
    string CharacterId,string RegistrySha256,string MapSubsetSha256,long LastAcceptedAttackAtMilliseconds,ImmutableArray<TargetState> Targets);
// This is the entire client attack shape. No HP, damage, owner position, role, kill or trusted flag.
public sealed record AttackIntent(long RequestSequence,uint MapId,long MapEpoch,long WorldRevision,uint EntityId,long Generation,long TargetRevision);
public sealed record HitSegment(uint MapId,long MapEpoch,double OwnerX,double OwnerZ,double TargetX,double TargetZ);
public interface IServerHitGeometry { bool Admits(HitSegment serverDerivedSegment); }
public interface IServerOrdinaryMovementGeometry { bool AdmitsOrdinaryStep(HitSegment serverDerivedStep); }
public enum JournalStatus { Committed,Rejected,OutcomeUnknown }
public sealed record JournalAcknowledgement(JournalStatus Status,string MutationSha256,string Checkpoint);
public sealed record CombatMutation(string Kind,string TransactionId,string BeforeCheckpoint,long BeforeRevision,
    string AfterCheckpoint,CombatSnapshot After,uint? EntityId,int Damage,string? KillerCharacterId,string? DeathId,long ObservedAtMilliseconds,string MutationSha256)
{ [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public RuntimeHitObservation? RuntimeHit {get;init;}
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public TrainingDamageBinding? DamageBinding { get; init; } }
// Must be an owned server transaction/CAS store. No default or client-controlled implementation exists.
// Persist Mutation.After + receipt atomically; validate BeforeCheckpoint/revision/instance under the same lock.
public interface ICombatJournal { JournalAcknowledgement Commit(CombatMutation proposal); }
// Implemented only by the authenticated Host-owned journal after complete store recovery/chain validation.
public interface ICombatJournalRecovery:ICombatJournal { CombatMutation ReadCurrent(); }
public sealed record AttackOutcome(string Code,int Damage=0,TargetState? Target=null,WorldCombatCore.DeathReceipt? Death=null)
{ public string? SourceDamageOutcome{get;init;} }
public sealed record RespawnOutcome(string Code,int Count=0);

public sealed record RuntimeTargetPoseQuery(WorldCombatCore Owner,string InstanceId,uint MapId,long MapEpoch,TargetState Target);
public sealed record RuntimeTargetPoseObservation(string InstanceId,uint MapId,long MapEpoch,uint EntityId,long Generation,long TargetRevision,long PoseRevision,double X,double Z);
public sealed record RuntimeHitObservation(string PolicyId,long OwnerWorldRevision,double OwnerX,double OwnerZ,RuntimeTargetPoseObservation Target);
// Trusted server-owned live pose source, never constructed from packet coordinates.
public interface IServerRuntimeTargetPose { RuntimeTargetPoseObservation Capture(RuntimeTargetPoseQuery query); }
// Implemented by the schema11 ordinary aggregate, not an external Field pose provider.
public interface IOrdinaryPoseCombatJournal:ICombatJournalRecovery
{
 bool UsesOrdinaryTargetPoses {get;}
 void BindOrdinaryCore(WorldCombatCore owner);
 RuntimeTargetPoseObservation CaptureOrdinaryPose(RuntimeTargetPoseQuery query);
}
public static class OrdinaryRuntimeCombatPolicy
{
 public const string Id="NEW-all31-ordinary-owned-pose-hit-v1";
 public const double MaximumLeash=12,MaximumStep=0.75;
 public const int MaximumOverrides=960,MaximumBatch=16;
 public static bool PoseValid(RuntimeTargetPoseQuery q,RuntimeTargetPoseObservation? p)
 {
  var t=q.Target;var r=t.Identity;
  if(p is null||q.MapId!=r.MapId||p.InstanceId!=q.InstanceId||p.MapId!=q.MapId||p.MapEpoch!=q.MapEpoch||p.EntityId!=r.EntityId||p.Generation!=t.Generation||p.TargetRevision!=t.Revision||p.PoseRevision<1||!FieldRuntimeCombatPolicy.Finite(p.X)||!FieldRuntimeCombatPolicy.Finite(p.Z))return false;
  double dx=p.X-r.X,dz=p.Z-r.Z;return dx*dx+dz*dz<=MaximumLeash*MaximumLeash;
 }
 public static bool HitShapeValid(CombatMutation p)
 {
  if(p.Kind!="Damage")return p.RuntimeHit is null;
  var h=p.RuntimeHit;if(h is null||h.PolicyId!=Id||h.OwnerWorldRevision<1||!FieldRuntimeCombatPolicy.Finite(h.OwnerX)||!FieldRuntimeCombatPolicy.Finite(h.OwnerZ)||p.EntityId is not uint id)return false;
  var t=p.After.Targets.SingleOrDefault(t=>t.Identity.EntityId==id);if(t is null||!PoseValid(new(null!,p.After.InstanceId,p.After.MapId,p.After.MapEpoch,t with{Revision=t.Revision-1}),h.Target))return false;
  double dx=h.OwnerX-h.Target.X,dz=h.OwnerZ-h.Target.Z;return dx*dx+dz*dz<=NewCombatPolicy.Range*NewCombatPolicy.Range;
 }
}
public interface IRuntimePoseCombatJournal:ICombatJournalRecovery { IServerRuntimeTargetPose? RuntimePoseSource {get;} void BindRuntimeCore(WorldCombatCore owner); }
public static class FieldRuntimeCombatPolicy
{
 public const string Id="NEW-map3-source-identity-runtime-hit-v1";
 public const double Leash=12;
 public static bool Finite(double x)=>double.IsFinite(x)&&Math.Abs(x)<=1_000_000;
 public static bool PoseValid(RuntimeTargetPoseQuery q,RuntimeTargetPoseObservation? p)
 {
  var t=q.Target;var r=t.Identity;
  if(p is null||q.MapId!=3||p.InstanceId!=q.InstanceId||p.MapId!=q.MapId||p.MapEpoch!=q.MapEpoch||p.EntityId!=r.EntityId||p.Generation!=t.Generation||p.TargetRevision!=t.Revision||p.PoseRevision<1||!Finite(p.X)||!Finite(p.Z))return false;
  bool pilot=r.PrototypeId==1183&&r.ModelId==4058&&r.Role=="Monster"&&r.SourceTable=="creature_spawn"&&r.SourceJoinCombat&&!r.SourceUndead;
  double dx=p.X-r.X,dz=p.Z-r.Z;
  return pilot?dx*dx+dz*dz<=Leash*Leash:p.X==r.X&&p.Z==r.Z;
 }
 public static bool HitShapeValid(CombatMutation p,bool field)
 {
  if(!field||p.Kind!="Damage")return p.RuntimeHit is null;
  var h=p.RuntimeHit;if(h is null||h.PolicyId!=Id||h.OwnerWorldRevision<1||!Finite(h.OwnerX)||!Finite(h.OwnerZ)||p.EntityId is not uint id)return false;
  var t=p.After.Targets.SingleOrDefault(t=>t.Identity.EntityId==id);if(t is null)return false;
  if(!PoseValid(new(null!,p.After.InstanceId,p.After.MapId,p.After.MapEpoch,t with{Revision=t.Revision-1}),h.Target))return false;
  double dx=h.OwnerX-h.Target.X,dz=h.OwnerZ-h.Target.Z;return dx*dx+dz*dz<=NewCombatPolicy.Range*NewCombatPolicy.Range;
 }
}

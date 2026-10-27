using System.Security.Cryptography;
using System.Collections.Immutable;
using System.Text.Json;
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
public enum JournalStatus { Committed,Rejected,OutcomeUnknown }
public sealed record JournalAcknowledgement(JournalStatus Status,string MutationSha256,string Checkpoint);
public sealed record CombatMutation(string Kind,string TransactionId,string BeforeCheckpoint,long BeforeRevision,
    string AfterCheckpoint,CombatSnapshot After,uint? EntityId,int Damage,string? KillerCharacterId,string? DeathId,long ObservedAtMilliseconds,string MutationSha256);
// Must be an owned server transaction/CAS store. No default or client-controlled implementation exists.
// Persist Mutation.After + receipt atomically; validate BeforeCheckpoint/revision/instance under the same lock.
public interface ICombatJournal { JournalAcknowledgement Commit(CombatMutation proposal); }
// Implemented only by the authenticated Host-owned journal after complete store recovery/chain validation.
public interface ICombatJournalRecovery:ICombatJournal { CombatMutation ReadCurrent(); }
public sealed record AttackOutcome(string Code,int Damage=0,TargetState? Target=null,WorldCombatCore.DeathReceipt? Death=null);
public sealed record RespawnOutcome(string Code,int Count=0);

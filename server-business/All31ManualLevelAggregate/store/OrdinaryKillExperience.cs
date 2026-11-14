using System.Collections.Immutable;
using System.Text.Json.Serialization;

namespace XinWuLin.All31ManualLevel.Persistence;

// NEW fresh-profile model only. This is not an authorization API, RPC, or XP writer.
// The future aggregate adapter must construct evidence after actual combat validation
// and publish this candidate in the SAME commit as its lethal mutation, never after ACK.
public sealed record OrdinaryKillExperienceReceipt(
    string PolicyId,string CharacterId,long PlayerLife,long ConnectionGeneration,
    uint MapId,long MapEpoch,string CombatInstanceId,uint EntityId,uint SpawnId,uint PrototypeId,
    long MonsterLife,string SpawnSourceHash,string SpawnDecodedHash,string DeathId,
    string TransactionId,string MutationHash,string BeforeCheckpoint,string AfterCheckpoint,
    long CombatRevision,long StoreRevision,int Amount);

public sealed record OrdinaryKillExperiencePartition(string PolicyId,ImmutableArray<OrdinaryKillExperienceReceipt> Receipts)
{
    [JsonIgnore] public long TotalEarned=>Receipts.Aggregate(0L,(total,r)=>checked(total+r.Amount));
    public static OrdinaryKillExperiencePartition Fresh=>new(OrdinaryKillExperience.PolicyId,ImmutableArray<OrdinaryKillExperienceReceipt>.Empty);
}

// Exact before/after projection supplied only by the future in-process root adapter.
// All fields remain untrusted to this pure validator; passing it does NOT authenticate
// a caller, prove geometry, or prove a durable commit occurred.
internal sealed record OrdinaryKillExperienceEvidence(
    string CharacterId,string KillerCharacterId,long PlayerLife,long ConnectionGeneration,bool PlayerAlive,
    uint MapId,long MapEpoch,string CombatInstanceId,uint EntityId,uint SpawnId,uint PrototypeId,
    long MonsterLife,string SpawnSourceHash,string SpawnDecodedHash,string Role,string SourceTable,
    bool JoinCombat,bool Undead,string Kind,int HpBefore,int HpAfter,int Damage,
    string DeathId,string TransactionId,string MutationHash,string BeforeCheckpoint,string AfterCheckpoint,
    long BeforeCombatRevision,long AfterCombatRevision,long BeforeStoreRevision,long AfterStoreRevision);

internal static class OrdinaryKillExperience
{
    internal const string PolicyId="NEW-ordinary-enemy-kill-experience-25-v1";
    internal const int Amount=25;
    // Bounded below the existing 131072 aggregate commit ceiling. No pruning or replay-key reuse.
    internal const int MaximumReceipts=32768;
    internal const long MaximumStoreRevision=131071;

    internal static bool Eligible(OrdinaryKillExperienceEvidence e)=>e.Kind=="Damage"&&
        e.Role=="Monster"&&e.SourceTable=="creature_spawn"&&e.JoinCombat&&!e.Undead&&
        e.PlayerAlive&&e.Damage>0&&e.HpBefore>0&&e.HpAfter==0;

    // Prepares immutable state only; caller must discard it for rejected/unknown commits.
    // Duplicate deaths are conflicts, including after player revive/reconnect.
    internal static OrdinaryKillExperiencePartition Prepare(OrdinaryKillExperiencePartition before,OrdinaryKillExperienceEvidence e)
    {
        ArgumentNullException.ThrowIfNull(e);
        Validate(before,e.CharacterId,e.BeforeStoreRevision);
        if(!Eligible(e))throw Invalid("ineligible");
        if(before.Receipts.Length>=MaximumReceipts)throw Invalid("capacity");
        if(e.KillerCharacterId!=e.CharacterId||e.HpBefore>100||e.Damage!=e.HpBefore||
           e.BeforeCombatRevision<0||e.AfterCombatRevision!=checked(e.BeforeCombatRevision+1)||
           e.AfterStoreRevision!=checked(e.BeforeStoreRevision+1))throw Invalid("lethal_delta");
        var receipt=new OrdinaryKillExperienceReceipt(PolicyId,e.CharacterId,e.PlayerLife,e.ConnectionGeneration,
            e.MapId,e.MapEpoch,e.CombatInstanceId,e.EntityId,e.SpawnId,e.PrototypeId,e.MonsterLife,
            e.SpawnSourceHash,e.SpawnDecodedHash,e.DeathId,e.TransactionId,e.MutationHash,e.BeforeCheckpoint,
            e.AfterCheckpoint,e.AfterCombatRevision,e.AfterStoreRevision,Amount);
        var next=before with{Receipts=before.Receipts.Add(receipt)};
        Validate(next,e.CharacterId,e.AfterStoreRevision);
        return next;
    }

    internal static void Validate(OrdinaryKillExperiencePartition p,string characterId,long storeRevision)
    {
        if(p is null||p.PolicyId!=PolicyId||p.Receipts.IsDefault||p.Receipts.Length>MaximumReceipts||
           !Id(characterId)||storeRevision<0||storeRevision>MaximumStoreRevision)throw Invalid("partition");
        var deaths=new HashSet<string>(StringComparer.Ordinal);var transactions=new HashSet<string>(StringComparer.Ordinal);
        long previous=0,total=0;
        foreach(var r in p.Receipts)
        {
            if(r is null||r.PolicyId!=PolicyId||r.CharacterId!=characterId||r.PlayerLife<1||r.ConnectionGeneration<1||
               r.MapId==0||r.MapEpoch<1||!Id(r.CombatInstanceId)||r.EntityId==0||r.SpawnId==0||r.PrototypeId==0||r.MonsterLife<1||
               !Hash(r.SpawnSourceHash)||!Hash(r.SpawnDecodedHash)||!Id(r.TransactionId)||!Hash(r.MutationHash)||
               !Hash(r.BeforeCheckpoint)||!Hash(r.AfterCheckpoint)||r.BeforeCheckpoint==r.AfterCheckpoint||r.CombatRevision<1||
               r.StoreRevision<=previous||r.StoreRevision>storeRevision||r.Amount!=Amount||
               r.DeathId!=$"{r.CombatInstanceId}:{r.EntityId}:{r.MonsterLife}"||!deaths.Add(r.DeathId)||!transactions.Add(r.TransactionId))
                throw Invalid("receipt");
            previous=r.StoreRevision;total=checked(total+r.Amount);
        }
        if(total!=p.TotalEarned||total>checked((long)MaximumReceipts*Amount))throw Invalid("total");
    }

    // Recovery/integration must supply evidence projected from the exact historically
    // validated combat commit. Shape-valid receipts alone are insufficient.
    internal static void ValidateTransition(OrdinaryKillExperiencePartition before,OrdinaryKillExperiencePartition after,
        string characterId,long beforeRevision,long afterRevision,OrdinaryKillExperienceEvidence? lethal)
    {
        Validate(before,characterId,beforeRevision);Validate(after,characterId,afterRevision);
        if(afterRevision!=checked(beforeRevision+1))throw Invalid("root_revision");
        if(lethal is null)
        {
            if(!before.Receipts.SequenceEqual(after.Receipts))throw Invalid("reward_without_lethal_commit");
            return;
        }
        if(lethal.CharacterId!=characterId||lethal.BeforeStoreRevision!=beforeRevision||lethal.AfterStoreRevision!=afterRevision)
            throw Invalid("historical_owner_revision");
        if(!Prepare(before,lethal).Receipts.SequenceEqual(after.Receipts))throw Invalid("reward_commit_mismatch");
    }
    private static bool Id(string? value)=>value is{Length:32}&&value.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f');
    private static bool Hash(string? value)=>value is{Length:64}&&value.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f');
    private static InvalidDataException Invalid(string code)=>new("ordinary_kill_experience_"+code);
}

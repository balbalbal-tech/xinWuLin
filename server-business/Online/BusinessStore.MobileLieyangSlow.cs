using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;

// Durable private audit only. Never reconstruct a live runtime lease from this DTO.
internal sealed partial record StoredMobileTumoCast
{
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public StoredLieyangSlowPlan? LieyangSlowPlan {get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public StoredLieyangSlowAudit? LieyangSlowAudit {get;init;}
}
internal sealed record StoredLieyangSlowPlan(
    [property:JsonRequired] int Version,[property:JsonRequired] string PolicyId,[property:JsonRequired] string Sha256,
    [property:JsonRequired] bool ChaseEnabledAtAcceptance);
internal sealed record StoredLieyangSlowAudit(
    [property:JsonRequired] int Version,[property:JsonRequired] string PolicyId,[property:JsonRequired] string Sha256,
    [property:JsonRequired] MobileLieyangSlowParent Parent,[property:JsonRequired] MobileLieyangSlowDisposition Disposition,
    [property:JsonRequired] string ProcessBoot,[property:JsonRequired] long Frequency,[property:JsonRequired] long RuntimeLastTimestamp,
    [property:JsonRequired] long? ActiveStarted,[property:JsonRequired] long? ActiveEnds,
    [property:JsonRequired] long ProcessRevisionBefore,[property:JsonRequired] long ProcessRevisionAfter,
    [property:JsonRequired] long SpeedVersionBefore,[property:JsonRequired] long SpeedVersionAfter,
    [property:JsonRequired] int ProcessReceiptCountBefore,[property:JsonRequired] int ProcessReceiptCountAfter);
internal static class MobileLieyangSlowStorePolicy
{
    internal const string PolicyId=MobileLieyangSlowAuditContract.PolicyId;
    internal const string Rules=MobileLieyangSlowAuditContract.CanonicalRules;
    internal static string Sha256{get;}=Hash(MobileLieyangSlowAuditContract.Sha256+"|v5="+MobileAggregatedQiRecoveryContract.PolicySha256);
    private static string Hash(string s)=>Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(s))).ToLowerInvariant();
    internal static StoredMobileTumoCast StageAccepted(OnlineState next,uint id,StoredMobileTumoCast c,bool chase)
    {
        if(MobileAggregatedQiRecoveryContract.ExecutionFamilyId(c.DefinitionId)!=MobileAggregatedQiRecoveryContract.LieyangDefinitionId)return c;
        if(c.LieyangSlowPlan is not null||c.LieyangSlowAudit is not null||c.Status!="pending"||c.AggregatedQiRecovery is null||
            (c.TargetUid??28732)==28732&&!chase)throw new InvalidOperationException("lieyang_slow_ordinary_acceptance");
        var after=c with{LieyangSlowPlan=new(1,PolicyId,Sha256,chase)};
        var ledger=next.MobileTumoCasts![id];
        if(!ReferenceEquals(ledger.Casts.Last(),c))throw new InvalidOperationException("lieyang_slow_acceptance_cast");
        next.MobileTumoCasts[id]=ledger with{Casts=[..ledger.Casts.Take(ledger.Casts.Count-1),after]};return after;
    }
    internal static bool Eligible(StoredMobileTumoCast c,StoredMobileBladeRootImpact impact,int ordinal)=>
        MobileAggregatedQiRecoveryContract.ExecutionFamilyId(c.DefinitionId)==MobileAggregatedQiRecoveryContract.LieyangDefinitionId&&c.LieyangSlowPlan is{ChaseEnabledAtAcceptance:true}&&
        ordinal==2&&impact.TargetUid==28732&&impact.Trace.SourceSkillId==1069&&impact.Trace.Damage>0&&impact.Trace.HpAfter>0;
    internal static MobileLieyangSlowParent Parent(uint id,int generation,StoredMobileTumoCast c,StoredMobileBladeRootImpact impact,
        long playerRevisionBefore,MobileLieyangSlowTarget target)
    {
        if(c.AggregatedQiRecovery is not{} qi||!Eligible(c,impact,2))throw new InvalidOperationException("lieyang_slow_parent_ineligible");
        string accepted=Hash(JsonSerializer.Serialize(new{PolicyId,Sha256,c.Sequence,c.OperationId,c.RequestHash,c.Serial,c.AcceptedMs,c.DefinitionId,c.ConfigurationDigest,
            c.SourceSkillId,c.DisplaySkillId,c.SkillLevel,c.WeaponGuid,c.WeaponSerial,c.MpBefore,c.MpAfter,c.CooldownReadyAtMs,c.TargetUid,c.TargetCreation,c.TargetSessionEpoch,
            c.TargetHealth,c.PhysicalAttack,c.DachengPassive,c.AggregatedQiRecovery,c.LieyangSlowPlan},BusinessStore.Json));
        return new(c.DefinitionId!,1056,1069,1,2,id,generation,qi.MovementSession,c.OperationId,c.Sequence,c.Serial,accepted,
            Hash(accepted+"|"+JsonSerializer.Serialize(impact,BusinessStore.Json)),playerRevisionBefore,impact.TargetRevision,impact.Trace.HpBefore,impact.Trace.Damage,impact.Trace.HpAfter,target);
    }
    internal static void StageImpact(OnlineState next,uint id,StoredMobileBladeRootImpact impact,New_CanonicalCreatureState.LieyangSlowHealthLease held)
    {
        var ledger=next.MobileTumoCasts![id];var c=ledger.Casts.Last();var p=next.AdventurePlayers[id];
        var proof=held.Runtime;var proposal=proof.Proposal;var before=proposal.Expected;var after=proposal.After;
        if(held.Consumed||held.Health.Consumed||c.LieyangSlowAudit is not null||!Eligible(c,impact,2)||
            !ReferenceEquals(c.LieyangTwo?.Impacts.Last().Impact,impact)||proof.Parent!=Parent(id,p.CharacterGeneration,c,impact,p.Revision-1,before.Target)||
            proposal.Disposition is not(MobileLieyangSlowDisposition.Started or MobileLieyangSlowDisposition.SuppressedActive or MobileLieyangSlowDisposition.CapacityReached))
            throw new InvalidOperationException("lieyang_slow_same_hp_proposal");
        var audit=new StoredLieyangSlowAudit(1,PolicyId,Sha256,proof.Parent,proposal.Disposition.Value,before.Boot,before.Frequency,after.LastTimestamp,
            after.Lease?.Started,after.Lease?.Ends,before.Revision,after.Revision,before.SpeedVersion,after.SpeedVersion,before.Receipts.Length,after.Receipts.Length);
        var value=c with{LieyangSlowAudit=audit};ValidateCast(next,id,value);
        next.MobileTumoCasts[id]=ledger with{Casts=[..ledger.Casts.Take(ledger.Casts.Count-1),value]};
    }
    internal static void Validate(OnlineState state)
    {foreach(var (id,l) in state.MobileTumoCasts??[])foreach(var c in l.Casts)ValidateCast(state,id,c);}
    private static void ValidateCast(OnlineState s,uint id,StoredMobileTumoCast c)
    {
        if(c.LieyangSlowPlan is not{} plan)
        {if(MobileAggregatedQiRecoveryContract.ExecutionFamilyId(c.DefinitionId)==MobileAggregatedQiRecoveryContract.LieyangDefinitionId)throw new InvalidDataException("lieyang_slow_plan_required");if(c.LieyangSlowAudit is not null)throw new InvalidDataException("lieyang_slow_audit_without_plan");return;}
        if(MobileAggregatedQiRecoveryContract.ExecutionFamilyId(c.DefinitionId)!=MobileAggregatedQiRecoveryContract.LieyangDefinitionId||c.AggregatedQiRecovery is null||plan.Version!=1||plan.PolicyId!=PolicyId||plan.Sha256!=Sha256||
            ((c.TargetUid??28732)==28732)!=plan.ChaseEnabledAtAcceptance)throw new InvalidDataException("lieyang_slow_plan_identity");
        var impact=c.LieyangTwo?.Impacts.FirstOrDefault(x=>x.Ordinal==2)?.Impact;
        bool eligible=impact is not null&&Eligible(c,impact,2);
        if(!eligible){if(c.LieyangSlowAudit is not null)throw new InvalidDataException("lieyang_slow_audit_forbidden");return;}
        if(c.LieyangSlowAudit is not{} a||a.Parent is null||a.Parent.Target is null||a.Version!=1||a.PolicyId!=PolicyId||a.Sha256!=Sha256||
            a.Parent.Target.Creation!=c.TargetCreation||a.Parent.Target.Session!=c.TargetSessionEpoch||a.Parent.PlayerRevisionBefore<=c.AggregatedQiRecovery.AcceptedPlayerRevisionBefore||
            a.Parent.PlayerRevisionBefore>=s.AdventurePlayers[id].Revision||a.Parent!=Parent(id,s.AdventurePlayers[id].CharacterGeneration,c,impact!,a.Parent.PlayerRevisionBefore,a.Parent.Target)||
            a.ProcessRevisionBefore<0||a.SpeedVersionBefore<0||a.ProcessReceiptCountBefore<0||a.ProcessReceiptCountBefore>MobileLieyangSlowContract.MaximumProcessReceipts)
            throw new InvalidDataException("lieyang_slow_audit_parent");
        // Reuse exact typed shape checks, not a deserialized process owner.
        var shape=MobileLieyangSlowReducer.Create(a.Parent.Target,new(a.ProcessBoot,a.RuntimeLastTimestamp,a.Frequency));
        _=MobileLieyangSlowReducer.Stage(shape,a.Parent,new(a.ProcessBoot,a.RuntimeLastTimestamp,a.Frequency),0,true,true);
        bool capacity=a.Disposition==MobileLieyangSlowDisposition.CapacityReached,started=a.Disposition==MobileLieyangSlowDisposition.Started;
        if(a.Disposition is not(MobileLieyangSlowDisposition.Started or MobileLieyangSlowDisposition.SuppressedActive or MobileLieyangSlowDisposition.CapacityReached)||
            a.ProcessRevisionAfter!=a.ProcessRevisionBefore+(capacity?0:1)||a.ProcessReceiptCountAfter!=a.ProcessReceiptCountBefore+(capacity?0:1)||
            a.SpeedVersionAfter!=a.SpeedVersionBefore+(started?1:0)||capacity!=(a.ProcessReceiptCountBefore==MobileLieyangSlowContract.MaximumProcessReceipts)||
            !capacity&&(a.ActiveStarted is not long start||a.ActiveEnds is not long end||start<0||end!=checked(start+a.Frequency*3)||start>a.RuntimeLastTimestamp||end<=a.RuntimeLastTimestamp)||
            started&&a.ActiveStarted!=a.RuntimeLastTimestamp)
            throw new InvalidDataException("lieyang_slow_audit_transition");
    }
}

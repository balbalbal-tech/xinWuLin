namespace Jianxia2.BusinessHost.ActiveSkills;

// A closed v2-only accepted fence; this is not a wire grant or a persisted owner.
// The Store/Host supplies the captured accepted fields and current ownership.
internal sealed record WuyingThreeScheduleFence(string DefinitionId, string DefinitionDigest,
    string OperationId, long CastSequence, uint CastSerial, uint CasterUid, long CasterCreation,
    string ScopeEpoch, uint MapId, uint TargetUid, long TargetCreation, string TargetSessionEpoch);
internal sealed record WuyingThreeScheduleCurrent(WuyingThreeScheduleFence Fence, bool CasterAlive, bool TargetAlive, int TargetHp);
internal enum WuyingThreeScheduleDecisionKind { Wait, DueOrdinal, Stop }
internal sealed record WuyingThreeScheduleDecision(WuyingThreeScheduleDecisionKind Kind, int? Ordinal,
    int? SourceSkillId, int? DelayMilliseconds, string StopReason);

// Pure scheduling contract only. Never starts a timer, mutates HP/seeds/state,
// or marks an ordinal consumed. The single authoritative writer commits an
// outcome and only THEN supplies nextOrdinal+1. Late ticks return at most one.
internal static class WuyingThreeSchedulePolicy
{
    internal const string DefinitionId = "gs42-mobile11076-l1-three-impact-v2";
    internal const string PolicyId = "NEW-wuying42-three-schedule-fence-v2";
    internal readonly record struct Slot(int Ordinal, int SourceSkillId, int DelayMilliseconds);
    internal static IReadOnlyList<Slot> Plan { get; } = Array.AsReadOnly(new[]
    {
        new Slot(1,42,0), new Slot(2,188,300), new Slot(3,189,600)
    });
    private static bool Text(string value)=>!string.IsNullOrWhiteSpace(value)&&value.Length<=128;
    private static void ValidateAccepted(WuyingThreeScheduleFence fence)
    {
        if(fence is null||!Jianxia2.Shared.MobilePlayerRootBatch2Contract.IsWuyingThree(fence.DefinitionId)||fence.DefinitionDigest is not{Length:64}||!fence.DefinitionDigest.All(char.IsAsciiHexDigit)||
            !Text(fence.OperationId)||fence.CastSequence<1||fence.CastSerial==0||fence.CasterUid==0||fence.CasterCreation<1||
            !Text(fence.ScopeEpoch)||fence.MapId==0||fence.TargetUid==0||fence.TargetCreation<1||!Text(fence.TargetSessionEpoch))
            throw new InvalidDataException("wuying_three_schedule_accepted_fence");
    }
    private static WuyingThreeScheduleDecision Stop(string reason)=>new(WuyingThreeScheduleDecisionKind.Stop,null,null,null,reason);
    internal static WuyingThreeScheduleDecision Decide(WuyingThreeScheduleFence accepted,int nextOrdinal,
        long elapsedFromActual195Milliseconds,WuyingThreeScheduleCurrent current,WuyingThreeScheduleFence? cancelledFence)
    {
        ValidateAccepted(accepted);
        if(nextOrdinal is <1 or >4||elapsedFromActual195Milliseconds<0)throw new ArgumentOutOfRangeException("wuying_three_schedule_clock_or_ordinal");
        if(nextOrdinal==4)return Stop("three-ordinals-complete");
        if(cancelledFence==accepted)return Stop("cancelled");
        if(current is null||current.Fence is null)return Stop("owner-retired");
        var c=current.Fence;
        if(c.CasterUid!=accepted.CasterUid||c.CasterCreation!=accepted.CasterCreation)return Stop("caster-retired");
        if(c.ScopeEpoch!=accepted.ScopeEpoch||c.MapId!=accepted.MapId)return Stop("scope-retired");
        if(c.TargetUid!=accepted.TargetUid||c.TargetCreation!=accepted.TargetCreation||c.TargetSessionEpoch!=accepted.TargetSessionEpoch)return Stop("target-replaced");
        if(c.OperationId!=accepted.OperationId||c.CastSequence!=accepted.CastSequence||c.CastSerial!=accepted.CastSerial||
            c.DefinitionId!=accepted.DefinitionId||c.DefinitionDigest!=accepted.DefinitionDigest)return Stop("accepted-fence-replaced");
        if(!current.CasterAlive)return Stop("caster-dead");
        if(!current.TargetAlive||current.TargetHp==0)return Stop("target-dead");
        if(current.TargetHp<0)throw new InvalidDataException("wuying_three_schedule_negative_live_HP");
        var slot=Plan[nextOrdinal-1];
        return new(elapsedFromActual195Milliseconds<slot.DelayMilliseconds?WuyingThreeScheduleDecisionKind.Wait:WuyingThreeScheduleDecisionKind.DueOrdinal,
            slot.Ordinal,slot.SourceSkillId,slot.DelayMilliseconds,"");
    }
}

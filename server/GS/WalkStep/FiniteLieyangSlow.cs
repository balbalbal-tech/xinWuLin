using System.Diagnostics;
using Jianxia2.MobileMetric;
using Jianxia2.Shared;
using Jianxia2.Server.GS.Actors;
using Jianxia2.Server.GS.WalkDispatch;

namespace Jianxia2.Server.GS.WalkStep;

// NEW process-only recovery candidate. This ticket proves a held-runtime boundary,
// not a durable Host transaction. No ordinary skill route calls it yet.
public sealed class NewOrdinaryLieyangSlowPrepared
{
    internal FiniteWalkAuthority Authority { get; }
    internal Recovered_NpcFreshConstruction Root { get; }
    internal WalkInitialState Before { get; }
    internal MetricState Metric { get; }
    internal long RootRevision { get; }
    internal ulong WorldRevision { get; }
    internal long QueueVersion { get; }
    internal bool Consumed { get; set; }
    public MobileLieyangSlowProposal Proposal { get; }
    public MobileLieyangSlowParent Parent { get; }
    internal NewOrdinaryLieyangSlowPrepared(FiniteWalkAuthority authority, Recovered_NpcFreshConstruction root,
        WalkInitialState before, MetricState metric, long rootRevision, ulong worldRevision, long queueVersion,
        MobileLieyangSlowProposal proposal, MobileLieyangSlowParent parent)
        => (Authority,Root,Before,Metric,RootRevision,WorldRevision,QueueVersion,Proposal,Parent) =
            (authority,root,before,metric,rootRevision,worldRevision,queueVersion,proposal,parent);
}
internal static class NewOrdinaryLieyangSlowClock
{
    private static readonly string Boot = Guid.NewGuid().ToString("N");
    internal static MobileLieyangSlowClock Now() => new(Boot, Stopwatch.GetTimestamp(), Stopwatch.Frequency);
}
public sealed partial class FiniteWalkAuthority
{
    // Null is the default for every existing root. No process state is loaded from a save.
    private MobileLieyangSlowOwner? lieyangSlow;
    private NewOrdinaryLieyangSlowPrepared? lieyangSlowPrepared;

    internal void NewBindLieyangSlow(Recovered_NpcFreshConstruction expected, MobileLieyangSlowTarget target)
    {
        lock(state.Gate)
        {
            RefuseReentry(); RequireLiveHeldBinding(); RequireLieyangSlowMovingRoot(expected);
            if(lieyangSlow is not null)throw new InvalidOperationException("lieyang_slow_already_bound");
            if(target.RootCharacter!=metric!.Lifetime.Character || target.RootGeneration!=metric.Lifetime.Generation ||
                target.RootSelectionEpoch!=metric.Lifetime.SelectionEpoch)
                throw new InvalidOperationException("lieyang_slow_runtime_lifetime");
            lieyangSlow=MobileLieyangSlowReducer.Create(target,NewOrdinaryLieyangSlowClock.Now());
        }
    }
    private void RequireLieyangSlowMovingRoot(Recovered_NpcFreshConstruction expected)
    {
        if(!ReferenceEquals(expected,heldRoot) || !ordinaryRootEnemyChase || ordinaryWanderPoint is null ||
            expected.CurrentIdentityAt08!=MobileLieyangSlowContract.TargetUid || metric is null ||
            metric.Lifetime.Character!=MobileLieyangSlowContract.TargetUid || metricNavigation?.Map.MobileMapId!=8 ||
            !ordinaryDeathEnabled || metricPracticeDead || state.Visiting || pending is not null || metricFrame is not null ||
            state.Data.Flags138!=Known<int>.Of(0) || state.Data.Kind15C!=Known<int>.Of(0) ||
            state.Data.Action140.Value is not(0 or 1) || !state.Data.Action140.IsKnown ||
            state.Data.Attributes[0x99]!=1 || state.Data.Attributes[2]<=0 || state.Data.Attributes[1] !=Jianxia2.Shared.MobileBladeRootEnduranceContract.TargetHealth.MaxHp)
            throw new InvalidOperationException("lieyang_slow_actual_runtime_boundary");
        ReadCurrentMetricWorld(); ValidateMetricLedger();
    }
    // Process retirement only. Neither this read nor selected walking acknowledges
    // public84 delivery. Future Host must fence its own pending/public speed versions.
    private void ExpireLieyangSlow(MobileLieyangSlowClock now)
    {
        if(lieyangSlow is {} o && o.Lease is {} lease && now.Timestamp>=lease.Ends)
        {
            lieyangSlow=MobileLieyangSlowReducer.Commit(o,MobileLieyangSlowReducer.Retire(o,now,o.Revision,MobileLieyangSlowRetirement.Expired));
            lieyangSlowPrepared=null;
        }
    }
    internal MobileLieyangSlowOwner? NewReadLieyangSlow(Recovered_NpcFreshConstruction expected)
    {
        lock(state.Gate)
        {
            RefuseReentry();RequireLiveHeldBinding();
            if(!ReferenceEquals(expected,heldRoot))throw new InvalidOperationException("lieyang_slow_foreign_root");
            ExpireLieyangSlow(NewOrdinaryLieyangSlowClock.Now()); return lieyangSlow;
        }
    }
    internal NewOrdinaryLieyangSlowPrepared NewPrepareLieyangSlowDamage(Recovered_NpcFreshConstruction expected,MobileLieyangSlowParent parent)
    {
        lock(state.Gate)
        {
            RefuseReentry();RequireLiveHeldBinding(); RequireLieyangSlowMovingRoot(expected);
            lieyangSlowPrepared=null; // Any new preparation supersedes the previous proof.
            ArgumentNullException.ThrowIfNull(parent);
            var now=NewOrdinaryLieyangSlowClock.Now();
            if(lieyangSlow?.Lease is {} due && now.Timestamp>=due.Ends)
                throw new InvalidOperationException("lieyang_slow_expiry_must_observe_first");
            var o=lieyangSlow??throw new InvalidOperationException("lieyang_slow_not_bound");
            // A Host must call this only for a source-eligible surviving positive impact.
            // Miss/lethal/other targets retain their original damage path without this API.
            if(parent.HpBefore!=state.Data.Attributes[2] || parent.Damage<=0 || parent.HpAfter<=0 ||
                parent.HpAfter>=parent.HpBefore || MobileAggregatedQiRecoveryContract.ExecutionFamilyId(parent.DefinitionId)!=MobileLieyangSlowContract.DefinitionId ||
                parent.RootSource!=1056 || parent.ImpactSource!=1069 || parent.Level!=1 || parent.Ordinal!=2)
                throw new InvalidOperationException("lieyang_slow_actual_hp_or_source");
            if(o.Revision>long.MaxValue-3 || o.SpeedVersion>long.MaxValue-3 || revision>long.MaxValue-2)
                throw new OverflowException("lieyang_slow_revision_exhausted");
            var proposal=MobileLieyangSlowReducer.Stage(o,parent,now,o.Revision,true,true);
            if(proposal.Disposition==MobileLieyangSlowDisposition.Replay)
                throw new InvalidOperationException("lieyang_slow_replayed_damage_prepare");
            var ticket=new NewOrdinaryLieyangSlowPrepared(this,expected,state.Data,metric!,revision,metricWorldRevision,state.Queue.MutationVersion,proposal,parent);
            lieyangSlowPrepared=ticket; return ticket;
        }
    }
    internal void NewValidateLieyangSlowBeforeHealth(NewOrdinaryLieyangSlowPrepared ticket)
    {
        lock(state.Gate){RefuseReentry();RequireLiveHeldBinding();RequireLieyangSlowTicket(ticket,false);}
    }
    private void RequireLieyangSlowTicket(NewOrdinaryLieyangSlowPrepared ticket,bool afterHp)
    {
        ArgumentNullException.ThrowIfNull(ticket); RequireLieyangSlowMovingRoot(ticket.Root);
        if(ticket.Consumed || !ReferenceEquals(ticket.Authority,this) || !ReferenceEquals(ticket,lieyangSlowPrepared) ||
            !ReferenceEquals(lieyangSlow,ticket.Proposal.Expected) || !ReferenceEquals(metric,ticket.Metric) ||
            metricWorldRevision!=ticket.WorldRevision || state.Queue.MutationVersion!=ticket.QueueVersion ||
            revision!=checked(ticket.RootRevision+(afterHp?1:0)))
            throw new InvalidOperationException("lieyang_slow_prepared_fence");
        var expected=ticket.Before;
        if(afterHp)
        {
            var attrs=new Dictionary<int,int>(expected.Attributes){[2]=checked((int)ticket.Parent.HpAfter)};
            expected=expected with{Attributes=attrs};
        }
        if(!WalkRootComparison.Equal(state.Data,expected))
            throw new InvalidOperationException("lieyang_slow_hp_or_source_conservation");
    }
    internal MobileLieyangSlowOwner NewCommitLieyangSlowAfterHealth(NewOrdinaryLieyangSlowPrepared ticket)
    {
        lock(state.Gate)
        {
            RefuseReentry();RequireLiveHeldBinding();RequireLieyangSlowTicket(ticket,true);
            var after=MobileLieyangSlowReducer.Commit(lieyangSlow!,ticket.Proposal);
            // A delayed durable commit must not start a fresh three-second timer.
            var now=NewOrdinaryLieyangSlowClock.Now();
            if(after.Lease is {} l && now.Timestamp>=l.Ends)
                after=MobileLieyangSlowReducer.Commit(after,MobileLieyangSlowReducer.Retire(after,now,after.Revision,MobileLieyangSlowRetirement.Expired));
            lieyangSlow=after;ticket.Consumed=true;lieyangSlowPrepared=null;return after;
        }
    }
    internal MobileLieyangSlowOwner? NewRetireLieyangSlow(Recovered_NpcFreshConstruction expected,MobileLieyangSlowRetirement reason)
    {
        lock(state.Gate)
        {
            RefuseReentry();RequireLiveHeldBinding();
            if(!ReferenceEquals(expected,heldRoot))throw new InvalidOperationException("lieyang_slow_foreign_root");
            if(lieyangSlow is null)return null;
            lieyangSlow=MobileLieyangSlowReducer.Commit(lieyangSlow,MobileLieyangSlowReducer.Retire(lieyangSlow,NewOrdinaryLieyangSlowClock.Now(),lieyangSlow.Revision,reason));
            lieyangSlowPrepared=null;return lieyangSlow;
        }
    }
    // Called only by the actual selected walk visit. No Capture or user delegate reentry.
    private bool TryLieyangSlowAcceptedCallback(MetricFrameBoundary frame,out MetricActionPlan? plan,out string code)
    {
        if(lieyangSlow is null)return MetricAction.TryAcceptedCallback(metric!,frame,out plan,out code);
        var now=NewOrdinaryLieyangSlowClock.Now(); ExpireLieyangSlow(now);
        if(lieyangSlow.Lease is null)return MetricAction.TryAcceptedCallback(metric!,frame,out plan,out code);
        if(!ordinaryRootEnemyChase || heldRoot?.CurrentIdentityAt08!=28732 || state.Data.Attributes[0x99]!=1 || state.Data.Attributes[2]<=0)
            throw new InvalidOperationException("lieyang_slow_selected_source_fence");
        return MetricNpcSlowAction.TryAcceptedCallback(metric!,frame,lieyangSlow,now,out plan,out code);
    }
}

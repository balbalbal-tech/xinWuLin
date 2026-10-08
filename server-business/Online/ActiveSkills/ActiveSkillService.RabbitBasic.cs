using System.Text.Json;
using Jianxia2.BusinessHost.NoviceHunting;

namespace Jianxia2.BusinessHost.ActiveSkills;

internal sealed partial class ActiveSkillService
{
    internal PreparedWholeTransition PrepareRabbitBasic(WholeProposalContext context,int localId,long now)
    {
        RequireCurrentWholeContext(context);
        if(context.Session is null||readWholeHostSession!(context.CharacterId)!=context.Session||!otherWholeSourcesSaved!())
            throw new InvalidOperationException("whole_proposal_session_stale");
        if(!IsSaved||pendingWholeProposal is not null||wholeLifecyclePending||wholeProposalCommitFaulted||wholeProposalApplying)
            throw new InvalidOperationException("whole_proposal_existing_save_pending");
        uint id=context.CharacterId;
        BusinessStore.Validate(state);byte[] before=PreparedWholeTransition.Serialize(state);
        var next=JsonSerializer.Deserialize<OnlineState>(before,BusinessStore.Json)!;
        _ = LiveRabbitPolicy.StageBasicDamage(next,id,localId,now);
        var rabbit=next.AdventurePlayers[id].NoviceHunting!.Rabbits.Single(r=>r.Id==localId);
        if(rabbit.Hp==0)ClearWholeFetters(new WholeTarget(next,id,LiveRabbitPolicy.Reference(next.AdventurePlayers[id],localId)));
        BusinessStore.Validate(next);
        if(!OnlineSnapshotCapacity.CanCommitStaged(next,OnlineSnapshotCapacity.ProtectedBytes(state)))
            throw new InvalidDataException("whole_proposal_snapshot_capacity");
        return IssueWholeTransition(id,now,before,next,state.ActiveSkills[id].LastEventId,context,rabbitBasic:true);
    }
    // A definitively rejected basic command never becomes a later background
    // hit. Source impacts/lifecycles cannot use this narrow discard capability.
    internal bool DiscardRejectedRabbitBasic(BusinessStore store,PreparedWholeTransition proposal)
    {
        if(wholeProposalApplying||wholeProposalCommitFaulted||store.WholeTransitionUnpublished||store.WholeTransitionReplacementAttempted||
            !ReferenceEquals(store.State,state)||!proposal.RabbitBasic||proposal.Lifecycle||proposal.Applied||proposal.Discarded||
            !proposal.BelongsTo(this)||!issuedWholeProposals.TryGetValue(proposal,out var identity)||!identity.Matches(state,proposal.CharacterId)||
            pendingWholeProposal is not null&&!ReferenceEquals(pendingWholeProposal,proposal)||
            pendingWholeProposal is null&&(!IsSaved||store.HasPreparedWholeHold)||
            wholeLifecyclePending||wholeUnsavedAdmission is not null||PreparedWholeTransition.Fingerprint(state)!=proposal.BeforeSha256)
            return false;
        proposal.MarkDiscarded();pendingWholeProposal=null;IsSaved=true;
        store.CompletePreparedWholePublication();return true;
    }

    internal void RequireRabbitBasicColdRecovery(BusinessStore store,PreparedWholeTransition proposal)
    {
        if(!ReferenceEquals(store.State,state)||!proposal.RabbitBasic||proposal.Lifecycle||proposal.Applied||proposal.Discarded||
            !proposal.BelongsTo(this)||!issuedWholeProposals.TryGetValue(proposal,out _))
            throw new InvalidOperationException("rabbit_basic_recovery_scope");
        store.LatchWholeTransitionRecoveryRequired();wholeProposalCommitFaulted=true;IsSaved=false;
        pendingWholeProposal??=proposal;
    }

}

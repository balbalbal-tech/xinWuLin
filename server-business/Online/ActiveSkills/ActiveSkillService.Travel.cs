namespace Jianxia2.BusinessHost.ActiveSkills;
internal sealed partial class ActiveSkillService
{
    // Temporary travel rule: finish pending casts and short-lived fetters first.
    // No debit/cast/history is discarded, rerolled or synthesized by map travel.
    internal bool TravelIdle(uint id)
    {
        if(!IsSaved||wholeProposalApplying||pendingWholeProposal is not null||wholeLifecyclePending||wholeProposalCommitFaulted||
            wholeUnsavedAdmission is not null)return false;
        if(!state.ActiveSkills.TryGetValue(id,out var owner))return true;
        return owner.PendingCastId.Length==0&&owner.Target.FetterCount==0&&
            (state.AdventurePlayers[id].OrdinaryPractice?.Rounds.All(r=>r.SkillTimeline is null||r.SkillTimeline.Facets.Values.All(f=>f.FetterCount==0))??true)&&
            (state.AdventurePlayers[id].NoviceHunting?.Combat?.Targets.Values.All(t=>t.FetterCount==0)??true);
    }
    // After a travel transaction has published under the same gate. This only
    // retires idle runtime context; there is no source callback or durable write.
    internal void RetireIdleTravelContext(uint id)=>wholeProposalContexts.Remove(id);
}

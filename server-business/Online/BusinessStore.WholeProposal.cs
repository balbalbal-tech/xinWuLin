using Jianxia2.BusinessHost.ActiveSkills;

namespace Jianxia2.BusinessHost;

internal sealed partial class BusinessStore
{
    private bool wholeTransitionPending;
    internal bool HasPreparedWholeHold=>wholeTransitionPending;
    internal bool WholeTransitionUnpublished { get; private set; }
    internal bool WholeTransitionReplacementAttempted { get; private set; }
    // Fault injection occurs after durable replace and before live publication.
    // It is never invoked after mutating any live owner, target or event list.
    internal Action? AfterWholeTransitionReplace { get; set; }
    internal void HoldPreparedWholeTransition()
    {
        if (WholeTransitionUnpublished) throw new InvalidOperationException("whole_proposal_unpublished_snapshot");
        wholeTransitionPending = true;
    }
    internal void WritePreparedWholeTransition(OnlineState proposal, string beforeSha256, Action? validateContext = null)
    {
        if (PendingWantedMapEntry is not null || State.WantedMapEntries.Count != 0) throw new InvalidOperationException("whole_proposal_map_entry_pending");
        if (WholeTransitionUnpublished) throw new InvalidOperationException("whole_proposal_unpublished_snapshot");
        if (PreparedWholeTransition.Fingerprint(State) != beforeSha256)
            throw new InvalidOperationException("whole_proposal_stale");
        wholeTransitionPending = true;
        validateContext?.Invoke();
        WholeTransitionReplacementAttempted = false;
        try { Write(proposal, beforeSha256, validateContext); }
        catch
        {
            // Once replacement was attempted its throwing outcome is uncertain.
            // Never discard or checkpoint stale memory over a possibly new disk.
            if(WholeTransitionReplacementAttempted)WholeTransitionUnpublished=true;
            throw;
        }
        WholeTransitionUnpublished = true;
        AfterWholeTransitionReplace?.Invoke();
        if (PreparedWholeTransition.Fingerprint(State) != beforeSha256)
            throw new InvalidOperationException("whole_proposal_stale_after_replace");
        validateContext?.Invoke();
    }
    internal void LatchWholeTransitionRecoveryRequired()=>WholeTransitionUnpublished=true;
    // Called only by the preallocated, no-throw publication tail or the guarded
    // definite-pre-replace basic discard.
    internal void CompletePreparedWholePublication()
    {
        WholeTransitionUnpublished = false;
        wholeTransitionPending = false;
        WholeTransitionReplacementAttempted = false;
    }
}

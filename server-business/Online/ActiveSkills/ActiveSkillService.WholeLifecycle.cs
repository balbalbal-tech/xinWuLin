using System.Text.Json;

namespace Jianxia2.BusinessHost.ActiveSkills;

// Runtime-only authority. No credential, client claim or persisted epoch enters
// the save schema. The host reader verifies its authenticated selected peer.
internal sealed record WholeHostSession(uint CharacterId, int Generation, long PeerId, long SelectionEpoch);
internal sealed class WholeProposalContext
{
    internal uint CharacterId { get; }
    internal long Epoch { get; }
    internal WholeHostSession? Session { get; }
    internal WholeProposalContext(uint id, long epoch, WholeHostSession? session)
    { CharacterId = id; Epoch = epoch; Session = session; }
}
internal enum WholeLifecycleChange { Movement, MapChanged, ExplicitInterrupt, TargetDeath, TargetDespawn, Logout, SessionReplacement }
internal sealed record WholeLifecycleIntent(uint CharacterId, int Changes, long AtMs, string BeforeSha256);

internal sealed partial class ActiveSkillService
{
    private readonly Dictionary<uint, WholeProposalContext> wholeProposalContexts = [];
    private BusinessStore? wholeProposalStore;
    private Func<uint, WholeHostSession?>? readWholeHostSession;
    private Func<bool>? otherWholeSourcesSaved;
    private WholeLifecycleIntent? pendingWholeLifecycle;
    private bool wholeLifecyclePending;
    private long wholeContextEpoch;
    // Test-only one-shot throw switch; no callback can mutate a runtime graph.
    internal bool InjectNextLifecyclePreparationFailure{get;set;}
    private (uint CharacterId, string Sha256)? wholeUnsavedAdmission;

    // Merely installing the reader does not select this execution mode. The
    // legacy scheduler skips only owners explicitly selected through Begin.
    internal void ConfigureWholeSessionFence(BusinessStore store, Func<uint, WholeHostSession?> readCurrent, Func<bool> otherSourcesSaved)
    {
        if (!ReferenceEquals(store.State, state) || wholeProposalStore is not null)
            throw new InvalidOperationException("whole_proposal_fence_configuration");
        ArgumentNullException.ThrowIfNull(readCurrent); ArgumentNullException.ThrowIfNull(otherSourcesSaved);
        wholeProposalStore = store; readWholeHostSession = readCurrent; otherWholeSourcesSaved = otherSourcesSaved;
    }
    internal WholeProposalContext BeginWholeProposalSession(uint id)
    {
        if (wholeProposalStore is null || readWholeHostSession is null)
            throw new InvalidOperationException("whole_proposal_host_fence_required");
        if (wholeProposalApplying || !IsSaved || pendingWholeProposal is not null || wholeLifecyclePending || wholeProposalCommitFaulted)
            throw new InvalidOperationException("whole_proposal_existing_save_pending");
        if (wholeProposalContexts.ContainsKey(id)) throw new InvalidOperationException("whole_proposal_context_already_bound");
        if (!otherWholeSourcesSaved!()) throw new InvalidOperationException("whole_proposal_other_sources_pending");
        var session = readWholeHostSession(id);
        if (session is null || session.CharacterId != id || session.SelectionEpoch <= 0 || session.PeerId <= 0 ||
            !state.ActiveSkills.TryGetValue(id, out var owner) || owner.Whole is null || owner.Generation != session.Generation)
            throw new InvalidOperationException("whole_proposal_authenticated_session_required");
        if (owner.PendingCastId.Length != 0) throw new InvalidOperationException("whole_proposal_precontext_cast_pending");
        var context = new WholeProposalContext(id, checked(++wholeContextEpoch), session);
        wholeProposalContexts.Add(id, context); return context;
    }
    internal WholeProposalContext CurrentWholeProposalContext(uint id) => wholeProposalContexts[id];
    private void RequireCurrentWholeContext(WholeProposalContext context)
    {
        if (!wholeProposalContexts.TryGetValue(context.CharacterId, out var current) || !ReferenceEquals(current, context))
            throw new InvalidOperationException("whole_proposal_context_stale");
    }
    private string WholeProposalContextCode(PreparedWholeTransition proposal)
    {
        if (proposal.Context is not {} context)
            return wholeProposalStore is not null ? "whole_proposal_context_required" : "";
        if (!wholeProposalContexts.TryGetValue(context.CharacterId, out var current) || !ReferenceEquals(current, context))
            return "whole_proposal_context_stale";
        if (!otherWholeSourcesSaved!()) return "whole_proposal_other_sources_pending";
        if (readWholeHostSession!(context.CharacterId) != context.Session ||
            !state.ActiveSkills.TryGetValue(context.CharacterId, out var owner) ||
            context.Session is {} session && owner.Generation != session.Generation)
            return "whole_proposal_session_stale";
        return "";
    }
    private void RequireWholeProposalContext(PreparedWholeTransition proposal)
    {
        string code = WholeProposalContextCode(proposal);
        if (code.Length != 0) throw new InvalidOperationException(code);
    }
    internal PreparedWholeTransition? PrepareNextWholeTransition(WholeProposalContext context, long now)
    {
        RequireCurrentWholeContext(context);
        if (!otherWholeSourcesSaved!()) throw new InvalidOperationException("whole_proposal_other_sources_pending");
        if (context.Session is null || readWholeHostSession!(context.CharacterId) != context.Session)
            throw new InvalidOperationException("whole_proposal_session_stale");
        return PrepareNextWholeTransitionCore(context.CharacterId, now, context);
    }
    private void RejectLegacyWholeLifecycle(uint id)
    {
        if (wholeProposalApplying) throw new InvalidOperationException("whole_proposal_reentry");
        if (wholeUnsavedAdmission is not null || wholeLifecyclePending || pendingWholeProposal?.Context is not null || wholeProposalCommitFaulted && wholeProposalContexts.Count != 0)
            throw new InvalidOperationException("whole_proposal_other_owner_pending");
        if (wholeProposalContexts.ContainsKey(id)) throw new InvalidOperationException("whole_proposal_staged_lifecycle_required");
    }

    // Called by the gated host before movement, or after observing its own
    // authenticated session revocation/replacement. The old context is retired
    // immediately, including when cancellation sealing/capacity fails. A caller
    // must use CurrentWholeProposalContext for later lifecycle changes/retries.
    // This is a bounded single-owner transaction; another owner must wait.
    internal PreparedWholeTransition PrepareWholeLifecycleTransition(WholeProposalContext context, WholeLifecycleChange change, long now)
    {
        if (wholeProposalApplying) throw new InvalidOperationException("whole_proposal_reentry");
        if (wholeProposalCommitFaulted || wholeProposalStore?.WholeTransitionUnpublished == true)
            throw new InvalidOperationException("whole_proposal_commit_faulted");
        RequireCurrentWholeContext(context);
        if (!Enum.IsDefined(change)) throw new ArgumentOutOfRangeException(nameof(change));
        if (now < 0 || now > DateTimeOffset.MaxValue.ToUnixTimeMilliseconds()) throw new ArgumentOutOfRangeException(nameof(now));
        if (!otherWholeSourcesSaved!()) throw new InvalidOperationException("whole_proposal_other_sources_pending");
        uint id = context.CharacterId;
        if (pendingWholeProposal is {} other && other.CharacterId != id || pendingWholeLifecycle is {} intent && intent.CharacterId != id)
            throw new InvalidOperationException("whole_proposal_other_owner_pending");
        var session = readWholeHostSession!(id);
        if (change == WholeLifecycleChange.Logout)
        {
            if (session is not null) throw new InvalidOperationException("whole_proposal_logout_requires_revoked_session");
        }
        else if (change == WholeLifecycleChange.SessionReplacement)
        {
            if (session is null || session == context.Session && (pendingWholeLifecycle is null || (pendingWholeLifecycle.Changes & (1 << (int)WholeLifecycleChange.SessionReplacement)) == 0) || session.CharacterId != id || session.SelectionEpoch <= 0 ||
                session.PeerId <= 0 || session.Generation != state.ActiveSkills[id].Generation)
                throw new InvalidOperationException("whole_proposal_replacement_session_required");
        }
        else if (session != context.Session || context.Session is null && change is not (WholeLifecycleChange.TargetDeath or WholeLifecycleChange.TargetDespawn))
            throw new InvalidOperationException("whole_proposal_session_stale");

        if(change is WholeLifecycleChange.TargetDeath or WholeLifecycleChange.TargetDespawn&&
            state.ActiveSkills[id].Whole!.Casts.Any(c=>c.CastId==state.ActiveSkills[id].PendingCastId&&(c.Intent.RabbitTarget is not null||c.Intent.PracticeTarget is not null)))
            throw new InvalidOperationException("rabbit_target_lifecycle_owned_by_novice");
        string beforeSha = PreparedWholeTransition.Fingerprint(state);
        if (!IsSaved && pendingWholeProposal is null && !wholeLifecyclePending &&
            (wholeUnsavedAdmission is not {} admission || admission.CharacterId != id || admission.Sha256 != beforeSha))
            throw new InvalidOperationException("whole_proposal_unowned_dirty_state");
        // Never absorb unrelated speculative mutation into a lifecycle retry.
        if (pendingWholeProposal is {} failed && beforeSha != failed.BeforeSha256 ||
            pendingWholeLifecycle is {} prior && beforeSha != prior.BeforeSha256)
            throw new InvalidOperationException("whole_proposal_stale");
        int changes = (pendingWholeLifecycle?.Changes ?? 0) | (1 << (int)change);
        long at = pendingWholeLifecycle?.AtMs ?? now;
        if (pendingWholeProposal is { Lifecycle: true } retry && ReferenceEquals(retry.Context,context) && pendingWholeLifecycle?.Changes == changes && session == context.Session)
            return retry;
        var nextContext = new WholeProposalContext(id, checked(++wholeContextEpoch), session);
        var nextIntent = new WholeLifecycleIntent(id, changes, at, beforeSha);
        wholeProposalStore!.HoldPreparedWholeTransition();
        wholeProposalContexts[id] = nextContext;
        pendingWholeLifecycle = nextIntent; wholeLifecyclePending = true; IsSaved = false;
        if(InjectNextLifecyclePreparationFailure){InjectNextLifecyclePreparationFailure=false;throw new IOException("injected_lifecycle_preseal_failure");}

        BusinessStore.Validate(state);
        byte[] before = PreparedWholeTransition.Serialize(state);
        var next = JsonSerializer.Deserialize<OnlineState>(before, BusinessStore.Json)!;
        bool Has(WholeLifecycleChange kind) => (changes & (1 << (int)kind)) != 0;
        // Deterministic cumulative facts, independent of callback order: death,
        // despawn, then the strongest remaining cancellation. No source RNG runs.
        if (Has(WholeLifecycleChange.TargetDeath)) StageWholeTargetUnavailable(next, id, true, at);
        if (Has(WholeLifecycleChange.TargetDespawn)) StageWholeTargetUnavailable(next, id, false, at);
        var clock = next.ActiveSkills[id].Whole!.Profile.Clock;
        string? reason = Has(WholeLifecycleChange.SessionReplacement) || Has(WholeLifecycleChange.Logout) && clock.CancelOnLogout ? "logout" :
            Has(WholeLifecycleChange.MapChanged) ? "map_changed" : Has(WholeLifecycleChange.ExplicitInterrupt) ? "explicit_interrupt" :
            Has(WholeLifecycleChange.Movement) && clock.CancelOnMovement ? "movement" : null;
        if (reason is not null) StageWholeInterrupt(next, id, reason, at, Has(WholeLifecycleChange.SessionReplacement));
        BusinessStore.Validate(next);
        if (!OnlineSnapshotCapacity.CanCommitStaged(next, OnlineSnapshotCapacity.ProtectedBytes(state)))
            throw new InvalidDataException("whole_proposal_snapshot_capacity");
        var proposal = IssueWholeTransition(id, at, before, next, state.ActiveSkills[id].LastEventId, nextContext, true);
        pendingWholeProposal = proposal;
        return proposal;
    }
}

internal sealed partial class ActiveSkillService
{
    internal bool HasWholeProposalContext(uint id)=>wholeProposalContexts.ContainsKey(id);
    internal IReadOnlyList<uint> WholeProposalOwners()=>wholeProposalContexts.Keys.Order().ToArray();
    internal PreparedWholeTransition? RetainedWholeProposal=>pendingWholeProposal;
    internal uint? HeldWholeOwner=>pendingWholeProposal?.CharacterId??pendingWholeLifecycle?.CharacterId;
    internal bool OwnsWholeHold(uint id)=>HeldWholeOwner==id||wholeUnsavedAdmission?.CharacterId==id;
    internal PreparedWholeTransition RetryRetainedWholeLifecycle(long now)
    {
        if(pendingWholeLifecycle is not {} intent)throw new InvalidOperationException("whole_lifecycle_retry_missing");
        var context=CurrentWholeProposalContext(intent.CharacterId);var session=readWholeHostSession!(intent.CharacterId);
        WholeLifecycleChange change;
        if(session is null)change=WholeLifecycleChange.Logout;
        else if(session!=context.Session||(intent.Changes&(1<<(int)WholeLifecycleChange.SessionReplacement))!=0)change=WholeLifecycleChange.SessionReplacement;
        else change=Enum.GetValues<WholeLifecycleChange>().First(k=>k!=WholeLifecycleChange.Logout&&(intent.Changes&(1<<(int)k))!=0);
        return PrepareWholeLifecycleTransition(context,change,now);
    }
    internal bool WholeProposalHasLifecycle=>wholeLifecyclePending;
    internal bool NeedsWholeLifecycleSeal=>wholeLifecyclePending&&pendingWholeLifecycle is {} intent&&
        (pendingWholeProposal is not {Lifecycle:true} proposal||!ReferenceEquals(proposal.Context,CurrentWholeProposalContext(intent.CharacterId)));
    internal bool IsApplyingWholeProposal=>wholeProposalApplying;
    // Constructor-only offline recovery. It cannot attach an old accepted cast
    // to a newly authenticated session or run any offline source impact.
    internal WholeTransitionApplyResult RecoverColdOrdinaryOwner(BusinessStore store,uint id,long now)
    {
        if(readWholeHostSession!(id) is not null||wholeProposalContexts.ContainsKey(id)||
            !IsOrdinaryOwner(state,id))throw new InvalidOperationException("whole_cold_recovery_scope");
        var context=new WholeProposalContext(id,checked(++wholeContextEpoch),null);
        wholeProposalContexts.Add(id,context);
        var proposal=PrepareWholeLifecycleTransition(context,WholeLifecycleChange.Logout,now);
        return ApplyWholeTransition(store,proposal);
    }
}

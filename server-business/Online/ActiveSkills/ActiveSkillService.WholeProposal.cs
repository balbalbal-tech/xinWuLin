using System.Security.Cryptography;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Jianxia2.Shared;

namespace Jianxia2.BusinessHost.ActiveSkills;

// Not a wire/save schema or a new target admission. Only this service instance
// can apply its opaque proposal; callers receive immutable metadata or copies.
internal sealed class PreparedWholeTransition
{
    private readonly ActiveSkillService owner;
    private readonly byte[] after;
    internal string BeforeSha256 { get; }
    internal string AfterSha256 { get; }
    internal uint CharacterId { get; }
    internal long PreparedAtMs { get; }
    internal IReadOnlyList<ActiveSkillEvent> Events { get; }
    internal bool Applied { get; private set; }
    internal bool Discarded { get; private set; }
    internal bool RabbitBasic { get; }
    internal WholeProposalContext? Context { get; }
    internal bool Lifecycle { get; }
    internal bool PublishNotice { get; }

    internal PreparedWholeTransition(ActiveSkillService owner, uint id, long now, byte[] before, OnlineState next, long eventCursor, WholeProposalContext? context = null, bool lifecycle = false, bool rabbitBasic = false)
    {
        RabbitBasic = rabbitBasic;
        this.owner = owner; CharacterId = id; PreparedAtMs = now; Context = context; Lifecycle = lifecycle;
        BeforeSha256 = Digest(before); after = Serialize(next); AfterSha256 = Digest(after);
        PublishNotice = BeforeSha256 != AfterSha256;
        Events = Array.AsReadOnly(next.ActiveSkills[id].Events.Where(e => e.EventId > eventCursor).ToArray());
    }
    internal OnlineState CopySnapshot() => JsonSerializer.Deserialize<OnlineState>(after, BusinessStore.Json)!;
    internal bool BelongsTo(ActiveSkillService service) => ReferenceEquals(owner, service);
    internal void MarkApplied() => Applied = true;
    internal void MarkDiscarded() => Discarded = true;
    internal static byte[] Serialize(OnlineState state) => JsonSerializer.SerializeToUtf8Bytes(state, BusinessStore.Json);
    internal static string Fingerprint(OnlineState state) => Digest(Serialize(state));
    private static string Digest(byte[] bytes) => Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
}

internal sealed class WholeProposalIdentity
{
    // Immutable identity observations, not an extra mutable graph owner. Weak
    // anchors fence first apply and retries without retaining replaced graphs.
    private readonly WeakReference<object>?[] anchors;
    private static object?[] Observe(OnlineState state,uint id)
    {
        var p=state.AdventurePlayers[id];var a=state.Gameplay.Actors[id];var s=state.ActiveSkills[id];
        return [state,state.Gameplay,state.AdventurePlayers,state.Gameplay.Actors,p,a,state.ActiveSkills,s,
            state.ActiveSkillWorld,p.NoviceHunting,p.OrdinaryPractice,p.CombatResources,s.Whole,s.Target,
            ..state.ActiveSkills.OrderBy(x=>x.Key).Select(x=>(object)x.Value)];
    }
    internal WholeProposalIdentity(OnlineState state,uint id)=>anchors=Observe(state,id).Select(x=>x is null?null:new WeakReference<object>(x)).ToArray();
    internal bool Matches(OnlineState state,uint id)
    {
        object?[] current;
        try{current=Observe(state,id);}catch(Exception e)when(e is KeyNotFoundException or NullReferenceException){return false;}
        if(current.Length!=anchors.Length)return false;
        for(int n=0;n<anchors.Length;n++)
            if(anchors[n] is {} anchor? !anchor.TryGetTarget(out var old)||!ReferenceEquals(old,current[n]):current[n] is not null)return false;
        return true;
    }
}

internal sealed record WholeTransitionApplyResult(bool Applied, bool Saved, string Code);

internal sealed partial class ActiveSkillService
{
    private PreparedWholeTransition? pendingWholeProposal;
    private readonly ConditionalWeakTable<PreparedWholeTransition, WholeProposalIdentity> issuedWholeProposals = new();
    private PreparedWholeTransition IssueWholeTransition(uint id, long now, byte[] before, OnlineState next, long eventCursor,
        WholeProposalContext? context = null, bool lifecycle = false, bool rabbitBasic = false)
    {
        var proposal = new PreparedWholeTransition(this, id, now, before, next, eventCursor, context, lifecycle, rabbitBasic);
        issuedWholeProposals.Add(proposal, new WholeProposalIdentity(state,id)); return proposal;
    }
    private bool wholeProposalCommitFaulted, wholeProposalApplying;
    internal bool WholeProposalFaulted => wholeProposalCommitFaulted;

    // Full-state clone, source evaluation, event allocation and cold validation
    // all precede any live mutation or store callback. An unsaved root admission
    // cannot prepare an impact. The live adapter calls this under the host gate;
    // unpromoted legacy owners keep their original scheduling path.
    internal PreparedWholeTransition? PrepareNextWholeTransition(uint id, long now)
    {
        if (wholeProposalStore is not null) throw new InvalidOperationException("whole_proposal_context_required");
        return PrepareNextWholeTransitionCore(id, now, null);
    }
    private PreparedWholeTransition? PrepareNextWholeTransitionCore(uint id, long now, WholeProposalContext? context)
    {
        if (!IsSaved || pendingWholeProposal is not null || wholeProposalCommitFaulted || wholeProposalApplying)
            throw new InvalidOperationException("whole_proposal_existing_save_pending");
        if (now < 0 || now > DateTimeOffset.MaxValue.ToUnixTimeMilliseconds())
            throw new ArgumentOutOfRangeException(nameof(now));
        if (!state.ActiveSkills.TryGetValue(id, out var held) || held.Whole is null) return null;
        BusinessStore.Validate(state);
        byte[] before = PreparedWholeTransition.Serialize(state);
        var next = JsonSerializer.Deserialize<OnlineState>(before, BusinessStore.Json)!;
        if (!AdvanceWholeTransition(next, id, next.ActiveSkills[id], now, true)) return null;
        next.ActiveSkillWorld!.Revision = checked(next.ActiveSkillWorld.Revision + 1);
        BusinessStore.Validate(next);
        if (!OnlineSnapshotCapacity.CanCommitStaged(next, OnlineSnapshotCapacity.ProtectedBytes(state)))
            throw new InvalidDataException("whole_proposal_snapshot_capacity");
        return IssueWholeTransition(id, now, before, next, held.LastEventId, context);
    }

    // Synchronous host-gate operation. Do not retain a cast/slot/target reference
    // across success: resolve the next operation from canonical IDs again.
    // A failed replacement can retry this same sealed result, never another roll.
    internal WholeTransitionApplyResult ApplyWholeTransition(BusinessStore store, PreparedWholeTransition proposal)
    {
        if (wholeProposalApplying) return new(false, IsSaved, "whole_proposal_reentry");
        if (wholeProposalCommitFaulted) return new(false, false, "whole_proposal_commit_faulted");
        if (!ReferenceEquals(store.State, state) || !proposal.BelongsTo(this) || !issuedWholeProposals.TryGetValue(proposal, out var issuedIdentity))
            return new(false, IsSaved, "whole_proposal_wrong_owner");
        if (proposal.Applied) return new(false, IsSaved, "whole_proposal_already_applied");
        if (proposal.Discarded) return new(false, IsSaved, "whole_proposal_discarded");
        string contextCode = WholeProposalContextCode(proposal);
        if (contextCode.Length != 0) return new(false, IsSaved, contextCode);
        if (pendingWholeProposal is not null && !ReferenceEquals(pendingWholeProposal, proposal))
            return new(false, false, "whole_proposal_retry_required");
        if (!IsSaved && pendingWholeProposal is null && !proposal.Lifecycle) return new(false, false, "whole_proposal_existing_save_pending");
        if (PreparedWholeTransition.Fingerprint(state) != proposal.BeforeSha256)
            return new(false, IsSaved, "whole_proposal_stale");
        if(!issuedIdentity.Matches(state,proposal.CharacterId))
        {
            store.LatchWholeTransitionRecoveryRequired();wholeProposalCommitFaulted=true;IsSaved=false;pendingWholeProposal=proposal;
            return new(false,false,"whole_proposal_commit_faulted");
        }
        wholeProposalApplying = true;
        try
        {
            var next = proposal.CopySnapshot();
            BusinessStore.Validate(next);
            if (PreparedWholeTransition.Fingerprint(next) != proposal.AfterSha256)
                throw new InvalidDataException("whole_proposal_corrupt");
            // Preserve unrelated live owner references. The new owner/world have
            // no alias to the proposal, returned copies, or old live subgraph.
            var owners = new Dictionary<uint, StoredActiveSkillOwner>(state.ActiveSkills)
                { [proposal.CharacterId] = next.ActiveSkills[proposal.CharacterId] };
            var notices = new HashSet<uint>(wholeMutationNotices);
            if (proposal.PublishNotice) notices.Add(proposal.CharacterId);
            notices.UnionWith(failedCheckpointOwners);
            notices.UnionWith(recoveryNotices);
            var player = state.AdventurePlayers[proposal.CharacterId];
            var actor = state.Gameplay.Actors[proposal.CharacterId];
            var nextPlayer = next.AdventurePlayers[proposal.CharacterId];
            var nextActor = next.Gameplay.Actors[proposal.CharacterId];
            var gameplay=state.Gameplay;var players=state.AdventurePlayers;var actors=gameplay.Actors;
            var heldOwners=state.ActiveSkills;var heldOwner=heldOwners[proposal.CharacterId];var heldWorld=state.ActiveSkillWorld;
            var heldHunting=player.NoviceHunting;var heldPractice=player.OrdinaryPractice;var heldResources=player.CombatResources;
            // Value-equal graph replacement is still an identity change. It must
            // not redirect publication into a no-longer-canonical player/actor.
            void ValidateHeldIdentity()
            {
                if(!issuedIdentity.Matches(state,proposal.CharacterId)||!ReferenceEquals(store.State,state)||!ReferenceEquals(state.Gameplay,gameplay)||
                    !ReferenceEquals(state.AdventurePlayers,players)||!ReferenceEquals(gameplay.Actors,actors)||
                    !ReferenceEquals(players[proposal.CharacterId],player)||!ReferenceEquals(actors[proposal.CharacterId],actor)||
                    !ReferenceEquals(state.ActiveSkills,heldOwners)||!ReferenceEquals(heldOwners[proposal.CharacterId],heldOwner)||
                    !ReferenceEquals(state.ActiveSkillWorld,heldWorld)||!ReferenceEquals(player.NoviceHunting,heldHunting)||
                    !ReferenceEquals(player.OrdinaryPractice,heldPractice)||!ReferenceEquals(player.CombatResources,heldResources))throw new InvalidOperationException("whole_proposal_canonical_identity_changed");
                if(proposal.Context is not null)RequireWholeProposalContext(proposal);
            }
            var success = new WholeTransitionApplyResult(true, true, "");
            store.WritePreparedWholeTransition(next, proposal.BeforeSha256,ValidateHeldIdentity);
            // No allocations, delegates, validation or user callbacks below.
            player.NoviceHunting = nextPlayer.NoviceHunting;
            player.OrdinaryPractice = nextPlayer.OrdinaryPractice;
            player.Experience = nextPlayer.Experience;
            player.Revision = nextPlayer.Revision;
            actor.Revision = nextActor.Revision;
            state.ActiveSkills = owners;
            state.ActiveSkillWorld = next.ActiveSkillWorld;
            wholeMutationNotices = notices;
            failedCheckpointOwners.Clear();
            recoveryNotices.Clear();
            proposal.MarkApplied();
            pendingWholeProposal = null;
            wholeLifecyclePending = false;
            pendingWholeLifecycle = null;
            wholeUnsavedAdmission = null;
            IsSaved = true;
            store.CompletePreparedWholePublication();
            return success;
        }
        catch (Exception error)
        {
            if(error is InvalidOperationException&&error.Message=="whole_proposal_canonical_identity_changed")store.LatchWholeTransitionRecoveryRequired();
            pendingWholeProposal = proposal;
            IsSaved = false;
            if (store.WholeTransitionUnpublished) wholeProposalCommitFaulted = true;
            return new(false, false, wholeProposalCommitFaulted ? "whole_proposal_commit_faulted" : "whole_proposal_save_failed");
        }
        finally { wholeProposalApplying = false; }
    }
}

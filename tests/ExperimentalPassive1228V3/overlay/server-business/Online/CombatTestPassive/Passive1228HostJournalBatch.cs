using System.Diagnostics.CodeAnalysis;
using System.Text.Json;

namespace Jianxia2.BusinessHost.CombatTestPassive;

// Private full-snapshot construction only. No file I/O, publication or trusted
// clock is supplied here. The caller must obtain finalAuthority from the actual
// same-snapshot independent Host source projector, never a synthetic provider.
internal static class Passive1228HostJournalBatch
{
    internal static (StoredCombatTestPassive1228Journal Journal, PassiveState State) Prepare(
        StoredCombatTestPassive1228Journal before, PassiveState validatedPrior,
        IReadOnlyList<PassiveProposal> proposals, ICombatTestPassive1228ReplayAuthority finalAuthority)
    {
        ArgumentNullException.ThrowIfNull(finalAuthority);
        Need(before is not null && validatedPrior is not null && proposals is not null &&
            proposals.Count <= SelectedPassive1228.MaximumEntries, "shape");
        // Re-read the complete storage shape instead of relying on a digest-only
        // check of a mutable object graph. The original frozen journal is untouched.
        before = CombatTestPassive1228Journal.ReadBounded(JsonSerializer.SerializeToUtf8Bytes(before));
        Need(before.Entries.Count == validatedPrior.Sequence &&
            before.FinalStateSha256 == SelectedPassive1228.Digest(validatedPrior), "prior_identity");
        List<PassiveEntry> entries = [..before.Entries];
        PassiveState current = validatedPrior;
        foreach (var proposal in proposals)
        {
            Need(proposal is not null && proposal.State is not null, "proposal_shape");
            if (proposal.Replay)
            {
                Need(proposal.Entry is null && proposal.State == current, "noop_changed_state");
                continue;
            }
            Need(proposal.Entry is not null && entries.Count < SelectedPassive1228.MaximumEntries &&
                proposal.Entry.Sequence == checked(current.Sequence + 1) &&
                proposal.Entry.Sequence == entries.Count + 1 &&
                proposal.Entry.BeforeDigest == SelectedPassive1228.Digest(current) &&
                proposal.Entry.AfterDigest == SelectedPassive1228.Digest(proposal.State), "entry_chain");
            entries.Add(proposal.Entry!); current = proposal.State;
        }
        var candidate = before with { Entries = entries, FinalStateSha256 = SelectedPassive1228.Digest(current) };
        candidate = CombatTestPassive1228Journal.ReadBounded(JsonSerializer.SerializeToUtf8Bytes(candidate));
        // Completeness is meaningful only at the final same-snapshot boundary.
        // This also validates an all-noop batch against the independent source.
        var replayed = CombatTestPassive1228Journal.Replay(candidate, finalAuthority);
        Need(replayed == current, "replayed_state_mismatch");
        return (candidate, replayed);
    }

    private static void Need([DoesNotReturnIf(false)] bool okay, string code)
    { if (!okay) throw new InvalidDataException("passive1228_host_batch_" + code); }
}

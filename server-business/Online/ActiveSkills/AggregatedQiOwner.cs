using System.Collections.Immutable;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Jianxia2.BusinessHost.ActiveSkills;

// NEW isolated candidate reducer. It is not registered in OnlineState or any packet.
// Witness validation below is structural, not proof of a committed/live parent.
// A future same-owner whole-transition adapter MUST validate the actual parent.
internal enum AggregatedQiReason { LieyangAcceptedCost = 1, YangyanPrimaryCommittedGain = 2 }
internal enum AggregatedQiParentPhase { AcceptedProposal = 1, CommittedPrimary = 2 }
internal enum AggregatedQiPrimaryOutcome { NotApplicable = 0, Hit = 1, Miss = 2 }

internal sealed record AggregatedQiActivation(uint CharacterId, int CharacterGeneration, long FirstCastSequence,
    string ActivationOperationId, string ParentDefinitionId);
internal sealed record AggregatedQiWitness(
    string OperationId, string ParentDefinitionId, long ParentSequence, int RootOrdinal,
    uint CharacterId, int CharacterGeneration, string MovementSession,
    long TargetEntityId, long TargetCreation, string TargetSession,
    AggregatedQiParentPhase Phase, AggregatedQiPrimaryOutcome Outcome,
    string ParentWitnessDigest, long WholeOwnerRevisionBefore, long CommittedAtMilliseconds);
internal sealed record AggregatedQiReceipt(
    int Version, string PolicyId, string PolicySha256, long ResourceSequence,
    AggregatedQiReason Reason, AggregatedQiWitness Parent, string ChangeDigest,
    bool StartsResourceLedger, int CurrentBefore, long RevisionBefore,
    int RequestedDelta, int AppliedDelta, int CurrentAfter, long RevisionAfter,
    long WholeOwnerRevisionAfter);
internal sealed record AggregatedQiOwner(
    int Version, string PolicyId, string PolicySha256, AggregatedQiActivation Activation,
    int Current, long Revision, ImmutableArray<AggregatedQiReceipt> Receipts);
internal sealed record AggregatedQiProposal(
    AggregatedQiOwner After, AggregatedQiReceipt Receipt, bool IsReplay)
{
    internal bool IsPublished => false;
    internal bool RequiresSameWholeTransition => true;
}

internal static class AggregatedQiReducer
{
    internal const int Initial = Jianxia2.Shared.MobileAggregatedQiRootContract.Initial, Capacity = Jianxia2.Shared.MobileAggregatedQiRootContract.Capacity, MaximumReceipts = 4096;
    internal const string PolicyId = Jianxia2.Shared.MobileAggregatedQiRootContract.PolicyId;
    internal const string YangyanDefinition = Jianxia2.Shared.MobileAggregatedQiRootContract.YangyanDefinitionId;
    internal const string LieyangDefinition = Jianxia2.Shared.MobileAggregatedQiRootContract.LieyangDefinitionId;
    internal const string CanonicalRules = Jianxia2.Shared.MobileAggregatedQiRootContract.CanonicalRules;
    internal static string PolicySha256 => Jianxia2.Shared.MobileAggregatedQiRootContract.PolicySha256;

    // Pure activation proposal. The host must persist this in the first opted-in
    // acceptance whole commit, even when the first root is cancelled pre-primary.
    internal static AggregatedQiOwner Activate(AggregatedQiOwner? owner, AggregatedQiActivation activation)
    {
        ValidateActivation(activation);
        if (owner is not null)
        {
            Validate(owner);
            if (owner.Activation != activation) throw new InvalidOperationException("aggregated_qi_activation_conflict");
            return owner;
        }
        return new(1, PolicyId, PolicySha256, activation, Initial, 0, ImmutableArray<AggregatedQiReceipt>.Empty);
    }

    internal static AggregatedQiProposal Stage(AggregatedQiOwner owner, AggregatedQiActivation activation,
        AggregatedQiReason reason, AggregatedQiWitness witness, long expectedResourceRevision)
    {
        ArgumentNullException.ThrowIfNull(owner);
        ValidateActivation(activation);
        ValidateWitness(activation, reason, witness);
        Validate(owner);
        if (owner.Activation != activation) throw new InvalidOperationException("aggregated_qi_activation_conflict");
        var previous = owner.Receipts.FirstOrDefault(r => r.Parent.OperationId == witness.OperationId);
        if (previous is not null)
        {
            if (previous.Reason != reason || previous.Parent != witness ||
                previous.ChangeDigest != ChangeDigest(activation, reason, witness))
                throw new InvalidOperationException("aggregated_qi_replay_conflict");
            return new(owner, previous, true);
        }
        long revision = owner.Revision;
        int current = owner.Current;
        if (expectedResourceRevision != revision) throw new InvalidOperationException("aggregated_qi_stale_revision");
        if (owner.Receipts.Length >= MaximumReceipts)
            throw new InvalidOperationException("aggregated_qi_receipt_capacity");
        if (owner.Receipts.LastOrDefault() is { } last &&
            (witness.ParentSequence <= last.Parent.ParentSequence ||
             witness.CommittedAtMilliseconds < last.Parent.CommittedAtMilliseconds ||
             witness.WholeOwnerRevisionBefore < last.WholeOwnerRevisionAfter))
            throw new InvalidOperationException("aggregated_qi_parent_order");
        int requested = reason == AggregatedQiReason.LieyangAcceptedCost ? -1 : 1;
        if (current + requested < 0) throw new InvalidOperationException("aggregated_qi_insufficient");
        int after = Math.Min(Capacity, current + requested);
        var receipt = new AggregatedQiReceipt(1, PolicyId, PolicySha256, checked(revision + 1), reason,
            witness, ChangeDigest(activation, reason, witness), revision == 0, current, revision,
            requested, after - current, after, checked(revision + 1), checked(witness.WholeOwnerRevisionBefore + 1));
        var next = new AggregatedQiOwner(1, PolicyId, PolicySha256, activation, after, receipt.RevisionAfter,
            owner.Receipts.Add(receipt));
        Validate(next);
        return new(next, receipt, false);
    }

    // Cold validation recomputes the resource ledger; never grants/refills on load.
    internal static void Validate(AggregatedQiOwner owner)
    {
        ArgumentNullException.ThrowIfNull(owner);
        try { ValidateActivation(owner.Activation); }
        catch (Exception e) when (e is ArgumentException or InvalidOperationException)
        { throw new InvalidDataException("aggregated_qi_owner_shape", e); }
        if (owner.Version != 1 || owner.PolicyId != PolicyId || owner.PolicySha256 != PolicySha256 ||
            owner.Receipts.IsDefault || owner.Receipts.Length > MaximumReceipts ||
            owner.Revision != owner.Receipts.Length)
            throw new InvalidDataException("aggregated_qi_owner_shape");
        int current = Initial;
        long revision = 0, parentSequence = 0, time = 0, wholeRevision = 0;
        var operations = new HashSet<string>(StringComparer.Ordinal);
        foreach (var r in owner.Receipts)
        {
            if (r is null) throw new InvalidDataException("aggregated_qi_receipt_shape");
            try { ValidateWitness(owner.Activation, r.Reason, r.Parent); }
            catch (Exception e) when (e is ArgumentException or InvalidOperationException)
            { throw new InvalidDataException("aggregated_qi_receipt_parent", e); }
            int requested = r.Reason == AggregatedQiReason.LieyangAcceptedCost ? -1 : 1;
            int after = Math.Min(Capacity, current + requested);
            if (r.Version != 1 || r.PolicyId != PolicyId || r.PolicySha256 != PolicySha256 ||
                r.ResourceSequence != revision + 1 || r.RevisionBefore != revision ||
                r.RevisionAfter != revision + 1 || r.StartsResourceLedger != (revision == 0) ||
                r.CurrentBefore != current || after < 0 || r.CurrentAfter != after ||
                r.RequestedDelta != requested || r.AppliedDelta != after - current ||
                r.ChangeDigest != ChangeDigest(owner.Activation, r.Reason, r.Parent) ||
                !operations.Add(r.Parent.OperationId) || r.Parent.ParentSequence <= parentSequence ||
                r.Parent.CommittedAtMilliseconds < time || r.Parent.WholeOwnerRevisionBefore < wholeRevision ||
                r.Parent.WholeOwnerRevisionBefore == long.MaxValue ||
                r.WholeOwnerRevisionAfter != r.Parent.WholeOwnerRevisionBefore + 1)
                throw new InvalidDataException("aggregated_qi_receipt_history");
            current = after; revision++; parentSequence = r.Parent.ParentSequence;
            time = r.Parent.CommittedAtMilliseconds; wholeRevision = r.WholeOwnerRevisionAfter;
        }
        if (owner.Current != current || owner.Revision != revision)
            throw new InvalidDataException("aggregated_qi_owner_history");
    }

    private static void ValidateActivation(AggregatedQiActivation activation)
    {
        ArgumentNullException.ThrowIfNull(activation);
        if (activation.CharacterId == 0 || activation.CharacterGeneration <= 0 || activation.FirstCastSequence < 1 ||
            !ExactHex(activation.ActivationOperationId, 64) ||
            activation.ParentDefinitionId is not (YangyanDefinition or LieyangDefinition))
            throw new InvalidOperationException("aggregated_qi_activation_shape");
    }
    private static bool ExactHex(string? value, int length) =>
        value is not null && value.Length == length && value.All(char.IsAsciiHexDigit);
    private static void ValidateWitness(AggregatedQiActivation activation, AggregatedQiReason reason, AggregatedQiWitness w)
    {
        ArgumentNullException.ThrowIfNull(w);
        if (!ExactHex(w.OperationId, 64) || !ExactHex(w.ParentWitnessDigest, 64) ||
            !ExactHex(w.MovementSession, 32) || !ExactHex(w.TargetSession, 32) ||
            w.CharacterId != activation.CharacterId || w.CharacterGeneration != activation.CharacterGeneration ||
            w.ParentSequence < activation.FirstCastSequence || w.TargetEntityId < 1 || w.TargetCreation < 1 ||
            w.WholeOwnerRevisionBefore is < 1 or long.MaxValue || w.CommittedAtMilliseconds < 0)
            throw new InvalidOperationException("aggregated_qi_parent_identity");
        if (w.ParentSequence == activation.FirstCastSequence &&
            (w.OperationId != activation.ActivationOperationId || w.ParentDefinitionId != activation.ParentDefinitionId))
            throw new InvalidOperationException("aggregated_qi_activation_parent");
        bool shape = reason switch
        {
            AggregatedQiReason.LieyangAcceptedCost =>
                w.ParentDefinitionId == LieyangDefinition && w.RootOrdinal == 0 &&
                w.Phase == AggregatedQiParentPhase.AcceptedProposal &&
                w.Outcome == AggregatedQiPrimaryOutcome.NotApplicable,
            AggregatedQiReason.YangyanPrimaryCommittedGain =>
                w.ParentDefinitionId == YangyanDefinition && w.RootOrdinal == 1 &&
                w.Phase == AggregatedQiParentPhase.CommittedPrimary &&
                w.Outcome is AggregatedQiPrimaryOutcome.Hit or AggregatedQiPrimaryOutcome.Miss,
            _ => false
        };
        if (!shape) throw new InvalidOperationException("aggregated_qi_parent_phase");
    }
    private static string ChangeDigest(AggregatedQiActivation activation, AggregatedQiReason reason, AggregatedQiWitness witness) =>
        Digest(JsonSerializer.Serialize(new { PolicyId, PolicySha256, Activation = activation, Reason = reason, Parent = witness }));
    private static string Digest(string text) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text))).ToLowerInvariant();
}

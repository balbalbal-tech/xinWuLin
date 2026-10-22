using System.Collections.Immutable;

namespace Jianxia2.Shared;

// Structural data, never proof that a live source root or durable HP commit exists.
// The future Host adapter must rebuild these facts from its held owners.
public sealed record MobileLieyangSlowTarget(uint Uid, uint Map, long Creation, string Session,
    ulong RootCharacter, ulong RootGeneration, ulong RootSelectionEpoch);
public sealed record MobileLieyangSlowClock(string Boot, long Timestamp, long Frequency);
public sealed record MobileLieyangSlowParent(string DefinitionId, int RootSource, int ImpactSource,
    int Level, int Ordinal, uint Character, int CharacterGeneration, string MovementSession,
    string Operation, long Sequence, uint Serial, string AcceptedDigest, string ImpactDigest,
    long PlayerRevisionBefore, long TargetRevisionBefore, long HpBefore, long Damage, long HpAfter,
    MobileLieyangSlowTarget Target);
public enum MobileLieyangSlowDisposition { Started, SuppressedActive, Ineligible, CapacityReached, Replay }
public enum MobileLieyangSlowRetirement { Expired, Death, ActivatorScopeExit, TargetReplaced, Recovery }
public sealed record MobileLieyangSlowLease(MobileLieyangSlowParent Parent, long Started, long Ends);
public sealed record MobileLieyangSlowReceipt(MobileLieyangSlowParent Parent,
    MobileLieyangSlowDisposition Disposition, long ObservedTimestamp);

// Non-serialised process state. A private durable audit is a different type and
// must not be deserialised into this owner after startup.
public sealed class MobileLieyangSlowOwner
{
    public MobileLieyangSlowTarget Target { get; }
    public string Boot { get; }
    public long Frequency { get; }
    public long Revision { get; }
    public long SpeedVersion { get; }
    public long LastTimestamp { get; }
    public MobileLieyangSlowLease? Lease { get; }
    public ImmutableArray<MobileLieyangSlowReceipt> Receipts { get; }
    public float Speed => Lease is null ? MobileLieyangSlowContract.BaseSpeed : MobileLieyangSlowContract.SlowSpeed;
    internal MobileLieyangSlowOwner(MobileLieyangSlowTarget target, string boot, long frequency,
        long revision, long speedVersion, long lastTimestamp, MobileLieyangSlowLease? lease,
        ImmutableArray<MobileLieyangSlowReceipt> receipts)
        => (Target, Boot, Frequency, Revision, SpeedVersion, LastTimestamp, Lease, Receipts) =
            (target, boot, frequency, revision, speedVersion, lastTimestamp, lease, receipts);
}
public sealed class MobileLieyangSlowProposal
{
    public MobileLieyangSlowOwner Expected { get; }
    public MobileLieyangSlowOwner After { get; }
    public MobileLieyangSlowDisposition? Disposition { get; }
    public MobileLieyangSlowRetirement? Retirement { get; }
    public bool ChangesSpeed => Expected.SpeedVersion != After.SpeedVersion;
    public bool GrantsExecutionAuthority => false;
    public bool RequiresSameHpWholeCommit => Disposition is not null;
    internal MobileLieyangSlowProposal(MobileLieyangSlowOwner expected, MobileLieyangSlowOwner after,
        MobileLieyangSlowDisposition? disposition = null, MobileLieyangSlowRetirement? retirement = null)
        => (Expected, After, Disposition, Retirement) = (expected, after, disposition, retirement);
}

public static class MobileLieyangSlowReducer
{
    public static MobileLieyangSlowOwner Create(MobileLieyangSlowTarget target, MobileLieyangSlowClock now)
    {
        ValidateTarget(target); ValidateClock(now);
        return new(target, now.Boot, now.Frequency, 0, 0, now.Timestamp, null, []);
    }
    // References act only as a local compare-and-swap fence. Committing this
    // pure proposal does not write source HP, a metric position, a save or wire.
    public static MobileLieyangSlowOwner Commit(MobileLieyangSlowOwner current, MobileLieyangSlowProposal proposal)
    {
        ArgumentNullException.ThrowIfNull(proposal);
        if (!ReferenceEquals(current, proposal.Expected)) throw new InvalidOperationException("lieyang_slow_stale_proposal");
        return proposal.After;
    }
    public static MobileLieyangSlowProposal Stage(MobileLieyangSlowOwner owner, MobileLieyangSlowParent parent,
        MobileLieyangSlowClock now, long expectedRevision, bool enabled, bool chaseEnabled)
    {
        ArgumentNullException.ThrowIfNull(owner); ValidateParent(parent); ValidateClock(owner, now);
        if (parent.Target != owner.Target) throw new InvalidOperationException("lieyang_slow_target_binding");
        var prior = owner.Receipts.FirstOrDefault(r => SameOperation(r.Parent, parent));
        if (prior is not null)
        {
            if (prior.Parent != parent) throw new InvalidOperationException("lieyang_slow_replay_conflict");
            return new(owner, owner, MobileLieyangSlowDisposition.Replay);
        }
        RequireRevision(owner, expectedRevision);
        if (owner.Lease is not null && now.Timestamp >= owner.Lease.Ends)
            throw new InvalidOperationException("lieyang_slow_expiry_must_publish_first");
        if (owner.Receipts.Length >= MobileLieyangSlowContract.MaximumProcessReceipts)
            return new(owner, owner, MobileLieyangSlowDisposition.CapacityReached);
        bool eligible = enabled && chaseEnabled && MobileAggregatedQiRecoveryContract.ExecutionFamilyId(parent.DefinitionId) == MobileLieyangSlowContract.DefinitionId &&
            parent.RootSource == 1056 && parent.ImpactSource == 1069 && parent.Level == 1 && parent.Ordinal == 2 &&
            parent.Damage > 0 && parent.HpAfter > 0;
        var disposition = !eligible ? MobileLieyangSlowDisposition.Ineligible :
            owner.Lease is null ? MobileLieyangSlowDisposition.Started : MobileLieyangSlowDisposition.SuppressedActive;
        var lease = owner.Lease;
        long version = owner.SpeedVersion;
        if (disposition == MobileLieyangSlowDisposition.Started)
        {
            long duration = checked(now.Frequency * 3);
            lease = new(parent, now.Timestamp, checked(now.Timestamp + duration));
            version = checked(version + 1);
        }
        var after = new MobileLieyangSlowOwner(owner.Target, owner.Boot, owner.Frequency,
            checked(owner.Revision + 1), version, now.Timestamp, lease,
            owner.Receipts.Add(new(parent, disposition, now.Timestamp)));
        return new(owner, after, disposition);
    }
    public static MobileLieyangSlowProposal Retire(MobileLieyangSlowOwner owner, MobileLieyangSlowClock now,
        long expectedRevision, MobileLieyangSlowRetirement reason)
    {
        ArgumentNullException.ThrowIfNull(owner); ValidateClock(owner, now); RequireRevision(owner, expectedRevision);
        if (!Enum.IsDefined(reason)) throw new InvalidOperationException("lieyang_slow_retirement_reason");
        if (reason == MobileLieyangSlowRetirement.Expired && owner.Lease is not null && now.Timestamp < owner.Lease.Ends)
            throw new InvalidOperationException("lieyang_slow_not_expired");
        if (owner.Lease is null) return new(owner, owner, retirement: reason);
        return new(owner, new(owner.Target, owner.Boot, owner.Frequency, checked(owner.Revision + 1),
            checked(owner.SpeedVersion + 1), now.Timestamp, null, owner.Receipts), retirement: reason);
    }
    private static bool SameOperation(MobileLieyangSlowParent left, MobileLieyangSlowParent right) =>
        left.Character == right.Character && left.CharacterGeneration == right.CharacterGeneration && left.Operation == right.Operation;
    private static void RequireRevision(MobileLieyangSlowOwner owner, long expected)
    {
        if (expected != owner.Revision) throw new InvalidOperationException("lieyang_slow_stale_revision");
    }
    private static void ValidateTarget(MobileLieyangSlowTarget t)
    {
        if (t is null || t.Uid != 28732 || t.Map != 8 || t.Creation < 1 ||
            !MobileLieyangSlowContract.Hex(t.Session, 32) || t.RootCharacter != t.Uid ||
            t.RootGeneration == 0 || t.RootSelectionEpoch == 0)
            throw new InvalidOperationException("lieyang_slow_target_identity");
    }
    private static void ValidateClock(MobileLieyangSlowClock c)
    {
        if (c is null || !MobileLieyangSlowContract.Hex(c.Boot, 32) || c.Timestamp < 0 ||
            c.Frequency < 1 || c.Frequency > long.MaxValue / 3)
            throw new InvalidOperationException("lieyang_slow_clock_identity");
    }
    private static void ValidateClock(MobileLieyangSlowOwner o, MobileLieyangSlowClock c)
    {
        ValidateClock(c);
        if (c.Boot != o.Boot || c.Frequency != o.Frequency || c.Timestamp < o.LastTimestamp)
            throw new InvalidOperationException("lieyang_slow_clock_lifetime");
    }
    private static void ValidateParent(MobileLieyangSlowParent p)
    {
        if (p is null || string.IsNullOrEmpty(p.DefinitionId) || p.RootSource < 1 || p.ImpactSource < 1 ||
            p.Level < 1 || p.Ordinal < 1 || p.Character == 0 || p.CharacterGeneration < 1 ||
            !MobileLieyangSlowContract.Hex(p.MovementSession, 32) || !MobileLieyangSlowContract.Hex(p.Operation, 64) ||
            !MobileLieyangSlowContract.Hex(p.AcceptedDigest, 64) || !MobileLieyangSlowContract.Hex(p.ImpactDigest, 64) ||
            p.Sequence < 1 || p.PlayerRevisionBefore is < 1 or long.MaxValue || p.TargetRevisionBefore is < 1 or long.MaxValue ||
            p.HpBefore < 1 || p.Damage < 0 || p.HpAfter < 0 || p.HpAfter > p.HpBefore ||
            p.HpAfter != p.HpBefore - Math.Min(p.HpBefore, p.Damage))
            throw new InvalidOperationException("lieyang_slow_parent_shape");
        ValidateTarget(p.Target);
    }
}

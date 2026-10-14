using Jianxia2.Server.GS.Actors;
using Jianxia2.Server.GS.WalkDispatch;

namespace Jianxia2.Server.GS.WalkStep;

/// <summary>One-use seed of explicit host observations, not an independently live world.
/// Identity strings attest provenance; private reference binding supplies managed ownership.</summary>
public sealed class WalkWorldSeed
{
    internal readonly WalkWorldSnapshot Initial;
    internal readonly object ClaimGate = new();
    internal object? Owner;
    public WalkWorldSeed(WalkWorldSnapshot observations)
    { ArgumentNullException.ThrowIfNull(observations); Initial=observations; }
}
public sealed record WalkRootSeed
{
    public required string Identity { get; init; }
    public required string Basis { get; init; }
    public long Revision { get; init; }
    public Known<int> RootPoolIndex0C { get; init; }
    public Known<int> PoolCount { get; init; }
    public Known<string> PoolSlotRootIdentity { get; init; }
    public Known<string> ContextOwnerRootIdentity { get; init; }
    public Known<bool> OwnsCurrentOccupancy { get; init; }
    public Known<int> TriggerCache110C { get; init; }
}
public enum WalkApplyDisposition { Applied, ForeignTicket, AlreadyConsumed, Superseded, Unsupported, StaleRoot, StaleWorld, StaleQueue, InvalidEffects }
public sealed record WalkApplyResult(WalkApplyDisposition Disposition, WalkAuthoritySnapshot Snapshot);
public sealed record WalkPreparation(WalkVisitResult DispatchVisit, StepPlan? Plan, WalkApplyTicket? Ticket,
    WalkEstablishmentResolution? Establishment = null);
public sealed record WalkFrameResult(WalkPreparation Preparation, WalkApplyResult? ApplyResult);
public sealed record WalkAuthoritySnapshot(WalkSnapshot Root, WalkWorldSnapshot World, long RootRevision,
    Known<int> TriggerCache110C, long QueueMutationVersion, int QueueHeadIndex,
    IReadOnlyList<Recovered_RawNpcCommand> PendingCommands);
/// <summary>Opaque owner-issued continuation. No caller plan or evidence can create a ticket.</summary>
public sealed class WalkApplyTicket
{
    public StepPlan Plan { get; }
    internal object Owner { get; }
    internal WalkVisitResult Visit { get; }
    internal WalkAuthoritySnapshot Captured { get; }
    internal bool Consumed;
    internal WalkApplyTicket(object owner, StepPlan plan, WalkVisitResult visit, WalkAuthoritySnapshot captured)
    { Owner=owner; Plan=plan; Visit=visit; Captured=captured; }
}

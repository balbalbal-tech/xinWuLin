namespace XinWuLin.All31ManualLevel.Persistence;

// Server-owned in-memory attempt, never a wire DTO or a persistent capability.
// Only an actual Store23 lease/journal/CAS capture constructs it. This API does
// not bind/resume an owner or impose a new readonly mode on a cold Store instance.
public sealed class OrdinaryGroundPickupAttempt
{
    internal FreshCombatQuestStore Store { get; }
    internal AggregateLease Owner { get; }
    internal MapJournal Journal { get; }
    internal CombatQuestSnapshot Before { get; }
    public string OperationId { get; }
    public string DecisionSha256 { get; }

    internal OrdinaryGroundPickupAttempt(FreshCombatQuestStore store, AggregateLease owner,
        MapJournal journal, CombatQuestSnapshot before, string operationId, string decisionSha256)
    {
        Store = store; Owner = owner; Journal = journal; Before = before;
        OperationId = operationId; DecisionSha256 = decisionSha256;
    }
}

public enum OrdinaryGroundPickupObservationKind { NotObserved, Committed }

// A readonly historical observation. NotObserved is never proof of non-execution.
public sealed class OrdinaryGroundPickupObservation
{
    internal OrdinaryGroundPickupAttempt Attempt { get; }
    public OrdinaryGroundPickupObservationKind Kind { get; }
    public CombatQuestSnapshot ObservedRoot { get; }
    public OrdinaryGroundPickup? Receipt { get; }
    internal OrdinaryGroundPickupObservation(OrdinaryGroundPickupAttempt attempt,
        CombatQuestSnapshot root, OrdinaryGroundPickup? receipt)
    {
        Attempt = attempt; ObservedRoot = root; Receipt = receipt;
        Kind = receipt is null ? OrdinaryGroundPickupObservationKind.NotObserved : OrdinaryGroundPickupObservationKind.Committed;
    }
}

public sealed partial class FreshCombatQuestStore
{
    // Capture does not issue a pickup or authorize a new protocol. The eventual
    // dispatcher must still call the existing exact-CAS PickupOrdinaryGround API.
    public OrdinaryGroundPickupAttempt CaptureOrdinaryGroundPickup(AggregateLease owner,
        MapJournal journal, CombatQuestSnapshot expected, string operationId, string decisionSha256)
    {
        lock (gate)
        {
            _ = RequireGroundOwner(owner, journal, expected);
            var root = current; var ground = root.Ground!;
            if (!Id(operationId) || !Hash(decisionSha256) ||
                ground.Pickups.Any(p => p.OperationId == operationId))
                throw Conflict("ground23_observation_new_operation_required");
            var offer = AvailableGround(ground).SingleOrDefault(d => d.DecisionSha256 == decisionSha256)
                ?? throw Conflict("ground23_offer_not_available");
            RequirePickupScope(root, offer);
            return new(this, owner, journal, root, operationId, decisionSha256);
        }
    }

    // Receipt-only read may observe a dead player in the SAME life, but never a
    // retired owner, new connection, new map/epoch/instance or revived life.
    // It neither invokes a trusted position callback nor flushes a world pose.
    public OrdinaryGroundPickupObservation ObserveOrdinaryGroundPickup(OrdinaryGroundPickupAttempt attempt)
    {
        lock (gate)
        {
            var root = RequireOrdinaryGroundPickupScope(attempt);
            var before = attempt.Before;
            var receipt = root.Ground!.Pickups.SingleOrDefault(p => p.OperationId == attempt.OperationId);
            if (receipt is not null && (receipt.DecisionSha256 != attempt.DecisionSha256 ||
                receipt.CharacterId != before.CharacterId || receipt.ConnectionGeneration != before.ConnectionGeneration ||
                receipt.Position != before.Position || receipt.PlayerLifeSequence != before.PlayerLife!.LifeSequence ||
                receipt.StoreRevision != checked(before.StoreRevision + 1) ||
                receipt.BeforeAggregateSha256 != before.AggregateSha256 ||
                receipt.BeforeInventorySha256 != before.InventorySha256))
                throw Conflict("ground23_observation_receipt_mismatch");
            // The exact schema23 Store history has already validated the receipt,
            // decision and after-inventory conservation. Return that actual root;
            // do not synthesize a current inventory count from an old +1 receipt.
            return new(attempt, root, receipt);
        }
    }
    // Every acceptance rechecks actual current Store authority. The whole state
    // transition runs under the same Store gate as owner/life/epoch mutations.
    // A captured immutable observation alone is never current-scope authority.
    internal object GroundPickupFlightGate => gate;
    internal void AcceptOrdinaryGroundObservation(OrdinaryGroundPickupFlight flight,
        OrdinaryGroundPickupObservation observation)
    {
        lock (gate)
        {
            flight.RequireNotRetiredUnderGate();
            if (observation is null || !ReferenceEquals(observation.Attempt, flight.Attempt))
                throw new InvalidOperationException("ground23_flight_foreign_observation");
            try { _ = RequireOrdinaryGroundPickupScope(flight.Attempt); }
            catch
            {
                // Retirement never turns an unresolved write into a rejection.
                // Fault/disposal still propagate; no I/O failure is a successful read.
                flight.RetireUnderGate();
                throw;
            }
            flight.AcceptUnderGate(observation);
        }
    }

    private CombatQuestSnapshot RequireOrdinaryGroundPickupScope(OrdinaryGroundPickupAttempt attempt)
    {
        if (attempt is null || !ReferenceEquals(attempt.Store, this))
            throw Conflict("ground23_observation_foreign_attempt");
        RequireLease(attempt.Owner);
        var before = attempt.Before; var root = current;
        if (!IsOrdinaryGroundProfile || root.Ground is null || before.Ground is null ||
            before.Combat is null || root.Combat is null || before.PlayerLife is null || root.PlayerLife is null ||
            root.CharacterId != before.CharacterId || root.ConnectionGeneration != before.ConnectionGeneration ||
            root.Position.MapId != before.Position.MapId || root.Position.MapEpoch != before.Position.MapEpoch ||
            root.Combat.InstanceId != before.Combat.InstanceId ||
            root.PlayerLife.LifeSequence != before.PlayerLife.LifeSequence || root.StoreRevision < before.StoreRevision ||
            !IsCurrentMapOwner(attempt.Owner, attempt.Journal, before.CharacterId, before.ConnectionGeneration,
                checked((uint)before.Position.MapId), before.Position.MapEpoch))
            throw Conflict("ground23_observation_retired_scope");
        return root;
    }
}

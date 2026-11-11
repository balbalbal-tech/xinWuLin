namespace XinWuLin.All31ManualLevel.Persistence;

public enum OrdinaryGroundPickupFlightPhase { Pending, OutcomeUnknown, Committed, Retired }

// Server-session state, not a wire DTO or write capability. State changes and
// reads serialize on the captured Store's gate. Receipt acceptance also checks
// the actual current owner/life/epoch under that gate; it is no longer purely
// detached from Store lifecycle. No dispatch, resend, expiry or durable write.
public sealed class OrdinaryGroundPickupFlight
{
    internal OrdinaryGroundPickupAttempt Attempt { get; }
    private OrdinaryGroundPickupFlightPhase phase = OrdinaryGroundPickupFlightPhase.Pending;
    private OrdinaryGroundPickupObservation? historicalConfirmation;
    public OrdinaryGroundPickupFlightPhase Phase
    { get { lock (Attempt.Store.GroundPickupFlightGate) return phase; } }
    // Historical proof only. Even Committed does not authorize a new operation,
    // inventory projection, or transport delivery in a later life/session.
    public OrdinaryGroundPickupObservation? HistoricalConfirmation
    { get { lock (Attempt.Store.GroundPickupFlightGate) return historicalConfirmation; } }
    // Retirement is not proof that a delayed write did not execute.
    public bool WriteUnresolved
    { get { lock (Attempt.Store.GroundPickupFlightGate) return historicalConfirmation is null; } }

    public OrdinaryGroundPickupFlight(OrdinaryGroundPickupAttempt actualAttempt)
    { Attempt = actualAttempt ?? throw new ArgumentNullException(nameof(actualAttempt)); }

    public void MarkReplyMissing()
    {
        lock (Attempt.Store.GroundPickupFlightGate)
            if (phase == OrdinaryGroundPickupFlightPhase.Pending)
                phase = OrdinaryGroundPickupFlightPhase.OutcomeUnknown;
    }

    public void Retire()
    { lock (Attempt.Store.GroundPickupFlightGate) RetireUnderGate(); }
    internal void RetireUnderGate() => phase = OrdinaryGroundPickupFlightPhase.Retired;
    internal void RequireNotRetiredUnderGate()
    {
        if (phase == OrdinaryGroundPickupFlightPhase.Retired)
            throw new InvalidOperationException("ground23_flight_retired");
    }

    public void Observe(OrdinaryGroundPickupObservation actualObservation) =>
        Attempt.Store.AcceptOrdinaryGroundObservation(this, actualObservation);

    internal void AcceptUnderGate(OrdinaryGroundPickupObservation actualObservation)
    {
        if (historicalConfirmation is not null)
        {
            if (actualObservation.ObservedRoot.StoreRevision < historicalConfirmation.ObservedRoot.StoreRevision)
                return; // Do not roll back a confirmed root/inventory to an older read.
            if (actualObservation.ObservedRoot.StoreRevision == historicalConfirmation.ObservedRoot.StoreRevision &&
                actualObservation.ObservedRoot.AggregateSha256 != historicalConfirmation.ObservedRoot.AggregateSha256)
                throw new InvalidOperationException("ground23_flight_root_revision_collision");
            if (actualObservation.Receipt is not null &&
                actualObservation.Receipt.ReceiptSha256 != historicalConfirmation.Receipt!.ReceiptSha256)
                throw new InvalidOperationException("ground23_flight_receipt_changed");
        }
        if (actualObservation.Kind == OrdinaryGroundPickupObservationKind.NotObserved)
        {
            if (phase == OrdinaryGroundPickupFlightPhase.Committed)
                throw new InvalidOperationException("ground23_flight_committed_history_regressed");
            return; // Absence is not a safe unlock, rejection or resend instruction.
        }
        if (actualObservation.Kind != OrdinaryGroundPickupObservationKind.Committed || actualObservation.Receipt is null)
            throw new InvalidOperationException("ground23_flight_observation_shape");
        historicalConfirmation = actualObservation;
        phase = OrdinaryGroundPickupFlightPhase.Committed;
    }
}

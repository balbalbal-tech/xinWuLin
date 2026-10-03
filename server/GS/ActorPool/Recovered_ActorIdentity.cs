namespace Jianxia2.Server.GS.Actors;

/// <summary>Only the arithmetic at 0x4b3b5e. No native counter seed or entity is created.</summary>
public static class Recovered_ActorIdentity
{
    public static uint Recovered_AdvanceRawCounter(uint observedCounterAt12ef0c)
    {
        uint next = unchecked(observedCounterAt12ef0c + 1u);
        if ((unchecked(next + 1u) & 0x7ffu) == 0u) next = unchecked(next + 1u);
        return next;
    }

    /// <summary>0x6dcfec equality only. NEW null guard. Never executes cleanup or verifies ownership.</summary>
    public static Recovered_DelayedIdentityDecision Recovered_CompareDelayedNpcIdentity(
        uint? observedCurrentIdentityAt8, uint queuedIdentity)
        => observedCurrentIdentityAt8 is not uint current
            ? Recovered_DelayedIdentityDecision.MissingObjectNewGuard
            : current != queuedIdentity
                ? Recovered_DelayedIdentityDecision.IdentityMismatch
                : Recovered_DelayedIdentityDecision.WouldReachUnrestoredCleanup;
}

public enum Recovered_DelayedIdentityDecision
{
    MissingObjectNewGuard,
    IdentityMismatch,
    WouldReachUnrestoredCleanup
}

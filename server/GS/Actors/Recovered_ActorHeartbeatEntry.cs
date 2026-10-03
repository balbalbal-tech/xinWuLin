namespace Jianxia2.Server.GS.Actors;

/// <summary>NEW decision names; none denotes completion of an original NPC update.</summary>
public enum Recovered_NpcEntryDisposition
{
    SameFrameEarlyReturn,
    Kind11EarlyReturn,
    UnrestoredNpcBodyRequired
}

public readonly record struct Recovered_NpcEntryDecision(
    Recovered_NpcEntryDisposition Disposition,
    bool WritesFrameStamp,
    int FrameStampAfterAt18E8,
    uint NextOriginalInstruction);

/// <summary>
/// An unexecuted original call plus known writes that occur only AFTER it returns.
/// Not a send result, acknowledgement, callback implementation, or applied player state.
/// </summary>
public readonly record struct Recovered_PlayerPulseDeferredCall(
    uint OriginalTarget,
    int ArgumentAtEsi,
    int ArgumentAtEdx,
    int ArgumentAtEcx,
    byte LatchAfterObservedReturnAtBC,
    uint CounterIncrementAfterObservedReturn);

public readonly record struct Recovered_PlayerPulseDecision(
    bool ExactSecondCondition,
    bool WritesLatchImmediately,
    byte LatchBeforeAnyDeferredCallAtBC,
    uint CounterBeforeAnyDeferredCallAt172CE0,
    Recovered_PlayerPulseDeferredCall? UnexecutedCall,
    uint NextOriginalInstruction);

/// <summary>
/// Pure entry-stage projections, not KNpc/KPlayer, not their complete heartbeat implementations.
/// All raw source fields are mandatory inputs; no source constructor/default state is presumed.
/// No callback, world mutation, clock read, network, I/O, Lua, or hidden success stub.
/// </summary>
public static class Recovered_ActorHeartbeatEntry
{
    /// <summary>0x5aa0a4..0x5aa0e7: 32-bit equality, stamp write, then kind==11 branch.</summary>
    public static Recovered_NpcEntryDecision EvaluateNpcEntry(int lastFrameAt18E8, int kindAt15C, int globalFrameAt1C)
    {
        if (lastFrameAt18E8 == globalFrameAt1C)
            return new(Recovered_NpcEntryDisposition.SameFrameEarlyReturn, false, lastFrameAt18E8, 0x5aae9f);
        // The original store occurs before the kind test, including the kind 11 early return.
        return kindAt15C == 11
            ? new(Recovered_NpcEntryDisposition.Kind11EarlyReturn, true, globalFrameAt1C, 0x5aaea2)
            : new(Recovered_NpcEntryDisposition.UnrestoredNpcBodyRequired, true, globalFrameAt1C, 0x5aa0e7);
    }

    /// <summary>0x4dc15d..0x4dc185: caller supplies the counter read AFTER the actual opaque call returned.</summary>
    public static (byte LatchAtBC, uint CounterAt172CE0) ProjectPlayerWritesAfterObservedReturn(uint counterObservedAfterReturn)
        => (0, unchecked(counterObservedAfterReturn + 1));

    /// <summary>
    /// 0x4dc0d3..0x4dc192: original 64-bit wrapping subtraction followed by signed remainder.
    /// A pending call leaves current latch/counter unchanged; post-return writes are only described.
    /// </summary>
    public static Recovered_PlayerPulseDecision EvaluatePlayerPulse(long suppliedTimeSeconds, byte latchAtBC,
        int fieldAt2FC, uint globalCounterAt172CE0)
    {
        long delta = unchecked(suppliedTimeSeconds - 46800L);
        bool exact = delta % 86400L == 0;
        if (!exact)
            return new(false, true, 1, globalCounterAt172CE0, null, 0x4dc192);
        if (latchAtBC == 0 || fieldAt2FC < 0)
            return new(true, false, latchAtBC, globalCounterAt172CE0, null, 0x4dc192);
        var pending = new Recovered_PlayerPulseDeferredCall(0x64f77a, fieldAt2FC, 0x22, 0, 0,
            1);
        return new(true, false, latchAtBC, globalCounterAt172CE0, pending, 0x4dc158);
    }
}

namespace Jianxia2.Server.GS.PlayerCheckerTail;

/// <summary>
/// NEW synchronous exact-width read/write boundary over opaque Player addresses.
/// Each invocation is a fresh reached source load/store. No native pointer is
/// dereferenced here. A composed provider shares live storage with checker reads.
/// This separate interface does not change the existing read-only checker interface.
/// </summary>
public interface IRecovered_PlayerCheckerRawMemory
{
    uint Read32(ulong address);
    void Write32(ulong address, uint value);
}

/// <summary>
/// Mandatory synchronous external call boundary for original checker 0x52f74e.
/// Receives the exact opaque P+0x5cf0 address; no optional no-op, retention or reentry.
/// A reached call does not imply checker progress, a packet, or network delivery.
/// </summary>
public interface IExternal_PlayerCheckerCall
{
    void CallChecker52f74e(ulong checkerAddress);
}

/// <summary>NEW observation of source continuations, not a business result.</summary>
public enum New_PlayerCheckerContinuation
{
    EnclosingEpilogue4dcea0,
    AfterChecker4dc7f8
}

/// <summary>
/// Only the 20 instructions / 88 bytes at 0x4dc7a0..0x4dc7f8 (exclusive), inside
/// original Player function 0x4dc0c2. Caller supplies an already-reached entry;
/// earlier Player gates/callbacks are neither evaluated nor replaced here.
/// </summary>
/// <remarks>
/// Normal domain: stable valid opaque Player identity and live DWORD storage,
/// synchronous serialized execution, no reentry/concurrent alias mutation.
/// The saved Player argument is stable; managed events do not emulate x86 stack
/// reloads. Checked address arithmetic and null managed argument checks are NEW
/// safety boundaries, not native invalid-pointer semantics. Exceptions propagate
/// with the committed prefix; no rollback/finally, retry, reset, clock or dedup.
/// The counter's producer, reset policy, time unit and business meaning are unknown.
/// </remarks>
public static class Recovered_PlayerCheckerTail
{
    private static readonly HashSet<ulong> Seen = new();
    public const ulong CounterOffset = 0x8731c;
    public const ulong LinkOffset = 0x2fc;
    public const ulong CheckerOffset = 0x5cf0;

    public static New_PlayerCheckerContinuation RunAt4dc7a0(ulong player,
        IRecovered_PlayerCheckerRawMemory memory, IExternal_PlayerCheckerCall checkerCall)
    {
        ArgumentNullException.ThrowIfNull(memory); // NEW managed boundary guard.
        ArgumentNullException.ThrowIfNull(checkerCall); // Mandatory even if skipped.

        if (!Seen.Add(player)) return New_PlayerCheckerContinuation.AfterChecker4dc7f8;
        uint first = memory.Read32(checked(player + CounterOffset)); // 0x4dc7a4
        if (unchecked((int)first) > 0) // 0x4dc7aa/7ac: signed test, then jle.
        {
            uint second = memory.Read32(checked(player + CounterOffset)); // 0x4dc7b2
            uint decremented = unchecked(second - 1u); // 0x4dc7b8: low32(value-1).
            memory.Write32(checked(player + CounterOffset), decremented); // 0x4dc7bf
            uint third = memory.Read32(checked(player + CounterOffset)); // 0x4dc7c9
            if (third == 0) // 0x4dc7cf/7d1
            {
                memory.Write32(checked(player + LinkOffset), uint.MaxValue); // 0x4dc7d7
                return New_PlayerCheckerContinuation.EnclosingEpilogue4dcea0; // 0x4dc7e1
            }
        }
        checkerCall.CallChecker52f74e(checked(player + CheckerOffset)); // 0x4dc7ea/7f3
        return New_PlayerCheckerContinuation.AfterChecker4dc7f8;
    }
}

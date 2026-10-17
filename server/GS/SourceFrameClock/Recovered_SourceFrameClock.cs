namespace Jianxia2.Server.GS.SourceFrameClock;

// Raw source observations. This module never reads an OS clock or advances a Host.
public readonly record struct Recovered_Timeval(long Seconds, long Microseconds);
public readonly record struct Recovered_FrameGateInput(uint Frame1C, uint Baseline20, uint Rate12EF08, uint ElapsedMilliseconds);
public readonly record struct Recovered_FrameGateHistory(uint ClockAt26AAAF0, uint ElapsedAt26AAAF4);
public enum Recovered_FrameGateDecision { WallGateAccepted, CpuForcedAccepted, Rejected }
public readonly record struct Recovered_FrameGateResult(Recovered_FrameGateDecision Decision,
    int SignedGateDifference, uint? CpuDelta, uint? ElapsedDelta, Recovered_FrameGateHistory NextHistory)
{
    public bool Accepted => Decision != Recovered_FrameGateDecision.Rejected;
    public bool ReadCpuClock => CpuDelta.HasValue;
}

public static class Recovered_SourceFrameClock
{
    // The source explicitly writes18 at4B000C. It is an observed default, not a
    // replacement for the supplied current global+12EF08 in the frame gate.
    public const uint InitialRateAt4B000C = 18;
    public const uint CpuForceThresholdTicks = 1_000_000;

    // F6299E..F62A07: the original elapsed helper subtracts only start.seconds.
    // Its start.microseconds are NOT subtracted. Preserve that source defect.
    // 64-bit second subtraction, low32 multiply/add, signed /1000 all wrap/truncate
    // exactly as these instructions; callers supply observed timeval values.
    public static uint ElapsedMillisecondsAtF6299E(Recovered_Timeval start, Recovered_Timeval now)
    {
        unchecked
        {
            long seconds = now.Seconds - start.Seconds;
            int whole = (int)seconds * 1000;
            return (uint)(whole + (int)(now.Microseconds / 1000));
        }
    }

    // 67B2E5..67B441: NEW immutable observation/result boundary around the
    // original raw arithmetic. The caller owns the two source static history
    // values. Diagnostic logging is not executed or claimed by this pure module.
    public static Recovered_FrameGateResult EvaluateAt67B2E5(Recovered_FrameGateInput input,
        Recovered_FrameGateHistory history, Func<uint> readClockLow32)
    {
        int difference = unchecked((int)((input.Frame1C-input.Baseline20)*1000u-
            input.Rate12EF08*input.ElapsedMilliseconds));
        if(difference <= 0)
            return new(Recovered_FrameGateDecision.WallGateAccepted,difference,null,null,history);
        ArgumentNullException.ThrowIfNull(readClockLow32);
        uint current = readClockLow32(); // clock() return is truncated by source EAX store.
        uint cpuDelta = unchecked(current-history.ClockAt26AAAF0);
        uint elapsedDelta = unchecked(input.ElapsedMilliseconds-history.ElapsedAt26AAAF4);
        bool force = cpuDelta >= CpuForceThresholdTicks && history.ClockAt26AAAF0 != 0;
        // Both rejected and CPU-forced branches store these; ordinary wall-gate
        // acceptance jumps over clock() and both history stores.
        return new(force?Recovered_FrameGateDecision.CpuForcedAccepted:Recovered_FrameGateDecision.Rejected,
            difference,cpuDelta,elapsedDelta,new(current,input.ElapsedMilliseconds));
    }

    // The accepted caller67B4C6..67B4D3 increments exactly once, including wrap.
    // No accumulator, skip-ahead or sleep policy is introduced here.
    public static uint AcceptedFrameAt67B4D3(uint currentFrame) => unchecked(currentFrame+1u);
}

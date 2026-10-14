namespace Jianxia2.Server.GS.ClockReference;

/// <summary>Explicit observed timeval fields, not a host clock provider or Unix-time validation.</summary>
public readonly record struct Recovered_TimevalObservation(long Seconds, long Microseconds);
public readonly record struct Recovered_LegacyTimerState(Recovered_TimevalObservation StartAt00, Recovered_TimevalObservation StopAt10);
public readonly record struct Recovered_RejectClockHistory(uint CpuLow32At26AAAF0, uint ElapsedBitsAt26AAAF4);
public readonly record struct Recovered_AcceptedClockHistory(uint ElapsedBitsAt26AAAE0, uint CpuLow32At26AAAE4);

public enum Recovered_LegacyGateDisposition { NormalReturn1, CpuObservationRequired, FallbackReturn0, DiagnosticReturnRequiredBeforeForce }
public sealed record Recovered_LegacyGateDecision(
    Recovered_LegacyGateDisposition Disposition, int WrappedGateExpression,
    Recovered_RejectClockHistory HistoryAtProgramPoint, Recovered_RejectClockHistory? HistoryAfterDiagnosticReturns,
    uint? ObservedCpuLow32, uint? CpuDeltaBits, uint? ElapsedDeltaBits,
    int? OriginalReturnAtProgramPoint, int? ProjectedReturnAfterDiagnostic, ulong NextOriginalInstruction)
{
    public bool OriginalClockReadPerformed => false;
    public bool OriginalDiagnosticExecuted => false;
    public ulong? PendingDiagnosticTarget => Disposition == Recovered_LegacyGateDisposition.DiagnosticReturnRequiredBeforeForce ? 0xf6029cUL : null;
}

/// <summary>The frame argument to EvaluateAcceptedStatistics is already incremented by the source caller.</summary>
public readonly record struct Recovered_LegacyStatisticsState(
    int FrameBaselineAt20, int StatisticsFrameAt18, int StatisticsElapsedAt14, int MeasuredFpsAt12EF04,
    Recovered_AcceptedClockHistory AcceptedHistory);
public enum Recovered_LegacyStatisticsDisposition
{
    AcceptedCpuObservationRequired, NoStatisticsUpdate, StatisticsUpdated,
    ResetObservationsRequired, DivideByZeroAt67B5CD, DivideOverflowAt67B5CD
}
public sealed record Recovered_LegacyStatisticsDecision(
    Recovered_LegacyStatisticsDisposition Disposition, int FrameAfterAcceptedIncrement,
    Recovered_LegacyStatisticsState StateAtProgramPoint,
    uint? AcceptedCpuDeltaBits, uint? AcceptedElapsedDeltaBits, int? WrappedFrameDelta,
    int? DivisionNumerator, int? DivisionDenominator, int? MeasuredQuotient,
    ulong NextOriginalInstruction)
{
    public bool OriginalClockReadPerformed => false;
    public bool WorldCallbacksExecuted => false;
}
public enum Recovered_LegacyResetDisposition { StopObservationRequired, StartObservationRequired, ProjectionComplete }
public sealed record Recovered_LegacyResetProjection(
    Recovered_LegacyResetDisposition Disposition, Recovered_LegacyStatisticsState StateAtProgramPoint,
    Recovered_LegacyTimerState TimerAtProgramPoint, int SuppliedTimevalObservationCount, ulong NextOriginalInstruction)
{
    public bool OriginalGettimeofdayExecuted => false;
}

/// <summary>
/// Explicit legacy-reference arithmetic only. No clocks, logs, callbacks, scheduling, native code or IO run.
/// All original field/observation values are caller-supplied; no initial CPU history is assumed.
/// The separately published NEW monotonic Lifecycle adapter is neither referenced nor modified.
/// </summary>
public static class Recovered_LegacyClockReference
{
    /// <summary>0xf6299e. The original ignores start.tv_usec, narrows seconds before multiply and adds low32.</summary>
    public static int ReadElapsedReference(Recovered_TimevalObservation start, Recovered_TimevalObservation now)
    {
        long secondsDifference = unchecked(now.Seconds - start.Seconds);
        int secondsProduct = unchecked((int)secondsDifference * 1000);
        long currentMicrosecondQuotient = now.Microseconds / 1000; // Signed truncation toward zero.
        return unchecked(secondsProduct + (int)currentMicrosecondQuotient);
    }

    /// <summary>0x67b2e5. A normal acceptance does not consume the optional CPU observation or change history.</summary>
    public static Recovered_LegacyGateDecision EvaluateGate(int frameAt1C, int baselineAt20, int fpsAt12EF08,
        int elapsedBits, Recovered_RejectClockHistory history, long? suppliedClockReturn = null)
    {
        int expression = unchecked(unchecked(frameAt1C - baselineAt20) * 1000 - fpsAt12EF08 * elapsedBits);
        if (expression <= 0)
            return new(Recovered_LegacyGateDisposition.NormalReturn1, expression, history, null, null, null, null, 1, null, 0x67b43a);
        if (suppliedClockReturn is null)
            return new(Recovered_LegacyGateDisposition.CpuObservationRequired, expression, history, null, null, null, null, null, null, 0x67b33d);
        uint cpu = unchecked((uint)suppliedClockReturn.Value), elapsed = unchecked((uint)elapsedBits);
        uint cpuDelta = unchecked(cpu - history.CpuLow32At26AAAF0);
        uint elapsedDelta = unchecked(elapsed - history.ElapsedBitsAt26AAAF4);
        var nextHistory = new Recovered_RejectClockHistory(cpu, elapsed);
        if (cpuDelta > 999_999 && history.CpuLow32At26AAAF0 != 0)
            // 0x67b419 logging must return before +e0=1 and the two history writes.
            return new(Recovered_LegacyGateDisposition.DiagnosticReturnRequiredBeforeForce, expression,
                history, nextHistory, cpu, cpuDelta, elapsedDelta, null, 1, 0x67b419);
        return new(Recovered_LegacyGateDisposition.FallbackReturn0, expression,
            nextHistory, null, cpu, cpuDelta, elapsedDelta, 0, null, 0x67b43a);
    }

    /// <summary>
    /// 0x67b529..0x67b62d. Entry requires an already-accepted, already-incremented frame.
    /// The supplied CPU sample is specifically the call at 0x67b52f, not the fallback sample.
    /// Fault results preserve sample-history writes but perform no future statistics/reset writes.
    /// </summary>
    public static Recovered_LegacyStatisticsDecision EvaluateAcceptedStatistics(int frameAfterAcceptedIncrement,
        int elapsedBitsAt67B469, Recovered_LegacyStatisticsState before, long? suppliedClockAt67B52F = null)
    {
        if (suppliedClockAt67B52F is null)
            return new(Recovered_LegacyStatisticsDisposition.AcceptedCpuObservationRequired, frameAfterAcceptedIncrement,
                before, null, null, null, null, null, null, 0x67b52f);
        uint cpu = unchecked((uint)suppliedClockAt67B52F.Value), elapsed = unchecked((uint)elapsedBitsAt67B469);
        uint cd = unchecked(cpu - before.AcceptedHistory.CpuLow32At26AAAE4);
        uint ed = unchecked(elapsed - before.AcceptedHistory.ElapsedBitsAt26AAAE0);
        var sampled = before with { AcceptedHistory = new(elapsed, cpu) };
        int delta = unchecked(frameAfterAcceptedIncrement - before.StatisticsFrameAt18);
        if (delta <= 179)
            return new(Recovered_LegacyStatisticsDisposition.NoStatisticsUpdate, frameAfterAcceptedIncrement,
                sampled, cd, ed, delta, null, null, null, 0x67b62d);
        int numerator = unchecked(delta * 1000), denominator = unchecked(elapsedBitsAt67B469 - before.StatisticsElapsedAt14);
        if (denominator == 0)
            return new(Recovered_LegacyStatisticsDisposition.DivideByZeroAt67B5CD, frameAfterAcceptedIncrement,
                sampled, cd, ed, delta, numerator, denominator, null, 0x67b5cd);
        if (numerator == int.MinValue && denominator == -1)
            return new(Recovered_LegacyStatisticsDisposition.DivideOverflowAt67B5CD, frameAfterAcceptedIncrement,
                sampled, cd, ed, delta, numerator, denominator, null, 0x67b5cd);
        int quotient = numerator / denominator;
        var written = sampled with { MeasuredFpsAt12EF04 = quotient,
            StatisticsFrameAt18 = frameAfterAcceptedIncrement, StatisticsElapsedAt14 = elapsedBitsAt67B469 };
        bool reset = unchecked(frameAfterAcceptedIncrement - before.FrameBaselineAt20) > 64_799;
        return new(reset ? Recovered_LegacyStatisticsDisposition.ResetObservationsRequired : Recovered_LegacyStatisticsDisposition.StatisticsUpdated,
            frameAfterAcceptedIncrement, written, cd, ed, delta, numerator, denominator, quotient, reset ? 0x67b628UL : 0x67b62dUL);
    }

    /// <summary>
    /// 0x67df64. Before the first required sample the source has written baseline=frame and statisticsElapsed=0.
    /// The first observation writes timer+0x10, the second timer+0. These are independent observed post-call values.
    /// Omitted samples leave explicit pending program points; no timestamp is synthesized.
    /// </summary>
    public static Recovered_LegacyResetProjection ProjectRequiredReset(Recovered_LegacyStatisticsDecision decision,
        Recovered_LegacyTimerState timerBefore, Recovered_TimevalObservation? stopObservation = null,
        Recovered_TimevalObservation? startObservation = null)
    {
        ArgumentNullException.ThrowIfNull(decision);
        if (decision.Disposition != Recovered_LegacyStatisticsDisposition.ResetObservationsRequired)
            throw new ArgumentException("Reset projection requires the explicit original reset branch", nameof(decision));
        if (stopObservation is null && startObservation is not null)
            throw new ArgumentException("Cannot supply the second gettimeofday observation before the first", nameof(startObservation));
        var writes = decision.StateAtProgramPoint with { FrameBaselineAt20 = decision.FrameAfterAcceptedIncrement, StatisticsElapsedAt14 = 0 };
        if (stopObservation is null)
            return new(Recovered_LegacyResetDisposition.StopObservationRequired, writes, timerBefore, 0, 0x67dfa0);
        var stopped = timerBefore with { StopAt10 = stopObservation.Value };
        if (startObservation is null)
            return new(Recovered_LegacyResetDisposition.StartObservationRequired, writes, stopped, 1, 0x67dfb3);
        return new(Recovered_LegacyResetDisposition.ProjectionComplete, writes,
            stopped with { StartAt00 = startObservation.Value }, 2, 0x67dfb8);
    }
}

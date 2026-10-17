namespace Jianxia2.Server.GS.Lifecycle;

public readonly record struct CoreBaselineDiagnostics(long StatisticsFrame, long StatisticsElapsedMilliseconds,
    int MeasuredFramesPerSecond, long? TimerStopMilliseconds, long CompletedResets);

public sealed partial class KCoreServerShell
{
    private long _statisticsFrame, _statisticsElapsed, _completedBaselineResets;
    private int _measuredFramesPerSecond;
    private long? _timerStopMilliseconds;
    public CoreBaselineDiagnostics BaselineDiagnostics => new(_statisticsFrame, _statisticsElapsed,
        _measuredFramesPerSecond, _timerStopMilliseconds, _completedBaselineResets);

    // 67b56d..67b628: this is inside the accepted branch, after Frame+1 and
    // before world services. The NEW checked/monotonic supported domain stays
    // explicit; CPU diagnostics and full source Core services are not claimed.
    private void ApplyAcceptedStatisticsAndBaseline(long capturedElapsed)
    {
        long frames = checked(Frame - _statisticsFrame);
        if (frames <= 179) return;
        long elapsed = checked(capturedElapsed - _statisticsElapsed);
        // Required source division precedes ALL three statistics stores and
        // the reset check. Zero must fail, never silently skip or force reset.
        int measured = checked((int)(checked(frames * 1000) / elapsed));
        _measuredFramesPerSecond = measured; // global+12EF04, NOT rate+12EF08
        _statisticsFrame = Frame;           // global+18
        _statisticsElapsed = capturedElapsed; // global+14
        if (checked(Frame - FrameBaseline) > 64799) ResetSourceBaselineTimer();
    }

    // 67df64: retain global frame. Commit baseline then statistics elapsed0,
    // then stop sample, then fresh start sample. f6297a writes timer+10;
    // f6295a writes timer+0. Here both use the already declared NEW monotonic
    // provider, not original gettimeofday/timeval or its microsecond defect.
    // Failure preserves the completed prefix; no fallback, rollback or retry.
    private void ResetSourceBaselineTimer()
    {
        FrameBaseline = Frame;
        _statisticsElapsed = 0;
        if(sourceGate is not null)
        {
            _timerStopMilliseconds=sourceGate.StopAndRestartTimer();
            _clockOrigin=_lastClock=0;
        }
        else
        {
            _timerStopMilliseconds = ReadResetClock();
            _clockOrigin = ReadResetClock();
        }
        _completedBaselineResets = checked(_completedBaselineResets + 1);
    }
    private long ReadResetClock()
    {
        long now = clock.ElapsedMilliseconds;
        if (now < _lastClock) throw new InvalidOperationException("NEW monotonic reset clock moved backward");
        _lastClock = now;
        return now;
    }
}

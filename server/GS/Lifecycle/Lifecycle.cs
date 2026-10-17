namespace Jianxia2.Server.GS.Lifecycle;

/// <summary>NEW host clock. It does not emulate the original gettimeofday bug
/// or CPU-clock forced-advance branch.</summary>
public interface IFrameClock
{
    long ElapsedMilliseconds { get; }
    long WallClockSeconds { get; }
}
public readonly record struct FrameContext(long Frame, long ElapsedMilliseconds, long? PlayerWallClockSeconds = null);
public enum TimingModel { ObservedGsGate_NewMonotonicClock_CheckedRange, ObservedGsGate_NewDotNetSourceClock_BoundedDomain }
public sealed record FidelityStatus
{
    public TimingModel Timing { get; init; } = TimingModel.ObservedGsGate_NewMonotonicClock_CheckedRange;
    public string StartupCoverage { get; } = "Injected ordering boundaries only; original dependencies not implemented";
    public bool OriginalGettimeofdayBaselineBugImplemented { get; init; } = false;
    public bool CpuClockForcedAdvanceImplemented { get; init; } = false;
    public bool OriginalInt32OverflowEmulated { get; } = false;
    public bool Automatic64799FrameBaselineResetImplemented { get; init; } = false;
    public bool ExternalServiceProtocolsImplemented { get; } = false;
    public bool NpcExpiryResourceCleanupImplemented { get; } = false;
    public bool WorldRetirementImplemented { get; } = false;
    public bool ActivationExpiryMissleFiltersImplemented { get; } = false;
    public bool RotatingEntitySynchronizationImplemented { get; } = false;
    public bool SaveQueueImplemented { get; } = false;
    public string EntityUpdateInterface { get; } = "NEW Recovered_Update callbacks; original entity method names not proven";
    public string CallbackFailurePolicy { get; } = "NEW exceptions propagate; no transactional rollback or retry of host callbacks";
    public string IdentityPolicy { get; } = "NEW checked per-slot generation; original identity generation unknown";
    public string EntityIterationPolicy { get; } = "NEW snapshot with membership and generation recheck; no source ABI claim";
}
/// <summary>Execution seam at original core calls 67b668 then 67b698.
/// An implementation owns all prerequisites and must reject unknown source state.
/// This interface does not declare any implementation source-complete.</summary>
public interface ICoreWorldSet
{
    void MsgLoop(FrameContext context);
    void MainLoop(FrameContext context, IFrameClock clock);
}

public readonly record struct CoreBreatheResult(bool Advanced, long Frame, TimingModel Timing = TimingModel.ObservedGsGate_NewMonotonicClock_CheckedRange);
public readonly record struct ServerBreatheResult(bool ContinueRunning, bool FrameAdvanced, long Frame, int SleepRequestMicroseconds);

/// <summary>Named boundary from diagnostics at 0x67b442. No business services,
/// sockets, threads, combat, or saving are implemented by this class.</summary>
public sealed partial class KCoreServerShell(IFrameClock clock, ICoreWorldSet worlds, Action<string, FrameContext>? boundary = null, bool enableSourceBaselineReset = false, IExternal_CoreFrameGate? sourceGate = null)
{
    public FidelityStatus Fidelity { get; } = new() { Automatic64799FrameBaselineResetImplemented = enableSourceBaselineReset,
        Timing = sourceGate is null ? TimingModel.ObservedGsGate_NewMonotonicClock_CheckedRange : TimingModel.ObservedGsGate_NewDotNetSourceClock_BoundedDomain,
        OriginalGettimeofdayBaselineBugImplemented = sourceGate is not null, CpuClockForcedAdvanceImplemented = sourceGate is not null };
    public const long MaximumElapsedMilliseconds = int.MaxValue / 18;
    public const long MaximumGateFrameDelta = int.MaxValue / 1000;
    public const int DefaultFramesPerSecond = 18; // 0x4b000c
    private long _clockOrigin, _lastClock;
    private bool _initialized, _stepping, _cleaned;
    public long Frame { get; private set; }
    public long FrameBaseline { get; private set; }
    public void Init()
    {
        if (_initialized || _cleaned) throw new InvalidOperationException("NEW safety policy: initialize once");
        if(sourceGate is not null)
        {
            if(!ReferenceEquals(sourceGate.Clock,clock))throw new InvalidOperationException("source_gate_clock_owner_mismatch");
            sourceGate.Initialize(); _clockOrigin = _lastClock = 0;
        }
        else
        {
            _clockOrigin = _lastClock = clock.ElapsedMilliseconds;
            if (_clockOrigin < 0) throw new InvalidOperationException("NEW clock requires nonnegative elapsed time");
        }
        Frame = FrameBaseline = 0; _statisticsFrame = _statisticsElapsed = 0; _initialized = true;
    }
    public CoreBreatheResult Breathe()
    {
        if (!_initialized) throw new InvalidOperationException("Core is not initialized");
        if (_stepping) throw new InvalidOperationException("NEW safety policy: no reentrant core tick");
        long elapsed;
        if(sourceGate is not null)
        {
            var observed=sourceGate.Observe(Frame,FrameBaseline);
            elapsed=observed.ElapsedMilliseconds;
            if(elapsed<0)throw new InvalidOperationException("source_loop_negative_elapsed_unsupported");
            if(Frame<0||Frame>=int.MaxValue)throw new InvalidOperationException("source_loop_frame_domain_unsupported");
            if(!observed.Accepted)return new(false,Frame,Fidelity.Timing);
        }
        else
        {
            long now = clock.ElapsedMilliseconds;
            if (now < _lastClock) throw new InvalidOperationException("NEW monotonic-clock policy rejects backward time");
            elapsed = checked(now - _clockOrigin);
            // 0x67b2f8..0x67b338: signed comparison after 32-bit arithmetic.
            // NEW checked Int64 calculation rejects the non-established overflow
            // domain instead of silently claiming wrap-equivalence for all inputs.
            long delta = checked(Frame - FrameBaseline);
            if (delta < 0 || delta > MaximumGateFrameDelta || elapsed > MaximumElapsedMilliseconds || Frame >= int.MaxValue)
                throw new OverflowException("NEW supported gate range exceeded; original wrapping is not emulated");
            long frameProduct = checked(delta * 1000), elapsedProduct = checked(DefaultFramesPerSecond * elapsed);
            _lastClock = now;
            if (frameProduct > elapsedProduct)
                return new(false, Frame);
        }
        _stepping = true;
        try
        {
            Frame = checked(Frame + 1); // Exactly one, never an accumulator while-loop.
            if (enableSourceBaselineReset) ApplyAcceptedStatisticsAndBaseline(elapsed);
            var context = new FrameContext(Frame, elapsed);
            boundary?.Invoke("UnrestoredBoundary@0x8d5ce0", context);
            worlds.MsgLoop(context); // 0x67b668
            worlds.MainLoop(context, clock); // 0x67b698
            boundary?.Invoke("UnrestoredPostWorldServices", context);
            return new(true, Frame, Fidelity.Timing);
        }
        finally { _stepping = false; }
    }
    public void Cleanup() { if (_stepping) throw new InvalidOperationException("Cannot clean up inside a tick"); _initialized = false; _cleaned = true; }
    /// <summary>Explicit baseline-reset adapter for 0x67df64. The historical
    /// automatic >64799-frame reset path is opt-in; its timer remains NEW monotonic.</summary>
    public void ResetFrameBaseline()
    {
        if (!_initialized || _stepping) throw new InvalidOperationException("Cannot reset at this boundary");
        if (enableSourceBaselineReset || sourceGate is not null) { ResetSourceBaselineTimer(); return; }
        long now = clock.ElapsedMilliseconds;
        if (now < _lastClock) throw new InvalidOperationException("Clock moved backward");
        FrameBaseline = Frame; _clockOrigin = _lastClock = now;
    }
}

// These names describe proven boundaries, not recovered config parsers or
// connection implementations. Hosts must explicitly supply each callback.
public enum StartupBoundary
{
    PackagesAndLogging, RequiredGsVersion, VersionAndServerConfiguration,
    ServiceConfiguration, ClientConnections, UnknownCategoryAt10C8290,
    CoreInitialize, AcquireCoreShell, ShellSetupAt673D52, ShellSetupAt674F96,
    DatabaseConnection, RelayHostConnection, RelayChatConnection,
    RelayTongConnection, GatewayConnection, TimerAndVersionRequests
}
public enum CleanupBoundary
{
    NoOpBoundaryAt4862F2, StopServerUnderLock, ReleaseCoreShell,
    CoreUninitialize, ClientCleanupAt4862FC, ReleaseConnectionAt1F64F80,
    ReleaseConnectionAt1F64700, ReleaseConnectionAt1F5D5A0,
    ReleaseConnectionAt1F5DE20, ReleaseConnectionAt1F66120, DestroyServerContainer
}

/// <summary>The sample's spelling is KSwordOnLineSever, not Server. Represents
/// Init/Breathe/MsgLoop/MainLoop/Cleanup ordering only; no process main or port.</summary>
public sealed class KSwordOnLineSever(
    KCoreServerShell core,
    Func<StartupBoundary, bool> initializeBoundary,
    Action<CleanupBoundary> cleanupBoundary,
    Action<string> pollBoundary,
    Action<long>? frameMaintenance = null)
{
    public FidelityStatus Fidelity => core.Fidelity;
    private readonly object _loopMutex = new();
    private bool _initAttempted, _ready, _running, _hasShell, _cleaned, _breathing;
    private int _phase;
    public static IReadOnlyList<string> PollOrder { get; } = Array.AsReadOnly(new[]
    { "0x47f38e", "0x48ed1e", "0x46c2d6", "0x465bbc", "0x4789cc", "0x48645e" });
    public bool Init()
    {
        if (_initAttempted) throw new InvalidOperationException("NEW safety policy: one Init attempt per instance");
        _initAttempted = true; _running = true; // Source writes +0x7c before config reads.
        foreach (var step in Enum.GetValues<StartupBoundary>())
        {
            if (!initializeBoundary(step)) return false;
            if (step == StartupBoundary.CoreInitialize) core.Init();
            if (step == StartupBoundary.AcquireCoreShell) _hasShell = true;
        }
        _ready = true; return true;
    }
    public ServerBreatheResult Breathe()
    {
        if (!_ready || !_running || !_hasShell || _cleaned) return new(false, false, core.Frame, 0);
        if (_breathing) throw new InvalidOperationException("NEW safety policy: no reentrant server Breathe");
        _breathing = true;
        try
        {
            MsgLoop(); var result = MainLoop();
            // Both busy and idle continue. Source requests 1ms on idle, 0us
            // after an accepted frame; this module returns hints, never sleeps.
            return new(true, result.Advanced, result.Frame, result.Advanced ? 0 : 1000);
        }
        finally { _breathing = false; }
    }
    public void MsgLoop()
    {
        RequireReady(); lock (_loopMutex)
        {
            if (_phase != 0) throw new InvalidOperationException("NEW policy rejects overlapping/reentrant loop phases");
            _phase = 1; try { foreach (string address in PollOrder) pollBoundary(address); } finally { _phase = 0; }
        }
    }
    public CoreBreatheResult MainLoop()
    {
        RequireReady(); lock (_loopMutex)
        {
            if (_phase != 0) throw new InvalidOperationException("NEW policy rejects overlapping/reentrant loop phases");
            _phase = 2;
            try
            {
                var result = core.Breathe();
                if (result.Advanced) frameMaintenance?.Invoke(result.Frame); // 0x453907 and following boundaries, internals absent.
                return result;
            }
            finally { _phase = 0; }
        }
    }
    public void RequestStop() => _running = false; // NEW managed control, not an original exported method.
    public void Cleanup()
    {
        if (_cleaned) return; // NEW idempotence policy, not claimed original behavior.
        if (_breathing || _phase != 0) throw new InvalidOperationException("NEW policy rejects cleanup during any active loop phase");
        _cleaned = true; _ready = _running = false;
        cleanupBoundary(CleanupBoundary.NoOpBoundaryAt4862F2); // Observed empty function; trace boundary only.
        lock (_loopMutex)
        {
            cleanupBoundary(CleanupBoundary.StopServerUnderLock);
            if (_hasShell) { cleanupBoundary(CleanupBoundary.ReleaseCoreShell); _hasShell = false; }
            cleanupBoundary(CleanupBoundary.CoreUninitialize); core.Cleanup();
            cleanupBoundary(CleanupBoundary.ClientCleanupAt4862FC);
            cleanupBoundary(CleanupBoundary.ReleaseConnectionAt1F64F80);
            cleanupBoundary(CleanupBoundary.ReleaseConnectionAt1F64700);
            cleanupBoundary(CleanupBoundary.ReleaseConnectionAt1F5D5A0);
            cleanupBoundary(CleanupBoundary.ReleaseConnectionAt1F5DE20);
            cleanupBoundary(CleanupBoundary.ReleaseConnectionAt1F66120);
            cleanupBoundary(CleanupBoundary.DestroyServerContainer);
        }
    }
    private void RequireReady()
    { if (!_ready || _cleaned || !_hasShell) throw new InvalidOperationException("Server lifecycle is not ready"); }
}

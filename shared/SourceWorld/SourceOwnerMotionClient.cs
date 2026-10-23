namespace Jianxia2.Shared.SourceWorld;

public readonly record struct SourceOwnerMotionIntent(ulong Operation, SourceOwnerMotionKind Kind, SourceOwnerPoint? Target);

// Owner-thread only. No timers, networking, teleport, or server-authority mutation.
// Build a stock 47/49 from the current accepted position when consuming an intent;
// do not pre-encode the queued target with an obsolete predicted position.
public sealed class SourceOwnerMotionClient
{
    private readonly int _thread = Environment.CurrentManagedThreadId;
    public const double DefaultSegmentMetres = 2, MaximumSegmentMetres = 4;
    private readonly SourceOwnerMotionScope _scope;
    private readonly double _segmentMetres;
    private SourceOwnerPoint _segmentOrigin, _segmentTarget;
    private ulong _highWater, _active;
    private bool _stopSent, _retired;
    private SourceOwnerPoint? _latest;
    public SourceOwnerPoint Position { get; private set; }
    public bool WaitingForAuthority { get; private set; }
    public SourceOwnerMotionClient(SourceOwnerMotionScope scope, SourceOwnerPoint initial, double segmentMetres = DefaultSegmentMetres)
    {
        if (!scope.IsValid || !initial.IsValid || !double.IsFinite(segmentMetres) || segmentMetres < .25 || segmentMetres > MaximumSegmentMetres) throw new ArgumentException("owner_motion_initial");
        _scope = scope; Position = initial; _segmentMetres = segmentMetres;
    }
    public SourceOwnerMotionIntent? Click(SourceOwnerPoint target)
    {
        AssertThread(); if (_retired || !target.IsValid) return null;
        // Canonicalize to the float32 coordinates that original 47 actually carries.
        target = new((float)target.X, (float)target.Z);
        _latest = target;
        if (_active == 0) return BeginSegment(target);
        // NEW source-only policy: finish the bounded current segment. A new click
        // replaces only the pending destination; explicit Stop is the sole 49 producer.
        return null;
    }
    public SourceOwnerMotionIntent? Stop()
    {
        AssertThread(); _latest = null;
        if (_retired || _active == 0 || _stopSent) return null;
        _stopSent = true; WaitingForAuthority = true;
        return new(_active, SourceOwnerMotionKind.Stop, null);
    }
    // Local visual arrival never emits stock 49. It does not complete the operation.
    public void PredictedArrival(ulong operation)
    {
        AssertThread(); if (!_retired && operation == _active && operation != 0) WaitingForAuthority = true;
    }
    public bool ApplyTerminal(SourceOwnerMotionTerminal terminal, out SourceOwnerMotionIntent? next, Func<SourceOwnerPoint,SourceOwnerPoint,bool>? canStart = null)
    {
        AssertThread(); ArgumentNullException.ThrowIfNull(terminal); next = null;
        if (_retired || !terminal.IsValid || terminal.Scope != _scope || terminal.Operation != _active || _active == 0 ||
            terminal.Reason == SourceOwnerTerminalReason.ExplicitStopCommandConsumed && !_stopSent) return false;
        var pending = _latest;
        if(pending is { } candidate && (candidate == terminal.Position ||
            terminal.Position == _segmentOrigin && !_stopSent ||
            terminal.Reason == SourceOwnerTerminalReason.WalkCommandCompletedCauseUnknown && terminal.Position != _segmentTarget ||
            canStart is not null && !canStart(terminal.Position,candidate)))pending=null;
        // Check overflow before any state mutation; never retire the current operation halfway.
        if (pending is not null && _highWater == ulong.MaxValue) throw new InvalidOperationException("owner_motion_sequence_exhausted");
        Position = terminal.Position; _active = 0; _stopSent = false; WaitingForAuthority = false;
        _latest = pending; if (pending is { } target) next = BeginSegment(target);
        return true;
    }
    public void Retire()
    { AssertThread(); _retired = true; _active = 0; _latest = null; WaitingForAuthority = false; }
    private SourceOwnerMotionIntent BeginSegment(SourceOwnerPoint goal)
    {
        double dx=goal.X-Position.X,dz=goal.Z-Position.Z,distance=Math.Sqrt(dx*dx+dz*dz);
        double take=distance>_segmentMetres?_segmentMetres/distance:1;
        var target=new SourceOwnerPoint((float)(Position.X+dx*take),(float)(Position.Z+dz*take));
        _segmentOrigin=Position;_segmentTarget=target;
        ulong sequence = checked(_highWater + 1); _highWater = sequence; _active = sequence;
        _stopSent = false; WaitingForAuthority = false; return new(sequence, SourceOwnerMotionKind.Start, target);
    }
    private void AssertThread()
    { if (Environment.CurrentManagedThreadId != _thread) throw new InvalidOperationException("owner_motion_thread"); }
}

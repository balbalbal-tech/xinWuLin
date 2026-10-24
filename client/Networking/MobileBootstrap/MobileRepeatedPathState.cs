using Jianxia2.Shared.SourceWorld;
using System.Diagnostics;
using Jianxia2.Shared.Diagnostics;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
using Packet = Jianxia2.MobileWorldProtocol.Packet;

namespace Jianxia2.Client.Networking.MobileBootstrap;

/// <summary>Opaque, local-only callback ownership. Never serialized into stock 47/49.</summary>
public sealed class MobilePathOperation
{
    internal MobilePathOperation() { }
}

public sealed record MobileRepeatedMotion(Vector3f Position, Vector3f Direction, bool Moving);

/// <summary>
/// An immutable snapshot of an ordered writer action. FlushProof is a barrier before each
/// movement packet, not a newly invented wire packet. The writer must implement that barrier
/// if proof54 is enabled. No operation tag exists here: a legally queued49 survives replacement.
/// </summary>
public sealed class MobilePathWriterAction
{
    private readonly Packet? _packet;
    public bool FlushProof => _packet is null;
    public Packet? Packet => _packet is null ? null : new(_packet.Opcode, (byte[])_packet.Payload.Clone());
    public SourceOwnerMotionCommand? OwnerCommand { get; }
    internal MobilePathWriterAction(Packet? packet, SourceOwnerMotionCommand? ownerCommand = null) { _packet = packet; OwnerCommand = ownerCommand; }
}

/// <summary>
/// NEW bounded repeated predictor, not server authority. Default is one clear segment;
/// the separately negotiated multicorner subset preserves one47/operation over the full route.
/// ALL access belongs to the constructing thread (normally Godot's main thread). Marshal input,
/// frame callbacks and lifecycle events there; do not await or call user callbacks within a
/// transition. Drain on that same thread and append the ENTIRE batch to one scope's ordered
/// writer synchronously, before yielding or handling another event. The writer must not filter
/// queued actions by the latest operation. Retire also requires retiring that external writer.
/// </summary>
public sealed class MobileRepeatedPathState
{
    private readonly int _thread = Environment.CurrentManagedThreadId;
    private readonly Queue<MobilePathWriterAction> _outbox = new();
    private const int MaximumPendingActions = 256; // NEW local backpressure, not GS capacity5.
    private SourceOwnerMotionClient? _ownerMotion;
    // NEW v2: only interpolate adjacent committed samples; no velocity extrapolation.
    private bool _confirmedProgress;
    private readonly Queue<(SourceOwnerPoint Point,SourceOwnerPoint Facing,double Seconds)> _confirmedEdges=new();
    private SourceOwnerMotionProgress? _lastProgress;
    private ulong _closedProgressOperation; // NEW v2 terminal seals this operation, not its render buffer.
    private double _confirmedEdgeRemaining;
    public bool SourceOwnerPresentationSettled { get { AssertThread(); return _confirmedEdges.Count==0; } }
    public int ConfirmedSampleCount { get { AssertThread(); return _confirmedEdges.Count; } }
    public SourceOwnerMotionProgress? LastConfirmedProgress { get { AssertThread(); return _lastProgress; } }

    private SourceOwnerMotionScope _ownerScope;
    private ulong _ownerOperation;
    private object? _ownerGoalIdentity, _ownerStartGoal, _ownerStopGoal;
    private bool _ownerGoalLive, _ownerGoalEnded, _ownerGoalSettled;
    private readonly ObjGuid _hero;
    private readonly MobileMovementProofCollector? _proof;
    private NavigationMesh? _navigation;
    private MobileSpeedSettings? _settings;
    private MobilePathOperation? _active;
    private readonly bool _multiCornerPath;
    private MobileClientPathTimingRecorder? _timing;
    internal MobileClientPathTimingRecorder EnableTimingDiagnosticsForTest()
    {
        AssertThread();
        if(!_multiCornerPath||_hasStarted||_retired||_timing is not null)throw new InvalidOperationException("path_timing_before_multicorner_start_required");
        return _timing=new(Stopwatch.Frequency);
    }
    private Vector3f[]? _route;
    private int _routeIndex;
    private Vector3f _target, _direction;
    private double _x, _z;
    private bool _ready, _retired, _hasStarted;

    public MobileRepeatedPathState(ObjGuid hero, Vector3f position, Vector3f direction, bool enableMoveProofCollection = false, bool enableMultiCornerPath = false)
    {
        if (hero.TypeId != 11 || !Domain(position) || !Direction(direction))
            throw new InvalidDataException("repeated_motion_initial");
        if(enableMultiCornerPath&&enableMoveProofCollection)throw new ArgumentException("multicorner_proof54_not_enabled");
        _multiCornerPath=enableMultiCornerPath;
        _hero = hero; _x = position.X; _z = position.Z; _direction = direction;
        if (enableMoveProofCollection) _proof = new(); // NEW opt-in; no live facade enables it.
    }
    // Local goal identity spans short server-owned segments. Prediction never settles it.
    public bool SourceOwnerMotionEnabled { get { AssertThread(); return _ownerMotion is not null; } }
    public object? SourceOwnerGoalIdentity { get { AssertThread(); return _ownerGoalIdentity; } }
    public bool SourceOwnerGoalEnded { get { AssertThread(); return _ownerGoalEnded; } }
    /// <summary>Matching command terminated, not proof of destination arrival. Initial accepted idle is also settled.</summary>
    public bool SourceOwnerGoalSettled { get { AssertThread(); return _ownerGoalSettled; } }
    public ObjGuid HeroGuid { get { AssertThread(); return _hero; } }
    public MobilePathOperation? ActiveOperation { get { AssertThread(); return _active; } }
    /// <summary>Local proof of exact natural endpoint completion; never a server ACK.</summary>
    public MobilePathOperation? ReachedOperation { get; private set; }
    public MobileRepeatedMotion Motion { get { AssertThread(); return new(Position, _direction, _confirmedProgress ? _confirmedEdges.Count>0 || _ownerGoalLive&&!_ownerGoalEnded : _active is not null); } }
    public bool CanClick { get { AssertThread(); return !_retired && _ready && _navigation is not null; } }
    public bool IsRetired { get { AssertThread(); return _retired; } }
    private Vector3f Position => new((float)_x, 0, (float)_z);

    public void SetNavigation(NavigationMesh navigation)
    {
        AssertThread();
        if (_retired || _hasStarted || navigation is null || !navigation.IsNative || !navigation.Contains((float)_x, (float)_z))
            throw new InvalidOperationException("repeated_navigation_state");
        _navigation = navigation;
    }

    /// <summary>Queues57 after installation. Readiness is explicitly acknowledged by the future facade.</summary>
    public void Install(MobileSpeedSettings settings)
    {
        AssertThread();
        if (_retired || _settings is not null || settings is null || settings.Speed != 4f || _ownerMotion is not null && settings.SpeedEpoch != _ownerScope.SpeedEpoch)
            throw new InvalidDataException("repeated_speed_policy");
        var packet = MobileWorldCodec.EncodeSpeedAcknowledgment(new(settings.SpeedEpoch, settings.AckKey));
        EnsureRoom(1);
        if (_proof?.SyncMoveSpeed(settings.SpeedEpoch, settings.Speed) is { } previous) _outbox.Enqueue(new(previous));
        _settings = settings; _outbox.Enqueue(new(packet));
    }
    public void AcknowledgmentQueued()
    {
        AssertThread();
        if (_retired || _settings is null || _ready || _outbox.Count != 0)
            throw new InvalidOperationException("repeated_speed_ack_state");
        _ready = true; // caller has synchronously appended drained57 to this scope's writer
    }

    /// <summary>Direct AutoWay-style replace: capture current P/D, append47, replace ownership, no49(A).</summary>
    public MobilePathOperation? TryWalk(Vector3f target)
    {
        AssertThread();
        if (!CanClick || !Domain(target)) return null;
        if (_ownerMotion is not null) return TryOwnerWalk(target);
        if (_multiCornerPath) return TryWalkRoute(target);
        double dx = target.X - _x, dz = target.Z - _z, distance = Math.Sqrt(dx * dx + dz * dz);
        var origin = Position;
        if (distance > 256 || !_navigation!.ContainsSegment(new(origin.X, 0, origin.Z), new(target.X, 0, target.Z))) return null;
        // Zero length is a complete transaction:47 then49 at the same P/D, before the next click.
        EnsureRoom(distance == 0 ? 4 : 2);
        var start = MobileWorldCodec.EncodeWalkRequest(new(_settings!.SpeedEpoch, origin, _direction, target, 0, 0, new[] { target }));
        var zeroStop = distance == 0 ? EncodeStop() : null;
        var operation = new MobilePathOperation();
        AppendMovement(start);
        ReachedOperation = null; _active = operation; _target = target; _hasStarted = true;
        if (distance > 0) _direction = new((float)(dx / distance), 0, (float)(dz / distance));
        else { AppendMovement(zeroStop!); ReachedOperation = operation; ClearActive(); }
        return operation;
    }

    // Original47 fresh index0/list shape over the existing NEW polygon provider.
    // Limits are NEW:256 points and256m total, never a claim of a GS limit.
    private MobilePathOperation? TryWalkRoute(Vector3f target)
    {
        var origin=Position;
        var raw=_navigation!.FindPath(new(origin.X,0,origin.Z),new(target.X,0,target.Z));
        if(raw is null || raw.Count is <1 or >256)return null;
        var points=raw.Select(p=>new Vector3f(p.X,p.Y,p.Z)).ToArray();
        if(points[^1]!=target)return null;
        double length=0;var previous=origin;
        foreach(var point in points)
        {
            if(!Domain(point)||!_navigation.ContainsSegment(new(previous.X,0,previous.Z),new(point.X,0,point.Z)))return null;
            length+=Math.Sqrt(Math.Pow(point.X-previous.X,2)+Math.Pow(point.Z-previous.Z,2));
            if(!double.IsFinite(length)||length>256)return null;
            previous=point;
        }
        EnsureRoom(length==0?4:2);
        var start=MobileWorldCodec.EncodeWalkRequest(new(_settings!.SpeedEpoch,origin,_direction,target,0,0,Array.AsReadOnly(points)));
        var operation=new MobilePathOperation();AppendMovement(start);
        ReachedOperation=null;_active=operation;_target=target;_route=points;_routeIndex=0;_hasStarted=true;
        _timing?.Started47(operation,Stopwatch.GetTimestamp(),new(target.X,target.Z));
        if(length==0)Finish(reached:true);
        return operation;
    }
    private void AdvanceRoute(double seconds)
    {
        EnsureRoom(2);
        double remaining=_settings!.Speed*Math.Min(seconds,.125d);
        // Preserve one operation and one total frame budget across all corners.
        while(_route is {} points && _routeIndex<points.Length && remaining>0)
        {
            var next=points[_routeIndex];double dx=next.X-_x,dz=next.Z-_z,distance=Math.Sqrt(dx*dx+dz*dz);
            if(distance==0){_routeIndex++;continue;}
            _direction=new((float)(dx/distance),0,(float)(dz/distance));
            double take=Math.Min(distance,remaining);
            if(take==distance){_x=next.X;_z=next.Z;_routeIndex++;}
            else{_x+=dx/distance*take;_z+=dz/distance*take;}
            remaining-=take;
        }
        if(_route is {} route && _routeIndex==route.Length)Finish(reached:true);
    }

    /// <summary>Explicit stop snapshots current prediction synchronously; no owner terminal ACK wait.</summary>
    public bool RequestStop()
    {
        AssertThread();
        if (_ownerMotion is not null)
        {
            EnsureRoom(2);
            if(_ownerMotion.Stop() is not { } intent)return false;
            BeginOwnerGoal();AppendOwnerIntent(intent);ClearActive();return true;
        }
        if (_retired || _active is null) return false;
        Finish(); return true;
    }

    /// <summary>
    /// Optional deferred completion entry: obsolete callbacks are harmless. Only an operation
    /// already at its target can complete; completion does not teleport to a caller-reported P.
    /// Advance normally completes synchronously, so its later duplicate callback is a no-op.
    /// </summary>
    public bool TryComplete(MobilePathOperation operation)
    {
        AssertThread();
        if (_retired || _active is null || !ReferenceEquals(operation, _active) || _x != _target.X || _z != _target.Z || (_route is {} route && _routeIndex<route.Length)) return false;
        Finish(reached: true); return true;
    }

    /// <summary>Source-shaped render delta capped at0.125s (Hero.GetMoveDeltaTime).
    /// NEW spatial subset: speed4, immediate turn and exact local endpoint, not GS near16.</summary>
    public void Advance(MobilePathOperation operation, double seconds)
    {
        AssertThread();
        if (_retired || _active is null || !ReferenceEquals(operation, _active) || !double.IsFinite(seconds) || seconds < 0) return;
        if(_confirmedProgress){AdvanceConfirmed(seconds);return;}
        _timing?.Advance(operation,Stopwatch.GetTimestamp(),seconds);
        if (_route is not null) { AdvanceRoute(seconds); return; }
        EnsureRoom(2); // includes proof room when enabled, before changing P/D
        _proof?.EnsureAppendable();
        double dx = _target.X - _x, dz = _target.Z - _z, distance = Math.Sqrt(dx * dx + dz * dz);
        double budget = _settings!.Speed * Math.Min(seconds, 0.125d);
        if (distance <= budget)
        {
            _x = _target.X; _z = _target.Z;
            _proof?.Append(Position, _direction, (float)(distance / _settings.Speed));
            Finish(reached: true); // proof of the final consumed segment precedes49
        }
        else if (budget > 0)
        {
            _x += dx / distance * budget; _z += dz / distance * budget;
            _proof?.Append(Position, _direction, (float)Math.Min(seconds, 0.125d));
        }
        // No accumulation/catch-up: source Hero caps EACH render delta. Server
        // accepted18Hz callbacks are an independent authority clock.

    }

    /// <summary>Explicit render-frame boundary, matching the source coroutine flush.
    /// No timer or network send is created. A future enabled facade must call this before draining.</summary>
    public void EndRenderFrame()
    {
        AssertThread();
        if (_retired || _proof is null) return;
        EnsureRoom(1); FlushCollectedProof();
    }
    private void FlushCollectedProof()
    { if (_proof?.Flush() is { } packet) _outbox.Enqueue(new(packet)); }

    /// <summary>Transfer FIFO ownership once. Writer delay must not re-order or discard old legal49.</summary>
    public IReadOnlyList<MobilePathWriterAction> DrainActions()
    {
        AssertThread(); var batch = Array.AsReadOnly(_outbox.ToArray()); _outbox.Clear(); return batch;
    }
    /// <summary>Source death stops the local route, without synthesizing49 or retiring this map owner.</summary>
    public void StopForDeath()
    {
        AssertThread();if(_retired)return;
        if(_proof is not null)throw new InvalidOperationException("death_stop_proof_domain");
        if(_active is {} timingOperation)_timing?.Retire(timingOperation);
        _ownerMotion?.Retire();RetireOwnerGoal();_confirmedEdges.Clear();_lastProgress=null;_confirmedEdgeRemaining=0;ReachedOperation=null;ClearActive();_outbox.Clear();
    }
    public void Retire()
    {
        AssertThread();if(_active is {} timingOperation)_timing?.Retire(timingOperation);
        _ownerMotion?.Retire();RetireOwnerGoal();_confirmedEdges.Clear();_lastProgress=null;_confirmedEdgeRemaining=0;
        _retired = true; _ready = false; ReachedOperation = null; ClearActive(); _navigation = null;
        _settings = null; _proof?.Retire(); _outbox.Clear(); // old scope's untransferred packets must never reach new selection
    }
    private void Finish(bool reached = false)
    {
        if(_ownerMotion is not null && reached)
        {
            _ownerMotion.PredictedArrival(_ownerOperation);
            ReachedOperation=_active;ClearActive();return;
        }
        EnsureRoom(2); var stop = EncodeStop();
        AppendMovement(stop); // irrevocably ordered before any later47 in this live scope
        if(_active is {} timingOperation)_timing?.Finished49(timingOperation,Stopwatch.GetTimestamp(),new(_x,_z),reached);
        ReachedOperation = reached ? _active : null;
        ClearActive(); // First/Move/Last-equivalent completion is atomic; no external callback gap
    }
    public void InstallSourceOwnerMotion(SourceOwnerMotionScope scope, double segmentMetres = SourceOwnerMotionClient.DefaultSegmentMetres)
        => InstallSourceOwnerMotion(scope,segmentMetres,false);
    public void InstallSourceOwnerMotion(SourceOwnerMotionScope scope,double segmentMetres,bool confirmedProgress)
    {
        AssertThread();
        if(_retired||_hasStarted||_settings is not null||_ownerMotion is not null||_multiCornerPath||_proof is not null||scope.Hero!=_hero.Raw)
            throw new InvalidDataException("owner_motion_predictor_scope");
        _ownerScope=scope;_ownerMotion=new(scope,new(_x,_z),segmentMetres);_confirmedProgress=confirmedProgress;
        _ownerGoalLive=true;_ownerGoalEnded=true;_ownerGoalSettled=true;
    }
    public bool ApplySourceOwnerTerminal(SourceOwnerMotionTerminal terminal)
    {
        AssertThread();if(_ownerMotion is null||_retired||_settings is null)return false;
        EnsureRoom(2);
        bool CanStart(SourceOwnerPoint origin,SourceOwnerPoint target)
        {
            double dx=target.X-origin.X,dz=target.Z-origin.Z;
            return Math.Sqrt(dx*dx+dz*dz)<=256&&_navigation is not null&&
                _navigation.ContainsSegment(new((float)origin.X,0,(float)origin.Z),new((float)target.X,0,(float)target.Z));
        }
        // Stop ACK belongs to the Stop goal; a natural terminal still belongs to
        // the old Start goal, even when a newer Click/Stop was accepted meanwhile.
        object? commandGoal=terminal.Reason==SourceOwnerTerminalReason.ExplicitStopCommandConsumed?_ownerStopGoal:_ownerStartGoal;
        if(_confirmedProgress && terminal.Scope==_ownerScope && terminal.Operation==_ownerOperation &&
            (_lastProgress is not {} progress || progress.Operation!=terminal.Operation || progress.Position!=terminal.Position ||
             progress.RuntimeRevision!=terminal.RuntimeRevision || progress.DurableRevision!=terminal.DurableRevision))
            throw new InvalidDataException("owner_terminal_without_confirmed_sample");
        if(!_ownerMotion.ApplyTerminal(terminal,out var next,CanStart))return false;
        if(_confirmedProgress)_closedProgressOperation=terminal.Operation;
        if(!_confirmedProgress){_x=terminal.Position.X;_z=terminal.Position.Z;}
        ClearActive();ReachedOperation=null;
        _ownerGoalEnded=next is null;
        _ownerGoalSettled=_ownerGoalEnded&&_ownerGoalIdentity is not null&&ReferenceEquals(commandGoal,_ownerGoalIdentity);
        _ownerStartGoal=_ownerStopGoal=null;
        if(next is { } intent)AppendOwnerIntent(intent);
        return true;
    }
    public bool ApplySourceOwnerProgress(SourceOwnerMotionProgress sample)
    {
        AssertThread();
        if(!_confirmedProgress||_retired||_ownerMotion is null||_settings is null)return false;
        if(!sample.IsValid)throw new InvalidDataException("owner_progress_invalid");
        if(sample.Scope!=_ownerScope||sample.Operation!=_ownerOperation||sample.Operation<=_closedProgressOperation)return false;
        if(_lastProgress is {} old && sample.Sequence<=old.Sequence)return false;
        ulong expected=_lastProgress is {} last?checked(last.Sequence+1):1;
        if(sample.Sequence!=expected || _lastProgress is {} previous &&
            (sample.Frame<=previous.Frame||sample.ServerElapsedMilliseconds<previous.ServerElapsedMilliseconds||
             sample.RuntimeRevision<previous.RuntimeRevision||sample.DurableRevision<=previous.DurableRevision))
            throw new InvalidDataException("owner_progress_order");
        var origin=_lastProgress?.Position??new SourceOwnerPoint(_x,_z);
        double distance=Math.Sqrt(Math.Pow(sample.Position.X-origin.X,2)+Math.Pow(sample.Position.Z-origin.Z,2));
        double bound=_lastProgress is {} prior?4d/18*(sample.Frame-prior.Frame)+.02:SourceSingleMapPlayerContract.AuthoritativeSegmentMetres+.02;
        if(distance>bound||_navigation is null||!_navigation.ContainsSegment(new((float)origin.X,0,(float)origin.Z),new((float)sample.Position.X,0,(float)sample.Position.Z)))
            throw new InvalidDataException("owner_progress_spatial");
        if(_confirmedEdges.Count>=64)throw new InvalidDataException("owner_progress_backpressure");
        double duration=_lastProgress is {} timed?Math.Clamp((sample.ServerElapsedMilliseconds-timed.ServerElapsedMilliseconds)/1000d,.001,.125):1d/18;
        _confirmedEdges.Enqueue((sample.Position,sample.Facing,duration));_lastProgress=sample;
        return true;
    }
    public void AdvanceConfirmed(double seconds)
    {
        AssertThread();
        if(!_confirmedProgress||_retired||!double.IsFinite(seconds)||seconds<0)return;
        double remaining=Math.Min(seconds,.125);
        while(remaining>0&&_confirmedEdges.TryPeek(out var edge))
        {
            if(_confirmedEdgeRemaining<=0)_confirmedEdgeRemaining=edge.Seconds;
            double take=Math.Min(remaining,_confirmedEdgeRemaining),fraction=take/_confirmedEdgeRemaining;
            _x+=(edge.Point.X-_x)*fraction;_z+=(edge.Point.Z-_z)*fraction;
            _direction=new((float)edge.Facing.X,0,(float)edge.Facing.Z);
            remaining-=take;_confirmedEdgeRemaining-=take;
            if(_confirmedEdgeRemaining<=0){_x=edge.Point.X;_z=edge.Point.Z;_confirmedEdges.Dequeue();}
        }
    }
    private MobilePathOperation? TryOwnerWalk(Vector3f target)
    {
        if(!_ownerGoalLive||_navigation is null||!_navigation.Contains(target.X,target.Z))return null;
        var authority=_ownerMotion!.Position;
        if(Math.Sqrt(Math.Pow(target.X-authority.X,2)+Math.Pow(target.Z-authority.Z,2))>256 ||
            !_navigation.ContainsSegment(new((float)authority.X,0,(float)authority.Z),new(target.X,0,target.Z)))return null;
        EnsureRoom(2);
        var intent=_ownerMotion!.Click(new(target.X,target.Z));
        BeginOwnerGoal();
        if(intent is { } action)AppendOwnerIntent(action);
        return _active??new MobilePathOperation(); // accepted pending target; no fake movement packet
    }
    private void AppendOwnerIntent(SourceOwnerMotionIntent intent)
    {
        Packet packet;
        if(intent.Kind==SourceOwnerMotionKind.Start && intent.Target is { } target)
        {
            _ownerStartGoal=_ownerGoalIdentity??throw new InvalidOperationException("owner_start_without_goal");_ownerStopGoal=null;
            _ownerOperation=intent.Operation;_target=new((float)target.X,0,(float)target.Z);
            var authority=_ownerMotion!.Position;
            var observation=_confirmedProgress?new Vector3f((float)authority.X,0,(float)authority.Z):Position;
            packet=MobileWorldCodec.EncodeWalkRequest(new(_settings!.SpeedEpoch,observation,_direction,_target,0,0,new[]{_target}));
            _active=new MobilePathOperation();ReachedOperation=null;_hasStarted=true;
            double dx=_target.X-_x,dz=_target.Z-_z,distance=Math.Sqrt(dx*dx+dz*dz);
            if(distance>0)_direction=new((float)(dx/distance),0,(float)(dz/distance));
        }
        else { _ownerStopGoal=_ownerGoalIdentity??throw new InvalidOperationException("owner_stop_without_goal");packet=EncodeStop(); }
        _outbox.Enqueue(new(null));
        _outbox.Enqueue(new(packet,new SourceOwnerMotionCommand(_ownerScope,intent.Operation,intent.Kind,packet.Payload)));
    }
    private void BeginOwnerGoal()
    { _ownerGoalIdentity=new object();_ownerGoalEnded=false;_ownerGoalSettled=false; }
    private void RetireOwnerGoal()
    { _ownerGoalLive=false;_ownerGoalIdentity=_ownerStartGoal=_ownerStopGoal=null;_ownerGoalEnded=false;_ownerGoalSettled=false; }
    private Packet EncodeStop() => MobileWorldCodec.EncodeStopRequest(new(_settings!.SpeedEpoch, Position, _direction, false));
    private void ClearActive() { _active = null; _target = default; _route=null; _routeIndex=0; }
    private void AppendMovement(Packet packet) { FlushCollectedProof(); _outbox.Enqueue(new(null)); _outbox.Enqueue(new(packet)); }
    private void EnsureRoom(int count)
    { if (_outbox.Count > MaximumPendingActions - count - (_proof is null ? 0 : 1)) throw new InvalidOperationException("repeated_writer_backpressure"); }
    private void AssertThread()
    { if (Environment.CurrentManagedThreadId != _thread) throw new InvalidOperationException("repeated_wrong_thread"); }
    private static bool Domain(Vector3f p) => float.IsFinite(p.X) && float.IsFinite(p.Z) && p.Y == 0 && p.X >= 0 && p.Z >= 0 && p.X <= 100000 && p.Z <= 100000;
    private static bool Direction(Vector3f p) => float.IsFinite(p.X) && float.IsFinite(p.Z) && p.Y == 0 && Math.Abs(p.X) <= 1.001 && Math.Abs(p.Z) <= 1.001;
}


/// <summary>Source-shaped MoveProver fragment state. It has no session, clock or sender.
/// NEW bounded/retirement policy; not an implementation of a GS proof validator.</summary>
public sealed class MobileMovementProofCollector
{
    private readonly int _thread = Environment.CurrentManagedThreadId;
    private readonly List<MobileMovementFragment> _fragments = new();
    private uint _epoch;
    private float _speed;
    private bool _retired;
    private void Live()
    {
        if (Environment.CurrentManagedThreadId != _thread) throw new InvalidOperationException("proof_wrong_thread");
        if (_retired) throw new InvalidOperationException("proof_retired");
    }
    public void EnsureAppendable()
    {
        Live();
        if (_fragments.Count >= MobileWorldCodec.MaximumMovementProofFragments)
            throw new InvalidOperationException("proof_fragment_capacity");
    }
    public void Append(Vector3f position, Vector3f direction, float consumedSeconds)
    {
        EnsureAppendable();
        if (!Finite(position) || !Finite(direction) || !float.IsFinite(consumedSeconds) || consumedSeconds < 0)
            throw new InvalidDataException("proof_fragment_domain");
        _fragments.Add(new(position, direction, consumedSeconds));
    }
    public Packet? SyncMoveSpeed(uint epoch, float speed)
    {
        Live();
        if (!float.IsFinite(speed) || speed < 0) throw new InvalidDataException("proof_speed_domain");
        var previous = Flush(); // old epoch/speed must be encoded before replacement and future57
        _epoch = epoch; _speed = speed; return previous;
    }
    public Packet? Flush()
    {
        Live();
        if (_fragments.Count == 0) return null;
        float total = 0;
        foreach (var fragment in _fragments) total += fragment.CostSeconds;
        var packet = MobileWorldCodec.EncodeMovementProof(new(total, _speed, _epoch, _fragments));
        _fragments.Clear(); // no clear if encoding failed
        return packet;
    }
    public void Retire()
    {
        if (Environment.CurrentManagedThreadId != _thread) throw new InvalidOperationException("proof_wrong_thread");
        _retired = true; _fragments.Clear(); _speed = 0; _epoch = 0;
    }
    private static bool Finite(Vector3f v) => float.IsFinite(v.X) && float.IsFinite(v.Y) && float.IsFinite(v.Z);
}

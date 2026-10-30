using System;
using System.Collections.Generic;
using System.Numerics;
namespace Jianxia2.Client.World;

/// <summary>Presentation-only replay of already received server points. No destination,
/// prediction or gameplay position is used. The server's supplied movement speed sets
/// segment travel time; receive batching and duplicate world refreshes cannot reset it.</summary>
internal sealed class BufferedActorMotion
{
    internal const double StartBufferSeconds = .10;
    internal const double MaximumQueuedSeconds = .50;
    private readonly Queue<Vector3> _points = new();
    private bool _initialized, _networkMoving, _started;
    private double _wait, _motionSilence;
    internal const double MaximumMovingSilenceSeconds = .50;
    // Original Unit.UpdateTurnAndMoveState selects Run from active path state,
    // not whether one rendered frame advanced. Silence timeout is NEW bounded
    // presentation policy: no fresh movement sample for .5s releases Run.
    internal bool WantsLocomotion => _points.Count>0 || (_networkMoving && _motionSilence<=MaximumMovingSilenceSeconds);
    private float _speed;
    internal Vector3 Position { get; private set; }
    internal Vector3 Latest { get; private set; }
    internal bool IsMoving { get; private set; }
    internal int PendingPoints => _points.Count;
    internal BufferedActorMotion(float speed) => SetSpeed(speed);
    internal void SetSpeed(float speed)
    { if(!float.IsFinite(speed)||speed<=0||speed>100)throw new ArgumentOutOfRangeException(nameof(speed));_speed=speed; }
    // Opt-in lifecycle hooks: no position changes and legacy Push/Step behavior untouched.
    internal void SetAuthoritativeActive(bool active) => _networkMoving=active;
    internal void BeginAuthoritativeCommand() { if(_points.Count==0){_started=false;_wait=0;} }
    internal void Reset(Vector3 point, bool moving)
    {
        _points.Clear(); Position=Latest=point;_initialized=true;_networkMoving=moving;
        _started=false;_wait=0;_motionSilence=0;IsMoving=false;
    }
    internal void Push(Vector3 point, bool moving, bool snap=false)
    {
        if(!float.IsFinite(point.X)||!float.IsFinite(point.Y)||!float.IsFinite(point.Z))throw new ArgumentOutOfRangeException(nameof(point));
        if(!_initialized||snap||Vector3.DistanceSquared(Latest,point)>100){Reset(point,moving);return;}
        bool intentChanged=_networkMoving!=moving;_networkMoving=moving;
        if(intentChanged)_motionSilence=0;
        if(Vector3.DistanceSquared(Latest,point)<=1e-10f)return; // repeated ApplyWorld is not a new sample
        if(!_started&&_points.Count==0)_wait=StartBufferSeconds;
        _points.Enqueue(point);Latest=point;_motionSilence=0;
        // A long suspension or discontinuity must not replay a stale walk for seconds.
        float distance=0;var from=Position;
        foreach(var next in _points){distance+=HorizontalDistance(from,next);from=next;}
        if(distance/_speed>MaximumQueuedSeconds||_points.Count>32)Reset(point,moving);
    }
    internal Vector3 Step(double delta)
    {
        if(!double.IsFinite(delta)||delta<0)throw new ArgumentOutOfRangeException(nameof(delta));
        if(delta>.5){Reset(Latest,_networkMoving);_motionSilence=delta;return Position;}
        _motionSilence+=delta;
        var before=Position;
        if(_points.Count==0){IsMoving=false;if(!_networkMoving)_started=false;return Position;}
        if(_wait>0){double waiting=Math.Min(_wait,delta);_wait-=waiting;delta-=waiting;}
        if(delta>0)_started=true;
        double budget=delta*_speed;
        while(_points.Count>0&&budget>1e-9)
        {
            var next=_points.Peek();float distance=HorizontalDistance(Position,next);
            if(distance<=1e-6f){Position=next;_points.Dequeue();continue;}
            if(budget>=distance){Position=next;_points.Dequeue();budget-=distance;}
            else{Position=Vector3.Lerp(Position,next,(float)(budget/distance));budget=0;}
        }
        IsMoving=Vector3.DistanceSquared(before,Position)>1e-12f;
        if(_points.Count==0&&!_networkMoving)_started=false;
        return Position;
    }
    private static float HorizontalDistance(Vector3 a,Vector3 b)
    {float x=b.X-a.X,z=b.Z-a.Z;return MathF.Sqrt(x*x+z*z);}
}

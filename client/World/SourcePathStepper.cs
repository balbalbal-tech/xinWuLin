using System.Numerics;
namespace Jianxia2.MovementPrototype;

/// <summary>
/// Engine-independent extraction model of canonical jian2Code path distance/time
/// consumption and SmoothMove correction formulas. Presentation only; no authority writes.
/// Navigation search, turn-time consumption, keepDist/off-mesh links, animation and
/// network clock estimation are deliberately not implemented by this small class.
/// Input geometry must already be validated by its owner.
/// </summary>
public sealed class SourcePathStepper
{
    private readonly List<Vector3> _points=[];
    private int _index;
    private long? _lastFrame;
    private double _adjustTime,_timeScale=1;
    private Vector3? _stopTarget;
    private double _stopSpeed;
    public Vector3 Position {get;private set;}
    public double Speed {get;private set;}
    public Vector3 Direction {get;private set;}
    public bool HasPath {get;private set;}
    public bool CorrectingStop=>_stopTarget is not null;
    public int WaypointIndex=>_index;
    public double CorrectionSeconds=>_adjustTime;
    public double CorrectionScale=>_timeScale;
    public double ConsumedPathSeconds {get;private set;}
    public SourcePathStepper(Vector3 position,double speed){CheckPoint(position);Position=position;SetSpeed(speed);}
    public void SetSpeed(double speed)
    {
        if(!double.IsFinite(speed)||speed<0)throw new ArgumentOutOfRangeException(nameof(speed));
        Speed=speed;
    }
    public void Start(IReadOnlyList<Vector3> points,int initialIndex=0)
    {
        if(points.Count==0)throw new ArgumentException("Empty path",nameof(points));
        if(initialIndex<0||initialIndex>=points.Count)throw new ArgumentOutOfRangeException(nameof(initialIndex));
        foreach(var p in points)CheckPoint(p);
        _points.Clear();_points.AddRange(points);_index=initialIndex;HasPath=true;
        _stopTarget=null;_adjustTime=0;_timeScale=1;ConsumedPathSeconds=0;
        // Do not clear lastFrame: replacing a path must not mint a second update.
    }
    public void ReconcileDistance(double selfRemaining,double serverRemaining,bool lastSegment)
    {
        if(!double.IsFinite(selfRemaining)||!double.IsFinite(serverRemaining)||selfRemaining<0||serverRemaining<0||Speed<=.01)
            throw new ArgumentOutOfRangeException(nameof(selfRemaining));
        // Original SmoothMoveComponent.SyncMove4Net(selfDist,netDist,isLastPos).
        _adjustTime=Math.Max(.3,Math.Min(1,lastSegment?serverRemaining/Speed:double.MaxValue));
        _timeScale=Math.Max(.5,Math.Min(1.5,1+(selfRemaining-serverRemaining)/(_adjustTime*Speed)));
    }
    public SourcePathCorrection EvaluatePathCorrection(Vector3 serverPosition,int serverIndex)
        =>SourcePathCorrection.Evaluate(Position,serverPosition,_points,serverIndex,Speed);
    public void ApplyPathCorrection(SourcePathCorrection correction)
    {
        if(correction.PathIndex<0||correction.PathIndex>=_points.Count)throw new ArgumentOutOfRangeException(nameof(correction));
        _index=correction.PathIndex;HasPath=true;_stopTarget=null;
        _adjustTime=correction.Seconds;_timeScale=correction.Scale;
    }
    public void StopFromServer(Vector3 point)
    {
        CheckPoint(point);_points.Clear();_index=0;HasPath=false;_adjustTime=0;
        _stopTarget=point;_stopSpeed=Math.Max(Speed,Distance(Position,point)/.3);
    }
    public void CancelAtCurrentPosition(){_points.Clear();HasPath=false;_stopTarget=null;_adjustTime=0;}
    public void Reset(Vector3 point)
    {
        CheckPoint(point);Position=point;CancelAtCurrentPosition();_index=0;_lastFrame=null;ConsumedPathSeconds=0;
    }
    public Vector3 Step(double delta,long frame)
    {
        if(!double.IsFinite(delta)||delta<0)throw new ArgumentOutOfRangeException(nameof(delta));
        if(_lastFrame==frame)return Position;
        _lastFrame=frame;
        if(_stopTarget is Vector3 stop)
        {
            // Original Unit.UpdateSmoothMove4Stop uses real frame dt, not Hero's cap.
            double distance=Distance(Position,stop),budget=_stopSpeed*delta;
            if(distance<=budget||distance<1e-7){Position=stop;_stopTarget=null;}
            else {Direction=Vector3.Normalize(stop-Position);Position=Lerp(Position,stop,budget/distance);}
            return Position;
        }
        double available=Math.Min(delta,.125); // Hero.GetMoveDeltaTime
        if(_adjustTime>available){_adjustTime-=available;available*=_timeScale;}
        else if(_adjustTime>0){available+=_adjustTime*_timeScale-_adjustTime;_adjustTime=0;}
        if(!HasPath||Speed<=.01)return Position;
        while(available>1e-12&&_index<_points.Count)
        {
            Vector3 next=_points[_index];double distance=Distance(Position,next);
            if(distance<1e-7){Position=next;_index++;continue;}
            Direction=Vector3.Normalize(next-Position);
            double travel=Speed*available;
            if(travel<distance){Position=Lerp(Position,next,travel/distance);ConsumedPathSeconds+=available;available=0;}
            else{double used=distance/Speed;Position=next;ConsumedPathSeconds+=used;available-=used;_index++;}
        }
        if(_index>=_points.Count)HasPath=false;
        return Position;
    }
    private static double Distance(Vector3 a,Vector3 b){double x=b.X-a.X,y=b.Y-a.Y,z=b.Z-a.Z;return Math.Sqrt(x*x+y*y+z*z);}
    private static Vector3 Lerp(Vector3 a,Vector3 b,double t)=>new((float)(a.X+(b.X-a.X)*t),(float)(a.Y+(b.Y-a.Y)*t),(float)(a.Z+(b.Z-a.Z)*t));
    private static void CheckPoint(Vector3 p){if(!float.IsFinite(p.X)||!float.IsFinite(p.Y)||!float.IsFinite(p.Z))throw new ArgumentOutOfRangeException(nameof(p));}
}

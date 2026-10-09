using System.Numerics;
using Jianxia2.Shared;
using Jianxia2.MovementPrototype;
namespace Jianxia2.Client.World;

// Presentation-only path adapter. AutoWay ordering is preserved: local Start
// precedes network send. The owner must negotiate, enforce leases and opt in.
public sealed class PredictedPathAdapter
{
    private readonly NavigationMesh _mesh;
    private readonly PathMovementSessionFence _fence;
    private PathPoint[]? _predicted;
    private PathAccepted? _approved;
    private long? _lastFrame;
    public SourcePathStepper Motion {get;}
    public string LastCorrectionPolicy {get;private set;}="";
    public PredictedPathAdapter(NavigationMesh mesh,PathMovementSessionFence fence,Vector3 position,double speed)
    {_mesh=mesh;_fence=fence;Motion=new(position,speed);}
    // Keep frame ownership across authoritative resets arriving within a frame.
    public Vector3 Step(double delta,long frame)
    {
        if(_lastFrame==frame)return Motion.Position;
        _lastFrame=frame;return Motion.Step(delta,frame);
    }
    public bool Click(PathPoint destination,Action<PathIntent> send)
    {
        if(!_fence.Enabled||_fence.Binding is null||Motion.Speed<=.01||_fence.LastInputSequence>=long.MaxValue-1||
            !double.IsFinite(destination.X)||!double.IsFinite(destination.Z)||Math.Abs(destination.X)>100000||Math.Abs(destination.Z)>100000)return false;
        Vec3 origin=Quantize(Motion.Position.X,Motion.Position.Z),target=Quantize(destination.X,destination.Z);
        if(!_mesh.Contains(origin.X,origin.Z)||!_mesh.Contains(target.X,target.Z))return false;
        var path=_mesh.FindPath(origin,target);if(path is null||path.Count is <1 or >256)return false;
        double distance=0;Vec3 previous=origin;
        foreach(var p in path){if(!_mesh.ContainsSegment(previous,p))return false;distance+=Length(previous,p);previous=p;}
        if(distance>256)return false;
        var intent=new PathIntent{Version=1,RequestId=Guid.NewGuid().ToString("N"),Binding=_fence.Binding,
            InputSequence=checked(_fence.LastInputSequence+1),LastAcknowledgedServerSequence=_fence.LastServerSequence,
            Destination=new(){X=target.X,Z=target.Z}};
        if(!_fence.Register(intent))return false;
        _predicted=path.Select(p=>new PathPoint{X=p.X,Z=p.Z}).ToArray();
        Motion.Start(path.Select(p=>new Vector3(p.X,0,p.Z)).ToArray()); // Original AutoWay order.
        try{send(intent);}catch{Invalidate();throw;}
        return true;
    }
    public bool Stop(Action<PathStop> send)
    {
        if(!_fence.Enabled||_fence.Binding is null||_fence.LastInputSequence>=long.MaxValue-1)return false;
        long sequence=checked(_fence.LastInputSequence+1);
        var request=new PathStop{Version=1,RequestId=Guid.NewGuid().ToString("N"),Binding=_fence.Binding,
            InputSequence=sequence,CancelThroughInputSequence=sequence};
        if(!_fence.Register(request))return false;
        Motion.CancelAtCurrentPosition();_predicted=null;
        try{send(request);}catch{Invalidate();throw;}return true;
    }
    public bool Apply(PathWireMessage message)
    {
        // A caller cannot mutate a route after giving it to this adapter/fence.
        if(message is PathAccepted incoming)
        {PathMovementCodec.Validate(incoming);message=incoming with {Points=incoming.Points.ToArray()};}
        if(!_fence.Apply(message))return false;
        _approved=_fence.AuthorityRoute;
        if(_fence.Disposition==PathUpdateDisposition.AuthorityOnly)return true;
        if(_fence.Disposition==PathUpdateDisposition.ResetRequired)
        {var authority=_fence.AuthorityCursor;if(authority is not null)Motion.Reset(Vector(authority.Position));Invalidate();LastCorrectionPolicy="authority_reset_barrier_required";return true;}
        if(message is PathAccepted accepted)
        {
            bool same=_predicted is not null&&_predicted.Length==accepted.Points.Length&&
                _predicted.Zip(accepted.Points).All(p=>PathMovementCodec.Distance(p.First,p.Second)<.0001);
            if(!Walkable(accepted)){Invalidate();LastCorrectionPolicy="navigation_reset_required";return true;}
            _approved=accepted;Motion.SetSpeed(accepted.Cursor.Speed);
            if(same)CorrectPath(accepted.Cursor,accepted);
            else RestartAtAuthority(accepted.Cursor,accepted);
        }
        else if(message is PathCorrection correction&&_approved is not null)
        {Motion.SetSpeed(correction.Cursor.Speed);if(correction.Cursor.Moving&&Motion.HasPath)CorrectPath(correction.Cursor,_approved);
            else if(correction.Cursor.Moving)RestartAtAuthority(correction.Cursor,_approved);else StopAtAuthority(correction.Cursor);}
        else if(message is PathStopped stopped){StopAtAuthority(stopped.Cursor);_approved=null;}
        else if(message is PathRejected rejected&&rejected.InputSequence==_fence.LastInputSequence)
        {if(rejected.Cursor.Moving&&_approved is not null)RestartAtAuthority(rejected.Cursor,_approved);else StopAtAuthority(rejected.Cursor);}
        return true;
    }
    private void CorrectPath(PathAuthorityCursor cursor,PathAccepted route)
    {
        if(!cursor.Moving){StopAtAuthority(cursor);return;}
        var correction=SourcePathCorrection.Evaluate(Motion.Position,Vector(cursor.Position),route.Points.Select(Vector).ToArray(),cursor.PathIndex,Motion.Speed);
        // NEW safety gate around the exact source index choice: never correct
        // across a nonwalkable chord. The source did not contain this mesh gate.
        var next=route.Points[correction.PathIndex];
        if(!_mesh.ContainsSegment(new(Motion.Position.X,0,Motion.Position.Z),new((float)next.X,0,(float)next.Z)))
        {RestartAtAuthority(cursor,route);return;}
        Motion.ApplyPathCorrection(correction);LastCorrectionPolicy="source_vector_"+correction.Branch;
    }
    private bool Walkable(PathAccepted route)
    {
        PathPoint previous=route.Origin;
        foreach(var point in route.Points)
        {
            if(!_mesh.ContainsSegment(new((float)previous.X,0,(float)previous.Z),new((float)point.X,0,(float)point.Z)))return false;
            previous=point;
        }
        return true;
    }
    private void RestartAtAuthority(PathAuthorityCursor cursor,PathAccepted route)
    {
        // NEW safety fallback for route disagreement: authoritative reset, never
        // a straight interpolated chord through unknown geometry/around a corner.
        PathMovementCodec.ValidateCursorOnPath(cursor,new[]{route.Origin}.Concat(route.Points).ToArray());
        Motion.Reset(Vector(cursor.Position));Motion.SetSpeed(cursor.Speed);
        if(cursor.Moving)Motion.Start(route.Points.Select(Vector).ToArray(),cursor.PathIndex);
        LastCorrectionPolicy="new_authoritative_reset";
    }
    private void StopAtAuthority(PathAuthorityCursor cursor)
    {
        Motion.SetSpeed(cursor.Speed);var target=Vector(cursor.Position);
        var origin=new Vec3(Motion.Position.X,0,Motion.Position.Z);var end=new Vec3(target.X,0,target.Z);
        // NEW bound around the original <=.3s stop correction; large or obstructed
        // corrections reset instead of traversing unvalidated space.
        if(Vector3.Distance(Motion.Position,target)<=cursor.Speed*.3&&_mesh.ContainsSegment(origin,end))
        {Motion.StopFromServer(target);LastCorrectionPolicy="source_stop_safe_segment";}
        else{Motion.Reset(target);LastCorrectionPolicy="new_authoritative_reset";}
    }
    public void Invalidate(){Motion.CancelAtCurrentPosition();_predicted=null;_approved=null;_fence.FallBackToLegacy();}
    private static Vector3 Vector(PathPoint p)=>new((float)p.X,0,(float)p.Z);
    private static double Length(Vec3 a,Vec3 b)=>Math.Sqrt(Math.Pow(a.X-b.X,2)+Math.Pow(a.Z-b.Z,2));
    // Same current NEW Q16 projection as AdventureNavigation; parity is tested.
    private static Vec3 Quantize(double x,double z)
    {
        if(!double.IsFinite(x)||!double.IsFinite(z)||Math.Abs(x)>100000||Math.Abs(z)>100000)throw new ArgumentOutOfRangeException(nameof(x));
        double gx=Math.Round((1607+(x-125.55599975585938)/.32)*65536,MidpointRounding.AwayFromZero)/65536;
        double gy=Math.Round((2970+(z-52.40060043334961)/-.16)*65536,MidpointRounding.AwayFromZero)/65536;
        return new((float)(125.55599975585938+.32*(gx-1607)),0,(float)(52.40060043334961-.16*(gy-2970)));
    }
}

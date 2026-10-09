using System.Numerics;
namespace Jianxia2.MovementPrototype;

/// <summary>
/// Port of jian2Code@28a9d045 SmoothMoveComponent.SyncMove4Net's vector overload.
/// The incoming server path index replaces the local index before the branch,
/// as PathMoveComponent.SyncMove4Net does. netDir is unused by that source method.
/// Unity float thresholds/normalization are retained; this is not total-polyline
/// remaining distance. Geometry and transport ownership are the caller's concern.
/// </summary>
public readonly record struct SourcePathCorrection(int PathIndex,double Seconds,double Scale,string Branch)
{
    public static SourcePathCorrection Evaluate(Vector3 self,Vector3 server,IReadOnlyList<Vector3> points,int index,double speed)
    {
        if(index<0||index>=points.Count||!double.IsFinite(speed)||speed<=.01||speed>100)
            throw new ArgumentOutOfRangeException(nameof(index));
        Check(self);Check(server);foreach(var point in points)Check(point);
        Vector3 corner=points[index],serverDelta=corner-server;
        float serverDistance=serverDelta.Length();
        if(index+1>=points.Count)
            return Scalar(index,(corner-self).Length(),serverDistance,true,speed,"last_segment");
        if(serverDistance>.1f)
        {
            Vector3 selfDelta=corner-self;float selfDistance=selfDelta.Length();
            float dot=selfDistance<.1f?1f:Vector3.Dot(serverDelta/serverDistance,selfDelta/selfDistance);
            if(dot>.9f)return Scalar(index,selfDistance,serverDistance,false,speed,"same_side");
        }
        Vector3 next=points[index+1],nextDelta=next-corner;
        float nextDistance=nextDelta.Length();
        float nextDot=nextDistance<.1f?-1f:Vector3.Dot(nextDelta/nextDistance,UnityNormalized(self-corner));
        if(nextDot>-.1f)
            return Scalar(index+1,(next-self).Length(),nextDistance+serverDistance,false,speed,"advance_corner");
        return Scalar(index,(corner-self).Length(),serverDistance,false,speed,"retain_corner");
    }
    private static SourcePathCorrection Scalar(int index,float selfDistance,float serverDistance,bool last,double speed,string branch)
    {
        float seconds=Math.Max(.3f,Math.Min(1f,last?serverDistance/(float)speed:float.MaxValue));
        float scale=Math.Max(.5f,Math.Min(1.5f,1f+(selfDistance-serverDistance)/(seconds*(float)speed)));
        return new(index,seconds,scale,branch);
    }
    // Unity Vector3.normalized returns zero below its 1e-5 magnitude epsilon.
    private static Vector3 UnityNormalized(Vector3 value)
    {float magnitude=value.Length();return magnitude>1e-5f?value/magnitude:Vector3.Zero;}
    private static void Check(Vector3 value)
    {if(!float.IsFinite(value.X)||!float.IsFinite(value.Y)||!float.IsFinite(value.Z))throw new ArgumentOutOfRangeException(nameof(value));}
}

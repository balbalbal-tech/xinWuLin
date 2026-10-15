namespace Jianxia2.MobileWorldProtocol;

// Original NetworkTransform order; inner EnterState differs from the handler's final flag.
public sealed record RemoteNetworkTransform(Vector3f PositionSource, Vector3f Position, Vector3f Rotation,
    float Speed, float SpeedY, int State, int SubState, bool EnterState, bool IsSwimming,
    IReadOnlyList<Vector3f> Path);
public sealed record RemotePredictionSync(ObjGuid Guid, uint IgnoredU32, RemoteNetworkTransform Transform, bool EnterState);
public sealed record RemotePredictionStop(ObjGuid Guid, uint IgnoredU32, Vector3f PositionSource,
    Vector3f Position, float AngleY, bool EnterState);

public static partial class MobileWorldCodec
{
    private static void ValidateRemoteTransform(RemoteNetworkTransform v)
    {
        if(v is null || v.Path is null)throw new ProtocolException("Missing remote transform.");
        MovementVector(v.PositionSource);MovementVector(v.Position);MovementVector(v.Rotation);
        if(!float.IsFinite(v.Speed)||!float.IsFinite(v.SpeedY)||v.Path.Count>MaximumMovementPoints)
            throw new ProtocolException("Invalid bounded remote transform.");
        foreach(var point in v.Path)MovementVector(point);
    }
    public static Packet EncodeRemotePredictionSync(RemotePredictionSync v,ProtocolLimits? limits=null)=>Encode(52,w=>
    {
        ValidateRemoteTransform(v.Transform);var n=v.Transform;
        w.Guid(v.Guid);w.U32(v.IgnoredU32);w.Vec3(n.PositionSource);w.Vec3(n.Position);w.Vec3(n.Rotation);
        w.F32(n.Speed);w.F32(n.SpeedY);w.I32(n.State);w.I32(n.SubState);w.Bool(n.EnterState);w.Bool(n.IsSwimming);
        w.CheckCount(n.Path.Count,MaximumMovementPoints);w.I32(n.Path.Count);foreach(var point in n.Path)w.Vec3(point);w.Bool(v.EnterState);
    },limits);
    public static RemotePredictionSync DecodeRemotePredictionSync(Packet p,ProtocolLimits? limits=null)=>Decode(p,52,r=>
    {
        var guid=r.Guid();uint ignored=r.U32();var source=r.Vec3();var position=r.Vec3();var rotation=r.Vec3();
        float speed=r.F32(),speedY=r.F32();int state=r.I32(),subState=r.I32();bool enter=r.Bool(),swimming=r.Bool();
        int count=r.I32();if(count<0||count>MaximumMovementPoints)throw new ProtocolException("Invalid remote path count.");
        r.Count((uint)count,12);var points=new List<Vector3f>(count);for(int i=0;i<count;i++)points.Add(r.Vec3());
        var transform=new RemoteNetworkTransform(source,position,rotation,speed,speedY,state,subState,enter,swimming,points.AsReadOnly());
        ValidateRemoteTransform(transform);return new RemotePredictionSync(guid,ignored,transform,r.Bool());
    },limits);
    private static void ValidateRemoteStop(RemotePredictionStop v)
    {MovementVector(v.PositionSource);MovementVector(v.Position);if(!float.IsFinite(v.AngleY))throw new ProtocolException("Invalid remote angle.");}
    public static Packet EncodeRemotePredictionStop(RemotePredictionStop v,ProtocolLimits? limits=null)=>Encode(53,w=>
    {ValidateRemoteStop(v);w.Guid(v.Guid);w.U32(v.IgnoredU32);w.Vec3(v.PositionSource);w.Vec3(v.Position);w.F32(v.AngleY);w.Bool(v.EnterState);},limits);
    public static RemotePredictionStop DecodeRemotePredictionStop(Packet p,ProtocolLimits? limits=null)=>Decode(p,53,r=>
    {var v=new RemotePredictionStop(r.Guid(),r.U32(),r.Vec3(),r.Vec3(),r.F32(),r.Bool());ValidateRemoteStop(v);return v;},limits);
}

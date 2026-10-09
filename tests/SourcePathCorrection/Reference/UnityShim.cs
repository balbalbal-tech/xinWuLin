// Minimal test-only primitive shim for the unchanged pinned SmoothMoveComponent.
// Never included in the client build. It exposes only primitives used by source.
namespace UnityEngine
{
    public struct Vector3(float x,float y,float z)
    {
        public float x=x,y=y,z=z;
        public readonly float magnitude=>MathF.Sqrt(x*x+y*y+z*z);
        public readonly Vector3 normalized=>magnitude>1e-5f?this/magnitude:new();
        public static Vector3 operator +(Vector3 a,Vector3 b)=>new(a.x+b.x,a.y+b.y,a.z+b.z);
        public static Vector3 operator -(Vector3 a,Vector3 b)=>new(a.x-b.x,a.y-b.y,a.z-b.z);
        public static Vector3 operator *(Vector3 a,float b)=>new(a.x*b,a.y*b,a.z*b);
        public static Vector3 operator /(Vector3 a,float b)=>new(a.x/b,a.y/b,a.z/b);
        public static float Dot(Vector3 a,Vector3 b)=>a.x*b.x+a.y*b.y+a.z*b.z;
    }
}
public sealed class Unit(UnityEngine.Vector3 position,float speed)
{
    private UnityEngine.Vector3 _position=position;
    public UnityEngine.Vector3 GetNetPosition()=>_position;
    public float GetMoveSpeed()=>speed;
    public void SetNetDirection(UnityEngine.Vector3 value){ }
    public void ApplyNetDeltaPosition(UnityEngine.Vector3 value)=>_position+=value;
    public void SetNetPosition(UnityEngine.Vector3 value)=>_position=value;
}

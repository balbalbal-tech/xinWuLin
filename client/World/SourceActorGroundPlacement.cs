using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.World;

// Presentation only. The caller supplies its existing authenticated owner check;
// this class never invents an epoch or changes network/navigation coordinates.
internal sealed class SourceActorGroundPlacement : IDisposable
{
    readonly Node3D map, parent;
    readonly SourceGroundSampler ground;
    readonly Func<bool> ownerCurrent;
    bool retired, mapSubscribed, parentSubscribed;
    internal SourceActorGroundPlacement(Node3D map, Node3D parent, SourceGroundSampler ground, Func<bool> ownerCurrent)
    {
        ArgumentNullException.ThrowIfNull(map); ArgumentNullException.ThrowIfNull(parent);
        ArgumentNullException.ThrowIfNull(ground); ArgumentNullException.ThrowIfNull(ownerCurrent);
        this.map=map; this.parent=parent; this.ground=ground; this.ownerCurrent=ownerCurrent;
        if(!Current())throw new InvalidOperationException("actor_ground_owner_unavailable");
        map.TreeExiting+=Dispose; mapSubscribed=true;
        if(!ReferenceEquals(map,parent)){parent.TreeExiting+=Dispose;parentSubscribed=true;}
    }
    bool Current()
    {
        if(retired)return false;
        if(!GodotObject.IsInstanceValid(map)||!GodotObject.IsInstanceValid(parent)||
           !map.IsInsideTree()||!parent.IsInsideTree()||map.IsQueuedForDeletion()||parent.IsQueuedForDeletion()||
           map.GetViewport()!=parent.GetViewport()) { Dispose(); return false; }
        try { if(!ownerCurrent()){Dispose();return false;} }
        catch { Dispose();throw; }
        return true;
    }
    // Return coordinates for ActorView.UpdateState, which writes parent-local Position.
    // A ground miss is explicit: callers must not label a raw XYZ fallback grounded.
    internal bool TryResolve(Vec3 source, out Vector3 parentLocal)
    {
        parentLocal=default;
        if(!Current()||!ground.TrySampleActorGround(source,out float y))return false;
        var from=map.GlobalTransform; var to=parent.GlobalTransform;
        if(!from.IsFinite()||!to.IsFinite()||Mathf.Abs(from.Basis.Determinant())<1e-8f||Mathf.Abs(to.Basis.Determinant())<1e-8f)return false;
        var point=to.AffineInverse()*(from*new Vector3(source.X,y+.29f,-source.Z));
        if(!point.IsFinite()||!Current())return false;
        parentLocal=point;return true;
    }
    public void Dispose()
    {
        if(retired)return;retired=true;
        if(mapSubscribed&&GodotObject.IsInstanceValid(map))map.TreeExiting-=Dispose;
        mapSubscribed=false;
        if(parentSubscribed&&GodotObject.IsInstanceValid(parent))parent.TreeExiting-=Dispose;
        parentSubscribed=false;
    }
}

using Godot;
using Jianxia2.Client.World;
namespace Jianxia2.Client.Business.ConfiguredWorld;
public partial class NewConfiguredWorldPresentation
{
    internal ActorView? ResolveStaticFieldTarget(long epoch,uint entityId)
    {
        if(!Current||epoch!=Epoch||all31Registry is null||!all31Registry.Candidates.TryGetValue(entityId,out var source)||!_actors.TryGetValue(entityId,out var v)||
            !GodotObject.IsInstanceValid(v.Actor)||v.Actor.IsQueuedForDeletion()||
            !NewConfiguredStaticTargetPolicy.Allows(v.Row,v.Mesh,source,all31Registry.MapId,v.Actor.ModelPath)||
            !v.Actor.HasConfiguredStaticSourceBody(v.Row))return null;
        return v.Actor;
    }
    // Ordinary receipt hero strikes may face an exact static anchor. This does not
    // admit it to ResolveAll31MotionTarget or invent a target hurt/death clip.
    internal ActorView? ResolveAll31ReceiptTarget(long epoch,uint entityId) =>
        ResolveAll31MotionTarget(epoch,entityId)??ResolveStaticFieldTarget(epoch,entityId);
}

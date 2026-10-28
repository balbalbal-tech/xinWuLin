using Godot;
using Jianxia2.Client.World;
namespace Jianxia2.Client.Business.ConfiguredWorld;
public partial class NewConfiguredWorldPresentation
{
 internal ActorView? ResolveAll31MotionTarget(long epoch,uint entityId)
 {
  if(!Current||epoch!=Epoch||all31Registry is null||!all31Registry.Candidates.TryGetValue(entityId,out var source)||!_actors.TryGetValue(entityId,out var v)||
     !GodotObject.IsInstanceValid(v.Actor)||v.Actor.IsQueuedForDeletion()||
     (v.Actor.ModelPath is NewConfiguredPresentationPolicy.Retained1184ModelPath or NewConfiguredPresentationPolicy.Retained1185ModelPath&&!v.Actor.HasConfiguredRetainedBody())||
     !NewAll31MotionTargetPolicy.Allows(v.Row,v.Mesh,source,all31Registry.MapId,v.Actor.ModelPath))return null;
  return v.Actor;
 }
}

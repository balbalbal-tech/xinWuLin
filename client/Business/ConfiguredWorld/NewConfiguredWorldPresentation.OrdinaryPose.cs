using Godot;
using Jianxia2.Client.World;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business.ConfiguredWorld;
public partial class NewConfiguredWorldPresentation
{
 public ActorView? ApplyOrdinaryPose(NewOrdinaryMonsterPoseOwner owner,long revision,
  NewOrdinaryMonsterPoseRow pose,Vector3 rendered)
 {
  if(!Current||owner.MapEpoch!=Epoch||all31Registry is null||!all31Registry.Candidates.ContainsKey(pose.EntityId)||
   !_actors.TryGetValue(pose.EntityId,out var v)||!GodotObject.IsInstanceValid(v.Actor))return null;
  return v.Actor.ApplyOrdinaryMonsterPose(owner,revision,pose,v.Row,rendered)?v.Actor:null;
 }
}

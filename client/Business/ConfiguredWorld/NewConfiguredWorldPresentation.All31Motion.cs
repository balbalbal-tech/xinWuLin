using Godot;
using Jianxia2.Client.World;
namespace Jianxia2.Client.Business.ConfiguredWorld;
public partial class NewConfiguredWorldPresentation
{
 internal ActorView? ResolveAll31MotionTarget(long epoch,uint entityId)
 {
  if(!Current||epoch!=Epoch||all31Registry is null||!all31Registry.Candidates.ContainsKey(entityId)||!_actors.TryGetValue(entityId,out var v)||!v.Row.CombatEnabled||v.Row.Role!="Monster"||v.Row.ClientMapId!=all31Registry.MapId||v.Actor.ModelPath!=NewWorldSourceMotionAssets.WulaiModel||!v.Mesh.IsFallback||!GodotObject.IsInstanceValid(v.Actor)||v.Actor.IsQueuedForDeletion())return null;
  return v.Actor;
 }
}

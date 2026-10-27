using Godot;
using Jianxia2.Client.World;
namespace Jianxia2.Client.Business.ConfiguredWorld;
public partial class NewConfiguredWorldPresentation
{
 internal ActorView? ResolveNewWorldMotionTarget(long epoch,uint entityId)
 {
  if(!Current||epoch!=Epoch||!_actors.TryGetValue(entityId,out var value)||!value.Row.CombatEnabled||value.Row.Role!="Monster"||value.Row.PrototypeId!=1087||value.Row.ClientMapId!=1||value.Actor.ModelPath!=NewWorldSourceMotionAssets.WulaiModel||!value.Mesh.IsFallback||!GodotObject.IsInstanceValid(value.Actor)||value.Actor.IsQueuedForDeletion())return null;
  // A server-dead target may render its verified original death clip but cannot be picked/attacked.
  return value.Actor;
 }
}

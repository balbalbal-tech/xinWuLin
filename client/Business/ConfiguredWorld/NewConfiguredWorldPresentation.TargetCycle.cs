using Godot;
namespace Jianxia2.Client.Business.ConfiguredWorld;
// Selection visibility only. Authenticated source/life admission remains with the Main caller.
public partial class NewConfiguredWorldPresentation
{
 internal bool IsAll31CyclePickable(Camera3D camera,uint entity,long admittedGeneration)
 {
  if(!Current||all31Registry is null||!all31Registry.Candidates.ContainsKey(entity)||
     !_actors.TryGetValue(entity,out var view)||view.Row.Generation!=admittedGeneration||!view.Row.Alive||
     !GodotObject.IsInstanceValid(view.Actor)||view.Actor.IsQueuedForDeletion()||view.Actor.Dead||
     !GodotObject.IsInstanceValid(camera)||!camera.IsInsideTree())return false;
  foreach(var point in view.Actor.MobileTargetCycleMeshPoints())
  {
   if(!camera.IsPositionInFrustum(point))continue;
   var screen=camera.UnprojectPosition(point);
   if(!screen.IsFinite()||!GetViewport().GetVisibleRect().HasPoint(screen))continue;
   if(TryPickAll31Monster(camera,screen,out uint picked)&&picked==entity)return true;
  }
  return false;
 }
}

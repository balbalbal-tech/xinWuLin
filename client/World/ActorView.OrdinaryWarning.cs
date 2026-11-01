using Godot;
using Jianxia2.Client.Business.ConfiguredWorld;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.World;
public partial class ActorView
{
 // Read-only: published wire health alone is not evidence that this actual actor
 // is the same living source body. No pose, animation, HP or local combat mutation.
 internal bool MatchesOrdinaryWarningBody(NewConfiguredEntityPresentation source,
     NewConfiguredMeshChoice choice, NewConfiguredAll31HealthRow published)
 {
  return source.EntityId == EntityId && published.EntityId == EntityId && source.Generation == published.Generation &&
   source.Alive && source.Role == "Monster" && source.CombatEnabled && source.ModelBindingVerified &&
   source.PrototypeId == NewConfiguredPresentationPolicy.WulaiPrototypeId && source.ModelId == NewConfiguredPresentationPolicy.WulaiModelId && source.ResourceName == NewConfiguredPresentationPolicy.WulaiResource &&
   !choice.IsFallback && choice.ModelPath == ModelPath && choice.ResourceName == source.ResourceName &&
   NativePresentation && !Dead && IsVisibleInTree() && IsInsideTree() && !IsQueuedForDeletion() &&
   _model is not null && GodotObject.IsInstanceValid(_model) && !_model.IsQueuedForDeletion() && _model.IsVisibleInTree() &&
   _sourceMeshes.Values.Any(mesh => GodotObject.IsInstanceValid(mesh) && !mesh.IsQueuedForDeletion() &&
    mesh.IsVisibleInTree() && _model.IsAncestorOf(mesh) && mesh.Transparency < .99f &&
    mesh.Mesh is not null && mesh.Mesh.GetSurfaceCount() > 0 && mesh.GetAabb().Size.LengthSquared() > 0) &&
   _anim is not null && _newConfiguredCombatLife == published.Generation && AllowsConfiguredWulaiFallback() &&
   _overheadHealth is not null && GodotObject.IsInstanceValid(_overheadHealth) && !_overheadHealth.IsQueuedForDeletion() &&
   _overheadHealth.IsInsideTree() && IsAncestorOf(_overheadHealth) && _overheadHealth.State is {HasValue:true} hp && hp.EntityId == EntityId && hp.Generation == published.Generation &&
   hp.Revision == published.TargetRevision && hp.Hp == published.Hp && hp.MaxHp == published.MaxHp && hp.Hp > 0 &&
   GodotObject.IsInstanceValid(_facing) && IsAncestorOf(_facing);
 }
}

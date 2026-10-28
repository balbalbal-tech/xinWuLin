using Godot;
using Jianxia2.Client.World;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business.ConfiguredWorld;
public partial class NewConfiguredWorldPresentation
{
 private NewAll31ClientMapRegistry? all31Registry;
 public void AdmitAll31Combat(NewAll31ClientMapRegistry registry)
 {
  if(!Current)throw new InvalidDataException("all31_view_not_current");
  foreach(var source in registry.Candidates.Values.Concat(registry.ReadOnly.Values))
   if(!_actors.TryGetValue(source.EntityId,out var v)||v.Row.Role!="Monster"||v.Row.ClientMapId!=registry.MapId||v.Row.SourceId!=source.SpawnId||v.Row.PrototypeId!=source.PrototypeId||v.Row.ModelId!=source.ModelId||(v.Actor.ModelPath!=NewConfiguredPresentationPolicy.WulaiModelPath&&
       !(NewConfiguredPresentationPolicy.IsConfiguredRetained1184(v.Row)&&!v.Mesh.IsFallback&&
         v.Actor.HasConfiguredRetained1184Body())&&
       !(NewConfiguredPresentationPolicy.IsConfiguredStaticWoodstake(v.Row)&&!v.Mesh.IsFallback&&
         v.Mesh.ModelPath==NewConfiguredPresentationPolicy.StaticWoodstakeModelPath&&v.Actor.ModelPath==v.Mesh.ModelPath)))throw new InvalidDataException("all31_view_source_model");
  all31Registry=registry;
  foreach(var id in registry.Candidates.Keys){var v=_actors[id];_actors[id]=(v.Row with{CombatEnabled=true},v.Actor,v.Mesh);}
  foreach(var id in registry.ReadOnly.Keys){var v=_actors[id];v.Actor.SetMeta("all31_readonly_reason",registry.ReadOnlyReason(id));}
 }
 public void ApplyAll31CombatSnapshot(long epoch,IReadOnlyCollection<NewConfiguredAll31HealthRow> rows)
 {
  if(!Current||epoch!=Epoch||all31Registry is null||rows.Count!=all31Registry.Candidates.Count||rows.Select(r=>r.EntityId).Distinct().Count()!=rows.Count)throw new InvalidDataException("all31_view_snapshot_scope");
  foreach(var r in rows)if(!all31Registry.Candidates.ContainsKey(r.EntityId)||!_actors.TryGetValue(r.EntityId,out var v)||!v.Row.CombatEnabled||r.Generation<v.Row.Generation||!GodotObject.IsInstanceValid(v.Actor))throw new InvalidDataException("all31_view_life_source");
  foreach(var r in rows){var v=_actors[r.EntityId];if(!v.Actor.ApplyNewConfiguredCombatHealth(r.Generation,r.TargetRevision,r.Hp,r.MaxHp))throw new InvalidDataException("all31_view_health_refused");_actors[r.EntityId]=(v.Row with{Generation=r.Generation,Alive=r.Hp>0},v.Actor,v.Mesh);}
 }
 public bool TryPickAll31Monster(Camera3D camera,Vector2 screen,out uint entityId)
 {
  entityId=0;if(!Current||all31Registry is null||!IsVisibleInTree()||!screen.IsFinite()||!GodotObject.IsInstanceValid(camera)||!camera.IsInsideTree()||!GetViewport().GetVisibleRect().HasPoint(screen))return false;
  float nearest=float.PositiveInfinity,labelNearest=float.PositiveInfinity;uint labelId=0;
  foreach(var (id,v) in _actors)
  {
   if(!all31Registry.Candidates.ContainsKey(id)&&!all31Registry.ReadOnly.ContainsKey(id)||!v.Row.Alive||v.Actor.Dead||!v.Actor.IsVisibleInTree()||camera.IsPositionBehind(v.Actor.GlobalPosition))continue;
   if(v.Actor.TrySourceMeshHit(camera.ProjectRayOrigin(screen),camera.ProjectRayNormal(screen),float.MaxValue,out float hit)&&hit<nearest){nearest=hit;entityId=id;}
   foreach(var label in v.Actor.GetChildren().OfType<Label3D>().Where(n=>n.Name=="SourceIdentityName"&&n.IsVisibleInTree())){var anchor=camera.UnprojectPosition(label.GlobalPosition);if(new Rect2(anchor-new Vector2(85,18),new Vector2(170,36)).HasPoint(screen)&&screen.DistanceSquaredTo(anchor)<labelNearest){labelNearest=screen.DistanceSquaredTo(anchor);labelId=id;}}
  }
  if(entityId==0)entityId=labelId;return entityId!=0;
 }
}

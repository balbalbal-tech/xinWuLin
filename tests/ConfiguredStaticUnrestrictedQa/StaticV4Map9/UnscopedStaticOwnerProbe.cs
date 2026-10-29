using Godot;
using System.Reflection;
using Jianxia2.Client.World;
using Jianxia2.Client.Business.ConfiguredWorld;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
namespace StaticCompositionQa;
internal static class UnscopedStaticOwnerProbe
{
 const BindingFlags I=BindingFlags.Instance|BindingFlags.NonPublic;
 static IEnumerable<Node> Walk(Node n)=>new[]{n}.Concat(n.GetChildren().SelectMany(Walk));
 public static List<string> Run(StaticMountedFixture fixture,uint[] expectedSources)
 {
  var checks=new List<string>();void Check(bool value,string label){if(!value)throw new InvalidDataException(label);checks.Add(label);}
  var rows=fixture.Rows.Where(x=>x.ModelId==4052).OrderBy(x=>x.SourceId).ToArray();
  Check(rows.Select(x=>x.SourceId).SequenceEqual(expectedSources.OrderBy(x=>x)),"exact_original_static_sources_for_fixture_map");
  var health=fixture.Registry.Candidates.Keys.Select(id=>new NewConfiguredAll31HealthRow(id,1,$"11111111111111111111111111111111:{id}:1",1,100,100)).ToArray();
  fixture.View.ApplyAll31CombatSnapshot(1,health); // isolated client fixture input, not server/TCP
  foreach(var source in rows)
  {
   var row=fixture.Source(source.EntityId);string p=$"map{row.ClientMapId}:source{row.SourceId}";
   var binding=typeof(NewConfiguredPresentationPolicy).GetMethod("ConfiguredCatalogBinding",BindingFlags.Static|BindingFlags.NonPublic)!.Invoke(null,new object[]{row})!;
   string bindingPath=(string)binding.GetType().GetProperty("ModelPath",BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic)!.GetValue(binding)!;
   var actor=fixture.ResolveStatic(row.EntityId);Check(actor is not null,p+":actual_current_registry_resolver");
   Check(actor!.NativePresentation&&row.ModelId==4052&&row.ResourceName=="monster_10013"&&bindingPath=="res://assets/characters/monster_10013.gltf"&&actor.ModelPath==bindingPath&&actor.ModelPath==(string)typeof(NewConfiguredPresentationPolicy).GetField("StaticWoodstakeModelPath",BindingFlags.Static|BindingFlags.NonPublic)!.GetRawConstantValue()!&&actor.SourceMeshCount>0,p+":actual_original_static_body");
   Check(actor.Position==fixture.Map.RenderActorPosition(new Vec3((float)row.X,(float)row.Y,(float)row.Z)),p+":original_position_projection");
   Check(Walk(actor).OfType<MeshInstance3D>().All(m=>m.Skin is null),p+":zero_skin");
   Check(Walk(actor).OfType<AnimationPlayer>().All(a=>a.GetAnimationList().Length==0),p+":zero_invented_clips");
   Check((bool)typeof(ActorView).GetMethod("HasConfiguredStaticSourceBody",I)!.Invoke(actor,new object[]{row})!,p+":actual_source_owner");
   float scale=(float)binding.GetType().GetProperty("SourceScale",BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic)!.GetValue(binding)!;
   var facing=(Node3D)typeof(ActorView).GetField("_facing",I)!.GetValue(actor)!;
   Check(actor.SourceModelScale==scale&&facing.Scale==Vector3.One*scale,p+":source_scale_exact");
   actor.SetSourceScale(scale*1.125f);Check(fixture.ResolveStatic(row.EntityId) is null,p+":changed_source_scale_rejected");
   actor.SetSourceScale(scale);Check(fixture.ResolveStatic(row.EntityId)==actor,p+":source_scale_restored");
   var saved=facing.Scale;facing.Scale=saved*1.125f;Check(fixture.ResolveStatic(row.EntityId) is null,p+":changed_facing_scale_rejected");
   facing.Scale=saved;Check(fixture.ResolveStatic(row.EntityId)==actor,p+":facing_scale_restored");
   Check(fixture.ResolveStatic(row.EntityId,2) is null,p+":wrong_epoch_rejected");
  }
  return checks;
 }
}

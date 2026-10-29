using Godot;
using System.Reflection;
using Jianxia2.Client.World;
using Jianxia2.Shared;
using Jianxia2.Client.Business.ConfiguredWorld;
using Jianxia2.Shared.ConfiguredWorld;
namespace StaticCompositionQa;
internal static class StaticPoseProbe
{
 const BindingFlags I=BindingFlags.Instance|BindingFlags.NonPublic;
 static IEnumerable<Node> Walk(Node n)=>new[]{n}.Concat(n.GetChildren().SelectMany(Walk));
 public static List<string> Run(StaticMountedFixture fixture)
 {
  var checks=new List<string>();void Check(bool value,string label){if(!value)throw new InvalidDataException(label);checks.Add(label);}
  const string instance="11111111111111111111111111111111";
  var rows=fixture.Registry.Candidates.Keys.Select(id=>new NewConfiguredAll31HealthRow(id,1,$"{instance}:{id}:1",1,100,100)).ToArray();
  // Explicit simulated client HP fixture through real admission; never described as server damage.
  fixture.View.ApplyAll31CombatSnapshot(1,rows);
  Check(fixture.ResolveStatic(100013669,2) is null,"resolver_wrong_epoch_rejected");
  Check(fixture.ResolveStatic(100013595) is null,"resolver_dynamic_source_rejected");
  foreach(var s in fixture.Rows.Where(x=>x.PrototypeId==1182))
  {
   string p="static:"+s.SourceId;var actor=fixture.ResolveStatic(s.EntityId);Check(actor is not null,p+":actual_mount_resolver");
   var row=fixture.Source(s.EntityId);var scope=new NewFieldV3Scope(1,3,1000003,1,instance,new string('a',64));
   var expected=new NewFieldV3Actor(s.EntityId,s.PrototypeId,s.ModelId,s.X,s.Z,true,"Static","NEW-Wulai-placeholder",null);
   var pose=new NewFieldV3Pose(s.EntityId,s.PrototypeId,s.ModelId,1,1,1,s.X,s.Z,false,"Static","NEW-Wulai-placeholder");
   var rendered=fixture.Map.RenderActorPosition(new Vec3((float)s.X,(float)s.Y,(float)s.Z));
   bool Apply(NewFieldV3Pose q)=> (bool)typeof(ActorView).GetMethod("ApplyNewFieldAiV3Pose",I)!.Invoke(actor,new object[]{scope,expected,row,q,rendered})!;
   Check(Apply(pose),p+":actual_static_pose");Check(actor!.Position==rendered,p+":source_projection_exact");
   foreach(var (name,q) in new[]{("moving",pose with{Moving=true}),("x",pose with{X=pose.X+.1}),("z",pose with{Z=pose.Z+.1}),("pose_revision",pose with{PoseRevision=2}),("life",pose with{Generation=2}),("health_revision",pose with{TargetRevision=2}),("model",pose with{SourceModelId=4058}),("kind",pose with{PresentationKind="SourceBoundOriginal"})})Check(!Apply(q),p+":reject_"+name);
   var withAttack=expected with{Attack=new NewFieldV3AttackReference(1,1,"act","fixture_attack")};
   Check(!(bool)typeof(ActorView).GetMethod("ApplyNewFieldAiV3Pose",I)!.Invoke(actor,new object[]{scope,withAttack,row,pose,rendered})!,p+":static_attack_reference_rejected");
   var cue=new NewFieldV3Cue(1,s.EntityId,1,1,1,1,1,"act","NEW-Wulai-placeholder",0,0,0);
   Check(!(bool)typeof(ActorView).GetMethod("PlayNewFieldAiV3Attack",I)!.Invoke(actor,new object[]{scope,cue,rendered})!,p+":static_attack_cue_rejected");
   var binding=typeof(NewConfiguredPresentationPolicy).GetMethod("ConfiguredCatalogBinding",BindingFlags.Static|BindingFlags.NonPublic)!.Invoke(null,new object[]{row})!;
   float sourceScale=(float)binding.GetType().GetProperty("SourceScale",BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic)!.GetValue(binding)!;
   var facing=(Node3D)typeof(ActorView).GetField("_facing",I)!.GetValue(actor)!;
   Check(actor.SourceModelScale==sourceScale&&facing.Scale==Vector3.One*sourceScale,p+":actual_source_scale");
   actor.SetSourceScale(sourceScale*1.125f);Check(fixture.ResolveStatic(s.EntityId) is null&&!Apply(pose),p+":source_scale_mutation_rejected");
   actor.SetSourceScale(sourceScale);Check(fixture.ResolveStatic(s.EntityId)==actor&&Apply(pose),p+":source_scale_restored");
   var sourceFacingScale=facing.Scale;facing.Scale=sourceFacingScale*1.125f;Check(fixture.ResolveStatic(s.EntityId) is null&&!Apply(pose),p+":facing_scale_mutation_rejected");
   facing.Scale=sourceFacingScale;Check(fixture.ResolveStatic(s.EntityId)==actor&&Apply(pose),p+":facing_scale_restored");
   actor.Visible=false;Check(!Apply(pose),p+":hidden_field_rejected");actor.Visible=true;
   var body=(Node3D)typeof(ActorView).GetField("_model",I)!.GetValue(actor)!;
   Check(!Walk(body).OfType<AnimationPlayer>().Any(a=>a.GetAnimationList().Length>0),p+":no_fabricated_clips");
   var mesh=Walk(body).OfType<MeshInstance3D>().First();var middle=(Node3D)mesh.GetParent();Check(middle!=body,p+":actual_intermediate_node");
   var transform=middle.Transform;middle.Position+=Vector3.Right;
   Check(fixture.ResolveStatic(s.EntityId) is null,p+":middle_transform_invalidates_resolver");middle.Transform=transform;
   Check(fixture.ResolveStatic(s.EntityId)==actor,p+":exact_structure_restored");
   var parent=middle.GetParent();parent.RemoveChild(middle);actor.AddChild(middle);
   Check(fixture.ResolveStatic(s.EntityId) is null,p+":middle_parent_invalidates_resolver");actor.RemoveChild(middle);parent.AddChild(middle);
   Check(fixture.ResolveStatic(s.EntityId)==actor,p+":parent_restored");
  }
  fixture.CurrentEpoch=2;Check(fixture.ResolveStatic(100013669,1) is null,"retired_mount_rejected");fixture.CurrentEpoch=1;
  return checks;
 }
}

using Godot;
using System.Reflection;
using Jianxia2.Client.World;
using Jianxia2.Client.Business;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
namespace StaticCompositionQa;
internal static class StaticV4PoseProbe
{
 const BindingFlags I=BindingFlags.Instance|BindingFlags.NonPublic;
 public static List<string> Run(StaticMountedFixture fixture)
 {
  var checks=new List<string>();void Check(bool value,string label){if(!value)throw new InvalidDataException(label);checks.Add(label);}
  var policy=fixture.FieldPolicy??throw new InvalidDataException("actual_v4_policy_required");
  var identity=(string)policy.GetType().GetProperty("Identity",I)!.GetValue(policy)!;
  var scope=new NewFieldMapScopedScope(1,fixture.Registry.MapId,(int)fixture.Registry.RuntimeMapId,1,"11111111111111111111111111111111",identity);
  NewConfiguredMapScopedFieldPresentation.Validate(scope);
  foreach(var row in fixture.Rows.Where(r=>r.ModelId==4052).OrderBy(r=>r.SourceId))
  {
   string p=$"v4:map{row.ClientMapId}:source{row.SourceId}";
   var registrySource=fixture.Registry.Candidates[row.EntityId];
   var selected=policy.GetType().GetMethod("Select",I)!.Invoke(policy,new object[]{registrySource})!;
   Check(selected is not null,p+":actual_policy_selects_exact_registry_reference");
   var descriptor=selected!.GetType().GetProperty("Presentation")!.GetValue(selected)!;
   var expected=(NewFieldMapScopedActor)typeof(NewConfiguredWorldMain).GetMethod("MapScopedWireActor",BindingFlags.Static|BindingFlags.NonPublic)!.Invoke(null,new[]{descriptor})!;
   Check(expected.MotionKind=="Static"&&expected.Attack is null&&expected.SourceX==row.X&&expected.SourceZ==row.Z,p+":real_policy_static_fixed_no_attack");
   var actor=fixture.ResolveStatic(row.EntityId)??throw new InvalidDataException(p+":actual_v4_resolver");
   var pose=new NewFieldMapScopedPose(row.EntityId,row.PrototypeId,row.ModelId,1,1,1,row.X,row.Z,false,expected.MotionKind,expected.PresentationKind);
   var rendered=fixture.Map.RenderActorPosition(new Vec3((float)row.X,(float)row.Y,(float)row.Z));
   bool Apply(NewFieldMapScopedPose q)=>(bool)typeof(ActorView).GetMethod("ApplyNewFieldAiV4Pose",I)!.Invoke(actor,new object[]{scope,expected,fixture.Source(row.EntityId),q,rendered})!;
   Check(Apply(pose),p+":actual_v4_static_pose");Check(actor.Position==rendered,p+":exact_source_projection");
   foreach(var (name,value)in new[]{("moving",pose with{Moving=true}),("x",pose with{X=pose.X+.1}),("z",pose with{Z=pose.Z+.1}),("pose_revision",pose with{PoseRevision=2}),("life",pose with{Generation=2}),("health_revision",pose with{TargetRevision=2})})Check(!Apply(value),p+":reject_"+name);
   actor.Visible=false;Check(!Apply(pose),p+":hidden_rejected");actor.Visible=true;
   var cue=new NewFieldMapScopedCue(1,row.EntityId,1,1,1,1,1,"act",expected.PresentationKind,0,0,0);
   Check(!(bool)typeof(ActorView).GetMethod("PlayNewFieldAiV4Attack",I)!.Invoke(actor,new object[]{scope,cue,rendered})!,p+":static_attack_cue_rejected");
  }
  return checks;
 }
}

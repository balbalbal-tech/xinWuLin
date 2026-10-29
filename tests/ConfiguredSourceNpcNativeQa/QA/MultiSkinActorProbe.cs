using Godot;
using Jianxia2.Client.World;
using Jianxia2.Shared;
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography;
using System.Text.Json;
// Test-only Actor identifiers. No server entity or generic catalog owner is created.
public partial class MultiSkinActorProbe : Node
{
 int checks;
 static readonly BindingFlags Hidden=BindingFlags.Instance|BindingFlags.NonPublic;
 static IEnumerable<Node> Walk(Node n){yield return n;foreach(Node c in n.GetChildren())foreach(var x in Walk(c))yield return x;}
 static string Pose(Node body)=>string.Join("|",Walk(body).OfType<Node3D>().Select(n=>n.Transform.ToString()).Concat(Walk(body).OfType<Skeleton3D>().SelectMany(s=>Enumerable.Range(0,s.GetBoneCount()).Select(i=>s.GetBonePose(i).ToString()))));
 void Check(bool ok,string id){if(!ok)throw new InvalidDataException(id);checks++;GD.Print("MULTISKIN_CHECK "+id);}
 static object ReadLoadedEvidence(Assembly assembly)
 {
  var name=assembly.GetName();string path=ProjectSettings.GlobalizePath("res://.godot/mono/temp/bin/Debug/"+name.Name+".dll");
  using var stream=File.OpenRead(path);using var pe=new PEReader(stream);var md=pe.GetMetadataReader();var def=md.GetAssemblyDefinition();var diskMvid=md.GetGuid(md.GetModuleDefinition().Mvid);
  if(md.GetString(def.Name)!=name.Name||def.Version!=name.Version||diskMvid!=assembly.ManifestModule.ModuleVersionId)throw new InvalidDataException("actual_loaded_disk_PE_identity_mismatch");
  using var pins=JsonDocument.Parse(Godot.FileAccess.GetFileAsString("res://assembly-pins.json"));var pin=pins.RootElement.EnumerateArray().Single(p=>p.GetProperty("name").GetString()==name.Name);
  string hash=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))).ToLowerInvariant();if(hash!=pin.GetProperty("sha256").GetString())throw new InvalidDataException("actual_product_assembly_mismatch");
  return new{name=name.Name,loadedLocation=assembly.Location,diskPath=path,sha256=hash,mvid=diskMvid.ToString(),version=def.Version.ToString()};
 }
 static bool ValidSkin(MeshInstance3D mesh,Node body)
 {
  if(mesh.Skin is not{} skin||mesh.GetNodeOrNull<Skeleton3D>(mesh.Skeleton) is not{} skeleton||!ReferenceEquals(body,skeleton)&&!body.IsAncestorOf(skeleton)||skeleton.GetBoneCount()==0)return false;
  for(int i=0;i<skin.GetBindCount();i++)
  {
   string bindName=skin.GetBindName(i).ToString();int bone=bindName.Length>0?skeleton.FindBone(bindName):skin.GetBindBone(i);
   if(bone<0||bone>=skeleton.GetBoneCount()||!skin.GetBindPose(i).IsFinite())return false;
  }
  return true;
 }
 public override void _Ready()
 {
  ActorView? actor=null;
  try
  {
   GD.Print("MULTISKIN_ASSEMBLIES "+JsonSerializer.Serialize(new[]{ReadLoadedEvidence(typeof(ActorView).Assembly),ReadLoadedEvidence(typeof(NativeModelState).Assembly)}));
   using var doc=JsonDocument.Parse(Godot.FileAccess.GetFileAsString("res://models.json"));var models=doc.RootElement.EnumerateArray().ToArray();
   Check(models.Length==9&&models.Select(m=>m.GetProperty("resourceName").GetString()).Distinct().Count()==9,"exact_nine_distinct_original_models");
   Check(models.Sum(m=>m.GetProperty("skinJointCounts").GetArrayLength())==26,"exact_26_original_skins_not_one_skin_rule");
   uint visualId=800000;
   foreach(var m in models)
   {
    string name=m.GetProperty("resourceName").GetString()!,path="res://assets/characters/"+name+".gltf";
    actor=new ActorView();AddChild(actor);actor.Initialize(++visualId,name,path,Colors.White,true);actor.SetProcess(false);actor.SetSourceScale(m.GetProperty("sourceScale").GetSingle());
    var body=(Node3D)typeof(ActorView).GetField("_model",Hidden)!.GetValue(actor)!;var meshes=Walk(body).OfType<MeshInstance3D>().ToArray();var skinned=meshes.Where(x=>x.Skin is not null).ToArray();
    Check(actor.NativePresentation&&actor.ModelPath==path&&actor.IsAncestorOf(body),name+":exact_source_actor_body");
    Check(meshes.Length>0&&meshes.All(x=>x.Mesh is not null&&x.GetAabb().Position.IsFinite()&&x.GetAabb().Size.IsFinite()&&x.GetAabb().Size.Length()>0),name+":finite_nonempty_source_meshes");
    Check(skinned.Length==m.GetProperty("skinnedMeshes").GetInt32()&&meshes.Length-skinned.Length==m.GetProperty("rigidMeshes").GetInt32(),name+":exact_skinned_and_rigid_mesh_set");
    Check(skinned.Select(x=>x.Skin!.GetBindCount()).Order().SequenceEqual(m.GetProperty("skinJointCounts").EnumerateArray().Select(x=>x.GetInt32()).Order()),name+":each_skin_bind_count_multiset");
    Check(skinned.All(x=>ValidSkin(x,body)),name+":each_mesh_own_live_skeleton_and_binds");
    var players=Walk(body).OfType<AnimationPlayer>().ToArray();Check(players.Length==1,name+":single_original_player");var player=players.Single();var roles=m.GetProperty("roles").EnumerateArray().ToArray();
    Check(player.GetAnimationList().Select(x=>x.ToString()).Order().SequenceEqual(roles.Select(r=>r.GetProperty("name").GetString()!).Order()),name+":all_original_roles_no_synthesis");
    var facing=(Node3D)typeof(ActorView).GetField("_facing",Hidden)!.GetValue(actor)!;float scale=m.GetProperty("sourceScale").GetSingle();Check(actor.SourceModelScale==scale&&facing.Scale==Vector3.One*scale,name+":original_prototype_scale");
    foreach(var role in roles)
    {
     string key=role.GetProperty("name").GetString()!;var animation=player.GetAnimation(key);Check(animation.Length>0&&double.IsFinite(animation.Length)&&animation.GetTrackCount()>0,name+":"+key+":original_finite_animation");
     var times=new SortedSet<double>{0};for(int t=0;t<animation.GetTrackCount();t++)for(int k=0;k<animation.TrackGetKeyCount(t);k++)times.Add(animation.TrackGetKeyTime(t,k));
     if(times.Count>2048)throw new InvalidDataException("sample_budget");player.Play(key,0);bool playbackWitness=player.IsPlaying()&&player.CurrentAnimation.ToString()==key;var poses=new HashSet<string>();var sampleTrace=new List<object>();
     foreach(double time in times){player.Seek(time,true);string pose=Pose(body);poses.Add(pose);bool samplePlaying=player.IsPlaying();string sampleClip=player.CurrentAnimation.ToString();playbackWitness &= samplePlaying&&sampleClip==key||animation.LoopMode==Animation.LoopModeEnum.None&&time>=animation.Length&&!samplePlaying&&sampleClip=="";sampleTrace.Add(new{time,isPlaying=player.IsPlaying(),currentAnimation=player.CurrentAnimation.ToString(),poseSha256=Convert.ToHexString(SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(pose))).ToLowerInvariant()});}
     bool sourceVaries=role.GetProperty("sourceVaries").GetBoolean();
     GD.Print("MULTISKIN_DIAGNOSTIC "+JsonSerializer.Serialize(new{resourceName=name,role=key,isPlaying=player.IsPlaying(),currentAnimation=player.CurrentAnimation.ToString(),poseCount=poses.Count,sourceVaries,playbackWitness,meshesFinite=meshes.All(x=>x.GlobalTransform.IsFinite()),animationLength=animation.Length,skeletons=Walk(body).OfType<Skeleton3D>().Select(x=>new{path=body.GetPathTo(x).ToString(),bones=x.GetBoneCount()}).ToArray(),tracks=Enumerable.Range(0,animation.GetTrackCount()).Select(t=>new{path=animation.TrackGetPath(t).ToString(),keys=animation.TrackGetKeyCount(t)}).ToArray(),sampleTrace}));
     Check(playbackWitness&&(!sourceVaries||poses.Count>1)&&meshes.All(x=>x.GlobalTransform.IsFinite()),name+":"+key+":actual_source_pose_samples");
    }
    actor.Free();actor=null;
   }
   Check(checks==124,"exact_125_total");GD.Print(JsonSerializer.Serialize(new{status="PASS_MULTI_SKIN_SOURCE_ACTOR_NOT_CATALOG_OWNER",checks}));int ownerChecks=MultiSkinOwnerProbe.Run(this);GD.Print("MULTISKIN_OWNER_RESULT "+JsonSerializer.Serialize(new{checks=ownerChecks}));GetTree().Quit(0);
  }
  catch(Exception e){GD.PrintErr(e.ToString());GetTree().Quit(1);}
  finally{if(actor is not null&&GodotObject.IsInstanceValid(actor))actor.Free();SourceModelLoader.Clear();}
 }
}

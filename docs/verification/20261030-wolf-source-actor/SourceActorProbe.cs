using System.Reflection;
using System.Text.Json;
using Godot;
using Jianxia2.Client.World;
using Jianxia2.Client.Business.ConfiguredWorld;
public partial class SourceActorProbe:Node
{
 const BindingFlags Any=BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic;int checks;readonly List<object> samples=[];
 void Check(bool value,string label){if(!value)throw new Exception(label);checks++;GD.Print("WOLF_CHECK "+label);}
 static object? F(object x,string name)=>x.GetType().GetField(name,Any)?.GetValue(x);
 static object? S(string type,string name,params object[] args)=>typeof(ActorView).Assembly.GetType(type)!.GetMethod(name,BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic)!.Invoke(null,args);
 static IEnumerable<Node> Children(Node n){yield return n;foreach(var child in n.GetChildren())foreach(var x in Children(child))yield return x;}
 Aabb Bounds(ActorView actor)
 {
  bool found=false;Aabb total=default;
  foreach(var mesh in Children(actor).OfType<MeshInstance3D>().Where(x=>x.Mesh is not null&&x.Skin is not null))
  {
   object[] args={mesh,default(Transform3D),default(Aabb)};bool okay=(bool)typeof(ActorView).GetMethod("TryCurrentSourceBounds",BindingFlags.Static|BindingFlags.NonPublic)!.Invoke(null,args)!;Check(okay,"actual CPU skin bounds finite");
   var transform=(Transform3D)args[1];var box=(Aabb)args[2];
   for(int i=0;i<8;i++){var point=transform*box.GetEndpoint(i);Check(point.IsFinite(),"actual posed skin endpoint finite");total=found?total.Expand(point):new Aabb(point,Vector3.Zero);found=true;}
  }Check(found,"actual skinned mesh, no placeholder");return total;
 }
 Aabb ExactBounds(ActorView actor,bool unprojected=false)
 {
  bool found=false;Aabb box=default;
  foreach(var mesh in Children(actor).OfType<MeshInstance3D>().Where(x=>x.Mesh is not null&&x.Skin is not null))
  {
   var skin=mesh.Skin!;var skeleton=mesh.GetNode<Skeleton3D>(mesh.Skeleton);var matrices=new Transform3D[skin.GetBindCount()];
   for(int b=0;b<matrices.Length;b++){int bone=skin.GetBindBone(b);if(bone<0)bone=skeleton.FindBone(skin.GetBindName(b));matrices[b]=skeleton.GetBoneGlobalPose(bone)*skin.GetBindPose(b);}
   for(int surface=0;surface<mesh.Mesh.GetSurfaceCount();surface++)
   {
    var arrays=mesh.Mesh.SurfaceGetArrays(surface);var vertices=arrays[(int)Mesh.ArrayType.Vertex].AsVector3Array();var bones=arrays[(int)Mesh.ArrayType.Bones].AsInt32Array();var weights=arrays[(int)Mesh.ArrayType.Weights].AsFloat32Array();int influences=bones.Length/vertices.Length;
    for(int v=0;v<vertices.Length;v++){Vector3 point=Vector3.Zero;for(int j=0;j<influences;j++){int at=v*influences+j;if(weights[at]!=0)point+=(matrices[bones[at]]*vertices[v])*weights[at];}point=skeleton.GlobalTransform*point;if(unprojected)point=actor.GetNode<Node3D>("SourceProjectionPose").GlobalTransform.AffineInverse()*point;if(!point.IsFinite())throw new Exception("nonfinite posed world vertex");box=found?box.Expand(point):new Aabb(point,Vector3.Zero);found=true;}
   }
  }Check(found,"exact per-vertex skinned world bounds available");return box;
 }
 public override async void _Ready()
 {
  try
  {
   Check(NewConfiguredPresentationPolicy.KnownResource(1185,4060)=="monster_10021","exact prototype1185 model4060 source binding");
   var source=new NewConfiguredEntityPresentation(100013645,3,1185,4060,"小土狼","Monster",46.21910095214844,0,16.25979995727539,180,"monster_10021",true,true,13645,1,true);
   var choice=NewConfiguredPresentationPolicy.Resolve(source);Check(!choice.IsFallback&&choice.ModelPath=="res://assets/characters/monster_10021.gltf","same actual population identity resolves native wolf body");
   var binding=S("Jianxia2.Client.Business.ConfiguredWorld.NewConfiguredPresentationPolicy","ConfiguredCatalogBinding",source)!;float scale=(float)binding.GetType().GetProperty("SourceScale")!.GetValue(binding)!;
   var closure=S("Jianxia2.Client.Business.MobileBootstrapAssets","VerifyConfiguredRetained1185",ProjectSettings.GlobalizePath("res://"),CancellationToken.None)!;
   foreach(string role in new[]{"idle","run","hurt","death"})
   {
    var actor=new ActorView{ProcessMode=ProcessModeEnum.Disabled};AddChild(actor);actor.Initialize(source.EntityId,source.Name,choice.ModelPath,Colors.White,true);actor.SetSourceScale(scale);
    typeof(ActorView).GetMethod("BindConfiguredRetained1185Body",Any)!.Invoke(actor,new object[]{source,closure});
    Check(actor.NativePresentation&&actor.SourceMeshCount>0,"actual original wolf Actor imported and retained");
    actor.UpdateState(Vector3.Zero,role=="run",role=="death",true);if(role=="hurt")actor.Action("hurt",2);actor._Process(0);
    var player=(AnimationPlayer)F(actor,"_anim")!;Check(actor.CurrentClip==role,"actual Actor selects original "+role);
    var clip=player.CurrentAnimation;var animation=player.GetAnimation(clip);Check(animation.GetTrackCount()>0&&animation.Length>0,"original role tracks nonempty "+role);
    player.Advance(.2); // Allow the actual Actor role blend to finish before exact clip-time samples.
    foreach(double fraction in new[]{0d,.25,.5,.75,.99})
    {
     player.Seek(animation.Length*fraction,true);player.Advance(0);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
     foreach(float heading in new[]{0f,90f,180f,270f})
     {actor.SetSourceHeading(heading);var conservative=Bounds(actor);var box=ExactBounds(actor);var sourceBox=ExactBounds(actor,true);Check(actor.SourceHeadingDegrees==heading,"public Actor source heading exact");
      samples.Add(new{role,clip=clip.ToString(),fraction,heading,scale,tracks=animation.GetTrackCount(),duration=animation.Length,meshes=actor.SourceMeshCount,min=new{box.Position.X,box.Position.Y,box.Position.Z},size=new{box.Size.X,box.Size.Y,box.Size.Z},maxY=box.End.Y,conservativeMinY=conservative.Position.Y,conservativeHeight=conservative.Size.Y,sourceMinY=sourceBox.Position.Y,sourceHeight=sourceBox.Size.Y,sourceDepth=sourceBox.Size.Z,projectionRotation=actor.GetNode<Node3D>("SourceProjectionPose").RotationDegrees.ToString()});}
    }
    actor.Free();await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
   }
   System.IO.File.WriteAllText(ProjectSettings.GlobalizePath("res://wolf-result.json"),JsonSerializer.Serialize(new{passed=true,checks,otherKnownWolfBindings=new[]{new{prototype=1214u,model=4059u,resource=NewConfiguredPresentationPolicy.KnownResource(1214,4059)},new{prototype=1944u,model=4342u,resource=NewConfiguredPresentationPolicy.KnownResource(1944,4342)}},classification="actual Actor original wolf resource + CPU skinned bounds; fixture role/heading inputs not Main/network/pixels",samples},new JsonSerializerOptions{WriteIndented=true}));GD.Print("WOLF_PASS "+checks);GetTree().Quit();
  }
  catch(Exception e){System.IO.File.WriteAllText(ProjectSettings.GlobalizePath("res://wolf-result.json"),JsonSerializer.Serialize(new{passed=false,checks,error=e.ToString(),samples},new JsonSerializerOptions{WriteIndented=true}));GD.Print("WOLF_FAIL "+e);GetTree().Quit(1);}
 }
}

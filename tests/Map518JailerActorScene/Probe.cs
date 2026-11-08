extern alias actor;
using Godot;
using Jianxia2.Shared;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography;
using System.Text.Json;
using ActorView=actor::Jianxia2.Client.World.ActorView;
using Loader=actor::Jianxia2.Client.World.SourceModelLoader;
public partial class Probe:Node
{
 int checks;
 void Check(bool ok,string label){checks++;if(!ok)throw new Exception(label);}
 static IEnumerable<Node> Walk(Node root){yield return root;foreach(var child in root.GetChildren())foreach(var node in Walk(child))yield return node;}
 public override void _Ready()=>CallDeferred(nameof(Run));
 void VerifyModule(JsonElement receipt){
  foreach(var item in receipt.GetProperty("assemblies").EnumerateObject())Check(Convert.ToHexString(SHA256.HashData(Godot.FileAccess.GetFileAsBytes("res://assemblies/"+item.Name))).ToLowerInvariant()==item.Value.GetString(),"fixed module/dependency bytes");
  string path=ProjectSettings.GlobalizePath("res://assemblies/Map518ClientMountAdmission");using var symbols=MetadataReaderProvider.FromPortablePdbStream(System.IO.File.OpenRead(path+".pdb"));var reader=symbols.GetMetadataReader();var docs=reader.Documents.Select(h=>reader.GetDocument(h)).Select(d=>(Path:reader.GetString(d.Name).Replace('\\','/'),Hash:Convert.ToHexString(reader.GetBlobBytes(d.Hash)).ToLowerInvariant())).ToArray();
  foreach(var row in receipt.GetProperty("verifiedCurrentSourceChecksums").EnumerateObject()){var found=docs.Where(d=>d.Path.EndsWith("/"+row.Name,StringComparison.Ordinal)).ToArray();Check(found.Length==1&&found[0].Hash==row.Value.GetString(),"actual unchanged source "+row.Name);}
  using var pe=new PEReader(System.IO.File.OpenRead(path+".dll"));var meta=pe.GetMetadataReader();Check(typeof(ActorView).Assembly.ManifestModule.ModuleVersionId==meta.GetGuid(meta.GetModuleDefinition().Mvid),"actual ActorView module");Check(typeof(ActorView).Assembly==typeof(Loader).Assembly,"ActorView uses same verified loader module");var cv=pe.ReadCodeViewDebugDirectoryData(pe.ReadDebugDirectory().Single(x=>x.Type==DebugDirectoryEntryType.CodeView));Check(cv.Guid==new Guid(reader.DebugMetadataHeader!.Id.Take(16).ToArray()),"PDB belongs to module");
 }
 public void Run(){try{
  using var receipt=JsonDocument.Parse(Godot.FileAccess.GetFileAsString("res://actor-receipt.json"));VerifyModule(receipt.RootElement);
  foreach(var item in receipt.RootElement.GetProperty("candidateFiles").EnumerateObject())Check(Convert.ToHexString(SHA256.HashData(Godot.FileAccess.GetFileAsBytes("res://"+item.Name))).ToLowerInvariant()==item.Value.GetString(),"candidate-only resource bytes");
  using var bindingDoc=JsonDocument.Parse(Godot.FileAccess.GetFileAsString("res://scene-binding.json"));var binding=bindingDoc.RootElement;
  Check(binding.GetProperty("mapId").GetInt32()==518&&binding.GetProperty("spawnId").GetUInt32()==46875,"source instance joins");
  foreach(var flag in new[]{"headingApplied","combatEnabled","interactionEnabled","travelGranted","mapOpened","visualAccepted"})Check(!binding.GetProperty(flag).GetBoolean(),"fixture refuses authority: "+flag);
  var document=new GltfDocument();var state=new GltfState();Check(document.AppendFromFile("res://scene/tianlao518.gltf",state)==Error.Ok,"actual static scene parses");
  var scene=document.GenerateScene(state) as Node3D;Check(scene!=null,"actual scene generated");AddChild(scene!);Check(Walk(scene!).OfType<MeshInstance3D>().Count()==1731,"all original static scene meshes");
  Loader.Clear();var view=new ActorView{ProcessMode=ProcessModeEnum.Disabled};scene!.AddChild(view);view.Initialize(46875,"source fixture, no live identity","res://assets/characters/npc_10092.gltf",Colors.White,true);view.SetSourceScale(1);
  var coordinates=binding.GetProperty("enginePosition").EnumerateArray().Select(x=>x.GetSingle()).ToArray();view.Position=new Vector3(coordinates[0],coordinates[1],coordinates[2]);
  Check(view.GlobalPosition.IsEqualApprox(new Vector3(25.419200897216797f,0,-35.49769973754883f)),"source spawn reflection in real scene");
  Check(view.GetNode<Node3D>("SourceProjectionPose/Facing").Rotation.IsZeroApprox(),"no guessed source heading");
  Check(view.NativePresentation&&view.EntityId==46875&&view.SourceMeshCount==1,"actual ActorView source body");Check(view.CurrentClip=="idle","real initializer selects idle role");
  var player=Walk(view).OfType<AnimationPlayer>().Single();Check(player.HasAnimation("idle")&&!player.HasAnimation("stand")&&player.HasAnimation("relax"),"explicit stand-to-idle alias only");Check(player.GetAnimation("idle").GetTrackCount()==117&&player.GetAnimation("idle").LoopMode==Animation.LoopModeEnum.Linear,"original tracks and actual ActorView idle loop");Check(Math.Abs(player.GetAnimation("idle").Length-1.8666667938232422)<0.00001,"original stand duration");
  view.SetSourcePropsPreservingRootScale(null,new NativeModelState{ModelId=3063,ResourceName="wea_npc_10081_stick",ModelPath="res://assets/characters/wea_npc_10081_stick.gltf"});
  var socket=view.ResolveSourceSocket("$youshou");Check(socket!=null,"real exact source socket resolution");Check(view.SourceMeshCount==2,"body plus real prop registered");var weapon=socket!.GetChildren().OfType<Node3D>().Single();Check(weapon.Position.IsZeroApprox()&&weapon.Quaternion.IsEqualApprox(Quaternion.Identity)&&weapon.Scale.IsEqualApprox(Vector3.One),"real prop placement preserves source root scale");
  Check(Walk(scene!).OfType<MeshInstance3D>().Count()==1733,"source scene plus actual actor and prop");
  var before=weapon.GlobalTransform;player.Advance(0.9);Check(!weapon.GlobalTransform.IsEqualApprox(before),"real ActorView prop follows original animated socket");
  Check(Walk(view).OfType<MeshInstance3D>().All(m=>m.GetSurfaceOverrideMaterial(0) is ShaderMaterial),"actual source material registration");Check(view.GetNode<Node3D>("SourceProjectionPose").RotationDegrees.IsEqualApprox(new Vector3(-60,0,0)),"existing source projection correction");
  Check(!view.HasMeta("configured_npc_authority"),"no configured owner or interaction authority silently granted");
  bool rejected=false;try{view.Initialize(46875,"again","res://assets/characters/npc_10092.gltf",Colors.White,true);}catch(InvalidOperationException){rejected=true;}Check(rejected,"existing duplicate initializer guard");
  view.Free();Check(Walk(scene!).OfType<MeshInstance3D>().Count()==1731,"actor removal preserves scene");scene!.Free();Loader.Clear();Check(GetChildCount()==0&&Loader.CachedModelCount==0,"actual actor and cache cleanup");
  var result=JsonSerializer.Serialize(new{checks,verifiedCurrentSources=253,realActorView=true,realStaticScene=true,staticMeshes=1731,sourcePositionBound=true,mainInvoked=false,configuredOwnerBound=false,spawnHeadingApplied=false,mapOpened=false,visualAccepted=false});System.IO.File.WriteAllText(ProjectSettings.GlobalizePath("res://PASS.json"),result+"\n");GD.Print(result);GetTree().Quit(0);
 }catch(Exception e){GD.PrintErr("JAILER_ACTORVIEW_FAILURE "+e);GetTree().Quit(1);}}
}

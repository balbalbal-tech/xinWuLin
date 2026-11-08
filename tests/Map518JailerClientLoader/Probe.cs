using Godot;
using Jianxia2.Client.World;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography;
using System.Text.Json;
public partial class Probe:Node
{
 int checks;
 void Check(bool ok,string label){checks++;if(!ok)throw new Exception(label);}
 static IEnumerable<Node> Walk(Node root){yield return root;foreach(var child in root.GetChildren())foreach(var node in Walk(child))yield return node;}
 public override void _Ready()=>CallDeferred(nameof(Run));
 void VerifySource(JsonElement receipt){
  string output=ProjectSettings.GlobalizePath("res://.godot/mono/temp/bin/Debug/Map518JailerClientLoader");
  using var stream=System.IO.File.OpenRead(output+".pdb");using var provider=MetadataReaderProvider.FromPortablePdbStream(stream);var reader=provider.GetMetadataReader();
  var docs=reader.Documents.Select(h=>reader.GetDocument(h)).Select(d=>(Path:reader.GetString(d.Name).Replace('\\','/'),Hash:Convert.ToHexString(reader.GetBlobBytes(d.Hash)).ToLowerInvariant())).ToArray();
  foreach(var item in receipt.GetProperty("sourceChecksums").EnumerateObject()){var matches=docs.Where(d=>d.Path.EndsWith("/"+item.Name,StringComparison.Ordinal)).ToArray();Check(matches.Length==1&&matches[0].Hash==item.Value.GetString(),"actual source PDB checksum "+item.Name);}
  using var pe=new PEReader(System.IO.File.OpenRead(output+".dll"));var metadata=pe.GetMetadataReader();Check(typeof(SourceModelLoader).Assembly==GetType().Assembly,"real loader compiled in this probe, no old Client DLL");Check(GetType().Assembly.ManifestModule.ModuleVersionId==metadata.GetGuid(metadata.GetModuleDefinition().Mvid),"actual loaded module MVID");
  var cv=pe.ReadCodeViewDebugDirectoryData(pe.ReadDebugDirectory().Single(e=>e.Type==DebugDirectoryEntryType.CodeView));Check(cv.Guid==new Guid(reader.DebugMetadataHeader!.Id.Take(16).ToArray()),"PDB belongs to actual PE");
 }
 public void Run(){try{
  using var receipt=JsonDocument.Parse(Godot.FileAccess.GetFileAsString("res://receipt.json"));VerifySource(receipt.RootElement);
  foreach(var item in receipt.RootElement.GetProperty("resourceHashes").EnumerateObject())Check(Convert.ToHexString(SHA256.HashData(Godot.FileAccess.GetFileAsBytes("res://"+item.Name))).ToLowerInvariant()==item.Value.GetString(),"prepared resource bytes");
  const string body="res://assets/characters/npc_10092.gltf",weapon="res://assets/characters/wea_npc_10081_stick.gltf";
  using(var rejected=new SourceModelLoader(2,1024*1024,ProjectSettings.GlobalizePath("res://original"))){Check(rejected.Create(body)==null&&rejected.Error.Contains("unsafe-image-uri",StringComparison.Ordinal),"unchanged loader rejects original 24-digit texture URI");Check(rejected.Count==0,"rejected import not cached");}
  using var loader=new SourceModelLoader(2,1024*1024,ProjectSettings.GlobalizePath("res://assets"));
  var model=loader.Create(body);Check(model!=null,"prepared body imports: "+loader.Error);AddChild(model!);
  using(var gltf=JsonDocument.Parse(Godot.FileAccess.GetFileAsString("res://assets/npc_10092.gltf"))){
   var names=new[]{"npc_10092.gltf","npc_10092.bin"}.Concat(gltf.RootElement.GetProperty("images").EnumerateArray().Select(x=>x.GetProperty("uri").GetString()!)).Distinct(StringComparer.Ordinal).ToArray();
   var closure=names.Select(name=>{var bytes=Godot.FileAccess.GetFileAsBytes("res://assets/"+name);return (Name:name,Bytes:bytes.Length,Hash:Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant());}).ToArray();
   Check(SourceModelLoader.HasVerifiedLoadedSource(model!,body,closure),"real loaded dependency-path closure");Check(!SourceModelLoader.HasVerifiedLoadedSource(model!,weapon,closure),"closure bound to exact model path");Check(!SourceModelLoader.HasVerifiedLoadedSource(model!,body,closure.Skip(1).ToArray()),"incomplete closure rejected");
  }
  var meshes=Walk(model!).OfType<MeshInstance3D>().ToArray();Check(meshes.Length==1&&meshes[0].Skin?.GetBindCount()==29,"original body and binds");Check(meshes[0].Mesh.SurfaceGetArrays(0)[(int)Mesh.ArrayType.Vertex].AsVector3Array().Length==531,"body source vertex count");
  var player=Walk(model!).OfType<AnimationPlayer>().Single();foreach(string name in new[]{"stand","relax"}){Check(player.HasAnimation(name),"original clip name");Check(player.GetAnimation(name).GetTrackCount()==117,"all constant and varying source tracks");}
  var prop=loader.Create(weapon);Check(prop!=null,"prepared weapon imports: "+loader.Error);AddChild(prop!);var pm=Walk(prop!).OfType<MeshInstance3D>().Single();Check(pm.Skin==null&&pm.Mesh.SurfaceGetArrays(0)[(int)Mesh.ArrayType.Vertex].AsVector3Array().Length==32,"original static weapon");
  var again=loader.Create(body);Check(again!=null&&again!=model&&loader.CacheHits==1&&loader.CacheMisses==2,"independent instance from real cache");AddChild(again!);
  Check(loader.Count==2&&loader.PayloadBytes>0&&loader.PayloadBytes<1024*1024,"bounded cache accounting");
  Check(loader.Create("res://assets/characters/not_registered.gltf")==null&&loader.Error.Contains("model-not-in-source-manifest",StringComparison.Ordinal),"unknown model rejected");Check(loader.Create("res://assets/characters/../npc_10092.gltf")==null,"path escape rejected");
  loader.ClearCache();Check(loader.Count==0&&loader.PayloadBytes==0,"cache release");Check(GodotObject.IsInstanceValid(model)&&meshes[0].Mesh!=null,"live original instance survives template release");
  again!.Free();prop!.Free();model!.Free();Check(GetChildCount()==0,"all instances released");
  var result=JsonSerializer.Serialize(new{checks,sourceFiles=2,realSourceModelLoader=true,unchangedPathPolicy=true,productionAssetsChanged=false,mapOpened=false,visualAccepted=false});System.IO.File.WriteAllText(ProjectSettings.GlobalizePath("res://PASS.json"),result+"\n");GD.Print(result);GetTree().Quit(0);
 }catch(Exception e){GD.PrintErr("JAILER_CLIENT_LOADER_FAILURE "+e);GetTree().Quit(1);}}
}

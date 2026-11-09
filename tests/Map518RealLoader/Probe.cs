using Godot;
using System.Reflection.Metadata;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Client.World;
using Jianxia2.Shared.ConfiguredWorld;
public partial class Probe:Node
{
 int checks;
 void Check(bool b,string message){checks++;if(!b)throw new Exception(message);}
 public override void _Ready(){CallDeferred(nameof(Run));}
 void VerifySources(JsonElement receipt){
  var checksums=new Dictionary<string,string>();
  foreach(string name in new[]{"Jianxia2.Client","Jianxia2.Shared"}){
   using var stream=System.IO.File.OpenRead(ProjectSettings.GlobalizePath("res://assemblies/"+name+".pdb"));using var provider=MetadataReaderProvider.FromPortablePdbStream(stream);var reader=provider.GetMetadataReader();
   foreach(var h in reader.Documents){var d=reader.GetDocument(h);string path=reader.GetString(d.Name).Replace('\\','/');checksums[path]=Convert.ToHexString(reader.GetBlobBytes(d.Hash)).ToLowerInvariant();}
  }
  foreach(var p in receipt.GetProperty("sourceChecksums").EnumerateObject()){
   var found=checksums.Where(x=>x.Key.EndsWith("/"+p.Name,StringComparison.Ordinal)).ToArray();Check(found.Length==1,"unique PDB source: "+p.Name);Check(found[0].Value==p.Value.GetString(),"PDB source checksum: "+p.Name);
  }
  // Godot's load context may load assemblies from bytes, so Location is empty.
  // Bind actual runtime module identity to the hash-verified PE, not a path.
  foreach(var assembly in new[]{typeof(MapLoader).Assembly,typeof(Jianxia2.Shared.NavigationMesh).Assembly}){
   string name=assembly.GetName().Name!;Check(name is "Jianxia2.Client" or "Jianxia2.Shared","real assembly name");
   byte[] bytes=System.IO.File.ReadAllBytes(ProjectSettings.GlobalizePath("res://assemblies/"+name+".dll"));
   Check(Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant()==receipt.GetProperty("assemblies").GetProperty(name+".dll").GetString(),"copied DLL hash");
   using var pe=new System.Reflection.PortableExecutable.PEReader(new System.IO.MemoryStream(bytes));var metadata=pe.GetMetadataReader();
   Check(assembly.ManifestModule.ModuleVersionId==metadata.GetGuid(metadata.GetModuleDefinition().Mvid),"actual loaded module matches verified PE");
   using var pdb=System.IO.File.OpenRead(ProjectSettings.GlobalizePath("res://assemblies/"+name+".pdb"));using var symbols=MetadataReaderProvider.FromPortablePdbStream(pdb);
   var pdbId=symbols.GetMetadataReader().DebugMetadataHeader!.Id;var codeView=pe.ReadCodeViewDebugDirectoryData(pe.ReadDebugDirectory().Single(e=>e.Type==System.Reflection.PortableExecutable.DebugDirectoryEntryType.CodeView));
   Check(codeView.Guid==new Guid(pdbId.Take(16).ToArray()),"PDB bound to verified PE");
  }
 }
 void Inspect(MapLoader loader){
  Check(loader.MapId==10518&&loader.MapName=="10518_tianlao"&&loader.DisplayName=="天牢","original resource identity");Check(loader.BatchCount==1731&&loader.SourceSpriteCount==1731,"all initial-state renderers");Check(loader.CameraSize==7,"source camera size");
  var meshes=loader.GetChildren().OfType<MeshInstance3D>().ToArray();Check(meshes.Length==1731,"real MeshInstance3D count");
  foreach(var n in meshes){Check(n.Mesh is ArrayMesh&&n.Mesh.GetSurfaceCount()==1,"real single-surface ArrayMesh");Check(n.Mesh.SurfaceGetMaterial(0) is ShaderMaterial,"real source shader material");var mat=(ShaderMaterial)n.Mesh.SurfaceGetMaterial(0);Check(mat.GetShaderParameter("source_texture").AsGodotObject() is Texture2D,"real loaded texture");}
  Check(loader.GetChildren().OfType<StaticBody3D>().Count()==1,"navigation collider");var spawn=loader.SourceSpawn;Check(Math.Abs(spawn.X-26.5254f)<.0001f&&Math.Abs(spawn.Y-35.2638f)<.0001f,"original entry759");Check(loader.IsWalkable(spawn),"native walkability");Check(loader.TrySampleActorGround(new(spawn.X,0,spawn.Y),out float y)&&y==0,"original ground");var rendered=loader.RenderActorPosition(new(spawn.X,0,spawn.Y));Check(Math.Abs(rendered.Y-.29f)<1e-6&&rendered.Z==-spawn.Y,"ground offset and source Z reflection");
 }
 public void Run(){
  try{
   using var receipt=JsonDocument.Parse(Godot.FileAccess.GetFileAsString("res://receipt.json"));VerifySources(receipt.RootElement);
   foreach(var p in receipt.RootElement.GetProperty("resourceHashes").EnumerateObject())Check(Convert.ToHexString(SHA256.HashData(Godot.FileAccess.GetFileAsBytes("res://"+p.Name))).ToLowerInvariant()==p.Value.GetString(),"owned resource hash");
   string path="res://assets/maps/10518_tianlao/map.json";byte[] nav=Godot.FileAccess.GetFileAsBytes("res://assets/maps/10518_tianlao/navigation.json.gz");string identity=NewConfiguredJsonInput.NavigationIdentity(nav,true);
   var loader=new MapLoader();AddChild(loader);loader.LoadConfiguredWorldMap(path,identity);Inspect(loader);
   bool rejected=false;try{loader.LoadConfiguredWorldMap(path,"wrong_navigation_identity");}catch(System.IO.InvalidDataException){rejected=true;}Check(rejected,"identity mismatch rejected");Check(loader.BatchCount==1731,"failed preparation preserves current map");
   loader.UnloadMap();Check(loader.GetChildCount()==0&&loader.MapId==0&&loader.BatchCount==0,"unload releases scene");loader.LoadConfiguredWorldMap(path,identity);Inspect(loader);loader.UnloadMap();loader.Free();
   var result=JsonSerializer.Serialize(new{status="PASS_REAL_MAPLOADER_ISOLATED_NOT_OPEN",checks,loads=2,drawsPerLoad=1731,animationPlayback=false,formalAdmissionChanged=false,mapOpened=false});System.IO.File.WriteAllText(ProjectSettings.GlobalizePath("res://PASS.json"),result+"\n");GD.Print(result);GetTree().Quit(0);
  }catch(Exception e){GD.PrintErr("MAP518_REAL_LOADER_FAILURE "+e);GetTree().Quit(1);}
 }
}

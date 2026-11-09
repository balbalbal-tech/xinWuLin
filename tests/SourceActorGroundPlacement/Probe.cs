using Godot;
using System.IO.Compression;
using System.Text.Json;
using Jianxia2.Client.World;
using Vec3=Jianxia2.Shared.Vec3;
public partial class Probe:Node
{
 int checks;
 void Check(bool ok,string name){if(!ok)throw new Exception(name);checks++;GD.Print("PASS "+name);}
 public override void _Ready()
 {
  try{Run();GD.Print($"PASS SOURCE_ACTOR_GROUND_PLACEMENT {checks}");GetTree().Quit();}
  catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}
 }
 void Run()
 {
  using var file=File.OpenRead(System.Environment.GetEnvironmentVariable("GROUND_FILE")!);
  using var gz=new GZipStream(file,CompressionMode.Decompress);using var doc=JsonDocument.Parse(gz);
  var ground=SourceGroundSampler.FromJson(doc.RootElement);
  Check(ground.ShapeCount==1&&doc.RootElement.GetProperty("sourceSceneSha256").GetString()=="cce9df58b6824c7305b8d8481e316a09abb768b16a4e1a4755cebb6ab84e2f43","actual_map1_ground_scene");
  using var catalog=JsonDocument.Parse(File.ReadAllBytes(System.Environment.GetEnvironmentVariable("MAP_CATALOG")!));
  var entry=catalog.RootElement.GetProperty("maps").EnumerateArray().Single(r=>r.GetProperty("clientMapId").GetInt32()==1);
  Check(entry.GetProperty("resourceName").GetString()=="10001_wulingmeng"&&ground.TrySampleActorGround(new Vec3(entry.GetProperty("entryX").GetSingle(),0,entry.GetProperty("entryZ").GetSingle()),out _),"actual_configured_map1_entry_ground");
  var source=new Vec3(0,0,12);Check(ground.TrySampleActorGround(source,out float y)&&Mathf.Abs(y)<1e-6f,"exported_plaza_sample_actual_ground_zero");
  var map=new Node3D();var parent=new Node3D();AddChild(map);AddChild(parent);
  using(var sameParent=new SourceActorGroundPlacement(map,map,ground,()=>true))
   Check(sameParent.TryResolve(source,out var same)&&same.IsEqualApprox(new(0,.29f,-12)),"map_itself_as_actor_parent_single_subscription");
  bool current=true,throws=false;
  bool Owner(){if(throws)throw new IOException("owner unavailable");return current;}
  using var binding=new SourceActorGroundPlacement(map,parent,ground,Owner);
  Check(binding.TryResolve(source,out var local)&&local.IsEqualApprox(new(0,.29f,-12)),"identity_ground_compensation_and_z");
  // Distinct translated, rotated, nonuniformly scaled ancestors. No art/physics doubles.
  map.Transform=new Transform3D(new Basis(Vector3.Up,.61f).Scaled(new Vector3(2,3,4)),new(8,-5,11));
  parent.Transform=new Transform3D(new Basis(Vector3.Right,-.33f).Scaled(new Vector3(.7f,1.2f,2)),new(-3,4,6));
  Check(binding.TryResolve(source,out local)&&parent.ToGlobal(local).DistanceTo(map.ToGlobal(new(0,.29f,-12)))<.0001f,"parent_local_reconstructs_ground_world");
  parent.Position+=new Vector3(3,2,1);
  Check(binding.TryResolve(source,out local)&&parent.ToGlobal(local).DistanceTo(map.ToGlobal(new(0,.29f,-12)))<.0001f,"live_parent_transform_not_stale_snapshot");
  Check(source==new Vec3(0,0,12),"network_source_unchanged");
  Check(!binding.TryResolve(new Vec3(1000,0,1000),out local)&&local==default,"ground_miss_no_fallback");
  Check(!binding.TryResolve(new Vec3(0,20,12),out _),"original_ten_meter_ray_limit");
  Check(!binding.TryResolve(new Vec3(float.NaN,0,12),out _),"nonfinite_source_rejected");
  var saved=parent.Transform;parent.Transform=new Transform3D(new Basis(Vector3.Zero,Vector3.Zero,Vector3.Zero),Vector3.Zero);
  Check(!binding.TryResolve(source,out _),"singular_parent_rejected");parent.Transform=saved;
  Check(binding.TryResolve(source,out _),"ground_miss_does_not_retire_owner");
  current=false;Check(!binding.TryResolve(source,out _),"external_authoritative_owner_invalidated");current=true;
  Check(!binding.TryResolve(source,out _),"observed_old_owner_cannot_revive");
  using var errorBinding=new SourceActorGroundPlacement(map,parent,ground,Owner);throws=true;
  bool rejected=false;try{errorBinding.TryResolve(source,out _);}catch(IOException){rejected=true;}throws=false;
  Check(rejected&&!errorBinding.TryResolve(source,out _),"owner_exception_permanently_retires");
  using var exitBinding=new SourceActorGroundPlacement(map,parent,ground,Owner);RemoveChild(map);AddChild(map);
  Check(!exitBinding.TryResolve(source,out _),"map_exit_reentry_cannot_revive_without_query");
  using var parentBinding=new SourceActorGroundPlacement(map,parent,ground,Owner);RemoveChild(parent);AddChild(parent);
  Check(!parentBinding.TryResolve(source,out _),"parent_exit_reentry_cannot_revive_without_query");
  var other=new SubViewport();AddChild(other);var foreign=new Node3D();other.AddChild(foreign);
  rejected=false;try{using var invalid=new SourceActorGroundPlacement(map,foreign,ground,Owner);}catch(InvalidOperationException){rejected=true;}
  Check(rejected,"foreign_viewport_rejected");
  GD.Print($"SOURCE_SAMPLE x={source.X} y={source.Y} z={source.Z} colliderY={y}; owner predicate is a fixture, NOT TLS epoch proof");
 }
}

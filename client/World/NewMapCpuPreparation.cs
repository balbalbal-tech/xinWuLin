using System.Text.Json;
using Jianxia2.Shared;
namespace Jianxia2.Client.World;

// CPU-only construction boundary. The caller owns JSON documents and performs
// bundle/negotiated-identity validation before invoking this preparation.
// No Godot API, file access, nodes, textures, or current-world mutation.
internal sealed class NewMapCpuPreparation
{
 internal SourceGroundSampler Ground{get;}
 internal NavigationMesh Navigation{get;}
 internal float SpawnX{get;}
 internal float SpawnZ{get;}
 internal float[]? Bounds{get;}
 internal float[] Vertices{get;}
 internal int[] Indices{get;}
 private NewMapCpuPreparation(SourceGroundSampler ground,NavigationMesh navigation,float x,float z,float[]? bounds,float[] vertices,int[] indices)
 {Ground=ground;Navigation=navigation;SpawnX=x;SpawnZ=z;Bounds=bounds;Vertices=vertices;Indices=indices;}
 internal static NewMapCpuPreparation Prepare(JsonElement groundRoot,JsonElement nav)
 {
  var ground=SourceGroundSampler.FromJson(groundRoot);
  var navigation=NavigationMesh.FromJson(nav);
  if(!navigation.IsNative)throw new InvalidDataException("Expected native navigation sidecar");
  var spawn=nav.GetProperty("spawn");float x=spawn[0].GetSingle(),z=spawn[1].GetSingle();
  var bounds=nav.GetProperty("bounds");float[]? preparedBounds=bounds.GetArrayLength()==4?
   new[]{bounds[0].GetSingle(),bounds[1].GetSingle(),bounds[2].GetSingle(),bounds[3].GetSingle()}:null;
  var nv=nav.GetProperty("vertices");
  // Preserve the existing loader's paired-vertex consumption exactly.
  var vertices=new float[(nv.GetArrayLength()/2)*2];
  for(int i=0;i<vertices.Length;i++)vertices[i]=nv[i].GetSingle();
  var indices=nav.GetProperty("indices").EnumerateArray().Select(x=>x.GetInt32()).ToArray();
  return new(ground,navigation,x,z,preparedBounds,vertices,indices);
 }
}

using System.Text.Json;
namespace Jianxia2.Client.World;
// NEW per-load raw geometry reuse. Borrowed table must remain alive for this scope.
// No material, tint, Godot object, or cross-load identity is cached.
internal sealed class NewSourceMeshGeometryCache(JsonElement meshTable)
{
 internal const long MaximumRetainedBytes=16L*1024*1024;
 internal const int MaximumCachedMeshes=1024;
 private readonly Dictionary<string,NewSourceMeshGeometry> decoded=new(StringComparer.Ordinal);
 private long retainedBytes;
 internal NewSourceMeshGeometry Get(string id)
 {
  if(decoded.TryGetValue(id,out var existing))return existing;
  var mesh=meshTable.GetProperty(id);
  var vertices=Floats(mesh.GetProperty("vertices"));
  var uv=Floats(mesh.GetProperty("uv"));
  var indices=Integers(mesh.GetProperty("indices"));
  float[]? colors=mesh.TryGetProperty("colors",out var colorData)?Floats(colorData):null;
  var result=new NewSourceMeshGeometry(vertices,uv,indices,colors);
  long bytes=4L*(vertices.Length+(long)uv.Length+indices.Length+(colors?.Length??0));
  // Cache eligibility is NOT an admission policy. Empty/mismatched attributes,
  // nonfinite values or malformed triangles retain the original consumer path.
  // Over-budget geometry is decoded normally, never rejected or truncated.
  bool eligible=vertices.Length%3==0&&uv.Length%2==0&&uv.Length/2==vertices.Length/3&&
   (colors is null||colors.Length==0||colors.Length%4==0&&colors.Length/4==vertices.Length/3)&&
   vertices.All(float.IsFinite)&&uv.All(float.IsFinite)&&(colors is null||colors.All(float.IsFinite))&&
   indices.Length%3==0&&indices.All(i=>i>=0&&i<vertices.Length/3);
  if(eligible&&decoded.Count<MaximumCachedMeshes&&bytes<=MaximumRetainedBytes-retainedBytes){decoded.Add(id,result);retainedBytes+=bytes;}
  return result;
 }
 // Same Base64 and byte-copy semantics as the original consumer. Its sidecar
 // decoder already caps expanded JSON at 64 MiB; this cache adds no input gate.
 private static float[] Floats(JsonElement data)
 {var bytes=Convert.FromBase64String(data.GetString()!);var result=new float[bytes.Length/4];Buffer.BlockCopy(bytes,0,result,0,bytes.Length);return result;}
 private static int[] Integers(JsonElement data)
 {var bytes=Convert.FromBase64String(data.GetString()!);var result=new int[bytes.Length/4];Buffer.BlockCopy(bytes,0,result,0,bytes.Length);return result;}
}
internal sealed class NewSourceMeshGeometry(float[] vertices,float[] uv,int[] indices,float[]? colors)
{
 internal ReadOnlySpan<float> Vertices=>vertices;
 internal ReadOnlySpan<float> Uv=>uv;
 internal ReadOnlySpan<int> Indices=>indices;
 internal bool HasColors=>colors is not null;
 internal ReadOnlySpan<float> Colors=>colors;
}

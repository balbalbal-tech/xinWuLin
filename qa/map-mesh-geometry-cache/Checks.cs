using System.Text.Json;
using Jianxia2.Client.World;
void Check(bool value){if(!value)throw new Exception("raw_geometry_cache_check");}
string F(params float[] a){var b=new byte[a.Length*4];Buffer.BlockCopy(a,0,b,0,b.Length);return Convert.ToBase64String(b);}
string I(params int[] a){var b=new byte[a.Length*4];Buffer.BlockCopy(a,0,b,0,b.Length);return Convert.ToBase64String(b);}
Dictionary<string,object> Mesh(string uv,object? colors=null)=>colors is null?new(){["vertices"]=F(0,0,0,1,0,0,0,1,0),["uv"]=uv,["indices"]=I(0,1,2)}:new(){["vertices"]=F(0,0,0,1,0,0,0,1,0),["uv"]=uv,["indices"]=I(0,1,2),["colors"]=colors};
var rows=new Dictionary<string,object>();var uv=F(0,0,1,0,0,1);rows["shared"]=Mesh(uv);rows["emptyColors"]=Mesh(uv,"");rows["emptyUv"]=Mesh("");rows["badFinite"]=Mesh(uv);((Dictionary<string,object>)rows["badFinite"])["vertices"]=F(float.NaN,0,0,1,0,0,0,1,0);
for(int j=0;j<NewSourceMeshGeometryCache.MaximumCachedMeshes+1;j++)rows["limit"+j]=Mesh(uv);
using var doc=JsonDocument.Parse(JsonSerializer.Serialize(rows));var cache=new NewSourceMeshGeometryCache(doc.RootElement);
var a=cache.Get("shared");Check(ReferenceEquals(a,cache.Get("shared")));Check(a.Vertices.SequenceEqual(new float[]{0,0,0,1,0,0,0,1,0})&&a.Indices.SequenceEqual(new[]{0,1,2}));
Check(!a.HasColors&&cache.Get("emptyColors").HasColors&&cache.Get("emptyColors").Colors.Length==0);
var empty=cache.Get("emptyUv");Check(empty.Uv.Length==0&&!ReferenceEquals(empty,cache.Get("emptyUv")));
var nonfinite=cache.Get("badFinite");Check(float.IsNaN(nonfinite.Vertices[0])&&!ReferenceEquals(nonfinite,cache.Get("badFinite")));
for(int j=0;j<NewSourceMeshGeometryCache.MaximumCachedMeshes;j++)cache.Get("limit"+j);
Check(!ReferenceEquals(cache.Get("limit1024"),cache.Get("limit1024")));
var copied=a.Indices.ToArray();copied[0]=99;Check(a.Indices[0]==0);
Console.WriteLine("Raw geometry cache checks passed: reuse, original values, optional/empty colors, empty UV and nonfinite fallback, bounded entries, independent index copy. Constructed data, no Godot/performance measurement.");

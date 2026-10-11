using System.Numerics;
using System.Text.Json;
using Jianxia2.Client.SkillVisual.Blade;

var checks = new List<string>();
void Check(bool condition, string label)
{
    if (!condition) throw new InvalidOperationException(label);
    checks.Add(label); Console.WriteLine("PASS BLADE " + label);
}
static Vector3 V(JsonElement e) => new(e[0].GetSingle(), e[1].GetSingle(), e[2].GetSingle());
var g = new SourceBladeTrailGeometry();
Check(g.Vertices.Length == 90 && g.Uvs.Length == 90 && g.Indices.Length == 348, "original_90_vertices_348_indices");
for (int i = 0; i < 29; i++)
{
    int a = 3*i, b=3*(i+1);
    int[] expected=[b,b+1,a,b+1,a+1,a,b+1,b+2,a+1,b+2,a+2,a+1];
    Check(g.Indices.Slice(12*i,12).SequenceEqual(expected), "original_index_band_"+i);
}
for (int i = 0; i < 30; i++)
    Check(g.Uvs[3*i]==new Vector2(0,i/30f) && g.Uvs[3*i+1]==new Vector2(.5f,i/30f) &&
        g.Uvs[3*i+2]==new Vector2(1,i/30f), "original_uv_band_"+i);
Check(g.Uvs[^1].Y < 1, "source_endpoint_is_29_over_30");
Check(!g.Begin(0,Vector3.Zero,Vector3.UnitY), "zero_owner_rejected");
Check(!g.Begin(1,new(float.NaN,0,0),Vector3.UnitY), "nan_begin_rejected");
using var oracle=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"source-golden.json")));
float tolerance=oracle.RootElement.GetProperty("tolerance").GetSingle();
foreach (var frame in oracle.RootElement.GetProperty("frames").EnumerateArray())
{
    string label=frame.GetProperty("label").GetString()!;
    var a=V(frame.GetProperty("start")); var b=V(frame.GetProperty("end"));
    if (frame.GetProperty("stop").ValueKind != JsonValueKind.Null)
        Check(g.StopSmoothly(1,frame.GetProperty("stop").GetSingle()),label+"_stop");
    Check(frame.GetProperty("delta").ValueKind == JsonValueKind.Null ? g.Begin(1,a,b) :
        g.Advance(1,frame.GetProperty("delta").GetSingle(),a,b),label+"_accepted");
    Check(g.SnapshotCount==frame.GetProperty("snapshots").GetInt32() && g.RecordedSamples==frame.GetProperty("samples").GetInt32(),label+"_sampling");
    Check(MathF.Abs(g.Fade-frame.GetProperty("fade").GetSingle())<=tolerance,label+"_fade");
    var vertices=frame.GetProperty("vertices");
    for (int i=0;i<90;i++) Check(Vector3.Distance(g.Vertices[i],V(vertices[i]))<=tolerance,label+"_vertex_"+i);
}
Check(g.Active && g.Fade==0,"zero_fade_still_active");
Check(g.Advance(1,.001f,Vector3.Zero,Vector3.UnitY) && !g.Active,"negative_fade_retires");
Check(g.Vertices.ToArray().All(v=>v==Vector3.Zero),"retirement_clears_geometry");
Check(!g.Begin(1,Vector3.Zero,Vector3.UnitY),"retired_owner_cannot_replay");
Check(g.Begin(2,Vector3.Zero,Vector3.UnitY),"next_owner_begins");
var previous=g.Vertices.ToArray();
Check(!g.Advance(1,1,Vector3.One,Vector3.One*2) && !g.Retire(1) && !g.StopSmoothly(1,.1f),"old_callbacks_rejected");
Check(g.Active && g.Owner==2 && g.Vertices.SequenceEqual(previous),"old_callbacks_preserve_new_geometry");
Check(!g.Advance(2,float.PositiveInfinity,Vector3.Zero,Vector3.UnitY) && !g.Advance(2,-1,Vector3.Zero,Vector3.UnitY) &&
    !g.Advance(2,61,Vector3.Zero,Vector3.UnitY) && !g.Advance(2,0,new(1000001,0,0),Vector3.One),"bounded_delta_and_point_domain");
Check(!g.StopSmoothly(2,0) && !g.StopSmoothly(2,float.NaN),"invalid_fade_rejected");
Check(g.Begin(3,Vector3.One,Vector3.One),"zero_width_source_admitted");
Check(g.Vertices.ToArray().All(v=>v==Vector3.One),"zero_width_finite_collapsed_geometry");
Check(g.RecordedSamples==0 && g.SnapshotCount==2 && g.Fade==1,"new_owner_resets_history");
Check(!g.Begin(2,Vector3.Zero,Vector3.UnitY) && g.Owner==3,"older_begin_preserves_owner");
Check(g.Retire(3) && !g.Advance(3,0,Vector3.Zero,Vector3.UnitY),"retired_advance_fails_closed");
Console.WriteLine(JsonSerializer.Serialize(new {passed=true,checks=checks.Count,assertions=checks,
    scope="original-formula-geometry-and-NEW-owner-fences",unityExecution=false,godotExecution=false}));

using System.Numerics;
using System.Text.Json.Nodes;
using Jianxia2.Client.SkillVisual.Damo;
int checks = 0;
void Check(bool ok, string label) { if (!ok) throw new Exception("FAIL " + label); checks++; Console.WriteLine("PASS " + label); }
string root = args.Length == 1 ? args[0] : Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../../client/"));
byte[] bytes = File.ReadAllBytes(Path.Combine(root, DamoGoSourceData.Root + DamoGoSourceData.Profile));
var data = DamoGoSourceData.Parse(bytes);
Check(data.Vertices.Count == 72 && data.Indices.Count == 180 && data.Normals.Count == 72 && data.Uvs.Count == 72, "exact_closed_mesh_72_vertices_180_indices");
var json = JsonNode.Parse(bytes)!; var mesh = json["Mesh"]!; var originalIndices = mesh["Indices"]!.AsArray().Select(x => x!.GetValue<int>()).ToArray();
Check(Enumerable.Range(0,60).All(i => data.Indices[i*3] == originalIndices[i*3] && data.Indices[i*3+1] == originalIndices[i*3+2] && data.Indices[i*3+2] == originalIndices[i*3+1]), "reflection_reverses_each_original_triangle_only");
Check(data.Vertices[0].Z == -mesh["Vertices"]![0]![2]!.GetValue<float>() && data.Uvs[0].X == mesh["Vertices"]![0]![10]!.GetValue<float>(), "positions_reflected_original_uv_untouched");
Check(!DamoGoTimeline.SourceAllowsPosition(null) && !DamoGoTimeline.SourceAllowsPosition(Vector3.Zero), "missing_distinct_from_explicit_zero_both_source_suppressed");
Check(!DamoGoTimeline.SourceAllowsPosition(new Vector3(.000001f,0,0)) && DamoGoTimeline.SourceAllowsPosition(new Vector3(.00002f,0,0)), "Unity_approximate_zero_not_arbitrary_world_origin_rule");
Check(!DamoGoTimeline.SourceAllowsPosition(new Vector3(2.1474836E+09f,1,1)) && DamoGoTimeline.SourceAllowsPosition(new Vector3(MathF.BitDecrement(2.1474836E+09f),1,1)), "source_X_sentinel_boundary_exact_float");
Check(!DamoGoTimeline.SourceAllowsPosition(new Vector3(1,float.NaN,1)) && !DamoGoTimeline.SourceAllowsPosition(new Vector3(1,1,float.PositiveInfinity)), "nonfinite_visual_boundary_fails_closed");
var t = new DamoGoTimeline(); var target = new Vector3(3, .75f, -4);
Check(!t.Begin(0,target) && !t.Begin(1,null) && t.Begin(1,target) && t.CapturedPosition == new Vector3(3,.75f,4) && t.ParticleVisible, "actual_position_captured_and_reflected_once");
Check(!t.Begin(1,new Vector3(9,9,9)) && t.CapturedPosition == new Vector3(3,.75f,4), "duplicate_does_not_relocate_or_restart");
Check(data.ParticlePosition(t.CapturedPosition,0) == t.CapturedPosition + data.EmitterPosition, "source_time_zero_burst_at_emitter_offset");
var expected = t.CapturedPosition + data.EmitterPosition + Vector3.Transform(new Vector3(0,0,-.35f),data.EmitterRotation);
Check(Vector3.Distance(data.ParticlePosition(t.CapturedPosition,.1),expected)<1e-6, "original_local_velocity_transformed_by_emitter_rotation");
Check(Math.Abs(Quaternion.Dot(data.ParticleRotation(0),data.EmitterRotation)-1)<1e-6 && Math.Abs(Quaternion.Dot(data.ParticleRotation(.1),data.ParticleRotation(0)))<.999f, "local_angular_velocity_preserved_without_camera_billboard");
Check(!t.Advance(2,.1) && !t.Advance(1,double.NaN) && !t.Advance(1,-1) && t.Age==0, "wrong_owner_and_invalid_clock_do_not_mutate");
Check(t.Advance(1,Math.BitDecrement((double)DamoGoSourceData.ParticleLifetime)) && t.ParticleVisible, "visible_one_double_ULP_before_original_float_lifetime");
Check(t.Advance(1,(double)DamoGoSourceData.ParticleLifetime-t.Age) && !t.ParticleVisible && t.Active, "particle_dead_at_exact_float_lifetime_root_tail_preserved");
Check(t.Advance(1,1.5-t.Age) && !t.Active && t.Age==1.5, "root_retires_at_exact_original_EffectInstance_duration");
Check(!t.Begin(1,target) && t.Begin(2,target) && !t.Retire(1) && t.Active && t.Retire(2) && !t.Active, "replay_guard_and_matching_cancel_only");
t.Exit();Check(!t.Begin(3,target), "retired_scope_cannot_reactivate");
foreach (var field in new[]{"UnitySpellId","CasterType","BurstCount","SupportedLayers"})
{
 var bad=JsonNode.Parse(bytes)!;bad[field]=999;bool rejected=false;try{DamoGoSourceData.Parse(System.Text.Encoding.UTF8.GetBytes(bad.ToJsonString()));}catch(InvalidDataException){rejected=true;}Check(rejected,"wrong_profile_"+field+"_fails_closed");
}
Check(DamoGoSourceData.ParticleLifetime==.28f && DamoGoSourceData.EffectDuration==1.5f && DamoGoSourceData.AngularVelocity==-6.283185f, "source_float_timings_not_NEW_server_stage_durations");
byte[] second = File.ReadAllBytes(Path.Combine(root, DamoGoSourceData.Root + DamoGoTiaodai2SourceData.Profile));
DamoGoTiaodai2SourceData.Validate(second, data);
Check(DamoGoTiaodai2SourceData.BurstCount == 1, "second_closed_layer_one_original_particle_not_two");
Check(Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(File.ReadAllBytes(
    Path.Combine(root, DamoGoSourceData.Root + DamoGoTiaodai2SourceData.Texture)))).ToLowerInvariant() ==
    "6a1a10d3a98fad55655b90d42f731a4a3b53e836c628cdd4c0a96fa34f34fb49", "second_layer_exact_original_png_bytes");
foreach (var field in new[] { "Layer", "LayerFileId", "ParticleSystemFileId", "RendererFileId", "TransformFileId",
    "BaseProfile", "BaseProfileSha256", "MeshGuid", "MaterialGuid", "TextureGuid", "Texture" })
{
    var bad = JsonNode.Parse(second)!; bad[field] = "wrong";
    bool rejected = false;
    try { DamoGoTiaodai2SourceData.Validate(System.Text.Encoding.UTF8.GetBytes(bad.ToJsonString()), data); }
    catch (InvalidDataException) { rejected = true; }
    Check(rejected, "second_layer_wrong_" + field + "_fails_closed");
}
foreach (var field in new[] { "UnitySpellId", "BurstCount", "ParticleLifetime", "AngularVelocity" })
{
    var bad = JsonNode.Parse(second)!; bad[field] = 999;
    bool rejected = false;
    try { DamoGoTiaodai2SourceData.Validate(System.Text.Encoding.UTF8.GetBytes(bad.ToJsonString()), data); }
    catch (InvalidDataException) { rejected = true; }
    Check(rejected, "second_layer_wrong_" + field + "_fails_closed");
}
foreach (var field in new[] { "Position", "Rotation", "StartSize", "LocalVelocity" })
{
    var bad = JsonNode.Parse(second)!; bad[field]![0] = 999;
    bool rejected = false;
    try { DamoGoTiaodai2SourceData.Validate(System.Text.Encoding.UTF8.GetBytes(bad.ToJsonString()), data); }
    catch (InvalidDataException) { rejected = true; }
    Check(rejected, "second_layer_mismatched_" + field + "_cannot_reuse_first_layer_motion");
}
byte[] hexinBytes = File.ReadAllBytes(Path.Combine(root, DamoGoSourceData.Root + DamoGoHexinSourceData.Profile));
var hexin = DamoGoHexinSourceData.Parse(hexinBytes); var h1 = hexin.Layers[0]; var h2 = hexin.Layers[1];
Check(hexin.Layers.Count == 2 && h1.Name == "hexin1" && h2.Name == "hexin2", "two_closed_hexin_layers_in_original_order");
Check(h1.Vertices.Count == 114 && h1.Indices.Count == 540 && h2.Vertices.Count == 231 && h2.Indices.Count == 1200,
    "both_original_hexin_mesh_layouts_decode_without_stride_alias");
Check(h1.Delay == .4f && h1.Lifetime == .3f && h2.Delay == .35f && h2.Lifetime == .65f,
    "hexin_source_float_delays_and_lifetimes_not_server_stage_alias");
Check(h1.Position == new Vector3(0,.069f,.053f) && h2.Position == new Vector3(0,.065f,.061f) &&
    h1.Rotation == Quaternion.Normalize(new Quaternion(.258819f,0,0,.9659259f)) && h1.Rotation == h2.Rotation,
    "hexin_exact_fixed_source_emitter_positions_and_rotations");
foreach (var h in hexin.Layers)
{
    double begin = h.Delay, end = begin + h.Lifetime;
    Check(!h.IsVisible(Math.BitDecrement(begin)) && h.IsVisible(begin), h.Name + "_exact_delayed_burst_boundary");
    Check(h.IsVisible(Math.BitDecrement(end)) && !h.IsVisible(end), h.Name + "_exact_source_lifetime_boundary");
    Check(!h.IsVisible(double.NaN) && !h.IsVisible(double.PositiveInfinity) && !h.IsVisible(-1), h.Name + "_invalid_age_never_visible");
    Check(h.SizeAtAge(begin-1) == h.SizeAtAge(begin) && h.SizeAtAge(end+1) == h.SizeAtAge(end),
        h.Name + "_size_sampling_clamps_outside_particle_lifetime");
}
float Hermite(float p0,float p1,float m,float t) =>
    (2*t*t*t-3*t*t+1)*p0 + (t*t*t-2*t*t+t)*m + (-2*t*t*t+3*t*t)*p1 + (t*t*t-t*t)*m;
foreach (float age in new[]{0f,.25f,.5f,.75f,1f})
{
    var expected1 = new Vector3(Hermite(.5452909f,.50558233f,-.039708555f,age),
        Hermite(.53731626f,.50558233f,-.03173393f,age), 3*Hermite(.18023682f,1,.8197632f,age));
    var expected2 = new Vector3(.8f*Hermite(.67961156f,1,.32038844f,age),
        .8f*Hermite(.67961156f,.7565893f,.07697773f,age), 1.5f*Hermite(.2815506f,1,.7184494f,age));
    Check(Vector3.Distance(h1.SizeAtAge((double)h1.Delay + h1.Lifetime*age),expected1)<.000001f &&
        Vector3.Distance(h2.SizeAtAge((double)h2.Delay + h2.Lifetime*age),expected2)<.000001f,
        "exact_source_hermite_independent_axes_normalized_age_"+age);
}
Check(Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(File.ReadAllBytes(
    Path.Combine(root, DamoGoSourceData.Root + DamoGoHexinSourceData.Texture)))).ToLowerInvariant() ==
    "715b7ce27f1bdb1fb0eac7d249fe09809831e90c8498e75409e4b85e114b67eb", "hexin_exact_original_nonmatching_texture_filename");
Console.WriteLine($"FINALPASS {checks} Damo partial Go source checks; no Host or pixel parity claim");

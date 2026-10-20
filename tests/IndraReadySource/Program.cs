using System.Numerics;
using Jianxia2.Client.SkillVisual.Indra;

if (args.Length != 1) throw new ArgumentException("source-assets-directory");
string root = args[0]; int checks = 0;
void Check(bool value, string name) { if (!value) throw new Exception(name); checks++; Console.WriteLine("PASS INDRA_READY " + name); }
void Reject(Action action, string name) { bool ok = false; try { action(); } catch (InvalidDataException) { ok = true; } Check(ok, name); }
byte[] raw = File.ReadAllBytes(Path.Combine(root, IndraReadySourceData.Profile));
var data = IndraReadySourceData.Parse(raw);
Check(data.Vertices.Count == 15 && data.Indices.Count == 24 && data.Normals.Count == 15 && data.Uvs.Count == 15, "source15_vertices24_indices_lossless_bit_hash");
Check(data.Layers.Select(l => l.Name).SequenceEqual(new[] { "guangdai1", "guangdai2", "guangdai3", "guangdai4" }), "only_four_original_systems");
Check(IndraReadySourceData.ValidateTexture(File.ReadAllBytes(Path.Combine(root, IndraReadySourceData.Texture))), "exact_original_texture_bytes");
var bad = raw.ToArray(); bad[^3] ^= 1;
Reject(() => IndraReadySourceData.Parse(bad), "tampered_profile_fails_closed");
Reject(() => IndraReadySourceData.Parse([]), "empty_profile_fails_closed");
Check(!IndraReadySourceData.ValidateTexture([1, 2, 3]), "tampered_texture_fails_closed");
var a = new IndraReadyTimeline(); const uint seed = 51002008u;
Check(a.Begin(10, data, seed) && a.Active && a.Age == 0, "admitted_owner_starts_once");
Check(!a.Begin(10, data, seed) && !a.Begin(9, data, seed), "duplicate_and_stale_owner_rejected");
Check(a.Samples.Count == 8 && a.Samples.All(p => p.Visible), "four_burst2_systems_not_four_static_meshes");
var initial = a.Samples.ToArray();
for (int i = 0; i < 4; i++)
{
    var l = data.Layers[i]; var p0 = initial[i * 2]; var p1 = initial[i * 2 + 1];
    Check(p0.ShapePosition.X > 0 && p1.ShapePosition.X < 0 && Math.Abs(p0.ShapePosition.Y) < 1e-10 &&
        Math.Abs(p1.ShapePosition.Y) < 1e-10, "burstspread_opposite_arc_rays_" + i);
    Check(new[] { p0, p1 }.All(p => p.ShapePosition.Length() >= l.Radius * (1 - l.RadiusThickness) &&
        p.ShapePosition.Length() <= l.Radius && Math.Abs(p.InitialVelocity.Length() - .5f) < 1e-6f), "nonzero_annulus_cone_and_negative_speed_" + i);
}
Check(a.Advance(10, .5), "advance_half_second");
var half = a.Samples.ToArray();
double t = .5, v0 = .47573853, v1 = 1, slope0 = .7407728;
double hermite = ((2 * t * t * t - 3 * t * t + 1) * v0 + (t * t * t - 2 * t * t + t) * slope0
    + (-2 * t * t * t + 3 * t * t) * v1) * 1.5386134;
Check(half.All(p => Vector3.Distance(p.Size, new Vector3(2.5f, 2.5f, 1.8f) * (float)hermite) < 1e-6), "exact_hermite_source_size_no_linear_replacement");
Check(Enumerable.Range(0, 8).All(i => Vector3.Distance(half[i].Position,
    initial[i].Position + initial[i].InitialVelocity * .5f + new Vector3(0, 0, -.25f)) < 1e-6), "world_force_Z2_analytic_displacement_not_local_force");
Check(Enumerable.Range(0, 8).All(i => Math.Abs(Quaternion.Dot(initial[i].Rotation, half[i].Rotation)) < .001f), "source_minus2pi_angular_velocity_halfturn");
Check(!a.Advance(9, .5) && !a.Advance(10, double.NaN) && !a.Advance(10, -.01) && !a.Advance(10, 61) && a.Age == .5, "invalid_delta_or_owner_cannot_advance");
var b = new IndraReadyTimeline(); b.Begin(11, data, seed);
for (int i = 0; i < 50; i++) b.Advance(11, .01);
Check(b.Samples.Zip(half).All(p => Vector3.Distance(p.First.Position, p.Second.Position) < 1e-6 &&
    Vector3.Distance(p.First.Size, p.Second.Size) < 1e-6 && Math.Abs(Quaternion.Dot(p.First.Rotation, p.Second.Rotation)) > .999999f),
    "frame_partition_invariant_absolute_sampling");
Check(initial.All(p => p.Visible) && initial[0].Position != half[0].Position, "returned_snapshot_not_mutated_by_advance");
Check(a.Advance(10, .5) && a.Active && a.Age == 1 && a.Samples.All(p => !p.Visible), "source1s_particle_end_not_root_end");
Check(a.Advance(10, .499) && a.Active && a.Advance(10, .001) && !a.Active && a.Age == 1.5, "source1_5s_root_end_no197_fabrication");
Check(!a.Advance(10, 0) && a.Begin(12, data, seed) && a.Retire(12) && !a.Retire(12), "matching_cancel_is_terminal_and_idempotent");
Check(a.Samples.All(p => !p.Visible) && !a.Advance(12, .1), "canceled_particles_never_resurrect");
Check(a.Begin(13, data, seed), "higher_owner_can_start_new_cast");
a.Exit(); Check(!a.Begin(14, data, seed) && !a.Active, "scope_exit_permanent");
var c = new IndraReadyTimeline(); c.Begin(20, data, seed + 1);
Check(c.Samples[0].ShapePosition != initial[0].ShapePosition &&
    c.Samples.Select(p => p.Size).SequenceEqual(initial.Select(p => p.Size)), "named_NEW_seed_only_changes_bounded_shape_sample");
Console.WriteLine("FINALPASS INDRA_READY_SOURCE " + checks);

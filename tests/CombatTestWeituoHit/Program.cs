using System.Numerics;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.Client.SkillVisual;
using Jianxia2.Client.SkillVisual.Weituo;
using Definition = Jianxia2.Client.SkillVisual.Weituo.WeituoHitTimeline.Definition;
using Sample = Jianxia2.Client.SkillVisual.Weituo.WeituoHitTimeline.Sample;

// Pure tests link the actual production timeline, source parser and shared source curve.
// No Godot, protocol shim, gameplay receipt or source-parser stand-in is linked.
const string GoldenSha256 = "bb758a28da2f55e9ba2755725ffa33a71d954dc3d9cc204bc2f5fe73ac63ea49";
const string PrefabSha256 = "1aa80b3ddce79a0da44bab2e741d5584282ba7d5dbbdd4e6d07e61225e5bf649";
var checks = new List<string>();
void Check(bool value, string label)
{
    if (!value) throw new InvalidOperationException(label);
    checks.Add(label);
    Console.WriteLine("PASS WEITUO_HIT_PURE " + label);
}
bool Near(double a, double b, double tolerance = 1e-10) => Math.Abs(a - b) <= tolerance;
bool NearVector(Vector3 a, Vector3 b, float tolerance = 1e-6f) =>
    Near(a.X, b.X, tolerance) && Near(a.Y, b.Y, tolerance) && Near(a.Z, b.Z, tolerance);
Vector3 ReadVector(JsonElement e)
{
    var a = e.EnumerateArray().Select(v => v.GetSingle()).ToArray();
    if (a.Length != 3) throw new InvalidDataException("vector arity");
    return new Vector3(a[0], a[1], a[2]);
}
bool GoldenMatches(byte[] bytes) => Convert.ToHexString(SHA256.HashData(bytes)).Equals(GoldenSha256, StringComparison.OrdinalIgnoreCase);
bool SameSamples(IReadOnlyList<Sample> a, IReadOnlyList<Sample> b) => a.Count == b.Count &&
    a.Zip(b, (x, y) => x.Layer == y.Layer && x.Visible == y.Visible && x.BirthOrdinal == y.BirthOrdinal &&
        Near(x.BirthTime, y.BirthTime) && Near(x.ParticleAge, y.ParticleAge) &&
        NearVector(x.ShapePosition, y.ShapePosition, 1e-8f) && NearVector(x.RotationRadians, y.RotationRadians)).All(v => v);

var goldenBytes = File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, "source-golden.json"));
Check(GoldenMatches(goldenBytes), "golden_sha256_bound");
using var document = JsonDocument.Parse(goldenBytes);
var golden = document.RootElement;
var source = golden.GetProperty("source");
uint seed = golden.GetProperty("previewSeed").GetUInt32();
Check(source.GetProperty("sha256").GetString() == PrefabSha256 && source.GetProperty("bytes").GetInt32() == 424577 &&
    source.GetProperty("path").GetString() == "combat-test-unarmed-next-source-20261011/original/Assets/AssetUse/Effect/sfx_sl_skr3008_hit.prefab" &&
    source.GetProperty("rootDuration").GetDouble() == 1.5, "original_prefab_identity_and_root");
var defs = golden.GetProperty("definitions").EnumerateArray().Select(d => new Definition(
    d.GetProperty("delay").GetDouble(), d.GetProperty("duration").GetDouble(), d.GetProperty("lifetime").GetDouble(),
    d.GetProperty("capacity").GetInt32(), d.GetProperty("rate").GetDouble(), d.GetProperty("burstCount").GetInt32(),
    ReadVector(d.GetProperty("startRotationRadians")), ReadVector(d.GetProperty("angularVelocityRadians")),
    d.GetProperty("sourceSeed").GetUInt32(), d.GetProperty("autoRandomSeed").GetBoolean(),
    d.GetProperty("radius").GetDouble(), d.GetProperty("radiusThickness").GetDouble(), d.GetProperty("arcMode").GetInt32())).ToArray();
var sourceLayers = golden.GetProperty("sourceLayers").EnumerateArray().ToArray();
Check(golden.GetProperty("schemaVersion").GetInt32() == 1 && defs.Length == 8 && sourceLayers.Length == 8, "pure_schema_eight_layers");
long[] ids = [198863537429660835, 198359110796616296, 198860930525879419, 198761959182995373, 198211401186204244, 198930656075398758, 198893488090006317, 198903588609146644];
double[] durations = [5, 5, 5, 5, .3, .3, .4, .4];
double[] lifetimes = [5, .1, .1, .1, .1, .1, .3, .25];
Vector3[] starts = [Vector3.Zero, new(0, 0, -.9075712f), new(0, 0, -.9075712f), new(0, 0, -.9075712f),
    new(0, 1.5166911f, -.514174f), new(8.607964f, -2.5603979f, 9.789552f),
    new(0, 1.5166911f, -.514174f), new(8.609011f, -2.5603979f, 9.789552f)];
for (int i = 0; i < 8; i++)
{
    var d = defs[i]; var s = sourceLayers[i]; bool rotating = i is >= 1 and <= 3;
    Check(long.Parse(s.GetProperty("particleFileId").GetString()!) == ids[i] && s.GetProperty("layer").GetInt32() == i &&
        !s.GetProperty("looping").GetBoolean() && d.Delay == (i < 4 ? 0 : .05) && d.Duration == durations[i] &&
        d.Lifetime == lifetimes[i] && d.Capacity == (i == 0 ? 0 : 1) && d.Rate == (i == 0 ? 10 : i < 4 ? 0 : 30) &&
        d.BurstCount == (i == 0 ? 0 : 1) && d.StartRotationRadians == starts[i] &&
        d.AngularVelocityRadians == (rotating ? new Vector3(0, 0, -6.046519f) : Vector3.Zero) &&
        d.SourceSeed == (i < 4 ? 0u : 613373832u) && d.AutoRandomSeed == (i < 4) &&
        d.Radius == (i == 0 ? 1 : i < 4 ? .0001 : .06) && d.RadiusThickness == (rotating ? .9 : 1) &&
        d.ArcMode == (rotating ? 3 : 0), "original_layer_" + i);
}
Check(sourceLayers.Skip(1).Take(3).All(s => s.GetProperty("rotationEnabled").GetBoolean() &&
    s.GetProperty("rotationSeparateAxes").GetBoolean() && ReadVector(s.GetProperty("rawAngularVelocity")) == new Vector3(0, 0, -6.046519f)), "source_three_z_rotating_separate_axes");
Check(defs.Skip(4).All(d => d.Rate == 30 && !d.AutoRandomSeed && d.SourceSeed == 613373832) &&
    sourceLayers.Skip(4).All(s => !s.GetProperty("rotationEnabled").GetBoolean()), "source_four_fixedseed_rate30_layers");
Check(defs.Skip(1).All(d => d.BurstCount == 1 && d.Capacity == 1) && sourceLayers.Skip(1).All(s => s.GetProperty("burstCountSerialized").GetInt32() == 1), "source_all_seven_one_burst");
Check(sourceLayers.Skip(1).All(s => s.GetProperty("shapeType").GetInt32() == 4 && s.GetProperty("shapePlacementMode").GetInt32() == 0 &&
    s.GetProperty("shapeAlignToDirection").GetInt32() == 0 && s.GetProperty("speed").GetDouble() == 0) &&
    defs.Skip(1).Take(3).All(d => d.RadiusThickness == .9 && d.ArcMode == 3) && defs.Skip(4).All(d => d.RadiusThickness == 1 && d.ArcMode == 0), "source_radius_thickness_arc_provenance");
Check(WeituoHitTimeline.LayerCount == 8 && WeituoHitTimeline.RootDuration == 1.5 && WeituoHitTimeline.MaximumDelta == 60 &&
    WeituoHitTimeline.MaximumRateEventsPerLayer == 4096 && WeituoHitTimeline.TimeTolerance == 1e-12, "production_clock_constants");
var changedGolden = goldenBytes.ToArray(); changedGolden[changedGolden.Length / 2] ^= 1;
Check(!GoldenMatches(changedGolden), "golden_tamper_detected");

WeituoHitTimeline At(double time, Definition[]? definitions = null, uint? previewSeed = null)
{
    var t = new WeituoHitTimeline();
    if (!t.Begin(1, definitions ?? defs, previewSeed ?? seed) || !t.Advance(1, time))
        throw new InvalidOperationException("test clock setup failed");
    return t;
}
Definition[] Change(int index, Definition value)
{
    var result = defs.ToArray(); result[index] = value; return result;
}
var clock = new WeituoHitTimeline();
Check(clock.Owner == 0 && clock.Age == 0 && !clock.Active && clock.Samples.Count == 0, "cold_clock_empty");
Check(!clock.Begin(0, defs, seed) && !clock.Begin(-1, defs, seed), "nonpositive_owner_rejected");
Check(clock.Begin(1, defs, seed) && clock.Active && clock.Samples.Count == 8 &&
    clock.Samples.Count(s => s.Visible) == 3 && clock.Samples.Skip(1).Take(3).All(s => s.Visible && s.BirthOrdinal == 0 && s.ParticleAge == 0), "first_owner_starts_three_bursts");
var first = clock.Samples;
Check(clock.Advance(1, 0) && SameSamples(first, clock.Samples), "zero_delta_is_stable");
Check(clock.Advance(1, .05) && clock.Samples.Skip(1).All(s => s.Visible) && clock.Samples.Skip(4).All(s => s.BirthOrdinal == 0 && s.ParticleAge == 0), "delayed_four_birth_at_point05");
Check(clock.Advance(1, .05) && clock.Samples.Skip(1).Take(3).All(s => !s.Visible), "first_three_die_at_point1");
Check(At(7.0 / 60).Samples.Skip(4).All(s => s.BirthOrdinal == 0 && Near(s.BirthTime, .05)), "rate_full_slot_events_dropped");
Check(At(.15).Samples.Skip(4).Take(2).All(s => s.Visible && s.BirthOrdinal == 3 && Near(s.BirthTime, .15) && Near(s.ParticleAge, 0)), "rate_expiry_before_refill_point15");
Check(At(.25).Samples.Skip(4).Take(2).All(s => s.Visible && s.BirthOrdinal == 6 && Near(s.BirthTime, .25)), "rate_third_birth_point25");
Check(At(.35).Samples.Skip(4).Take(2).All(s => !s.Visible) && At(.4).Samples.Skip(4).Take(2).All(s => !s.Visible), "short_rate_duration_endpoint_excluded");
Check(At(.35).Samples[6] is { Visible: true, BirthOrdinal: 9 } && Near(At(.35).Samples[6].ParticleAge, 0), "long_rate_refill_point35");
Check(!At(.3).Samples[7].Visible && !At(.316).Samples[7].Visible, "quarter_life_gap_before_next_rate");
Check(At(19.0 / 60).Samples[7] is { Visible: true, BirthOrdinal: 8 } && Near(At(19.0 / 60).Samples[7].ParticleAge, 0), "quarter_life_refill_ordinal8");
Check(!At(.65).Samples.Any(s => s.Visible), "last_particle_dies_point65");
Check(At(.9).Active && !At(.9).Samples.Any(s => s.Visible), "root_stays_active_after_particles");
Check(clock.Advance(1, 1.4) && !clock.Active && clock.Age == 1.5 && clock.Samples.All(s => !s.Visible), "root_retires_at_point1point5");
Check(!clock.Advance(1, 0) && !clock.Retire(1) && !clock.Begin(1, defs, seed), "completed_owner_cannot_resurrect");
Check(clock.Begin(2, defs, seed) && clock.Advance(2, .2) && clock.Begin(3, defs, seed) && clock.Age == 0, "new_owner_preempts");
Check(!clock.Advance(2, .1) && !clock.Retire(2) && !clock.Begin(2, defs, seed) && clock.Owner == 3 && clock.Active && clock.Age == 0, "old_owner_no_mutation");
Check(clock.Retire(3) && !clock.Active && !clock.Begin(3, defs, seed) && clock.Begin(4, defs, seed), "retire_preserves_highwater");
clock.Exit();
Check(!clock.Begin(5, defs, seed) && !clock.Advance(4, 0) && !clock.Retire(4) && clock.Samples.Count == 8 && clock.Samples.All(s => !s.Visible), "exit_permanently_closed");
var maxOwner = new WeituoHitTimeline();
Check(maxOwner.Begin(long.MaxValue, defs, seed) && maxOwner.Retire(long.MaxValue) && !maxOwner.Begin(long.MaxValue, defs, seed) && !maxOwner.Begin(long.MinValue, defs, seed), "max_owner_never_wraps");
var invalid = At(.05);
Check(new[] { double.NaN, double.PositiveInfinity, double.NegativeInfinity, -.1, 60.00001 }.All(d => !invalid.Advance(1, d)) && invalid.Age == .05 && invalid.Active, "invalid_deltas_no_mutation");
bool Reject(Definition[]? d) => !invalid.Begin(2, d, seed) && invalid.Owner == 1 && invalid.Age == .05 && invalid.Active;
var nullEntry = defs.ToArray(); nullEntry[3] = null!;
Check(Reject(null) && Reject(defs.Take(7).ToArray()) && Reject(defs.Concat([defs[7]]).ToArray()) && Reject(nullEntry) &&
    Reject(Change(0, defs[0] with { Capacity = 1 })) && Reject(Change(4, defs[4] with { Capacity = 0 })) && Reject(Change(4, defs[4] with { Capacity = 2 })), "invalid_definitions_null_count_and_caps");
Definition[] badValues = [
    defs[4] with { Delay = double.NaN }, defs[4] with { Delay = -1 }, defs[4] with { Delay = 61 },
    defs[4] with { Duration = double.PositiveInfinity }, defs[4] with { Duration = 0 }, defs[4] with { Duration = 61 },
    defs[4] with { Lifetime = double.NaN }, defs[4] with { Lifetime = 0 }, defs[4] with { Lifetime = 61 },
    defs[4] with { Rate = double.NaN }, defs[4] with { Rate = -1 }, defs[4] with { Rate = double.PositiveInfinity },
    defs[4] with { BurstCount = -1 }, defs[4] with { BurstCount = 2 },
    defs[4] with { Radius = double.NaN }, defs[4] with { Radius = -1 }, defs[4] with { Radius = double.MaxValue },
    defs[4] with { RadiusThickness = double.NaN }, defs[4] with { RadiusThickness = -.1 }, defs[4] with { RadiusThickness = 1.1 },
    defs[4] with { ArcMode = 1 }, defs[4] with { ArcMode = 2 },
    defs[4] with { StartRotationRadians = new Vector3(float.NaN, 0, 0) },
    defs[4] with { AngularVelocityRadians = new Vector3(0, float.PositiveInfinity, 0) }];
Check(badValues.All(d => Reject(Change(4, d))) && Reject(Change(0, defs[0] with { BurstCount = 1 })), "invalid_definitions_nonfinite_and_ranges");
Check(Reject(Change(4, defs[4] with { StartRotationRadians = new Vector3(float.MaxValue, 0, 0), AngularVelocityRadians = new Vector3(float.MaxValue, 0, 0) })), "invalid_definitions_rotation_overflow");
Check(Reject(Change(4, defs[4] with { Rate = 1_000_000 })) && Reject(Change(4, defs[4] with { Rate = double.MaxValue })), "invalid_definition_event_budget");
Check(invalid.Begin(2, defs, seed) && invalid.Owner == 2 && invalid.Age == 0, "invalid_begin_does_not_consume_owner");
int enumerated = 0;
IEnumerable<Definition> Endless()
{
    while (true) { int index = Math.Min(enumerated, 7); enumerated++; yield return defs[index]; }
}
Check(!invalid.Begin(3, Endless(), seed) && enumerated == 9 && invalid.Owner == 2, "enumeration_ninth_element_bound");
var mutableDefinitions = defs.ToArray(); var snapshotClock = At(0, mutableDefinitions);
mutableDefinitions[1] = mutableDefinitions[1] with { StartRotationRadians = Vector3.One };
Check(snapshotClock.Advance(1, .025) && Near(snapshotClock.Samples[1].RotationRadians.Z, (double)starts[1].Z + (double)(-6.046519f) * .025, 1e-7) && snapshotClock.Samples[1].RotationRadians.X == 0, "definition_snapshot_immutable");
var oldSamples = snapshotClock.Samples; var oldCopy = oldSamples.ToArray(); bool immutable = false;
try { ((IList<Sample>)oldSamples)[1] = default; } catch (NotSupportedException) { immutable = true; }
snapshotClock.Advance(1, .025);
Check(immutable && SameSamples(oldSamples, oldCopy) && !SameSamples(oldSamples, snapshotClock.Samples), "sample_snapshot_immutable");
var coldExit = new WeituoHitTimeline(); coldExit.Exit(); snapshotClock.Retire(1);
Check(coldExit.Samples.Count == 0 && !coldExit.Begin(1, defs, seed) && snapshotClock.Samples.Count == 8 && snapshotClock.Samples.All(s => !s.Visible), "empty_and_inactive_samples_bounded");
var rateOnly = Change(4, defs[4] with { BurstCount = 0 });
Check(!At(.05, rateOnly).Samples[4].Visible && !At(.083, rateOnly).Samples[4].Visible && At(.05 + 1.0 / 30, rateOnly).Samples[4] is { Visible: true, BirthOrdinal: 1 }, "no_burst_first_rate_at_delay_plus_interval");
var endpoint = Change(4, defs[4] with { Delay = 0, BurstCount = 0, Duration = .1, Lifetime = .01 });
Check(At(2.0 / 30, endpoint).Samples[4] is { Visible: true, BirthOrdinal: 2 } && !At(.1, endpoint).Samples[4].Visible && !At(.11, endpoint).Samples[4].Visible, "rate_duration_exact_endpoint_excluded");
var spinningRebirth = Change(4, defs[4] with { StartRotationRadians = new Vector3(4, 5, 6), AngularVelocityRadians = new Vector3(1, 2, -3) });
var reborn = At(.175, spinningRebirth).Samples[4];
Check(reborn.BirthOrdinal == 3 && Near(reborn.ParticleAge, .025) && NearVector(reborn.RotationRadians, new Vector3(4.025f, 5.05f, 5.925f)), "rotation_uses_particle_age_after_rebirth");
Check(At(3).Age == 1.5 && !At(3).Active && At(3).Samples.All(s => !s.Visible), "root_clamps_large_step");
Check(At(60).Age == 1.5 && !At(60).Active, "maximum_delta_accepted");

int frameIndex = 0;
var observedBirths = Enumerable.Range(0, 8).Select(_ => new HashSet<int>()).ToArray();
foreach (var frame in golden.GetProperty("frames").EnumerateArray())
{
    double time = frame.GetProperty("time").GetDouble();
    var actual = At(time).Samples;
    var expected = frame.GetProperty("samples").EnumerateArray().Select(s => new Sample(
        s.GetProperty("layer").GetInt32(), s.GetProperty("visible").GetBoolean(), s.GetProperty("birthOrdinal").GetInt32(),
        s.GetProperty("birthTime").GetDouble(), s.GetProperty("particleAge").GetDouble(),
        ReadVector(s.GetProperty("shapePosition")), ReadVector(s.GetProperty("rotationRadians")))).ToArray();
    Check(SameSamples(actual, expected), "golden_frame_" + frameIndex.ToString("D2"));
    foreach (var sample in actual.Where(s => s.Visible)) observedBirths[sample.Layer].Add(sample.BirthOrdinal);
    frameIndex++;
}
var accepted = golden.GetProperty("newCompatibility").GetProperty("acceptedBirths").EnumerateArray().ToArray();
Check(frameIndex == 28 && observedBirths.Select((set, i) => set.SetEquals(accepted[i].EnumerateArray().Select(e => e.GetProperty("ordinal").GetInt32()))).All(v => v), "golden_all_source_layers_and_births");
double[] partitionTimes = [.05, .1, .15, .25, .3, 19.0 / 60, .35, .65, 1.5];
for (int i = 0; i < partitionTimes.Length; i++)
{
    var whole = At(partitionTimes[i]); var split = At(0);
    for (int frame = 0; frame < 37; frame++)
        if (!split.Advance(1, partitionTimes[i] / 37)) throw new InvalidOperationException("partition unexpectedly completed early");
    Check(Near(whole.Age, split.Age) && whole.Active == split.Active && SameSamples(whole.Samples, split.Samples), "frame_partition_source_" + i);
}
var replay = At(.075); var replaySamples = replay.Samples;
Check(replay.Retire(1) && replay.Begin(2, defs, seed) && replay.Advance(2, .075) && SameSamples(replaySamples, replay.Samples) &&
    SameSamples(At(0).Samples, At(0).Samples), "zero_time_and_replay_same_seed");
var seedA = At(.075, previewSeed: 10).Samples; var seedB = At(.075, previewSeed: 11).Samples;
Check(Enumerable.Range(1, 3).All(i => seedA[i].ShapePosition != seedB[i].ShapePosition) &&
    Enumerable.Range(4, 4).All(i => seedA[i].ShapePosition == seedB[i].ShapePosition), "auto_seed_changes_only_auto_layers");
Check(SameSamples(At(.4, previewSeed: 10).Samples, At(.4, previewSeed: 11).Samples), "fixed_seed_ignores_preview_seed");
Check(At(.075).Samples.Skip(1).Select(s => s.ShapePosition).Distinct().Count() == 7, "layer_streams_independent");
var changedSourceSeed = Change(4, defs[4] with { SourceSeed = 613373833 });
Check(At(.075, changedSourceSeed).Samples[4].ShapePosition != At(.075).Samples[4].ShapePosition &&
    At(.075, changedSourceSeed).Samples[5].ShapePosition == At(.075).Samples[5].ShapePosition, "source_seed_changes_fixed_layers");
bool allBounded = true; double[] normalizedSquares = new double[8];
for (uint s = 0; s < 1024; s++)
{
    // Controlled seed sweep tests the declared NEW sampler, not Unity's random output.
    var swept = defs.Select(d => d.AutoRandomSeed ? d : d with { SourceSeed = s }).ToArray();
    foreach (var sample in At(.075, swept, s).Samples.Skip(1))
    {
        var d = defs[sample.Layer]; var p = sample.ShapePosition;
        double squared = (double)p.X * p.X + (double)p.Y * p.Y;
        double inner = d.Radius * (1 - d.RadiusThickness);
        allBounded &= sample.Visible && float.IsFinite(p.X) && float.IsFinite(p.Y) && p.Z == 0 &&
            squared >= inner * inner - 1e-13 && squared <= d.Radius * d.Radius + 1e-10;
        normalizedSquares[sample.Layer] += squared / (d.Radius * d.Radius);
    }
}
Check(allBounded, "shape_bounds_all_seven_1024seeds");
Check(Enumerable.Range(1, 7).All(i => Near(normalizedSquares[i] / 1024, (1 + Math.Pow(1 - defs[i].RadiusThickness, 2)) / 2, .05)), "annulus_area_distribution_mean");
bool boundedSamples = true; var sampled = At(0);
for (int frame = 0; frame <= 1500; frame++)
{
    if (frame > 0 && !sampled.Advance(1, .001)) throw new InvalidOperationException("bounded sample clock completed early");
    boundedSamples &= sampled.Samples.Count == 8 && !sampled.Samples[0].Visible && sampled.Samples.Count(s => s.Visible) <= 7 &&
        sampled.Samples.Select((s, i) => s.Layer == i && (!s.Visible || (s.ParticleAge >= 0 && s.ParticleAge < defs[i].Lifetime &&
        float.IsFinite(s.RotationRadians.X) && float.IsFinite(s.RotationRadians.Y) && float.IsFinite(s.RotationRadians.Z)))).All(v => v);
}
Check(boundedSamples && !sampled.Active && sampled.Age == 1.5, "sampling_bound_over_1501_frames");
Check(WeituoHitTimeline.RandomPolicy == golden.GetProperty("newCompatibility").GetProperty("randomPolicy").GetString() &&
    WeituoHitTimeline.RandomPolicy == "NEW-preview-hash-annulus-v1" && !golden.GetProperty("newCompatibility").GetProperty("unityRandomEquivalence").GetBoolean(), "new_random_policy_declared");
// Regression for the first native failure: exercise the real production parser before
// a new full Client build can reach Godot. Retain original weighted fields; never pad.
var parserOracle = golden.GetProperty("parserRegression");
var profileBytes = File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, "weituo-hit-source.json"));
Check(profileBytes.Length == parserOracle.GetProperty("sourceProfileBytes").GetInt32() &&
    Convert.ToHexString(SHA256.HashData(profileBytes)).Equals(parserOracle.GetProperty("sourceProfileSha256").GetString(), StringComparison.OrdinalIgnoreCase) &&
    WeituoHitSourceData.ProfileSha256 == parserOracle.GetProperty("sourceProfileSha256").GetString(), "parser_profile_bytes_and_sha256");
var parsedProfile = WeituoHitSourceData.Parse(profileBytes);
Check(parsedProfile.Layers.Count == 8 && parsedProfile.Layers[0].Size is null &&
    parsedProfile.Layers.Skip(1).All(l => l.Size is not null && l.Clock.Capacity == 1) &&
    parsedProfile.Materials.Count == 3 && parsedProfile.Textures.Count == 3, "parser_actual_source_data_complete_layers");
Check(parsedProfile.Meshes.Select(m => (m.Vertices.Length, m.Indices.Length)).SequenceEqual(new[] { (16, 39), (24, 36), (66, 66) }), "parser_original_three_mesh_shapes");
Check(parsedProfile.Layers.Skip(1).Select(l => l.StartSize).SequenceEqual(new[] {
    new Vector3(.55f), new Vector3(.55f), new Vector3(.55f), new Vector3(.52f),
    new Vector3(1.63f, 1.63f, 2.6f), new Vector3(.52f), new Vector3(1.63f, 1.63f, 2.6f) }), "parser_effective_size3d_gate");
using var profileDocument = JsonDocument.Parse(profileBytes);
var rawLayers = profileDocument.RootElement.GetProperty("Layers");
foreach (var layerOracle in parserOracle.GetProperty("layers").EnumerateArray())
{
    int layer = layerOracle.GetProperty("layer").GetInt32();
    var raw = rawLayers[layer]; var sourceCurve = raw.GetProperty("SizeCurve");
    int keyIndex = 0;
    foreach (var expectedKey in layerOracle.GetProperty("keys").EnumerateArray())
    {
        var actualKey = sourceCurve.GetProperty("Keys")[keyIndex];
        Check(actualKey.GetArrayLength() == 7 && expectedKey.GetArrayLength() == 7 &&
            actualKey.EnumerateArray().Select(x => x.GetDouble()).SequenceEqual(expectedKey.EnumerateArray().Select(x => x.GetDouble())) &&
            raw.GetProperty("Id").GetString() == layerOracle.GetProperty("particleFileId").GetString() &&
            sourceCurve.GetProperty("Multiplier").GetDouble() == layerOracle.GetProperty("multiplier").GetDouble(),
            "parser_original_key_layer_" + layer + "_key_" + keyIndex);
        keyIndex++;
    }
    Check(keyIndex == 2 && layerOracle.GetProperty("samples").GetArrayLength() == 9 &&
        layerOracle.GetProperty("samples").EnumerateArray().All(point =>
            Near(parsedProfile.Layers[layer].Size!.Sample(point.GetProperty("time").GetDouble()), point.GetProperty("value").GetDouble(), 1e-10)),
        "parser_independent_hermite_nine_samples_layer_" + layer);
}
bool Rejects<T>(Action action) where T : Exception
{
    try { action(); return false; } catch (T) { return true; }
}
var whitespaceProfile = System.Text.Encoding.UTF8.GetBytes("\n" + System.Text.Encoding.UTF8.GetString(profileBytes) + "\n");
Check(WeituoHitSourceData.Parse(whitespaceProfile).Layers.Count == parsedProfile.Layers.Count, "parser_valid_profile_whitespace_allowed");
var alteredProfile = JsonNode.Parse(profileBytes)!.AsObject(); alteredProfile["Version"] = 2;
Check(Rejects<InvalidDataException>(() => WeituoHitSourceData.Parse(System.Text.Encoding.UTF8.GetBytes(alteredProfile.ToJsonString()))), "parser_profile_schema_version_rejected");
var firstSourceCurve = rawLayers[1].GetProperty("SizeCurve");
UnitySourceCurve AlteredCurve(int? truncate = null, int? column = null, JsonNode? replacement = null)
{
    var node = JsonNode.Parse(firstSourceCurve.GetRawText())!.AsObject();
    var first = node["Keys"]!.AsArray()[0]!.AsArray();
    if (truncate is int count) while (first.Count > count) first.RemoveAt(first.Count - 1);
    if (column is int index) first[index] = replacement;
    using var changed = JsonDocument.Parse(node.ToJsonString());
    return UnitySourceCurve.Read(changed.RootElement);
}
foreach (int columns in new[] { 4, 5, 6 })
    Check(Rejects<IndexOutOfRangeException>(() => AlteredCurve(truncate: columns)), "parser_missing_key_column_count_" + columns + "_rejected");
Check(Rejects<InvalidDataException>(() => AlteredCurve(column: 4, replacement: -1)), "parser_invalid_weighted_mode_negative_rejected");
Check(Rejects<InvalidDataException>(() => AlteredCurve(column: 4, replacement: 4)), "parser_invalid_weighted_mode_four_rejected");
Check(Rejects<InvalidDataException>(() => AlteredCurve(column: 5, replacement: -.01)), "parser_invalid_in_weight_negative_rejected");
Check(Rejects<InvalidDataException>(() => AlteredCurve(column: 5, replacement: 1.01)), "parser_invalid_in_weight_above_one_rejected");
Check(Rejects<InvalidDataException>(() => AlteredCurve(column: 6, replacement: -.01)), "parser_invalid_out_weight_negative_rejected");
Check(Rejects<InvalidDataException>(() => AlteredCurve(column: 6, replacement: 1.01)), "parser_invalid_out_weight_above_one_rejected");
double originalMid = parsedProfile.Layers[1].Size!.Sample(.5);
Check(Near(AlteredCurve(column: 6, replacement: 1).Sample(.5), originalMid, 1e-12) &&
    Math.Abs(AlteredCurve(column: 4, replacement: 3).Sample(.5) - originalMid) > 1e-5,
    "parser_weight_mode_controls_retained_weights");

var contract = golden.GetProperty("assertionContract").EnumerateArray().Select(e => e.GetString()).ToArray();
Check(checks.Concat(["ordered_assertion_contract"]).SequenceEqual(contract), "ordered_assertion_contract");
Console.WriteLine("WEITUO_HIT_PURE_RESULT " + JsonSerializer.Serialize(new {
    passed = true, checks = checks.Count, assertions = checks,
    scope = "GS38_actual_source_parser_curve_and_NEW_timeline_no_Godot_gameplay_or_receipts"
}));

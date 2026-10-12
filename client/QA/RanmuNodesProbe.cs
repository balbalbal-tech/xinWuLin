using Godot;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual;
using Jianxia2.Client.SkillVisual.Zhanmo;
using Jianxia2.Client.SkillVisual.Ranmu;

namespace Jianxia2.Client.QA;

// Candidate component acceptance, not a substitute for the required live wild-map run.
// Synthetic receipts stay inside RanmuReceiptChecks and never become network evidence.
public partial class RanmuNodesProbe : Node3D
{
    private readonly List<string> _checks = [];
    private readonly List<object> _observations = [];
    private void Check(bool value, string label)
    { if (!value) throw new InvalidDataException("ranmu_probe:" + label); _checks.Add(label); GD.Print("PASS RANMU " + label); }
    private void Rejects(Action action, string label)
    {
        bool rejected = false;
        try { action(); } catch (Exception e) when (e is InvalidDataException or JsonException or ArgumentException) { rejected = true; }
        Check(rejected, label);
    }
    private static IEnumerable<Node> Nodes(Node n)
    { yield return n; foreach (Node c in n.GetChildren()) foreach (Node d in Nodes(c)) yield return d; }
    private ActorView Actor(Node3D root, uint id, string model)
    { var a = new ActorView(); root.AddChild(a); a.Initialize(id, "", model, Colors.White, true); a.UpdateState(Vector3.Zero, false, false, true); return a; }
    private void Profiles()
    {
        byte[] bytes = AssetFile.Read(ProjectSettings.GlobalizePath("res://"), RanmuPresentationProfile.ProfilePath, CancellationToken.None, 1_500_000);
        var data = RanmuPresentationProfile.Parse(bytes);
        Check(data.IsRanmu && data.ClipName == "skill_sl_1009_m1" && data.AppearanceId == 1011 && data.Tracks.Count == 123, "exact_male_123_tracks");
        Check(data.SourceKeyExtent == 1.0333334 && data.PlaybackDurationSeconds == 1.0333334 &&
            data.OriginalClipSettings.GetProperty("m_StopTime").GetDouble() == 1, "full_tail_and_serialized_stop_are_separate");
        Check(data.Tracks.Any(t => t.Original.GetProperty("Keys").EnumerateArray().Any(k => k[0].GetDouble() > 1)), "tail_keys_not_discarded");
        foreach (var track in data.Tracks)
        {
            var last = track.Original.GetProperty("Keys").EnumerateArray().Last();
            for (int i = 0; i < track.Components.Length; i++)
                Check(Math.Abs(track.Components[i].Sample(data.SourceKeyExtent) - last[1][i].GetDouble()) < 1e-9,
                    "tail_scalar_" + track.BoneName + "_" + track.Kind + "_" + i);
        }
        void Mutate(Action<JsonNode> change, string label)
        { var root = JsonNode.Parse(bytes)!; change(root); Rejects(() => RanmuPresentationProfile.Parse(JsonSerializer.SerializeToUtf8Bytes(root)), label); }
        Mutate(r => r["GsRootId"] = 24, "reject_wrong_gs_root");
        Mutate(r => r["UnitySpellId"] = 11036, "reject_wrong_client_root");
        Mutate(r => r["Clip"] = "act_j2_m1", "reject_substitute_clip");
        Mutate(r => { r["AppearanceId"] = 10212; r["Gender"] = "female"; r["ModelPath"] = ZhanmoSourceData.FemaleModelPath; }, "reject_female_relabel");
        Mutate(r => r["ClipKeyExtent"] = 1, "reject_truncated_key_extent");
        Mutate(r => r["PlaybackDurationSeconds"] = 1, "reject_truncated_playback");
        Mutate(r => r["SerializedClipStopTime"] = 1.0333334, "reject_rewritten_serialized_stop");
        Mutate(r => r["DefaultNominalCastOffsetMs"] = 1033, "reject_ready_used_as_cast_time");
        Mutate(r => r["RuntimeStageOverrideVerified"] = true, "reject_unproved_stage_claim");
        Mutate(r => r["Tracks"]!.AsArray().RemoveAt(0), "reject_missing_source_track");
        Rejects(() => ZhanmoSourceData.Parse(bytes), "legacy_parser_does_not_admit_ranmu");
        Rejects(() => new UnitySourceCurve([new(0, 0, 0, 0), new(1.0333334, 1, 0, 0)]), "normalized_curve_default_unchanged");
        var extended = new UnitySourceCurve([new(0, 0, 0, 0), new(1.0333334, 1, 0, 0)], maximumKeyTime: 1.0333334);
        Check(extended.Sample(1.0333334) == 1, "explicit_source_second_curve_admitted");
        Rejects(() => new UnitySourceCurve([new(0, 0, 0, 0)], maximumKeyTime: double.PositiveInfinity), "reject_unbounded_curve_extent");
        foreach (int body in new[] { 1011, 10212 })
        {
            var old = ZhanmoSourceData.Load(body);
            Check(!old.IsRanmu && old.SourceKeyExtent == 1 && old.PlaybackDurationSeconds == 1 && old.Tracks.Count == 123,
                "gs24_profile_unchanged_" + body);
            byte[] oldBytes = AssetFile.Read(ProjectSettings.GlobalizePath("res://"), ZhanmoSourceData.Root + (body == 1011 ? "zhanmo-m1.json" : "zhanmo-w1.json"), CancellationToken.None, 1_500_000);
            Rejects(() => RanmuPresentationProfile.Parse(oldBytes), "ranmu_parser_rejects_gs24_" + body);
        }
    }
    private void NativeLayers()
    {
        var root = new Node3D(); AddChild(root);
        var caster = Actor(root, 10, ZhanmoSourceData.MaleModelPath);
        var target = Actor(root, 105004, "res://assets/characters/monster_10019.gltf");
        var female = Actor(root, 11, ZhanmoSourceData.FemaleModelPath);
        var wrapper = new ZhanmoUnityVisuals(); root.AddChild(wrapper);
        int casts = 0, retired = 0;
        try
        {
            Check(!wrapper.Begin(1, female, target, _ => casts++, _ => retired++, 27), "female_ranmu_unbound");
            Check(wrapper.Begin(1, caster, target, _ => casts++, _ => retired++, 27), "native_ranmu_begin");
            var sampler = Nodes(caster).OfType<ZhanmoSourceAnimation>().Single(x => !x.Finished);
            var trail = Nodes(wrapper).OfType<ZhanmoWeaponTrail>().Single();
            var data = sampler.Data!;
            Check(sampler.BoundTrackCount == 123 && caster.CurrentClip == data.ClipName, "same_actor_lease_all_original_tracks");
            Check(trail.DurationMilliseconds == 1033 && trail.VertexCount == 90 && trail.IndexCount == 348, "exact_ranmu_ready_duration_and_original_mesh");
            Check(wrapper.SoundCount == 0 && !wrapper.SoundPlaying && !Nodes(wrapper).OfType<AudioStreamPlayer>().Any(), "no_channel_or_missile_sound_invented");
            void To(double t) => wrapper.Advance(1, t - wrapper.Age);
            To(.665); Check(casts == 0, "no_early_default_cast");
            To(.666); Check(casts == 1 && wrapper.CastDue, "default_cast_666ms_once");
            To(1.02); Check(!sampler.Finished && !trail.Finished && caster.CurrentClip == data.ClipName, "animation_and_trail_survive_one_second");
            foreach (var track in data.Tracks)
            {
                var pose = sampler.ReadBoundPose(track.Path) ?? throw new InvalidDataException("pose_unavailable");
                bool same = track.Kind switch {
                    "Position" => pose.Position.DistanceTo(ZhanmoSourceData.Reflect(track.Vector(1.02))) < 1e-5f,
                    "Scale" => pose.Scale.DistanceTo(track.Vector(1.02)) < 1e-5f,
                    "Rotation" => Math.Abs(pose.Rotation.Dot(track.Rotation(1.02))) > .99999f,
                    _ => false
                };
                Check(same, "actual_tail_pose_" + track.BoneName + "_" + track.Kind);
            }
            To(1.032); Check(!trail.Finished && !sampler.Finished, "ready_still_alive_at_1032ms");
            To(1.033); Check(trail.Finished && !sampler.Finished, "ready_ends_at_1033ms_without_clipping_final_key");
            sampler.Sample(1.0333334); // Sample the preserved last key before lease cleanup restores idle.
            var arm = data.Tracks.First(t => t.BoneName == "Bip001 R UpperArm" && t.Kind == "Rotation");
            Check(Math.Abs(sampler.ReadBoundPose(arm.Path)!.Rotation.Dot(arm.Rotation(1.0333334))) > .99999f, "native_last_key_pose_applied");
            To(1.0333334); Check(sampler.Finished && caster.CurrentClip == "idle" && wrapper.ActiveNodeCount == 0, "full_key_extent_then_original_idle");
            To(1.2); Check(casts == 1 && retired == 0, "no_repeat_after_completion");
            Check(!wrapper.Begin(1, caster, target, _ => casts++, _ => retired++, 27), "old_owner_cannot_replay");
            Check(wrapper.Begin(2, caster, target, _ => casts++, _ => retired++), "gs24_default_still_begins");
            Check(wrapper.SoundCount == 1 && wrapper.SoundPlaying, "gs24_original_channel_sound_preserved");
            var oldSampler = Nodes(caster).OfType<ZhanmoSourceAnimation>().Single(x => !x.Finished);
            Check(!oldSampler.Data!.IsRanmu && oldSampler.Data.ClipName == "act_j2_m1", "gs24_profile_not_replaced");
            Check(Nodes(wrapper).OfType<ZhanmoWeaponTrail>().Single(x => !x.Finished).DurationMilliseconds == 1000, "gs24_trail_default_still_1000ms");
            Check(wrapper.Begin(3, caster, target, _ => casts++, _ => retired++, 27), "ranmu_supersedes_gs24_same_lease");
            Check(oldSampler.Finished && !wrapper.SoundPlaying && wrapper.SoundCount == 1, "old_sampler_and_sound_retired_without_new_rmdf");
            wrapper.Retire(2); Check(wrapper.Active && wrapper.CastOwner == 3, "stale_retire_cannot_cancel_new_owner");
            root.RemoveChild(target); root.AddChild(target);
            Check(!wrapper.Active && wrapper.ActiveNodeCount == 0 && retired == 1, "target_detach_retires_exact_owner");
            wrapper.Advance(3, 2); Check(casts == 1, "detached_owner_no_delayed_cast");
            _observations.Add(new { tracks = 123, exactTail = data.SourceKeyExtent, readyMs = 1033, defaultCastMs = 666, casts, retired, sourceSoundEmpty = true });
        }
        finally { wrapper.Retire(wrapper.CastOwner); root.QueueFree(); }
    }
    public override async void _Ready()
    {
        bool passed = false, ownsOutput = false; string? error = null;
        string output = OS.GetEnvironment("JIANXIA_RANMU_NODES_OUTPUT");
        try
        {
            if (!Path.IsPathFullyQualified(output) || Directory.Exists(output) || File.Exists(output)) throw new InvalidDataException("fresh_absolute_output_required");
            Directory.CreateDirectory(output); ownsOutput = true;
            Profiles(); NativeLayers();
            foreach (var check in RanmuReceiptChecks.Run(this)) Check(true, check);
            foreach (var check in RanmuCrossSkillChecks.Run(this)) Check(true, check);
            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
            passed = true;
        }
        catch (Exception e) { error = e.GetType().Name + ":" + e.Message; GD.PushError("RANMU " + error); }
        finally
        {
            if (ownsOutput) File.WriteAllText(Path.Combine(output, "RESULT.json"), JsonSerializer.Serialize(new {
                schema = "ranmu-source-candidate-v1", passed, error, checks = _checks.Count, assertions = _checks, observations = _observations,
                actualNativeActors = true, actualWire = false, syntheticSavedReplies = true, actualWildMap = false,
                actualPixels = false, actualAudibility = false, defaultTableTiming = true, luaOverrideVerified = false,
                goHitFieldsEmpty = true, missileEventImplemented = false
            }, new JsonSerializerOptions { WriteIndented = true }));
            GD.Print("RANMU " + (passed ? "PASS" : "FAIL") + " checks=" + _checks.Count); GetTree().Quit(passed ? 0 : 1);
        }
    }
}

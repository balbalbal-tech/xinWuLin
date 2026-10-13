using Godot;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual;
using Jianxia2.Client.SkillVisual.Zhanmo;
using Jianxia2.Client.SkillVisual.Yangyan;
namespace Jianxia2.Client.QA;

// Focused native state checks with synthetic Saved replies; not UI/TCP, pixels or audibility.
public partial class YangyanNodesProbe : Node3D
{
    private readonly List<string> _checks = [];
    private void Check(bool value, string label)
    { if (!value) throw new InvalidDataException("yangyan_probe:" + label); _checks.Add(label); GD.Print("PASS YANGYAN " + label); }
    private void Rejects(Action action, string label)
    { bool rejected = false; try { action(); } catch (Exception e) when (e is InvalidDataException or JsonException or ArgumentException) { rejected = true; } Check(rejected, label); }
    private static IEnumerable<Node> Nodes(Node n)
    { yield return n; foreach (Node c in n.GetChildren()) foreach (Node d in Nodes(c)) yield return d; }
    private ActorView Actor(Node3D root, uint id, string model)
    { var a = new ActorView(); root.AddChild(a); a.Initialize(id, "", model, Colors.White, true); a.UpdateState(Vector3.Zero, false, false, true); return a; }
    private void Profiles()
    {
        Check(OriginalSkillUiProjection.Career(24, 25) is { Id: 16 }, "original_mingjiao_shengzhan_career16");
        Check(OriginalSkillUiProjection.Study(16, 98) is { Id: 1698, ClientSkillId: 11926 }, "original_basic_second_slot1698_client11926");
        foreach (int body in new[] { 1011, 10212 })
        {
            byte[] bytes = AssetFile.Read(ProjectSettings.GlobalizePath("res://"), YangyanPresentationProfile.ProfilePathFor(body), CancellationToken.None, 1_500_000);
            var data = YangyanPresentationProfile.Parse(bytes, body);
            Check(data.IsYangyan && !data.IsRanmu && !data.IsTumo && data.AppearanceId == body && data.ClipName == YangyanPresentationProfile.ClipNameFor(body) && data.Tracks.Count == 123, "exact_independent_body123_tracks_" + body);
            Check(data.Tracks.Sum(t => t.Original.GetProperty("Keys").GetArrayLength()) == (body == 1011 ? 1128 : 1107), "all_original_keys_" + body);
            Check(data.SourceKeyExtent == 1 && data.PlaybackDurationSeconds == 1 && data.CastOffsetMilliseconds == 633 && data.OriginalClipSettings.GetProperty("m_StopTime").GetDouble() == 1, "clip1s_cast633ms_separate_" + body);
            void Mutate(Action<JsonNode> change, string label)
            { var root = JsonNode.Parse(bytes)!; change(root); Rejects(() => YangyanPresentationProfile.Parse(JsonSerializer.SerializeToUtf8Bytes(root), body), label + "_" + body); }
            Mutate(r => r["GsRootId"] = 2465, "reject_gs_derived_child");
            Mutate(r => r["UnitySpellId"] = 1038, "reject_tumo_client_identity");
            Mutate(r => r["Clip"] = "skill_sl_1005_m1", "reject_substitute_clip");
            Mutate(r => r["DefaultStageDurationsMs"]![1] = 666, "reject_inherited666ms_stage");
            Mutate(r => r["DefaultStageDurationsMs"]![2] = 333, "reject_inherited333ms_cast");
            Mutate(r => r["DefaultNominalCastOffsetMs"] = 666, "reject_inherited666ms_offset");
            Mutate(r => r["DefaultNominalEndMs"] = 1000, "reject_clip_stop_as_stage_end");
            Mutate(r => r["PlaybackDurationSeconds"] = .999, "reject_timewarp_to999ms");
            Mutate(r => r["RuntimeStageOverrideVerified"] = true, "reject_unproved_runtime_claim");
            Mutate(r => r["Tracks"]!.AsArray().RemoveAt(0), "reject_incomplete_tracks");
            Rejects(() => YangyanPresentationProfile.Parse(bytes, body == 1011 ? 10212 : 1011), "reject_other_body_profile_" + body);
            Rejects(() => ZhanmoSourceData.Parse(bytes, body), "legacy_parser_rejects_yangyan_" + body);
        }
        Rejects(() => YangyanPresentationProfile.Load(1012), "unverified_m2_never_loads");
        foreach (int body in new[] { 1011, 10212 })
        { var old = ZhanmoSourceData.Load(body); Check(!old.IsYangyan && old.CastOffsetMilliseconds == 666 && old.PlaybackDurationSeconds == 1, "gs24_profile_unchanged_" + body); }
        var ranmu = Jianxia2.Client.SkillVisual.Ranmu.RanmuPresentationProfile.Load();
        var tumo = Jianxia2.Client.SkillVisual.Tumo.TumoPresentationProfile.Load();
        Check(!ranmu.IsYangyan && ranmu.CastOffsetMilliseconds == 666 && ranmu.PlaybackDurationSeconds == 1.0333334, "gs27_profile_tail_and_clock_unchanged");
        Check(!tumo.IsYangyan && tumo.CastOffsetMilliseconds == 666 && tumo.SourceKeyExtent == .9333334 && tumo.PlaybackDurationSeconds == 1, "gs2359_profile_and_clock_unchanged");
    }
    private void NativeLayers()
    {
        foreach (int body in new[] { 1011, 10212 })
        {
            var root = new Node3D(); AddChild(root); var caster = Actor(root, 10, ZhanmoSourceData.ModelPathFor(body));
            var target = Actor(root, 105004, "res://assets/characters/monster_10019.gltf");
            var wrapper = new ZhanmoUnityVisuals(); root.AddChild(wrapper); int casts = 0, retired = 0;
            try
            {
                Check(wrapper.Begin(1, caster, target, _ => casts++, _ => retired++, 2458), "native_yangyan_begin_" + body);
                var sampler = Nodes(caster).OfType<ZhanmoSourceAnimation>().Single(x => !x.Finished); var data = sampler.Data!;
                Check(sampler.BoundTrackCount == 123 && caster.CurrentClip == YangyanPresentationProfile.ClipNameFor(body), "same_actor_original123_tracks_" + body);
                Check(!Nodes(wrapper).OfType<ZhanmoWeaponTrail>().Any() && !Nodes(wrapper).OfType<AudioStreamPlayer>().Any() && wrapper.SoundCount == 0, "zero_skill_fx_or_sound_instances_" + body);
                void To(double t) => wrapper.Advance(1, t - wrapper.Age);
                To(.4);
                bool exact = data.Tracks.All(track => {
                    var pose = sampler.ReadBoundPose(track.Path) ?? throw new InvalidDataException("pose_unavailable");
                    return track.Kind switch {
                        "Position" => pose.Position.DistanceTo(ZhanmoSourceData.Reflect(track.Vector(.4))) < 1e-5f,
                        "Scale" => pose.Scale.DistanceTo(track.Vector(.4)) < 1e-5f,
                        "Rotation" => Math.Abs(pose.Rotation.Dot(track.Rotation(.4))) > .99999f, _ => false };
                });
                Check(exact, "all123_native_poses_match_source_at400ms_" + body);
                To(.632); Check(casts == 0, "no_early_feedback_at632ms_" + body);
                To(.633); Check(casts == 1 && wrapper.CastDue, "default_cast633ms_once_" + body);
                To(.999); Check(!sampler.Finished && caster.CurrentClip == data.ClipName, "999ms_stage_end_does_not_truncate1s_clip_" + body);
                To(1); Check(sampler.Completed && caster.CurrentClip == "idle" && wrapper.ActiveNodeCount == 0, "clip_completes1s_restores_idle_" + body);
                To(2); Check(casts == 1 && retired == 0 && wrapper.SoundCount == 0, "no_repeated_feedback_or_sound_" + body);
                Check(!wrapper.Begin(1, caster, target, _ => casts++, _ => retired++, 2458), "owner_replay_rejected_" + body);
                Check(wrapper.Begin(2, caster, target, _ => casts++, _ => retired++, 2458), "fresh_owner_starts_" + body);
                wrapper.Retire(1); Check(wrapper.Active && wrapper.CastOwner == 2, "stale_retire_does_not_cancel_new_owner_" + body);
                root.RemoveChild(target); root.AddChild(target); wrapper.Advance(2, 2);
                Check(!wrapper.Active && wrapper.ActiveNodeCount == 0 && retired == 1 && casts == 1, "target_detach_cancels_pending633ms_" + body);
                Check(wrapper.Begin(3, caster, target, _ => casts++, _ => retired++, 2458), "caster_death_setup_" + body);
                caster.UpdateState(Vector3.Zero, false, true, true); wrapper.Advance(3, .1);
                Check(!wrapper.Active && retired == 2 && casts == 1, "caster_death_cancels_pending633ms_" + body);
            }
            finally { wrapper.Retire(wrapper.CastOwner); root.QueueFree(); }
        }
        {
            var root = new Node3D(); AddChild(root); var caster = Actor(root, 10, ZhanmoSourceData.MaleModelPath);
            var target = Actor(root, 105004, "res://assets/characters/monster_10019.gltf");
            var wrapper = new ZhanmoUnityVisuals(); root.AddChild(wrapper); int casts = 0; long owner = 0;
            try
            {
                foreach (int skill in new[] { 24, 27, 2359 })
                {
                    Check(wrapper.Begin(++owner, caster, target, _ => casts++, _ => { }, skill), "regression_begin_" + skill);
                    int before = casts; wrapper.Advance(owner, .633);
                    Check(casts == before, "regression_does_not_inherit633ms_" + skill);
                    wrapper.Advance(owner, .033);
                    Check(casts == before + 1, "regression_retains666ms_" + skill);
                    Check((skill == 27 ? !wrapper.SoundPlaying : wrapper.SoundPlaying) &&
                        Nodes(wrapper).OfType<ZhanmoWeaponTrail>().Any(x => !x.Finished) == (skill != 2359), "regression_optional_layers_" + skill);
                }
                int sounds = wrapper.SoundCount;
                Check(wrapper.Begin(++owner, caster, target, _ => casts++, _ => { }, 2458) && !wrapper.SoundPlaying && wrapper.SoundCount == sounds &&
                    !Nodes(wrapper).OfType<ZhanmoWeaponTrail>().Any(x => !x.Finished), "yangyan_retires_previous_skill_sound_and_trail");
            }
            finally { wrapper.Retire(wrapper.CastOwner); root.QueueFree(); }
        }
    }
    public override async void _Ready()
    {
        bool passed = false, ownsOutput = false; string? error = null; string output = OS.GetEnvironment("JIANXIA_YANGYAN_NODES_OUTPUT");
        try
        {
            if (!Path.IsPathFullyQualified(output) || Directory.Exists(output) || File.Exists(output)) throw new InvalidDataException("fresh_absolute_output_required");
            Directory.CreateDirectory(output); ownsOutput = true; Profiles(); NativeLayers();
            foreach (var check in YangyanReceiptChecks.Run(this)) Check(true, check);
            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); passed = true;
        }
        catch (Exception e) { error = e.ToString(); GD.PushError("YANGYAN " + error); }
        finally
        {
            if (ownsOutput) File.WriteAllText(Path.Combine(output, "RESULT.json"), JsonSerializer.Serialize(new { schema = "yangyan-focused-native-v1", passed, error,
                checks = _checks.Count, assertions = _checks, actualNativeActors = true, bodies = new[] {1011,10212}, syntheticSavedReplies = true,
                actualWire = false, actualUi = false, actualPixels = false, actualAudibility = false, defaultCastMilliseconds = 633,
                defaultNominalEndMilliseconds = 999, clipSeconds = 1, skillSpecificFxAndSoundConfigured = false,
                originalGsChildChain = false, originalAoe = false, originalQi = false, originalDamageFormula = false }, new JsonSerializerOptions { WriteIndented = true }));
            GD.Print("YANGYAN " + (passed ? "PASS" : "FAIL") + " checks=" + _checks.Count); GetTree().Quit(passed ? 0 : 1);
        }
    }
}

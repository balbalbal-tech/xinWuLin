using Godot;
using System.Text.Json;
using Jianxia2.Shared;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual;
using Jianxia2.Client.SkillVisual.Indra;
using Jianxia2.Client.SkillVisual.Zhanmo;
using Jianxia2.Client.SkillVisual.Tumo;

namespace Jianxia2.Client.QA;

// Synthetic admitted receipts on actual original actor/skeleton and original Ogg.
// V2 also proves the four recovered Ready systems. Not live TCP, original Go, or native GS51.
public partial class IndraPresentationProbe : Node3D
{
    private int _checks;
    private void Check(bool ok, string label)
    { if (!ok) throw new InvalidDataException(label); _checks++; GD.Print("PASS INDRA " + label); }
    private static IEnumerable<Node> Nodes(Node n)
    { yield return n; foreach (Node child in n.GetChildren()) foreach (var item in Nodes(child)) yield return item; }
    public override async void _Ready()
    {
        try
        {
            var actor = new ActorView(); AddChild(actor);
            actor.Initialize(42, "", TrainingAssets.Model, Colors.White, true); actor.SetProcess(false);
            actor.ConfigureDirectSourceLocomotion(); actor.UpdateState(Vector3.Zero, false, false, true); actor._Process(.01);
            actor.SetCombatTestEquipmentAppearance(CombatTestEquipmentAppearance.Staff); actor._Process(.01);
            Check(actor.SourceMeshCount == 5 && actor.EquippedAppearanceAttachmentCount == 1 &&
                actor.EquippedAppearanceResource == "wea_spear_10", "real1010_original_staff_mesh_not_stick_or_sword");
            var target = new ActorView(); AddChild(target);
            target.Initialize(28732, "", HumanoidImpactTargets.Model, Colors.White, true);
            target.SetProcess(false); target.UpdateState(Vector3.Zero, false, false, true);
            var source = IndraPresentationProfile.Load();
            using (var p = JsonDocument.Parse(AssetFile.Read(ProjectSettings.GlobalizePath("res://"),
                IndraPresentationProfile.ProfilePath, default, 1_500_000)))
                Check(source.Tracks.Count == 123 && p.RootElement.GetProperty("Tracks").EnumerateArray()
                    .Sum(t => t.GetProperty("Keys").GetArrayLength()) == 1237, "exact123_tracks_1237_original_keys");
            Check(source.ClipName == "skill_sl_2008_m1" && source.SourceKeyExtent == 2.0666668 &&
                source.OriginalClipSettings.GetProperty("m_StopTime").GetDouble() == 1,
                "original2066ms_keytail_not_truncated_by_serialized1s");
            var definition = MobilePlayerRootExtensionContract.Definition(
                MobilePlayerRootExtensionContract.FindClient(11058)!);
            Check(MobileBladeRootCombatContract.IsDefinitionShapeValid(definition) &&
                definition.Requirement is { WeaponType: 1010, CostKind: "mp", Amount: 65 } &&
                definition.Cooldown is { DurationMs: 6000 } && definition.NormalStopMilliseconds == 2067,
                "source51_identity_and_exact_staff_MP65_NEW_clock");
            var visual = new TumoDemoReceiptPresentation { AutomaticAdvance = false }; AddChild(visual);
            TumoDemoVisualIdentity Root(long owner, bool stages = true)
            {
                visual.Retire();
                var identity = new TumoDemoVisualIdentity(new object(), new object(), new object(),
                    checked((uint)owner), checked((ulong)(1000 + owner)), definition, true);
                if (!visual.BindAccepted188(owner, identity, actor)) throw new InvalidDataException("indra_root_fixture");
                if (stages && (!visual.Observe(owner, identity, 1, 193, 0) ||
                    !visual.Observe(owner, identity, 2, 194, 1166) || !visual.Observe(owner, identity, 3, 195, 433)))
                    throw new InvalidDataException("indra_stage_fixture");
                return identity;
            }
            var first = Root(1, false); bool current = true;
            Check(visual.ActionCount == 0 && visual.PlayingSoundCount == 0, "188_never_predicts_action_or_audio");
            Check(!visual.Observe(1, first, 1, 193, 633), "wrong_other_skill_stage_rejected");
            Check(visual.Observe(1, first, 1, 193, 0) && visual.ActionCount == 1 &&
                actor.CurrentClip == source.ClipName, "actual193_starts_original2008_once");
            var sampler = Nodes(actor).OfType<ZhanmoSourceAnimation>().Single(n => !n.Finished);
            Check(sampler.BoundTrackCount == 123 && !visual.Observe(1, first, 1, 193, 0),
                "all123_paths_bound_and_duplicate193_suppressed");
            Check(visual.IndraReadyStartCount == 1 && visual.IndraReadyVisibleParticleCount == 8,
                "original_ready_four_of_six_systems_eight_particles");
            actor._Process(.01);
            Check(!sampler.Finished && actor.CurrentClip == source.ClipName, "idle_cannot_overwrite_source_lease");
            Check(!visual.ObserveConfirmedDamage(1, first, 2, 2, 23, target, () => current),
                "176_before195_cannot_emit_hit_audio");
            Check(visual.Observe(1, first, 2, 194, 1166) && visual.ChannelSoundCount == 1,
                "actual194_plays_wzzC_once");
            Check(!visual.Observe(1, first, 2, 194, 1166) && visual.ChannelSoundCount == 1,
                "duplicate194_no_audio_replay");
            using (var audio = AudioStreamOggVorbis.LoadFromBuffer(AssetFile.Read(ProjectSettings.GlobalizePath("res://"),
                IndraPresentationProfile.ChannelSoundPath, default, 32768)))
                Check(audio is not null && Nodes(visual).OfType<AudioStreamPlayer>()
                    .Any(p => Math.Abs(p.Stream.GetLength() - audio.GetLength()) < 1e-8), "actual_channel_stream_original_wzzC");
            Check(visual.Observe(1, first, 3, 195, 433) && visual.ActionCount == 1 &&
                visual.DamageSoundCount == 0 && Nodes(visual).OfType<MeshInstance3D>().Count() == 8,
                "195_no_replayed_animGo_no_unresolved_go_geometry_no_predicted_hit");
            Check(!visual.ObserveConfirmedDamage(1, first with { TargetCreation = new object() }, 4, 2, 23, target, () => current),
                "wrong_target_creation_cannot_emit_sound");
            Check(visual.ObserveConfirmedDamage(1, first, 4, 2, 23, target, () => current) &&
                visual.DamageSoundCount == 1, "matching_positive176_plays_ytllyp_once");
            using (var audio = AudioStreamOggVorbis.LoadFromBuffer(AssetFile.Read(ProjectSettings.GlobalizePath("res://"),
                IndraPresentationProfile.DamageSoundPath, default, 32768)))
                Check(audio is not null && Nodes(visual).OfType<AudioStreamPlayer>()
                    .Any(p => Math.Abs(p.Stream.GetLength() - audio.GetLength()) < 1e-8), "actual_damage_stream_original_ytllyp");
            Check(!visual.ObserveConfirmedDamage(1, first, 5, 2, 23, target, () => current) &&
                !visual.ObserveConfirmedDamage(1, first, 5, 2, 23, target, () => current, 2),
                "duplicate_and_unimplemented_sub201_cannot_emit_sound");
            visual.Advance(1);
            Check(!sampler.Finished && sampler.Age == 1, "serialized_stop1_does_not_cut_original_later_keys");
            sampler.Sample(source.SourceKeyExtent);
            bool all = source.Tracks.All(t =>
            {
                var pose = sampler.ReadBoundPose(t.Path); if (pose is null) return false;
                var value = t.Kind == "Rotation" ? Vector3.Zero : t.Vector(source.SourceKeyExtent);
                return t.Kind switch
                {
                    "Position" => pose.Position.DistanceTo(new Vector3(value.X, value.Y, -value.Z)) < 1e-5f,
                    "Scale" => pose.Scale.DistanceTo(value) < 1e-5f,
                    "Rotation" => Math.Abs(pose.Rotation.Dot(t.Rotation(source.SourceKeyExtent))) > .99999f,
                    _ => false
                };
            });
            Check(all, "all123_full2066ms_endpoint_poses_match_original");
            visual.Advance(source.SourceKeyExtent - 1);
            Check(sampler.Finished && actor.CurrentClip == "idle" && visual.Active,
                "full_tail_natural_end_never_fabricates197");
            Check(visual.Observe(1, first, 6, 197) && !visual.Active, "actual197_retires_root");
            Check(!visual.ObserveConfirmedDamage(1, first, 7, 2, 23, target, () => current), "retired_root_cannot_emit_new_damage_audio");
            var zero = Root(2); int hits = visual.DamageSoundCount;
            Check(!visual.ObserveConfirmedDamage(2, zero, 4, 2, 0, target, () => true) &&
                !visual.ObserveConfirmedDamage(2, zero, 5, 2, 23, target, () => true) && visual.DamageSoundCount == hits,
                "zero_damage_consumes_ordinal_without_later_replay");
            var miss = Root(3);
            Check(!visual.ObserveConfirmedDamage(3, miss, 4, 1, 0, target, () => true) &&
                visual.DamageSoundCount == hits, "miss_is_silent");
            var canceled = Root(4, false); visual.Observe(4, canceled, 1, 193, 0);
            Check(visual.Observe(4, canceled, 2, 197, isCanceled: true) && actor.CurrentClip == "idle" &&
                !visual.Observe(4, canceled, 3, 194, 1166), "matching_cancel_stops_action_and_future_channel");
            var tail = Root(5); visual.ObserveConfirmedDamage(5, tail, 4, 2, 23, target, () => true);
            int playing = visual.PlayingSoundCount;
            Check(visual.Observe(5, tail, 5, 197, isCanceled: true) && visual.PlayingSoundCount < playing,
                "matching_cancel_revokes_its_confirmed_hit_tail");
            var fatal = Root(6); target.UpdateState(Vector3.Zero, false, true, true); string death = target.CurrentClip;
            Check(visual.ObserveConfirmedDamage(6, fatal, 4, 2, 23, target, () => true) &&
                target.Dead && target.CurrentClip == death, "fatal_audio_never_overwrites_target_death");
            playing = visual.PlayingSoundCount; RemoveChild(target);
            Check(visual.PlayingSoundCount < playing, "actual_target_tree_exit_retires_owned_hit_tail"); target.QueueFree();
            visual.Retire(); Check(!visual.Active && visual.PlayingSoundCount == 0, "scope_retirement_clears_both_audio_lanes");
            actor.SetCombatTestEquipmentAppearance(CombatTestEquipmentAppearance.FlyingFishHand);
            Check(actor.SourceMeshCount == 4 && actor.EquippedAppearanceAttachmentCount == 0,
                "true_weapon_swap_removes_staff_geometry");
            visual.QueueFree(); actor.QueueFree();
            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
            SourceModelLoader.Clear(); GD.Print($"FINALPASS INDRA {_checks}"); GetTree().Quit(0);
        }
        catch (Exception error) { GD.PushError("FAIL INDRA " + error); GetTree().Quit(1); }
    }
}

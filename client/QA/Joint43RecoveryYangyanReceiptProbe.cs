using Godot;
using Jianxia2.Shared;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual.Tumo;
using Jianxia2.Client.SkillVisual.Yangyan;
using Jianxia2.Client.SkillVisual.Zhanmo;

namespace Jianxia2.Client.QA;

// Ordinary-player receipt presentation, not the old CombatTestVisualAdapter.
// Synthetic already-admitted receipts and real m1 actor; no live TCP/pixel claim.
public partial class Joint43RecoveryYangyanReceiptProbe : Node3D
{
    private int _checks;
    private void Check(bool ok, string label)
    { if (!ok) throw new InvalidDataException("yangyan_root_probe:" + label); _checks++; GD.Print("PASS JOINT43_RECOVERY_YANGYAN_AGGREGATED_ROOT " + label); }
    private static IEnumerable<Node> Nodes(Node n)
    { yield return n; foreach (Node child in n.GetChildren()) foreach (var descendant in Nodes(child)) yield return descendant; }
    public override async void _Ready()
    {
        TumoDemoReceiptPresentation? visual = null;
        ActorView? actor = null;
        try
        {
            Check(MobileBladeRootCombatContract.ActionCatalogVersion==43,"current43_not_standalone34");
            var spec = MobilePlayerRootBatch2Contract.FindClient(11926)
                ?? throw new InvalidDataException("typed_2458_slot_not_yet_integrated");
            var definition = MobileAggregatedQiRecoveryContract.Yangyan();
            Check(spec.GsSkillId == 2458 && spec.ItemType == 1001 && spec.CostKind == "mp" && spec.Cost == 1 &&
                definition.ChantMilliseconds == 0 && definition.ChannelMilliseconds == 633 &&
                definition.CastMilliseconds == 366 && definition.NormalStopMilliseconds == 1000 &&
                definition.Followup is null, "dedicated_primary_real_blade_MP1_and_exact_default_stages");
            var data = YangyanPresentationProfile.Load();
            Check(data.IsYangyan && data.Tracks.Count == 123 &&
                data.Tracks.Sum(t => t.Original.GetProperty("Keys").GetArrayLength()) == 1128 &&
                data.SourceKeyExtent == 1 && data.PlaybackDurationSeconds == 1 &&
                data.CastOffsetMilliseconds == 633, "all_original_m1_tracks_and_full1s_tail");
            actor = new ActorView(); AddChild(actor);
            actor.Initialize(42, "", TrainingAssets.Model, Colors.White, true);
            actor.SetProcess(false); actor.ConfigureDirectSourceLocomotion();
            actor.UpdateState(new(4, 0, -3), false, false, true); actor._Process(.01);
            actor.SetCombatTestEquipmentAppearance(CombatTestEquipmentAppearance.Blade); actor._Process(.01);
            visual = new TumoDemoReceiptPresentation { AutomaticAdvance = false }; AddChild(visual);
            TumoDemoVisualIdentity Identity(long owner) => new(new object(), new object(), new object(),
                checked((uint)owner), checked((ulong)(1000 + owner)), definition, true);
            var identity = Identity(1);
            Check(visual.BindAccepted188(1, identity, actor), "ordinary_owner188_binds_exact_definition");
            visual.Advance(1);
            Check(visual.ActionCount == 0, "clock_alone_does_not_invent193_or_damage");
            Check(!visual.Observe(1, identity, 1, 194, 633), "channel_before_chant_rejected");
            Check(visual.Observe(1, identity, 2, 193), "actual193_starts_source_action");
            var sampler = Nodes(actor).OfType<ZhanmoSourceAnimation>().Single(n => !n.Finished);
            Check(sampler.BoundTrackCount == 123 && actor.CurrentClip == "skill_mj_1003_m1" &&
                visual.ActionCount == 1, "same_actor123_tracks_no_other_skill_identity");
            Check(!visual.Observe(1, identity, 3, 193), "duplicate193_never_restarts");
            Check(!visual.Observe(1, identity, 4, 194, 666), "inherited666ms_channel_rejected");
            Check(visual.Observe(1, identity, 5, 194, 633), "exact633ms_channel_receipt");
            Check(visual.ChannelSoundCount == 0 && visual.PlayingSoundCount == 0 &&
                visual.ReadyStartCount == 0 && !Nodes(visual).OfType<ZhanmoWeaponTrail>().Any() &&
                !Nodes(visual).OfType<AudioStreamPlayer>().Any(), "original_empty_skill_FX_and_audio_no_fallback");
            visual.Advance(.4);
            Check(data.Tracks.All(track => {
                var pose = sampler.ReadBoundPose(track.Path) ?? throw new InvalidDataException("missing_bound_pose");
                return track.Kind switch {
                    "Position" => pose.Position.DistanceTo(ZhanmoSourceData.Reflect(track.Vector(.4))) < 1e-5f,
                    "Scale" => pose.Scale.DistanceTo(track.Vector(.4)) < 1e-5f,
                    "Rotation" => Math.Abs(pose.Rotation.Dot(track.Rotation(.4))) > .99999f,
                    _ => false };
            }), "all123_native_poses_match_original_at400ms");
            Check(visual.Observe(1, identity, 6, 195, 366) && visual.ActionCount == 1 &&
                ReferenceEquals(sampler, Nodes(actor).OfType<ZhanmoSourceAnimation>().Single(n => !n.Finished)),
                "actual195_does_not_replay_chant_or_spawn_invented_Go");
            Check(!visual.Observe(1, identity, 7, 195, 366), "duplicate195_rejected");
            visual.Advance(.599);
            Check(!sampler.Finished && actor.CurrentClip == "skill_mj_1003_m1",
                "999ms_stage_sum_does_not_truncate1s_source_tail");
            visual.Advance(.001001);
            Check(sampler.Completed && actor.CurrentClip == "idle" && visual.Active,
                "full_key_tail_finishes_but_no_local197");
            Check(visual.Observe(1, identity, 8, 197) && !visual.Active, "actual197_retires_owner");
            Check(!visual.BindAccepted188(1, identity, actor), "retired_owner_cannot_replay");
            var observer = Identity(2);
            Check(visual.BindObservedRoot(2, observer, actor) && visual.Observe(2, observer, 1, 193),
                "same_source_action_for_authorized_public_observer");
            Check(!visual.Observe(1, identity, 99, 197, isCanceled: true) && visual.Active,
                "stale_owner_cannot_cancel_new_observer");
            Check(visual.Observe(2, observer, 2, 197, isCanceled: true) && actor.CurrentClip == "idle",
                "matching_cancel_releases_original_animation");
            var third = Identity(3);
            Check(visual.BindAccepted188(3, third, actor) && visual.Observe(3, third, 1, 193),
                "fresh_owner_after_cancel");
            RemoveChild(actor);
            Check(!visual.Active && visual.PlayingSoundCount == 0, "caster_tree_exit_retires_owned_action");
            actor.QueueFree(); actor = null;
            visual.QueueFree(); visual = null;
            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
            GD.Print("FINALPASS JOINT43_RECOVERY_YANGYAN_AGGREGATED_ROOT " + _checks);
            GetTree().Quit(0);
        }
        catch (Exception error)
        {
            visual?.Retire();
            if (actor is not null && GodotObject.IsInstanceValid(actor)) actor.QueueFree();
            if (visual is not null && GodotObject.IsInstanceValid(visual)) visual.QueueFree();
            GD.PushError(error.ToString()); GetTree().Quit(1);
        }
    }
}

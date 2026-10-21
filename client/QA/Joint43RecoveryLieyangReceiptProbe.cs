using Godot;
using Jianxia2.Shared;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual.Tumo;
using Jianxia2.Client.SkillVisual.Lieyang;
using Jianxia2.Client.SkillVisual.Zhanmo;

namespace Jianxia2.Client.QA;

// Ordinary-player receipt presentation, not the old CombatTestVisualAdapter.
// Synthetic already-admitted receipts and real m1 actor; no live TCP/pixel claim.
public partial class Joint43RecoveryLieyangReceiptProbe : Node3D
{
    private int _checks;
    private void Check(bool ok, string label)
    { if (!ok) throw new InvalidDataException("lieyang_root_probe:" + label); _checks++; GD.Print("PASS JOINT43_RECOVERY_LIEYANG_ROOT " + label); }
    private static IEnumerable<Node> Nodes(Node n)
    { yield return n; foreach (Node child in n.GetChildren()) foreach (var descendant in Nodes(child)) yield return descendant; }
    public override async void _Ready()
    {
        TumoDemoReceiptPresentation? visual = null;
        ActorView? actor = null;
        try
        {
            Check(MobileBladeRootCombatContract.ActionCatalogVersion==43,"current43_not_standalone34");
            var definition = MobileAggregatedQiRecoveryContract.Lieyang();
            Check(definition.SourceSkillId==1056 && definition.DisplaySkillId==11931 && definition.ManaCost==0 &&
                definition.Requirement is{WeaponType:1001,CostKind:"aggregated_qi",Amount:1} && definition.AggregatedQiCost==new MobileAggregatedQiCost(MobileAggregatedQiRecoveryContract.PolicyId,MobileAggregatedQiRecoveryContract.Version,1) &&
                definition.ChantMilliseconds==0 && definition.ChannelMilliseconds==333 && definition.CastMilliseconds==266 && definition.NormalStopMilliseconds==1000,
                "dedicated_real_blade_qi1_not_mp_free_capability");
            var data = LieyangPresentationProfile.Load();
            Check(data.ClipName==LieyangPresentationProfile.ClipName && data.Tracks.Count == 123 &&
                data.Tracks.Sum(t => t.Original.GetProperty("Keys").GetArrayLength()) == 1004 &&
                data.SourceKeyExtent == .9333334 && data.PlaybackDurationSeconds == 1 &&
                data.CastOffsetMilliseconds == 333, "all_original_m1_tracks_and_full1s_tail");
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
            Check(!visual.Observe(1, identity, 1, 194, 333), "channel_before_chant_rejected");
            Check(visual.Observe(1, identity, 2, 193), "actual193_starts_source_action");
            var sampler = Nodes(actor).OfType<ZhanmoSourceAnimation>().Single(n => !n.Finished);
            Check(sampler.BoundTrackCount == 123 && actor.CurrentClip == "skill_mj_01_m1" &&
                visual.ActionCount == 1, "same_actor123_tracks_no_other_skill_identity");
            Check(!visual.Observe(1, identity, 3, 193), "duplicate193_never_restarts");
            Check(!visual.Observe(1, identity, 4, 194, 666), "inherited666ms_channel_rejected");
            Check(visual.Observe(1, identity, 5, 194, 333), "exact333ms_channel_receipt");
            Check(visual.ChannelSoundCount == 1 && visual.PlayingSoundCount == 1 && visual.ReadyStartCount == 0 &&
                !Nodes(visual).OfType<ZhanmoWeaponTrail>().Any() && Nodes(visual).OfType<AudioStreamPlayer>().Count()==1,
                "one_original_lyza_channel_no_fabricated_ready_or_trail");
            visual.Advance(.4);
            Check(data.Tracks.All(track => {
                var pose = sampler.ReadBoundPose(track.Path) ?? throw new InvalidDataException("missing_bound_pose");
                return track.Kind switch {
                    "Position" => pose.Position.DistanceTo(ZhanmoSourceData.Reflect(track.Vector(.4))) < 1e-5f,
                    "Scale" => pose.Scale.DistanceTo(track.Vector(.4)) < 1e-5f,
                    "Rotation" => Math.Abs(pose.Rotation.Dot(track.Rotation(.4))) > .99999f,
                    _ => false };
            }), "all123_native_poses_match_original_at400ms");
            Check(visual.Observe(1, identity, 6, 195, 266) && visual.ActionCount == 1 &&
                ReferenceEquals(sampler, Nodes(actor).OfType<ZhanmoSourceAnimation>().Single(n => !n.Finished)),
                "actual195_does_not_replay_chant_or_spawn_invented_Go");
            Check(!visual.Observe(1, identity, 7, 195, 266), "duplicate195_rejected");
            Check(visual.ObserveConfirmedDamage(1,identity,8,2,10,actor,()=>true,1),"first_actual176_consumes_exact_ordinal_without_fallback_FX");
            Check(!visual.ObserveConfirmedDamage(1,identity,9,2,10,actor,()=>true,1),"duplicate_first_impact_rejected");
            Check(visual.ObserveConfirmedDamage(1,identity,10,2,12,actor,()=>true,2),"second_actual176_consumes_source1069_ordinal");
            Check(!visual.ObserveConfirmedDamage(1,identity,11,2,12,actor,()=>true,3),"third_impact_rejected");
            Check(visual.ActionCount==1&&visual.ChannelSoundCount==1&&visual.DamageSoundCount==0,"second_hit_does_not_replay_action_or_channel_sound");
            visual.Advance(.599);
            Check(!sampler.Finished && actor.CurrentClip == "skill_mj_01_m1",
                "999ms_stage_sum_does_not_truncate1s_source_tail");
            visual.Advance(.001001);
            Check(sampler.Completed && actor.CurrentClip == "idle" && visual.Active,
                "full_key_tail_finishes_but_no_local197");
            Check(visual.Observe(1, identity, 12, 197) && !visual.Active, "actual197_retires_owner");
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
            GD.Print("FINALPASS JOINT43_RECOVERY_LIEYANG_ROOT " + _checks);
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

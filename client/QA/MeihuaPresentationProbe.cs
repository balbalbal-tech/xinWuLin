using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.SkillVisual;
using Jianxia2.Client.SkillVisual.Meihua;
using Jianxia2.Client.SkillVisual.Zhanmo;
using Jianxia2.Client.World;
using System.Text;
using System.Text.Json.Nodes;

namespace Jianxia2.Client.QA;

// Synthetic receipt lifecycle and actual source rendering. This is not a TCP,
// public catalog registration, multi-NPC area or aggregated-qi acceptance test.
public partial class MeihuaPresentationProbe : Node3D
{
    private int _checks;
    private void Check(bool ok, string label)
    { if (!ok) throw new InvalidDataException(label); _checks++; GD.Print("PASS MEIHUA_PRESENTATION " + label); }
    private static IEnumerable<Node> Nodes(Node n)
    { yield return n; foreach (Node child in n.GetChildren()) foreach (var item in Nodes(child)) yield return item; }
    private static bool Live(Node n) => GodotObject.IsInstanceValid(n) && !n.IsQueuedForDeletion() && n.IsInsideTree();
    public override async void _Ready()
    {
        try
        {
            byte[] bytes = AssetFile.Read(ProjectSettings.GlobalizePath("res://"),
                MeihuaPresentationProfile.ProfilePath, default, 1_500_000);
            var source = MeihuaPresentationProfile.Parse(bytes);
            Check(source.ClipName == "skill_sl_3004_m1" && source.Tracks.Count == 123 &&
                source.Tracks.Sum(t => t.Original.GetProperty("Keys").GetArrayLength()) == 969 &&
                source.SourceKeyExtent == .70000005 && source.PlaybackDurationSeconds == 1,
                "original_meihua_full123_tracks969_keys_no_other_skill_action");
            Check(source.CastOffsetMilliseconds == 133, "source_stage0_133_566_0_nominal_offset133");
            var bad = JsonNode.Parse(bytes)!.AsObject(); bad["GsRootId"] = 42;
            bool rejected = false;
            try { MeihuaPresentationProfile.Parse(Encoding.UTF8.GetBytes(bad.ToJsonString())); }
            catch (InvalidDataException) { rejected = true; }
            Check(rejected, "source_profile_wrong_root_rejected");
            bad = JsonNode.Parse(bytes)!.AsObject(); bad["RecoveryExecuted"] = true; rejected = false;
            try { MeihuaPresentationProfile.Parse(Encoding.UTF8.GetBytes(bad.ToJsonString())); }
            catch (InvalidDataException) { rejected = true; }
            Check(rejected, "profile_cannot_claim_unimplemented_Recovery");
            var actor = new ActorView(); AddChild(actor);
            actor.Initialize(42, "", TrainingAssets.Model, Colors.White, true); actor.SetProcess(false);
            actor.ConfigureDirectSourceLocomotion(); actor.UpdateState(Vector3.Zero, false, false, true); actor._Process(.01);
            var target = new ActorView(); AddChild(target);
            target.Initialize(28732, "", HumanoidImpactTargets.Model, Colors.White, true);
            target.SetProcess(false); target.UpdateState(Vector3.Zero, false, false, true);
            Check(actor.SourceMeshCount == 4 && target.SourceMeshCount > 0, "actual_original_actor_and_humanoid_models");
            var visual = new MeihuaReceiptPresentation { AutomaticAdvance = false }; AddChild(visual);
            var session = new object(); var scope = new object(); var creation = new object();
            MeihuaVisualIdentity Identity(long cast) => new(session, scope, creation, 42, 28732, cast, (uint)(cast + 99));
            void Cast(MeihuaVisualIdentity id)
            {
                if (!visual.BindAccepted188(id, actor) || !visual.Observe(id, 1, 193) ||
                    !visual.Observe(id, 2, 194) || !visual.Observe(id, 3, 195))
                    throw new InvalidDataException("meihua_synthetic_receipt_setup:" + visual.Diagnostic);
            }
            var one = Identity(1);
            Check(visual.BindAccepted188(one, actor) && visual.ActionCount == 0 && visual.HitCount == 0,
                "188_alone_does_not_predict_action_or_damage");
            Check(!visual.Observe(one, 1, 194), "194_before193_rejected");
            Check(visual.Observe(one, 1, 193) && visual.ActionCount == 1 &&
                visual.ActionForInspection is { BoundTrackCount: 123 }, "actual193_binds_exact_meihua_action_once");
            visual.Advance(.133);
            Check(visual.HitCount == 0 && visual.HitSoundCount == 0, "source133ms_never_synthesizes_hit");
            Check(visual.Observe(one, 2, 194) && !Nodes(visual).OfType<AudioStreamPlayer>().Any(),
                "actual194_respects_original_empty_channel_sound");
            Check(visual.Observe(one, 3, 195) && visual.HitCount == 0 &&
                !Nodes(visual).OfType<MeshInstance3D>().Any(), "actual195_respects_original_empty_Go");
            Check(!visual.ObserveDamage176(one with { TargetCreation = new object() }, 4, true, 100, target, () => true),
                "wrong_creation_receipt_rejected");
            Check(!visual.ObserveDamage176(one, 4, false, 0, target, () => true) && visual.HitCount == 0,
                "actual_miss_consumed_without_hit_or_audio");
            Check(!visual.ObserveDamage176(one, 5, true, 100, target, () => true),
                "consumed_miss_cannot_be_reinterpreted_as_hit");
            Check(visual.Observe(one, 5, 197) && !visual.Active && actor.CurrentClip == "idle",
                "normal197_retires_source_action");
            var two = Identity(2);
            Check(visual.BindAccepted188(two, actor) &&
                !visual.ObserveDamage176(two, 1, true, 100, target, () => true), "176_before_stages_rejected");
            Check(visual.Observe(two, 1, 193) && visual.Observe(two, 2, 194) && visual.Observe(two, 3, 195),
                "later_cast_gets_independent_action");
            Check(visual.ObserveDamage176(two, 4, true, 94, target, () => true) &&
                visual.HitCount == 1 && visual.HitSoundCount == 1, "one_positive176_original_hit_and_wtq");
            var impact = Nodes(target).OfType<LuohanMeshImpact>().Single(n => Live(n));
            Check(impact.AllocatedParticleCount == 8 && impact.ZeroCapacityEmitterCount == 1 &&
                impact.Placement == LuohanImpactPlacement.Humanoid && impact.GetParent() is Node3D,
                "same_original_prefab_eight_mesh_particles_not_generic_hit_substitute");
            Check(!visual.ObserveDamage176(two, 5, true, 94, target, () => true) &&
                visual.HitCount == 1 && visual.HitSoundCount == 1, "duplicate176_cannot_repeat_effect_or_audio");
            Check(visual.Observe(two, 5, 197) && !impact.Finished && visual.CurrentTailCount == 1,
                "normal197_preserves_confirmed_independent_hit_tail");
            visual.Advance(.3);
            Check(impact.Age >= .3 && !impact.Finished && visual.HitCount == 1,
                "original_hit_timeline_ages_without_new_damage");
            visual.Retire();
            Check(impact.Finished && visual.CurrentTailCount == 0 &&
                !visual.ObserveDamage176(two, 6, true, 94, target, () => true), "scope_retirement_clears_tail_and_late_hit");
            var three = Identity(3); Cast(three);
            Check(visual.ObserveDamage176(three, 4, true, 94, target, () => true), "next_positive_receipt");
            Check(visual.Observe(three, 5, 197, true) && visual.CurrentTailCount == 0 &&
                actor.CurrentClip == "idle", "cancel197_clears_action_hit_audio");
            var four = Identity(4); Cast(four); bool current = true;
            Check(visual.ObserveDamage176(four, 4, true, 94, target, () => current), "current_creation_hit");
            current = false; visual.Advance(.01);
            Check(visual.CurrentTailCount == 0, "target_rebirth_invalidates_old_tail");
            visual.Retire();
            Check(!visual.BindAccepted188(four, actor), "retired_cast_sequence_cannot_rebind");
            var five = Identity(5); Cast(five); visual.Advance(.9);
            Check(visual.HitCount == 3 && visual.Active,
                "long_source_playback_does_not_invent_hit_or_server_completion");
            Check(visual.Observe(five, 4, 197, true), "cancel_without_hit_terminates");
            visual.QueueFree(); actor.QueueFree(); target.QueueFree();
            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
            SourceModelLoader.Clear();
            GD.Print("MEIHUA_PRESENTATION_PASS " + _checks); GetTree().Quit(0);
        }
        catch (Exception error) { GD.PushError("MEIHUA_PRESENTATION_FAIL " + error); GetTree().Quit(1); }
    }
}

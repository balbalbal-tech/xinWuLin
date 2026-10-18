using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.SkillVisual;
using Jianxia2.Client.World;

namespace Jianxia2.Client.QA;

// Actual original model, production Chant/sampler, and production NEW hurt path.
// The admitted-event seam is called directly; this is not a live176/TCP test.
public partial class HeroCastHurtProbe : Node3D
{
    private int _checks;
    private void Check(bool value, string name)
    {
        if (!value) throw new InvalidOperationException(name);
        GD.Print("PASS HERO_CAST_HURT " + name); _checks++;
    }
    private static IEnumerable<Node> Nodes(Node node)
    { yield return node; foreach (Node child in node.GetChildren()) foreach (var value in Nodes(child)) yield return value; }

    public override async void _Ready()
    {
        try
        {
            string expected = System.Environment.GetEnvironmentVariable("JIANXIA_HERO_CAST_HURT_EXPECT") ?? "";
            if (expected is not ("baseline" or "fixed")) throw new InvalidOperationException("explicit_baseline_or_fixed_required");
            var actor = new ActorView(); AddChild(actor);
            actor.Initialize(42, "", TrainingAssets.Model, Colors.White, true); actor.SetProcess(false);
            actor.ConfigureDirectSourceLocomotion(); actor.UpdateState(Vector3.Zero, false, false, true); actor._Process(.01);
            Check(actor.SourceMeshCount == 4 && actor.CurrentClip == "idle", "original_hero_loaded_and_idle");
            var visuals = new LuohanUnityVisuals { AutomaticAdvance = false }; AddChild(visuals);
            var fence = new SkillVisualFence(42, 1, 0);
            Check(visuals.Activate(fence) && visuals.PlayChant(fence, 1, 1, actor), "production_chant_admitted");
            var sampler = Nodes(actor).OfType<LuohanSourceAnimation>().Single(a => !a.Finished);
            Check(sampler.BoundTrackCount == 123 && actor.CurrentClip == LuohanSourceData.ClipName, "original123_tracks_own_pose");
            actor._Process(.01);
            Check(!sampler.Finished && actor.CurrentClip == LuohanSourceData.ClipName, "ordinary_idle_frame_does_not_replace_chant");
            visuals.Advance(.4);
            Check(!sampler.Finished && Math.Abs(sampler.Age - .4) < 1e-8 && LuohanSourceData.ClipDuration == .4666667,
                "actual400ms_sample_still_has_original_key_tail");
            Vector3 position = actor.Position; float heading = actor.SourceHeadingDegrees;
            actor.PlayMobileRetaliationAction(attacker: false);
            if (expected == "baseline")
            {
                Check(sampler.Finished && actor.CurrentClip == "hurt", "baseline_actual_new_hurt_retires_live_chant_early");
                Check(Math.Abs(sampler.Age - .4) < 1e-8, "baseline_loses_remaining_0_0666667_seconds");
            }
            else
            {
                Check(!sampler.Finished && actor.CurrentClip == LuohanSourceData.ClipName && Math.Abs(sampler.Age - .4) < 1e-8,
                    "fixed_actual_new_hurt_preserves_current_chant");
                actor._Process(.01); visuals.Advance(.05);
                Check(!sampler.Finished && actor.CurrentClip == LuohanSourceData.ClipName && Math.Abs(sampler.Age - .45) < 1e-8,
                    "original_sampler_keeps_advancing_after_hurt_feedback");
                visuals.Advance(.02);
                Check(sampler.Finished && actor.CurrentClip == "idle" && Math.Abs(sampler.Age - .4666667) < 1e-8,
                    "existing_original_key_endpoint_still_retires");
            }
            Check(actor.Position == position && actor.SourceHeadingDegrees == heading && !actor.Dead,
                "feedback_does_not_move_turn_or_change_life");
            Check(visuals.PlayChant(fence, 2, 2, actor), "next_chant_still_admitted");
            var next = Nodes(actor).OfType<LuohanSourceAnimation>().Single(a => !a.Finished);
            visuals.RetireChant(1);
            Check(!next.Finished && actor.CurrentClip == LuohanSourceData.ClipName, "older_stop_does_not_retire_next_chant");
            // Same production method called by matching197; protocol identity gates remain in its caller.
            visuals.RetireChant(2);
            Check(next.Finished && actor.CurrentClip == "idle", "matching_stop_sampler_retirement_unchanged");
            actor.PlayMobileRetaliationAction(attacker: false);
            Check(actor.CurrentClip == "hurt", "without_live_chant_existing_new_hurt_still_plays");
            actor.UpdateState(actor.Position, false, true, true);
            bool deadRejected = false;
            try { actor.PlayMobileRetaliationAction(attacker: false); }
            catch (InvalidDataException) { deadRejected = true; }
            Check(deadRejected && actor.Dead && actor.CurrentClip == "death", "death_gate_and_death_pose_unchanged");
            visuals.QueueFree(); actor.QueueFree();
            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
            SourceModelLoader.Clear();
            GD.Print($"FINALPASS HERO_CAST_HURT {expected} {_checks}"); GetTree().Quit(0);
        }
        catch (Exception error) { GD.PushError("FAIL HERO_CAST_HURT " + error); GetTree().Quit(1); }
    }
}

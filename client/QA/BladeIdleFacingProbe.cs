using Godot;
using System.Reflection;
using Jianxia2.Shared;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual.Tumo;
using Jianxia2.Client.SkillVisual.Zhanmo;

namespace Jianxia2.Client.QA;

// Original actor/knife/curves, synthetic admitted193. No packets or map GUI.
public partial class BladeIdleFacingProbe : Node3D
{
    private int _checks;
    private bool _fixed;
    private const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
    private void Check(bool value, string label)
    { if (!value) throw new InvalidDataException(label); _checks++; GD.Print("PASS BLADE_IDLE_FACING " + label); }
    private static IEnumerable<Node> Nodes(Node node)
    { yield return node; foreach (Node child in node.GetChildren()) foreach (var n in Nodes(child)) yield return n; }
    private void ConfirmHeading(ActorView actor, object owner, float degrees)
    {
        var method = typeof(ActorView).GetMethod("SetMobileBladeIdleHeading", Private);
        if (_fixed)
        {
            if (method is null) throw new InvalidDataException("fixed_heading_api_missing");
            method.Invoke(actor, new object[] { owner, degrees });
        }
        else
        {
            if (method is not null) throw new InvalidDataException("baseline_must_use_original_actor");
            actor.SetSourceHeading(degrees); // Exact original Adventure actual193 call.
        }
    }
    private static void ClearHeading(ActorView actor, object owner) =>
        (typeof(ActorView).GetMethod("ClearMobileBladeIdleHeading", Private) ??
         throw new InvalidDataException("fixed_heading_clear_api_missing")).Invoke(actor, new[] { owner });

    public override async void _Ready()
    {
        try
        {
            string expect = System.Environment.GetEnvironmentVariable("JIANXIA_BLADE_IDLE_FACING_EXPECT") ?? "";
            if (expect is not ("baseline" or "fixed")) throw new InvalidDataException("explicit_expect_required");
            _fixed = expect == "fixed";
            var actor = new ActorView(); AddChild(actor); actor.Initialize(42, "", TrainingAssets.Model, Colors.White, true);
            actor.SetProcess(false); actor.ConfigureDirectSourceLocomotion();
            actor.SetCombatTestEquipmentAppearance(CombatTestEquipmentAppearance.Blade);
            var player = Nodes(actor).OfType<AnimationPlayer>().Single();
            actor.UpdateState(Vector3.Zero, true, false, true); actor.SetMobileMotionHeading(0, true); actor._Process(.01);
            Check(actor.CurrentClip == "run" && player.CurrentAnimation.ToString().EndsWith("/d_walk_m1", StringComparison.Ordinal), "real1001_original_class4_run");
            Check(player.GetAnimation(player.CurrentAnimation).LoopMode == Animation.LoopModeEnum.Linear, "original_run_loops");
            actor.UpdateState(Vector3.Zero, false, false, true); actor.SetMobileMotionHeading(0, false); actor._Process(.01);
            Check(actor.CurrentClip == "idle" && player.CurrentAnimation.ToString().EndsWith("/d_stand2_m1", StringComparison.Ordinal), "stopped_path_uses_original_class4_stand");
            var visual = new TumoDemoReceiptPresentation { AutomaticAdvance = false }; AddChild(visual);
            var definition = new MobileBladeActionDefinition { DefinitionId = MobileBladeActionContract.TumoDefinitionId,
                ConfigurationDigest = new string('a', 64), SourceSkillId = 2359, DisplaySkillId = 1038, Level = 1,
                ManaCost = 1, ChantMilliseconds = 0, ChannelMilliseconds = 666, CastMilliseconds = 266, NormalStopMilliseconds = 1000 };
            var identity = new TumoDemoVisualIdentity(new object(), new object(), new object(), 1, 70, definition);
            Check(visual.BindAccepted188(1, identity, actor), "synthetic_current_root_188_admitted");
            var headingOwner = new object(); ConfirmHeading(actor, headingOwner, 90);
            Check(visual.Observe(1, identity, 1, 193), "actual193_consumer_starts_original_action");
            var sampler = Nodes(actor).OfType<ZhanmoSourceAnimation>().Single(a => !a.Finished);
            actor.SetMobileMotionHeading(0, false); actor._Process(.01); visual.Advance(.9);
            Check(!sampler.Finished && actor.CurrentClip == TumoPresentationProfile.ClipName && actor.SourceHeadingDegrees == 90, "old_idle_tangent_cannot_override_live_action");
            Check(visual.Observe(1, identity, 2, 194, 666) && visual.Observe(1, identity, 3, 195, 266), "real_stage_receipts_do_not_replay_action");
            visual.Advance(.1);
            Check(sampler.Finished && sampler.Completed && sampler.Age == 1 && visual.Active, "one_second_endpoint_does_not_invent197");
            Check(actor.CurrentClip == "idle" && player.CurrentAnimation.ToString().EndsWith("/d_stand2_m1", StringComparison.Ordinal), "endpoint_restores_real_equipped_stand");
            actor.SetMobileMotionHeading(0, false); actor._Process(.01);
            Check(actor.SourceHeadingDegrees == (_fixed ? 90 : 0), _fixed ? "first_idle_preserves_confirmed_cast_direction" : "baseline_first_idle_snaps_to_old_route_direction");
            var position = actor.Position;
            Check(visual.Observe(1, identity, 4, 197), "matching197_retires_same_root");
            actor.SetMobileMotionHeading(0, false); actor._Process(.01);
            Check(actor.Position == position && actor.SourceHeadingDegrees == (_fixed ? 90 : 0), "Hero197_does_not_write_pose");
            actor.UpdateState(new Vector3(1, 0, 0), true, false, true); actor.SetMobileMotionHeading(-90, true); actor._Process(.01);
            Check(actor.SourceHeadingDegrees == -90 && actor.CurrentClip == "run" && player.CurrentAnimation.ToString().EndsWith("/d_walk_m1", StringComparison.Ordinal), "new_movement_owns_heading_and_real_blade_run");
            actor.UpdateState(actor.Position, false, false, true); actor.SetMobileMotionHeading(-90, false); actor._Process(.01);
            Check(actor.SourceHeadingDegrees == -90 && actor.CurrentClip == "idle", "new_path_stop_retains_its_direction");
            if (_fixed)
            {
                var old = new object(); var current = new object();
                ConfirmHeading(actor, old, 90); ConfirmHeading(actor, current, 120); ClearHeading(actor, old);
                actor.SetMobileMotionHeading(0, false);
                Check(actor.SourceHeadingDegrees == 120, "old_scope_token_cannot_clear_new_heading_owner");
                ClearHeading(actor, current); actor.SetMobileMotionHeading(0, false);
                Check(actor.SourceHeadingDegrees == 0, "current_scope_retirement_releases_heading");
                ConfirmHeading(actor, current, 90); actor.SetSourceHeading(45); actor.SetMobileMotionHeading(-45, false);
                Check(actor.SourceHeadingDegrees == -45, "explicit_heading_revokes_blade_idle_owner");
                var replacement = new ActorView(); AddChild(replacement); replacement.Initialize(42, "", TrainingAssets.Model, Colors.White, true);
                replacement.SetProcess(false); replacement.SetMobileMotionHeading(30, false);
                Check(replacement.SourceHeadingDegrees == 30, "same_guid_new_actor_does_not_inherit_owner");
                replacement.QueueFree();
            }
            visual.Retire(); visual.QueueFree(); actor.QueueFree();
            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); SourceModelLoader.Clear();
            GD.Print($"FINALPASS BLADE_IDLE_FACING {expect} {_checks}"); GetTree().Quit(0);
        }
        catch (Exception e) { GD.PushError("FAIL BLADE_IDLE_FACING " + e); GetTree().Quit(1); }
    }
}

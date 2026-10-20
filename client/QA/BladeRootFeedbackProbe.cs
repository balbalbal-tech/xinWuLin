using Godot;
using System.Reflection;
using System.Text.Json;
using Jianxia2.Client.Business;
using Jianxia2.Client.SkillVisual;
using Jianxia2.Client.World;
namespace Jianxia2.Client.QA;

// Actual original creature and BattleTip nodes; synthetic admitted-receipt seam.
// The separate linked consumer covers the real176 codec/witness/lifecycle gates.
public partial class BladeRootFeedbackProbe : Node3D
{
    private int _checks;
    private void Check(bool value, string name)
    { if (!value) throw new InvalidOperationException(name); GD.Print("PASS BLADE_ROOT_FEEDBACK " + name); _checks++; }
    private static IEnumerable<Node> Nodes(Node root)
    { yield return root; foreach (Node child in root.GetChildren()) foreach (Node value in Nodes(child)) yield return value; }
    private static MobileCombatNumberQueue Queue(MobileCombatNumbers numbers) =>
        (MobileCombatNumberQueue)typeof(MobileCombatNumbers).GetField("_queue", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(numbers)!;
    private ActorView Creature()
    {
        var actor = new ActorView(); AddChild(actor);
        actor.Initialize(28732, "", MobileBootstrapAssets.CombatHumanoidModel, Colors.White, true);
        actor.SetProcess(false); actor.UpdateState(Vector3.Zero, false, false, true); actor._Process(.01); return actor;
    }
    public override async void _Ready()
    {
        try
        {
            var camera = new Camera3D { Position = new Vector3(0, 5, 8), Current = true }; AddChild(camera); camera.LookAt(Vector3.Zero);
            var actor = Creature();
            Check(actor.SourceMeshCount > 0 && actor.CurrentClip == "idle", "actual_original_creature_loaded");
            using (var source = JsonDocument.Parse(System.IO.File.ReadAllText(ProjectSettings.GlobalizePath(MobileBootstrapAssets.CombatHumanoidModel))))
            {
                var original = source.RootElement.GetProperty("animations").EnumerateArray()
                    .Where(a => a.GetProperty("name").GetString() is "hurt" or "death").ToArray();
                int hurtTracks = actor.TrainingClipTrackCount("hurt"), deathTracks = actor.TrainingClipTrackCount("death");
                GD.Print($"BLADE_ROOT_TRACKS sourceChannels=99 hurtEngineTracks={hurtTracks} deathEngineTracks={deathTracks}");
                // glTF channels and Godot Animation tracks are different representations.
                Check(original.Length == 2 && original.All(a => a.GetProperty("channels").GetArrayLength() == 99) &&
                    hurtTracks > 0 && deathTracks > 0, "original_hurt_and_death_tracks_present");
            }
            var position = actor.Position; float heading = actor.SourceHeadingDegrees;
            Check(AdventureView.PlayMobileBladeRootLivingHurt(actor, 40, 104, false) && actor.CurrentClip == "hurt", "positive_living_receipt_plays_original_hurt");
            Check(!actor.Dead && actor.Position == position && actor.SourceHeadingDegrees == heading, "hurt_does_not_write_life_or_pose");
            var animator = Nodes(actor).OfType<AnimationPlayer>().First();
            double part = Math.Min(.1, actor.TrainingClipLength("hurt") / 3);
            animator.Advance(part); actor._Process(part);
            Check(actor.TrainingPlaybackPosition > 0, "first_hurt_reaches_nonzero_time");
            Check(AdventureView.PlayMobileBladeRootLivingHurt(actor, 40, 64, false) &&
                actor.CurrentClip == "hurt" && actor.TrainingPlaybackPosition == 0,
                "distinct_positive_hit_restarts_same_hurt_at_frame_zero");
            animator.Advance(part); actor._Process(part);
            double playingPosition = actor.TrainingPlaybackPosition;
            Check(!AdventureView.PlayMobileBladeRootLivingHurt(actor, 0, 64, false) &&
                actor.TrainingPlaybackPosition == playingPosition, "zero_damage_does_not_restart_active_hurt");
            Check(!AdventureView.PlayMobileBladeRootLivingHurt(actor, 40, 64, true) &&
                actor.TrainingPlaybackPosition == playingPosition, "dead_entry_does_not_restart_active_hurt");
            Check(!AdventureView.PlayMobileBladeRootLivingHurt(actor, 64, 0, false) &&
                actor.TrainingPlaybackPosition == playingPosition, "fatal176_does_not_restart_active_hurt");
            Check(!actor.Dead && actor.Position == position && actor.SourceHeadingDegrees == heading,
                "repeated_hurt_preserves_authoritative_pose_and_life");
            actor._Process(actor.TrainingClipLength("hurt") + .01); actor._Process(.01);
            Check(actor.CurrentClip == "idle", "original_hurt_length_returns_to_idle");
            Check(!AdventureView.PlayMobileBladeRootLivingHurt(actor, 0, 144, false) && actor.CurrentClip == "idle", "zero_damage_does_not_invent_flinch");
            Check(!AdventureView.PlayMobileBladeRootLivingHurt(actor, 144, 0, false) && !actor.Dead && actor.CurrentClip == "idle", "fatal176_does_not_infer_death_or_start_hurt");
            // Represents the independent171 adapter update, after actual176.
            actor.UpdateState(actor.Position, false, true, true);
            Check(actor.Dead && actor.CurrentClip == "death", "independent_life_update_uses_existing_death");
            Check(!AdventureView.PlayMobileBladeRootLivingHurt(actor, 40, 104, false) && actor.CurrentClip == "death", "late_positive_receipt_never_covers_death");
            animator.Advance(Math.Min(.1, actor.TrainingClipLength("death") / 3));
            double deathPosition = actor.TrainingPlaybackPosition;
            actor.UpdateState(actor.Position, false, true, true);
            Check(!AdventureView.PlayMobileBladeRootLivingHurt(actor, 40, 104, false) &&
                actor.CurrentClip == "death" && actor.TrainingPlaybackPosition == deathPosition,
                "repeated_dead_snapshot_and_late_hurt_do_not_restart_death");

            var numbers = new MobileCombatNumbers(); AddChild(numbers); numbers.SetProcess(false);
            object owner = new(), scope = new(); bool current = true;
            numbers.Observe(0, owner, scope, 1, actor, 2, 40, () => current);
            numbers.Observe(0, owner, scope, 2, actor, 2, 40, () => current);
            numbers.Observe(0, owner, scope, 2, actor, 2, 40, () => current);
            Check(Queue(numbers).Entries.Count == 2, "equal_actual_events_survive_but_same_cursor_does_not_replay");
            // Deterministic scheduler seam only; production still uses its real clock.
            Queue(numbers).Advance(.1); Queue(numbers).Advance(.21); numbers._Process(0);
            var labels = Nodes(numbers).OfType<Label>().ToArray();
            Check(labels.Length == 2 && labels.All(l => l.Text == "40") && numbers.Diagnostic == "actual176_number", "current_corpse_receipts_create_two_real_number_nodes");
            Check(labels.All(l => l.GetThemeFontSize("font_size") == 48 && l.GetThemeConstant("outline_size") == 2), "original_font_size_and_outline_are_bound");
            Check(MobileCombatNumberStyle.Lifetime == .5 && Queue(numbers).Entries.All(e => e.Style.Rise(.25) == 100), "original_half_second_lifetime_and_100_rise_preserved");
            numbers.Observe(0, owner, scope, 3, actor, 1, 0, () => current);
            numbers.Observe(0, owner, scope, 4, actor, 2, 0, () => current);
            Queue(numbers).Advance(.1); Queue(numbers).Advance(.11); numbers._Process(0);
            labels = Nodes(numbers).OfType<Label>().Where(l => !l.IsQueuedForDeletion()).ToArray();
            Check(labels.Any(l => l.Text == "闪避") && labels.Any(l => l.Text == "0"), "real_nodes_preserve_dodge_and_numeric_zero");
            current = false; numbers._Process(0);
            Check(Queue(numbers).Entries.Count == 0, "retired_creation_clears_all_old_numbers");
            actor.QueueFree(); await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
            var next = Creature();
            Check(!next.Dead && next.CurrentClip == "idle" && next.EntityId == 28732 && Queue(numbers).Entries.Count == 0,
                "new_same_uid_actor_does_not_inherit_old_life_or_numbers");
            numbers.QueueFree(); next.QueueFree(); camera.QueueFree();
            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); SourceModelLoader.Clear();
            GD.Print($"FINALPASS BLADE_ROOT_FEEDBACK {_checks}; actual original nodes, synthetic receipt seam, no GUI claim"); GetTree().Quit(0);
        }
        catch (Exception error) { GD.PushError("FAIL BLADE_ROOT_FEEDBACK " + error); GetTree().Quit(1); }
    }
}

using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using System.Text.Json;

namespace Jianxia2.Client.SkillVisual.QA;

// Synthetic component ingress. Uses actual production adapter, original assets,
// engine Ogg decoding and live AudioStreamPlayers. This is not a real TCP test.
public partial class LuohanHitAudioAcceptance : Node3D
{
    private readonly List<string> _checks = new();
    private void Check(bool value, string name)
    { if (!value) throw new InvalidOperationException(name); _checks.Add(name); GD.Print("PASS LUOHAN_HIT_AUDIO " + name); }
    private static IEnumerable<Node> Descendants(Node node)
    { yield return node; foreach (Node child in node.GetChildren()) foreach (var next in Descendants(child)) yield return next; }
    private static AudioStreamPlayer[] Sounds(Node node) => Descendants(node).OfType<AudioStreamPlayer>()
        .Where(a => !a.IsQueuedForDeletion()).ToArray();
    public override async void _Ready()
    {
        string output = OS.GetEnvironment("LUOHAN_HIT_AUDIO_OUTPUT");
        try
        {
            if (output.Length == 0) throw new InvalidOperationException("explicit_output_required");
            Directory.CreateDirectory(output);
            AddChild(new SourceRenderOrder());
            TrainingAssets.Verify(ProjectSettings.GlobalizePath("res://"), CancellationToken.None);
            ActiveSkillMonsterAssets.Verify();
            ActorView Actor(uint id, string model, Vector3 position)
            { var actor = new ActorView(); AddChild(actor); actor.Initialize(id, "", model, Colors.White, true); actor.UpdateState(position, false, false, true); return actor; }
            var caster = Actor(8100, "res://assets/characters/player_unity_1011.gltf", Vector3.Zero);
            var target = Actor(8101, ActiveSkillMonsterAssets.Model, Vector3.Right);
            var other = Actor(8102, ActiveSkillMonsterAssets.Model, Vector3.Left);
            ActiveSkillMonsterAssets.VerifyLoaded(target); ActiveSkillMonsterAssets.VerifyLoaded(other);
            var adapter = new ActiveSkillVisualAdapter { AutomaticAdvance = false }; AddChild(adapter);
            var fence = new SkillVisualFence(8100, 1, 1);
            var casterKey = new SkillVisualActor(8100, 1); var targetKey = new SkillVisualActor(8101, 1); var otherKey = new SkillVisualActor(8102, 1);
            Check(adapter.Activate(fence) && adapter.BindActor(casterKey, caster) && adapter.BindActor(targetKey, target) && adapter.BindActor(otherKey, other), "actual_original_actors_and_production_adapter");
            ActiveSkillVisualEvent Event(string cast, long id, ActiveSkillVisualPhase phase, int slot = 0, int stage = 35, SkillVisualActor? who = null, bool lethal = false) =>
                new(fence, cast, id, 35, stage, stage == 35 ? 11069 : 0, ActiveSkillVisualAdapter.WholeContract, casterKey, who ?? targetKey, phase,
                    slot == 0 ? "" : $"{cast}:{slot}", slot, lethal);
            bool Apply(string cast, long id, ActiveSkillVisualPhase phase, int slot = 0, int stage = 35, SkillVisualActor? who = null, bool lethal = false) => adapter.Apply(Event(cast, id, phase, slot, stage, who, lethal));
            Check(!Apply("no-cast", 1, ActiveSkillVisualPhase.TargetHurt, 1) && Sounds(adapter).Length == 0, "hurt_without_matching_damage_silent");
            Check(Apply("first", 10, ActiveSkillVisualPhase.CastAccepted) && Sounds(adapter).Length == 0, "cast_and_chant_silent");
            Check(Apply("first", 11, ActiveSkillVisualPhase.DamageApplied, 1) && Sounds(adapter).Length == 0, "damage_marker_waits_for_paired_hurt");
            Check(Apply("first", 12, ActiveSkillVisualPhase.TargetHurt, 1), "paired_root_hurt_accepted");
            Check(Sounds(adapter).Length == 1, "paired_root_hurt_allocates_one_original_hit_sound");
            var first = Sounds(adapter).Single();
            Check(first.Playing && first.Stream is AudioStreamOggVorbis { Loop: false } && first.PitchScale == 1 && first.VolumeDb == 0 && first.Bus == "Master", "actual_ogg_player_started_with_unmodified_pitch_volume");
            Check(first.Stream!.GetLength() > .3 && first.Stream!.GetLength() < .5, "original_ogg_duration_decoded");
            Check(!Apply("first", 12, ActiveSkillVisualPhase.TargetHurt, 1) && Sounds(adapter).Length == 1, "replayed_receipt_does_not_allocate_or_restart");
            Check(!Apply("first", 13, ActiveSkillVisualPhase.TargetHurt, 1) && Sounds(adapter).Length == 1, "different_event_without_new_damage_is_silent");
            Check(Apply("first", 14, ActiveSkillVisualPhase.DamageApplied, 2) && Apply("first", 15, ActiveSkillVisualPhase.TargetHurt, 2) && Sounds(adapter).Length == 2, "second_legitimate_root_impact_same_cast_not_suppressed");
            Check(Apply("first", 16, ActiveSkillVisualPhase.LogicalStage, 3, 177) && Apply("first", 17, ActiveSkillVisualPhase.DamageApplied, 3, 177) && Apply("first", 18, ActiveSkillVisualPhase.TargetHurt, 3, 177) && Sounds(adapter).Length == 2, "unmapped_child177_does_not_borrow_root_audio_new_boundary");
            Check(Apply("first", 19, ActiveSkillVisualPhase.CastCompleted) && Sounds(adapter).Length == 2, "completion_does_not_replay_audio");
            Check(Apply("other", 20, ActiveSkillVisualPhase.CastAccepted, who: otherKey) && Apply("other", 21, ActiveSkillVisualPhase.DamageApplied, 1, who: otherKey) && Apply("other", 22, ActiveSkillVisualPhase.TargetHurt, 1, who: otherKey) && Sounds(adapter).Length == 3, "two_targets_independent_cast_events_no_sound_name_throttle");
            Check(Apply("other", 23, ActiveSkillVisualPhase.CastCompleted, who: otherKey) && Sounds(adapter).Length == 3, "independent_cast_completion_keeps_each_audio_once");
            Check(Apply("miss", 30, ActiveSkillVisualPhase.CastAccepted) && Apply("miss", 31, ActiveSkillVisualPhase.CastMissed, 1) && Sounds(adapter).Length == 3, "miss_is_silent");
            Check(Apply("miss", 32, ActiveSkillVisualPhase.LogicalStage, 3, 178) && Apply("miss", 33, ActiveSkillVisualPhase.DamageApplied, 3, 178) && Apply("miss", 34, ActiveSkillVisualPhase.TargetHurt, 3, 178) && Sounds(adapter).Length == 3, "unmapped_child178_does_not_borrow_root_audio_new_boundary");
            Check(!adapter.Apply(Event("missing", 39, ActiveSkillVisualPhase.CastAccepted) with { Target = new(9999, 1) }) && Sounds(adapter).Length == 3, "missing_target_entity_silent");
            Check(!adapter.Apply(Event("bad", 40, ActiveSkillVisualPhase.CastAccepted) with { Target = new(8101, 99) }) && Sounds(adapter).Length == 3, "stale_target_generation_silent");
            Check(!adapter.Apply(Event("bad", 41, ActiveSkillVisualPhase.CastAccepted) with { UnityPresentationId = 11070 }) && Sounds(adapter).Length == 3, "other_presentation_identity_silent");
            var beforeCancel = Sounds(adapter); adapter.CancelCast("first");
            Check(beforeCancel.Take(2).All(s => !s.Playing && s.IsQueuedForDeletion()) && Sounds(adapter).Length == 1, "cancel_stops_only_owned_audio_immediately");
            adapter.CancelCast("first"); adapter.Advance(0); adapter.Advance(0);
            Check(Sounds(adapter).Length == 1 && beforeCancel[2].Playing, "repeated_cancel_and_advance_preserve_unrelated_target_audio");
            Check(!Apply("first", 42, ActiveSkillVisualPhase.TargetHurt, 1) && Sounds(adapter).Length == 1, "late_cancelled_hurt_silent");
            var otherSound = Sounds(adapter).Single(); adapter.RetireActor(otherKey);
            Check(!otherSound.Playing && otherSound.IsQueuedForDeletion() && Sounds(adapter).Length == 0, "actor_retirement_stops_owned_audio");
            Check(adapter.SeedPendingCast(Event("resume", 50, ActiveSkillVisualPhase.CastAccepted), new[] { Event("resume", 51, ActiveSkillVisualPhase.DamageApplied, 1), Event("resume", 52, ActiveSkillVisualPhase.TargetHurt, 1) }) && Sounds(adapter).Length == 0, "snapshot_history_no_audio_replay");
            Check(Apply("resume", 53, ActiveSkillVisualPhase.DamageApplied, 2) && Apply("resume", 54, ActiveSkillVisualPhase.TargetHurt, 2) && Sounds(adapter).Length == 1, "future_root_hit_after_snapshot_not_swallowed");
            var resumed = Sounds(adapter).Single(); adapter.Invalidate();
            Check(!resumed.Playing && resumed.IsQueuedForDeletion() && Sounds(adapter).Length == 0 && !adapter.Activate(fence), "disconnect_or_page_exit_stops_sound_and_fences_epoch");
            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
            fence = fence with { SelectionEpoch = 2 };
            Check(adapter.Activate(fence) && adapter.BindActor(casterKey, caster) && adapter.BindActor(targetKey, target), "new_epoch_rebinds_without_history_playback");
            Check(Apply("lethal", 60, ActiveSkillVisualPhase.CastAccepted) && Apply("lethal", 61, ActiveSkillVisualPhase.DamageApplied, 1, lethal: true) && Apply("lethal", 62, ActiveSkillVisualPhase.TargetHurt, 1, lethal: true), "lethal_root_hurt_has_audio");
            var lethalSound = Sounds(adapter).Single();
            Check(Apply("lethal", 63, ActiveSkillVisualPhase.TargetDied, 1, lethal: true) && Sounds(adapter).Length == 1 && lethalSound.Playing, "death_receipt_no_extra_audio_or_cutoff");
            // This audio is listener-local (the pinned Play(audioID) overload), not target-distance attenuated.
            caster.UpdateState(new Vector3(1000, 0, 0), false, false, true); adapter.Advance(0);
            Check(lethalSound.Playing, "presentation_does_not_invent_target_distance_cutoff");
            RemoveChild(target); AddChild(target);
            Check(!lethalSound.Playing && lethalSound.IsQueuedForDeletion() && Sounds(adapter).Length == 0, "same_frame_target_detach_reentry_stops_sound_without_poll");
            RemoveChild(target); AddChild(target);
            Check(Sounds(adapter).Length == 0, "repeated_target_tree_exit_after_retirement_is_idempotent");
            adapter.Advance(0); target.ReconcileActiveSkillLife(false); caster.UpdateState(Vector3.Zero, false, false, true);
            adapter.Invalidate(); await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
            var module = new LuohanUnityVisuals { AutomaticAdvance = false }; AddChild(module);
            var lowFence = new SkillVisualFence(8100, 1, 1); Check(module.Activate(lowFence), "bounded_module_context");
            // Keep all children inside a single synchronous frame, so natural audio completion cannot alter capacity.
            Check(module.PlayChant(lowFence, 90, 90, caster), "capacity_chant_reserves_one_node");
            for (int i = 0; i < 15; i++) Check(module.PlayImpact(lowFence, 100 + i, 100 + i, caster, target), "capacity_two_node_pair_" + i);
            int receipts = module.AcceptedEventCount;
            Check(module.ActiveCount == 31 && !module.PlayImpact(lowFence, 199, 199, caster, target) && module.ActiveCount == 31 && module.AcceptedEventCount == receipts && Sounds(module).Length == 15, "one_free_slot_rejects_impact_and_sound_atomically");
            var capacitySounds = Sounds(module); module.Invalidate();
            Check(capacitySounds.All(s => !s.Playing && s.IsQueuedForDeletion()) && module.ActiveCount == 0, "capacity_cleanup_stops_all_sounds");
            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
            Check(module.Activate(lowFence with { SelectionEpoch = 2 }) && module.PlayImpact(lowFence with { SelectionEpoch = 2 }, 198, 198, caster, target), "repeat_cleanup_fixture_starts_original_audio");
            var repeated = Sounds(module).Single();
            module.CancelCast(198); module.CancelCast(198); module.Advance(0); module.Advance(0);
            Check(!repeated.Playing && repeated.IsQueuedForDeletion() && module.ActiveCount == 0 && module.ActiveCount == 0, "repeat_cancel_stop_and_prune_are_idempotent");
            RemoveChild(target); AddChild(target); RemoveChild(target); AddChild(target);
            Check(Sounds(module).Length == 0 && module.ActiveCount == 0, "double_tree_exit_after_cancel_has_no_owned_subscription");
            Check(module.Activate(lowFence with { SelectionEpoch = 2 }) && module.PlayImpact(lowFence with { SelectionEpoch = 2 }, 200, 200, caster, target), "natural_completion_audio_started");
            var removedCasterSound = Sounds(module).Single();
            RemoveChild(caster); AddChild(caster);
            Check(!removedCasterSound.Playing && removedCasterSound.IsQueuedForDeletion() && Sounds(module).Length == 0, "same_frame_caster_detach_reentry_stops_sound_without_poll");
            RemoveChild(caster); AddChild(caster); module.CancelCast(200); module.CancelCast(200);
            Check(module.ActiveCount == 0 && module.ActiveCount == 0, "double_caster_tree_exit_then_cancel_and_prune_are_idempotent");
            Check(!module.PlayImpact(lowFence with { SelectionEpoch = 2 }, 200, 201, caster, target), "reentered_caster_cannot_replay_retired_cast");
            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
            Check(module.PlayImpact(lowFence with { SelectionEpoch = 2 }, 202, 202, caster, target), "new_explicit_cast_after_reentry_plays_normally");
            var natural = Sounds(module).Single();
            await ToSignal(GetTree().CreateTimer(1.2), SceneTreeTimer.SignalName.Timeout);
            Check(!GodotObject.IsInstanceValid(natural) || natural.IsQueuedForDeletion(), "natural_audio_finished_releases_player");
            module.Advance(1.5); Check(module.ActiveCount == 0, "effect_lifetime_leaves_no_audio_or_visual_nodes");
            module.Advance(0); module.Invalidate(); module.Invalidate();
            Check(module.ActiveCount == 0 && Sounds(module).Length == 0, "natural_completion_then_repeated_invalidate_is_idempotent");
            adapter.Invalidate(); module.QueueFree(); adapter.QueueFree(); caster.QueueFree(); target.QueueFree(); other.QueueFree();
            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); SourceModelLoader.Clear();
            File.WriteAllText(Path.Combine(output, "report.json"), JsonSerializer.Serialize(new { passed = true, count = _checks.Count, checks = _checks,
                scope = "synthetic component ingress; actual Godot Ogg decoder and player; no TCP, video or native Unity/GS execution", audioDriver = "Dummy requested by runner; playback completion verified",
                engine = Engine.GetVersionInfo()["string"].AsString(), display = DisplayServer.GetName() }, new JsonSerializerOptions { WriteIndented = true }));
            GetTree().Quit(0);
        }
        catch (Exception error)
        {
            GD.PushError(error.ToString());
            if (output.Length > 0) File.WriteAllText(Path.Combine(output, "report.json"), JsonSerializer.Serialize(new { passed = false, count = _checks.Count, checks = _checks, error = error.ToString() }, new JsonSerializerOptions { WriteIndented = true }));
            GetTree().Quit(1);
        }
    }
}

using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Shared;
using System.Text.Json;
namespace Jianxia2.Client.QA;

// Explicit synthetic presentation-boundary fixture, never gameplay evidence
// or footage. It drives the production model view under the headless engine.
public partial class WantedCombatReplayAcceptance : Node
{
    public override async void _Ready()
    {
        int assertions = 0; WantedCombatView? view = null;
        void Check(bool ok, string name) { assertions++; if (!ok) throw new InvalidOperationException(name); GD.Print("PASS WANTED_COMBAT_REPLAY " + name); }
        async Task Until(Func<bool> condition)
        {
            var end = DateTime.UtcNow.AddSeconds(20);
            while (!condition()) { if (DateTime.UtcNow >= end) throw new TimeoutException("wanted_replay_fixture_timeout"); await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); }
        }
        WantedCombatStatsView Stats(int hp) => new(hp, 10, 21, 100, 10, 2, 0, 0, 0);
        WantedCombatEntityView Entity(long id, long generation = 1) => new(id, generation, 1036, "companion", "explicit replay fixture", "qa-synthetic-target", 1,
            "NEW synthetic replay boundary", Stats(80), 100, 5000, 6000, "fighting", 80, 80, null, false, true);
        WantedCombatSnapshot Snapshot(long revision, long cursor, params WantedCombatEntityView[] entities) => new(1, revision, revision, "qa-synthetic-replay", 1, new string('a', 64),
            new("qa-synthetic-player", 1, "NEW synthetic replay boundary", Stats(100), 100, 100, 100, 5000, 6000, 90, 1000, 1_000_000, "qa-no-level-change"), entities, cursor);
        WantedCombatEventView Strike(long sequence, long id, long generation = 1) => new(sequence, "miss", id, generation, "player", "target", false, 0, 80, 80, "explicit synthetic replay boundary");
        try
        {
            view = new WantedCombatView(); AddChild(view); view.Bind(1);
            await Until(() => view.IsReady || view.Phase == "failed");
            Check(view.IsReady, "production_loader_ready_for_explicit_synthetic_replay_fixture");
            view.Apply(Snapshot(1, 0, Entity(11), Entity(12)), [], replay: false);
            Check(view.Targets.Count == 2 && view.Targets.Values.All(actor => actor.SourceMeshCount == 4), "both_fixture_identities_own_loaded_source_models");
            view.Apply(Snapshot(2, 2, Entity(11), Entity(12)), [Strike(1, 11), Strike(2, 12)], replay: true);
            Check(view.Replaying && view.Player!.CurrentClip == "attack", "A_is_playing_while_B_is_queued");
            var expired = Snapshot(3, 2, Entity(11), Entity(12) with { Status = "expired", CanAttack = false });
            view.Apply(expired, [], replay: true);
            Check(view.IsReady && !view.Replaying && view.Targets.Count == 1 && !view.Targets.ContainsKey((12, 1)), "queued_B_expiry_cancels_stale_suffix_without_presentation_failure");
            for (int step = 0; step < 8; step++) view._Process(5);
            Check(ReferenceEquals(view.Snapshot, expired) && view.Player!.CurrentClip == "idle" && view.Snapshot.Player!.Hp == 100,
                "later_process_steps_preserve_actual_snapshot_and_do_not_index_retired_B");

            view.Apply(Snapshot(4, 2, Entity(11), Entity(12, 2)), [], replay: false);
            view.Apply(Snapshot(5, 4, Entity(11), Entity(12, 2)), [Strike(3, 11), Strike(4, 12, 2)], replay: true);
            view.Apply(Snapshot(6, 4, Entity(11), Entity(12, 3)), [], replay: true);
            Check(view.IsReady && !view.Replaying && view.Targets.ContainsKey((12, 3)) && !view.Targets.ContainsKey((12, 2)) && view.Targets[(12, 3)].CurrentClip == "idle",
                "queued_B_generation_replacement_cannot_borrow_old_animation");

            view.Apply(Snapshot(7, 6, Entity(11), Entity(12, 3)), [Strike(5, 11), Strike(6, 12, 3)], replay: true);
            view.Apply(Snapshot(8, 6, Entity(12, 3)), [], replay: true);
            Check(view.IsReady && !view.Replaying && view.Targets.Count == 1 && view.Player!.CurrentClip == "idle", "current_A_removal_also_retires_replay");

            view.Apply(Snapshot(9, 6, Entity(11), Entity(12, 3)), [], replay: false);
            view.Apply(Snapshot(10, 7, Entity(11), Entity(12, 3)), [Strike(7, 11)], replay: true);
            view._Process(.6);
            view.Apply(Snapshot(11, 8, Entity(11), Entity(12, 3)), [Strike(8, 12, 3)], replay: true);
            Check(view.Replaying && view.Player!.CurrentClip == "attack", "valid_future_B_appends_without_cancelling_A");
            view._Process(.5);
            Check(view.Replaying && view.Player!.CurrentClip == "idle", "append_preserves_A_elapsed_clip_time");
            for (int step = 0; step < 10; step++) view._Process(5);
            Check(view.IsReady && !view.Replaying && view.Targets.Count == 2, "valid_A_B_queue_finishes_without_stale_identity");
            view.Clear();
            Check(view.CreatedScenes == view.ReleasedScenes && view.Targets.Count == 0 && !view.Replaying, "replay_fixture_releases_all_models");
            var report = JsonSerializer.Serialize(new { success = true, assertions, mode = "explicit-synthetic-replay-queue-identity-boundary",
                uiRendered = false, actualCombatTested = false, sourceModelsLoaded = true,
                limits = "Synthetic identities and events used only for headless negative presentation tests; no live host, source callback, gameplay or video claim." }, new JsonSerializerOptions { WriteIndented = true });
            string path = OS.GetEnvironment("WANTED_COMBAT_REPLAY_REPORT"); if (path.Length > 0) File.WriteAllText(path, report + "\n"); GD.Print(report); GetTree().Quit(0);
        }
        catch (Exception error) { GD.PrintErr("WANTED_COMBAT_REPLAY_FAILED " + error); GetTree().Quit(1); }
        finally { if (view is not null && GodotObject.IsInstanceValid(view)) { view.Clear(false); view.GetParent()?.RemoveChild(view); view.QueueFree(); } }
    }
}

using Godot;
using Jianxia2.Client.Business;
using System.Text.Json;
namespace Jianxia2.Client.QA;

// Loader/cancellation acceptance only. No target or HP is fabricated here.
public partial class WantedCombatViewAcceptance : Node
{
    public override async void _Ready()
    {
        int assertions = 0; WantedCombatView? view = null;
        void Check(bool ok, string name) { assertions++; if (!ok) throw new InvalidOperationException(name); GD.Print("PASS WANTED_COMBAT_VIEW " + name); }
        async Task Until(Func<bool> condition)
        {
            var end = DateTime.UtcNow.AddSeconds(20);
            while (!condition()) { if (DateTime.UtcNow >= end) throw new TimeoutException("wanted_view_test_timeout"); await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); }
        }
        try
        {
            var before = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            view = new WantedCombatView(); AddChild(view);
            view.BeforeBuild = async stop => { before.TrySetResult(); await release.Task.WaitAsync(stop); };
            view.Bind(1); await Until(() => before.Task.IsCompleted);
            Check(view.Phase == "loading" && view.CreatedScenes == 0 && view.Targets.Count == 0 && view.Player is null, "no_model_or_entity_before_authoritative_snapshot");
            view.Clear(); release.TrySetResult(); await Until(() => view.ActiveLoads == 0);
            Check(view.Phase == "hidden" && view.CreatedScenes == 0 && view.Targets.Count == 0, "clear_before_build_prevents_late_scene");
            view.BeforeBuild = null;
            var publishing = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            var publishRelease = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            view.BeforePublish = async stop => { publishing.TrySetResult(); await publishRelease.Task.WaitAsync(stop); };
            view.Bind(1); await Until(() => publishing.Task.IsCompleted);
            Check(view.CreatedScenes == 1 && !view.IsReady && view.Targets.Count == 0, "candidate_hidden_before_publication");
            view.Clear(); publishRelease.TrySetResult(); await Until(() => view.ActiveLoads == 0);
            Check(view.ReleasedScenes == view.CreatedScenes && !view.IsReady, "clear_before_publish_releases_candidate");
            view.BeforePublish = null;
            view.Bind(1); await Until(() => view.IsReady || view.Phase == "failed");
            Check(view.IsReady && view.Player is null && view.Targets.Count == 0 && view.Snapshot is null, "empty_authoritative_view_never_invents_combatants");
            view.Clear(); Check(view.ReleasedScenes == view.CreatedScenes && !view.Replaying, "repeat_navigation_releases_scene_and_replay");
            view.VerifyOverride = (_, _) => throw new InvalidDataException("explicit_expected_asset_failure");
            view.Bind(1); await Until(() => view.ActiveLoads == 0);
            Check(view.Phase == "failed" && view.Player is null && view.Targets.Count == 0 && view.ReleasedScenes == view.CreatedScenes, "asset_failure_fails_closed_without_substitute");
            view.VerifyOverride = null;
            view.Bind(1); view.Bind(1); view.Clear(); await Until(() => view.ActiveLoads == 0);
            Check(view.Phase == "hidden" && view.CreatedScenes == view.ReleasedScenes, "overlapping_rebind_generations_cannot_resurrect_scene");
            Check(Jianxia2.Client.UI.SourceFonts.CachedFontCount == 0, "no_original_ui_or_font_dependency");
            var report = JsonSerializer.Serialize(new { success = true, assertions, mode = "production-wanted-view-loader-and-cancellation",
                uiRendered = false, actualCombatTested = false, sourceAssetsVerified = true,
                limits = "No fabricated target/HP; no real host, source callback, rendered character or gameplay acceptance." }, new JsonSerializerOptions { WriteIndented = true });
            string path = OS.GetEnvironment("WANTED_COMBAT_VIEW_REPORT"); if (path.Length > 0) File.WriteAllText(path, report + "\n"); GD.Print(report);
            GetTree().Quit(0);
        }
        catch (Exception error) { GD.PrintErr("WANTED_COMBAT_VIEW_FAILED " + error); GetTree().Quit(1); }
        finally { if (view is not null && GodotObject.IsInstanceValid(view)) { view.Clear(false); view.GetParent()?.RemoveChild(view); view.QueueFree(); } }
    }
}

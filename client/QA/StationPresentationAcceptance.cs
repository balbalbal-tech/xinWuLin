using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using Jianxia2.Shared;
using System.Text.Json;
namespace Jianxia2.Client.QA;

// Explicit engine lifecycle tests. Controlled asynchronous gates are test-only;
// source resources are really parsed/rendered. Live server/mouse QA is separate.
public partial class StationPresentationAcceptance : Node
{
    private int _assertions;
    private readonly List<string> _scenarios = [];
    private void Check(bool value, string label) { _assertions++; if (!value) throw new InvalidOperationException(label); }
    private void Pass(string label) { _scenarios.Add(label); GD.Print("PASS " + label); }
    private async Task Until(Func<bool> condition)
    {
        var deadline = DateTime.UtcNow.AddSeconds(90);
        while (!condition()) { if (DateTime.UtcNow > deadline) throw new TimeoutException("station_engine_condition_timeout"); await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); }
    }
    private async Task Frames(int count = 3) { for (int i = 0; i < count; i++) await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); }
    internal static BusinessActorState State(uint id = 1) => new()
    {
        CharacterId = id, Generation = 1, Name = "隔离站点测试", Level = 90, GsMap = 100, X = 1607, Y = 2970, MapName = "泉州",
        CanContactLiFengShou = true, Cash = 10400000, Saved = true, InitializationProvenance = "new-test-fixture",
        PresentationStation = new(BusinessPresentationContract.StationId, BusinessPresentationContract.Version, BusinessPresentationContract.ConfigurationSha256)
    };
    public override async void _Ready()
    {
        try { await Run(); GetTree().Quit(0); }
        catch (Exception ex) { GD.PrintErr("STATION_ACCEPTANCE_FAILED " + ex); GetTree().Quit(1); }
    }
    private async Task Run()
    {
        int Registry() => ((System.Collections.IDictionary)typeof(SourceRenderOrder).GetField("Entries", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic)!.GetValue(null)!).Count;
        int baseline = Registry();
        string project = ProjectSettings.GlobalizePath("res://");
        var assets = await Task.Run(() => StationAssets.Verify(project, CancellationToken.None));
        Check(assets.ModelPath.EndsWith("npc_10088.gltf") && assets.X == 125.55599975585938f && assets.Z == 52.40060043334961f, "pinned source closure and candidate anchor verified");
        Pass("verify-all-895-source-assets-and-original-font");
        var state = State();
        Check(StationAssets.Eligible(state), "exact finite descriptor eligible");
        foreach (var rejected in new[] { state with { CharacterId = 0 }, state with { Generation = 0 }, state with { CanContactLiFengShou = false }, state with { X = 1608 }, state with { GsMap = 718 }, state with { PresentationStation = null }, state with { PresentationStation = state.PresentationStation! with { Version = 2 } }, state with { PresentationStation = state.PresentationStation! with { ConfigurationSha256 = new string('0', 64) } }, state with { PresentationStation = state.PresentationStation! with { Id = "unrecognized" } } }) Check(!StationAssets.Eligible(rejected), "ineligible state does not bind scene");
        Pass("identity-map-station-grant-version-hash-required");
        var view = new StationView { VerifyOverride = (_, _) => Task.FromResult(assets) }; AddChild(view);
        var phases = new List<string>(); view.Changed += (phase, _) => phases.Add(phase);
        view.Bind(state, 1); await Until(() => view.IsReady && view.ActiveLoads == 0); await Frames();
        Check(view.Character == 1 && view.CreatedScenes == 1 && view.ReleasedScenes == 0, "real owned source scene created once");
        var point = view.NpcScreenPoint!.Value;
        Check(view.HitNpc(point) && !view.HitNpc(new(-1000, -1000)), "real mesh projection drives finite pointer affordance");
        view.Bind(state with { Revision = 99, Cash = 400000 }, 1);
        Check(view.IsReady && view.CreatedScenes == 1, "economic updates do not rebuild or change owner");
        Pass("real-source-scene-npc-hit-and-same-owner-refresh");

        view.Bind(state with { GsMap = 718, X = 1708, Y = 3405, CanContactLiFengShou = false, PresentationStation = null }, 1); await Frames();
        Check(!view.IsReady && view.Phase == "hidden" && view.CreatedScenes == view.ReleasedScenes && !view.HitNpc(point), "unsupported map removes previous scene and hit target");
        Check(Registry() == baseline, "clear retires static render entries without another map process");
        Pass("transfer-clears-old-scene-and-pointer-target");

        var beforeBuild = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously); bool waiting = false;
        view.BeforeBuild = stop => { waiting = true; return beforeBuild.Task.WaitAsync(stop); };
        view.Bind(state, 2); await Until(() => waiting); view.Clear(); await Until(() => view.ActiveLoads == 0); beforeBuild.SetResult(); await Frames();
        Check(!view.IsReady && view.Character == 0 && view.CreatedScenes == 1, "cancel before construction never publishes or creates");
        Pass("slow-verification-result-cancel-before-build");

        var late = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously); waiting = false;
        // Deliberately ignores cancellation until released, modeling a late dependency.
        view.BeforeBuild = _ => { waiting = true; return late.Task; };
        view.Bind(state, 3); await Until(() => waiting); view.Clear(false); view.BeforeBuild = null;
        view.Bind(State(2), 4); Check(view.Character == 2 && !view.IsReady, "new owner replaces binding immediately");
        late.SetResult(); await Until(() => view.IsReady && view.ActiveLoads == 0);
        Check(view.Character == 2 && view.CreatedScenes == 2 && phases.Count(x => x == "ready") == 2, "late old role cannot publish into newer role");
        Pass("late-old-owner-result-does-not-reopen-scene");

        view.VerifyOverride = (_, _) => Task.FromException<StationAssets>(new InvalidDataException("injected_resource_integrity_failure"));
        view.Bind(State(3), 5); await Until(() => view.ActiveLoads == 0); await Frames();
        Check(view.Phase == "failed" && !view.IsReady && view.CreatedScenes == view.ReleasedScenes && phases.Last() == "failed", "source error cleans prior owner and reports fallback");
        Check(phases.TakeLast(2).SequenceEqual(new[] { "loading", "failed" }) && Registry() == baseline, "immediate failure cannot regress to loading and clears registry");
        Pass("resource-failure-clears-previous-scene");

        view.VerifyOverride = (_, _) => Task.FromResult(assets); waiting = false;
        var privateGate = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        view.BeforePublish = stop => { waiting = true; return privateGate.Task.WaitAsync(stop); };
        view.Bind(state, 6); await Until(() => waiting);
        Check(!view.IsReady && view.CreatedScenes == 3 && view.ReleasedScenes == 2, "private candidate never exposed before acceptance");
        view.Clear(); await Until(() => view.ActiveLoads == 0); privateGate.SetResult(); await Frames();
        Check(view.CreatedScenes == view.ReleasedScenes && !view.IsReady, "cancel private loaded scene releases all owned nodes");
        Check(Registry() == baseline, "private cancellation clears static render registry");
        Pass("cancel-after-real-map-build-before-publication");

        waiting = false; var exitGate = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        view.BeforePublish = _ => { waiting = true; return exitGate.Task; };
        view.Bind(state, 7); await Until(() => waiting); RemoveChild(view); Check(Registry() == baseline, "owner exit immediately clears registry before private dependency returns"); view.QueueFree(); await Frames(); exitGate.SetResult(); await Until(() => view.ActiveLoads == 0); await Frames();
        Check(!view.IsReady && view.CreatedScenes == view.ReleasedScenes, "tree exit with uncooperative dependency cleans private candidate");
        Pass("scene-owner-exit-cancels-late-publication");

        var reentrant = new StationView { VerifyOverride = (_, _) => Task.FromResult(assets) }; AddChild(reentrant);
        reentrant.Changed += (phase, _) => { if (phase == "loading") { RemoveChild(reentrant); reentrant.QueueFree(); } };
        reentrant.Bind(state, 8); await Until(() => reentrant.ActiveLoads == 0); await Frames();
        Check(!reentrant.IsReady && reentrant.CreatedScenes == 0, "loading notice can synchronously retire owner without disposed semaphore race");
        Check(Registry() == baseline, "all source entries returned to baseline");
        Pass("synchronous-loading-notice-retirement");

        var gesture = new SourceClickGesture(); var press = new InputEventMouseButton { ButtonIndex = MouseButton.Left, Pressed = true, Position = point }; var release = new InputEventMouseButton { ButtonIndex = MouseButton.Left, Pressed = false, Position = point };
        gesture.Observe(press); gesture.Begin(press); gesture.Cancel(); gesture.Observe(release);
        Check(!gesture.TryRelease(release), "old role press cannot activate new role release");
        Pass("owner-change-cancels-held-pointer-gesture");
        var main = new BusinessMain(); AddChild(main); int controllerAssertions = await main.RunStationControllerAcceptance(); RemoveChild(main); main.QueueFree(); await Frames();
        Pass("authenticated-controller-cancellation-and-failure-menu-cleanup");
        var report = JsonSerializer.Serialize(new { scenarios = _scenarios.Count, assertions = _assertions, controllerAssertions, passed = _scenarios, sourceAssets = 895, sourceBytes = 74751853, realPixelScreenshotVerified = false, boundary = "real Godot source scene plus controlled lifecycle gates; separate real TCP/mouse acceptance required" }, new JsonSerializerOptions { WriteIndented = true });
        string output = OS.GetEnvironment("STATION_QA_REPORT"); if (output.Length > 0) File.WriteAllText(output, report + "\n"); GD.Print(report);
    }
}

using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
using System.Text.Json;
namespace Jianxia2.Client.QA;

// Explicit deterministic application-frame ingress; no claim of live Host AOI.
public partial class OrdinaryObjectsAcceptance : Node
{
    private static readonly ObjGuid Hero = ObjGuid.Create(1, 11);
    private static readonly InstGuid Instance = InstGuid.Create(1, 25, 1);
    private readonly List<string> passed = [];
    private void Check(bool ok, string name)
    { if (!ok) throw new InvalidOperationException(name); passed.Add(name); GD.Print("PASS ORDINARY_GODOT " + name); }
    private async Task Until(Func<bool> condition, string name)
    {
        long limit = System.Environment.TickCount64 + 120000;
        while (!condition())
        { if (System.Environment.TickCount64 > limit) throw new TimeoutException(name); await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); }
    }
    private static Packet Create(ObjGuid guid, string name, float x)
    {
        ObjectCreateBody body;
        if (guid.TypeId == 10)
            body = new CreatureCreateBody { Creature = new() { SpawnId = 24849, NameOverride = name },
                Unit = new() { CharPrototypeId = 1116 }, Locatable = new() { ModelId = 4075 } };
        else body = new PlayerCreateBody { Player = new() { CreateConfigId = 1011, Name = name }, Unit = new() { CharPrototypeId = 900 } };
        body.Values32[4] = 80; body.Locatable.InstanceGuidConsumedDiscarded = Instance;
        body.Locatable.Position = new(x, 0, 79); body.Locatable.Direction = new(0, 0, 1);
        return MobileWorldCodec.EncodeCreateObject(new(guid, body), Hero);
    }
    public override async void _Ready()
    {
        string? output = null; AdventureView? view = null; bool success = false; string? errorKind = null;
        try
        {
            var args = OS.GetCmdlineUserArgs(); int index = Array.IndexOf(args, "--ordinary-qa-output");
            if (index < 0 || index + 1 >= args.Length) throw new InvalidOperationException("fresh_absolute_output_required");
            string requestedOutput = args[index + 1];
            if (!Path.IsPathRooted(requestedOutput) || Directory.Exists(requestedOutput) || File.Exists(requestedOutput))
                throw new InvalidOperationException("fresh_absolute_output_required");
            Directory.CreateDirectory(requestedOutput);
            output = requestedOutput; // Only a successfully created fresh output is owned by this run.
            view = new AdventureView(); AddChild(view);
            var map = new MobileMapPresentation(Guid.NewGuid(), 1, 1, Hero, Instance, new(74, 0, 79));
            view.ApplyMobileBootstrap(new(map, true, null, new Dictionary<ObjGuid, MobileNpcPresentation>()));
            await Until(() => view.GeometryReady, "real_geometry");
            var adapter = view.AttachOrdinaryObjects(8);
            var a = ObjGuid.Create(24849, 10); var b = ObjGuid.Create(24850, 10); var p = ObjGuid.Create(2, 11);
            adapter.Receive(Create(a, "野叟", 74)); adapter.Receive(Create(b, "受控模板副本", 75)); adapter.Receive(Create(p, "远端角色", 76));
            await Until(() => adapter.ActorCount == 3 || adapter.Failure is not null, "three_real_actors");
            Check(adapter.Failure is null && adapter.ActorCount == 3, "three_actual_actor_nodes_beyond_fixture_cap");
            Check(adapter.Actor(a)!.SourceMeshCount > 0 && adapter.Actor(p)!.SourceMeshCount > 0, "actual_source_meshes_loaded");
            ulong actorId = adapter.Actor(a)!.GetInstanceId(); var entry = adapter.Scope.Registry.FindController(a)!; var token = entry.CreationIdentity;
            adapter.Receive(Create(a, "刷新名称", 77));
            Check(adapter.Actor(a)!.GetInstanceId() == actorId && ReferenceEquals(entry, adapter.Scope.Registry.FindController(a)) &&
                ReferenceEquals(token, entry.CreationIdentity), "duplicate82_preserves_entry_token_actor");
            Check(adapter.DisplayName(a) == "刷新名称" && adapter.Actor(a)!.DesiredPosition.X == 77, "duplicate82_updates_name_position");
            int refreshed = entry.RefreshCount;
            var invalid = MobileWorldCodec.DecodeCreateObject(Create(a, "不支持", 78), Hero);
            invalid.Body.Locatable.ModelId = 999999;
            bool rejected = false;
            try { adapter.Receive(MobileWorldCodec.EncodeCreateObject(invalid, Hero)); } catch (InvalidDataException) { rejected = true; }
            Check(rejected && entry.RefreshCount == refreshed && adapter.Actor(a)!.GetInstanceId() == actorId && adapter.DisplayName(a) == "刷新名称",
                "unsupported_asset_refresh_rejected_before_mutation");

            var c = ObjGuid.Create(24851, 10); var held = new TaskCompletionSource(); var release = new TaskCompletionSource();
            adapter.BeforePublish = (guid, stop) => { if (guid != c) return Task.CompletedTask; held.TrySetResult(); return release.Task; };
            adapter.Receive(Create(c, "加载前", 78)); await Until(() => held.Task.IsCompleted || adapter.Failure is not null, "hold_reached");
            Check(held.Task.IsCompleted, "held_real_actor_candidate");
            adapter.Receive(Create(c, "加载后最新", 79)); release.SetResult();
            await Until(() => adapter.Actor(c) is not null || adapter.Failure is not null, "refresh_during_load");
            Check(adapter.Failure is null && adapter.DisplayName(c) == "加载后最新" && adapter.Actor(c)!.DesiredPosition.X == 79,
                "held_load_publishes_latest_snapshot");
            adapter.Receive(MobileWorldCodec.EncodeRemoveObject(c));
            Check(adapter.Actor(c) is null && adapter.Scope.Registry.FindController(c) is null, "83_removes_real_actor_and_registry");

            var d = ObjGuid.Create(24852, 10); var oldHeld = new TaskCompletionSource(); var oldRelease = new TaskCompletionSource();
            bool cancelled = false; int gates = 0;
            adapter.BeforePublish = async (guid, stop) =>
            {
                if (guid != d || ++gates != 1) return;
                using var registration = stop.Register(() => cancelled = true);
                oldHeld.SetResult(); await oldRelease.Task;
                throw new IOException("deliberate_obsolete_operation_failure");
            };
            adapter.Receive(Create(d, "旧创建", 80)); await Until(() => oldHeld.Task.IsCompleted || adapter.Failure is not null, "old_hold_reached");
            Check(oldHeld.Task.IsCompleted, "old_candidate_at_publication_gate");
            var oldEntry = adapter.Scope.Registry.FindController(d)!;
            adapter.Receive(MobileWorldCodec.EncodeRemoveObject(d));
            Check(cancelled && !oldEntry.Alive, "83_cancels_pending_operation");
            adapter.Receive(Create(d, "新创建", 81)); var newEntry = adapter.Scope.Registry.FindController(d)!;
            Check(!ReferenceEquals(oldEntry.CreationIdentity, newEntry.CreationIdentity), "same_guid_recreate_new_token");
            oldRelease.SetResult();
            await Until(() => adapter.Actor(d) is not null || adapter.Failure is not null, "replacement_after_old_failure");
            Check(adapter.Failure is null && adapter.Scope.Registry.Active && adapter.DisplayName(d) == "新创建",
                "obsolete_error_finally_cannot_fail_or_remove_replacement");
            await Until(() => adapter.ActiveLoads == 0, "all_pending_finished");
            var retiredActor = adapter.Actor(d)!;
            adapter.Scope.Retire(); // No later receive/reconcile is promised after scope revocation.
            adapter._Process(0);
            Check(adapter.ActorCount == 0 && !newEntry.Alive && !retiredActor.IsInsideTree() && retiredActor.IsQueuedForDeletion(),
                "scope_retirement_frame_releases_actor_and_label_without_reconcile");
            adapter._Process(0); // Repeated revoked frames cannot dispose twice.
            Check(adapter.ActorCount == 0 && adapter.Failure is null, "retired_frame_is_idempotent");
            view.Clear(false);
            // A second real view scope exercises teardown while a load owns a candidate.
            view.ApplyMobileBootstrap(new(map with { ScopeEpoch = 2 }, true, null, new Dictionary<ObjGuid, MobileNpcPresentation>()));
            await Until(() => view.GeometryReady, "second_geometry");
            var second = view.AttachOrdinaryObjects(8);
            var clearHeld = new TaskCompletionSource(); var clearRelease = new TaskCompletionSource(); bool clearCancelled = false;
            second.BeforePublish = async (_, stop) =>
            { using var registration = stop.Register(() => clearCancelled = true); clearHeld.SetResult(); await clearRelease.Task; };
            second.Receive(Create(a, "清场中的加载", 74));
            await Until(() => clearHeld.Task.IsCompleted || second.Failure is not null, "clear_hold_reached");
            Check(clearHeld.Task.IsCompleted, "clear_candidate_at_publication_gate");
            second.Scope.Retire(); second._Process(0);
            Check(clearCancelled && second.ActorCount == 0, "scope_retirement_frame_cancels_held_candidate");
            view.Clear(false);
            Check(clearCancelled && !second.Scope.Registry.Active, "view_clear_cancels_pending_before_geometry_release");
            clearRelease.SetResult();
            await Until(() => second.ActiveLoads == 0, "cleared_load_drained");
            Check(second.ActorCount == 0 && second.Failure is null, "cleared_candidate_cannot_publish");
            Check(!view.GeometryReady && adapter.ActorCount == 0, "view_clear_revokes_presentation");
            success = true;
        }
        catch (Exception error) { errorKind = error.GetType().Name; GD.PrintErr("ORDINARY_GODOT_FAILED " + errorKind); }
        finally
        {
            view?.Clear(false);
            if (output is not null && Directory.Exists(output))
            {
                using var resultFile = new FileStream(Path.Combine(output, "result.json"), FileMode.CreateNew, System.IO.FileAccess.Write, FileShare.None);
                JsonSerializer.Serialize(resultFile, new { success, errorKind, passed,
                    display = DisplayServer.GetName(), wireIngress = "encoded82_83_application_packets", hostAoi = false }, new JsonSerializerOptions { WriteIndented = true });
            }
            GetTree().Quit(success ? 0 : 1);
        }
    }
}

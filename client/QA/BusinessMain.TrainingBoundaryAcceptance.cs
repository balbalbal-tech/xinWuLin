using Godot;
using Jianxia2.Shared;
using System.Text.Json;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    // No model substitution: loader is held before construction. This permits
    // envelope/navigation negative tests when exact asset closure is unavailable.
    internal async Task RunTrainingBoundaryAcceptance()
    {
        int assertions = 0;
        void Check(bool value, string name) { assertions++; if (!value) throw new InvalidOperationException(name); GD.Print("PASS TRAINING_BOUNDARY " + name); }
        async Task Until(Func<bool> predicate)
        {
            var deadline = DateTime.UtcNow.AddSeconds(10);
            while (!predicate()) { if (DateTime.UtcNow > deadline) throw new TimeoutException("training_boundary_timeout"); await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); }
        }
        async Task Frame() => await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        BusinessActorState State() => new() { CharacterId = 1, Generation = 1, Name = "训练边界测试角色", Level = 90, GsMap = 100, MapName = "泉州", X = 1607, Y = 2970, Cash = 10400000, Saved = true, CanContactLiFengShou = true, InitializationProvenance = "explicit-new-boundary-fixture" };
        var profile = new TrainingProfileView("new-boundary-fixture", "NEW测试档案", new("本人测试角色", 180, 60, 101, 70, 100, 16, 20, 10), new("训练镜像", 180, 50, 91, 60, 100, 20, 15, 5), 64, "服务器随机抽值", "本人先，镜像后");
        TrainingReply Reply(string id) => new() { RequestId = id, RequestOpcode = TrainingOp.StateRequest, CharacterId = 1, Generation = 1, Accepted = true, Saved = true, Profile = profile };
        async Task<UiScriptedPeer> Begin()
        {
            var peer = new UiScriptedPeer(); _port = peer.Port;
            Authenticate("isolatedboundaryfixture", Convert.ToHexString(System.Security.Cryptography.RandomNumberGenerator.GetBytes(24)), false);
            await peer.Accept(); var auth = (await peer.Read(Op.AuthLogin)).Json<AuthRequest>();
            await peer.Send(Op.AuthResult, new AuthResult { RequestId = auth.RequestId, Success = true, RuntimeMode = "gs-business-lua55-online-v1", Characters = [new() { Id = 1, Name = "训练边界测试角色", Level = 90, MapId = 100 }] });
            await Until(() => _authenticated && _ui.Page == "characters"); EnterTraining(); Check(!_inTraining, "selection_gates_training_entry");
            OnRequest(Op.CharacterSelect, new CharacterSelectRequest { CharacterId = 1 }); var select = (await peer.Read(Op.CharacterSelect)).Json<CharacterSelectRequest>();
            await peer.Send(Op.Result, new ActionResult { RequestId = select.RequestId, RequestOpcode = Op.CharacterSelect, Success = true }); await peer.Send(BusinessOp.State, State());
            await Until(() => _ui.Page == "business"); var events = (await peer.Read(BusinessOp.EventsRequest)).Json<BusinessEventsRequest>();
            await peer.Send(BusinessOp.EventsPage, new BusinessEventsPage { RequestId = events.RequestId, CharacterId = 1 }); await Until(() => _pendingEvents is null); return peer;
        }
        async Task<string> Enter(UiScriptedPeer peer)
        {
            EnterTraining(); var close = (await peer.Read(BusinessOp.NpcClose)).Json<EmptyRequest>();
            await peer.Send(Op.Result, new ActionResult { RequestId = close.RequestId, RequestOpcode = BusinessOp.NpcClose, Success = true });
            return (await peer.Read(TrainingOp.StateRequest)).Json<EmptyRequest>().RequestId;
        }
        _training.VerifyOverride = (_, _) => Task.CompletedTask;
        _training.BeforeBuild = stop => Task.Delay(Timeout.Infinite, stop);
        EnterTraining(); Check(!_inTraining, "authentication_gates_training_entry");
        using (var peer = await Begin())
        {
            string request = await Enter(peer);
            Check(_ui.Page == "training" && !_station.IsReady && _ui.BusinessDialogue is null && !_ui.ModalOpen, "entry_clears_business_presentation");
            foreach (var reply in new[] { Reply("old"), Reply(request) with { CharacterId = 2 }, Reply(request) with { Generation = 2 }, Reply(request) with { RequestOpcode = TrainingOp.Strike } })
            { await peer.Send(TrainingOp.Reply, reply); await Frame(); Check(_pendingTraining?.Id == request && _trainingReply is null, "unmatched_envelope_keeps_pending_and_snapshot"); }
            await peer.Send(Op.Result, new ActionResult { RequestId = "unrelated", RequestOpcode = TrainingOp.StateRequest, Error = "invalid_training_schema" }); await Frame();
            Check(_pendingTraining?.Id == request, "unrelated_action_error_keeps_busy");
            await peer.Send(TrainingOp.Reply, Reply(request)); await Until(() => _pendingTraining is null);
            Check(_trainingReply!.Round is null && _ui.TrainingHpText.Contains("尚无") && _training.CreatedScenes == 0, "matched_initial_null_round_has_no_fabricated_hp_or_model");
            RequestTraining(TrainingOp.Start); Check(_pendingTraining is null, "loading_scene_cannot_start_round");
            RequestTraining(TrainingOp.StateRequest); string late = (await peer.Read(TrainingOp.StateRequest)).Json<EmptyRequest>().RequestId;
            ReturnFromTraining(); var state = (await peer.Read(BusinessOp.StateRequest)).Json<EmptyRequest>(); await Until(() => _training.ActiveLoads == 0);
            Check(_ui.Page == "business" && _ui.BusinessDetails.Contains("10400000") && !_training.IsReady && !_training.Replaying, "return_cancels_load_and_restores_business_snapshot");
            await peer.Send(TrainingOp.Reply, Reply(late)); await Frame(); Check(_ui.Page == "business" && _trainingReply is null, "late_reply_after_return_is_ignored");
            await peer.Send(BusinessOp.State, State() with { RequestId = state.RequestId }); var events = (await peer.Read(BusinessOp.EventsRequest)).Json<BusinessEventsRequest>();
            await peer.Send(BusinessOp.EventsPage, new BusinessEventsPage { RequestId = events.RequestId, CharacterId = 1 }); await Until(() => _pendingEvents is null);
            request = await Enter(peer); Logout(); var logout = (await peer.Read(Op.Logout)).Json<EmptyRequest>();
            await peer.Send(TrainingOp.Reply, Reply(request)); await Until(() => _training.ActiveLoads == 0);
            Check(_ui.Page == "login" && !_inTraining && _pendingTraining is null && _selected == 0, "logout_cancels_training_generation_before_ack");
            await peer.Send(Op.Result, new ActionResult { RequestId = logout.RequestId, RequestOpcode = Op.Logout, Success = true }); await Until(() => !_logoutPending);
        }
        using (var peer = await Begin())
        {
            string request = await Enter(peer); var retired = _connection;
            retired.Notices.Enqueue("test-disconnect"); retired.Incoming.Enqueue(new(TrainingOp.Reply, WireJson.Encode(Reply(request)))); _Process(0);
            await Until(() => _training.ActiveLoads == 0);
            Check(_ui.Page == "login" && !_inTraining && _trainingReply is null && !ReferenceEquals(retired, _connection), "disconnect_retires_connection_and_queued_training_reply");
        }
        using (var peer = await Begin())
        {
            string request = await Enter(peer); await peer.Send(BusinessOp.State, State() with { Generation = 2 });
            var events = (await peer.Read(BusinessOp.EventsRequest)).Json<BusinessEventsRequest>(); await peer.Send(BusinessOp.EventsPage, new BusinessEventsPage { RequestId = events.RequestId, CharacterId = 1 });
            await Until(() => !_inTraining && _training.ActiveLoads == 0); await peer.Send(TrainingOp.Reply, Reply(request)); await Frame();
            Check(_ui.Page == "business" && _trainingReply is null && _cachedBusinessState!.Generation == 2, "new_character_generation_retires_training_and_late_reply"); ConnectionLost();
        }
        _training.BeforeBuild = null;
        _training.VerifyOverride = (_, _) => Task.FromException(new InvalidDataException("injected_integrity_failure"));
        using (var peer = await Begin())
        {
            EnterTraining(); await peer.Read(BusinessOp.NpcClose); await Until(() => _training.Phase == "failed" && _training.ActiveLoads == 0);
            Check(_pendingTraining is null && !_training.IsReady && !_training.Replaying && _training.CreatedScenes == 0, "integrity_failure_has_no_scene_or_pending_command");
            ReturnFromTraining(); await peer.Read(BusinessOp.StateRequest); Check(_ui.Page == "business", "load_failure_can_return_to_business"); ConnectionLost();
        }
        _training.VerifyOverride = null;
        string report = JsonSerializer.Serialize(new { assertions, actualModelsTested = false, createdScenes = _training.CreatedScenes, releasedScenes = _training.ReleasedScenes, engine = Engine.GetVersionInfo()["string"].AsString(), limits = "Controller negative tests only; loader held before scene construction. No substitute model. Exact model/clip/pixel tests remain separate." }, new JsonSerializerOptions { WriteIndented = true });
        string output = OS.GetEnvironment("TRAINING_QA_REPORT"); if (output.Length > 0) File.WriteAllText(output, report + "\n"); GD.Print(report);
    }
}

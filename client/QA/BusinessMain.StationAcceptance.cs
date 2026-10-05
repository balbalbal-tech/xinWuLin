using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    internal async Task<int> RunStationControllerAcceptance()
    {
        int assertions = 0;
        async Task Until(Func<bool> condition)
        {
            var deadline = DateTime.UtcNow.AddSeconds(10);
            while (!condition()) { if (DateTime.UtcNow > deadline) throw new TimeoutException("station_controller_timeout"); await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); }
        }
        void Check(bool value, string name) { assertions++; if (!value) throw new InvalidOperationException(name); GD.Print("PASS CONTROLLER " + name); }
        async Task<UiScriptedPeer> Begin(BusinessActorState? initial = null)
        {
            var peer = new UiScriptedPeer(); _port = peer.Port;
            Authenticate("isolatedstationfixture", Convert.ToHexString(System.Security.Cryptography.RandomNumberGenerator.GetBytes(24)), false);
            await peer.Accept(); var auth = (await peer.Read(Op.AuthLogin)).Json<AuthRequest>();
            await peer.Send(Op.AuthResult, new AuthResult { RequestId = auth.RequestId, Success = true, RuntimeMode = "gs-business-lua55-online-v1", Characters = [new() { Id = 1, Name = "站点测试角色", Level = 90, MapId = 100 }] });
            await Until(() => _authenticated && _ui.Page == "characters");
            OnRequest(Op.CharacterSelect, new CharacterSelectRequest { CharacterId = 1 }); var select = (await peer.Read(Op.CharacterSelect)).Json<CharacterSelectRequest>();
            await peer.Send(Op.Result, new ActionResult { RequestId = select.RequestId, RequestOpcode = Op.CharacterSelect, Success = true });
            await peer.Send(BusinessOp.State, initial ?? Jianxia2.Client.QA.StationPresentationAcceptance.State());
            await Until(() => _selected == 1 && _ui.Page == "business");
            var events = (await peer.Read(BusinessOp.EventsRequest)).Json<BusinessEventsRequest>();
            await peer.Send(BusinessOp.EventsPage, new BusinessEventsPage { RequestId = events.RequestId, CharacterId = 1 }); await Until(() => _pendingEvents is null);
            return peer;
        }
        _station.VerifyOverride = (_, _) => Task.FromResult(new StationAssets("res://assets/maps/10025_quanzhou/map.json", "res://assets/characters/npc_10088.gltf", "李丰收", 125.556f, 0, 52.4006f, 270, 1));
        var fail = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously); bool waiting = false;
        _station.BeforeBuild = async stop => { waiting = true; await fail.Task.WaitAsync(stop); throw new InvalidDataException("injected_integrity_error"); };
        using (var peer = await Begin())
        {
            await Until(() => waiting);
            Send(BusinessOp.NpcOpen, new BusinessOpenRequest { Npc = _npc }); var open = (await peer.Read(BusinessOp.NpcOpen)).Json<BusinessOpenRequest>();
            var dialogue = new BusinessDialogue(new string('a', 32), 1, "加载中的对话", [new(new string('b', 32), "测试选项", true, null)]);
            await peer.Send(BusinessOp.Result, new BusinessResult { RequestId = open.RequestId, CharacterId = 1, RequestOpcode = BusinessOp.NpcOpen, ScriptSucceeded = true, Saved = true, Dialogue = dialogue });
            await Until(() => _ui.BusinessDialogue is not null); fail.SetResult();
            var close = (await peer.Read(BusinessOp.NpcClose)).Json<EmptyRequest>();
            await peer.Send(Op.Result, new ActionResult { RequestId = close.RequestId, RequestOpcode = BusinessOp.NpcClose, Success = true });
            await Until(() => _station.ActiveLoads == 0);
            Check(_station.Phase == "failed" && _ui.BusinessDialogue is null && !_ui.ModalOpen && _pendingDialogue is null && _ui.Page == "business" && _ui.BusinessDetails.Contains("10400000"), "resource_failure_closes_menu_preserves_real_state");
            await peer.Send(BusinessOp.Result, new BusinessResult { RequestId = open.RequestId, CharacterId = 1, RequestOpcode = BusinessOp.NpcOpen, ScriptSucceeded = true, Saved = true, Dialogue = dialogue });
            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); Check(_ui.BusinessDialogue is null, "late_old_dialogue_does_not_reopen_failed_scene");
            ConnectionLost();
        }
        waiting = false; var replacement = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        _station.BeforeBuild = _ => { waiting = true; return replacement.Task; };
        using (var peer = await Begin())
        {
            await Until(() => waiting);
            Send(BusinessOp.NpcOpen, new BusinessOpenRequest { Npc = _npc }); var open = (await peer.Read(BusinessOp.NpcOpen)).Json<BusinessOpenRequest>();
            var dialogue = new BusinessDialogue(new string('a', 32), 1, "旧代次菜单", [new(new string('b', 32), "测试选项", true, null)]);
            await peer.Send(BusinessOp.Result, new BusinessResult { RequestId = open.RequestId, CharacterId = 1, RequestOpcode = BusinessOp.NpcOpen, ScriptSucceeded = true, Saved = true, Dialogue = dialogue }); await Until(() => _ui.BusinessDialogue is not null);
            var press = new InputEventMouseButton { ButtonIndex = MouseButton.Left, Pressed = true, Position = new(720, 450) };
            _stationClick.Observe(press); _stationClick.Begin(press);
            await peer.Send(BusinessOp.State, Jianxia2.Client.QA.StationPresentationAcceptance.State() with { Generation = 2 });
            var close = (await peer.Read(BusinessOp.NpcClose)).Json<EmptyRequest>();
            var events = (await peer.Read(BusinessOp.EventsRequest)).Json<BusinessEventsRequest>();
            await peer.Send(Op.Result, new ActionResult { RequestId = close.RequestId, RequestOpcode = BusinessOp.NpcClose, Success = true });
            await peer.Send(BusinessOp.EventsPage, new BusinessEventsPage { RequestId = events.RequestId, CharacterId = 1 }); await Until(() => _pendingEvents is null);
            Check(_ui.BusinessDialogue is null && !_ui.ModalOpen && _pendingDialogue is null && !_ui.BusinessBusy, "same_character_new_generation_clears_old_menu");
            var release = new InputEventMouseButton { ButtonIndex = MouseButton.Left, Pressed = false, Position = press.Position }; _stationClick.Observe(release);
            Check(!_stationClick.TryRelease(release), "same_character_new_generation_cancels_old_pointer_press");
            ConnectionLost(); replacement.SetResult(); await Until(() => _station.ActiveLoads == 0);
        }
        waiting = false; var late = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        _station.BeforeBuild = _ => { waiting = true; return late.Task; };
        using (var peer = await Begin())
        {
            await Until(() => waiting); Logout(); var logout = (await peer.Read(Op.Logout)).Json<EmptyRequest>();
            late.SetResult(); await Until(() => _station.ActiveLoads == 0);
            Check(!_station.IsReady && _station.Character == 0 && _ui.Page == "login" && _selected == 0, "logout_during_uncooperative_load_cannot_publish");
            await peer.Send(Op.Result, new ActionResult { RequestId = logout.RequestId, RequestOpcode = Op.Logout, Success = true }); await Until(() => !_logoutPending);
        }
        waiting = false; var leave = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        _station.BeforeBuild = _ => { waiting = true; return leave.Task; };
        using (var peer = await Begin())
        {
            await Until(() => waiting); LeaveCharacter(); var request = (await peer.Read(Op.CharacterLeave)).Json<EmptyRequest>();
            leave.SetResult(); await Until(() => _station.ActiveLoads == 0);
            Check(!_station.IsReady && _station.Character == 0 && _selected == 0 && _leaving, "leave_character_retires_inflight_view_before_server_ack");
            await peer.Send(Op.Result, new ActionResult { RequestId = request.RequestId, RequestOpcode = Op.CharacterLeave, Success = true }); await peer.Read(Op.CharacterList); ConnectionLost();
        }
        waiting = false; var disconnected = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        _station.BeforeBuild = _ => { waiting = true; return disconnected.Task; };
        using (var peer = await Begin())
        {
            await Until(() => waiting); _connection.Notices.Enqueue("injected_disconnect"); _Process(0); disconnected.SetResult(); await Until(() => _station.ActiveLoads == 0);
            Check(!_station.IsReady && _ui.Page == "login" && !_authenticated && _station.CreatedScenes == 0, "disconnect_retires_load_without_creating_scene");
        }
        using (var peer = await Begin(Jianxia2.Client.QA.StationPresentationAcceptance.State() with { GsMap = 718, X = 1708, Y = 3405, MapName = "盈民村", CanContactLiFengShou = false, PresentationStation = null }))
        {
            Check(_station.Phase == "hidden" && !_station.IsReady && (_ui.FindChild("BusinessPresentationStatus", true, false) as Label)?.Text.Contains("没有已验证") == true && _ui.BusinessDetails.Contains("718"), "initial_unmapped_world_explains_fallback_and_real_state");
            ConnectionLost();
        }
        return assertions;
    }
}

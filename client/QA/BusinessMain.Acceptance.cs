using Godot;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    internal async Task RunUiBoundaryAcceptance()
    {
        int assertions = 0; List<string> scenarios = [];
        void Check(bool ok, string message) { assertions++; if (!ok) throw new InvalidOperationException(message); }
        void Passed(string name) { scenarios.Add(name); GD.Print("PASS " + name); }
        async Task Until(Func<bool> condition)
        {
            var deadline = DateTime.UtcNow.AddSeconds(8);
            while (!condition()) { if (DateTime.UtcNow > deadline) throw new TimeoutException("engine_condition_timeout"); await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); }
        }
        IEnumerable<Node> Desc(Node n) { yield return n; foreach (var c in n.GetChildren()) foreach (var child in Desc(c)) yield return child; }
        T Control<T>(string name) where T : Node => Desc(_ui).OfType<T>().Last(n => n.Name == name && !n.IsQueuedForDeletion());
        void Press(string name) => Control<Button>(name).EmitSignal(Button.SignalName.Pressed);
        async Task<UiScriptedPeer> BeginAuthentication()
        {
            var peer = new UiScriptedPeer(); _port = peer.Port;
            Authenticate("isolateduifixture", Convert.ToHexString(System.Security.Cryptography.RandomNumberGenerator.GetBytes(24)), false);
            await peer.Accept(); var request = await peer.Read(Op.AuthLogin); peer.AuthId = request.Json<AuthRequest>().RequestId;
            return peer;
        }
        async Task Authorized(UiScriptedPeer peer)
        {
            await peer.Send(Op.AuthResult, new AuthResult { RequestId = peer.AuthId, Success = true, RuntimeMode = "gs-business-lua55-online-v1", Username = "isolateduifixture", Characters = [new() { Id = 1, Name = "界面测试角色", Level = 90, MapId = 100 }] });
            await Until(() => _authenticated && _ui.Page == "characters");
        }
        BusinessActorState State(long revision = 1, bool saved = true) => new() { CharacterId = 1, Generation = 1, Name = "界面测试角色", Level = 90, GsMap = 100, MapName = "泉州", X = 1607, Y = 2970, Revision = revision, Cash = 10400000, Saved = saved, CanContactLiFengShou = true, InitializationProvenance = "new-test-fixture" };
        async Task FinishEvents(UiScriptedPeer peer)
        {
            var request = (await peer.Read(BusinessOp.EventsRequest)).Json<BusinessEventsRequest>();
            await peer.Send(BusinessOp.EventsPage, new BusinessEventsPage { RequestId = request.RequestId, CharacterId = 1, Cursor = 0 });
            await Until(() => _pendingEvents is null);
        }
        async Task Select(UiScriptedPeer peer)
        {
            Press("EnterSelectedCharacter"); var request = (await peer.Read(Op.CharacterSelect)).Json<CharacterSelectRequest>();
            await peer.Send(Op.Result, new ActionResult { RequestId = request.RequestId, RequestOpcode = Op.CharacterSelect, Success = true });
            await peer.Send(BusinessOp.State, State()); await Until(() => _ui.Page == "business"); await FinishEvents(peer);
        }
        BusinessDialogue Dialogue(string title = "完整测试对话") => new(new string('a', 32), 1, title, [new(new string('b', 32), "测试选项", true, null)]);
        async Task<string> Open(UiScriptedPeer peer)
        {
            Press("BusinessOpenNpc"); var request = (await peer.Read(BusinessOp.NpcOpen)).Json<BusinessOpenRequest>();
            await peer.Send(BusinessOp.Result, new BusinessResult { RequestId = request.RequestId, CharacterId = 1, RequestOpcode = BusinessOp.NpcOpen, ScriptSucceeded = true, Saved = true, Dialogue = Dialogue() });
            await Until(() => _ui.BusinessDialogue is not null); return request.RequestId;
        }

        var legacy = new Jianxia2.Client.UI.GameUi(); AddChild(legacy);
        var legacyUser = Desc(legacy).OfType<LineEdit>().Single(n => n.Name == "Username");
        Check(legacyUser.MaxLength == 24, "legacy_default_login_limit_unchanged");
        Desc(legacy).OfType<Button>().Single(n => n.Name == "RegisterButton").EmitSignal(Button.SignalName.Pressed);
        Check(Desc(legacy).OfType<LineEdit>().Single(n => n.Name == "RegistrationUsername").MaxLength == 24, "legacy_registration_limit_unchanged");
        Desc(legacy).OfType<Button>().Single(n => n.Name == "RegistrationBackButton").EmitSignal(Button.SignalName.Pressed);
        Check(Desc(legacy).OfType<LineEdit>().Last(n => n.Name == "Username" && !n.IsQueuedForDeletion()).MaxLength == 24, "legacy_registration_back_unchanged");
        RemoveChild(legacy); legacy.QueueFree(); Passed("legacy-login-registration-and-back-remain-original");

        Press("RegisterButton"); Check(Control<LineEdit>("RegistrationUsername").MaxLength == 32, "registration_32_character_limit");
        Press("RegistrationBackButton"); var username = Control<LineEdit>("Username"); username.Text = new string('u', 32);
        Check(username.MaxLength == 32 && username.Text.Length == 32 && Control<LineEdit>("Password").Secret, "return_keeps_business_login_limits");
        Passed("registration-back-keeps-long-username-and-secret-field");

        using (var cancelled = await BeginAuthentication())
        {
            var retired = _connection; Logout();
            retired.Incoming.Enqueue(new(Op.AuthResult, WireJson.Encode(new AuthResult { RequestId = cancelled.AuthId, Success = true, RuntimeMode = "gs-business-lua55-online-v1" })));
            _Process(0); Check(!_authPending && !_authenticated && _ui.Page == "login" && !ReferenceEquals(retired, _connection), "logout_cancels_pending_login_and_retires_queue");
        }
        Passed("cancel-login-ignores-retired-auth-reply");

        using var peer = await BeginAuthentication();
        await peer.Send(Op.AuthResult, new AuthResult { RequestId = "stale-auth", Success = true, RuntimeMode = "gs-business-lua55-online-v1" });
        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); Check(!_authenticated && _authPending, "unmatched_auth_cannot_open_character_page");
        await Authorized(peer); Check(_ui.Page == "characters", "matching_auth_opens_owned_list");
        await peer.Send(Op.CharacterListResult, new CharacterListResult { RequestId = "late-list", Characters = [] });
        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); Check(!Control<Button>("EnterSelectedCharacter").Disabled, "unsolicited_list_cannot_replace_owned_list");
        Passed("auth-and-character-list-request-correlation");

        Press("EnterSelectedCharacter"); var selection = (await peer.Read(Op.CharacterSelect)).Json<CharacterSelectRequest>();
        Press("EnterSelectedCharacter"); Check(_pending.Count == 1, "repeated_selection_does_not_emit_second_request");
        await peer.Send(Op.Result, new ActionResult { RequestId = "late-selection", RequestOpcode = Op.CharacterSelect, Success = true });
        await peer.Send(BusinessOp.State, State()); await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        Check(_selected == 0 && _ui.Page == "characters", "unmatched_selection_and_early_state_are_ignored");
        await peer.Send(Op.Result, new ActionResult { RequestId = selection.RequestId, RequestOpcode = Op.CharacterSelect, Success = true });
        await peer.Send(BusinessOp.State, State()); await Until(() => _ui.Page == "business"); await FinishEvents(peer);
        Check(_selected == 1 && _ui.BusinessDetails.Contains("10400000"), "matching_selection_accepts_true_state");
        Passed("selection-ack-gates-state-and-repeat-input");

        await Open(peer); Press("BusinessOption_0"); var choice = (await peer.Read(BusinessOp.NpcChoose)).Json<BusinessChooseRequest>();
        await peer.Send(Op.Result, new ActionResult { RequestId = "unrelated-close", RequestOpcode = BusinessOp.NpcClose, Success = true });
        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        Check(_pendingDialogue == choice.RequestId && _ui.BusinessBusy, "unrelated_result_does_not_unlock_new_choice");
        await peer.Send(Op.Result, new ActionResult { RequestId = choice.RequestId, RequestOpcode = BusinessOp.NpcChoose, Error = "expired_dialogue" });
        await Until(() => _pendingDialogue is null);
        Check(!_ui.BusinessBusy && _ui.BusinessDialogue is null && !_ui.ModalOpen && _ui.BusinessStatus.Contains("expired_dialogue"), "expired_choice_clears_menu_and_pending");
        await Open(peer); Check(_ui.BusinessDialogue is not null, "expired_choice_allows_new_conversation");
        Passed("late-action-does-not-unlock-and-expiry-clears-stale-menu");

        _ui.CloseModal(); await peer.Read(BusinessOp.NpcClose);
        Press("BusinessOpenNpc"); var failing = (await peer.Read(BusinessOp.NpcOpen)).Json<BusinessOpenRequest>();
        await peer.Send(BusinessOp.Result, new BusinessResult { RequestId = failing.RequestId, CharacterId = 1, RequestOpcode = BusinessOp.NpcOpen, ScriptSucceeded = false, Saved = false, Code = "admission_refused_without_effect" });
        await peer.Send(BusinessOp.State, State(2, false)); await Until(() => _pendingDialogue is null); await FinishEvents(peer);
        Check(_ui.BusinessStatus.Contains("admission_refused_without_effect") && _ui.BusinessStatus.Contains("尚未确认保存") && !_ui.BusinessStatus.Contains("效果已发生"), "unsaved_failure_is_neutral_and_preserves_code");
        Check(_ui.BusinessDetails.Contains("10400000") && _ui.BusinessDetails.Contains("尚未确认保存"), "actual_unchanged_snapshot_is_visible");
        Passed("unsaved-failure-keeps-reason-and-neutral-snapshot");

        await Open(peer); Press("BusinessOption_0"); var late = (await peer.Read(BusinessOp.NpcChoose)).Json<BusinessChooseRequest>();
        _ui.CloseModal(); var close = (await peer.Read(BusinessOp.NpcClose)).Json<EmptyRequest>();
        await peer.Send(BusinessOp.Result, new BusinessResult { RequestId = late.RequestId, CharacterId = 1, RequestOpcode = BusinessOp.NpcChoose, ScriptSucceeded = true, Saved = true, Dialogue = Dialogue("不应重开的旧对话") });
        await peer.Send(Op.Result, new ActionResult { RequestId = close.RequestId, RequestOpcode = BusinessOp.NpcClose, Success = true });
        await Until(() => !_pending.ContainsKey(close.RequestId));
        Check(!_ui.ModalOpen && _ui.BusinessDialogue is null, "closed_dialogue_cannot_reopen_from_late_reply");
        Passed("close-ignores-inflight-dialogue-reply");

        Send(BusinessOp.EventsRequest, new BusinessEventsRequest()); var events = (await peer.Read(BusinessOp.EventsRequest)).Json<BusinessEventsRequest>();
        await peer.Send(BusinessOp.Event, new Jianxia2.Shared.BusinessEvent { CharacterId = 2, Sequence = 1, Kind = "Say", ChoiceCount = 0, Text = "另一个角色不可见" });
        await peer.Send(BusinessOp.Event, new Jianxia2.Shared.BusinessEvent { CharacterId = 1, Sequence = 2, Kind = "Say", ChoiceCount = 0, Text = "完整的无选项原文，想清楚再来吧。" });
        await peer.Send(BusinessOp.EventsPage, new BusinessEventsPage { RequestId = events.RequestId, CharacterId = 1, Cursor = 2 });
        await Until(() => _pendingEvents is null);
        Check(_ui.BusinessMessages.Contains("完整的无选项原文，想清楚再来吧。") && !_ui.BusinessMessages.Contains("另一个角色"), "terminal_text_visible_owner_filtered");
        Passed("terminal-say-full-text-and-owner-filter");

        Press("BusinessLeave"); var leave = (await peer.Read(Op.CharacterLeave)).Json<EmptyRequest>();
        await peer.Send(Op.Result, new ActionResult { RequestId = leave.RequestId, RequestOpcode = Op.CharacterLeave, Success = true });
        var listRequest = (await peer.Read(Op.CharacterList)).Json<EmptyRequest>();
        Logout(); var logout = (await peer.Read(Op.Logout)).Json<EmptyRequest>();
        await peer.Send(Op.CharacterListResult, new CharacterListResult { RequestId = listRequest.RequestId, Characters = [new() { Id = 1 }] });
        await peer.Send(Op.Result, new ActionResult { RequestId = logout.RequestId, RequestOpcode = Op.Logout, Success = true });
        await Until(() => !_logoutPending); Check(_ui.Page == "login" && !_authenticated, "late_list_after_logout_stays_login");
        Passed("logout-invalidates-inflight-role-list");

        using var reconnect = await BeginAuthentication(); await Authorized(reconnect);
        var oldConnection = _connection;
        oldConnection.Notices.Enqueue("scripted transport loss");
        oldConnection.Incoming.Enqueue(new(Op.AuthResult, WireJson.Encode(new AuthResult { RequestId = reconnect.AuthId, Success = true, RuntimeMode = "gs-business-lua55-online-v1" })));
        oldConnection.Incoming.Enqueue(new(Op.CharacterListResult, WireJson.Encode(new CharacterListResult { RequestId = "old-list", Characters = [new() { Id = 99 }] })));
        _Process(0); Check(_ui.Page == "login" && !_authenticated && oldConnection.Incoming.IsEmpty && !ReferenceEquals(oldConnection, _connection), "notice_discards_same_tick_old_frames");
        Passed("disconnect-before-queue-drain-cannot-reopen-old-page");

        using var finalPeer = await BeginAuthentication(); await Authorized(finalPeer); await Select(finalPeer);
        oldConnection.Incoming.Enqueue(new(Op.CharacterListResult, WireJson.Encode(new CharacterListResult { RequestId = "retired", Characters = [] })));
        _Process(0); Check(_ui.Page == "business" && _selected == 1, "retired_reader_queue_cannot_reach_new_connection");
        Passed("reconnect-uses-independent-connection-generation");
        ConnectionLost("验收结束");
        string report = JsonSerializer.Serialize(new { scenarios = scenarios.Count, assertions, passed = scenarios, engine = Engine.GetVersionInfo()["string"].AsString(), transport = "scripted loopback TCP and explicit receive-queue race injection", limits = "UI state tests, not real server authentication or mouse validation" }, new JsonSerializerOptions { WriteIndented = true });
        string output = OS.GetEnvironment("BUSINESS_UI_QA_REPORT"); if (output.Length > 0) File.WriteAllText(output, report + "\n"); GD.Print(report);
    }
    private sealed class UiScriptedPeer : IDisposable
    {
        private readonly TcpListener _listener = new(IPAddress.Loopback, 0); private TcpClient? _peer;
        internal string AuthId = ""; internal int Port => ((IPEndPoint)_listener.LocalEndpoint).Port;
        internal UiScriptedPeer() => _listener.Start();
        internal async Task Accept() { using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(8)); _peer = await _listener.AcceptTcpClientAsync(timeout.Token); _peer.NoDelay = true; }
        internal async Task<Packet> Read(ushort opcode)
        {
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(8));
            var packet = await FrameCodec.ReadAsync(_peer!.GetStream(), timeout.Token) ?? throw new IOException("scripted_peer_disconnected");
            if (packet.Opcode != opcode) throw new InvalidOperationException($"scripted_expected_opcode_{opcode}_received_{packet.Opcode}"); return packet;
        }
        internal Task Send<T>(ushort opcode, T value) => FrameCodec.WriteJsonAsync(_peer!.GetStream(), opcode, value);
        public void Dispose() { _peer?.Dispose(); _listener.Stop(); }
    }
}

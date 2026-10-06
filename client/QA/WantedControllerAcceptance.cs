using Godot;
using Jianxia2.Shared;
using System.Text.Json;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    // Scripted loopback exercises production GameConnection/controller/UI. These
    // fixtures test reply boundaries; they do not execute or prove GS source Lua.
    internal async Task RunWantedBoundaryAcceptance()
    {
        int assertions = 0; bool render = !_ui.WantedEnvelopeProbeOnly; bool checkedMalformedDialogue = false;
        void Check(bool value, string name) { assertions++; if (!value) throw new InvalidOperationException(name); GD.Print("PASS WANTED_BOUNDARY " + name); }
        async Task Until(Func<bool> predicate)
        {
            var deadline = DateTime.UtcNow.AddSeconds(10);
            while (!predicate()) { if (DateTime.UtcNow >= deadline) throw new TimeoutException("wanted_boundary_timeout"); await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); }
        }
        IEnumerable<Node> Desc(Node node) { yield return node; foreach (var child in node.GetChildren()) foreach (var descendant in Desc(child)) yield return descendant; }
        void Inject(WantedReply reply) { _connection.Incoming.Enqueue(new(WantedOp.Reply, WireJson.Encode(reply))); _Process(0); }
        void InjectAction(ActionResult reply) { _connection.Incoming.Enqueue(new(Op.Result, WireJson.Encode(reply))); _Process(0); }
        BusinessActorState Actor(int generation = 1) => new() { CharacterId = 1, Generation = generation, Name = "通缉边界测试角色", Level = 90,
            GsMap = 100, MapName = "泉州", X = 1607, Y = 2970, Cash = 10400000, Saved = true, CanContactLiFengShou = true, InitializationProvenance = "explicit-new-boundary-fixture" };
        WantedStateView State(long revision = 10, string assignment = "fixture-assignment-A") => new(assignment, revision, "new-test-fixture: controller boundary only",
            new Dictionary<int, long> { [1100] = 1, [1105] = 501 }, new(501, 3, "可信导入测试目标", 100, 1607, 2970, "\\script\\task\\killer\\killer_talk.lua", 450, true), true, true, "");
        WantedReply Reply(string request, ushort opcode, WantedStateView? state) => new() { RequestId = request, RequestOpcode = opcode,
            CharacterId = 1, Generation = 1, ScriptSucceeded = true, Saved = true, State = state };
        BusinessDialogue Dialogue() => new("opaque-fixture-session", 1, "NpcName：服务器原文；PlayerName，请作选择。",
            [new("opaque-fixture-choice", "源菜单测试选项", true, null), new("opaque-disabled-choice", "不可用测试选项", false, "测试拒绝原因")]);
        async Task Events(UiScriptedPeer peer)
        {
            var events = (await peer.Read(BusinessOp.EventsRequest)).Json<BusinessEventsRequest>();
            await peer.Send(BusinessOp.EventsPage, new BusinessEventsPage { RequestId = events.RequestId, CharacterId = 1 });
            await Until(() => _pendingEvents is null);
        }
        async Task<UiScriptedPeer> Begin()
        {
            var peer = new UiScriptedPeer(); _port = peer.Port;
            Authenticate("isolatedwantedfixture", Convert.ToHexString(System.Security.Cryptography.RandomNumberGenerator.GetBytes(24)), false);
            await peer.Accept(); var auth = (await peer.Read(Op.AuthLogin)).Json<AuthRequest>();
            await peer.Send(Op.AuthResult, new AuthResult { RequestId = auth.RequestId, Success = true, RuntimeMode = "gs-business-lua55-online-v1",
                Characters = [new() { Id = 1, Name = "通缉边界测试角色", Level = 90, MapId = 100 }] });
            await Until(() => _authenticated && _ui.Page == "characters");
            EnterWanted(); Check(!_inWanted, "selected_owned_actor_gates_audit_entry");
            OnRequest(Op.CharacterSelect, new CharacterSelectRequest { CharacterId = 1 }); var selection = (await peer.Read(Op.CharacterSelect)).Json<CharacterSelectRequest>();
            await peer.Send(Op.Result, new ActionResult { RequestId = selection.RequestId, RequestOpcode = Op.CharacterSelect, Success = true });
            await peer.Send(BusinessOp.State, Actor()); await Until(() => _ui.Page == "business"); await Events(peer); return peer;
        }
        async Task<string> Enter(UiScriptedPeer peer)
        {
            EnterWanted(); var close = (await peer.Read(BusinessOp.NpcClose)).Json<EmptyRequest>();
            await peer.Send(Op.Result, new ActionResult { RequestId = close.RequestId, RequestOpcode = BusinessOp.NpcClose, Success = true });
            return (await peer.Read(WantedOp.StateRequest)).Json<EmptyRequest>().RequestId;
        }
        async Task<string> Open(UiScriptedPeer peer, WantedStateView state)
        {
            RequestWanted(WantedOp.Open); var request = (await peer.Read(WantedOp.Open)).Json<WantedOpenRequest>();
            Check(request.AssignmentId == state.AssignmentId && request.Revision == state.Revision && request.TargetGeneration == state.Target.Generation, "open_uses_only_server_assignment_revision_and_target_generation");
            if (!checkedMalformedDialogue)
            {
                var prior = _wantedReply;
                Inject(Reply(request.RequestId, WantedOp.Open, state with { Revision = state.Revision + 1 }) with { Dialogue = Dialogue() with { Title = null! } });
                Check(_pendingWanted?.Id == request.RequestId && ReferenceEquals(_wantedReply, prior) && _ui.WantedBusy, "null_dialogue_title_is_rejected_before_pending_or_snapshot_change");
                Inject(Reply(request.RequestId, WantedOp.Open, state with { Revision = state.Revision + 1 }) with { Dialogue = Dialogue() with { Options = [new("opaque-fixture-choice", null!, true, null)] } });
                Check(_pendingWanted?.Id == request.RequestId && ReferenceEquals(_wantedReply, prior) && _ui.WantedBusy, "null_option_text_is_rejected_before_pending_or_snapshot_change");
                checkedMalformedDialogue = true;
            }
            await peer.Send(WantedOp.Reply, Reply(request.RequestId, WantedOp.Open, state with { Revision = state.Revision + 1 }) with { Dialogue = Dialogue() });
            await Until(() => _pendingWanted is null && _wantedReply?.Dialogue is not null); return request.RequestId;
        }
        EnterWanted(); Check(!_inWanted, "authentication_gates_audit_entry");
        using (var peer = await Begin())
        {
            string id = await Enter(peer);
            Check(_inWanted && _ui.Page == "wanted" && !_station.IsReady && !_ui.ModalOpen && _ui.BusinessDialogue is null, "entry_retires_business_presentation_without_substitute_npc");
            EnterTraining(); Check(!_inTraining, "audit_entry_excludes_training");
            foreach (var invalid in new[] { Reply("foreign-id", WantedOp.StateRequest, State()), Reply(id, WantedOp.Open, State()),
                Reply(id, WantedOp.StateRequest, State()) with { CharacterId = 2 }, Reply(id, WantedOp.StateRequest, State()) with { Generation = 2 },
                Reply(id, WantedOp.StateRequest, State()) with { Version = 2 } })
            { Inject(invalid); Check(_pendingWanted?.Id == id && _wantedReply is null && _ui.WantedBusy, "foreign_or_invalid_envelope_cannot_clear_busy"); }
            foreach (var (invalid, name) in new (WantedReply, string)[]
            {
                (Reply(id, WantedOp.StateRequest, State() with { Target = State().Target with { ScriptBinding = null! } }), "null_target_script_binding"),
                (Reply(id, WantedOp.StateRequest, State() with { Target = State().Target with { Name = null! } }), "null_target_name"),
                (Reply(id, WantedOp.StateRequest, State() with { Provenance = null! }), "null_state_provenance"),
                (Reply(id, WantedOp.StateRequest, State() with { AvailabilityCode = null! }), "null_availability_code"),
                (Reply(id, WantedOp.StateRequest, State()) with { Code = null! }, "null_reply_code"),
                (Reply(id, WantedOp.StateRequest, State()) with { Notice = null! }, "null_reply_notice"),
                (Reply(id, WantedOp.StateRequest, State()) with { Dialogue = Dialogue() }, "state_reply_cannot_supply_dialogue")
            })
            {
                Inject(invalid);
                Check(_pendingWanted?.Id == id && _pending.ContainsKey(id) && _wantedReply is null && _ui.WantedBusy, name + "_keeps_pending_and_snapshot");
            }
            InjectAction(new() { RequestId = "unrelated", RequestOpcode = WantedOp.StateRequest, Error = "wanted_source_profile_not_enabled" });
            Check(_pendingWanted?.Id == id && _ui.WantedBusy, "unrelated_action_failure_cannot_unlock_audit");
            await peer.Send(WantedOp.Reply, Reply(id, WantedOp.StateRequest, null) with { Code = "wanted_state_unknown" });
            await Until(() => _pendingWanted is null);
            Check(_wantedReply?.State is null && _wantedReply?.Code == "wanted_state_unknown", "unknown_import_remains_unknown_without_task_or_target_fabrication");
            if (render) Check(_ui.WantedTaskText.Contains("未知") && _ui.WantedResultText.Contains("wanted_state_unknown"), "unknown_import_ui_reports_unknown");
            RequestWanted(WantedOp.Open); Check(_pendingWanted is null, "unknown_import_blocks_open");
            RequestWanted(WantedOp.StateRequest); id = (await peer.Read(WantedOp.StateRequest)).Json<EmptyRequest>().RequestId;
            await peer.Send(WantedOp.Reply, Reply(id, WantedOp.StateRequest, State())); await Until(() => _pendingWanted is null);
            if (render) Check(_ui.WantedTaskText.Contains("任务1100 = 1") && _ui.WantedTargetText.Contains("450 秒") && _ui.WantedTargetText.Contains("定时器500：启用"), "server_task_lifetime_and_timer_visible");
            string opened = await Open(peer, State());
            if (render)
            {
            Check(_ui.WantedSpeaker == "可信导入测试目标" && _ui.WantedSpeaker != "李丰收", "source_dialogue_receives_explicit_imported_target_speaker");
            var originalPanel = Desc(_ui).OfType<Jianxia2.Client.UI.SourcePrefabView>().Single(view => view.SourcePath == "Assets/Resources/NpcMainWindow.prefab");
            string rendered = Desc(originalPanel).OfType<RichTextLabel>().Single(label => label.Name == "WantedDialogueText").Text;
            Check(rendered.Contains("可信导入测试目标") && rendered.Contains("通缉边界测试角色") && !rendered.Contains("李丰收"), "original_prefab_rich_text_resolves_target_and_player_names");
            Check(Desc(originalPanel).OfType<Button>().Single(button => button.Name == "WantedOption_1").Disabled, "source_unavailable_option_is_visibly_disabled");
            }
            var shown = _wantedReply!; var menu = shown.Dialogue!;
            Inject(Reply(opened, WantedOp.Open, State(99)) with { Dialogue = Dialogue() });
            Check(ReferenceEquals(_wantedReply, shown), "duplicate_reply_cannot_replace_new_snapshot");
            ChooseWanted(menu with { Session = "forged-session" }, menu.Options[0]);
            ChooseWanted(menu, menu.Options[0] with { Token = "forged-option" });
            ChooseWanted(menu, menu.Options[1]); Check(_pendingWanted is null, "foreign_or_disabled_local_menu_does_not_send");
            ChooseWanted(menu, menu.Options[0]); var chosen = (await peer.Read(WantedOp.Choose)).Json<WantedChooseRequest>();
            Check(chosen.AssignmentId == State().AssignmentId && chosen.Session == menu.Session && chosen.Option == menu.Options[0].Token && chosen.DialogueRevision == menu.Revision, "choice_relays_exact_opaque_session_option_and_revision");
            ChooseWanted(menu, menu.Options[0]); Check(_pendingWanted?.Id == chosen.RequestId, "repeat_choice_keeps_single_pending_request");
            foreach (var invalid in new[] { Reply(chosen.RequestId, WantedOp.Choose, State(12, "foreign-assignment")),
                Reply(chosen.RequestId, WantedOp.Choose, State(10)),
                Reply(chosen.RequestId, WantedOp.Choose, State(12) with { Target = State().Target with { Identity = 999 } }),
                Reply(chosen.RequestId, WantedOp.Choose, State(12) with { Target = State().Target with { Generation = 4 } }) })
            { Inject(invalid); Check(_pendingWanted?.Id == chosen.RequestId && ReferenceEquals(_wantedReply, shown) && _ui.WantedBusy, "stale_revision_or_foreign_target_keeps_pending_and_snapshot"); }
            if (render) _ui.CloseModal(); else CloseWantedDialogue(); var closed = (await peer.Read(WantedOp.Close)).Json<EmptyRequest>();
            Inject(Reply(chosen.RequestId, WantedOp.Choose, State(12)) with { Dialogue = Dialogue() });
            Check(!_ui.ModalOpen && _ui.WantedDialogue is null && _pendingWanted?.Id == closed.RequestId, "close_retires_inflight_choice_and_blocks_late_reopen");
            var beforeCloseReply = _wantedReply;
            Inject(Reply(closed.RequestId, WantedOp.Close, State(11)) with { Dialogue = Dialogue() });
            Check(_pendingWanted?.Id == closed.RequestId && _pending.ContainsKey(closed.RequestId) && ReferenceEquals(_wantedReply, beforeCloseReply) && !_ui.ModalOpen,
                "close_reply_cannot_supply_dialogue_or_consume_pending");
            await peer.Send(WantedOp.Reply, Reply(closed.RequestId, WantedOp.Close, State(11))); await Until(() => _pendingWanted is null);
            await Open(peer, State(11)); menu = _wantedReply!.Dialogue!;
            ChooseWanted(menu, menu.Options[0]); chosen = (await peer.Read(WantedOp.Choose)).Json<WantedChooseRequest>();
            var surrendered = State(13) with { Tasks = new Dictionary<int, long> { [1100] = 2, [1105] = 501 }, Timer500Active = false, CanOpen = false,
                AvailabilityCode = "wanted_target_inactive", Target = State().Target with { ScriptBinding = "", LifetimeSeconds = 0, Active = false } };
            await peer.Send(WantedOp.Reply, Reply(chosen.RequestId, WantedOp.Choose, surrendered) with
            { Events = [new(1, "Random", "NEW server draw at original source call", 0, 95), new(2, "SetTask", "", 1100, 2), new(3, "RemoveTrigger", "500"), new(4, "SetNpcLifeTime", "", 0, 0)] });
            await Until(() => _pendingWanted is null);
            Check(_wantedReply?.State?.Tasks[1100] == 2 && _wantedReply.State.Target.LifetimeSeconds == 0 && !_wantedReply.State.Target.Active && !_wantedReply.State.Timer500Active, "surrender_reply_keeps_authoritative_terminal_state");
            if (render) Check(_ui.WantedTaskText.Contains("任务1100 = 2") && _ui.WantedTargetText.Contains("0 秒") && _ui.WantedTargetText.Contains("定时器500：停止") && _ui.WantedTargetText.Contains("已撤除"), "surrender_fixture_displays_only_server_terminal_state");
            if (render) Check(_ui.WantedEventsText.Contains("Random：NEW server draw at original source call · 值 95") && _ui.WantedEventsText.Contains("SetTask · 任务1100：值 2"), "server_draw_and_task_events_visible");
            RequestWanted(WantedOp.Open); Check(_pendingWanted is null, "inactive_target_cannot_reopen");
            RequestWanted(WantedOp.StateRequest); id = (await peer.Read(WantedOp.StateRequest)).Json<EmptyRequest>().RequestId;
            var replacement = State(1, "fixture-assignment-B");
            await peer.Send(WantedOp.Reply, Reply(id, WantedOp.StateRequest, replacement)); await Until(() => _pendingWanted is null);
            Check(_wantedReply?.Dialogue is null && _wantedReply?.State?.AssignmentId == replacement.AssignmentId, "refreshed_assignment_retires_old_menu");
            if (render) Check(_ui.WantedDialogue is null && !_ui.WantedEventsText.Contains("95"), "refreshed_assignment_resets_ui_event_cursor");
            await Open(peer, replacement); menu = _wantedReply!.Dialogue!;
            ChooseWanted(menu, menu.Options[0]); chosen = (await peer.Read(WantedOp.Choose)).Json<WantedChooseRequest>();
            var fighting = replacement with { Revision = 3, CanOpen = false, AvailabilityCode = "wanted_interrupted_call", Target = replacement.Target with { ScriptBinding = "\\script\\task\\killer\\killer_fight.lua" } };
            await peer.Send(WantedOp.Reply, Reply(chosen.RequestId, WantedOp.Choose, fighting) with { ScriptSucceeded = false, Code = "wanted_combat_unsupported",
                Events = [new(1, "Random", "", 0, 42), new(2, "Say", "源战斗前缀文本"), new(3, "SetNpcScript", fighting.Target.ScriptBinding)] });
            await Until(() => _pendingWanted is null);
            Check(_wantedReply?.Code == "wanted_combat_unsupported" && !_wantedReply.ScriptSucceeded && _wantedReply.State?.Tasks[1100] == 1 && _wantedReply.State.Target.LifetimeSeconds == 450 && _wantedReply.State.Timer500Active && _wantedReply.State.Target.ScriptBinding.EndsWith("killer_fight.lua"), "unsupported_combat_reply_retains_partial_effects_without_fabricating_completion");
            if (render) Check(_ui.WantedResultText.Contains("wanted_combat_unsupported") && _ui.WantedTaskText.Contains("任务1100 = 1") && _ui.WantedTargetText.Contains("killer_fight.lua") && _ui.WantedTargetText.Contains("450 秒") && _ui.WantedTargetText.Contains("定时器500：启用"), "unsupported_combat_prefix_preserves_authoritative_partial_effects");
            RequestWanted(WantedOp.StateRequest); id = (await peer.Read(WantedOp.StateRequest)).Json<EmptyRequest>().RequestId;
            foreach (var (invalid, name) in new (ActionResult, string)[]
            {
                (new() { Version = 2, RequestId = id, RequestOpcode = WantedOp.StateRequest, Error = "unsupported-version" }, "action_result_version"),
                (new() { RequestId = null!, RequestOpcode = WantedOp.StateRequest, Error = "missing-request" }, "action_result_null_request_id"),
                (new() { RequestId = id, RequestOpcode = WantedOp.StateRequest, Error = null! }, "action_result_null_error")
            })
            {
                InjectAction(invalid);
                Check(_pendingWanted?.Id == id && _pending.ContainsKey(id) && _ui.WantedBusy, name + "_cannot_consume_pending");
            }
            InjectAction(new() { RequestId = id, RequestOpcode = WantedOp.Open, Error = "wrong-opcode" });
            Check(_pendingWanted?.Id == id, "wrong_opcode_action_result_cannot_unlock_pending");
            InjectAction(new() { RequestId = id, RequestOpcode = WantedOp.StateRequest, Error = "wanted_source_profile_not_enabled" });
            Check(_pendingWanted is null && !_ui.WantedBusy && _wantedReply?.Code == "wanted_combat_unsupported", "matched_action_failure_unlocks_without_fabricating_result");
            if (render) Check(_ui.BusinessStatus.Contains("wanted_source_profile_not_enabled"), "matched_failure_reason_visible");
            RequestWanted(WantedOp.StateRequest); id = (await peer.Read(WantedOp.StateRequest)).Json<EmptyRequest>().RequestId;
            _connectionGeneration++; Inject(Reply(id, WantedOp.StateRequest, fighting));
            Check(_pendingWanted?.Id == id, "connection_epoch_rejects_old_pending_reply");
            _connectionGeneration--; // Restore only this explicit QA perturbation before testing the other epoch.
            _authenticationGeneration++; Inject(Reply(id, WantedOp.StateRequest, fighting));
            Check(_pendingWanted?.Id == id, "authentication_epoch_rejects_old_pending_reply");
            ReturnFromWanted(); await peer.Read(WantedOp.Close); var restore = (await peer.Read(BusinessOp.StateRequest)).Json<EmptyRequest>();
            Check(_ui.Page == "business" && !_inWanted && _wantedReply is null && _pendingWanted is null && _cachedBusinessState?.Cash == 10400000, "return_retires_audit_and_restores_business_snapshot");
            Inject(Reply(id, WantedOp.StateRequest, fighting)); Check(_ui.Page == "business" && _wantedReply is null, "late_reply_after_return_is_ignored");
            await peer.Send(BusinessOp.State, Actor() with { RequestId = restore.RequestId }); await Events(peer);
            id = await Enter(peer); Logout(); var logout = (await peer.Read(Op.Logout)).Json<EmptyRequest>();
            Inject(Reply(id, WantedOp.StateRequest, State()));
            Check(_ui.Page == "login" && !_inWanted && _pendingWanted is null && _wantedReply is null && _selected == 0, "logout_retires_audit_before_ack");
            await peer.Send(Op.Result, new ActionResult { RequestId = logout.RequestId, RequestOpcode = Op.Logout, Success = true }); await Until(() => !_logoutPending);
        }
        using (var peer = await Begin())
        {
            string id = await Enter(peer); var retired = _connection;
            retired.Notices.Enqueue("wanted-test-disconnect"); retired.Incoming.Enqueue(new(WantedOp.Reply, WireJson.Encode(Reply(id, WantedOp.StateRequest, State())))); _Process(0);
            Check(_ui.Page == "login" && !_inWanted && _pendingWanted is null && _wantedReply is null && !ReferenceEquals(retired, _connection), "disconnect_discards_same_tick_reply_and_retires_connection");
        }
        using (var peer = await Begin())
        {
            string id = await Enter(peer); _connection.Incoming.Enqueue(new(BusinessOp.State, WireJson.Encode(Actor(2)))); _Process(0); await Events(peer);
            Inject(Reply(id, WantedOp.StateRequest, State()));
            Check(!_inWanted && _ui.Page == "business" && _wantedReply is null && _pendingWanted is null && _cachedBusinessState?.Generation == 2, "new_actor_generation_retires_audit_and_late_reply"); ConnectionLost();
        }
        if (!render)
        {
            Check(_ui.GetChildCount() == 0 && Jianxia2.Client.UI.SourceFonts.CachedFontCount == 0, "no_ui_nodes_fonts_or_substitute_assets_loaded");
            Check(_station.CreatedScenes == 0 && _training.CreatedScenes == 0, "no_presentation_model_or_scene_constructed");
        }
        string report = JsonSerializer.Serialize(new { success = true, assertions, uiRendered = render, sourceAssetsTested = render,
            mode = render ? "original-source-ui-boundary" : "engine-injected-envelope-tests", engine = Engine.GetVersionInfo()["string"].AsString(),
            transport = "production GameConnection with scripted loopback peer; explicit queue injection for deterministic negative replies",
            limits = render ? "Controller and original source-dialogue UI boundary checks only. No actual source execution, real server, formal NPC model, combat, mouse or pixel approval." : "Actual production BusinessMain/GameConnection controller envelope tests in Godot with presentation suppressed. No UI or source asset validation, no actual source execution, real BusinessHost, combat, mouse or pixel approval." }, new JsonSerializerOptions { WriteIndented = true });
        string output = OS.GetEnvironment("WANTED_UI_QA_REPORT"); if (output.Length > 0) File.WriteAllText(output, report + "\n"); GD.Print(report);
    }
}

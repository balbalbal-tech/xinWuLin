using Godot;
using Jianxia2.Shared;
using System.Text.Json;
using System.Text.Json.Nodes;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    // Production controller + real loopback TCP; only negative-envelope packets
    // are injected into the receive queue to make ordering deterministic.
    internal async Task RunWantedTurnInBoundaryAcceptance()
    {
        int assertions = 0;
        void Check(bool value, string name) { assertions++; if (!value) throw new InvalidOperationException(name); GD.Print("PASS WANTED_TURNIN_BOUNDARY " + name); }
        async Task Until(Func<bool> condition)
        {
            var deadline = DateTime.UtcNow.AddSeconds(10);
            while (!condition()) { if (DateTime.UtcNow >= deadline) throw new TimeoutException("wanted_turnin_boundary_timeout"); await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); }
        }
        BusinessActorState Actor(int generation = 1) => new() { CharacterId = 1, Generation = generation, Name = "捕头交付测试角色", Level = 90,
            GsMap = 100, MapName = "泉州", X = 1607, Y = 2970, Cash = 40000, Saved = true, InitializationProvenance = "explicit-new-controller-fixture" };
        WantedStateView Assignment() => new("turnin-assignment-A", 5, "new-test-fixture", new Dictionary<int, long> { [1100] = 2, [1105] = 501 },
            new(501, 3, "已投降测试目标", 100, 1607, 2970, "", 0, false), false, false, "wanted_target_inactive");
        WantedTurnInStateView State(long revision = 10, long assignmentRevision = 5, string assignment = "turnin-assignment-A") => new(
            assignment, assignmentRevision, revision, "explicit-controller-fixture-not-source-execution", true, "", 40000, 20,
            new Dictionary<int, long> { [0] = 90, [1100] = 2, [1108] = 1, [1110] = 0, [1115] = 9 },
            [new("held-1", 2, 0, 338, 1, 1, "显式测试实有物品", 100)], 10, 100, 1000, "");
        WantedTurnInReply Reply(string id, ushort opcode, WantedTurnInStateView? state) => new()
        { RequestId = id, RequestOpcode = opcode, CharacterId = 1, Generation = 1, ScriptSucceeded = true, Saved = true, State = state };
        void Inject(WantedTurnInReply reply) { _connection.Incoming.Enqueue(new(WantedTurnInOp.Reply, WireJson.Encode(reply))); _Process(0); }
        void Action(ActionResult reply) { _connection.Incoming.Enqueue(new(Op.Result, WireJson.Encode(reply))); _Process(0); }
        async Task Events(UiScriptedPeer peer)
        {
            var request = (await peer.Read(BusinessOp.EventsRequest)).Json<BusinessEventsRequest>();
            await peer.Send(BusinessOp.EventsPage, new BusinessEventsPage { RequestId = request.RequestId, CharacterId = 1 });
            await Until(() => _pendingEvents is null);
        }
        async Task<UiScriptedPeer> Begin()
        {
            var peer = new UiScriptedPeer(); _port = peer.Port;
            Authenticate("turnincontrollerfixture", Convert.ToHexString(System.Security.Cryptography.RandomNumberGenerator.GetBytes(24)), false);
            await peer.Accept(); var auth = (await peer.Read(Op.AuthLogin)).Json<AuthRequest>();
            await peer.Send(Op.AuthResult, new AuthResult { RequestId = auth.RequestId, Success = true, RuntimeMode = "gs-business-lua55-online-v1",
                Characters = [new() { Id = 1, Name = "捕头交付测试角色", Level = 90, MapId = 100 }] });
            await Until(() => _authenticated && _ui.Page == "characters");
            EnterWantedTurnIn(); Check(!_inWantedTurnIn, "unselected_actor_cannot_enter_turnin");
            OnRequest(Op.CharacterSelect, new CharacterSelectRequest { CharacterId = 1 }); var selected = (await peer.Read(Op.CharacterSelect)).Json<CharacterSelectRequest>();
            await peer.Send(Op.Result, new ActionResult { RequestId = selected.RequestId, RequestOpcode = Op.CharacterSelect, Success = true });
            await peer.Send(BusinessOp.State, Actor()); await Until(() => _ui.Page == "business"); await Events(peer); return peer;
        }
        async Task<string> Enter(UiScriptedPeer peer)
        {
            EnterWanted(); var close = (await peer.Read(BusinessOp.NpcClose)).Json<EmptyRequest>();
            await peer.Send(Op.Result, new ActionResult { RequestId = close.RequestId, RequestOpcode = BusinessOp.NpcClose, Success = true });
            var wanted = (await peer.Read(WantedOp.StateRequest)).Json<EmptyRequest>();
            await peer.Send(WantedOp.Reply, new WantedReply { RequestId = wanted.RequestId, RequestOpcode = WantedOp.StateRequest,
                CharacterId = 1, Generation = 1, ScriptSucceeded = true, Saved = true, State = Assignment() });
            await Until(() => _pendingWanted is null); EnterWantedTurnIn();
            await peer.Read(WantedOp.Close); return (await peer.Read(WantedTurnInOp.StateRequest)).Json<EmptyRequest>().RequestId;
        }
        Check(WantedEnvelopeProbeOnly && _ui.WantedEnvelopeProbeOnly, "qa_explicitly_suppresses_presentation");
        EnterWantedTurnIn(); Check(!_inWantedTurnIn, "authentication_gates_turnin");
        using (var peer = await Begin())
        {
            string id = await Enter(peer);
            Check(_inWanted && _inWantedTurnIn && _ui.Page == "wanted-turnin" && _wantedReply is null && _pendingWanted is null, "entry_retires_target_session_and_uses_logical_officer_mode");
            EnterTraining(); RequestWanted(WantedOp.Open);
            Check(!_inTraining && _pendingWanted is null, "turnin_excludes_training_and_target_commands");
            foreach (string field in new[] { "cash", "reputation", "freeCells", "currentWeight", "maxWeight", "canFinish", "tasks", "inventoryItems", "pendingEntry" })
            {
                var json = System.Text.Json.Nodes.JsonNode.Parse(WireJson.Encode(Reply(id, WantedTurnInOp.StateRequest, State())))!;
                json["state"]!.AsObject().Remove(field);
                _connection.Incoming.Enqueue(new(WantedTurnInOp.Reply, System.Text.Encoding.UTF8.GetBytes(json.ToJsonString()))); _Process(0);
                Check(_pendingWantedTurnIn?.Id == id && _wantedTurnInReply is null && _ui.WantedTurnInBusy, "omitted_" + field + "_stays_unknown_without_default");
            }
            _connection.Incoming.Enqueue(new(WantedTurnInOp.Reply, System.Text.Encoding.UTF8.GetBytes("{"))); _Process(0);
            Check(_pendingWantedTurnIn?.Id == id && _wantedTurnInReply is null, "malformed_json_does_not_crash_or_consume_pending");
            foreach (var (group, fields) in new (string, string[])[]
            {
                ("envelope", ["version", "characterId", "generation", "requestOpcode"]),
                ("state", ["assignmentRevision", "revision", "cash", "reputation", "freeCells", "currentWeight", "maxWeight"]),
                ("item", ["genre", "detail", "particular", "quantity", "rawStatus", "unitWeight"]),
                ("tasks", ["0", "1100", "1108", "1110", "1115"]),
                ("event", ["sequence", "taskId", "value"])
            })
            foreach (string field in fields)
            {
                var json = JsonNode.Parse(WireJson.Encode(Reply(id, WantedTurnInOp.StateRequest, State()) with { Events = [new(1, "SetTask", "fixture", 1100, 2)] }))!;
                JsonNode scope = group switch { "state" => json["state"]!, "item" => json["state"]!["inventoryItems"]![0]!,
                    "tasks" => json["state"]!["tasks"]!, "event" => json["events"]![0]!, _ => json };
                scope[field] = scope[field]!.ToJsonString();
                _connection.Incoming.Enqueue(new(WantedTurnInOp.Reply, System.Text.Encoding.UTF8.GetBytes(json.ToJsonString()))); _Process(0);
                Check(_pendingWantedTurnIn?.Id == id && _pending.ContainsKey(id) && _wantedTurnInReply is null && _ui.WantedTurnInBusy,
                    "quoted_" + group + "_" + field + "_cannot_consume_pending_or_snapshot");
            }
            foreach (string field in new[] { "sequence", "kind", "text", "taskId", "value" })
            {
                var json = JsonNode.Parse(WireJson.Encode(Reply(id, WantedTurnInOp.StateRequest, State()) with { Events = [new(1, "SetTask", "fixture", 1100, 2)] }))!;
                json["events"]![0]!.AsObject().Remove(field);
                _connection.Incoming.Enqueue(new(WantedTurnInOp.Reply, System.Text.Encoding.UTF8.GetBytes(json.ToJsonString()))); _Process(0);
                Check(_pendingWantedTurnIn?.Id == id && _wantedTurnInReply is null && _ui.WantedTurnInEventsText.Length == 0,
                    "omitted_event_" + field + "_cannot_fabricate_task0_or_value0");
            }
            foreach (var invalid in new[] { Reply("other", WantedTurnInOp.StateRequest, State()), Reply(id, WantedTurnInOp.Finish, State()),
                Reply(id, WantedTurnInOp.StateRequest, State()) with { CharacterId = 2 }, Reply(id, WantedTurnInOp.StateRequest, State()) with { Generation = 2 },
                Reply(id, WantedTurnInOp.StateRequest, State()) with { Version = 2 }, Reply(id, WantedTurnInOp.StateRequest, State()) with { RequestId = null! },
                Reply(id, WantedTurnInOp.StateRequest, State()) with { Code = null! }, Reply(id, WantedTurnInOp.StateRequest, State()) with { Notice = null! },
                Reply(id, WantedTurnInOp.StateRequest, State()) with { Events = null! }, Reply(id, WantedTurnInOp.StateRequest, State()) with { Events = [new(0, "Say", "bad")] },
                Reply(id, WantedTurnInOp.StateRequest, State()) with { Events = [new(1, "Say", "a"), new(1, "Say", "b")] },
                Reply(id, WantedTurnInOp.StateRequest, State() with { Tasks = null! }), Reply(id, WantedTurnInOp.StateRequest, State() with { InventoryItems = null! }),
                Reply(id, WantedTurnInOp.StateRequest, State() with { Provenance = "" }), Reply(id, WantedTurnInOp.StateRequest, State() with { PendingEntry = null! }),
                Reply(id, WantedTurnInOp.StateRequest, State() with { Tasks = new Dictionary<int, long> { [1100] = 2 } }),
                Reply(id, WantedTurnInOp.StateRequest, State() with { InventoryItems = [new("held-1", 2, 0, 338, 0, 1, "bad", 1)] }),
                Reply(id, WantedTurnInOp.StateRequest, State() with { FreeCells = -1 }), Reply(id, WantedTurnInOp.StateRequest, State() with { PendingEntry = "FinishTask" }) })
            {
                Inject(invalid); Check(_pendingWantedTurnIn?.Id == id && _pending.ContainsKey(id) && _wantedTurnInReply is null && _ui.WantedTurnInBusy,
                    "invalid_envelope_or_unknown_field_cannot_consume_pending_or_snapshot");
            }
            // Defensive UI semantics stay honest even if a server reports its
            // global saved snapshot as successful while the profile is unknown.
            await peer.Send(WantedTurnInOp.Reply, Reply(id, WantedTurnInOp.StateRequest, null) with { ScriptSucceeded = true, Code = "wanted_turnin_profile_unknown" });
            await Until(() => _pendingWantedTurnIn is null);
            Check(_wantedTurnInReply?.State is null && _ui.WantedTurnInStateText.Contains("未知") && _ui.WantedTurnInInventoryText.Contains("未知"), "missing_profile_is_unknown_without_zero_cash_or_items");
            Check(_ui.WantedTurnInResultText.Contains("交付档案未知") && !_ui.WantedTurnInResultText.Contains("已执行") &&
                _ui.WantedTurnInResultText.Contains("不代表交付档案已知"), "unknown_profile_never_claims_execution_or_known_saved_rewards");
            RequestWantedTurnIn(WantedTurnInOp.Finish); Check(_pendingWantedTurnIn is null, "unknown_profile_cannot_finish");
            RequestWantedTurnIn(WantedTurnInOp.StateRequest); id = (await peer.Read(WantedTurnInOp.StateRequest)).Json<EmptyRequest>().RequestId;
            await peer.Send(WantedTurnInOp.Reply, Reply(id, WantedTurnInOp.StateRequest, State())); await Until(() => _pendingWantedTurnIn is null);
            var shown = _wantedTurnInReply;
            Check(_ui.WantedTurnInStateText.Contains("现金 40000") && _ui.WantedTurnInStateText.Contains("任务0=90") &&
                _ui.WantedTurnInInventoryText.Contains("显式测试实有物品 × 1") && _ui.WantedTurnInInventoryText.Contains("原始标志 1"), "formatted_state_uses_server_cash_tasks_and_raw_item_status");
            Inject(Reply(id, WantedTurnInOp.StateRequest, State(99))); Check(ReferenceEquals(shown, _wantedTurnInReply), "duplicate_state_reply_cannot_replace_snapshot");
            RequestWantedTurnIn(WantedTurnInOp.Finish); var finish = (await peer.Read(WantedTurnInOp.Finish)).Json<WantedTurnInFinishRequest>();
            Check(finish.AssignmentId == State().AssignmentId && finish.AssignmentRevision == 5 && finish.Revision == 10, "finish_relays_only_server_assignment_and_two_revisions");
            using (var json = JsonDocument.Parse(WireJson.Encode(finish)))
                Check(json.RootElement.EnumerateObject().Count() == 5, "finish_wire_has_only_version_request_id_assignment_id_and_revisions");
            RequestWantedTurnIn(WantedTurnInOp.Finish); Check(_pendingWantedTurnIn?.Id == finish.RequestId, "repeated_click_retains_one_finish_request");
            foreach (var invalid in new[] { Reply(finish.RequestId, WantedTurnInOp.Finish, null), Reply(finish.RequestId, WantedTurnInOp.Finish, State(11, 6, "foreign")),
                Reply(finish.RequestId, WantedTurnInOp.Finish, State(9)), Reply(finish.RequestId, WantedTurnInOp.Finish, State(11, 4)) })
            { Inject(invalid); Check(_pendingWantedTurnIn?.Id == finish.RequestId && ReferenceEquals(shown, _wantedTurnInReply), "foreign_assignment_or_old_revision_cannot_finish"); }
            var prefix = State(11, 6) with { Cash = 60000, Reputation = 30, CanFinish = false, PendingEntry = "FinishTask", AvailabilityCode = "wanted_turnin_interrupted_call" };
            await peer.Send(WantedTurnInOp.Reply, Reply(finish.RequestId, WantedTurnInOp.Finish, prefix) with { ScriptSucceeded = false, Saved = false,
                Code = "explicit_fixture_checkpoint_failure", Events = [new(1, "ModifyMoney", "fixture prefix only", 0, 20000)] });
            await Until(() => _pendingWantedTurnIn is null);
            Check(_wantedTurnInReply?.State?.Cash == 60000 && _ui.WantedTurnInResultText.Contains("实际执行前缀") &&
                _ui.WantedTurnInResultText.Contains("尚未确认") && _ui.WantedTurnInStateText.Contains("FinishTask"), "failed_script_keeps_real_prefix_and_unconfirmed_save_neutral");
            RequestWantedTurnIn(WantedTurnInOp.Finish); Check(_pendingWantedTurnIn is null, "interrupted_profile_blocks_replay");
            RequestWantedTurnIn(WantedTurnInOp.StateRequest); id = (await peer.Read(WantedTurnInOp.StateRequest)).Json<EmptyRequest>().RequestId;
            await peer.Send(WantedTurnInOp.Reply, Reply(id, WantedTurnInOp.StateRequest, State(12, 7))); await Until(() => _pendingWantedTurnIn is null);
            RequestWantedTurnIn(WantedTurnInOp.Finish); finish = (await peer.Read(WantedTurnInOp.Finish)).Json<WantedTurnInFinishRequest>();
            CloseWantedTurnInDialogue(); id = (await peer.Read(WantedTurnInOp.StateRequest)).Json<EmptyRequest>().RequestId;
            shown = _wantedTurnInReply; Inject(Reply(finish.RequestId, WantedTurnInOp.Finish, State(13, 8)));
            Check(_pendingWantedTurnIn?.Id == id && ReferenceEquals(shown, _wantedTurnInReply) && !_ui.ModalOpen, "close_retires_inflight_finish_and_ignores_late_reply");
            foreach (string field in new[] { "version", "requestId", "requestOpcode", "success", "error" })
            {
                var json = JsonNode.Parse(WireJson.Encode(new ActionResult { RequestId = id, RequestOpcode = WantedTurnInOp.StateRequest, Error = "explicit-fixture-failure" }))!;
                json.AsObject().Remove(field);
                _connection.Incoming.Enqueue(new(Op.Result, System.Text.Encoding.UTF8.GetBytes(json.ToJsonString()))); _Process(0);
                Check(_pendingWantedTurnIn?.Id == id && _pending.ContainsKey(id) && ReferenceEquals(shown, _wantedTurnInReply) && _ui.WantedTurnInBusy,
                    "omitted_action_" + field + "_cannot_consume_turnin_pending");
            }
            foreach (string field in new[] { "version", "requestOpcode", "success", "error" })
            {
                var json = JsonNode.Parse(WireJson.Encode(new ActionResult { RequestId = id, RequestOpcode = WantedTurnInOp.StateRequest, Error = "explicit-fixture-failure" }))!;
                if (field == "error") json[field] = 7; else json[field] = json[field]!.ToJsonString();
                _connection.Incoming.Enqueue(new(Op.Result, System.Text.Encoding.UTF8.GetBytes(json.ToJsonString()))); _Process(0);
                Check(_pendingWantedTurnIn?.Id == id && _pending.ContainsKey(id) && ReferenceEquals(shown, _wantedTurnInReply) && _ui.WantedTurnInBusy,
                    "malformed_or_quoted_action_" + field + "_cannot_consume_turnin_pending");
            }
            _connection.Incoming.Enqueue(new(Op.Result, System.Text.Encoding.UTF8.GetBytes("{"))); _Process(0);
            Check(_pendingWantedTurnIn?.Id == id && _pending.ContainsKey(id) && _ui.WantedTurnInBusy, "malformed_action_json_cannot_crash_or_consume_turnin_pending");
            foreach (var invalid in new[] { new ActionResult { Version = 2, RequestId = id, RequestOpcode = WantedTurnInOp.StateRequest, Error = "bad-version" },
                new ActionResult { RequestId = id, RequestOpcode = WantedTurnInOp.Finish, Error = "wrong-opcode" },
                new ActionResult { RequestId = id, RequestOpcode = WantedTurnInOp.StateRequest, Error = null! } })
            { Action(invalid); Check(_pendingWantedTurnIn?.Id == id && _ui.WantedTurnInBusy, "invalid_action_result_cannot_unlock_pending"); }
            Action(new() { RequestId = id, RequestOpcode = WantedTurnInOp.StateRequest, Error = "wanted_turnin_source_not_enabled" });
            Check(_pendingWantedTurnIn is null && ReferenceEquals(shown, _wantedTurnInReply) && !_ui.WantedTurnInBusy, "matched_failure_unlocks_without_fabricating_state");
            RequestWantedTurnIn(WantedTurnInOp.StateRequest); id = (await peer.Read(WantedTurnInOp.StateRequest)).Json<EmptyRequest>().RequestId;
            _connectionGeneration++; Inject(Reply(id, WantedTurnInOp.StateRequest, State(13, 8)));
            Check(_pendingWantedTurnIn?.Id == id, "connection_generation_rejects_stale_reply"); _connectionGeneration--;
            _authenticationGeneration++; Inject(Reply(id, WantedTurnInOp.StateRequest, State(13, 8)));
            Check(_pendingWantedTurnIn?.Id == id, "authentication_generation_rejects_stale_reply"); _authenticationGeneration--;
            ReturnToWanted(); var returned = (await peer.Read(WantedOp.StateRequest)).Json<EmptyRequest>();
            Inject(Reply(id, WantedTurnInOp.StateRequest, State(13, 8)));
            Check(!_inWantedTurnIn && _inWanted && _ui.Page == "wanted" && _wantedTurnInReply is null && _pendingWantedTurnIn is null, "return_retires_officer_state_and_late_reply");
            await peer.Send(WantedOp.Reply, new WantedReply { RequestId = returned.RequestId, RequestOpcode = WantedOp.StateRequest,
                CharacterId = 1, Generation = 1, ScriptSucceeded = true, Saved = true, State = Assignment() }); await Until(() => _pendingWanted is null);
            EnterWantedTurnIn(); await peer.Read(WantedOp.Close); id = (await peer.Read(WantedTurnInOp.StateRequest)).Json<EmptyRequest>().RequestId;
            Logout(); var logout = (await peer.Read(Op.Logout)).Json<EmptyRequest>(); Inject(Reply(id, WantedTurnInOp.StateRequest, State()));
            Check(!_inWantedTurnIn && !_inWanted && _pendingWantedTurnIn is null && _wantedTurnInReply is null && _selected == 0 && _ui.Page == "login", "logout_retires_all_officer_state_before_ack");
            await peer.Send(Op.Result, new ActionResult { RequestId = logout.RequestId, RequestOpcode = Op.Logout, Success = true }); await Until(() => !_logoutPending);
        }
        using (var peer = await Begin())
        {
            string id = await Enter(peer); var retired = _connection;
            retired.Notices.Enqueue("turnin-test-disconnect"); retired.Incoming.Enqueue(new(WantedTurnInOp.Reply, WireJson.Encode(Reply(id, WantedTurnInOp.StateRequest, State())))); _Process(0);
            Check(!_inWantedTurnIn && _wantedTurnInReply is null && _pendingWantedTurnIn is null && _ui.Page == "login" && !ReferenceEquals(retired, _connection), "disconnect_precedes_and_discards_same_tick_reply");
        }
        using (var peer = await Begin())
        {
            string id = await Enter(peer); _connection.Incoming.Enqueue(new(BusinessOp.State, WireJson.Encode(Actor(2)))); _Process(0); await Events(peer);
            Inject(Reply(id, WantedTurnInOp.StateRequest, State()));
            Check(!_inWantedTurnIn && _wantedTurnInReply is null && _pendingWantedTurnIn is null && _ui.Page == "business" && _cachedBusinessState?.Generation == 2,
                "new_actor_generation_retires_officer_and_late_reply"); ConnectionLost();
        }
        Check(_ui.GetChildCount() == 0 && Jianxia2.Client.UI.SourceFonts.CachedFontCount == 0 && _station.CreatedScenes == 0 && _training.CreatedScenes == 0, "no_ui_font_or_substitute_assets_loaded");
        string report = JsonSerializer.Serialize(new { success = true, assertions, mode = "engine-injected-turnin-envelope-tests", uiRendered = false, sourceAssetsTested = false,
            engine = Engine.GetVersionInfo()["string"].AsString(), transport = "production BusinessMain/GameConnection with scripted TCP loopback peer and deterministic negative receive-queue injection",
            limits = "No source execution, real BusinessServer, original UI, fonts, model, pixel, mouse, map NPC, combat, kill or drop acceptance." }, new JsonSerializerOptions { WriteIndented = true });
        string path = OS.GetEnvironment("WANTED_TURNIN_QA_REPORT"); if (path.Length > 0) File.WriteAllText(path, report + "\n"); GD.Print(report);
    }
}

using Godot;
using Jianxia2.Shared;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    internal async Task RunWantedLifecycleBoundaryAcceptance()
    {
        int assertions = 0;
        void Check(bool value, string name) { assertions++; if (!value) throw new InvalidOperationException(name); GD.Print("PASS WANTED_LIFECYCLE_BOUNDARY " + name); }
        async Task Until(Func<bool> condition)
        {
            var deadline = DateTime.UtcNow.AddSeconds(10);
            while (!condition()) { if (DateTime.UtcNow >= deadline) throw new TimeoutException("wanted_lifecycle_boundary_timeout"); await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); }
        }
        BusinessActorState Actor(int generation = 1) => new() { CharacterId = 1, Generation = generation, Name = "捕头任务测试角色", Level = 90,
            GsMap = 100, MapName = "泉州", X = 1607, Y = 2970, Cash = 40000, Saved = true, InitializationProvenance = "explicit-new-controller-fixture" };
        WantedLifecycleStateView State(long revision = 10, long profile = 7, bool active = false)
        {
            var tasks = Enumerable.Range(1100, 16).ToDictionary(task => task, _ => 0L); tasks[0] = 0; tasks[1100] = active ? 1 : 0;
            var started = new DateTimeOffset(2026, 10, 6, 4, 0, 0, TimeSpan.Zero);
            return new(profile, revision, "explicit-controller-fixture-not-source-execution", true, "", 40000, 20, tasks,
                active ? [new("held-1", 2, 0, 338, 1, 1, "显式测试通缉令", 1)] : [], 10, active ? 1 : 0, 1000, "", active ? "waiting-arrival" : "idle",
                active ? new(1, 2, 3, 4, "显式测试目标", "显式测试模板", 100, 5000, 6000) : null,
                active ? new(11, 500, 5, "running", started, started.AddSeconds(1800), "TimeOut") : null,
                active ? new(12, 600, 6, "registered", null, null, "CreateNpc") : null);
        }
        WantedLifecycleReply Reply(string id, ushort opcode, WantedLifecycleStateView? state) => new()
        { RequestId = id, RequestOpcode = opcode, CharacterId = 1, Generation = 1, ProfileGeneration = state?.ProfileGeneration ?? 0,
            Revision = state?.Revision ?? 0, ScriptSucceeded = true, Saved = true, State = state };
        void Inject(WantedLifecycleReply reply, bool push = false) { _connection.Incoming.Enqueue(new(push ? WantedLifecycleOp.Changed : WantedLifecycleOp.Reply, WireJson.Encode(reply))); _Process(0); }
        void Raw(JsonNode json, ushort opcode = WantedLifecycleOp.Reply) { _connection.Incoming.Enqueue(new(opcode, Encoding.UTF8.GetBytes(json.ToJsonString()))); _Process(0); }
        async Task Events(UiScriptedPeer peer)
        {
            var request = (await peer.Read(BusinessOp.EventsRequest)).Json<BusinessEventsRequest>();
            await peer.Send(BusinessOp.EventsPage, new BusinessEventsPage { RequestId = request.RequestId, CharacterId = 1 });
            await Until(() => _pendingEvents is null);
        }
        async Task<UiScriptedPeer> Begin()
        {
            var peer = new UiScriptedPeer(); _port = peer.Port;
            Authenticate("lifecyclecontrollerfixture", Convert.ToHexString(System.Security.Cryptography.RandomNumberGenerator.GetBytes(24)), false);
            await peer.Accept(); var auth = (await peer.Read(Op.AuthLogin)).Json<AuthRequest>();
            await peer.Send(Op.AuthResult, new AuthResult { RequestId = auth.RequestId, Success = true, RuntimeMode = "gs-business-lua55-online-v1",
                Characters = [new() { Id = 1, Name = "捕头任务测试角色", Level = 90, MapId = 100 }] });
            await Until(() => _authenticated && _ui.Page == "characters");
            EnterWantedLifecycle(); Check(!_inWantedLifecycle, "unselected_actor_cannot_enter_lifecycle");
            OnRequest(Op.CharacterSelect, new CharacterSelectRequest { CharacterId = 1 }); var selected = (await peer.Read(Op.CharacterSelect)).Json<CharacterSelectRequest>();
            await peer.Send(Op.Result, new ActionResult { RequestId = selected.RequestId, RequestOpcode = Op.CharacterSelect, Success = true });
            await peer.Send(BusinessOp.State, Actor()); await Until(() => _ui.Page == "business"); await Events(peer); return peer;
        }
        async Task<string> Enter(UiScriptedPeer peer)
        {
            EnterWantedLifecycle(); var close = (await peer.Read(BusinessOp.NpcClose)).Json<EmptyRequest>();
            await peer.Send(Op.Result, new ActionResult { RequestId = close.RequestId, RequestOpcode = BusinessOp.NpcClose, Success = true });
            return (await peer.Read(WantedLifecycleOp.StateRequest)).Json<WantedLifecycleStateRequest>().RequestId;
        }
        bool Busy(string id, WantedLifecycleReply? shown) => _pendingWantedLifecycle?.Id == id && _pending.ContainsKey(id) &&
            ReferenceEquals(shown, _wantedLifecycleReply) && _ui.WantedLifecycleBusy;
        Check(WantedEnvelopeProbeOnly && _ui.WantedEnvelopeProbeOnly, "qa_explicitly_suppresses_presentation");
        EnterWantedLifecycle(); Check(!_inWantedLifecycle, "authentication_gates_lifecycle");
        using (var peer = await Begin())
        {
            string id = await Enter(peer);
            Check(_inWanted && _inWantedLifecycle && _ui.Page == "wanted-lifecycle", "logical_officer_entry_owns_authenticated_actor");
            EnterWanted(); EnterWantedTurnIn(); EnterTraining(); RequestWanted(WantedOp.Open);
            Check(!_inWantedTurnIn && !_inTraining && _pendingWanted is null, "lifecycle_excludes_legacy_and_training_commands");
            var complete = Reply(id, WantedLifecycleOp.StateRequest, State(active: true)) with { Events = [new(1, "SetTask", "fixture", 1100, 1)] };
            foreach (var (group, fields) in new (string, string[])[]
            {
                ("root", ["version", "requestId", "characterId", "generation", "profileGeneration", "revision", "requestOpcode", "scriptSucceeded", "saved", "code", "notice", "state", "dialogue", "events"]),
                ("state", ["profileGeneration", "revision", "provenance", "canOpen", "availabilityCode", "cash", "reputation", "tasks", "inventoryItems", "freeCells", "currentWeight", "maxWeight", "pendingEntry", "stage", "selection", "timer500", "region600"]),
                ("selection", ["surnameId", "firstnameId", "killerId", "positionId", "targetName", "templateName", "map", "rawWorldX", "rawWorldY"]),
                ("timer500", ["handle", "customId", "triggerId", "state", "startedAtUtc", "deadlineUtc", "callback"]),
                ("region600", ["handle", "customId", "triggerId", "state", "startedAtUtc", "deadlineUtc", "callback"]),
                ("item", ["key", "genre", "detail", "particular", "quantity", "rawStatus", "name", "unitWeight"]),
                ("event", ["sequence", "kind", "text", "taskId", "value"])
            })
            foreach (string field in fields)
            {
                var json = JsonNode.Parse(WireJson.Encode(complete))!;
                JsonNode scope = group switch { "root" => json, "state" => json["state"]!, "item" => json["state"]!["inventoryItems"]![0]!,
                    "event" => json["events"]![0]!, _ => json["state"]![group]! };
                scope.AsObject().Remove(field); Raw(json);
                Check(Busy(id, null), "omitted_" + group + "_" + field + "_stays_pending_and_unknown");
            }
            foreach (var (group, fields) in new (string, string[])[]
            {
                ("root", ["version", "characterId", "generation", "profileGeneration", "revision", "requestOpcode"]),
                ("state", ["profileGeneration", "revision", "cash", "reputation", "freeCells", "currentWeight", "maxWeight"]),
                ("selection", ["surnameId", "firstnameId", "killerId", "positionId", "map", "rawWorldX", "rawWorldY"]),
                ("timer500", ["handle", "customId", "triggerId"]), ("region600", ["handle", "customId", "triggerId"]),
                ("item", ["genre", "detail", "particular", "quantity", "rawStatus", "unitWeight"]), ("event", ["sequence", "taskId", "value"])
            })
            foreach (string field in fields)
            {
                var json = JsonNode.Parse(WireJson.Encode(complete))!;
                JsonNode scope = group switch { "root" => json, "state" => json["state"]!, "item" => json["state"]!["inventoryItems"]![0]!,
                    "event" => json["events"]![0]!, _ => json["state"]![group]! };
                scope[field] = scope[field]!.ToJsonString(); Raw(json); Check(Busy(id, null), "quoted_" + group + "_" + field + "_rejected");
            }
            foreach (int task in new[] { 0 }.Concat(Enumerable.Range(1100, 16)))
            {
                var json = JsonNode.Parse(WireJson.Encode(complete))!; json["state"]!["tasks"]!.AsObject().Remove(task.ToString()); Raw(json);
                Check(Busy(id, null), "missing_task_" + task + "_not_fabricated_as_zero");
                json = JsonNode.Parse(WireJson.Encode(complete))!; json["state"]!["tasks"]![task.ToString()] = "0"; Raw(json);
                Check(Busy(id, null), "quoted_task_" + task + "_rejected");
            }
            var aliasedTask = JsonNode.Parse(WireJson.Encode(complete))!; aliasedTask["state"]!["tasks"]!["01100"] = 2; Raw(aliasedTask);
            Check(Busy(id, null), "noncanonical_task_key_cannot_alias_source_task");
            var caseAlias = JsonNode.Parse(WireJson.Encode(complete))!; caseAlias["state"]!["Cash"] = 999; Raw(caseAlias);
            Check(Busy(id, null), "case_aliased_field_cannot_override_required_value");
            foreach (string bad in new[] { "{", Encoding.UTF8.GetString(WireJson.Encode(complete)).Replace("\"version\":1", "\"version\":1,\"version\":1") })
            { _connection.Incoming.Enqueue(new(WantedLifecycleOp.Reply, Encoding.UTF8.GetBytes(bad))); _Process(0); Check(Busy(id, null), "malformed_or_duplicate_json_does_not_consume_pending"); }
            foreach (var invalid in new[] { complete with { RequestId = "other" }, complete with { RequestOpcode = WantedLifecycleOp.Open }, complete with { CharacterId = 2 },
                complete with { Generation = 2 }, complete with { ProfileGeneration = 8 }, complete with { Revision = 9 }, complete with { Version = 2 },
                complete with { Code = null! }, complete with { Notice = null! }, complete with { Events = null! }, complete with { Events = [new(0, "Say", "bad")] },
                complete with { Events = [new(1, "Say", "a"), new(1, "Say", "b")] }, complete with { State = State() with { Tasks = null! } },
                complete with { State = State() with { InventoryItems = null! } }, complete with { State = State() with { Stage = "fake-target-created" } },
                complete with { State = State() with { FreeCells = -1 } }, complete with { State = State() with { Provenance = "" } },
                complete with { State = State(active: true) with { Timer500 = State(active: true).Timer500! with { DeadlineUtc = null } } },
                complete with { State = State(active: true) with { Region600 = State(active: true).Region600! with { State = "running" } } } })
            { Inject(invalid); Check(Busy(id, null), "invalid_envelope_or_profile_structure_rejected"); }
            Inject(Reply("", WantedLifecycleOp.Changed, State(11)), true); Check(Busy(id, null), "push_cannot_bootstrap_unknown_profile_or_steal_state_request");
            await peer.Send(WantedLifecycleOp.Reply, Reply(id, WantedLifecycleOp.StateRequest, null) with { Code = "wanted_lifecycle_profile_unknown" });
            await Until(() => _pendingWantedLifecycle is null);
            Check(_ui.WantedLifecycleStateText.Contains("未知") && _ui.WantedLifecycleInventoryText.Contains("未知") &&
                !_ui.WantedLifecycleResultText.Contains("已确认"), "unknown_profile_never_claims_zero_inventory_or_execution");
            RequestWantedLifecycle(WantedLifecycleOp.Open); Check(_pendingWantedLifecycle is null, "unknown_profile_cannot_open");
            RequestWantedLifecycle(WantedLifecycleOp.StateRequest); id = (await peer.Read(WantedLifecycleOp.StateRequest)).Json<WantedLifecycleStateRequest>().RequestId;
            await peer.Send(WantedLifecycleOp.Reply, Reply(id, WantedLifecycleOp.StateRequest, State())); await Until(() => _pendingWantedLifecycle is null);
            var shown = _wantedLifecycleReply;
            Check(_ui.WantedLifecycleSpeaker == "捕头" && _ui.WantedLifecycleStateText.Contains("现金 40000"), "speaker_and_wallet_are_explicit_authoritative_values");
            RequestWantedLifecycle(WantedLifecycleOp.Open); var open = (await peer.Read(WantedLifecycleOp.Open)).Json<WantedLifecycleOpenRequest>();
            Check(open.ProfileGeneration == 7 && open.Revision == 10 && JsonNode.Parse(WireJson.Encode(open))!.AsObject().Count == 4, "open_only_relays_server_profile_and_revision");
            RequestWantedLifecycle(WantedLifecycleOp.Open); Check(_pendingWantedLifecycle?.Id == open.RequestId, "repeat_open_click_sends_one_request");
            var menu = new BusinessDialogue("opaque-server-session", 2, "源脚本文字保持原样", [new("opaque-server-option", "源脚本接受选项", true, null)]);
            var opened = Reply(open.RequestId, WantedLifecycleOp.Open, State(11)) with { Dialogue = menu };
            foreach (var (scopeName, fields) in new (string, string[])[] { ("dialogue", ["session", "revision", "title", "options"]), ("option", ["token", "text", "available", "unavailableReason"]) })
            foreach (string field in fields)
            {
                var json = JsonNode.Parse(WireJson.Encode(opened))!; var scope = scopeName == "dialogue" ? json["dialogue"]! : json["dialogue"]!["options"]![0]!;
                scope.AsObject().Remove(field); Raw(json); Check(Busy(open.RequestId, shown), "missing_" + scopeName + "_" + field + "_cannot_open_menu");
            }
            await peer.Send(WantedLifecycleOp.Reply, opened); await Until(() => _pendingWantedLifecycle is null);
            menu = _wantedLifecycleReply!.Dialogue!; shown = _wantedLifecycleReply;
            ChooseWantedLifecycle(menu with { Session = "foreign" }, menu.Options[0]); Check(_pendingWantedLifecycle is null, "detached_menu_cannot_send_choice");
            ChooseWantedLifecycle(menu, menu.Options[0] with { Token = "foreign" }); Check(_pendingWantedLifecycle is null, "detached_option_cannot_send_choice");
            ChooseWantedLifecycle(menu, menu.Options[0]); var choice = (await peer.Read(WantedLifecycleOp.Choose)).Json<WantedLifecycleChooseRequest>();
            Check(choice.ProfileGeneration == 7 && choice.Revision == 11 && choice.Session == menu.Session && choice.DialogueRevision == menu.Revision && choice.Option == menu.Options[0].Token &&
                JsonNode.Parse(WireJson.Encode(choice))!.AsObject().Count == 7, "choice_only_echoes_owned_opaque_menu_and_server_fences");
            ChooseWantedLifecycle(menu, menu.Options[0]); Check(Busy(choice.RequestId, shown), "double_accept_preserves_single_owned_request");
            var changed = Reply("", WantedLifecycleOp.Changed, State(12)) with { Code = "timer_expired" };
            foreach (var invalid in new[] { changed with { RequestId = choice.RequestId }, changed with { RequestOpcode = WantedLifecycleOp.Choose },
                changed with { CharacterId = 2 }, changed with { Generation = 2 }, Reply("", WantedLifecycleOp.Changed, State(12, 8)),
                Reply("", WantedLifecycleOp.Changed, State(11)), changed with { Dialogue = menu }, changed with { State = null }, changed with { Revision = 99 } })
            { Inject(invalid, true); Check(Busy(choice.RequestId, shown), "foreign_or_nonnewer_push_cannot_retire_owned_request"); }
            _pending.Add("unrelated-fixture", new(BusinessOp.EventsRequest, _connectionGeneration, _authenticationGeneration, _selected));
            Inject(changed, true);
            Check(_pendingWantedLifecycle is null && !_pending.ContainsKey(choice.RequestId) && _pending.ContainsKey("unrelated-fixture") &&
                _wantedLifecycleReply?.Revision == 12 && _wantedLifecycleReply.Dialogue is null && !_ui.WantedLifecycleBusy,
                "newer_owned_push_retires_only_owned_request_and_menu");
            _pending.Remove("unrelated-fixture"); shown = _wantedLifecycleReply;
            Inject(Reply(choice.RequestId, WantedLifecycleOp.Choose, State(13, active: true)));
            Check(ReferenceEquals(shown, _wantedLifecycleReply), "late_choice_after_timer_push_cannot_reopen_or_overwrite");
            Inject(changed, true); Check(ReferenceEquals(shown, _wantedLifecycleReply), "duplicate_push_has_no_effect");
            RequestWantedLifecycle(WantedLifecycleOp.Open); open = (await peer.Read(WantedLifecycleOp.Open)).Json<WantedLifecycleOpenRequest>();
            CloseWantedLifecycleDialogue(); var close = (await peer.Read(WantedLifecycleOp.Close)).Json<WantedLifecycleCloseRequest>();
            shown = _wantedLifecycleReply; Inject(Reply(open.RequestId, WantedLifecycleOp.Open, State(13)) with { Dialogue = menu });
            Check(Busy(close.RequestId, shown) && _wantedLifecycleReply!.Dialogue is null, "close_retires_inflight_open_before_late_reply");
            Inject(Reply(close.RequestId, WantedLifecycleOp.Close, State(13)) with { Dialogue = menu });
            Check(Busy(close.RequestId, shown), "close_reply_cannot_introduce_dialogue");
            await peer.Send(WantedLifecycleOp.Reply, Reply(close.RequestId, WantedLifecycleOp.Close, State(13))); await Until(() => _pendingWantedLifecycle is null);
            RequestWantedLifecycle(WantedLifecycleOp.StateRequest); id = (await peer.Read(WantedLifecycleOp.StateRequest)).Json<WantedLifecycleStateRequest>().RequestId;
            shown = _wantedLifecycleReply;
            _connectionGeneration++; Inject(Reply(id, WantedLifecycleOp.StateRequest, State(14))); Check(Busy(id, shown), "connection_generation_fence"); _connectionGeneration--;
            _authenticationGeneration++; Inject(Reply(id, WantedLifecycleOp.StateRequest, State(14))); Check(Busy(id, shown), "authentication_generation_fence"); _authenticationGeneration--;
            Inject(Reply(id, WantedLifecycleOp.StateRequest, State(12))); Check(Busy(id, shown), "older_revision_cannot_replace_snapshot");
            Inject(Reply(id, WantedLifecycleOp.StateRequest, State(14, 6))); Check(Busy(id, shown), "older_profile_generation_cannot_replace_snapshot");
            foreach (string field in new[] { "version", "requestId", "requestOpcode", "success", "error" })
            {
                var json = JsonNode.Parse(WireJson.Encode(new ActionResult { RequestId = id, RequestOpcode = WantedLifecycleOp.StateRequest, Error = "fixture-failure" }))!;
                json.AsObject().Remove(field); Raw(json, Op.Result); Check(Busy(id, shown), "omitted_action_" + field + "_cannot_unlock");
            }
            _connection.Incoming.Enqueue(new(Op.Result, WireJson.Encode(new ActionResult { RequestId = id, RequestOpcode = WantedLifecycleOp.StateRequest, Error = "fixture-failure" }))); _Process(0);
            Check(_pendingWantedLifecycle is null && !_ui.WantedLifecycleBusy && _wantedLifecycleReply?.Revision == 13, "matched_failure_unlocks_without_fabricated_state");
            RequestWantedLifecycle(WantedLifecycleOp.StateRequest); id = (await peer.Read(WantedLifecycleOp.StateRequest)).Json<WantedLifecycleStateRequest>().RequestId;
            Logout(); var logout = (await peer.Read(Op.Logout)).Json<EmptyRequest>(); Inject(Reply(id, WantedLifecycleOp.StateRequest, State(14))); Inject(changed, true);
            Check(!_inWantedLifecycle && !_inWanted && _wantedLifecycleReply is null && _pendingWantedLifecycle is null && _selected == 0 && _ui.Page == "login", "logout_retires_all_lifecycle_state_before_ack");
            await peer.Send(Op.Result, new ActionResult { RequestId = logout.RequestId, RequestOpcode = Op.Logout, Success = true }); await Until(() => !_logoutPending);
        }
        using (var peer = await Begin())
        {
            string id = await Enter(peer); var retired = _connection;
            retired.Notices.Enqueue("fixture-disconnect"); retired.Incoming.Enqueue(new(WantedLifecycleOp.Reply, WireJson.Encode(Reply(id, WantedLifecycleOp.StateRequest, State())))); _Process(0);
            Check(!_inWantedLifecycle && _wantedLifecycleReply is null && _pendingWantedLifecycle is null && _ui.Page == "login" && !ReferenceEquals(retired, _connection), "disconnect_precedes_queued_reply");
        }
        using (var peer = await Begin())
        {
            string id = await Enter(peer); _connection.Incoming.Enqueue(new(BusinessOp.State, WireJson.Encode(Actor(2)))); _Process(0); await Events(peer);
            Inject(Reply(id, WantedLifecycleOp.StateRequest, State()));
            Check(!_inWantedLifecycle && _wantedLifecycleReply is null && _pendingWantedLifecycle is null && _cachedBusinessState?.Generation == 2 && _ui.Page == "business", "new_actor_generation_retires_lifecycle"); ConnectionLost();
        }
        Check(_ui.GetChildCount() == 0 && Jianxia2.Client.UI.SourceFonts.CachedFontCount == 0 && _station.CreatedScenes == 0 && _training.CreatedScenes == 0, "no_ui_font_or_substitute_assets_loaded");
        var report = JsonSerializer.Serialize(new { success = true, assertions, mode = "engine-injected-lifecycle-envelope-tests", uiRendered = false, sourceAssetsTested = false,
            engine = Engine.GetVersionInfo()["string"].AsString(), transport = "production BusinessMain/GameConnection with scripted TCP loopback peer and deterministic negative receive-queue injection",
            limits = "No source execution, real BusinessServer, original UI/art/fonts/model, screenshots, mouse, map NPC creation or combat acceptance." }, new JsonSerializerOptions { WriteIndented = true });
        string path = OS.GetEnvironment("WANTED_LIFECYCLE_QA_REPORT"); if (path.Length > 0) File.WriteAllText(path, report + "\n"); GD.Print(report);
    }
}

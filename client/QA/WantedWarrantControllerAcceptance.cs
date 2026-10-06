using Godot;
using Jianxia2.Shared;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    // Synthetic controller/transport coverage only. These fixtures do not prove
    // source execution, original UI availability or a real committed travel.
    internal async Task RunWantedWarrantBoundaryAcceptance()
    {
        int assertions = 0; var cases = new List<string>();
        void Check(bool ok, string name)
        { assertions++; if (!ok) throw new InvalidOperationException(name); cases.Add(name); GD.Print("PASS WANTED_WARRANT_BOUNDARY " + name); }
        async Task Until(Func<bool> condition)
        {
            var deadline = DateTime.UtcNow.AddSeconds(10);
            while (!condition()) { if (DateTime.UtcNow >= deadline) throw new TimeoutException("wanted_warrant_boundary_timeout"); await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); }
        }
        BusinessActorState Actor(long revision = 10, int map = 100, int fight = 0, bool saved = true, int generation = 1) => new()
        { CharacterId = 1, Generation = generation, Name = "明确通缉令测试角色", Level = 86, Revision = revision,
            GsMap = map, MapName = "明确测试地图", X = map == 100 ? 1607 : 403, Y = map == 100 ? 2970 : 503,
            Cash = 40000, FightState = fight, PartyId = 0, TravelKnown = true, Saved = saved,
            Skills = [new(3, 1, 2)], InitializationProvenance = "explicit-synthetic-warrant-controller-fixture" };
        WantedLifecycleStateView Lifecycle(long revision = 10, long profile = 7, bool held = true)
        {
            var tasks = Enumerable.Range(1100, 16).ToDictionary(task => task, _ => 0L); tasks[0] = 0; tasks[1100] = 1;
            return new(profile, revision, "explicit-synthetic-controller-not-source-execution", true, "", 40000, 20, tasks,
                held ? [new("41", 2, 0, 338, 1, 1, "通缉令", 1)] : [], 10, held ? 1 : 0, 1000, "", "waiting-arrival",
                new(1, 2, 3, 4, "明确测试目标", "明确测试模板", 200, 400, 500), null, new(12, 600, 6, "registered", null, null, "CreateNpc"));
        }
        WantedWarrantReply Reply(string id, ushort opcode, long revision = 10, long actorRevision = 10,
            long lifecycleRevision = 10, long profile = 7, bool held = true, int map = 100, int fight = 0) => new()
        { RequestId = id, RequestOpcode = opcode, CharacterId = 1, Generation = 1, ProfileGeneration = profile, Revision = revision,
            Accepted = true, ScriptSucceeded = true, Saved = true, Code = "synthetic", Actor = Actor(actorRevision, map, fight),
            State = new(profile, revision, lifecycleRevision, actorRevision, held, held ? "" : "item_missing", "active", false,
                held ? [41] : [], "Idle", false), Lifecycle = Lifecycle(lifecycleRevision, profile, held), Events = [new(1, "fixture", "synthetic only", 1100, 1)] };
        BusinessDialogue Menu(int revision = 1) => new("synthetic-opaque-menu-" + revision, revision, "明确测试源菜单，不证明源脚本执行",
            [new("synthetic-opaque-option-" + revision, "明确测试选项", true, null)]);
        void Inject(WantedWarrantReply reply, bool push = false)
        { _connection.Incoming.Enqueue(new(push ? WantedWarrantOp.Changed : WantedWarrantOp.Reply, WireJson.Encode(reply))); _Process(0); }
        void Raw(string json, ushort opcode = WantedWarrantOp.Reply)
        { _connection.Incoming.Enqueue(new(opcode, Encoding.UTF8.GetBytes(json))); _Process(0); }
        bool Busy(string id, WantedWarrantReply? shown) => _pendingWantedWarrant?.Id == id && _pending.ContainsKey(id) &&
            ReferenceEquals(shown, _wantedWarrantReply) && _ui.WantedWarrantBusy;
        async Task Events(UiScriptedPeer peer)
        {
            if (_pendingEvents is null) return;
            var request = (await peer.Read(BusinessOp.EventsRequest)).Json<BusinessEventsRequest>();
            await peer.Send(BusinessOp.EventsPage, new BusinessEventsPage { RequestId = request.RequestId, CharacterId = 1 });
            await Until(() => _pendingEvents is null);
        }
        async Task Apply(UiScriptedPeer peer, WantedWarrantReply reply, bool push = false)
        { Inject(reply, push); await Events(peer); }
        async Task<UiScriptedPeer> Begin()
        {
            var peer = new UiScriptedPeer(); _port = peer.Port;
            Authenticate("warrantcontrollerfixture", Convert.ToHexString(System.Security.Cryptography.RandomNumberGenerator.GetBytes(24)), false);
            await peer.Accept(); var auth = (await peer.Read(Op.AuthLogin)).Json<AuthRequest>();
            await peer.Send(Op.AuthResult, new AuthResult { RequestId = auth.RequestId, Success = true, RuntimeMode = "gs-business-lua55-online-v1",
                Characters = [new() { Id = 1, Name = "明确通缉令测试角色", Level = 86, MapId = 100 }] });
            await Until(() => _authenticated && _ui.Page == "characters");
            EnterWantedWarrant(); Check(!_inWantedWarrant, "selection_required_before_item_page");
            OnRequest(Op.CharacterSelect, new CharacterSelectRequest { CharacterId = 1 }); var selected = (await peer.Read(Op.CharacterSelect)).Json<CharacterSelectRequest>();
            await peer.Send(Op.Result, new ActionResult { RequestId = selected.RequestId, RequestOpcode = Op.CharacterSelect, Success = true });
            await peer.Send(BusinessOp.State, Actor()); await Until(() => _ui.Page == "business"); await Events(peer); return peer;
        }
        async Task<string> Enter(UiScriptedPeer peer)
        {
            EnterWantedWarrant(); var close = (await peer.Read(BusinessOp.NpcClose)).Json<EmptyRequest>();
            await peer.Send(Op.Result, new ActionResult { RequestId = close.RequestId, RequestOpcode = BusinessOp.NpcClose, Success = true });
            return (await peer.Read(WantedWarrantOp.StateRequest)).Json<WantedWarrantStateRequest>().RequestId;
        }
        async Task<string> Refresh(UiScriptedPeer peer)
        { RefreshWantedWarrant(); return (await peer.Read(WantedWarrantOp.StateRequest)).Json<WantedWarrantStateRequest>().RequestId; }
        static IEnumerable<(string Group, string Field)> Fields(JsonObject value, string group = "")
        {
            foreach (var pair in value)
            {
                yield return (group, pair.Key);
                if (pair.Value is JsonObject child) foreach (var nested in Fields(child, group + "/" + pair.Key)) yield return nested;
                if (pair.Value is JsonArray array) for (int i = 0; i < array.Count; i++)
                    if (array[i] is JsonObject item) foreach (var nested in Fields(item, group + "/" + pair.Key + "/" + i)) yield return nested;
            }
        }
        static JsonObject Scope(JsonNode root, string path)
        {
            JsonNode node = root;
            foreach (string step in path.Split('/', StringSplitOptions.RemoveEmptyEntries)) node = node is JsonArray array ? array[int.Parse(step)]! : node[step]!;
            return node.AsObject();
        }
        Check(WantedEnvelopeProbeOnly && !WantedCombatRenderProbe, "synthetic_scene_suppresses_original_ui_and_models");
        EnterWantedWarrant(); Check(!_inWantedWarrant, "authentication_required_before_item_page");
        using (var peer = await Begin())
        {
            string id = await Enter(peer);
            EnterWanted(); EnterWantedLifecycle(); EnterWantedTurnIn(); EnterWantedCombat(); EnterTraining(); RequestWanted(WantedOp.Open);
            Check(_inWantedWarrant && !_inTraining && !_inWantedLifecycle && !_inWantedCombat && !_inWantedTurnIn && _pendingWanted is null,
                "warrant_page_excludes_other_controller_mutations");
            var complete = Reply(id, WantedWarrantOp.StateRequest);
            var tree = JsonNode.Parse(WireJson.Encode(complete))!.AsObject();
            foreach (var (group, field) in Fields(tree))
            {
                var json = tree.DeepClone(); Scope(json, group).Remove(field); Raw(json.ToJsonString());
                Check(Busy(id, null), "missing_required_" + group + "/" + field);
            }
            foreach (var (group, field) in Fields(tree))
            {
                if (Scope(tree, group)[field] is not JsonValue scalar || !scalar.TryGetValue<JsonElement>(out var element) || element.ValueKind != JsonValueKind.Number) continue;
                var json = tree.DeepClone(); Scope(json, group)[field] = element.GetRawText(); Raw(json.ToJsonString());
                Check(Busy(id, null), "quoted_numeric_" + group + "/" + field);
            }
            foreach (string malformed in new[] { "{", "null", "[]", tree.ToJsonString().Replace("\"version\":1", "\"version\":1,\"Version\":1"),
                tree.ToJsonString().Replace("\"41\"", "\"041\""), tree.ToJsonString().Replace("\"1100\":1", "\"01100\":1"),
                tree.ToJsonString().Replace("\"actorRevision\":10", "\"actorRevision\":10.5") })
            { Raw(malformed); Check(Busy(id, null), "malformed_duplicate_noncanonical_or_fractional_" + assertions); }
            foreach (var invalid in new[] { complete with { RequestId = "foreign" }, complete with { RequestOpcode = WantedWarrantOp.Use },
                complete with { CharacterId = 2 }, complete with { Generation = 2 }, complete with { Actor = complete.Actor! with { CharacterId = 2 } },
                complete with { State = complete.State! with { ActorRevision = 9 } }, complete with { State = complete.State! with { HeldItemIndexes = [0] } },
                complete with { State = complete.State! with { HeldItemIndexes = [41, 41] } }, complete with { State = complete.State! with { HeldItemIndexes = [42] } },
                complete with { State = complete.State! with { Phase = "invented" } }, complete with { State = complete.State! with { VipStatus = "VIP" } },
                complete with { Lifecycle = complete.Lifecycle! with { InventoryItems = [new("41", 2, 0, 338, 2, 1, "通缉令", 1)] } },
                complete with { State = complete.State! with { RecoveryBlocked = true } }, complete with { FightApplied = true } })
            { Inject(invalid); Check(Busy(id, null), "invalid_owned_state_preserves_pending_" + assertions); }
            Inject(Reply("", WantedWarrantOp.Changed, 11), true); Check(Busy(id, null), "push_cannot_bootstrap_unknown_profile");
            _connectionGeneration++; Inject(complete); Check(Busy(id, null), "connection_fence"); _connectionGeneration--;
            _authenticationGeneration++; Inject(complete); Check(Busy(id, null), "authentication_fence"); _authenticationGeneration--;
            _wantedWarrantEpoch++; Inject(complete); Check(Busy(id, null), "local_epoch_fence"); _wantedWarrantEpoch--;
            await Apply(peer, complete);
            Check(_pendingWantedWarrant is null && _ui.WantedWarrantInventoryText.Contains("物品标识 41") && _ui.WantedWarrantActorText.Contains("1607,2970"),
                "actual_item_and_actor_displayed_without_destination_inference");
            var item = _wantedWarrantReply!.Lifecycle!.InventoryItems.Single();
            UseWantedWarrant(item with { Key = "42" }); UseWantedWarrant(item with { });
            Check(_pendingWantedWarrant is null, "detached_or_stale_inventory_objects_cannot_select_item");
            UseWantedWarrant(item); var use = (await peer.Read(WantedWarrantOp.Use)).Json<WantedWarrantUseRequest>();
            var shown = _wantedWarrantReply; UseWantedWarrant(item);
            Check(Busy(use.RequestId, shown) && use.ItemIndex == 41 && use.ProfileGeneration == 7 && use.Revision == 10 && use.LifecycleRevision == 10 && use.ActorRevision == 10,
                "use_echoes_exact_item_key_and_all_server_fences_once");
            var action = new ActionResult { RequestId = use.RequestId, RequestOpcode = WantedWarrantOp.Use, Error = "synthetic" };
            foreach (string field in new[] { "version", "requestId", "requestOpcode", "success", "error" })
            {
                var json = JsonNode.Parse(WireJson.Encode(action))!.AsObject(); json.Remove(field); Raw(json.ToJsonString(), Op.Result);
                Check(Busy(use.RequestId, shown), "malformed_action_preserves_busy_" + field);
            }
            var open = Reply(use.RequestId, WantedWarrantOp.Use, 11) with { Dialogue = Menu(), Events = [new(1, "Say", "synthetic item menu")] };
            var menuTree = JsonNode.Parse(WireJson.Encode(open))!;
            foreach (var (group, field) in Fields(menuTree["dialogue"]!.AsObject(), "/dialogue"))
            { var json = menuTree.DeepClone(); Scope(json, group).Remove(field); Raw(json.ToJsonString()); Check(Busy(use.RequestId, shown), "missing_menu_field_" + group + "/" + field); }
            await Apply(peer, open);
            Check(_ui.WantedWarrantEventsText.Contains("版本11 #1 Say"), "new_receipt_sequence_one_is_not_hidden_by_previous_state");
            var menu = _wantedWarrantReply!.Dialogue!;
            ChooseWantedWarrant(menu with { }, menu.Options[0]); ChooseWantedWarrant(menu, menu.Options[0] with { });
            Check(_pendingWantedWarrant is null, "detached_menu_and_option_cannot_choose");
            ChooseWantedWarrant(menu, menu.Options[0]); var choice = (await peer.Read(WantedWarrantOp.Choose)).Json<WantedWarrantChooseRequest>();
            shown = _wantedWarrantReply; ChooseWantedWarrant(menu, menu.Options[0]);
            Check(Busy(choice.RequestId, shown) && choice.Session == menu.Session && choice.Option == menu.Options[0].Token && choice.DialogueRevision == menu.Revision,
                "opaque_choice_is_sent_once_without_client_destination_or_vip_fields");
            foreach (var stale in new[] { Reply(choice.RequestId, WantedWarrantOp.Choose, 10), Reply(choice.RequestId, WantedWarrantOp.Choose, 12, profile: 6),
                Reply(choice.RequestId, WantedWarrantOp.Choose, 12, actorRevision: 9), Reply(choice.RequestId, WantedWarrantOp.Choose, 12, lifecycleRevision: 9) })
            { Inject(stale); Check(Busy(choice.RequestId, shown), "stale_revision_keeps_owned_pending_" + assertions); }
            CloseWantedWarrantDialogue(); var close = (await peer.Read(WantedWarrantOp.Close)).Json<WantedWarrantCloseRequest>();
            Inject(Reply(choice.RequestId, WantedWarrantOp.Choose, 12) with { Dialogue = Menu(2) });
            Check(_pendingWantedWarrant?.Id == close.RequestId && _wantedWarrantReply!.Dialogue is null, "close_retires_sent_choice_and_late_menu");
            var partial = Reply(close.RequestId, WantedWarrantOp.Close, 13, 11, 11, map: 200) with
            { Accepted = false, ScriptSucceeded = false, NewWorldApplied = true, Saved = false, Code = "synthetic_fight_interrupted",
                Actor = Actor(11, 200, saved: false), Events = [new(1, "NewWorld", "synthetic partial movement")] };
            partial = partial with { State = partial.State! with { CanUse = false, RecoveryBlocked = true, Phase = "Interrupted", ArrivalPending = true } };
            await Apply(peer, partial);
            Check(_ui.WantedWarrantEventsText.Contains("版本11 #1 Say") && _ui.WantedWarrantEventsText.Contains("版本13 #1 NewWorld"),
                "travel_receipt_sequence_one_preserves_prior_menu_and_newworld_events");
            Check(_cachedBusinessState is { GsMap: 200, X: 403, Y: 503, FightState: 0, Saved: false } &&
                _ui.WantedWarrantResultText.Contains("后续步骤未完成") && _ui.WantedWarrantResultText.Contains("尚未确认") &&
                _ui.WantedWarrantStateText.Contains("操作已禁用") && _ui.WantedWarrantStateText.Contains("仍待服务器处理"),
                "partial_newworld_keeps_actual_location_fight0_unsaved_and_pending_arrival");
            UseWantedWarrant(_wantedWarrantReply!.Lifecycle!.InventoryItems.Single()); Check(_pendingWantedWarrant is null, "recovery_blocked_disables_mutation");
            id = await Refresh(peer);
            var completed = Reply(id, WantedWarrantOp.StateRequest, 14, 12, 12, map: 200, fight: 1) with { NewWorldApplied = true, FightApplied = true };
            completed = completed with { State = completed.State! with { Phase = "Finished" },
                Events = [new(1, "NewWorld", "synthetic complete movement"), new(2, "SetFightState", "synthetic fight1", Value: 1)] };
            await Apply(peer, completed);
            string eventHistory = _ui.WantedWarrantEventsText;
            id = await Refresh(peer); await Apply(peer, completed with { RequestId = id });
            Check(_ui.WantedWarrantEventsText == eventHistory && eventHistory.Contains("版本14 #1 NewWorld") && eventHistory.Contains("版本14 #2 SetFightState"),
                "same_receipt_refresh_deduplicates_without_losing_newworld_or_fight");
            Check(_cachedBusinessState!.FightState == 1 && _ui.WantedWarrantActorText.Contains("战斗1") && _wantedCombatReply is null && _wantedCombat.CreatedScenes == 0,
                "completed_travel_does_not_fabricate_encounter_or_attack");
            _connection.Incoming.Enqueue(new(BusinessOp.State, WireJson.Encode(Actor(10)))); _Process(0);
            Check(_cachedBusinessState is { Revision: 12, GsMap: 200, FightState: 1 }, "old_business_snapshot_cannot_undo_committed_travel");
            item = _wantedWarrantReply!.Lifecycle!.InventoryItems.Single(); UseWantedWarrant(item);
            use = (await peer.Read(WantedWarrantOp.Use)).Json<WantedWarrantUseRequest>();
            _connection.Incoming.Enqueue(new(BusinessOp.State, WireJson.Encode(Actor(14, 200, 1)))); _Process(0); await Events(peer);
            Inject(Reply(use.RequestId, WantedWarrantOp.Use, 15, 13, 12, map: 200, fight: 1) with { Dialogue = Menu(3) });
            id = (await peer.Read(WantedWarrantOp.StateRequest)).Json<WantedWarrantStateRequest>().RequestId;
            Check(_cachedBusinessState!.Revision == 14 && _wantedWarrantReply!.Dialogue is null && _pendingWantedWarrant?.Id == id,
                "older_owned_actor_response_consumes_pending_and_reconciles_without_stale_menu");
            await Apply(peer, Reply(id, WantedWarrantOp.StateRequest, 16, 14, 12, map: 200, fight: 1));
            UseWantedWarrant(item); Check(_pendingWantedWarrant is null, "inventory_refresh_retires_old_item_reference");
            item = _wantedWarrantReply!.Lifecycle!.InventoryItems.Single(); UseWantedWarrant(item);
            use = (await peer.Read(WantedWarrantOp.Use)).Json<WantedWarrantUseRequest>();
            await Apply(peer, Reply(use.RequestId, WantedWarrantOp.Use, 17, 14, 12, map: 200, fight: 1) with { Dialogue = Menu(4) });
            menu = _wantedWarrantReply!.Dialogue!; ChooseWantedWarrant(menu, menu.Options[0]);
            choice = (await peer.Read(WantedWarrantOp.Choose)).Json<WantedWarrantChooseRequest>();
            var expired = Reply("", WantedWarrantOp.Changed, 17, 14, 13, held: false, map: 200, fight: 1);
            expired = expired with { Lifecycle = expired.Lifecycle! with { Stage = "expired" }, Code = "expired" };
            await Apply(peer, expired, true);
            Check(_pendingWantedWarrant is null && !_pending.ContainsKey(choice.RequestId) && _wantedWarrantReply!.Dialogue is null &&
                _ui.WantedWarrantInventoryText.Contains("未持有"), "same_warrant_revision_new_lifecycle_expiry_retires_choice_and_inventory");
            shown = _wantedWarrantReply; Inject(Reply(choice.RequestId, WantedWarrantOp.Choose, 17, 14, 12) with { Dialogue = Menu(4) });
            Check(ReferenceEquals(shown, _wantedWarrantReply), "late_consumed_choice_cannot_reopen_after_expiry");
            id = await Refresh(peer); string retiredRefresh = id;
            id = await Refresh(peer); Inject(Reply(retiredRefresh, WantedWarrantOp.StateRequest, 19, 14, 13));
            Check(_pendingWantedWarrant?.Id == id, "newer_refresh_retires_older_pending_epoch");
            var unknownVip = Reply(id, WantedWarrantOp.StateRequest, 19, 14, 13, map: 200, fight: 1);
            await Apply(peer, unknownVip with { State = unknownVip.State! with { VipStatus = "unknown" } });
            Check(_ui.WantedWarrantStateText.Contains("VIP记录：未知") && CanSendWantedWarrant(WantedWarrantOp.Use), "unknown_vip_is_unknown_and_does_not_override_source_informational_admission");
            item = _wantedWarrantReply!.Lifecycle!.InventoryItems.Single(); UseWantedWarrant(item);
            use = (await peer.Read(WantedWarrantOp.Use)).Json<WantedWarrantUseRequest>();
            var nonVip = Reply(use.RequestId, WantedWarrantOp.Use, 20, 14, 13, map: 200, fight: 1);
            await Apply(peer, nonVip with { State = nonVip.State! with { VipStatus = "expired" }, Dialogue = new("synthetic-information", 5, "只有服务器提供的信息", []) });
            Check(_wantedWarrantReply!.Dialogue!.Options.Count == 0 && _ui.WantedWarrantStateText.Contains("已过期"), "known_non_vip_has_no_fabricated_travel_option");
            await Apply(peer, nonVip with { RequestId = "", RequestOpcode = WantedWarrantOp.Changed,
                State = nonVip.State! with { VipStatus = "expired" }, Code = "synthetic_menu_expired" }, true);
            Check(_wantedWarrantReply!.Dialogue is null && _pendingWantedWarrant is null,
                "same_all_revisions_menu_expiry_push_closes_ephemeral_session");
            id = await Refresh(peer); _connection.Incoming.Enqueue(new(BusinessOp.State, WireJson.Encode(Actor(15, 200, 1, generation: 2)))); _Process(0); await Events(peer);
            Inject(Reply(id, WantedWarrantOp.StateRequest, 21, 15, 13));
            Check(!_inWantedWarrant && _wantedWarrantReply is null && _ui.Page == "business", "character_generation_replacement_retires_item_context");
            id = await Enter(peer); var replacement = Reply(id, WantedWarrantOp.StateRequest, 22, 15, 13) with { Generation = 2, Actor = Actor(15, generation: 2) };
            await Apply(peer, replacement);
            id = await Refresh(peer); ReturnFromWantedWarrant();
            var returnClose = (await peer.Read(WantedWarrantOp.Close)).Json<WantedWarrantCloseRequest>();
            var actorRequest = (await peer.Read(BusinessOp.StateRequest)).Json<EmptyRequest>();
            Inject(replacement with { RequestId = id, Revision = 23, State = replacement.State! with { Revision = 23 } });
            Check(!_inWantedWarrant && _ui.Page == "business" && _wantedWarrantReply is null, "return_retires_late_state_and_menu");
            await peer.Send(BusinessOp.State, Actor(15, generation: 2) with { RequestId = actorRequest.RequestId }); await Until(() => !_pending.ContainsKey(actorRequest.RequestId)); await Events(peer);
            id = await Enter(peer); await Apply(peer, replacement with { RequestId = id });
            id = await Refresh(peer); var oldConnection = _connection; Logout();
            var logout = (await peer.Read(Op.Logout)).Json<EmptyRequest>();
            Inject(replacement with { RequestId = id });
            Check(!_inWantedWarrant && _wantedWarrantReply is null && _pendingWantedWarrant is null && _ui.Page == "login", "logout_retires_warrant_context");
            await peer.Send(Op.Result, new ActionResult { RequestId = logout.RequestId, RequestOpcode = Op.Logout, Success = true }); await Until(() => !_logoutPending);
            Check(!ReferenceEquals(oldConnection, _connection), "logout_retires_receive_queue");
        }
        using (var peer = await Begin())
        {
            string id = await Enter(peer); await Apply(peer, Reply(id, WantedWarrantOp.StateRequest));
            id = await Refresh(peer); ConnectionLost("synthetic disconnect"); Inject(Reply(id, WantedWarrantOp.StateRequest));
            Check(!_inWantedWarrant && _pendingWantedWarrant is null && _wantedWarrantReply is null && _ui.Page == "login", "disconnect_retires_all_late_warrant_frames");
        }
        using (var peer = await Begin())
        {
            string id = await Enter(peer); await Apply(peer, Reply(id, WantedWarrantOp.StateRequest));
            Raw(JsonSerializer.Serialize(new ActionResult { RequestId = "", Error = "session_replaced" }, WireJson.Options), Op.Result);
            Check(!_authenticated && !_inWantedWarrant && _ui.Page == "login", "session_replacement_retires_warrant_context");
        }
        Check(_ui.GetChildCount() == 0 && Jianxia2.Client.UI.SourceFonts.CachedFontCount == 0 && _wantedCombat.CreatedScenes == 0,
            "synthetic_checks_make_no_original_ui_or_model_claim");
        string report = JsonSerializer.Serialize(new { success = true, assertions, cases, originalUiRendered = false,
            transport = "production BusinessMain/GameConnection scripted loopback TCP plus explicit receive-queue race injection",
            mode = "synthetic-warrant-controller-envelope-boundaries", engine = Engine.GetVersionInfo()["string"].AsString(),
            limits = "Synthetic protocol validation and presentation text only; no source execution, real-host travel, original UI, model or manual input claim." }, new JsonSerializerOptions { WriteIndented = true });
        string path = OS.GetEnvironment("WANTED_WARRANT_QA_REPORT"); if (path.Length > 0) File.WriteAllText(path, report + "\n"); GD.Print(report);
    }
}

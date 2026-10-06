using Godot;
using Jianxia2.Shared;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    // Explicit synthetic envelopes test controller rejection, never source or
    // host gameplay. Real authoritative combat is a separate live acceptance.
    internal async Task RunWantedCombatBoundaryAcceptance()
    {
        int assertions = 0;
        void Check(bool value, string name) { assertions++; if (!value) throw new InvalidOperationException(name); GD.Print("PASS WANTED_COMBAT_BOUNDARY " + name); }
        async Task Until(Func<bool> condition)
        {
            var deadline = DateTime.UtcNow.AddSeconds(10);
            while (!condition()) { if (DateTime.UtcNow >= deadline) throw new TimeoutException("wanted_combat_boundary_timeout"); await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); }
        }
        BusinessActorState Actor(int generation = 1) => new() { CharacterId = 1, Generation = generation, Name = "明确控制器测试角色", Level = 90,
            GsMap = 100, MapName = "泉州", X = 1607, Y = 2970, Cash = 40000, Saved = true, InitializationProvenance = "explicit-new-controller-fixture" };
        WantedCombatStatsView Stats(int hp) => new(hp, 10, 21, 100, 10, 2, 0, 0, 0);
        WantedCombatEntityView Entity(long id = 11, long generation = 3, bool fighting = false, int hp = 80, string kind = "main") =>
            new(id, generation, 1036, kind, "明确测试目标" + id, "new-controller-target", 1, "NEW explicit controller fixture", Stats(80),
                100, 5000, 6000, hp == 0 ? "dead" : fighting ? "fighting" : "talk", hp, 80, null, !fighting && hp > 0, fighting && hp > 0);
        WantedCombatSnapshot Snapshot(long revision = 10, long profile = 7, bool fighting = false, int hp = 80, long cursor = 0) =>
            new(profile, revision, revision, "new-controller-fixture", 1, new string('a', 64),
                new("new-test-player-controller", 1, "NEW explicit controller fixture", Stats(100), 100, 100, 100, 5000, 6000, 90, 1000, 1_000_000, "explicit-known-no-level-change-v1"), [Entity(fighting: fighting, hp: hp)], cursor);
        WantedCombatReply Reply(string id, ushort opcode, WantedCombatSnapshot? state) => new() { RequestId = id, RequestOpcode = opcode,
            CharacterId = 1, Generation = 1, Accepted = state is not null, Saved = true, Snapshot = state };
        void Inject(WantedCombatReply reply, bool push = false) { _connection.Incoming.Enqueue(new(push ? WantedCombatOp.Changed : WantedCombatOp.Reply, WireJson.Encode(reply))); _Process(0); }
        void Raw(JsonNode json) { _connection.Incoming.Enqueue(new(WantedCombatOp.Reply, Encoding.UTF8.GetBytes(json.ToJsonString()))); _Process(0); }
        bool Busy(string id, WantedCombatReply? shown) => _pendingWantedCombat?.Id == id && _pending.ContainsKey(id) && ReferenceEquals(shown, _wantedCombatReply) && _ui.WantedCombatBusy;
        async Task Events(UiScriptedPeer peer)
        {
            var request = (await peer.Read(BusinessOp.EventsRequest)).Json<BusinessEventsRequest>();
            await peer.Send(BusinessOp.EventsPage, new BusinessEventsPage { RequestId = request.RequestId, CharacterId = 1 }); await Until(() => _pendingEvents is null);
        }
        async Task<UiScriptedPeer> Begin()
        {
            var peer = new UiScriptedPeer(); _port = peer.Port;
            Authenticate("combatcontrollerfixture", Convert.ToHexString(System.Security.Cryptography.RandomNumberGenerator.GetBytes(24)), false);
            await peer.Accept(); var auth = (await peer.Read(Op.AuthLogin)).Json<AuthRequest>();
            await peer.Send(Op.AuthResult, new AuthResult { RequestId = auth.RequestId, Success = true, RuntimeMode = "gs-business-lua55-online-v1",
                Characters = [new() { Id = 1, Name = "明确控制器测试角色", Level = 90, MapId = 100 }] });
            await Until(() => _authenticated && _ui.Page == "characters");
            EnterWantedCombat(); Check(!_inWantedCombat, "selected_authenticated_character_required");
            OnRequest(Op.CharacterSelect, new CharacterSelectRequest { CharacterId = 1 }); var selected = (await peer.Read(Op.CharacterSelect)).Json<CharacterSelectRequest>();
            await peer.Send(Op.Result, new ActionResult { RequestId = selected.RequestId, RequestOpcode = Op.CharacterSelect, Success = true });
            await peer.Send(BusinessOp.State, Actor()); await Until(() => _ui.Page == "business"); await Events(peer); return peer;
        }
        async Task<string> Enter(UiScriptedPeer peer)
        {
            EnterWantedCombat(); var close = (await peer.Read(BusinessOp.NpcClose)).Json<EmptyRequest>();
            await peer.Send(Op.Result, new ActionResult { RequestId = close.RequestId, RequestOpcode = BusinessOp.NpcClose, Success = true });
            return (await peer.Read(WantedCombatOp.StateRequest)).Json<WantedCombatStateRequest>().RequestId;
        }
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
        Check(WantedEnvelopeProbeOnly && !WantedCombatRenderProbe, "boundary_scene_suppresses_all_presentation");
        EnterWantedCombat(); Check(!_inWantedCombat, "unauthenticated_entry_denied");
        using (var peer = await Begin())
        {
            string id = await Enter(peer);
            Check(_inWanted && _inWantedCombat && _ui.Page == "wanted-combat", "owned_combat_page_entered");
            EnterWanted(); EnterWantedLifecycle(); EnterWantedTurnIn(); EnterTraining(); RequestWanted(WantedOp.Open);
            Check(!_inTraining && !_inWantedLifecycle && !_inWantedTurnIn && _pendingWanted is null, "mutually_exclusive_controllers");
            var complete = Reply(id, WantedCombatOp.StateRequest, Snapshot(cursor: 1)) with { Events = [new(1, "spawn", 11, 3, "system", "system", false, 0, 0, 0, "explicit synthetic boundary event")] };
            var tree = JsonNode.Parse(WireJson.Encode(complete))!.AsObject();
            foreach (var (group, field) in Fields(tree))
            {
                var json = tree.DeepClone(); Scope(json, group).Remove(field); Raw(json);
                Check(Busy(id, null), "omitted_required_" + group + "/" + field);
            }
            foreach (var (group, field) in Fields(tree))
            {
                var value = Scope(tree, group)[field];
                if (value is not JsonValue scalar || !scalar.TryGetValue<JsonElement>(out var element) || element.ValueKind != JsonValueKind.Number) continue;
                var json = tree.DeepClone(); Scope(json, group)[field] = element.GetRawText(); Raw(json);
                Check(Busy(id, null), "quoted_number_" + group + "/" + field);
            }
            foreach (var malformed in new[] { "{", "null", "[]", Encoding.UTF8.GetString(WireJson.Encode(complete)).Replace("\"version\":1", "\"version\":1,\"Version\":1") })
            { _connection.Incoming.Enqueue(new(WantedCombatOp.Reply, Encoding.UTF8.GetBytes(malformed))); _Process(0); Check(Busy(id, null), "malformed_duplicate_json_preserves_busy"); }
            foreach (var invalid in new[] { complete with { RequestId = "foreign" }, complete with { RequestOpcode = WantedCombatOp.OpenTarget },
                complete with { CharacterId = 2 }, complete with { Generation = 2 }, complete with { Snapshot = Snapshot() with { Entities = [null!] } },
                complete with { Snapshot = Snapshot() with { Entities = [Entity(), Entity()] } }, complete with { Snapshot = Snapshot() with { Player = Snapshot().Player! with { MaxHp = 999 } } },
                complete with { Snapshot = Snapshot() with { Entities = [Entity() with { Status = "invented" }] } },
                complete with { Events = [new(1, "attack", 11, 3, "player", "target", true, 5, 80, 10, "inconsistent HP")] } })
            { Inject(invalid); Check(Busy(id, null), "invalid_owned_envelope_preserves_busy"); }
            Inject(Reply("", WantedCombatOp.Changed, Snapshot(11)), true); Check(Busy(id, null), "unsolicited_push_cannot_bootstrap_unknown_profile");
            Inject(Reply(id, WantedCombatOp.StateRequest, null) with { Code = "profile_unknown" });
            Check(_pendingWantedCombat is null && _ui.WantedCombatStateText.Contains("未知") && _wantedCombatReply?.Snapshot is null, "unknown_is_never_zero_hp_or_spawn");
            RequestWantedCombat(WantedCombatOp.Attack); Check(_pendingWantedCombat is null, "unknown_player_cannot_attack");
            RequestWantedCombat(WantedCombatOp.StateRequest); id = (await peer.Read(WantedCombatOp.StateRequest)).Json<WantedCombatStateRequest>().RequestId;
            Inject(Reply(id, WantedCombatOp.StateRequest, Snapshot()));
            Check(_wantedCombatSelectedId == 11 && _ui.WantedCombatStateText.Contains("HP 100/100"), "server_main_identity_and_player_hp_displayed");
            RequestWantedCombat(WantedCombatOp.Attack); Check(_pendingWantedCombat is null, "talk_state_cannot_attack");
            RequestWantedCombat(WantedCombatOp.OpenTarget); var open = (await peer.Read(WantedCombatOp.OpenTarget)).Json<WantedCombatTargetRequest>();
            Check(open.ProfileGeneration == 7 && open.ProfileRevision == 10 && open.CombatRevision == 10 && open.EntityId == 11 && open.EntityGeneration == 3, "command_echoes_full_host_fences");
            RequestWantedCombat(WantedCombatOp.OpenTarget); Check(_pendingWantedCombat?.Id == open.RequestId, "repeat_open_is_one_request");
            var menu = new BusinessDialogue("opaque-boundary-session", 1, "明确控制器菜单", [new("opaque-choice", "fixture fight", true, null)]);
            var opened = Reply(open.RequestId, WantedCombatOp.OpenTarget, Snapshot(11)) with { Dialogue = menu };
            Inject(opened); var shown = _wantedCombatReply;
            ChooseWantedCombat(menu with { Session = "foreign" }, menu.Options[0]); ChooseWantedCombat(menu, menu.Options[0] with { Token = "foreign" });
            Check(_pendingWantedCombat is null, "detached_menu_and_option_refused");
            // Wire deserialization owns different references from our fixture object.
            var liveMenu = _wantedCombatReply!.Dialogue!; ChooseWantedCombat(liveMenu, liveMenu.Options[0]);
            var choice = (await peer.Read(WantedCombatOp.ChooseTarget)).Json<WantedCombatChooseRequest>();
            ChooseWantedCombat(liveMenu, liveMenu.Options[0]); Check(Busy(choice.RequestId, shown), "double_choice_preserves_one_request");
            Check(choice.Session == menu.Session && choice.Option == menu.Options[0].Token && choice.DialogueRevision == menu.Revision, "only_owned_opaque_dialogue_choice_sent");
            var fighting = Snapshot(12, fighting: true) with { Entities = [Entity(fighting: true), Entity(12, 4, true, kind: "companion")] };
            Inject(Reply(choice.RequestId, WantedCombatOp.ChooseTarget, fighting) with { Dialogue = new("terminal-source-notice", 2, "source fight notice", []) });
            Check(_wantedCombatReply!.Snapshot!.Entities.Count == 2 && _wantedCombatReply.Dialogue is { Options.Count: 0 }, "source_terminal_notice_survives_real_fighting_transition");
            CloseWantedCombatDialogue(); var noticeClose = (await peer.Read(WantedCombatOp.CloseTarget)).Json<WantedCombatTargetRequest>();
            Inject(Reply(noticeClose.RequestId, WantedCombatOp.CloseTarget, fighting));
            Check(_wantedCombatReply.Dialogue is null, "closing_terminal_notice_keeps_actual_fighting_entities");
            SelectWantedCombatTarget(12, 4); RequestWantedCombat(WantedCombatOp.Attack);
            var attack = (await peer.Read(WantedCombatOp.Attack)).Json<WantedCombatTargetRequest>();
            Check(attack.EntityId == 12 && attack.EntityGeneration == 4, "attack_uses_selected_companion_identity");
            SelectWantedCombatTarget(11, 3); RequestWantedCombat(WantedCombatOp.Attack);
            Check(_wantedCombatSelectedId == 12 && _pendingWantedCombat?.Id == attack.RequestId, "selection_and_double_attack_fenced_while_busy");
            var damaged = fighting with { ProfileRevision = 13, CombatRevision = 13, LastEventSequence = 1,
                Entities = [Entity(fighting: true), Entity(12, 4, true, hp: 68, kind: "companion")] };
            Inject(Reply(attack.RequestId, WantedCombatOp.Attack, damaged) with { Code = "explicit_fixture_source_suffix_failed", Notice = "已结算攻击；源后续效果中止，前缀保留", Events = [new(1, "attack", 12, 4, "player", "target", true, 12, 80, 68, "fixture hit")] });
            Check(_ui.WantedCombatStateText.Contains("HP 68/80") && !_wantedCombat.Replaying, "authoritative_companion_hp_updates_without_fabricated_render");
            Check(_ui.WantedCombatResultText.Contains("已接受，后续效果未完成") && _ui.WantedCombatResultText.Contains("源后续效果中止") &&
                _wantedCombatReply!.Accepted && _wantedCombatReply.Saved && _ui.WantedCombatEventsText.Contains("HP 80→68"), "accepted_attack_with_source_suffix_error_keeps_real_hp_events_and_explicit_partial_result");
            RequestWantedCombat(WantedCombatOp.Attack); attack = (await peer.Read(WantedCombatOp.Attack)).Json<WantedCombatTargetRequest>(); shown = _wantedCombatReply;
            _connectionGeneration++; Inject(Reply(attack.RequestId, WantedCombatOp.Attack, damaged)); Check(Busy(attack.RequestId, shown), "connection_generation_fence"); _connectionGeneration--;
            _authenticationGeneration++; Inject(Reply(attack.RequestId, WantedCombatOp.Attack, damaged)); Check(Busy(attack.RequestId, shown), "authentication_generation_fence"); _authenticationGeneration--;
            Inject(Reply(attack.RequestId, WantedCombatOp.Attack, fighting)); Check(Busy(attack.RequestId, shown), "old_combat_revision_does_not_consume_pending");
            _pending.Add("unrelated-boundary", new(BusinessOp.StateRequest, _connectionGeneration, _authenticationGeneration, _selected));
            var expired = damaged with { ProfileRevision = 14, CombatRevision = 14, Entities = damaged.Entities.Select(entity => entity with { Status = "expired", CanAttack = false, CanTalk = false }).ToArray() };
            Inject(Reply("", WantedCombatOp.Changed, expired), true);
            Check(_pendingWantedCombat is null && !_pending.ContainsKey(attack.RequestId) && _pending.ContainsKey("unrelated-boundary") && !_ui.WantedCombatBusy, "newer_host_push_retires_only_owned_pending");
            shown = _wantedCombatReply; Inject(Reply(attack.RequestId, WantedCombatOp.Attack, damaged)); Check(ReferenceEquals(shown, _wantedCombatReply), "late_attack_cannot_undo_expiry");
            _pending.Remove("unrelated-boundary");
            RequestWantedCombat(WantedCombatOp.StateRequest); id = (await peer.Read(WantedCombatOp.StateRequest)).Json<WantedCombatStateRequest>().RequestId;
            _connection.Incoming.Enqueue(new(Op.Result, WireJson.Encode(new ActionResult { RequestId = id, RequestOpcode = WantedCombatOp.StateRequest, Error = "fixture_failure" }))); _Process(0);
            Check(_pendingWantedCombat is null && ReferenceEquals(_wantedCombatReply!.Snapshot, shown!.Snapshot), "matched_failure_preserves_authoritative_snapshot");
            RequestWantedCombat(WantedCombatOp.StateRequest); id = (await peer.Read(WantedCombatOp.StateRequest)).Json<WantedCombatStateRequest>().RequestId;
            Inject(Reply(id, WantedCombatOp.StateRequest, Snapshot(15, cursor: 1)));
            RequestWantedCombat(WantedCombatOp.OpenTarget); open = (await peer.Read(WantedCombatOp.OpenTarget)).Json<WantedCombatTargetRequest>();
            CloseWantedCombatDialogue(); var close = (await peer.Read(WantedCombatOp.CloseTarget)).Json<WantedCombatTargetRequest>();
            shown = _wantedCombatReply;
            Inject(Reply(open.RequestId, WantedCombatOp.OpenTarget, Snapshot(16, cursor: 1)) with { Dialogue = menu });
            Check(Busy(close.RequestId, shown), "close_epoch_fences_late_open_menu");
            Inject(Reply(close.RequestId, WantedCombatOp.CloseTarget, Snapshot(16, cursor: 1)) with { Dialogue = menu });
            Check(Busy(close.RequestId, shown), "close_response_cannot_reopen_dialogue");
            Inject(Reply(close.RequestId, WantedCombatOp.CloseTarget, Snapshot(16, cursor: 1)));
            Check(_pendingWantedCombat is null && _wantedCombatReply!.Dialogue is null, "matching_close_commits_without_menu");
            RequestWantedCombat(WantedCombatOp.StateRequest); id = (await peer.Read(WantedCombatOp.StateRequest)).Json<WantedCombatStateRequest>().RequestId;
            shown = _wantedCombatReply;
            foreach (string field in new[] { "version", "requestId", "requestOpcode", "success", "error" })
            {
                var errorJson = JsonNode.Parse(WireJson.Encode(new ActionResult { RequestId = id, RequestOpcode = WantedCombatOp.StateRequest, Error = "fixture" }))!;
                errorJson.AsObject().Remove(field); _connection.Incoming.Enqueue(new(Op.Result, Encoding.UTF8.GetBytes(errorJson.ToJsonString()))); _Process(0);
                Check(Busy(id, shown), "malformed_action_missing_" + field);
            }
            Logout(); var logout = (await peer.Read(Op.Logout)).Json<EmptyRequest>(); Inject(Reply(id, WantedCombatOp.StateRequest, Snapshot(20)));
            Check(!_inWantedCombat && !_inWanted && _wantedCombatReply is null && _pendingWantedCombat is null && _ui.Page == "login", "logout_retires_late_combat_reply");
            await peer.Send(Op.Result, new ActionResult { RequestId = logout.RequestId, RequestOpcode = Op.Logout, Success = true }); await Until(() => !_logoutPending);
        }
        using (var peer = await Begin())
        {
            string id = await Enter(peer); var retired = _connection;
            retired.Notices.Enqueue("fixture-disconnect"); retired.Incoming.Enqueue(new(WantedCombatOp.Reply, WireJson.Encode(Reply(id, WantedCombatOp.StateRequest, Snapshot())))); _Process(0);
            Check(!_inWantedCombat && _wantedCombatReply is null && !ReferenceEquals(retired, _connection), "disconnect_precedes_queued_combat_reply");
        }
        using (var peer = await Begin())
        {
            string id = await Enter(peer); _connection.Incoming.Enqueue(new(BusinessOp.State, WireJson.Encode(Actor(2)))); _Process(0); await Events(peer);
            Inject(Reply(id, WantedCombatOp.StateRequest, Snapshot()));
            Check(!_inWantedCombat && _wantedCombatReply is null && _cachedBusinessState?.Generation == 2, "new_character_generation_retires_combat"); ConnectionLost();
        }
        Check(_ui.GetChildCount() == 0 && Jianxia2.Client.UI.SourceFonts.CachedFontCount == 0 && _wantedCombat.CreatedScenes == 0, "headless_boundary_test_loads_no_ui_fonts_or_models");
        string report = JsonSerializer.Serialize(new { success = true, assertions, mode = "explicit-synthetic-combat-controller-envelopes", uiRendered = false,
            sourceAssetsTested = false, engine = Engine.GetVersionInfo()["string"].AsString(),
            transport = "production BusinessMain/GameConnection with scripted loopback peer and negative receive-queue injections",
            limits = "No real host, source script, damage formula, original UI, models, map movement, death callback or reward acceptance." }, new JsonSerializerOptions { WriteIndented = true });
        string path = OS.GetEnvironment("WANTED_COMBAT_QA_REPORT"); if (path.Length > 0) File.WriteAllText(path, report + "\n"); GD.Print(report);
    }
}

using Godot;
using Jianxia2.Shared;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    // Scripted transport and explicit race injection only. This cannot prove
    // real host recovery, source execution, original resources or manual input.
    internal async Task RunWantedRecoveryBoundaryAcceptance()
    {
        var cases = new List<string>();
        void Check(bool value, string name) { if (!value) throw new InvalidOperationException(name); cases.Add(name); GD.Print("PASS WANTED_RECOVERY_BOUNDARY " + name); }
        async Task Until(Func<bool> condition)
        {
            var deadline = DateTime.UtcNow.AddSeconds(10);
            while (!condition()) { if (DateTime.UtcNow >= deadline) throw new TimeoutException("recovery_boundary_timeout"); await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); }
        }
        BusinessActorState Actor(long revision = 10, bool returned = false, bool saved = true, int generation = 1) => new()
        { CharacterId = 1, Generation = generation, Name = "明确恢复测试角色", Level = 86, Revision = revision, GsMap = returned ? 100 : 200,
            MapName = "明确测试地图", X = returned ? 1607 : 5000, Y = returned ? 2970 : 6000, Cash = 40000,
            FightState = returned ? 0 : 1, PartyId = 0, TravelKnown = true, Saved = saved,
            InitializationProvenance = "explicit-synthetic-recovery-controller-fixture", Skills = [new(3, 1, 2)] };
        WantedCombatStatsView Stats(int hp) => new(hp, 10, 21, 100, 10, 2, 0, 0, 0);
        WantedCombatSnapshot Combat(long revision = 11, int hp = 0, bool returned = false, bool targets = true, long profile = 7) =>
            new(profile, revision, revision, "synthetic-recovery-combat", 1, new string('a', 64),
                new("synthetic-player", 1, "synthetic-only", Stats(100), hp, 100, returned ? 100 : 200, returned ? 1607 : 5000, returned ? 2970 : 6000,
                    86, 1000, 1_000_000, "source-ordinary-exp-v1"), targets ? [new(11, 3, 1036, "main", "明确测试目标", "synthetic-target", 1,
                    "synthetic-only", Stats(80), 200, 5000, 6000, "fighting", 80, 80, null, false, hp > 0)] : [], revision);
        WantedLifecycleStateView Lifecycle(long revision = 11, bool cancelled = false, long profile = 7)
        {
            var tasks = Enumerable.Range(1100, 16).ToDictionary(task => task, _ => 0L); tasks[0] = 0; tasks[1100] = cancelled ? 0 : 1;
            return new(profile, revision, "synthetic-only", false, "", 40000, cancelled ? 18 : 20, tasks, [], 10, 0, 1000, "",
                cancelled ? "cancelled" : "world-active", null, null, null);
        }
        WantedRecoveryReply Reply(string id, ushort op, long revision = 11, long actorRevision = 10, int hp = 0,
            bool returned = false, bool cancelled = false, bool blocked = false, bool saved = true, bool available = true, long profile = 7) => new()
        {
            RequestId = id, RequestOpcode = op, CharacterId = 1, Generation = 1, Accepted = true, Saved = saved,
            State = new(profile, revision, revision, revision, actorRevision, "new-manual-downed-safe-return-v1", available,
                available ? "" : "synthetic_unavailable", hp > 0 ? "Completed" : blocked ? "Blocked" : "Idle", blocked,
                new(100, 1607, 2970, "synthetic-captured-acceptance-point"), cancelled, returned, returned, hp > 0),
            Actor = Actor(actorRevision, returned, saved), Lifecycle = Lifecycle(revision, cancelled, profile), Combat = Combat(revision, hp, returned, !returned, profile)
        };
        void Inject(WantedRecoveryReply reply, bool changed = false)
        { _connection.Incoming.Enqueue(new(changed ? WantedRecoveryOp.Changed : WantedRecoveryOp.Reply, WireJson.Encode(reply))); _Process(0); }
        void Raw(string json, ushort opcode = WantedRecoveryOp.Reply)
        { _connection.Incoming.Enqueue(new(opcode, Encoding.UTF8.GetBytes(json))); _Process(0); }
        bool Busy(string id, WantedRecoveryReply? shown) => _pendingWantedRecovery?.Id == id && _pending.ContainsKey(id) && ReferenceEquals(_wantedRecoveryReply, shown) && _ui.WantedRecoveryBusy;
        async Task Events(UiScriptedPeer peer)
        {
            if (_pendingEvents is null) return;
            var request = (await peer.Read(BusinessOp.EventsRequest)).Json<BusinessEventsRequest>();
            await peer.Send(BusinessOp.EventsPage, new BusinessEventsPage { RequestId = request.RequestId, CharacterId = 1 }); await Until(() => _pendingEvents is null);
        }
        async Task Apply(UiScriptedPeer peer, WantedRecoveryReply reply, bool changed = false) { Inject(reply, changed); await Events(peer); }
        async Task<UiScriptedPeer> Begin()
        {
            var peer = new UiScriptedPeer(); _port = peer.Port;
            Authenticate("recoverycontrollerfixture", Convert.ToHexString(System.Security.Cryptography.RandomNumberGenerator.GetBytes(24)), false);
            await peer.Accept(); var auth = (await peer.Read(Op.AuthLogin)).Json<AuthRequest>();
            await peer.Send(Op.AuthResult, new AuthResult { RequestId = auth.RequestId, Success = true, RuntimeMode = "gs-business-lua55-online-v1",
                Characters = [new() { Id = 1, Name = "明确恢复测试角色", Level = 86, MapId = 200 }] });
            await Until(() => _authenticated && _ui.Page == "characters");
            EnterWantedRecovery(); Check(!_inWantedRecovery, "selected_character_required");
            OnRequest(Op.CharacterSelect, new CharacterSelectRequest { CharacterId = 1 }); var select = (await peer.Read(Op.CharacterSelect)).Json<CharacterSelectRequest>();
            await peer.Send(Op.Result, new ActionResult { RequestId = select.RequestId, RequestOpcode = Op.CharacterSelect, Success = true });
            await peer.Send(BusinessOp.State, Actor()); await Until(() => _ui.Page == "business"); await Events(peer); return peer;
        }
        async Task CloseBusiness(UiScriptedPeer peer)
        {
            var close = (await peer.Read(BusinessOp.NpcClose)).Json<EmptyRequest>();
            await peer.Send(Op.Result, new ActionResult { RequestId = close.RequestId, RequestOpcode = BusinessOp.NpcClose, Success = true });
        }
        async Task<string> Refresh(UiScriptedPeer peer)
        { RefreshWantedRecovery(); return (await peer.Read(WantedRecoveryOp.StateRequest)).Json<WantedRecoveryStateRequest>().RequestId; }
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
        Check(WantedEnvelopeProbeOnly && !WantedCombatRenderProbe, "synthetic_probe_does_not_claim_original_ui");
        EnterWantedRecovery(); Check(!_inWantedRecovery, "authentication_required");
        using (var peer = await Begin())
        {
            EnterWantedCombat(); await CloseBusiness(peer);
            var combatRequest = (await peer.Read(WantedCombatOp.StateRequest)).Json<WantedCombatStateRequest>();
            _connection.Incoming.Enqueue(new(WantedCombatOp.Reply, WireJson.Encode(new WantedCombatReply { RequestId = combatRequest.RequestId,
                RequestOpcode = WantedCombatOp.StateRequest, CharacterId = 1, Generation = 1, Accepted = true, Saved = true, Snapshot = Combat(10, 100) }))); _Process(0);
            RequestWantedCombat(WantedCombatOp.Attack); var retiredAttack = (await peer.Read(WantedCombatOp.Attack)).Json<WantedCombatTargetRequest>();
            EnterWantedRecovery(); string id = (await peer.Read(WantedRecoveryOp.StateRequest)).Json<WantedRecoveryStateRequest>().RequestId;
            Check(_inWantedRecovery && !_inWantedCombat && _pendingWantedCombat is null && !_pending.ContainsKey(retiredAttack.RequestId) &&
                !_wantedCombat.Replaying && _wantedCombat.Phase == "hidden" && _wantedCombat.Targets.Count == 0, "enter_recovery_retires_pending_attack_targets_and_replay");
            _connection.Incoming.Enqueue(new(WantedCombatOp.Reply, WireJson.Encode(new WantedCombatReply { RequestId = retiredAttack.RequestId,
                RequestOpcode = WantedCombatOp.Attack, CharacterId = 1, Generation = 1, Accepted = true, Snapshot = Combat(12, 100) }))); _Process(0);
            Check(_wantedCombatReply is null && _pendingWantedRecovery?.Id == id, "late_attack_cannot_reanimate_or_unlock_recovery");
            EnterWanted(); EnterWantedCombat(); EnterWantedLifecycle(); EnterWantedTurnIn(); EnterWantedWarrant(); EnterTraining(); RequestWanted(WantedOp.Open);
            Check(_inWantedRecovery && !_inWantedCombat && !_inWantedLifecycle && !_inWantedWarrant && !_inTraining && _pendingWanted is null, "exclusive_recovery_controller");
            var complete = Reply(id, WantedRecoveryOp.StateRequest); var tree = JsonNode.Parse(WireJson.Encode(complete))!.AsObject();
            foreach (var (group, field) in Fields(tree))
            { var json = tree.DeepClone(); Scope(json, group).Remove(field); Raw(json.ToJsonString()); Check(Busy(id, null), "missing_" + group + "/" + field); }
            foreach (var (group, field) in Fields(tree))
            {
                if (Scope(tree, group)[field] is not JsonValue scalar || !scalar.TryGetValue<JsonElement>(out var value) || value.ValueKind != JsonValueKind.Number) continue;
                var json = tree.DeepClone(); Scope(json, group)[field] = value.GetRawText(); Raw(json.ToJsonString()); Check(Busy(id, null), "quoted_" + group + "/" + field);
            }
            foreach (string json in new[] { "{", "null", "[]", tree.ToJsonString().Replace("\"version\":1", "\"version\":1,\"Version\":1"),
                tree.ToJsonString().Replace("\"1100\":1", "\"01100\":1"), tree.ToJsonString().Replace("\"revision\":11", "\"revision\":11.5") })
            { Raw(json); Check(Busy(id, null), "malformed_duplicate_or_noncanonical_" + cases.Count); }
            foreach (var invalid in new[] { complete with { RequestId = "foreign" }, complete with { RequestOpcode = WantedRecoveryOp.Recover },
                complete with { CharacterId = 2 }, complete with { Generation = 2 }, complete with { Actor = complete.Actor! with { CharacterId = 2 } },
                complete with { State = complete.State! with { Phase = "invented" } }, complete with { State = complete.State! with { PolicyId = "old-gs-resurrection" } },
                complete with { State = complete.State! with { ActorRevision = 9 } }, complete with { State = complete.State! with { CombatRevision = 9 } },
                complete with { State = complete.State! with { TrustedReturnPoint = new(200, 1, 1, "invented") } }, complete with { State = complete.State! with { TrustedReturnPoint = null } },
                complete with { State = complete.State! with { RecoveryBlocked = true } }, complete with { State = complete.State! with { HpRestored = true } },
                complete with { State = complete.State! with { Phase = "Completed" } }, complete with { State = complete.State! with { Phase = "Returned" } },
                complete with { State = complete.State! with { Phase = "Cleaned" } }, complete with { State = complete.State! with { Phase = "Cancelled" } },
                complete with { Combat = complete.Combat! with { Player = complete.Combat!.Player! with { Hp = 100 } } },
                complete with { Combat = complete.Combat! with { Player = complete.Combat!.Player! with { SourceMap = 100 } } } })
            { Inject(invalid); Check(Busy(id, null), "invalid_snapshot_keeps_pending_" + cases.Count); }
            Inject(Reply("", WantedRecoveryOp.Changed, 12), true); Check(Busy(id, null), "push_cannot_bootstrap_profile");
            _connectionGeneration++; Inject(complete); Check(Busy(id, null), "connection_fence"); _connectionGeneration--;
            _authenticationGeneration++; Inject(complete); Check(Busy(id, null), "authentication_fence"); _authenticationGeneration--;
            _wantedRecoveryEpoch++; Inject(complete); Check(Busy(id, null), "epoch_fence"); _wantedRecoveryEpoch--;
            await Apply(peer, complete); Check(_ui.WantedRecoveryCanRecover && _ui.WantedRecoveryActorText.Contains("HP 0/100") &&
                _ui.WantedRecoveryStateText.Contains("1607,2970"), "actual_downed_hp_and_trusted_point_enable_manual_recovery");
            RecoverWantedPlayer(); var recover = (await peer.Read(WantedRecoveryOp.Recover)).Json<WantedRecoveryRequest>(); var shown = _wantedRecoveryReply;
            RecoverWantedPlayer(); Check(Busy(recover.RequestId, shown) && recover.ProfileGeneration == 7 && recover.Revision == 11 && recover.ActorRevision == 10 &&
                recover.LifecycleRevision == 11 && recover.CombatRevision == 11, "double_click_sends_only_five_server_fences_once");
            var keys = JsonNode.Parse(WireJson.Encode(recover))!.AsObject().Select(pair => pair.Key).Order().ToArray();
            Check(keys.SequenceEqual(new[] { "actorRevision", "combatRevision", "lifecycleRevision", "profileGeneration", "requestId", "revision", "version" }), "recovery_wire_has_no_hp_position_cost_task_or_reward");
            var action = new ActionResult { RequestId = recover.RequestId, RequestOpcode = WantedRecoveryOp.Recover, Error = "synthetic" };
            foreach (string field in new[] { "version", "requestId", "requestOpcode", "success", "error" })
            { var json = JsonNode.Parse(WireJson.Encode(action))!.AsObject(); json.Remove(field); Raw(json.ToJsonString(), Op.Result); Check(Busy(recover.RequestId, shown), "missing_action_" + field); }
            await Apply(peer, Reply("", WantedRecoveryOp.Changed, 12, cancelled: true, blocked: true, saved: false, available: false), true);
            Check(_pendingWantedRecovery?.Id == recover.RequestId && _pending.ContainsKey(recover.RequestId) && _ui.WantedRecoveryBusy && !_ui.WantedRecoveryCanRecover &&
                _ui.WantedRecoveryActorText.Contains("声望：18"), "changed_shows_cancel_prefix_without_acknowledging_or_unlocking_action");
            var partial = Reply(recover.RequestId, WantedRecoveryOp.Recover, 13, 11, returned: true, cancelled: true, blocked: true, saved: false, available: false) with
                { Accepted = false, Code = "synthetic_hp_restore_interrupted" };
            await Apply(peer, partial);
            Check(_cachedBusinessState is { GsMap: 100, X: 1607, Y: 2970, Saved: false } && _ui.WantedRecoveryActorText.Contains("HP 0/100") &&
                _ui.WantedRecoveryResultText.Contains("未全部完成") && _ui.WantedRecoveryResultText.Contains("尚未确认") && !_ui.WantedRecoveryCanRecover,
                "partial_return_displays_actual_location_hp0_and_unsaved_without_success_claim");
            shown = _wantedRecoveryReply; Inject(partial); RecoverWantedPlayer(); Check(ReferenceEquals(shown, _wantedRecoveryReply) && _pendingWantedRecovery is null, "replay_and_blocked_click_cannot_repeat_effects");
            id = await Refresh(peer); string oldId = id; id = await Refresh(peer); Inject(Reply(oldId, WantedRecoveryOp.StateRequest, 14, 11, 100, true, true, available: false));
            Check(_pendingWantedRecovery?.Id == id, "new_refresh_retires_old_request_epoch");
            var recovered = Reply(id, WantedRecoveryOp.StateRequest, 14, 11, 100, true, true, available: false);
            await Apply(peer, recovered); Check(_ui.WantedRecoveryActorText.Contains("HP 100/100") && _ui.WantedRecoveryActorText.Contains("已存经验 1000") &&
                !_ui.WantedRecoveryCanRecover && !_wantedCombat.Replaying && _wantedCombat.Targets.Count == 0, "complete_snapshot_updates_hp_preserves_exp_and_has_no_ghost_enemy");
            _connection.Incoming.Enqueue(new(BusinessOp.State, WireJson.Encode(Actor()))); _Process(0);
            Check(_cachedBusinessState is { Revision: 11, GsMap: 100 }, "late_actor_cannot_undo_committed_return");
            ReturnFromWantedRecovery(); var actorState = (await peer.Read(BusinessOp.StateRequest)).Json<EmptyRequest>();
            await peer.Send(BusinessOp.State, Actor(11, true) with { RequestId = actorState.RequestId }); await Until(() => !_pending.ContainsKey(actorState.RequestId)); await Events(peer);
            EnterWantedCombat(); await CloseBusiness(peer); combatRequest = (await peer.Read(WantedCombatOp.StateRequest)).Json<WantedCombatStateRequest>();
            var lateCombat = new WantedCombatReply { RequestId = combatRequest.RequestId, RequestOpcode = WantedCombatOp.StateRequest, CharacterId = 1, Generation = 1,
                Accepted = true, Saved = true, Snapshot = Combat(13) };
            _connection.Incoming.Enqueue(new(WantedCombatOp.Reply, WireJson.Encode(lateCombat))); _Process(0);
            Check(_pendingWantedCombat?.Id == combatRequest.RequestId && _wantedCombatReply is null, "reopen_combat_rejects_pre_recovery_hp_and_entities");
            _connection.Incoming.Enqueue(new(WantedCombatOp.Reply, WireJson.Encode(lateCombat with { Snapshot = Combat(14, 100, true, false) }))); _Process(0);
            Check(_wantedCombatReply?.Snapshot?.Player?.Hp == 100, "fresh_reopened_combat_uses_full_hp");
            EnterWantedRecovery(); id = (await peer.Read(WantedRecoveryOp.StateRequest)).Json<WantedRecoveryStateRequest>().RequestId;
            Inject(partial with { RequestId = id, RequestOpcode = WantedRecoveryOp.StateRequest }); Check(_pendingWantedRecovery?.Id == id && _wantedRecoveryReply is null, "reopen_recovery_preserves_journal_and_component_floors");
            await Apply(peer, recovered with { RequestId = id });
            id = await Refresh(peer); _connection.Incoming.Enqueue(new(BusinessOp.State, WireJson.Encode(Actor(12, true)))); _Process(0); await Events(peer);
            Inject(recovered with { RequestId = id }); string reconcile = (await peer.Read(WantedRecoveryOp.StateRequest)).Json<WantedRecoveryStateRequest>().RequestId;
            Check(_cachedBusinessState!.Revision == 12 && _pendingWantedRecovery?.Id == reconcile && !_ui.WantedRecoveryCanRecover, "newer_actor_consumes_owned_older_reply_then_reads_without_resending_recovery");
            await Apply(peer, Reply(reconcile, WantedRecoveryOp.StateRequest, 15, 12, 100, true, true, available: false));
            id = await Refresh(peer); _connection.Incoming.Enqueue(new(BusinessOp.State, WireJson.Encode(Actor(13, true, generation: 2)))); _Process(0); await Events(peer);
            Inject(recovered with { RequestId = id }); Check(!_inWantedRecovery && _wantedRecoveryReply is null && _ui.Page == "business", "owner_generation_change_retires_recovery");
            EnterWantedRecovery(); await CloseBusiness(peer); id = (await peer.Read(WantedRecoveryOp.StateRequest)).Json<WantedRecoveryStateRequest>().RequestId;
            var unknown = new WantedRecoveryReply { RequestId = id, RequestOpcode = WantedRecoveryOp.StateRequest, CharacterId = 1, Generation = 2, Actor = Actor(13, true, generation: 2), Code = "profile_unknown" };
            await Apply(peer, unknown); Check(_ui.WantedRecoveryActorText.Contains("HP与最大HP未知") && !_ui.WantedRecoveryCanRecover, "unknown_profile_never_means_hp0_or_default_safe_point");
            id = await Refresh(peer); Logout(); var logout = (await peer.Read(Op.Logout)).Json<EmptyRequest>(); Inject(unknown with { RequestId = id });
            Check(!_inWantedRecovery && _wantedRecoveryReply is null && _pendingWantedRecovery is null && _ui.Page == "login", "logout_retires_late_recovery_frames");
            await peer.Send(Op.Result, new ActionResult { RequestId = logout.RequestId, RequestOpcode = Op.Logout, Success = true }); await Until(() => !_logoutPending);
        }
        using (var peer = await Begin())
        {
            EnterWantedRecovery(); await CloseBusiness(peer); string id = (await peer.Read(WantedRecoveryOp.StateRequest)).Json<WantedRecoveryStateRequest>().RequestId;
            var noCombat = Reply(id, WantedRecoveryOp.StateRequest, available: false);
            noCombat = noCombat with { Combat = null, State = noCombat.State! with { CombatRevision = 0, AvailabilityCode = "combat_profile_unknown" } };
            await Apply(peer, noCombat); Check(_pendingWantedRecovery is null && _ui.WantedRecoveryActorText.Contains("HP与最大HP未知") &&
                !_ui.WantedRecoveryCanRecover, "known_lifecycle_unknown_combat_is_displayed_without_fabricated_hp");
            id = await Refresh(peer);
            var legacy = Reply(id, WantedRecoveryOp.StateRequest, available: false); legacy = legacy with { State = legacy.State! with { TrustedReturnPoint = null, Phase = "Unknown", AvailabilityCode = "trusted_return_point_unknown" } };
            await Apply(peer, legacy); Check(_ui.WantedRecoveryStateText.Contains("可信回点：未知") && !_ui.WantedRecoveryCanRecover, "legacy_checkpoint_unknown_is_honest_and_disabled");
            id = await Refresh(peer); ConnectionLost("synthetic disconnect"); Inject(legacy with { RequestId = id });
            Check(!_authenticated && !_inWantedRecovery && _pendingWantedRecovery is null && _ui.Page == "login", "disconnect_retires_every_recovery_envelope");
        }
        Check(_ui.GetChildCount() == 0 && _wantedCombat.CreatedScenes == 0 && Jianxia2.Client.UI.SourceFonts.CachedFontCount == 0, "probe_has_no_original_ui_or_model_claim");
        string report = JsonSerializer.Serialize(new { success = true, assertions = cases.Count, cases, originalUiRendered = false,
            mode = "synthetic-recovery-controller-envelope-boundaries", transport = "production GameConnection scripted loopback TCP and explicit receive-queue race injection",
            limits = "No real-host/source recovery, original assets, rendered death clip, or manual input claim." }, new JsonSerializerOptions { WriteIndented = true });
        string path = OS.GetEnvironment("WANTED_RECOVERY_QA_REPORT"); if (path.Length > 0) File.WriteAllText(path, report + "\n"); GD.Print(report);
    }
}

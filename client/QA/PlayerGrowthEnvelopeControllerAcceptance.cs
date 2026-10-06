using Godot;
using Jianxia2.Shared;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    // Production controller and TCP with synthetic fixtures/race injection.
    // This does not establish real source execution or original UI rendering.
    internal async Task RunPlayerGrowthEnvelopeAcceptance()
    {
        var cases = new List<string>();
        void Check(bool value, string name) { if (!value) throw new InvalidOperationException(name); cases.Add(name); GD.Print("PASS PLAYER_GROWTH_BOUNDARY " + name); }
        async Task Until(Func<bool> condition)
        {
            var deadline = DateTime.UtcNow.AddSeconds(10);
            while (!condition()) { if (DateTime.UtcNow >= deadline) throw new TimeoutException("growth_boundary_timeout"); await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); }
        }
        BusinessActorState Actor(long revision = 10, bool grown = false, bool saved = true, int generation = 1) => new()
        { CharacterId = 1, Generation = generation, Name = "明确成长测试角色", Level = grown ? 87 : 86, Revision = revision, GsMap = 100,
            MapName = "明确测试地图", X = 1607, Y = 2970, Cash = 40000, FightState = 0, PartyId = 0, TravelKnown = true, Saved = saved,
            InitializationProvenance = "explicit-synthetic-growth-controller-fixture", Skills = [new(3, 1, 2)] };
        WantedCombatStatsView Stats(bool grown = false, int effects = 0) => new(grown ? 120 : 100, grown ? 20 + (effects > 0 ? 74 : 0) : 10,
            grown ? 31 + (effects > 0 ? 74 : 0) : 21, grown ? 110 : 100, grown ? 12 : 10, grown ? 3 : 2, 0, 0, 0);
        WantedCombatSnapshot Combat(long revision = 11, bool grown = false, int effects = 0, bool targets = false, long profile = 7) =>
            new(profile, revision, revision, "synthetic-growth-combat", 1, new string('a', 64),
                new(grown ? "new-manual-player-growth-86-87-v1" : "synthetic-growth-player", grown ? 2 + effects : 1, "NEW synthetic only", Stats(grown, effects), 77,
                    grown ? 120 : 100, 100, 1607, 2970, grown ? 87 : 86, grown ? 88_752 : 477_853_131, grown ? 554_206_680 : 477_764_379, "source-ordinary-exp-v1"),
                targets ? [new(11, 3, 1036, "main", "明确测试目标", "synthetic-target", 1, "synthetic-only", Stats(), 100, 1607, 2970, "fighting", 80, 100, null, false, true)] : [], revision);
        WantedLifecycleStateView Lifecycle(long revision = 11, long profile = 7)
        {
            var tasks = Enumerable.Range(1100, 16).ToDictionary(task => task, _ => 0L); tasks[0] = 0;
            return new(profile, revision, "synthetic-only", false, "", 40000, 20, tasks, [], 10, 0, 1000, "", "cancelled", null, null, null);
        }
        PlayerGrowthReply Reply(string id, ushort op, long revision = 11, long actorRevision = 10, bool grown = false,
            int effects = 0, bool completed = false, bool blocked = false, bool saved = true, long profile = 7, bool timerComplete = false) => new()
        {
            RequestId = id, RequestOpcode = op, CharacterId = 1, Generation = 1, Accepted = !blocked, Saved = saved,
            State = new() { ProfileGeneration = profile, Revision = revision, LifecycleRevision = revision, CombatRevision = revision, ActorRevision = actorRevision,
                PolicyId = "new-manual-player-growth-86-87-v1", Provenance = "NEW synthetic-only controller fixture", CanUpgrade = !grown && !blocked,
                AvailabilityCode = grown ? "growth_once_complete" : "", Phase = blocked ? "Blocked" : completed ? "Completed" : grown ? "ArithmeticApplied" : "Idle", Blocked = blocked,
                Level = grown ? 87 : 86, Experience = grown ? 88_752 : 477_853_131, NextLevelExperience = grown ? 554_206_680 : 477_764_379,
                Potential = grown ? 134 : 123, UpgradeForbidden = false, RefreshPolicy = "new-declared-base-plus-gains-preserve-hp-v1",
                EffectPolicy = "new-destiny-flat-attack-poison-resistance-v1", SetBytePolicy = "new-one-based-little-endian-byte-v1",
                ArithmeticApplied = grown, CallbackCompleted = completed,
                Effects = (effects == 0 ? Array.Empty<PlayerGrowthEffectView>() : effects == 1 ?
                    [new("state_destiny_attack_point_add", 74, 122745, "new-destiny-flat-attack-poison-resistance-v1")] :
                    [new("state_destiny_attack_point_add", 74, 122745, "new-destiny-flat-attack-poison-resistance-v1"), new("state_ignore_poison_damage", 100, 222890, "new-destiny-flat-attack-poison-resistance-v1")]),
                Tasks = new Dictionary<int, long> { [1538] = grown ? 256 : 257, [2499] = timerComplete ? 1000 : 0, [3510] = 0 },
                ReadSpeed = timerComplete ? 0 : 10,
                Timer = completed || effects > 0 ? new(2024, timerComplete ? "Completed" : "Waiting", DateTimeOffset.Parse("2026-10-06T20:00:01Z"),
                    "new-online-deferred-one-shot-1000ms-no-replay-v1", timerComplete, timerComplete) : null,
                SourceReceipts = new[] { "CreateTrigger2024", "ContinueTimer2024", "CastStateDestiny", "CastStatePoison", "SetTask1538", "SetReadSpeed", "SetTask2499" }
                    .Take(timerComplete ? 7 : completed ? 5 : effects > 0 ? 2 + effects : 0).ToArray() },
            Actor = Actor(actorRevision, grown, saved), Lifecycle = Lifecycle(revision, profile), Combat = Combat(revision, grown, effects, profile: profile)
        };
        void Inject(PlayerGrowthReply reply, bool changed = false)
        { _connection.Incoming.Enqueue(new(changed ? PlayerGrowthOp.Changed : PlayerGrowthOp.Reply, WireJson.Encode(reply))); _Process(0); }
        void Raw(string json, ushort opcode = PlayerGrowthOp.Reply)
        { _connection.Incoming.Enqueue(new(opcode, Encoding.UTF8.GetBytes(json))); _Process(0); }
        bool Busy(string id, PlayerGrowthReply? shown) => _pendingPlayerGrowth?.Id == id && _pending.ContainsKey(id) && ReferenceEquals(_playerGrowthReply, shown) && _ui.PlayerGrowthBusy;
        async Task Events(UiScriptedPeer peer)
        {
            if (_pendingEvents is null) return;
            var request = (await peer.Read(BusinessOp.EventsRequest)).Json<BusinessEventsRequest>();
            await peer.Send(BusinessOp.EventsPage, new BusinessEventsPage { RequestId = request.RequestId, CharacterId = 1 }); await Until(() => _pendingEvents is null);
        }
        async Task Apply(UiScriptedPeer peer, PlayerGrowthReply reply, bool changed = false) { Inject(reply, changed); await Events(peer); }
        async Task<UiScriptedPeer> Begin()
        {
            var peer = new UiScriptedPeer(); _port = peer.Port;
            Authenticate("growthcontrollerfixture", Convert.ToHexString(System.Security.Cryptography.RandomNumberGenerator.GetBytes(24)), false);
            await peer.Accept(); var auth = (await peer.Read(Op.AuthLogin)).Json<AuthRequest>();
            await peer.Send(Op.AuthResult, new AuthResult { RequestId = auth.RequestId, Success = true, RuntimeMode = "gs-business-lua55-online-v1",
                Characters = [new() { Id = 1, Name = "明确成长测试角色", Level = 86, MapId = 100 }] });
            await Until(() => _authenticated && _ui.Page == "characters");
            EnterPlayerGrowth(); Check(!_inPlayerGrowth, "selected_character_required");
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
        { RefreshPlayerGrowth(); return (await peer.Read(PlayerGrowthOp.StateRequest)).Json<PlayerGrowthStateRequest>().RequestId; }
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
        Check(WantedEnvelopeProbeOnly && !WantedCombatRenderProbe, "probe_has_no_original_ui_claim");
        EnterPlayerGrowth(); Check(!_inPlayerGrowth, "authentication_required");
        using (var peer = await Begin())
        {
            EnterWantedCombat(); await CloseBusiness(peer);
            var combatRequest = (await peer.Read(WantedCombatOp.StateRequest)).Json<WantedCombatStateRequest>();
            _connection.Incoming.Enqueue(new(WantedCombatOp.Reply, WireJson.Encode(new WantedCombatReply { RequestId = combatRequest.RequestId,
                RequestOpcode = WantedCombatOp.StateRequest, CharacterId = 1, Generation = 1, Accepted = true, Saved = true, Snapshot = Combat(10, targets: true) }))); _Process(0);
            RequestWantedCombat(WantedCombatOp.Attack); var attack = (await peer.Read(WantedCombatOp.Attack)).Json<WantedCombatTargetRequest>();
            EnterPlayerGrowth(); string id = (await peer.Read(PlayerGrowthOp.StateRequest)).Json<PlayerGrowthStateRequest>().RequestId;
            Check(_inPlayerGrowth && !_inWantedCombat && _pendingWantedCombat is null && !_pending.ContainsKey(attack.RequestId) &&
                !_wantedCombat.Replaying && _wantedCombat.Phase == "hidden" && _wantedCombat.Targets.Count == 0, "entry_retires_attack_targets_dialogue_and_cosmetic_replay");
            _connection.Incoming.Enqueue(new(WantedCombatOp.Reply, WireJson.Encode(new WantedCombatReply { RequestId = attack.RequestId,
                RequestOpcode = WantedCombatOp.Attack, CharacterId = 1, Generation = 1, Accepted = true, Snapshot = Combat(12, targets: true) }))); _Process(0);
            Check(_wantedCombatReply is null && _pendingPlayerGrowth?.Id == id, "late_attack_cannot_reanimate_or_unlock_growth");
            EnterWanted(); EnterWantedCombat(); EnterWantedLifecycle(); EnterWantedTurnIn(); EnterWantedWarrant(); EnterWantedRecovery(); EnterTraining(); RequestWanted(WantedOp.Open);
            Check(_inPlayerGrowth && !_inWantedCombat && !_inWantedRecovery && !_inWantedLifecycle && !_inTraining && _pendingWanted is null, "exclusive_growth_controller");
            var initial = Reply(id, PlayerGrowthOp.StateRequest);
            var allFields = Reply(id, PlayerGrowthOp.StateRequest, 14, 11, true, 2, true);
            var tree = JsonNode.Parse(WireJson.Encode(allFields))!.AsObject();
            foreach (var (group, field) in Fields(tree))
            { var json = tree.DeepClone(); Scope(json, group).Remove(field); Raw(json.ToJsonString()); Check(Busy(id, null), "missing_" + group + "/" + field); }
            foreach (var (group, field) in Fields(tree))
            {
                if (Scope(tree, group)[field] is not JsonValue scalar || !scalar.TryGetValue<JsonElement>(out var value) || value.ValueKind != JsonValueKind.Number) continue;
                var json = tree.DeepClone(); Scope(json, group)[field] = value.GetRawText(); Raw(json.ToJsonString()); Check(Busy(id, null), "quoted_" + group + "/" + field);
            }
            foreach (string json in new[] { "{", "null", "[]", tree.ToJsonString().Replace("\"version\":1", "\"version\":1,\"Version\":1"),
                tree.ToJsonString().Replace("\"1538\":256", "\"01538\":256"), tree.ToJsonString().Replace("\"revision\":14", "\"revision\":14.5"),
                tree.ToJsonString().Replace("\"potential\":134", "\"potential\":134,\"unknownEffect\":true") })
            { Raw(json); Check(Busy(id, null), "malformed_duplicate_noncanonical_unknown_" + cases.Count); }
            foreach (var invalid in new[] { initial with { RequestId = "foreign" }, initial with { RequestOpcode = PlayerGrowthOp.Upgrade },
                initial with { CharacterId = 2 }, initial with { Generation = 2 }, initial with { Actor = initial.Actor! with { CharacterId = 2 } },
                initial with { State = initial.State! with { PolicyId = "originalLevelUp" } }, initial with { State = initial.State! with { Phase = "invented" } },
                initial with { State = initial.State! with { Potential = -1 } }, initial with { State = initial.State! with { Potential = null } },
                initial with { State = initial.State! with { UpgradeForbidden = true } }, initial with { State = initial.State! with { Blocked = true } },
                initial with { State = initial.State! with { ActorRevision = 9 } }, initial with { State = initial.State! with { CombatRevision = 9 } },
                initial with { State = initial.State! with { CallbackCompleted = true } }, initial with { State = initial.State! with { Phase = "Completed" } },
                initial with { State = initial.State! with { Experience = 477_764_378 } }, initial with { State = initial.State! with { Level = 87 } },
                initial with { Combat = initial.Combat! with { Player = initial.Combat!.Player! with { Hp = 0 } } },
                allFields with { State = allFields.State! with { Timer = allFields.State!.Timer! with { Phase = "invented" } } },
                allFields with { State = allFields.State! with { Timer = allFields.State!.Timer! with { DueUtc = null } } },
                allFields with { State = allFields.State! with { Effects = [new("fabricated", 1, 1, "original")] } } })
            { Inject(invalid); Check(Busy(id, null), "invalid_snapshot_preserves_pending_" + cases.Count); }
            Inject(Reply("", PlayerGrowthOp.Changed, 12), true); Check(Busy(id, null), "push_cannot_bootstrap_growth_profile");
            _connectionGeneration++; Inject(initial); Check(Busy(id, null), "connection_fence"); _connectionGeneration--;
            _authenticationGeneration++; Inject(initial); Check(Busy(id, null), "authentication_fence"); _authenticationGeneration--;
            _playerGrowthEpoch++; Inject(initial); Check(Busy(id, null), "epoch_fence"); _playerGrowthEpoch--;
            await Apply(peer, initial);
            Check(_ui.PlayerGrowthCanUpgrade && _ui.PlayerGrowthActorText.Contains("实有潜能 123") && _ui.PlayerGrowthActorText.Contains("HP 77/100"), "actual_server_facts_enable_manual_growth");
            UpgradePlayerGrowth(); var upgrade = (await peer.Read(PlayerGrowthOp.Upgrade)).Json<PlayerGrowthRequest>(); var shown = _playerGrowthReply;
            UpgradePlayerGrowth(); Check(Busy(upgrade.RequestId, shown) && upgrade.ProfileGeneration == 7 && upgrade.Revision == 11 && upgrade.ActorRevision == 10 &&
                upgrade.LifecycleRevision == 11 && upgrade.CombatRevision == 11, "double_click_emits_one_fenced_upgrade");
            var keys = JsonNode.Parse(WireJson.Encode(upgrade))!.AsObject().Select(pair => pair.Key).Order().ToArray();
            Check(keys.SequenceEqual(new[] { "actorRevision", "combatRevision", "lifecycleRevision", "profileGeneration", "requestId", "revision", "version" }), "request_has_no_level_exp_cost_potential_stats_or_owner_input");
            var action = new ActionResult { RequestId = upgrade.RequestId, RequestOpcode = PlayerGrowthOp.Upgrade, Error = "synthetic" };
            foreach (string field in new[] { "version", "requestId", "requestOpcode", "success", "error" })
            { var json = JsonNode.Parse(WireJson.Encode(action))!.AsObject(); json.Remove(field); Raw(json.ToJsonString(), Op.Result); Check(Busy(upgrade.RequestId, shown), "missing_action_" + field); }
            await Apply(peer, Reply("", PlayerGrowthOp.Changed, 12, 11, true, saved: false), true);
            Check(_pendingPlayerGrowth?.Id == upgrade.RequestId && _pending.ContainsKey(upgrade.RequestId) && _ui.PlayerGrowthBusy && !_ui.PlayerGrowthCanUpgrade &&
                _ui.PlayerGrowthActorText.Contains("实际等级 87") && _ui.PlayerGrowthActorText.Contains("实有潜能 134"), "changed_shows_actual_arithmetic_without_acknowledging_or_reallocating");
            var partial = Reply(upgrade.RequestId, PlayerGrowthOp.Upgrade, 13, 11, true, 1, blocked: true, saved: false) with { Code = "synthetic_callback_interrupted" };
            await Apply(peer, partial);
            Check(_cachedBusinessState is { Level: 87, Saved: false } && _ui.PlayerGrowthActorText.Contains("已存经验 88752") &&
                _ui.PlayerGrowthActorText.Contains("HP 77/120") && _ui.PlayerGrowthEffectsText.Contains("state_destiny_attack_point_add = 74") &&
                _ui.PlayerGrowthResultText.Contains("升级未全部完成") && _ui.PlayerGrowthResultText.Contains("尚未确认") && !_ui.PlayerGrowthCanUpgrade,
                "partial_callback_displays_actual_level_potential_stats_and_unsaved_prefix");
            shown = _playerGrowthReply; Inject(partial); UpgradePlayerGrowth(); Check(ReferenceEquals(shown, _playerGrowthReply) && _pendingPlayerGrowth is null, "duplicate_reply_and_blocked_click_cannot_repeat_allocation");
            id = await Refresh(peer); string retired = id; id = await Refresh(peer); Inject(Reply(retired, PlayerGrowthOp.StateRequest, 14, 11, true, 2, true));
            Check(_pendingPlayerGrowth?.Id == id, "explicit_refresh_retires_old_epoch_without_resending_upgrade");
            var complete = Reply(id, PlayerGrowthOp.StateRequest, 14, 11, true, 2, true); await Apply(peer, complete);
            Check(_ui.PlayerGrowthActorText.Contains("下次经验门槛 554206680") && _ui.PlayerGrowthEffectsText.Contains("state_ignore_poison_damage = 100") &&
                _ui.PlayerGrowthEffectsText.Contains("Waiting") && _ui.PlayerGrowthResultText.Contains("来源脚本回调已完成") &&
                _ui.PlayerGrowthResultText.Contains("仍有未还原部分") && !_ui.PlayerGrowthCanUpgrade, "completed_source_scope_timer_and_original_gaps_are_separate");
            await Apply(peer, Reply("", PlayerGrowthOp.Changed, 15, 11, true, 2, true, timerComplete: true), true);
            Check(_ui.PlayerGrowthEffectsText.Contains("实际读书速度：0") && _ui.PlayerGrowthEffectsText.Contains("任务2499=1000") &&
                _ui.PlayerGrowthEffectsText.Contains("Completed") && _playerGrowthNeedsRefresh && !_ui.PlayerGrowthCanUpgrade, "timer_push_displays_actual_receipt_without_unlocking");
            id = await Refresh(peer); Inject(complete with { RequestId = id }); Check(_pendingPlayerGrowth?.Id == id, "stale_changed_floor_cannot_roll_back_timer_receipt");
            var timerDone = Reply(id, PlayerGrowthOp.StateRequest, 15, 11, true, 2, true, timerComplete: true); await Apply(peer, timerDone);
            ReturnFromPlayerGrowth(); var stateRequest = (await peer.Read(BusinessOp.StateRequest)).Json<EmptyRequest>();
            await peer.Send(BusinessOp.State, Actor(11, true) with { RequestId = stateRequest.RequestId }); await Until(() => !_pending.ContainsKey(stateRequest.RequestId)); await Events(peer);
            EnterWantedCombat(); await CloseBusiness(peer); combatRequest = (await peer.Read(WantedCombatOp.StateRequest)).Json<WantedCombatStateRequest>();
            var oldCombat = new WantedCombatReply { RequestId = combatRequest.RequestId, RequestOpcode = WantedCombatOp.StateRequest, CharacterId = 1, Generation = 1,
                Accepted = true, Saved = true, Snapshot = Combat(15) };
            _connection.Incoming.Enqueue(new(WantedCombatOp.Reply, WireJson.Encode(oldCombat))); _Process(0);
            Check(_pendingWantedCombat?.Id == combatRequest.RequestId && _wantedCombatReply is null, "reopen_combat_rejects_same_revision_pre_growth_stats");
            _connection.Incoming.Enqueue(new(WantedCombatOp.Reply, WireJson.Encode(oldCombat with { Snapshot = Combat(15, true, 2) }))); _Process(0);
            Check(_wantedCombatReply?.Snapshot?.Player is { Level: 87, Hp: 77 }, "fresh_combat_uses_actual_growth_profile");
            EnterPlayerGrowth(); id = (await peer.Read(PlayerGrowthOp.StateRequest)).Json<PlayerGrowthStateRequest>().RequestId;
            Inject(initial with { RequestId = id }); Check(_pendingPlayerGrowth?.Id == id, "growth_revision_floors_survive_page_navigation");
            await Apply(peer, timerDone with { RequestId = id });
            id = await Refresh(peer); _connection.Incoming.Enqueue(new(BusinessOp.State, WireJson.Encode(Actor(12, true)))); _Process(0); await Events(peer);
            Inject(timerDone with { RequestId = id }); string reconcile = (await peer.Read(PlayerGrowthOp.StateRequest)).Json<PlayerGrowthStateRequest>().RequestId;
            Check(_cachedBusinessState!.Revision == 12 && _pendingPlayerGrowth?.Id == reconcile && !_ui.PlayerGrowthCanUpgrade, "newer_actor_forces_read_reconciliation_without_repeat_upgrade");
            await Apply(peer, Reply(reconcile, PlayerGrowthOp.StateRequest, 16, 12, true, 2, true, timerComplete: true));
            id = await Refresh(peer); _connection.Incoming.Enqueue(new(BusinessOp.State, WireJson.Encode(Actor(13, true, generation: 2)))); _Process(0); await Events(peer);
            Inject(timerDone with { RequestId = id }); Check(!_inPlayerGrowth && _playerGrowthReply is null && _ui.Page == "business", "character_generation_retires_growth");
            EnterPlayerGrowth(); await CloseBusiness(peer); id = (await peer.Read(PlayerGrowthOp.StateRequest)).Json<PlayerGrowthStateRequest>().RequestId;
            Logout(); var logout = (await peer.Read(Op.Logout)).Json<EmptyRequest>(); Inject(timerDone with { RequestId = id });
            Check(!_inPlayerGrowth && _playerGrowthReply is null && _pendingPlayerGrowth is null && _ui.Page == "login", "logout_retires_late_growth_frames");
            await peer.Send(Op.Result, new ActionResult { RequestId = logout.RequestId, RequestOpcode = Op.Logout, Success = true }); await Until(() => !_logoutPending);
        }
        using (var peer = await Begin())
        {
            EnterPlayerGrowth(); await CloseBusiness(peer); string id = (await peer.Read(PlayerGrowthOp.StateRequest)).Json<PlayerGrowthStateRequest>().RequestId;
            var unknown = Reply(id, PlayerGrowthOp.StateRequest) with { Accepted = false, State = null, Lifecycle = null, Combat = null, Code = "growth_unknown" };
            await Apply(peer, unknown); Check(_pendingPlayerGrowth is null && !_ui.PlayerGrowthCanUpgrade && _ui.PlayerGrowthStateText.Contains("未知"), "legacy_missing_growth_profile_remains_unknown");
            id = await Refresh(peer); var noCombat = Reply(id, PlayerGrowthOp.StateRequest);
            noCombat = noCombat with { State = noCombat.State! with { Potential = null, UpgradeForbidden = null, CanUpgrade = false,
                Phase = "Unknown", Tasks = new Dictionary<int, long>(), ReadSpeed = null, Experience = 0, NextLevelExperience = 0 },
                Combat = noCombat.Combat! with { Player = null } };
            await Apply(peer, noCombat); Check(_pendingPlayerGrowth is null && !_ui.PlayerGrowthCanUpgrade && _ui.PlayerGrowthActorText.Contains("经验与下一门槛未知") &&
                _ui.PlayerGrowthActorText.Contains("派生属性未知"), "missing_combat_uses_unknown_exp_threshold_and_stats_without_zero_claim");
            id = await Refresh(peer); var contextUnknown = Reply(id, PlayerGrowthOp.StateRequest); contextUnknown = contextUnknown with { State = contextUnknown.State! with
                { Potential = null, UpgradeForbidden = null, CanUpgrade = false, Phase = "Unknown", Tasks = new Dictionary<int, long>(), ReadSpeed = null } };
            await Apply(peer, contextUnknown); Check(!_ui.PlayerGrowthCanUpgrade && _ui.PlayerGrowthActorText.Contains("实有潜能 未知") &&
                _ui.PlayerGrowthEffectsText.Contains("实际读书速度：未知"), "unknown_potential_and_source_context_are_not_zero_filled");
            id = await Refresh(peer); ConnectionLost("synthetic disconnect"); Inject(unknown with { RequestId = id });
            Check(!_authenticated && !_inPlayerGrowth && _pendingPlayerGrowth is null && _ui.Page == "login", "disconnect_retires_all_growth_envelopes");
        }
        using (var peer = await Begin())
        {
            EnterWantedCombat(); await CloseBusiness(peer); var request = (await peer.Read(WantedCombatOp.StateRequest)).Json<WantedCombatStateRequest>();
            var combat = new WantedCombatReply { RequestId = request.RequestId, RequestOpcode = WantedCombatOp.StateRequest, CharacterId = 1, Generation = 1,
                Accepted = true, Saved = true, Snapshot = Combat(10, targets: true) };
            _connection.Incoming.Enqueue(new(WantedCombatOp.Reply, WireJson.Encode(combat))); _Process(0);
            RequestWantedCombat(WantedCombatOp.Attack); var attack = (await peer.Read(WantedCombatOp.Attack)).Json<WantedCombatTargetRequest>();
            _connection.Incoming.Enqueue(new(WantedCombatOp.Changed, WireJson.Encode(combat with { RequestId = "", RequestOpcode = WantedCombatOp.Changed, Snapshot = Combat(11, true, 2) }))); _Process(0);
            Check(!_inWantedCombat && _pendingWantedCombat is null && !_pending.ContainsKey(attack.RequestId) && _wantedCombat.Phase == "hidden" &&
                !_wantedCombat.Replaying && _ui.Page == "business", "derived_profile_push_retires_inflight_attack_and_requires_fresh_entry");
            var stateRequest = (await peer.Read(BusinessOp.StateRequest)).Json<EmptyRequest>();
            await peer.Send(BusinessOp.State, Actor(11, true) with { RequestId = stateRequest.RequestId }); await Until(() => !_pending.ContainsKey(stateRequest.RequestId)); await Events(peer);
            _connection.Incoming.Enqueue(new(WantedCombatOp.Reply, WireJson.Encode(combat with { RequestId = attack.RequestId, RequestOpcode = WantedCombatOp.Attack }))); _Process(0);
            Check(_wantedCombatReply is null && _cachedBusinessState!.Level == 87, "retired_attack_cannot_restore_pre_growth_profile");
            ConnectionLost("synthetic completion");
        }
        Check(_ui.GetChildCount() == 0 && _wantedCombat.CreatedScenes == 0 && Jianxia2.Client.UI.SourceFonts.CachedFontCount == 0, "probe_has_no_original_assets_or_manual_input_claim");
        string report = JsonSerializer.Serialize(new { success = true, assertions = cases.Count, cases, originalUiRendered = false,
            mode = "synthetic-player-growth-controller-envelope-boundaries", transport = "production GameConnection scripted loopback TCP and explicit receive-queue race injection",
            limits = "No real-host/source upgrade, originalLevelUp parity, original assets, rendered gameplay or manual input claim." }, new JsonSerializerOptions { WriteIndented = true });
        string path = OS.GetEnvironment("PLAYER_GROWTH_QA_REPORT"); if (path.Length > 0) File.WriteAllText(path, report + "\n"); GD.Print(report);
    }
}

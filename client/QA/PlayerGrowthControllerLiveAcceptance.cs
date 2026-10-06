using Godot;
using Jianxia2.Shared;
using System.Security.Cryptography;
using System.Text.Json;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    internal async Task RunPlayerGrowthLiveAcceptance()
    {
        string configPath = OS.GetEnvironment("PLAYER_GROWTH_LIVE_CONFIG"), reportPath = OS.GetEnvironment("PLAYER_GROWTH_LIVE_REPORT");
        string username = "", password = "", mode = "exact", stage = "configuration", signalPath = "", capturesPath = OS.GetEnvironment("PLAYER_GROWTH_CAPTURE_DIRECTORY");
        bool eligible = false, sourceTravelVerified = false; long initialExperience = -1;
        uint characterId = 0; long expectedBefore = -1, expectedAfter = -1, expectedThreshold = -1; int assertions = 0, actions = 0;
        var observed = new List<WantedCombatReply>();
        void Observe(WantedCombatReply reply) { observed.Add(reply); if (observed.Count > 2048) observed.RemoveAt(0); }
        WantedCombatReplyObserved += Observe;
        var trace = new List<object>(); var captures = new List<object>(); var capturedClips = new HashSet<string>();
        Jianxia2.Client.QA.WantedCombatLiveHud? hud = null;
        void Check(bool ok, string name) { assertions++; if (!ok) throw new InvalidOperationException(name); GD.Print("PASS PLAYER_GROWTH_LIVE " + name); }
        async Task Until(Func<bool> condition, string failure, double seconds = 30)
        {
            var end = DateTime.UtcNow.AddSeconds(seconds);
            while (!condition()) { if (DateTime.UtcNow >= end) throw new TimeoutException(failure); await SampleReplay(); await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); }
            await SampleReplay();
        }
        void Trace(WantedCombatReply reply) => trace.Add(new { stage, reply.RequestOpcode, reply.CharacterId, reply.Generation,
            reply.Accepted, reply.Saved, reply.Code, reply.Snapshot,
            dialogue = reply.Dialogue is null ? null : new { reply.Dialogue.Title, options = reply.Dialogue.Options.Count }, reply.Events });
        void Report(bool success, string? error = null)
        {
            if (reportPath.Length == 0) return;
            string path = Path.GetFullPath(reportPath); Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllText(path, JsonSerializer.Serialize(new { success, assertions, actions, stage, mode, error, expectedBefore, expectedAfter, expectedThreshold,
                sourceTravelVerified, testHostArrivalUsed = eligible && mode != "warrant",
                rendering = WantedCombatRenderProbe, originalUiRendered = false, presentationContract = WantedCombatView.PresentationContract,
                diagnosticHud = hud is null ? null : Jianxia2.Client.QA.WantedCombatLiveHud.Contract,
                engine = Engine.GetVersionInfo()["string"].AsString(), trace, captures,
                transport = "production BusinessMain/GameConnection authenticated TCP to separately running real BusinessServer; no packet injection",
                limits = "Original UI remains unavailable. Target player1011 mapping and anchored layout are NEW. No original GS execution, original NPC model parity, GS coordinate transform, terrain, navigation or manual mouse acceptance." },
                new JsonSerializerOptions { WriteIndented = true }) + "\n");
        }
        async Task Capture(string clip)
        {
            if (!WantedCombatRenderProbe || capturedClips.Contains(clip) || capturesPath.Length == 0) return;
            await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
            using var pixels = GetViewport().GetTexture().GetImage();
            Check(!pixels.IsEmpty() && pixels.GetWidth() >= 800, "real_render_viewport_" + clip);
            var colors = new HashSet<uint>();
            // Exclude the diagnostic text panels: HUD pixels alone must never
            // satisfy the actual model-render acceptance criterion.
            for (int y = (int)(pixels.GetHeight() * .4); y < pixels.GetHeight() * .76; y += 4)
                for (int x = (int)(pixels.GetWidth() * .26); x < pixels.GetWidth() * .73; x += 4) colors.Add(pixels.GetPixel(x, y).ToRgba32());
            if (clip != "complete") Check(colors.Count > 32, "actual_model_pixels_" + clip);
            string filename = "player-growth-real-host-" + clip + ".png";
            Check(pixels.SavePng(Path.Combine(capturesPath, filename)) == Error.Ok, "render_capture_saved_" + clip);
            captures.Add(new { file = filename, clip, colors = colors.Count, frame = Engine.GetProcessFrames(),
                pixelSha256 = Convert.ToHexString(SHA256.HashData(pixels.GetData())).ToLowerInvariant(),
                actors = _wantedCombat.Targets.Select(pair => new { entityId = pair.Key.Id, entityGeneration = pair.Key.Generation,
                    pair.Value.CurrentClip, pair.Value.TrainingPlaybackPosition, pair.Value.ModelPath, pair.Value.SourceMeshCount }).ToArray(),
                playerClip = _wantedCombat.Player?.CurrentClip });
            capturedClips.Add(clip);
        }
        async Task SampleReplay()
        {
            hud?.Update(stage, _wantedCombatReply, _wantedLifecycleReply?.State);
            if (!WantedCombatRenderProbe || !_wantedCombat.IsReady) return;
            var actors = _wantedCombat.Targets.Values.ToList();
            if (_wantedCombat.Player is { } player) actors.Add(player);
            foreach (string clip in new[] { "attack", "hurt", "death" })
                if (actors.Any(actor => actor.CurrentClip == clip && actor.TrainingPlaybackPosition >= Math.Min(.35, actor.TrainingClipLength(clip) * .25))) await Capture(clip);
        }
        async Task Replay()
        {
            var end = DateTime.UtcNow.AddSeconds(180);
            while (_wantedCombat.Replaying)
            {
                if (DateTime.UtcNow >= end) throw new TimeoutException("real_host_cosmetic_replay_timeout");
                await SampleReplay(); await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
            }
        }
        async Task Login()
        {
            Authenticate(username, password, false); await Until(() => _authenticated && _ui.Page == "characters", "real_host_auth_timeout");
            Check(_ui.WantedProbeCharacters.Any(character => character.Id == characterId), "real_authenticated_account_owns_actor");
            OnRequest(Op.CharacterSelect, new CharacterSelectRequest { CharacterId = characterId });
            await Until(() => _selected == characterId && _cachedBusinessState?.CharacterId == characterId && _ui.Page == "business" && _pendingSelection is null && _pendingEvents is null, "real_host_select_timeout");
        }
        async Task Enter()
        {
            EnterWantedCombat(); await Until(() => _inWantedCombat && _pendingWantedCombat is null && _wantedCombatReply is not null, "real_host_combat_state_timeout");
            if (WantedCombatRenderProbe) await Until(() => _wantedCombat.IsReady || _wantedCombat.Phase == "failed", "real_model_load_timeout");
            Check(!WantedCombatRenderProbe || _wantedCombat.IsReady, "actual_model_load_succeeded_when_requested");
            Check(_wantedCombatReply!.Snapshot is not null && _wantedCombatReply.CharacterId == characterId && _wantedCombatReply.Generation == _cachedBusinessState!.Generation, "real_snapshot_binds_authenticated_actor");
            Trace(_wantedCombatReply);
        }
        async Task AcceptAndSignal()
        {
            EnterWantedLifecycle(); await Until(() => _inWantedLifecycle && _pendingWantedLifecycle is null && _wantedLifecycleReply?.State is not null, "real_lifecycle_state_timeout");
            RequestWantedLifecycle(WantedLifecycleOp.Open); await Until(() => _pendingWantedLifecycle is null && _wantedLifecycleReply?.RequestOpcode == WantedLifecycleOp.Open, "real_officer_open_timeout");
            var dialogue = _wantedLifecycleReply!.Dialogue ?? throw new InvalidDataException("real_officer_menu_missing");
            var option = dialogue.Options.FirstOrDefault(item => item.Available && item.Text == "好，既然已危机百姓安危我等练武之人岂能坐视不理！") ?? throw new InvalidDataException("real_officer_accept_choice_missing");
            ChooseWantedLifecycle(dialogue, option); await Until(() => _pendingWantedLifecycle is null && _wantedLifecycleReply?.RequestOpcode == WantedLifecycleOp.Choose, "real_officer_accept_timeout");
            Check(_wantedLifecycleReply!.ScriptSucceeded && _wantedLifecycleReply.Saved && _wantedLifecycleReply.State!.Tasks[1100] == 1 && _wantedLifecycleReply.State.Selection is not null, "original_officer_accepts_actual_task");
            var arrival = _wantedLifecycleReply!.State!.Selection!;
            if (mode == "warrant") { await SourceWarrantTravel(arrival); return; }
            long beforeArrivalRevision = _cachedBusinessState!.Revision;
            Check(signalPath.Length > 0, "host_only_arrival_signal_available"); File.WriteAllText(signalPath, "accepted\n");
            ReturnFromWantedLifecycle(); await Until(() => _ui.Page == "business" && !_pending.Values.Any(pending => pending.Opcode == BusinessOp.StateRequest) && _pendingEvents is null, "real_lifecycle_return_timeout");
            // Wait for the actual trusted host movement publication before
            // entering combat. A later map change correctly retires combat,
            // so racing the fixture signal is not a stable acceptance entry.
            await Until(() => _cachedBusinessState is { } actor && actor.GsMap == arrival.Map && actor.X == arrival.RawWorldX && actor.Y == arrival.RawWorldY &&
                actor.Revision > beforeArrivalRevision && _ui.Page == "business", "actual_source_arrival_actor_publication_timeout");
        }
        async Task SourceWarrantTravel(WantedLifecycleSelectionView selected)
        {
            stage = "grown-actor-uses-real-source-created-warrant";
            EnterWantedWarrant(); await Until(() => _inWantedWarrant && _pendingWantedWarrant is null && _wantedWarrantReply?.State is not null, "growth_warrant_state_timeout");
            Check(_wantedWarrantReply!.Actor is { Level: 87, GsMap: 100, FightState: 0, Saved: true } && _wantedWarrantReply.State!.CanUse,
                "grown_actor_with_explicit_known_vip_can_use_actual_warrant");
            var item = _wantedWarrantReply.Lifecycle!.InventoryItems.Single(i => i is { Genre: 2, Detail: 0, Particular: 338, Quantity: 1 });
            Check(_wantedWarrantReply.State!.HeldItemIndexes.Any(i => i.ToString(System.Globalization.CultureInfo.InvariantCulture) == item.Key), "growth_warrant_exact_owned_inventory_instance");
            UseWantedWarrant(item); var pendingUse = _pendingWantedWarrant; UseWantedWarrant(item);
            Check(pendingUse is not null && ReferenceEquals(pendingUse, _pendingWantedWarrant), "growth_double_warrant_use_sends_once");
            await Until(() => _pendingWantedWarrant is null && _wantedWarrantReply?.RequestOpcode == WantedWarrantOp.Use, "growth_warrant_use_timeout");
            var used = _wantedWarrantReply!;
            Check(used.Accepted && used.ScriptSucceeded && used.Saved && used.Dialogue is { Options.Count: 2 } &&
                !used.NewWorldApplied && !used.FightApplied && used.Actor is { Level: 87, GsMap: 100, FightState: 0 }, "real_growth_warrant_vip_menu_precedes_movement");
            var menu = used.Dialogue!; var travel = menu.Options.Single(o => o.Available && o.Text.Contains("传送"));
            ChooseWantedWarrant(menu, travel); var pendingTravel = _pendingWantedWarrant; ChooseWantedWarrant(menu, travel);
            Check(pendingTravel is not null && ReferenceEquals(pendingTravel, _pendingWantedWarrant), "growth_double_opaque_travel_sends_once");
            await Until(() => _pendingWantedWarrant is null && _wantedWarrantReply?.RequestOpcode == WantedWarrantOp.Choose, "growth_warrant_travel_timeout");
            var moved = _wantedWarrantReply!;
            Check(moved.Accepted && moved.ScriptSucceeded && moved.Saved && moved.NewWorldApplied && moved.FightApplied &&
                moved.Actor is { Level: 87, FightState: 1, Saved: true } && moved.Actor.GsMap == selected.Map &&
                moved.Actor.X == selected.RawWorldX + 3 && moved.Actor.Y == selected.RawWorldY + 3, "growth_real_source_newworld_then_fight_at_exact_destination");
            Check(_cachedBusinessState is { Level: 87, FightState: 1 } && _cachedBusinessState.GsMap == moved.Actor!.GsMap &&
                _cachedBusinessState.X == moved.Actor.X && _cachedBusinessState.Y == moved.Actor.Y && _cachedBusinessState.Revision >= moved.Actor.Revision,
                "actual_growth_warrant_updates_production_actor_cache");
            Check(_ui.WantedWarrantActorText.Contains(selected.Map.ToString()) && _ui.WantedWarrantResultText.Length > 0,
                "actual_growth_warrant_ui_shows_server_travel_result");
            sourceTravelVerified = true; trace.Add(new { stage, moved });
            ReturnFromWantedWarrant(); await Until(() => _ui.Page == "business" && !_pending.Values.Any(p => p.Opcode == BusinessOp.StateRequest) && _pendingEvents is null,
                "growth_warrant_return_before_real_combat_timeout");
        }
        try
        {
            Check(WantedEnvelopeProbeOnly && _ui.WantedEnvelopeProbeOnly, "original_ui_explicitly_suppressed");
            Check(configPath.Length > 0 && reportPath.Length > 0, "private_fixture_and_report_paths_present");
            using (var json = JsonDocument.Parse(File.ReadAllBytes(configPath)))
            {
                var root = json.RootElement; Check(root.GetProperty("host").GetString() == "127.0.0.1", "real_test_host_is_loopback");
                _port = root.GetProperty("port").GetInt32(); username = root.GetProperty("username").GetString() ?? "";
                password = root.GetProperty("password").GetString() ?? ""; characterId = root.GetProperty("characterId").GetUInt32();
                if (root.TryGetProperty("mode", out var value)) mode = value.GetString() ?? "";
                eligible = root.GetProperty("eligible").GetBoolean(); initialExperience = root.GetProperty("initialExperience").GetInt64();
                expectedBefore = root.GetProperty("expectedExperienceBefore").GetInt64();
                expectedAfter = root.GetProperty("expectedExperienceAfter").GetInt64();
                expectedThreshold = root.GetProperty("expectedNextLevelExperience").GetInt64();
                if (root.TryGetProperty("hostSignalPath", out value)) signalPath = value.GetString() ?? "";
                Check(expectedBefore is >= -1 and <= 2_000_000_000 && expectedAfter >= expectedBefore &&
                    expectedAfter <= 2_000_000_000 && expectedThreshold is > 0 and <= 2_000_000_000,
                    "private_expected_experience_contract_valid");
                Check(_port is > 0 and <= 65535 && username.Length > 0 && password.Length > 0 && characterId > 0 && mode is "exact" or "surplus" or "insufficient" or "forbidden" or "unknown" or "deferred-reserved" or "deferred-arithmetic" or "warrant", "private_fixture_fields_valid");
            }
            if (WantedCombatRenderProbe)
            {
                Check(DisplayServer.GetName() != "headless" && capturesPath.Length > 0, "actual_display_and_capture_destination_required");
                capturesPath = Path.GetFullPath(capturesPath); Directory.CreateDirectory(capturesPath);
                hud = new(); AddChild(hud);
                string recorderReady = OS.GetEnvironment("PLAYER_GROWTH_RECORD_READY");
                if (recorderReady.Length > 0)
                    await Until(() => File.Exists(recorderReady), "actual_window_recorder_start_timeout", 20);
            }
            stage = "login-select"; await Login();
            stage = "read-real-growth-eligibility"; EnterPlayerGrowth();
            await Until(() => _inPlayerGrowth && _pendingPlayerGrowth is null && _playerGrowthReply?.State is not null, "real_growth_state_timeout");
            Check(_playerGrowthReply!.State!.Level == 86 && _playerGrowthReply.State.Experience == initialExperience &&
                _playerGrowthReply.State.CanUpgrade == eligible && _ui.PlayerGrowthCanUpgrade == eligible,
                "real_growth_ui_follows_server_eligibility");
            Check(_playerGrowthReply.State.Potential == (mode == "unknown" ? null : 37), "unknown_potential_is_not_invented");
            if (!eligible)
            {
                var unchanged = _playerGrowthReply; UpgradePlayerGrowth();
                Check(_pendingPlayerGrowth is null && ReferenceEquals(unchanged, _playerGrowthReply), "disabled_growth_sends_no_mutation");
                ReturnFromPlayerGrowth(); await Until(() => _ui.Page == "business" && _pendingEvents is null, "growth_refusal_return_timeout");
                var retiredConnection = _connection; Logout(); await Until(() => !_authenticated && !_logoutPending && _ui.Page == "login", "growth_refusal_logout_timeout");
                Check(!ReferenceEquals(retiredConnection, _connection) && _playerGrowthReply is null, "growth_refusal_logout_retires_state");
                await Login(); EnterPlayerGrowth(); await Until(() => _pendingPlayerGrowth is null && _playerGrowthReply?.State is not null, "growth_refusal_relogin_timeout");
                Check(_playerGrowthReply!.State!.Level == 86 && _playerGrowthReply.State.Experience == initialExperience && !_ui.PlayerGrowthCanUpgrade,
                    "growth_refusal_relogin_preserves_actual_state");
                stage = "complete"; Report(true); GD.Print("PLAYER_GROWTH_LIVE_COMPLETE"); return;
            }
            stage = "actual-manual-growth"; UpgradePlayerGrowth(); var growthPending = _pendingPlayerGrowth;
            UpgradePlayerGrowth(); Check(growthPending is not null && ReferenceEquals(growthPending, _pendingPlayerGrowth), "double_growth_sends_one_request");
            Check(_ui.PlayerGrowthBusy && !_ui.PlayerGrowthCanUpgrade, "growth_pending_disables_action");
            if (mode.StartsWith("deferred-", StringComparison.Ordinal))
            {
                await Until(() => _pendingPlayerGrowth is null && _playerGrowthReply?.State is not null, "deferred_growth_failed_reply_timeout");
                Check(!_playerGrowthReply!.Saved && _playerGrowthReply.State!.Phase != "Completed", "real_growth_write_failure_is_visible");
                ReturnFromPlayerGrowth(); await Until(() => _ui.Page == "business" && !_pending.Values.Any(p => p.Opcode == BusinessOp.StateRequest) && _pendingEvents is null, "deferred_growth_page_exit_timeout");
                await Enter();
                Check(!_inPlayerGrowth && _inWantedCombat, "actual_client_leaves_growth_page_before_scheduler_resume");
                File.WriteAllText(signalPath, "resume-growth\n");
                await Until(() => _cachedBusinessState is { Level: 87, Saved: true } && !_inWantedCombat && _ui.Page == "business", "scheduler_push_updates_actual_off_page_client_timeout");
                Check(_wantedCombatReply is null && _pendingWantedCombat is null && _playerGrowthReply is null && !_wantedCombat.Replaying,
                    "actual_profile_push_retires_old_attack_and_replay_context_without_growth_read");
                await Until(() => !_pending.Values.Any(p => p.Opcode == BusinessOp.StateRequest) && _pendingEvents is null, "deferred_retirement_actor_refresh_timeout");
                await Enter();
                Check(_ui.WantedCombatStateText.Contains("实际等级 87") && _wantedCombatReply!.Snapshot!.Player!.Stats.AttackMinimum == 169,
                    "reentered_actual_combat_ui_has_new_stats_before_any_growth_read");
                ReturnFromWantedCombat(); await Until(() => _ui.Page == "business" && !_pending.Values.Any(p => p.Opcode == BusinessOp.StateRequest) && _pendingEvents is null, "deferred_combat_return_timeout");
                EnterPlayerGrowth(); await Until(() => _pendingPlayerGrowth is null && _playerGrowthReply?.State?.Phase == "Completed", "deferred_completed_growth_reload_timeout");
            }
            else await Until(() => _pendingPlayerGrowth is null && _playerGrowthReply?.State?.Phase == "Completed", "real_growth_commit_timeout");
            var grown = _playerGrowthReply!;
            Check((grown.Accepted || mode.StartsWith("deferred-", StringComparison.Ordinal)) && grown.Saved && grown.State is { Level: 87, Potential: 48, ArithmeticApplied: true, CallbackCompleted: true } &&
                grown.State.Experience == expectedBefore && grown.State.NextLevelExperience == 554206680 &&
                grown.Actor is { Level: 87 } && grown.Combat?.Player is { Level: 87, Hp: 1500, MaxHp: 1620 },
                "same_real_reply_has_exact_growth_arithmetic_and_preserved_hp");
            Check(grown.Combat!.Player!.Stats.AttackMinimum == 169 && grown.Combat.Player.Stats.AttackMaximumExclusive == 210 &&
                grown.State!.Effects.Any(e => e.Name == "state_destiny_attack_point_add" && e.Amount == 97) &&
                grown.State.Effects.Any(e => e.Name == "state_ignore_poison_damage" && e.Amount == 100), "real_effects_and_refreshed_attack_are_in_client");
            Check(_cachedBusinessState is { Level: 87 } && _cachedBusinessState.Revision == grown.State.ActorRevision &&
                _ui.PlayerGrowthStateText.Contains("87") && !_ui.PlayerGrowthCanUpgrade, "growth_refreshes_actor_cache_and_real_ui");
            var timerDeadline = DateTime.UtcNow.AddSeconds(10);
            while (_playerGrowthReply!.State!.Timer?.Phase != "Completed")
            {
                if (DateTime.UtcNow >= timerDeadline) throw new TimeoutException("real_growth_timer_timeout");
                await ToSignal(GetTree().CreateTimer(.15), SceneTreeTimer.SignalName.Timeout);
                RefreshPlayerGrowth(); await Until(() => _pendingPlayerGrowth is null, "real_growth_timer_refresh_timeout");
            }
            Check(_playerGrowthReply.State.ReadSpeed == 9999999 && _playerGrowthReply.State.Tasks[3510] == 23 &&
                _playerGrowthReply.State.Tasks[1538] == 0x01020300, "actual_lua_timer_zero_truthiness_and_task_read_only");
            trace.Add(new { stage, growth = _playerGrowthReply });
            ReturnFromPlayerGrowth(); await Until(() => _ui.Page == "business" && !_pending.Values.Any(p => p.Opcode == BusinessOp.StateRequest) && _pendingEvents is null, "real_growth_return_timeout");
            // The deferred-reservation case legitimately observed86 while the
            // write was blocked. This assertion window starts only after the
            // actual completed growth and all retained-context checks above.
            int postGrowthObservation = observed.Count;
            stage = mode == "warrant" ? "source-acceptance-and-actual-warrant-travel" : "source-acceptance-and-host-arrival"; await AcceptAndSignal();
            stage = "read-actual-world-entities"; await Enter();
            // The host fixture must finish its trusted arrival before exposing a
            // ready scene; this signal is local fixture coordination, not a move.
            if (_wantedCombatReply!.Snapshot!.Entities.Count == 0)
            {
                var end = DateTime.UtcNow.AddSeconds(30);
                while (_wantedCombatReply.Snapshot!.Entities.Count == 0)
                {
                    if (DateTime.UtcNow >= end) throw new TimeoutException("real_source_spawn_timeout");
                    await ToSignal(GetTree().CreateTimer(.1), SceneTreeTimer.SignalName.Timeout);
                    RequestWantedCombat(WantedCombatOp.StateRequest); await Until(() => _pendingWantedCombat is null, "real_source_spawn_refresh_timeout");
                }
            }
            var initial = _wantedCombatReply.Snapshot!; var main = initial.Entities.Single(entity => entity.Kind == "main");
            Check(initial.Player is { Level: 87, ExperiencePolicy: "source-ordinary-exp-v1" } &&
                initial.Player.Experience == expectedBefore && initial.Player.NextLevelExperience == expectedThreshold,
                "trusted_source_profile_has_exact_initial_exp_and_threshold");
            Check(_ui.WantedCombatStateText.Contains($"实际等级 87 · 已存经验 {expectedBefore}") &&
                _ui.WantedCombatStateText.Contains("已达经验门槛") == (expectedBefore >= expectedThreshold),
                "initial_production_ui_shows_actual_exp_and_readiness");
            Check(main.Status == "talk" && main.CanTalk && !main.CanAttack && main.Hp == main.MaxHp && initial.Player is { Hp: > 0 }, "real_source_spawn_starts_talk_with_known_actual_hp");
            Check(initial.Player!.Stats.MaxHp == initial.Player.MaxHp && main.Stats.MaxHp == main.MaxHp && initial.ConfigurationSha256.Length == 64, "actual_effective_profiles_and_configuration_bound");
            if (WantedCombatRenderProbe)
            {
                Check(_wantedCombat.Targets.ContainsKey((main.EntityId, main.EntityGeneration)) && _wantedCombat.Player is { SourceMeshCount: 4 }, "actual_server_entity_owns_original_four_part_model");
                Check(_wantedCombat.Targets.Values.All(actor => actor.ModelPath == TrainingAssets.Model && actor.SourceMeshCount == 4), "explicit_provisional_player1011_mapping_verified");
                await Capture("idle");
            }
            stage = "open-real-target-source-menu"; RequestWantedCombat(WantedCombatOp.OpenTarget);
            await Until(() => _pendingWantedCombat is null && _wantedCombatReply?.RequestOpcode == WantedCombatOp.OpenTarget, "real_target_open_timeout");
            Check(_wantedCombatReply!.Accepted && _wantedCombatReply.Saved && _wantedCombatReply.Dialogue is { Options.Count: > 0 }, "actual_source_target_menu_opened"); Trace(_wantedCombatReply);
            var menu = _wantedCombatReply.Dialogue!; var choice = menu.Options.First(option => option.Available);
            stage = "choose-real-source-branch"; ChooseWantedCombat(menu, choice); var pendingChoice = _pendingWantedCombat;
            ChooseWantedCombat(menu, choice); Check(pendingChoice is not null && ReferenceEquals(pendingChoice, _pendingWantedCombat), "double_source_choice_sends_one_request");
            await Until(() => _pendingWantedCombat is null && _wantedCombatReply?.RequestOpcode == WantedCombatOp.ChooseTarget, "real_target_choice_timeout");
            Check(_wantedCombatReply!.Accepted && _wantedCombatReply.Saved, "actual_source_target_choice_saved"); Trace(_wantedCombatReply);
            {
                Check(_wantedCombatReply.Snapshot!.Entities.Any(entity => entity.EntityId == main.EntityId && entity.Status == "fighting" && entity.CanAttack), "actual_source_fighting_transition_enables_attack");
                stage = "real-host-authoritative-attacks";
                while (_wantedCombatReply.Snapshot!.Entities.Any(entity => entity.Status == "fighting" && entity.Hp > 0))
                {
                    var readyDeadline = DateTime.UtcNow.AddSeconds(30);
                    while (!_wantedCombatReply.Snapshot.Entities.Any(entity => entity.CanAttack) && _wantedCombatReply.Snapshot.Entities.Any(entity => entity.Status == "fighting" && entity.Hp > 0))
                    {
                        if (DateTime.UtcNow >= readyDeadline) throw new TimeoutException("real_host_attack_readiness_timeout");
                        if (_wantedCombatReply.Snapshot.Player is not { Hp: > 0 }) throw new InvalidDataException("real_player_died_before_attack");
                        await ToSignal(GetTree().CreateTimer(.1), SceneTreeTimer.SignalName.Timeout);
                        RequestWantedCombat(WantedCombatOp.StateRequest); await Until(() => _pendingWantedCombat is null, "real_host_readiness_refresh_timeout");
                    }
                    if (!_wantedCombatReply.Snapshot.Entities.Any(entity => entity.Status == "fighting" && entity.Hp > 0)) break;
                    Check(actions++ < 100 && _wantedCombatReply.Snapshot.Player is { Hp: > 0 }, "bounded_actual_live_player_actions");
                    var target = _wantedCombatReply.Snapshot.Entities.Where(entity => entity.CanAttack).OrderBy(entity => entity.Kind == "main" ? 0 : 1).First();
                    SelectWantedCombatTarget(target.EntityId, target.EntityGeneration); RequestWantedCombat(WantedCombatOp.Attack);
                    var pending = _pendingWantedCombat; Check(pending is not null, "production_controller_sends_owned_attack");
                    RequestWantedCombat(WantedCombatOp.Attack); Check(ReferenceEquals(pending, _pendingWantedCombat), "double_attack_sends_one_request");
                    await Until(() => _pendingWantedCombat is null, "real_host_attack_timeout");
                    var resolved = observed.LastOrDefault(reply => reply.RequestId == pending!.Id && reply.RequestOpcode == WantedCombatOp.Attack);
                    if (resolved is null)
                    {
                        // A newer valid host push can retire the pending command.
                        // Reconcile actual state; never invent its acknowledgement.
                        Trace(_wantedCombatReply!);
                        RequestWantedCombat(WantedCombatOp.StateRequest);
                        await Until(() => _pendingWantedCombat is null, "real_host_interrupted_attack_refresh_timeout");
                        await SampleReplay(); continue;
                    }
                    if (!resolved.Accepted && resolved.Code is "wanted_attack_cooldown" or "wanted_combat_revision_stale")
                    {
                        Trace(resolved); RequestWantedCombat(WantedCombatOp.StateRequest);
                        await Until(() => _pendingWantedCombat is null, "real_host_retry_refresh_timeout");
                        await SampleReplay(); continue;
                    }
                    Check(resolved.Accepted && resolved.Saved && resolved.Snapshot!.CombatRevision > pending!.CombatRevision, "actual_attack_committed_with_new_revision");
                    Check(resolved.Events.Any(entry => entry.Kind is ("attack" or "miss") && entry.EntityId == target.EntityId && entry.EntityGeneration == target.EntityGeneration), "actual_attack_event_owns_selected_entity");
                    Check(ReferenceEquals(_wantedCombat.Snapshot, _wantedCombatReply!.Snapshot), "authoritative_snapshot_applied_before_replay"); Trace(resolved); await SampleReplay();
                }
                var terminalMain = _wantedCombatReply.Snapshot.Entities.Single(entity => entity.EntityId == main.EntityId && entity.EntityGeneration == main.EntityGeneration);
                Check(terminalMain.Status == "dead" && terminalMain.Hp == 0 && !terminalMain.CanAttack && !terminalMain.CanTalk, "real_main_death_tombstone_is_inactive");
                Check(_wantedCombatReply.Snapshot.Player is { Level: 87, ExperiencePolicy: "source-ordinary-exp-v1" } &&
                    _wantedCombatReply.Snapshot.Player.Experience == expectedAfter &&
                    _wantedCombatReply.Snapshot.Player.NextLevelExperience == expectedThreshold,
                    "actual_source_death_reward_crosses_or_gates_without_auto_level");
                Check(observed.Skip(postGrowthObservation).Where(reply => reply.Snapshot?.Player is not null).All(reply =>
                    reply.Snapshot!.Player!.Level == 87 && reply.Snapshot.Player.ExperiencePolicy == "source-ordinary-exp-v1"),
                    "all_live_combat_snapshots_preserve_real_upgraded_level");
                stage = "source-experience-confirmed-actual-level87-after-manual-growth";
                await Replay();
                if (WantedCombatRenderProbe)
                    Check(new[] { "idle", "attack", "hurt", "death" }.All(capturedClips.Contains), "all_original_clips_captured_from_actual_host_events");
            }
            var terminal = _wantedCombatReply.Snapshot!;
            stage = "refresh-committed-terminal"; RequestWantedCombat(WantedCombatOp.StateRequest);
            await Until(() => _pendingWantedCombat is null && _wantedCombatReply?.RequestOpcode == WantedCombatOp.StateRequest, "real_terminal_refresh_timeout");
            Check(_wantedCombatReply!.Saved && _wantedCombatReply.Snapshot!.CombatRevision == terminal.CombatRevision &&
                _wantedCombatReply.Snapshot.Entities.OrderBy(entity => entity.EntityId).Select(entity => (entity.EntityId, entity.EntityGeneration, entity.Hp, entity.Status)).SequenceEqual(terminal.Entities.OrderBy(entity => entity.EntityId).Select(entity => (entity.EntityId, entity.EntityGeneration, entity.Hp, entity.Status))), "refresh_preserves_actual_terminal_entities");
            Check(_wantedCombatReply.Snapshot.Player == terminal.Player, "refresh_preserves_exact_source_experience_profile");
            stage = "return-and-source-task-state"; ReturnFromWantedCombat();
            await Until(() => _ui.Page == "business" && !_pending.Values.Any(pending => pending.Opcode == BusinessOp.StateRequest) && _pendingEvents is null, "real_combat_return_timeout");
            Check(!_inWantedCombat && _wantedCombat.Targets.Count == 0 && _wantedCombat.CreatedScenes == _wantedCombat.ReleasedScenes, "return_retires_all_actual_models");
            EnterWantedLifecycle(); await Until(() => _pendingWantedLifecycle is null && _wantedLifecycleReply?.State is not null, "real_terminal_lifecycle_timeout");
            Check(_wantedLifecycleReply!.State!.Tasks[1100] == 2, "source_callback_owns_actual_terminal_task_state");
            {
                stage = "actual-officer-source-turn-in";
                var beforeReward = _wantedLifecycleReply.State;
                RequestWantedLifecycle(WantedLifecycleOp.Open);
                await Until(() => _pendingWantedLifecycle is null && _wantedLifecycleReply?.RequestOpcode == WantedLifecycleOp.Open, "actual_officer_reward_open_timeout");
                var officer = _wantedLifecycleReply!.Dialogue ?? throw new InvalidDataException("actual_officer_reward_menu_missing");
                var finish = officer.Options.FirstOrDefault(option => option.Available && option.Text == "我已经杀了") ?? throw new InvalidDataException("actual_officer_reward_choice_missing");
                ChooseWantedLifecycle(officer, finish); var pendingFinish = _pendingWantedLifecycle;
                ChooseWantedLifecycle(officer, finish); Check(pendingFinish is not null && ReferenceEquals(pendingFinish, _pendingWantedLifecycle), "double_turn_in_sends_one_source_choice");
                await Until(() => _pendingWantedLifecycle is null && _wantedLifecycleReply?.RequestOpcode == WantedLifecycleOp.Choose, "actual_officer_reward_timeout");
                var rewarded = _wantedLifecycleReply!.State!;
                Check(_wantedLifecycleReply.ScriptSucceeded && _wantedLifecycleReply.Saved && rewarded.Tasks[1100] == 0 && rewarded.Stage == "completed", "original_officer_turn_in_completes_real_task");
                Check(rewarded.InventoryItems.All(item => !(item.Genre == 2 && item.Detail == 0 && item.Particular == 338)), "original_turn_in_removes_actual_held_warrant");
                Check(rewarded.Cash == beforeReward.Cash + 20_000 && rewarded.Reputation == beforeReward.Reputation + 10,
                    "actual_source_reward_commits_exact_cash_and_reputation");
                Check(rewarded.InventoryItems.Count(item => item.Genre == 2 && item.Detail == 2 && item.Particular == 8 && item.Quantity == 1) == 1,
                    "actual_source_reward_item_exists_once");
                trace.Add(new { stage, rewarded, events = _wantedLifecycleReply.Events });
            }
            ReturnFromWantedLifecycle(); await Until(() => _ui.Page == "business" && !_pending.Values.Any(pending => pending.Opcode == BusinessOp.StateRequest) && _pendingEvents is null, "real_terminal_lifecycle_return_timeout");
            stage = "read-post-turn-in-combat-ledger"; await Enter();
            var rewardedPlayer = _wantedCombatReply!.Snapshot!.Player!;
            Check(rewardedPlayer.Level == 87 && rewardedPlayer.ExperiencePolicy == "source-ordinary-exp-v1" &&
                rewardedPlayer.Experience == expectedAfter && rewardedPlayer.NextLevelExperience == expectedThreshold,
                "exact_source_experience_and_actual_upgraded_level_after_turn_in");
            Check(_ui.WantedCombatStateText.Contains($"实际等级 87 · 已存经验 {expectedAfter}") &&
                _ui.WantedCombatStateText.Contains("手动成长需在成长页核对服务器资格"), "production_ui_shows_stored_exp_and_server_qualified_manual_growth");
            Check(_ui.WantedCombatStateText.Contains("已达经验门槛") == (expectedAfter >= expectedThreshold),
                "readiness_matches_actual_stored_experience_without_local_level_change");
            terminal = _wantedCombatReply.Snapshot;
            ReturnFromWantedCombat(); await Until(() => _ui.Page == "business" && !_pending.Values.Any(pending => pending.Opcode == BusinessOp.StateRequest) && _pendingEvents is null, "post_turn_in_return_timeout");
            stage = "logout-relogin"; var retired = _connection; Logout();
            await Until(() => !_authenticated && !_logoutPending && _ui.Page == "login", "real_logout_timeout");
            Check(!ReferenceEquals(retired, _connection) && _wantedCombatReply is null && _pendingWantedCombat is null, "logout_retires_combat_and_transport");
            await Login(); await Enter();
            Check(_wantedCombatReply!.Saved && _wantedCombatReply.Snapshot!.CombatRevision == terminal.CombatRevision &&
                _wantedCombatReply.Snapshot.Entities.All(entity => !entity.CanAttack && !entity.CanTalk), "relogin_reloads_saved_terminal_combat");
            Check(_wantedCombatReply.Snapshot.Player!.Experience == terminal.Player!.Experience && _wantedCombatReply.Snapshot.Player.Level == terminal.Player.Level, "relogin_preserves_actual_experience_ledger");
            Check(_ui.WantedCombatStateText.Contains($"实际等级 87 · 已存经验 {expectedAfter}") &&
                _ui.WantedCombatStateText.Contains("已达经验门槛") == (expectedAfter >= expectedThreshold),
                "relogin_preserves_exp_readiness_and_actual_level_display");
            Check(_ui.GetChildCount() == 0 && Jianxia2.Client.UI.SourceFonts.CachedFontCount == 0, "no_missing_original_ui_or_font_claim");
            ReturnFromWantedCombat(); await Until(() => _ui.Page == "business" && _pendingEvents is null, "post_reward_growth_return_timeout");
            EnterPlayerGrowth(); await Until(() => _pendingPlayerGrowth is null && _playerGrowthReply?.State is not null, "post_reward_growth_reload_timeout");
            Check(_playerGrowthReply!.State is { Level: 87, Potential: 48, CallbackCompleted: true, ReadSpeed: 9999999 } &&
                _playerGrowthReply.State.Experience == expectedAfter && _playerGrowthReply.Combat!.Player!.Stats.AttackMinimum == 169,
                "relogin_growth_page_contains_actual_next_reward_and_new_stats");
            trace.Add(new { stage = "relogin-growth", growth = _playerGrowthReply });
            stage = "complete"; await SampleReplay();
            if (WantedCombatRenderProbe)
            {
                await ToSignal(GetTree().CreateTimer(2), SceneTreeTimer.SignalName.Timeout);
                await Capture("complete");
            }
            Report(true); GD.Print("PLAYER_GROWTH_LIVE_COMPLETE");
        }
        catch (Exception error) { Report(false, error.GetType().Name + ": " + error.Message); throw; }
        finally { hud?.QueueFree(); WantedCombatReplyObserved -= Observe; username = password = ""; OS.SetEnvironment("PLAYER_GROWTH_LIVE_CONFIG", ""); }
    }
}

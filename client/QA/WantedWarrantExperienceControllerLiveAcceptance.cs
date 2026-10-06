using Godot;
using Jianxia2.Shared;
using System.Security.Cryptography;
using System.Text.Json;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    internal async Task RunWantedWarrantExperienceLiveAcceptance()
    {
        string configPath = OS.GetEnvironment("WANTED_WARRANT_EXPERIENCE_LIVE_CONFIG"), reportPath = OS.GetEnvironment("WANTED_WARRANT_EXPERIENCE_LIVE_REPORT");
        string username = "", password = "", mode = "vip", stage = "configuration", capturesPath = OS.GetEnvironment("WANTED_WARRANT_EXPERIENCE_CAPTURE_DIRECTORY");
        long expectedBefore = 0, expectedAfter = 0, expectedThreshold = 0; string experienceMode = "";
        uint characterId = 0; int assertions = 0, actions = 0; bool sourceTravelVerified = false;
        var observed = new List<WantedCombatReply>();
        void Observe(WantedCombatReply reply) { observed.Add(reply); if (observed.Count > 2048) observed.RemoveAt(0); }
        WantedCombatReplyObserved += Observe;
        var trace = new List<object>(); var captures = new List<object>(); var capturedClips = new HashSet<string>();
        Jianxia2.Client.QA.WantedCombatLiveHud? hud = null;
        void Check(bool ok, string name) { assertions++; if (!ok) throw new InvalidOperationException(name); GD.Print("PASS WANTED_WARRANT_EXPERIENCE_LIVE " + name); }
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
            File.WriteAllText(path, JsonSerializer.Serialize(new { success, assertions, actions, stage, mode, experienceMode, expectedBefore, expectedAfter, expectedThreshold, error, sourceTravelVerified, testHostArrivalUsed = false,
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
            string filename = "wanted-warrant-real-host-" + clip + ".png";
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
        async Task<bool> AcceptAndTravel()
        {
            EnterWantedLifecycle(); await Until(() => _inWantedLifecycle && _pendingWantedLifecycle is null && _wantedLifecycleReply?.State is not null, "real_lifecycle_state_timeout");
            Check(_wantedLifecycleReply!.State is { Stage: "idle", Selection: null, Timer500: null, Region600: null } &&
                _wantedLifecycleReply.State.Tasks[1100] == 0 && _wantedLifecycleReply.State.InventoryItems.Count == 0,
                "actual_fixture_starts_idle_without_held_warrant_or_target");
            RequestWantedLifecycle(WantedLifecycleOp.Open); await Until(() => _pendingWantedLifecycle is null && _wantedLifecycleReply?.RequestOpcode == WantedLifecycleOp.Open, "real_officer_open_timeout");
            var dialogue = _wantedLifecycleReply!.Dialogue ?? throw new InvalidDataException("real_officer_menu_missing");
            var option = dialogue.Options.FirstOrDefault(item => item.Available && item.Text == "好，既然已危机百姓安危我等练武之人岂能坐视不理！") ?? throw new InvalidDataException("real_officer_accept_choice_missing");
            ChooseWantedLifecycle(dialogue, option); await Until(() => _pendingWantedLifecycle is null && _wantedLifecycleReply?.RequestOpcode == WantedLifecycleOp.Choose, "real_officer_accept_timeout");
            Check(_wantedLifecycleReply!.ScriptSucceeded && _wantedLifecycleReply.Saved && _wantedLifecycleReply.State!.Tasks[1100] == 1 && _wantedLifecycleReply.State.Selection is not null, "original_officer_accepts_actual_task");
            var selected = _wantedLifecycleReply.State!.Selection!;
            stage = "use-actual-source-created-warrant";
            EnterWantedWarrant(); await Until(() => _inWantedWarrant && _pendingWantedWarrant is null && _wantedWarrantReply?.State is not null, "real_warrant_state_timeout");
            Check(_wantedWarrantReply!.Actor is { GsMap: 100, FightState: 0, Saved: true } && _wantedWarrantReply.State!.CanUse,
                "actual_initial_map_and_known_fight0_before_item_use");
            var item = _wantedWarrantReply.Lifecycle!.InventoryItems.Single(item => item is { Genre: 2, Detail: 0, Particular: 338, Quantity: 1 });
            Check(_wantedWarrantReply.State!.HeldItemIndexes.Any(index => index.ToString(System.Globalization.CultureInfo.InvariantCulture) == item.Key),
                "received_exact_inventory_key_is_owned_server_instance");
            UseWantedWarrant(item); var pendingUse = _pendingWantedWarrant;
            UseWantedWarrant(item); Check(pendingUse is not null && ReferenceEquals(pendingUse, _pendingWantedWarrant), "double_use_sends_one_owned_item_request");
            await Until(() => _pendingWantedWarrant is null && _wantedWarrantReply?.RequestOpcode == WantedWarrantOp.Use, "real_warrant_source_use_timeout");
            var used = _wantedWarrantReply!;
            Check(used.Saved && !used.NewWorldApplied && !used.FightApplied && used.Actor is { GsMap: 100, FightState: 0 }, "source_item_menu_does_not_move_actor");
            if (mode != "vip")
            {
                Check(mode == "unknown" ? !used.ScriptSucceeded && used.Dialogue is null && used.State!.VipStatus == "unknown" :
                    used.ScriptSucceeded && used.Dialogue is { Options.Count: 1 } && !used.Dialogue.Options[0].Text.Contains("传送"), "known_nonvip_or_unknown_gets_only_actual_source_outcome");
                trace.Add(new { stage, mode, used.ScriptSucceeded, used.Saved, used.Code, used.State, used.Actor, options = used.Dialogue?.Options.Count });
                ReturnFromWantedWarrant(); await Until(() => _ui.Page == "business" && _pendingEvents is null, "real_negative_warrant_return_timeout");
                await Enter(); Check(_wantedCombatReply!.Snapshot!.Entities.Count == 0, "ineligible_warrant_never_creates_a_placeholder_entity");
                ReturnFromWantedCombat(); await Until(() => _ui.Page == "business" && _pendingEvents is null, "real_negative_combat_return_timeout");
                Logout(); await Until(() => !_authenticated && !_logoutPending && _ui.Page == "login", "real_negative_logout_timeout");
                await Login(); EnterWantedWarrant(); await Until(() => _pendingWantedWarrant is null && _wantedWarrantReply?.State is not null, "real_negative_relogin_warrant_timeout");
                Check(_wantedWarrantReply!.Actor is { GsMap: 100, FightState: 0, Saved: true } && _wantedWarrantReply.State!.HeldItemIndexes.Count == 1,
                    "relogin_preserves_actual_unmoved_actor_and_unconsumed_warrant");
                return false;
            }
            Check(used.Accepted && used.ScriptSucceeded && used.Dialogue is { Options.Count: 2 }, "original_vip_item_menu_has_travel_and_close");
            var sourceMenu = used.Dialogue!;
            var travel = sourceMenu.Options.Single(option => option.Available && option.Text.Contains("传送"));
            stage = "choose-opaque-original-warrant-travel";
            ChooseWantedWarrant(sourceMenu, travel); var pendingTravel = _pendingWantedWarrant;
            ChooseWantedWarrant(sourceMenu, travel); Check(pendingTravel is not null && ReferenceEquals(pendingTravel, _pendingWantedWarrant), "double_travel_choice_sends_one_opaque_request");
            await Until(() => _pendingWantedWarrant is null && _wantedWarrantReply?.RequestOpcode == WantedWarrantOp.Choose, "real_warrant_source_travel_timeout");
            var moved = _wantedWarrantReply!;
            Check(moved.Accepted && moved.ScriptSucceeded && moved.Saved && moved.NewWorldApplied && moved.FightApplied,
                "real_source_newworld_then_fight1_committed");
            Check(moved.Actor is { Saved: true, FightState: 1 } && moved.Actor.GsMap == selected.Map && moved.Actor.X == selected.RawWorldX + 3 && moved.Actor.Y == selected.RawWorldY + 3,
                "actual_actor_at_source_row_plus3_and_fight1");
            Check(_cachedBusinessState!.GsMap == moved.Actor!.GsMap && _cachedBusinessState.X == moved.Actor.X && _cachedBusinessState.Y == moved.Actor.Y && _cachedBusinessState.FightState == 1 &&
                _cachedBusinessState.Revision >= moved.Actor.Revision, "production_actor_cache_does_not_restore_pretravel_state");
            Check(_ui.WantedWarrantActorText.Contains(selected.Map.ToString()) && _ui.WantedWarrantResultText.Length > 0,
                "production_warrant_view_shows_actual_server_position_and_result");
            trace.Add(new { stage, moved.Accepted, moved.ScriptSucceeded, moved.NewWorldApplied, moved.FightApplied, moved.Saved, moved.Code,
                moved.State, moved.Actor, selected, events = moved.Events });
            sourceTravelVerified = true;
            ViewWantedWarrantEncounter(); await Until(() => _inWantedCombat && _pendingWantedCombat is null && _wantedCombatReply?.Snapshot is not null, "actual_warrant_encounter_query_timeout");
            return true;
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
                experienceMode = root.GetProperty("experienceMode").GetString() ?? "";
                expectedBefore = root.GetProperty("expectedExperienceBefore").GetInt64();
                expectedAfter = root.GetProperty("expectedExperienceAfter").GetInt64();
                expectedThreshold = root.GetProperty("expectedNextLevelExperience").GetInt64();
                Check(expectedThreshold == 477764379 && (experienceMode == "exact86" && expectedBefore == 477675627 && expectedAfter == 477764379 ||
                    experienceMode == "capped" && expectedBefore == 1999999999 && expectedAfter == 2000000000), "explicit_composition_expected_facts");
                Check(_port is > 0 and <= 65535 && username.Length > 0 && password.Length > 0 && characterId > 0 && mode is "vip" or "nonvip" or "expired" or "unknown", "private_fixture_fields_valid");
            }
            if (WantedCombatRenderProbe)
            {
                Check(DisplayServer.GetName() != "headless" && capturesPath.Length > 0, "actual_display_and_capture_destination_required");
                capturesPath = Path.GetFullPath(capturesPath); Directory.CreateDirectory(capturesPath);
                hud = new(); AddChild(hud);
                string recorderReady = OS.GetEnvironment("WANTED_WARRANT_EXPERIENCE_RECORD_READY");
                if (recorderReady.Length > 0)
                    await Until(() => File.Exists(recorderReady), "actual_window_recorder_start_timeout", 20);
            }
            stage = "login-select"; await Login();
            stage = "source-acceptance-and-owned-warrant-travel";
            if (!await AcceptAndTravel()) { stage = "complete"; Report(true); return; }
            stage = "read-actual-world-entities"; await Enter();
            // Only the production source travel can produce a real arrival and target.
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
            var initial = _wantedCombatReply!.Snapshot!; var main = initial.Entities.Single(entity => entity.Kind == "main");
            Check(initial.Player is { Level: 86, ExperiencePolicy: "source-ordinary-exp-v1", MaxHp: 1500 } && initial.Player.Experience == expectedBefore && initial.Player.NextLevelExperience == expectedThreshold, "explicit_new_combat_player_profile_is_not_original_inferred_stats");
            Check(_ui.WantedCombatStateText.Contains($"实际等级 86 · 已存经验 {expectedBefore}") &&
                _ui.WantedCombatStateText.Contains("已达经验门槛") == (expectedBefore >= expectedThreshold), "production_view_initial_source_experience_readiness");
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
                stage = "replaying-confirmed-events-HP-is-current-server-state";
                await Replay();
                if (WantedCombatRenderProbe)
                    Check(new[] { "idle", "attack", "hurt", "death" }.All(capturedClips.Contains), "all_original_clips_captured_from_actual_host_events");
            }
            var terminal = _wantedCombatReply.Snapshot!;
            stage = "refresh-committed-terminal"; RequestWantedCombat(WantedCombatOp.StateRequest);
            await Until(() => _pendingWantedCombat is null && _wantedCombatReply?.RequestOpcode == WantedCombatOp.StateRequest, "real_terminal_refresh_timeout");
            Check(_wantedCombatReply!.Saved && _wantedCombatReply.Snapshot!.CombatRevision == terminal.CombatRevision &&
                _wantedCombatReply.Snapshot.Entities.OrderBy(entity => entity.EntityId).Select(entity => (entity.EntityId, entity.EntityGeneration, entity.Hp, entity.Status)).SequenceEqual(terminal.Entities.OrderBy(entity => entity.EntityId).Select(entity => (entity.EntityId, entity.EntityGeneration, entity.Hp, entity.Status))), "refresh_preserves_actual_terminal_entities");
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
            Check(_wantedCombatReply!.Snapshot!.Player!.Level == initial.Player.Level &&
                _wantedCombatReply.Snapshot.Player.Experience >= initial.Player.Experience &&
                _wantedCombatReply.Snapshot.Player.Experience == expectedAfter && _wantedCombatReply.Snapshot.Player.NextLevelExperience == expectedThreshold && _wantedCombatReply.Snapshot.Player.ExperiencePolicy == "source-ordinary-exp-v1", "actual_known_experience_ledger_and_unchanged_level");
            Check(_ui.WantedCombatStateText.Contains($"实际等级 86 · 已存经验 {expectedAfter}") &&
                _ui.WantedCombatStateText.Contains("已达经验门槛") == (expectedAfter >= expectedThreshold) &&
                _ui.WantedCombatStateText.Contains("手动成长需在成长页核对服务器资格；经验不会自动提升等级"), "production_view_final_readiness_and_no_implicit_levelup");
            Check(observed.Where(reply => reply.Accepted && reply.Snapshot?.Player is not null).All(reply => reply.Snapshot!.Player is { Level: 86, ExperiencePolicy: "source-ordinary-exp-v1" }),
                "every_accepted_live_combat_snapshot_keeps_actual_level_and_source_policy");
            terminal = _wantedCombatReply.Snapshot;
            ReturnFromWantedCombat(); await Until(() => _ui.Page == "business" && !_pending.Values.Any(pending => pending.Opcode == BusinessOp.StateRequest) && _pendingEvents is null, "post_turn_in_return_timeout");
            stage = "logout-relogin"; var retired = _connection; Logout();
            await Until(() => !_authenticated && !_logoutPending && _ui.Page == "login", "real_logout_timeout");
            Check(!ReferenceEquals(retired, _connection) && _wantedCombatReply is null && _pendingWantedCombat is null, "logout_retires_combat_and_transport");
            await Login(); await Enter();
            Check(_wantedCombatReply!.Saved && _wantedCombatReply.Snapshot!.CombatRevision == terminal.CombatRevision &&
                _wantedCombatReply.Snapshot.Entities.All(entity => !entity.CanAttack && !entity.CanTalk), "relogin_reloads_saved_terminal_combat");
            Check(_wantedCombatReply.Snapshot.Player!.Experience == terminal.Player!.Experience && _wantedCombatReply.Snapshot.Player.Level == terminal.Player.Level, "relogin_preserves_actual_experience_ledger");
            Check(_wantedCombatReply.Snapshot.Player.ExperiencePolicy == "source-ordinary-exp-v1" && _wantedCombatReply.Snapshot.Player.NextLevelExperience == expectedThreshold &&
                _ui.WantedCombatStateText.Contains($"实际等级 86 · 已存经验 {expectedAfter}"), "relogin_preserves_source_policy_and_production_display");
            Check(_ui.GetChildCount() == 0 && Jianxia2.Client.UI.SourceFonts.CachedFontCount == 0, "no_missing_original_ui_or_font_claim");
            stage = "complete"; await SampleReplay();
            if (WantedCombatRenderProbe)
            {
                await ToSignal(GetTree().CreateTimer(2), SceneTreeTimer.SignalName.Timeout);
                await Capture("complete");
            }
            Report(true); GD.Print("WANTED_WARRANT_EXPERIENCE_LIVE_COMPLETE");
        }
        catch (Exception error) { Report(false, error.GetType().Name); throw; }
        finally { hud?.QueueFree(); WantedCombatReplyObserved -= Observe; username = password = ""; OS.SetEnvironment("WANTED_WARRANT_EXPERIENCE_LIVE_CONFIG", ""); }
    }
}

using Godot;
using Jianxia2.Shared;
using System.Text.Json;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    internal async Task RunWantedLifecycleLiveAcceptance()
    {
        string configPath = OS.GetEnvironment("WANTED_LIFECYCLE_LIVE_CONFIG"), reportPath = OS.GetEnvironment("WANTED_LIFECYCLE_LIVE_REPORT");
        string username = "", password = "", stage = "configuration", mode = "", hostSignalPath = "";
        uint characterId = 0; int assertions = 0; List<object> trace = [];
        void Check(bool value, string name) { assertions++; if (!value) throw new InvalidOperationException(name); GD.Print("PASS WANTED_LIFECYCLE_LIVE " + name); }
        async Task Until(Func<bool> condition, string failure)
        {
            var deadline = DateTime.UtcNow.AddSeconds(25);
            while (!condition()) { if (DateTime.UtcNow >= deadline) throw new TimeoutException(failure); await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); }
        }
        void Trace(WantedLifecycleReply reply) => trace.Add(new { stage, reply.RequestOpcode, reply.ScriptSucceeded, reply.Saved, reply.Code,
            reply.CharacterId, reply.Generation, reply.ProfileGeneration, reply.Revision, reply.State, reply.Dialogue,
            events = reply.Events.Select(entry => new { entry.Sequence, entry.Kind, entry.TaskId, entry.Value }).ToArray() });
        void Report(bool success, string? error = null)
        {
            if (reportPath.Length == 0) return;
            string full = Path.GetFullPath(reportPath); Directory.CreateDirectory(Path.GetDirectoryName(full)!);
            File.WriteAllText(full, JsonSerializer.Serialize(new { success, assertions, stage, mode, error,
                presentation = "headless production lifecycle controller", uiRendered = false, sourceAssetsTested = false,
                engine = Engine.GetVersionInfo()["string"].AsString(), trace,
                transport = "production BusinessMain and GameConnection TCP to real separately running BusinessServer; no packet injection",
                clock = "host-owned TimeProvider; client requests contain no clock or timing control; 1800 seconds wall-clock is a NEW policy",
                limits = "No original GS execution, genuine UI/art/fonts/model rendering, screenshots, mouse, target NPC creation, movement, combat, kill or drop acceptance." },
                new JsonSerializerOptions { WriteIndented = true }) + "\n");
        }
        async Task Login()
        {
            Authenticate(username, password, false); await Until(() => _authenticated && _ui.Page == "characters", "lifecycle_live_auth_timeout");
            Check(_ui.WantedProbeCharacters.Any(character => character.Id == characterId), "real_account_owns_selected_character");
            OnRequest(Op.CharacterSelect, new CharacterSelectRequest { CharacterId = characterId });
            await Until(() => _selected == characterId && _cachedBusinessState?.CharacterId == characterId && _ui.Page == "business" &&
                _pendingSelection is null && _pendingEvents is null, "lifecycle_live_selection_timeout");
            Check(_cachedBusinessState!.Generation > 0 && _cachedBusinessState.Saved, "real_actor_generation_and_business_state");
        }
        async Task EnterOfficer()
        {
            EnterWantedLifecycle(); await Until(() => _inWantedLifecycle && _pendingWantedLifecycle is null && _wantedLifecycleReply is not null, "lifecycle_live_profile_timeout");
            Check(_wantedLifecycleReply!.CharacterId == characterId && _wantedLifecycleReply.Generation == _cachedBusinessState!.Generation && _wantedLifecycleReply.State is not null,
                "real_profile_bound_to_authenticated_actor_generation"); Trace(_wantedLifecycleReply);
        }
        async Task OpenOfficer()
        {
            RequestWantedLifecycle(WantedLifecycleOp.Open);
            await Until(() => _pendingWantedLifecycle is null && _wantedLifecycleReply?.RequestOpcode == WantedLifecycleOp.Open, "lifecycle_live_open_timeout");
            Check(_wantedLifecycleReply!.ScriptSucceeded && _wantedLifecycleReply.Saved && _wantedLifecycleReply.Dialogue is not null, "real_officer_source_menu_executed_and_saved");
            Trace(_wantedLifecycleReply);
        }
        async Task Choose(Func<BusinessOption, bool> predicate)
        {
            var dialogue = _wantedLifecycleReply!.Dialogue ?? throw new InvalidDataException("lifecycle_live_dialogue_missing");
            var option = dialogue.Options.FirstOrDefault(item => item.Available && predicate(item)) ?? throw new InvalidDataException("lifecycle_live_source_option_missing");
            ChooseWantedLifecycle(dialogue, option); var pending = _pendingWantedLifecycle;
            ChooseWantedLifecycle(dialogue, option);
            Check(pending is not null && ReferenceEquals(pending, _pendingWantedLifecycle), "double_click_sends_one_owned_opaque_choice");
            await Until(() => _pendingWantedLifecycle is null && _wantedLifecycleReply?.RequestOpcode == WantedLifecycleOp.Choose, "lifecycle_live_choose_timeout");
            Check(_wantedLifecycleReply!.ScriptSucceeded && _wantedLifecycleReply.Saved, "real_source_choice_executed_and_saved"); Trace(_wantedLifecycleReply);
        }
        void Terminal(WantedLifecycleStateView state, WantedLifecycleStateView accepted)
        {
            Check(state.ProfileGeneration == accepted.ProfileGeneration && state.Revision > accepted.Revision && state.Tasks[1100] == 0 && state.Tasks[1107] == 0,
                "terminal_profile_resets_actual_tasks_and_advances_revision");
            Check(state.InventoryItems.All(item => !(item.Genre == 2 && item.Detail == 0 && item.Particular == 338)), "actual_held_warrant_removed");
            Check(state.Cash == accepted.Cash && state.Reputation == Math.Max(0, accepted.Reputation - 2), "no_fee_or_cash_reward_and_actual_reputation_penalty");
            Check(state.PendingEntry == "" && state.Timer500?.State is "fired" or "cancelled" && state.Region600?.State == "cancelled", "timer_and_region_resources_retired");
            Check(state.Stage == (mode == "expiry" ? "expired" : "cancelled"), "terminal_stage_matches_actual_source_operation");
        }
        try
        {
            Check(WantedEnvelopeProbeOnly && _ui.WantedEnvelopeProbeOnly, "explicit_presentation_suppression");
            Check(configPath.Length > 0 && reportPath.Length > 0, "private_configuration_and_report_paths_present");
            using (var config = JsonDocument.Parse(File.ReadAllBytes(configPath)))
            {
                var root = config.RootElement; Check(root.GetProperty("host").GetString() == "127.0.0.1", "fixture_transport_loopback_only");
                _port = root.GetProperty("port").GetInt32(); username = root.GetProperty("username").GetString() ?? "";
                password = root.GetProperty("password").GetString() ?? ""; characterId = root.GetProperty("characterId").GetUInt32();
                mode = root.GetProperty("mode").GetString() ?? "";
                if (root.TryGetProperty("hostSignalPath", out var signal)) hostSignalPath = signal.GetString() ?? "";
                Check(_port is > 0 and <= 65535 && username.Length > 0 && password.Length > 0 && characterId > 0 && mode is "cancel" or "expiry", "private_fixture_fields_valid");
            }
            stage = "login-and-select"; await Login(); var initialCash = _cachedBusinessState!.Cash;
            stage = "read-officer-profile"; await EnterOfficer(); var initial = _wantedLifecycleReply!.State!;
            Check(initial.Tasks[1100] == 0 && initial.Selection is null && initial.Timer500 is null && initial.Region600 is null &&
                initial.InventoryItems.All(item => !(item.Genre == 2 && item.Detail == 0 && item.Particular == 338)), "known_initial_profile_has_no_fabricated_assignment_or_warrant");
            Check(initial.Cash == initialCash, "canonical_profile_and_business_actor_share_actual_wallet");
            stage = "open-source-officer-menu"; await OpenOfficer();
            Check(_wantedLifecycleReply!.Dialogue!.Title.Contains("捕头") && _wantedLifecycleReply.Dialogue.Options.Count >= 1 &&
                _ui.WantedLifecycleSpeaker == "捕头", "source_text_and_explicit_officer_speaker");
            stage = "accept-original-source-task"; await Choose(option => option.Text == "好，既然已危机百姓安危我等练武之人岂能坐视不理！");
            var accepted = _wantedLifecycleReply!.State!;
            Check(accepted.Tasks[1100] == 1 && accepted.Selection is not null && accepted.Stage == "waiting-arrival" && accepted.PendingEntry == "", "actual_acceptance_selected_target_without_creating_npc");
            Check(accepted.Selection!.TargetName.Length > 0 && accepted.Selection.Map > 0 && accepted.Selection.RawWorldX != 0 && accepted.Selection.RawWorldY != 0 &&
                _ui.WantedLifecycleSelectionText.Contains(accepted.Selection.TargetName) && _ui.WantedLifecycleSelectionText.Contains("目标待创建"), "selected_name_map_and_coordinates_are_server_owned_and_pending");
            Check(accepted.InventoryItems.Count(item => item.Genre == 2 && item.Detail == 0 && item.Particular == 338 && item.Quantity == 1) == 1,
                "acceptance_created_one_actual_held_warrant");
            Check(accepted.Timer500 is { State: "running", StartedAtUtc: not null, DeadlineUtc: not null } &&
                (accepted.Timer500.DeadlineUtc.Value - accepted.Timer500.StartedAtUtc.Value).TotalSeconds == 1800 && accepted.Region600?.State == "registered",
                "host_owns_registered_region_and_new_1800_second_timer");
            Check(accepted.Cash == initial.Cash && accepted.Reputation == initial.Reputation, "acceptance_has_no_fee_or_reward");
            if (mode == "expiry")
            {
                stage = "wait-server-clock-expiry"; Check(hostSignalPath.Length > 0, "host_only_clock_fixture_signal_available");
                File.WriteAllText(hostSignalPath, "accepted\n");
                await Until(() => _wantedLifecycleReply?.RequestOpcode == WantedLifecycleOp.Changed && _wantedLifecycleReply.State?.Stage == "expired", "lifecycle_live_server_expiry_push_timeout");
                Check(_wantedLifecycleReply!.RequestId == "" && _wantedLifecycleReply.Saved && _wantedLifecycleReply.ScriptSucceeded, "real_automatic_expiry_is_unsolicited_saved_server_push");
                Trace(_wantedLifecycleReply);
            }
            else
            {
                stage = "open-cancel-menu"; await OpenOfficer(); await Choose(option => option.Text == "我不杀了");
                Check(_wantedLifecycleReply!.State!.Tasks[1100] == 1, "source_cancel_confirmation_does_not_cancel_early");
                stage = "confirm-original-source-cancel"; await Choose(option => option.Text.Contains("我就不杀"));
            }
            var terminal = _wantedLifecycleReply!.State!; Terminal(terminal, accepted);
            stage = "refresh-committed-profile"; RequestWantedLifecycle(WantedLifecycleOp.StateRequest);
            await Until(() => _pendingWantedLifecycle is null && _wantedLifecycleReply?.RequestOpcode == WantedLifecycleOp.StateRequest, "lifecycle_live_refresh_timeout");
            Check(_wantedLifecycleReply!.Saved && _wantedLifecycleReply.State!.Revision == terminal.Revision, "refresh_preserves_committed_terminal_revision");
            Terminal(_wantedLifecycleReply.State!, accepted); Trace(_wantedLifecycleReply);
            stage = "return-business"; ReturnFromWantedLifecycle();
            await Until(() => _ui.Page == "business" && !_pending.Values.Any(request => request.Opcode == BusinessOp.StateRequest) && _pendingEvents is null, "lifecycle_live_return_timeout");
            Check(_cachedBusinessState!.Cash == terminal.Cash && !_inWantedLifecycle, "business_wallet_remains_canonical_after_return");
            stage = "logout"; var retired = _connection; Logout();
            await Until(() => !_logoutPending && !_authenticated && _ui.Page == "login", "lifecycle_live_logout_timeout");
            Check(_wantedLifecycleReply is null && _pendingWantedLifecycle is null && !ReferenceEquals(retired, _connection), "logout_retires_lifecycle_and_transport");
            stage = "relogin-reload"; await Login(); await EnterOfficer();
            Check(_wantedLifecycleReply!.Saved && _wantedLifecycleReply.State!.Revision == terminal.Revision, "relogin_reloads_saved_terminal_revision");
            Terminal(_wantedLifecycleReply.State!, accepted);
            Check(_ui.GetChildCount() == 0 && Jianxia2.Client.UI.SourceFonts.CachedFontCount == 0 && _station.CreatedScenes == 0 && _training.CreatedScenes == 0,
                "no_original_ui_font_or_substitute_model_loaded");
            stage = "complete"; Report(true); GD.Print("WANTED_LIFECYCLE_LIVE_COMPLETE");
        }
        catch (Exception error) { Report(false, error.GetType().Name + ": " + error.Message); throw; }
        finally { username = password = ""; OS.SetEnvironment("WANTED_LIFECYCLE_LIVE_CONFIG", ""); }
    }
}

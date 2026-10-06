using Godot;
using Jianxia2.Shared;
using System.Text.Json;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    internal async Task RunWantedTurnInLiveAcceptance()
    {
        string configPath = OS.GetEnvironment("WANTED_TURNIN_LIVE_CONFIG"), reportPath = OS.GetEnvironment("WANTED_TURNIN_LIVE_REPORT");
        string username = "", password = "", stage = "configuration"; uint characterId = 0; int assertions = 0;
        List<object> trace = [];
        void Check(bool value, string name) { assertions++; if (!value) throw new InvalidOperationException(name); GD.Print("PASS WANTED_TURNIN_LIVE " + name); }
        async Task Until(Func<bool> condition, string failure)
        {
            var deadline = DateTime.UtcNow.AddSeconds(20);
            while (!condition()) { if (DateTime.UtcNow >= deadline) throw new TimeoutException(failure); await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); }
        }
        void Trace(WantedTurnInReply reply)
        {
            var state = reply.State;
            trace.Add(new { stage, reply.RequestOpcode, reply.ScriptSucceeded, reply.Saved, reply.Code, reply.CharacterId, reply.Generation,
                state = state is null ? null : new { state.AssignmentRevision, state.Revision, state.Cash, state.Reputation, state.Tasks,
                    state.CanFinish, state.AvailabilityCode, state.InventoryItems, state.FreeCells, state.CurrentWeight, state.MaxWeight, state.PendingEntry },
                events = reply.Events.Select(item => new { item.Sequence, item.Kind, item.TaskId, item.Value }).ToArray() });
        }
        void Report(bool success, string? error = null)
        {
            if (reportPath.Length == 0) return;
            string full = Path.GetFullPath(reportPath); Directory.CreateDirectory(Path.GetDirectoryName(full)!);
            File.WriteAllText(full, JsonSerializer.Serialize(new { success, assertions, stage, error,
                mode = "real-server-headless-production-turnin-controller", uiRendered = false, sourceAssetsTested = false,
                engine = Engine.GetVersionInfo()["string"].AsString(), trace,
                transport = "production BusinessMain and GameConnection over TCP to separately running real BusinessServer; no packet injection",
                fixture = "trusted stopped-server import; explicit known-nil script variables and fixed test clock 2026-10-06T04:00:00Z; test host alone owns source draws",
                limits = "NEW logical officer handoff; no map NPC binding, radius, original GS execution, original UI/art/fonts/models, screenshots, mouse, combat, kill or drop validation." },
                new JsonSerializerOptions { WriteIndented = true }) + "\n");
        }
        async Task Login()
        {
            Authenticate(username, password, false);
            await Until(() => _authenticated && _ui.Page == "characters", "turnin_live_auth_timeout");
            Check(_ui.WantedProbeCharacters.Any(character => character.Id == characterId), "real_authenticated_account_owns_character");
            OnRequest(Op.CharacterSelect, new CharacterSelectRequest { CharacterId = characterId });
            await Until(() => _selected == characterId && _cachedBusinessState?.CharacterId == characterId && _ui.Page == "business" &&
                _pendingSelection is null && _pendingEvents is null, "turnin_live_selection_timeout");
            Check(_cachedBusinessState!.Generation > 0 && _cachedBusinessState.Saved, "real_actor_generation_and_saved_business_state");
        }
        async Task EnterTarget()
        {
            EnterWanted(); await Until(() => _inWanted && _pendingWanted is null && _wantedReply is not null, "turnin_live_target_state_timeout");
            Check(_wantedReply!.State is not null && _wantedReply.Saved, "real_trusted_assignment_loaded");
        }
        async Task EnterOfficer()
        {
            EnterWantedTurnIn(); await Until(() => _inWantedTurnIn && _pendingWantedTurnIn is null && _wantedTurnInReply is not null, "turnin_live_profile_timeout");
            Check(_wantedTurnInReply!.CharacterId == characterId && _wantedTurnInReply.Generation == _cachedBusinessState!.Generation && _wantedTurnInReply.State is not null,
                "real_officer_profile_binds_owned_actor_generation"); Trace(_wantedTurnInReply);
        }
        void CheckFinished(WantedTurnInStateView state)
        {
            Check(state.Cash == 1254567 && state.Reputation == 17, "real_cash_20000_and_reputation10_rewards");
            Check(state.Tasks[1100] == 0 && state.Tasks[1108] == 66817537 && state.Tasks[1115] == 229 && state.Tasks[0] == 0 && state.Tasks[1110] == 86,
                "real_finish_resets_state_updates_packed_daily_and_checksum_without_exp");
            Check(state.InventoryItems.Count == 1 && state.InventoryItems[0] is { Genre: 2, Detail: 2, Particular: 8, Quantity: 1 } &&
                state.InventoryItems.All(item => !(item.Genre == 2 && item.Detail == 0 && item.Particular == 338)), "real_held_warrant_removed_and_meteoric_iron_added_once");
            Check(state.FreeCells == 3 && state.CurrentWeight == 0 && state.MaxWeight == 101 && state.PendingEntry == "" && !state.CanFinish,
                "real_inventory_placement_capacity_weight_and_terminal_entry");
        }
        try
        {
            Check(WantedEnvelopeProbeOnly && _ui.WantedEnvelopeProbeOnly, "explicit_qa_presentation_suppression");
            Check(configPath.Length > 0 && reportPath.Length > 0, "private_configuration_and_report_paths_present");
            using (var config = JsonDocument.Parse(File.ReadAllBytes(configPath)))
            {
                var root = config.RootElement; Check(root.GetProperty("host").GetString() == "127.0.0.1", "fixture_transport_loopback_only");
                _port = root.GetProperty("port").GetInt32(); username = root.GetProperty("username").GetString() ?? "";
                password = root.GetProperty("password").GetString() ?? ""; characterId = root.GetProperty("characterId").GetUInt32();
                Check(_port is > 0 and <= 65535 && username.Length > 0 && password.Length > 0 && characterId > 0, "private_fixture_fields_valid");
            }
            stage = "login-and-select"; await Login(); Check(_cachedBusinessState!.Cash == 1234567, "initial_real_business_cash");
            stage = "read-target"; await EnterTarget(); var target = _wantedReply!.State!;
            Check(target.Tasks[1100] == 1 && target.Target.Active && target.CanOpen, "original_target_starts_active");
            stage = "source-dialogue"; RequestWanted(WantedOp.Open);
            await Until(() => _pendingWanted is null && _wantedReply?.RequestOpcode == WantedOp.Open, "turnin_live_open_timeout");
            var dialogue = _wantedReply!.Dialogue!; Check(dialogue.Options.Any(option => option.Available), "real_source_supplies_available_opaque_choice");
            ChooseWanted(dialogue, dialogue.Options.First(option => option.Available));
            await Until(() => _pendingWanted is null && _wantedReply?.RequestOpcode == WantedOp.Choose, "turnin_live_choice_timeout");
            var surrendered = _wantedReply!;
            Check(surrendered.ScriptSucceeded && surrendered.Saved && surrendered.State!.Tasks[1100] == 2 && !surrendered.State.Target.Active &&
                surrendered.State.Target.ScriptBinding == "" && surrendered.State.Target.LifetimeSeconds == 0 && !surrendered.State.Timer500Active,
                "real_source_surrender_closes_logical_target_before_turnin");
            Check(surrendered.Events.Any(entry => entry.Kind == "Random" && entry.Value == 91), "test_host_owns_surrender_draw_at_original_source_call");
            stage = "read-officer-profile"; await EnterOfficer(); var initial = _wantedTurnInReply!.State!;
            Check(initial.CanFinish && initial.Cash == 1234567 && initial.Reputation == 7 && initial.Tasks[1100] == 2 && initial.Tasks[0] == 0 && initial.Tasks[1110] == 86 &&
                initial.Tasks[1108] == 261005L * 256 + 19 && initial.Tasks[1115] == 0, "trusted_officer_profile_has_actual_known_task_and_reward_inputs");
            Check(initial.InventoryItems.Count == 1 && initial.InventoryItems[0] is { Genre: 2, Detail: 0, Particular: 338, Quantity: 1 } &&
                initial.FreeCells == 3 && initial.CurrentWeight == 1 && initial.MaxWeight == 101, "trusted_profile_contains_real_held_warrant_and_inventory_capacity");
            stage = "finish-source-turnin"; RequestWantedTurnIn(WantedTurnInOp.Finish);
            var pending = _pendingWantedTurnIn; RequestWantedTurnIn(WantedTurnInOp.Finish);
            Check(pending is not null && ReferenceEquals(pending, _pendingWantedTurnIn), "production_double_click_sends_one_finish");
            await Until(() => _pendingWantedTurnIn is null && _wantedTurnInReply?.RequestOpcode == WantedTurnInOp.Finish, "turnin_live_finish_timeout");
            var finished = _wantedTurnInReply!; Trace(finished); var final = finished.State!;
            Check(finished.ScriptSucceeded && finished.Saved && final.Revision > initial.Revision && final.AssignmentRevision > initial.AssignmentRevision,
                "real_finish_source_executed_and_both_revisions_saved"); CheckFinished(final);
            Check(finished.Events.Count > 0 && _ui.WantedTurnInStateText.Contains("现金 1254567") && _ui.WantedTurnInInventoryText.Contains("(2,2,8)"),
                "real_source_events_and_authoritative_reward_text_available");
            RequestWantedTurnIn(WantedTurnInOp.Finish); Check(_pendingWantedTurnIn is null && ReferenceEquals(finished, _wantedTurnInReply), "terminal_profile_blocks_repeat_reward_request");
            stage = "refresh-saved-turnin"; RequestWantedTurnIn(WantedTurnInOp.StateRequest);
            await Until(() => _pendingWantedTurnIn is null && _wantedTurnInReply?.RequestOpcode == WantedTurnInOp.StateRequest, "turnin_live_refresh_timeout");
            Trace(_wantedTurnInReply!); Check(_wantedTurnInReply!.Saved && _wantedTurnInReply.State!.Revision == final.Revision, "real_refresh_preserves_committed_revision"); CheckFinished(_wantedTurnInReply.State ?? throw new InvalidDataException("turnin_live_refresh_missing_state"));
            stage = "return-business"; ReturnFromWanted();
            await Until(() => _ui.Page == "business" && !_pending.Values.Any(request => request.Opcode == BusinessOp.StateRequest) && _pendingEvents is null, "turnin_live_return_timeout");
            Check(_cachedBusinessState!.Cash == final.Cash && !_inWantedTurnIn && !_inWanted, "real_business_cash_refreshes_to_turnin_reward");
            stage = "logout"; var retired = _connection; Logout();
            await Until(() => !_logoutPending && !_authenticated && _ui.Page == "login", "turnin_live_logout_timeout");
            Check(_wantedTurnInReply is null && _pendingWantedTurnIn is null && !ReferenceEquals(retired, _connection), "real_logout_retires_officer_state_and_connection");
            stage = "relogin-verify"; await Login(); Check(_cachedBusinessState!.Cash == final.Cash, "relogin_restores_actual_cash");
            await EnterTarget(); Check(_wantedReply!.State!.Tasks[1100] == 0 && !_wantedReply.State.Target.Active, "relogin_restores_completed_assignment");
            await EnterOfficer(); Check(_wantedTurnInReply!.Saved && _wantedTurnInReply.State!.Revision == final.Revision &&
                _wantedTurnInReply.State.AssignmentRevision == final.AssignmentRevision, "relogin_restores_both_saved_revisions"); CheckFinished(_wantedTurnInReply.State!);
            Check(_ui.GetChildCount() == 0 && Jianxia2.Client.UI.SourceFonts.CachedFontCount == 0 && _station.CreatedScenes == 0 && _training.CreatedScenes == 0,
                "no_original_ui_font_or_substitute_model_loaded");
            stage = "complete"; Report(true); GD.Print("WANTED_TURNIN_LIVE_COMPLETE");
        }
        catch (Exception error) { Report(false, error.GetType().Name + ": " + error.Message); throw; }
        finally { username = password = ""; OS.SetEnvironment("WANTED_TURNIN_LIVE_CONFIG", ""); }
    }
}

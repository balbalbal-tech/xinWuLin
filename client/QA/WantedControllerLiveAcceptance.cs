using Godot;
using Jianxia2.Shared;
using System.Text.Json;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    internal async Task RunWantedLiveEnvelopeAcceptance()
    {
        string configPath = OS.GetEnvironment("WANTED_LIVE_CONFIG"), reportPath = OS.GetEnvironment("WANTED_LIVE_REPORT");
        string username = "", password = ""; uint characterId = 0; int assertions = 0; string stage = "configuration";
        List<object> trace = [];
        void Check(bool value, string name) { assertions++; if (!value) throw new InvalidOperationException(name); GD.Print("PASS WANTED_LIVE " + name); }
        async Task Until(Func<bool> condition, string failure)
        {
            var deadline = DateTime.UtcNow.AddSeconds(20);
            while (!condition()) { if (DateTime.UtcNow >= deadline) throw new TimeoutException(failure); await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); }
        }
        void Trace(WantedReply reply)
        {
            var state = reply.State;
            trace.Add(new { stage, reply.RequestOpcode, reply.CharacterId, reply.Generation, reply.ScriptSucceeded, reply.Saved, reply.Code,
                revision = state?.Revision, tasks = state?.Tasks, timer500Active = state?.Timer500Active,
                target = state is null ? null : new { state.Target.Generation, state.Target.ScriptBinding, state.Target.LifetimeSeconds, state.Target.Active },
                events = reply.Events.Select(item => new { item.Sequence, item.Kind, item.TaskId, item.Value }).ToArray() });
        }
        void Report(bool success, string? error = null)
        {
            if (reportPath.Length == 0) return;
            string fullPath = Path.GetFullPath(reportPath); Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);
            File.WriteAllText(fullPath, JsonSerializer.Serialize(new { success, stage, assertions, error,
                mode = "real-server-headless-production-controller", uiRendered = false, sourceAssetsTested = false,
                engine = Engine.GetVersionInfo()["string"].AsString(), transport = "production GameConnection to separately running real BusinessServer; real authenticated owner and trusted test import",
                trace, limits = "Presentation suppressed; no original UI, fonts, models, screenshots, mouse, formal combat, kill or drop validation. Test host owns deterministic source draw; production client sends only opaque server options." }, new JsonSerializerOptions { WriteIndented = true }) + "\n");
        }
        async Task LoginAndSelect()
        {
            Authenticate(username, password, false);
            await Until(() => _authenticated && _ui.Page == "characters", "wanted_live_authentication_timeout");
            Check(_ui.WantedProbeCharacters.Any(character => character.Id == characterId), "real_auth_reply_owns_requested_character");
            OnRequest(Op.CharacterSelect, new CharacterSelectRequest { CharacterId = characterId });
            await Until(() => _selected == characterId && _cachedBusinessState?.CharacterId == characterId && _ui.Page == "business" && _pendingSelection is null && _pendingEvents is null, "wanted_live_selection_timeout");
            Check(_cachedBusinessState!.Generation > 0 && _cachedBusinessState.Saved, "real_selected_actor_generation_and_saved_state");
        }
        async Task Enter()
        {
            EnterWanted(); await Until(() => _inWanted && _pendingWanted is null && _wantedReply is not null, "wanted_live_state_timeout");
            Check(_wantedReply!.CharacterId == _selected && _wantedReply.Generation == _cachedBusinessState!.Generation, "real_wanted_reply_binds_authenticated_actor_generation");
            Check(_wantedReply.ScriptSucceeded && _wantedReply.Saved && _wantedReply.State is not null, "real_trusted_wanted_state_available_saved"); Trace(_wantedReply);
        }
        try
        {
            Check(WantedEnvelopeProbeOnly && _ui.WantedEnvelopeProbeOnly, "explicit_qa_presentation_suppression_only");
            Check(configPath.Length > 0 && reportPath.Length > 0, "private_configuration_and_report_paths_supplied");
            using (var config = JsonDocument.Parse(File.ReadAllBytes(configPath)))
            {
                var root = config.RootElement;
                Check(root.GetProperty("host").GetString() == "127.0.0.1", "private_fixture_is_loopback_only");
                _port = root.GetProperty("port").GetInt32(); username = root.GetProperty("username").GetString() ?? "";
                password = root.GetProperty("password").GetString() ?? ""; characterId = root.GetProperty("characterId").GetUInt32();
                Check(_port is >0 and <=65535 && username.Length >0 && password.Length >0 && characterId >0, "private_fixture_fields_present");
            }
            stage = "login-and-select"; await LoginAndSelect(); var actor = _cachedBusinessState!;
            stage = "read-imported-state"; await Enter(); var initial = _wantedReply!.State!;
            Check(initial.Tasks.TryGetValue(1100, out long task) && task == 1 && initial.Tasks.TryGetValue(1105, out long target) && target == initial.Target.Identity,
                "real_import_binds_active_task_to_target");
            Check(initial.CanOpen && initial.Target.Active && initial.Target.LifetimeSeconds >0 && initial.Timer500Active,
                "real_import_exposes_active_dialogue_lifetime_and_timer");
            stage = "open-source-dialogue"; RequestWanted(WantedOp.Open);
            await Until(() => _pendingWanted is null && _wantedReply?.RequestOpcode == WantedOp.Open, "wanted_live_open_timeout");
            var opened = _wantedReply!; Trace(opened);
            Check(opened.ScriptSucceeded && opened.Saved && opened.Dialogue is { Options.Count: >0 } && opened.State!.Revision > initial.Revision, "real_source_menu_opened_and_saved");
            var menu = opened.Dialogue!; var option = menu.Options.First(candidate => candidate.Available);
            Check(menu.Session.Length >0 && option.Token.Length >0, "real_server_supplies_opaque_session_and_option");
            stage = "choose-source-option"; ChooseWanted(menu, option);
            await Until(() => _pendingWanted is null && _wantedReply?.RequestOpcode == WantedOp.Choose, "wanted_live_choice_timeout");
            var completed = _wantedReply!; Trace(completed); var final = completed.State!;
            Check(completed.ScriptSucceeded && completed.Saved && final.Revision > opened.State!.Revision, "real_source_choice_executed_once_and_saved");
            Check(completed.Events.Any(entry => entry.Kind == "Random" && entry.Value is >=91 and <=100), "real_test_host_drew_original_surrender_branch");
            Check(final.Tasks[1100] == 2 && !final.Timer500Active && final.Target.ScriptBinding == "" && final.Target.LifetimeSeconds == 0 && !final.Target.Active && !final.CanOpen,
                "real_source_surrender_clears_script_lifetime_and_timer_and_sets_task2");
            Check(completed.Events.Any(entry => entry.Kind == "SetTask" && entry.TaskId == 1100 && entry.Value == 2) &&
                completed.Events.Any(entry => entry.Kind == "RemoveTrigger") && completed.Events.Any(entry => entry.Kind == "SetNpcScript") && completed.Events.Any(entry => entry.Kind == "SetNpcLifeTime"),
                "real_reply_contains_source_effect_events");
            RequestWanted(WantedOp.Open); Check(_pendingWanted is null && ReferenceEquals(_wantedReply, completed), "production_controller_blocks_reopen_of_inactive_target");
            stage = "refresh-saved-state"; RequestWanted(WantedOp.StateRequest);
            await Until(() => _pendingWanted is null && _wantedReply?.RequestOpcode == WantedOp.StateRequest, "wanted_live_refresh_timeout"); Trace(_wantedReply!);
            Check(_wantedReply!.Saved && _wantedReply.State?.Revision == final.Revision && _wantedReply.State.Tasks[1100] == 2 && !_wantedReply.State.Timer500Active, "real_refresh_confirms_same_completed_state");
            stage = "return-to-business"; ReturnFromWanted();
            await Until(() => _ui.Page == "business" && !_pending.Values.Any(pending => pending.Opcode == BusinessOp.StateRequest) && _pendingEvents is null, "wanted_live_return_timeout");
            Check(_cachedBusinessState?.CharacterId == actor.CharacterId && _cachedBusinessState.Generation == actor.Generation && _cachedBusinessState.Cash == actor.Cash && _cachedBusinessState.GsMap == actor.GsMap && _cachedBusinessState.X == actor.X && _cachedBusinessState.Y == actor.Y, "real_business_identity_cash_map_and_coordinates_unchanged");
            var retired = _connection; stage = "real-logout"; Logout();
            await Until(() => !_logoutPending && !_authenticated && _ui.Page == "login", "wanted_live_logout_timeout");
            Check(!_inWanted && _wantedReply is null && _pendingWanted is null && !ReferenceEquals(retired, _connection), "real_logout_retires_controller_connection_and_pending");
            stage = "relogin-and-confirm"; await LoginAndSelect(); await Enter();
            Check(_wantedReply!.Saved && _wantedReply.State?.Revision == final.Revision && _wantedReply.State.Tasks[1100] == 2 && !_wantedReply.State.Target.Active && !_wantedReply.State.Timer500Active,
                "real_relogin_restores_completed_source_state");
            Check(_ui.GetChildCount() == 0 && Jianxia2.Client.UI.SourceFonts.CachedFontCount == 0 && _station.CreatedScenes == 0 && _training.CreatedScenes == 0,
                "headless_flow_loaded_no_ui_font_or_substitute_model");
            stage = "complete"; Report(true); GD.Print("WANTED_LIVE_ENVELOPE_COMPLETE");
        }
        catch (Exception error) { Report(false, error.GetType().Name); throw; }
        finally { username = password = ""; OS.SetEnvironment("WANTED_LIVE_CONFIG", ""); }
    }
}

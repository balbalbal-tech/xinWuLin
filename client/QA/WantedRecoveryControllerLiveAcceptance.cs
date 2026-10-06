using Godot;
using Jianxia2.Shared;
using System.Text.Json;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    internal async Task RunWantedRecoveryLiveAcceptance()
    {
        string configPath = OS.GetEnvironment("WANTED_RECOVERY_LIVE_CONFIG"), reportPath = OS.GetEnvironment("WANTED_RECOVERY_LIVE_REPORT");
        string username = "", password = "", stage = "configuration";
        uint characterId = 0; int assertions = 0;
        var observed = new List<WantedCombatReply>();
        void Observe(WantedCombatReply reply) { observed.Add(reply); }
        WantedCombatReplyObserved += Observe;
        var trace = new List<object>();
        void Check(bool value, string name) { assertions++; if (!value) throw new InvalidOperationException(name); GD.Print("PASS WANTED_RECOVERY_LIVE " + name); }
        async Task Until(Func<bool> condition, string failure, double seconds = 30)
        {
            var end = DateTime.UtcNow.AddSeconds(seconds);
            while (!condition()) { if (DateTime.UtcNow >= end) throw new TimeoutException(failure); await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); }
        }
        async Task Login()
        {
            Authenticate(username, password, false); await Until(() => _authenticated && _ui.Page == "characters", "real_auth_timeout");
            Check(_ui.WantedProbeCharacters.Any(c => c.Id == characterId), "authenticated_account_owns_selected_character");
            OnRequest(Op.CharacterSelect, new CharacterSelectRequest { CharacterId = characterId });
            await Until(() => _selected == characterId && _cachedBusinessState?.CharacterId == characterId && _ui.Page == "business" && _pendingSelection is null && _pendingEvents is null, "real_select_timeout");
        }
        async Task EnterRecovery()
        {
            EnterWantedRecovery(); await Until(() => _inWantedRecovery && _pendingWantedRecovery is null && _wantedRecoveryReply?.State is not null, "real_recovery_state_timeout");
        }
        void Report(bool success, string? error = null)
        {
            if (reportPath.Length == 0) return;
            File.WriteAllText(reportPath, JsonSerializer.Serialize(new { success, assertions, stage, error, trace,
                actualSourceAcceptance = true, actualSourceTravel = true, actualHpDamageDowned = observed.Any(r => r.Events.Any(e => e.Actor == "target" && e.Kind == "attack" && e.HpBefore > 0 && e.HpAfter == 0)),
                transport = "actual production BusinessMain/GameConnection methods with authenticated selected session and real separately-running BusinessServer",
                fixture = "NEW initial HP1/MaxHp1500, Dodge1/RNG1/UTC clock; no seeded downed state or live HP writes",
                originalUiRendered = false, rendering = false, arrivalInjectionUsed = false, testTeleportUsed = false, injectedResponses = false,
                limits = "Scripted headless production controller acceptance; independent original UI gap. No manual mouse/rendered original UI, GS, stopped NPC16 or oldLua proof." },
                new JsonSerializerOptions { WriteIndented = true }) + "\n");
        }
        try
        {
            Check(WantedEnvelopeProbeOnly && _ui.WantedEnvelopeProbeOnly, "original_ui_gap_explicit");
            using (var json = JsonDocument.Parse(File.ReadAllBytes(configPath)))
            {
                var config = json.RootElement;
                Check(config.GetProperty("host").GetString() == "127.0.0.1", "loopback_fixture");
                _port = config.GetProperty("port").GetInt32(); username = config.GetProperty("username").GetString()!;
                password = config.GetProperty("password").GetString()!; characterId = config.GetProperty("characterId").GetUInt32();
                Check(config.GetProperty("initialHp").GetInt32() == 1 && config.GetProperty("maxHp").GetInt32() == 1500, "declared_positive_initial_hp_fixture");
            }
            stage = "authenticate-select"; await Login();
            stage = "original-officer-acceptance";
            EnterWantedLifecycle(); await Until(() => _pendingWantedLifecycle is null && _wantedLifecycleReply?.State is not null, "lifecycle_timeout");
            Check(_wantedLifecycleReply!.State is { Stage: "idle", Selection: null } && _wantedLifecycleReply.State.InventoryItems.Count == 0, "actual_idle_without_assignment");
            RequestWantedLifecycle(WantedLifecycleOp.Open); await Until(() => _pendingWantedLifecycle is null && _wantedLifecycleReply?.RequestOpcode == WantedLifecycleOp.Open, "officer_timeout");
            var dialogue = _wantedLifecycleReply!.Dialogue!;
            ChooseWantedLifecycle(dialogue, dialogue.Options.First(o => o.Available));
            await Until(() => _pendingWantedLifecycle is null && _wantedLifecycleReply?.RequestOpcode == WantedLifecycleOp.Choose, "accept_timeout");
            Check(_wantedLifecycleReply!.ScriptSucceeded && _wantedLifecycleReply.State!.Tasks[1100] == 1, "source_accept_creates_real_warrant");
            var selected = _wantedLifecycleReply.State!.Selection!;
            stage = "actual-owned-warrant-travel";
            EnterWantedWarrant(); await Until(() => _pendingWantedWarrant is null && _wantedWarrantReply?.State is not null, "warrant_state_timeout");
            var item = _wantedWarrantReply!.Lifecycle!.InventoryItems.Single(i => i is { Genre: 2, Detail: 0, Particular: 338, Quantity: 1 });
            UseWantedWarrant(item); await Until(() => _pendingWantedWarrant is null && _wantedWarrantReply?.RequestOpcode == WantedWarrantOp.Use, "warrant_use_timeout");
            var travelMenu = _wantedWarrantReply!.Dialogue!;
            ChooseWantedWarrant(travelMenu, travelMenu.Options.Single(o => o.Available && o.Text.Contains("传送")));
            await Until(() => _pendingWantedWarrant is null && _wantedWarrantReply?.RequestOpcode == WantedWarrantOp.Choose, "source_travel_timeout");
            var moved = _wantedWarrantReply!;
            Check(moved.Accepted && moved.NewWorldApplied && moved.FightApplied && moved.Actor!.GsMap == selected.Map && moved.Actor.X == selected.RawWorldX + 3 && moved.Actor.Y == selected.RawWorldY + 3, "actual_source_newworld_committed");
            ViewWantedWarrantEncounter(); await Until(() => _inWantedCombat && _pendingWantedCombat is null && _wantedCombatReply?.Snapshot?.Entities.Count == 1, "actual_arrival_target_timeout");
            var initial = _wantedCombatReply!.Snapshot!;
            Check(initial.Player is { Hp: 1, MaxHp: 1500 } && initial.Entities.Single().CanTalk, "source_target_and_positive_initial_hp");
            stage = "source-start-real-target-combat";
            RequestWantedCombat(WantedCombatOp.OpenTarget); await Until(() => _pendingWantedCombat is null && _wantedCombatReply?.Dialogue is not null, "target_menu_timeout");
            var targetMenu = _wantedCombatReply!.Dialogue!;
            ChooseWantedCombat(targetMenu, targetMenu.Options.First(o => o.Available));
            await Until(() => _pendingWantedCombat is null && _wantedCombatReply?.Snapshot?.Entities.Any(e => e.Status == "fighting") == true, "actual_fight_timeout");
            stage = "real-target-attacks-to-downed";
            await Until(() => _wantedCombatReply?.Snapshot?.Player?.Hp == 0, "real_npc_downed_timeout", 40);
            Check(observed.Any(r => r.Events.Any(e => e.Actor == "target" && e.Kind == "attack" && e.HpBefore == 1 && e.HpAfter == 0)), "actual_target_attack_caused_hp_zero");
            Check(!_wantedCombatReply!.Snapshot!.Entities.Any(e => e.CanAttack), "downed_cannot_attack");
            long earned = _wantedCombatReply.Snapshot.Player!.Experience;
            stage = "normal-production-recovery-request"; await EnterRecovery();
            var ready = _wantedRecoveryReply!;
            Check(ready.CharacterId == characterId && ready.Generation == _cachedBusinessState!.Generation && ready.State!.CanRecover &&
                ready.State.TrustedReturnPoint is { SourceMap: 100, RawWorldX: 1607, RawWorldY: 2970 }, "actual_same_assignment_checkpoint_enabled");
            Check(_ui.WantedRecoveryCanRecover && _ui.WantedRecoveryStateText.Length > 0, "production_recovery_view_enabled");
            RecoverWantedPlayer(); var pending = _pendingWantedRecovery;
            RecoverWantedPlayer(); Check(pending is not null && ReferenceEquals(pending, _pendingWantedRecovery), "double_recover_sends_one_request");
            await Until(() => _pendingWantedRecovery is null && _wantedRecoveryReply?.RequestOpcode == WantedRecoveryOp.Recover, "actual_recovery_timeout");
            var recovered = _wantedRecoveryReply!;
            Check(recovered.Accepted && recovered.Saved && recovered.State is { Phase: "Completed", CancelApplied: true, CleanupApplied: true, ReturnApplied: true, HpRestored: true }, "all_recovery_phases_committed");
            Check(recovered.Actor is { GsMap: 100, X: 1607, Y: 2970, FightState: 0 } && recovered.Combat!.Player is { Hp: 1500, MaxHp: 1500 }, "actual_safe_return_and_full_known_hp");
            Check(recovered.Lifecycle!.Tasks[1100] == 0 && recovered.Lifecycle.Reputation == 5 && recovered.Combat!.Player!.Experience == earned &&
                !recovered.Lifecycle.InventoryItems.Any(i => i is { Genre: 2, Detail: 0, Particular: 338 }), "original_cancel_penalty_warrant_deletion_and_retained_experience");
            Check(!recovered.Combat!.Entities.Any(e => e.Status is "talk" or "fighting") && !_ui.WantedRecoveryCanRecover, "cleanup_retires_old_encounter_and_repeat_button");
            Check(_cachedBusinessState!.GsMap == 100 && _cachedBusinessState.X == 1607 && _cachedBusinessState.Y == 2970 && _cachedBusinessState.FightState == 0,
                "production_actor_cache_uses_committed_return");
            trace.Add(new { stage, recovered.Accepted, recovered.Saved, recovered.Code, recovered.State, recovered.Actor, recovered.Lifecycle, recovered.Combat });
            stage = "relogin-and-no-old-attacks";
            ReturnFromWantedRecovery(); await Until(() => _ui.Page == "business" && _pendingEvents is null, "recovery_return_timeout");
            Logout(); await Until(() => !_authenticated && !_logoutPending && _ui.Page == "login", "logout_timeout");
            await Login(); await EnterRecovery();
            await ToSignal(GetTree().CreateTimer(3.3), SceneTreeTimer.SignalName.Timeout);
            RefreshWantedRecovery(); await Until(() => _pendingWantedRecovery is null, "relogin_refresh_timeout");
            Check(_wantedRecoveryReply!.State is { Phase: "Completed", CanRecover: false } && _wantedRecoveryReply.Combat!.Player is { Hp: 1500 } &&
                _wantedRecoveryReply.Combat.Player.Experience == earned && _wantedRecoveryReply.Lifecycle!.Reputation == 5, "relogin_preserves_completed_recovery_no_old_damage_or_reward");
            stage = "complete"; Report(true); GD.Print("WANTED_RECOVERY_LIVE_COMPLETE");
        }
        catch (Exception error) { Report(false, error.GetType().Name + ":" + error.Message); throw; }
        finally { WantedCombatReplyObserved -= Observe; username = password = ""; OS.SetEnvironment("WANTED_RECOVERY_LIVE_CONFIG", ""); }
    }
}

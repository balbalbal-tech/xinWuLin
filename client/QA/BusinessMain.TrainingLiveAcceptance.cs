using Godot;
using Jianxia2.Shared;
using System.Text.Json;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    private sealed record LiveTrainingCapture(string File, string Stage, ulong EngineProcessFrame, string Utc, double WallSeconds);
    private sealed record LiveTrainingExchange(int Turn, long Revision, string RoundId, string Status, int PlayerHp, int MirrorHp, IReadOnlyList<TrainingStrikeView> Strikes);
    private sealed record LiveTrainingResponse(string Stage, ushort RequestOpcode, uint CharacterId, int Generation, bool Accepted, bool Saved, string Code, string ProfileId, TrainingRoundView? Round);
    private sealed record LiveTrainingMilestone(string Stage, ulong EngineProcessFrame, string Utc, double WallSeconds);

    internal async Task RunTrainingLiveAcceptance()
    {
        string username = OS.GetEnvironment("TRAINING_LIVE_USERNAME"), password = OS.GetEnvironment("TRAINING_LIVE_PASSWORD");
        string output = OS.GetEnvironment("TRAINING_LIVE_OUTPUT"), control = OS.GetEnvironment("TRAINING_LIVE_CONTROL");
        if (username.Length == 0 || password.Length == 0 || output.Length == 0 || control.Length == 0) { GD.PrintErr("TRAINING_LIVE_REQUIRED_ENVIRONMENT_MISSING"); throw new InvalidOperationException("training_live_required_environment_missing"); }
        output = Path.GetFullPath(output); control = Path.GetFullPath(control);
        Directory.CreateDirectory(output); Directory.CreateDirectory(control);
        string reportPath = Path.Combine(output, "live-report.json");
        string checkpointPath = Path.Combine(control, "checkpoint.json"), restartedPath = Path.Combine(control, "restarted.json");
        int assertions = 0; string stage = "initialize";
        var started = DateTime.UtcNow;
        List<LiveTrainingCapture> captures = []; List<LiveTrainingExchange> exchanges = []; List<LiveTrainingMilestone> milestones = []; List<LiveTrainingResponse> actualResponseTrace = [];
        var observedClips = new HashSet<string>(StringComparer.Ordinal); var lengths = new Dictionary<string, double>();
        bool restartVerified = false, businessUnchanged = false, hitCaptured = false, attackCaptured = false;
        int baselinePlayerHp = 0, baselineMirrorHp = 0;
        long? videoFromFrame = null, videoToFrame = null;
        TrainingRoundView? checkpoint = null, terminal = null;
        BusinessActorState? baseline = null;
        void SetStage(string next)
        {
            stage = next; milestones.Add(new(next, Engine.GetProcessFrames(), DateTime.UtcNow.ToString("O"), (DateTime.UtcNow - started).TotalSeconds));
            GD.Print("TRAINING_LIVE_STAGE " + next);
        }
        void Check(bool ok, string code)
        { assertions++; if (!ok) throw new InvalidOperationException(code); GD.Print("PASS TRAINING_LIVE " + code); }
        void ObserveClips()
        {
            if (!_inTraining || !_training.IsReady) return;
            foreach (var actor in new[] { _training.Player, _training.Mirror })
                if (actor is not null && actor.CurrentClip.Length > 0) observedClips.Add(actor.CurrentClip);
        }
        async Task Frame()
        { ObserveClips(); await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); ObserveClips(); }
        async Task Until(Func<bool> predicate, string code, int timeoutSeconds = 60)
        {
            var deadline = DateTime.UtcNow.AddSeconds(timeoutSeconds);
            while (!predicate())
            {
                if (DateTime.UtcNow >= deadline) throw new TimeoutException(code);
                if (_inTraining && _training.Phase == "failed") throw new InvalidOperationException("training_live_original_asset_load_failed");
                await Frame();
            }
        }
        async Task Hold(double seconds)
        { double elapsed = 0; while (elapsed < seconds) { await Frame(); elapsed += GetProcessDeltaTime(); } }
        void Trace(TrainingReply reply) => actualResponseTrace.Add(new(stage, reply.RequestOpcode, reply.CharacterId, reply.Generation, reply.Accepted, reply.Saved, reply.Code, reply.Profile.Id, reply.Round));
        void VerifyDisplayedHp(TrainingReply reply)
        {
            var round = reply.Round ?? throw new InvalidOperationException("training_live_round_missing");
            Check(_ui.TrainingHpText.Contains($"本人 {round.PlayerHp}/{reply.Profile.Player.MaximumHp}") &&
                _ui.TrainingHpText.Contains($"镜像 {round.MirrorHp}/{reply.Profile.Mirror.MaximumHp}"), "visible_hp_matches_authoritative_reply");
        }
        async Task Capture(string filename, string label)
        {
            Check(_ui.Page == "training" && _inTraining, "capture_training_page_only");
            await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
            using var image = GetViewport().GetTexture().GetImage();
            Check(!image.IsEmpty() && image.GetWidth() >= 800 && image.GetHeight() >= 500, "capture_has_real_viewport_pixels");
            string file = Path.Combine(output, filename);
            Check(image.SavePng(file) == Error.Ok, "capture_png_saved");
            captures.Add(new(filename, label, Engine.GetProcessFrames(), DateTime.UtcNow.ToString("O"), (DateTime.UtcNow - started).TotalSeconds));
            GD.Print("TRAINING_LIVE_CAPTURE " + filename);
        }
        static string BusinessFingerprint(BusinessActorState state) => JsonSerializer.Serialize(new
        {
            state.CharacterId, state.Generation, state.Cash, state.GsMap, state.X, state.Y,
            skills = state.Skills.OrderBy(s => s.Id).ToArray(), state.ForgetTask1941,
            recipes = state.Recipes?.OrderBy(x => x).ToArray(), state.Level
        });
        async Task LoginAndSelect()
        {
            Check(!_authenticated && _ui.Page == "login", "real_login_starts_from_logged_out_state");
            Authenticate(username, password, false);
            await Until(() => _authenticated && _ui.Page == "characters", "training_live_authentication_timeout");
            OnRequest(Op.CharacterSelect, new CharacterSelectRequest { CharacterId = 1 });
            await Until(() => _selected == 1 && _cachedBusinessState?.CharacterId == 1 && _ui.Page == "business" && _pendingSelection is null, "training_live_owned_character_selection_timeout");
            Check(_cachedBusinessState!.Saved, "real_business_snapshot_is_saved");
            await Until(() => _pendingEvents is null, "training_live_initial_business_events_timeout");
        }
        async Task Enter()
        {
            EnterTraining();
            await Until(() => _inTraining && _training.IsReady && _pendingTraining is null && _trainingReply is not null, "training_live_entry_timeout");
            Check(_trainingReply!.Accepted && _trainingReply.Saved, "real_training_state_reply_accepted_saved"); Trace(_trainingReply);
            Check(_training.Player?.SourceMeshCount == 4 && _training.Mirror?.SourceMeshCount == 4, "two_original_four_part_actors_loaded");
            foreach (var pair in _training.ClipLengths) lengths[pair.Key] = pair.Value;
        }
        async Task Strike()
        {
            var before = _trainingReply!.Round ?? throw new InvalidOperationException("training_live_strike_without_round");
            Check(before.Status == "active" && !_training.Replaying, "real_strike_begins_in_active_idle_round");
            RequestTraining(TrainingOp.Strike);
            Check(_pendingTraining is not null, "production_controller_sent_real_strike");
            await Until(() => _pendingTraining is null && _trainingReply?.Round?.Revision > before.Revision, "training_live_strike_reply_timeout");
            var reply = _trainingReply!; var round = reply.Round!; Trace(reply);
            Check(reply.Accepted && reply.Saved && reply.RequestOpcode == TrainingOp.Strike, "real_strike_reply_accepted_and_saved");
            Check(round.RoundId == before.RoundId && round.Turn == before.Turn + 1 && round.Revision == before.Revision + 1, "real_strike_advances_same_round_once");
            Check(round.LastExchange.Count is 1 or 2, "real_strike_has_authoritative_exchange");
            VerifyDisplayedHp(reply);
            exchanges.Add(new(round.Turn, round.Revision, round.RoundId, round.Status, round.PlayerHp, round.MirrorHp, round.LastExchange.ToArray()));
            SetStage("replay-turn-" + round.Turn);
            var deadline = DateTime.UtcNow.AddSeconds(30);
            while (_training.Replaying)
            {
                ObserveClips();
                if (!attackCaptured && (_training.Player?.CurrentClip == "attack" || _training.Mirror?.CurrentClip == "attack"))
                { await Capture("training-attack.png", "real-attack-animation"); attackCaptured = true; }
                if (!hitCaptured && (_training.Player?.CurrentClip == "hurt" || _training.Mirror?.CurrentClip == "hurt"))
                { await Capture("training-hit.png", "real-hit-feedback-animation"); hitCaptured = true; }
                if (DateTime.UtcNow >= deadline) throw new TimeoutException("training_live_animation_timeout");
                await Frame();
            }
            ObserveClips(); VerifyDisplayedHp(reply);
            Check(_trainingReply!.Round!.Revision == round.Revision && _trainingReply.Round.PlayerHp == round.PlayerHp && _trainingReply.Round.MirrorHp == round.MirrorHp, "animation_never_changes_authoritative_hp_or_revision");
            await Hold(.35);
        }
        void WriteReport(bool success)
        {
            // Bounded, safe state only. Never serialize authentication requests,
            // usernames, passwords, RequestId tokens or complete packet queues.
            var report = new
            {
                success, stage, assertions, engine = Engine.GetVersionInfo()["string"].AsString(), display = DisplayServer.GetName(),
                transport = "production GameConnection to separately launched real BusinessHost; real authenticated owner and trusted imported NEW role",
                actualModelsTested = lengths.Count == 4, restartVerified, businessUnchanged, videoFromFrame, videoToFrame,
                videoFrameContract = "Engine.GetFramesDrawn bounds after reconnect: include frames from videoFromFrame up to videoToFrame; runner owns fixed frame rate and video trimming",
                initialHp = new { player = baselinePlayerHp, mirror = baselineMirrorHp },
                checkpoint = checkpoint is null ? null : new { checkpoint.RoundId, checkpoint.Revision, checkpoint.PlayerHp, checkpoint.MirrorHp },
                terminal = terminal is null ? null : new { terminal.RoundId, terminal.Revision, terminal.Turn, terminal.Status, terminal.PlayerHp, terminal.MirrorHp },
                clips = lengths, observedClips = observedClips.OrderBy(x => x).ToArray(), actualResponseTrace, exchanges, captures, milestones,
                limits = "Automated real-server execution and viewport captures, not manual UI interaction, original GS execution, or pixel-layout approval"
            };
            string temp = reportPath + ".tmp"; File.WriteAllText(temp, JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true }) + "\n"); File.Move(temp, reportPath, true);
        }
        try
        {
            Check(DisplayServer.GetName() != "headless", "real_rendering_display_required");
            Check(!File.Exists(checkpointPath) && !File.Exists(restartedPath), "fresh_restart_control_directory_required");
            SetStage("first-real-login"); await LoginAndSelect(); baseline = _cachedBusinessState!;
            SetStage("initial-training-entry"); await Enter();
            Check(_trainingReply!.Round is null, "fresh_real_server_has_no_training_round");
            RequestTraining(TrainingOp.Start);
            await Until(() => _pendingTraining is null && _trainingReply?.Round is not null, "training_live_start_timeout");
            Check(_trainingReply!.Accepted && _trainingReply.Saved && _trainingReply.RequestOpcode == TrainingOp.Start, "real_start_accepted_and_saved"); Trace(_trainingReply);
            var initial = _trainingReply.Round!;
            Check(initial.Status == "active" && initial.Turn == 0 && initial.PlayerHp == _trainingReply.Profile.Player.MaximumHp && initial.MirrorHp == _trainingReply.Profile.Mirror.MaximumHp, "real_round_starts_at_fixed_profile_hp");
            baselinePlayerHp = initial.PlayerHp; baselineMirrorHp = initial.MirrorHp; VerifyDisplayedHp(_trainingReply);
            SetStage("initial-training-ready"); await Hold(.8); await Capture("training-initial.png", "initial-real-training-round");
            await Strike(); checkpoint = _trainingReply.Round!;
            Check(checkpoint.Status == "active", "first_real_exchange_leaves_restartable_active_round");
            SetStage("waiting-for-real-server-restart");
            string temporary = checkpointPath + ".tmp";
            File.WriteAllText(temporary, JsonSerializer.Serialize(new { roundId = checkpoint.RoundId, revision = checkpoint.Revision, playerHp = checkpoint.PlayerHp, mirrorHp = checkpoint.MirrorHp }) + "\n");
            File.Move(temporary, checkpointPath);
            await Until(() => !_authenticated && _ui.Page == "login", "training_live_actual_disconnect_timeout", 180);
            Check(!_inTraining && !_training.IsReady && _pendingTraining is null && _selected == 0, "real_disconnect_retires_training_scene_and_pending_state");
            await Until(() => File.Exists(restartedPath), "training_live_server_restart_signal_timeout", 180);
            SetStage("second-real-login"); await LoginAndSelect();
            Check(BusinessFingerprint(_cachedBusinessState!) == BusinessFingerprint(baseline), "business_state_survives_real_server_restart");
            SetStage("restore-training-after-restart"); await Enter();
            var restored = _trainingReply!.Round ?? throw new InvalidOperationException("training_live_restored_round_missing");
            Check(restored.RoundId == checkpoint.RoundId && restored.Revision == checkpoint.Revision && restored.PlayerHp == checkpoint.PlayerHp && restored.MirrorHp == checkpoint.MirrorHp && restored.Turn == checkpoint.Turn, "same_saved_round_revision_and_hp_restored_after_real_restart");
            VerifyDisplayedHp(_trainingReply); restartVerified = true;
            SetStage("restored-training-ready"); videoFromFrame = (long)Engine.GetFramesDrawn(); await Hold(.8); await Capture("training-restored.png", "same-authoritative-round-after-server-restart");
            while (_trainingReply!.Round!.Status == "active")
            {
                Check(_trainingReply.Round.Turn < Math.Min(64, _trainingReply.Profile.MaximumTurns), "live_training_turn_bound");
                await Strike();
            }
            terminal = _trainingReply!.Round!;
            Check(terminal.Status is "player_won" or "mirror_won" && (terminal.PlayerHp == 0 || terminal.MirrorHp == 0), "real_hp_zero_ends_training_round");
            Check(observedClips.Contains("attack") && observedClips.Contains("hurt") && observedClips.Contains("death"), "real_attack_hurt_death_clips_observed");
            Check(hitCaptured && attackCaptured, "real_attack_and_hit_pngs_captured");
            Check(exchanges.Any(x => x.Strikes.Any(s => s.Hit && s.Damage > 0)), "real_hit_damage_observed");
            SetStage("terminal-training-visible"); await Hold(1.5); await Capture("training-ended.png", "real-hp-zero-training-ended"); videoToFrame = (long)Engine.GetFramesDrawn();
            RequestTraining(TrainingOp.Strike); Check(_pendingTraining is null, "production_controller_blocks_post_terminal_strike");
            SetStage("return-to-real-business"); ReturnFromTraining();
            await Until(() => _ui.Page == "business" && !_pending.Values.Any(p => p.Opcode == BusinessOp.StateRequest) && _pendingEvents is null, "training_live_return_state_timeout");
            Check(BusinessFingerprint(_cachedBusinessState!) == BusinessFingerprint(baseline), "cash_map_coordinates_skills_recipes_and_level_unchanged"); businessUnchanged = true;
            Check(!_inTraining && !_training.IsReady && !_training.Replaying && _pendingTraining is null && _training.CreatedScenes == _training.ReleasedScenes, "live_return_cleans_all_training_scenes_and_animation");
            SetStage("complete"); WriteReport(true); GD.Print("TRAINING_LIVE_COMPLETE");
        }
        catch
        {
            WriteReport(false); throw;
        }
        finally
        {
            // Values were only held in memory and never written to the UI or a
            // report; remove environment copies before this QA process exits.
            username = password = "";
            OS.SetEnvironment("TRAINING_LIVE_USERNAME", ""); OS.SetEnvironment("TRAINING_LIVE_PASSWORD", "");
        }
    }
}

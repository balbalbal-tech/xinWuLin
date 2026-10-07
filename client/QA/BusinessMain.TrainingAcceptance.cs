using Godot;
using Jianxia2.Shared;
using Jianxia2.Client.World;
using System.Text.Json;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    internal async Task RunTrainingAcceptance()
    {
        int assertions = 0;
        var clips = new Dictionary<string, double>();
        void Check(bool value, string name) { assertions++; if (!value) throw new InvalidOperationException(name); GD.Print("PASS TRAINING " + name); }
        async Task Until(Func<bool> condition)
        {
            var deadline = DateTime.UtcNow.AddSeconds(15);
            while (!condition()) { if (DateTime.UtcNow > deadline) throw new TimeoutException("training_condition_timeout"); await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); }
        }
        async Task Frame() => await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        BusinessActorState State(int generation = 1) => new() { CharacterId = 1, Generation = generation, Name = "本人业务角色", Level = 90, GsMap = 100, MapName = "泉州", X = 1607, Y = 2970, Revision = 1, Cash = 10400000, Saved = true, CanContactLiFengShou = true, InitializationProvenance = "explicit-new-training-qa-fixture" };
        TrainingProfileView Profile() => new("new-training-qa", "NEW档案；非GS角色", new("本人测试角色", 320, 45, 76, 125, 90, 7, 12, 10), new("训练镜像", 320, 40, 71, 110, 100, 9, 15, 10), 64, "服务器随机抽值", "本人先出手，存活镜像随后出手");
        TrainingRoundView Round(long revision = 1, string id = "new-round-1", string status = "active", int hp = 320, int mirror = 320, IReadOnlyList<TrainingStrikeView>? exchange = null) => new(id, revision, (int)revision - 1, status, hp, mirror, exchange ?? []);
        TrainingReply Reply(string id, ushort opcode, TrainingRoundView? round = null) => new() { RequestId = id, RequestOpcode = opcode, CharacterId = 1, Generation = 1, Accepted = true, Saved = true, Profile = Profile(), Round = round };
        async Task<UiScriptedPeer> Begin()
        {
            var peer = new UiScriptedPeer(); _port = peer.Port;
            Authenticate("isolatedtrainingfixture", Convert.ToHexString(System.Security.Cryptography.RandomNumberGenerator.GetBytes(24)), false);
            await peer.Accept(); var auth = (await peer.Read(Op.AuthLogin)).Json<AuthRequest>();
            await peer.Send(Op.AuthResult, new AuthResult { RequestId = auth.RequestId, Success = true, RuntimeMode = "gs-business-lua55-online-v1", Characters = [new() { Id = 1, Name = "本人业务角色", Level = 90, MapId = 100 }] });
            await Until(() => _authenticated && _ui.Page == "characters");
            // This retained imported-character fixture has no normal-player creation policy.
            // Match the current typed server-disabled catalog before the unchanged select/events flow.
            var catalog = (await peer.Read(AdventureOp.CreationCatalogRequest)).Json<EmptyRequest>();
            await peer.Send(AdventureOp.CreationCatalog, new AdventureCreationCatalog
            {
                RequestId = catalog.RequestId, Enabled = false, CanCreate = false, Code = "adventure_not_enabled",
                MaximumCharacters = 4, OwnedCharacters = 1, PolicyId = "", PolicyVersion = 0, PolicySha256 = "", Choices = []
            });
            await Until(() => _pendingAdventureCatalog is null && _adventureCatalog is not null);
            Check(_adventureCatalog is { Enabled: false, CanCreate: false, Code: "adventure_not_enabled" }, "typed_disabled_creation_catalog_preserves_imported_training_fixture");
            EnterTraining(); Check(!_inTraining, "character_selection_required_for_training");
            OnRequest(Op.CharacterSelect, new CharacterSelectRequest { CharacterId = 1 }); var select = (await peer.Read(Op.CharacterSelect)).Json<CharacterSelectRequest>();
            await peer.Send(Op.Result, new ActionResult { RequestId = select.RequestId, RequestOpcode = Op.CharacterSelect, Success = true });
            await peer.Send(BusinessOp.State, State()); await Until(() => _ui.Page == "business");
            var events = (await peer.Read(BusinessOp.EventsRequest)).Json<BusinessEventsRequest>();
            await peer.Send(BusinessOp.EventsPage, new BusinessEventsPage { RequestId = events.RequestId, CharacterId = 1 }); await Until(() => _pendingEvents is null);
            return peer;
        }
        async Task<string> Enter(UiScriptedPeer peer)
        {
            EnterTraining(); var close = (await peer.Read(BusinessOp.NpcClose)).Json<EmptyRequest>();
            await peer.Send(Op.Result, new ActionResult { RequestId = close.RequestId, RequestOpcode = BusinessOp.NpcClose, Success = true });
            return (await peer.Read(TrainingOp.StateRequest)).Json<EmptyRequest>().RequestId;
        }
        async Task Return(UiScriptedPeer peer)
        {
            ReturnFromTraining(); var request = (await peer.Read(BusinessOp.StateRequest)).Json<EmptyRequest>();
            await peer.Send(BusinessOp.State, State() with { RequestId = request.RequestId });
            var events = (await peer.Read(BusinessOp.EventsRequest)).Json<BusinessEventsRequest>();
            await peer.Send(BusinessOp.EventsPage, new BusinessEventsPage { RequestId = events.RequestId, CharacterId = 1 }); await Until(() => _pendingEvents is null);
        }
        int RegistryCount()
        {
            var entries = typeof(SourceRenderOrder).GetField("Entries", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)!.GetValue(null) as System.Collections.IDictionary;
            return entries!.Count;
        }
        EnterTraining(); Check(!_inTraining, "authentication_required_for_training");
        using (var peer = await Begin())
        {
            string state = await Enter(peer);
            Check(_ui.Page == "training" && !_station.IsReady && _ui.BusinessDialogue is null && !_ui.ModalOpen, "entry_clears_npc_and_station");
            await peer.Send(TrainingOp.Reply, Reply("unrelated", TrainingOp.StateRequest)); await Frame();
            Check(_pendingTraining?.Id == state && _trainingReply is null, "unmatched_reply_does_not_clear_busy");
            await peer.Send(TrainingOp.Reply, Reply(state, TrainingOp.StateRequest) with { CharacterId = 2 }); await Frame();
            Check(_pendingTraining?.Id == state, "wrong_character_reply_does_not_clear_busy");
            await peer.Send(TrainingOp.Reply, Reply(state, TrainingOp.StateRequest) with { Generation = 2 }); await Frame();
            Check(_pendingTraining?.Id == state, "wrong_character_generation_does_not_clear_busy");
            await peer.Send(TrainingOp.Reply, Reply(state, TrainingOp.StateRequest)); await Until(() => _trainingReply is not null && _training.IsReady);
            Check(_trainingReply!.Round is null && _ui.TrainingHpText.Contains("尚无"), "initial_null_round_has_no_invented_hp");
            foreach (var pair in _training.ClipLengths) clips[pair.Key] = pair.Value;
            Check(clips.Count == 4 && clips["idle"] > 2.5 && clips["death"] > 1.3, "actual_imported_lengths_not_manifest_one_second");
            Check(_training.Player?.ModelPath == TrainingAssets.Model && _training.Mirror?.ModelPath == TrainingAssets.Model && _training.Player.SourceMeshCount == 4 && _training.Mirror.SourceMeshCount == 4, "two_exact_original_four_part_test_figures");
            RequestTraining(TrainingOp.Start); var start = (await peer.Read(TrainingOp.Start)).Json<TrainingCommandRequest>();
            Check(start.RoundId == "" && start.Revision == 0, "first_start_uses_empty_round_identity");
            RequestTraining(TrainingOp.Start); Check(_pendingTraining?.Id == start.RequestId, "repeated_start_keeps_one_pending_request");
            await peer.Send(TrainingOp.Reply, Reply(start.RequestId, TrainingOp.Start, Round())); await Until(() => _pendingTraining is null);
            Check((_ui.FindChild("TrainingReplay", true, false) as Label)?.Text == "训练状态已同步，等待下一次出手", "accepted_start_replaces_pending_replay_message");
            RequestTraining(TrainingOp.Strike); var strike = (await peer.Read(TrainingOp.Strike)).Json<TrainingCommandRequest>();
            Check(strike.RoundId == "new-round-1" && strike.Revision == 1, "strike_sends_server_identity_and_revision_only");
            var exchange = new TrainingStrikeView[] { new(1, 60, 65, 22, true, 82, false, 43, 43, 320, 277), new(2, 0, 60, 91, false, -1, false, 0, 0, 320, 320) };
            await peer.Send(TrainingOp.Reply, Reply(strike.RequestId, TrainingOp.Strike, Round(2, hp: 320, mirror: 277, exchange: exchange)));
            await Until(() => _training.Replaying);
            Check(_ui.TrainingHpText.Contains("277/320") && _training.Player!.CurrentClip == "attack" && _training.Mirror!.CurrentClip == "idle", "hp_snapshot_immediate_but_attack_precedes_hurt");
            await Until(() => _training.Mirror!.CurrentClip == "hurt");
            Check(_ui.TrainingExchangeText.Contains("未命中") && _ui.TrainingExchangeText.Contains("伤害 0"), "hit_and_miss_result_feedback_visible");
            Check(_ui.TrainingExchangeText.Contains("攻击抽值 未取样") && _ui.TrainingExchangeText.Contains("会心 未计算 / 抽值 未取样") && !_ui.TrainingExchangeText.Contains("抽值 -1"), "miss_sentinels_display_not_sampled_instead_of_false_numbers");
            RequestTraining(TrainingOp.Start); var restart = (await peer.Read(TrainingOp.Start)).Json<TrainingCommandRequest>();
            Check(!_training.Replaying && restart.Revision == 2 && restart.RoundId == "new-round-1", "restart_cancels_animation_and_uses_current_revision");
            await peer.Send(TrainingOp.Reply, Reply(strike.RequestId, TrainingOp.Strike, Round(2, hp: 320, mirror: 277)));
            await Frame(); Check(_pendingTraining?.Id == restart.RequestId, "late_strike_does_not_unlock_restart");
            await peer.Send(TrainingOp.Reply, Reply(restart.RequestId, TrainingOp.Start, Round(3, "new-round-2"))); await Until(() => _pendingTraining is null);
            Check(_trainingReply!.Round!.RoundId == "new-round-2" && _ui.TrainingHpText.Contains("320/320"), "new_round_restores_authoritative_hp");
            _training.Player!.PlayTrainingClip("attack"); await Frame(); await Frame(); _training.Player.PlayTrainingClip("attack");
            Check(_training.Player.TrainingPlaybackPosition < .02, "repeated_same_clip_restarts_at_zero");
            RequestTraining(TrainingOp.Strike); var failing = (await peer.Read(TrainingOp.Strike)).Json<TrainingCommandRequest>();
            await peer.Send(Op.Result, new ActionResult { RequestId = "other-error", RequestOpcode = TrainingOp.Strike, Error = "invalid_training_schema" }); await Frame();
            Check(_pendingTraining?.Id == failing.RequestId, "unmatched_action_error_does_not_unlock_strike");
            await peer.Send(Op.Result, new ActionResult { RequestId = failing.RequestId, RequestOpcode = TrainingOp.Strike, Error = "stale_training_revision" });
            var recovery = (await peer.Read(TrainingOp.StateRequest)).Json<EmptyRequest>();
            await peer.Send(TrainingOp.Reply, Reply(recovery.RequestId, TrainingOp.StateRequest, Round(2))); await Until(() => _pendingTraining is null);
            Check(_trainingReply!.Round!.Revision == 3 && _ui.TrainingHpText.Contains("320/320"), "older_snapshot_cannot_roll_back_visible_state");
            RequestTraining(TrainingOp.Strike); var late = (await peer.Read(TrainingOp.Strike)).Json<TrainingCommandRequest>();
            await Return(peer);
            Check(_ui.Page == "business" && _ui.BusinessDetails.Contains("10400000") && !_training.Replaying && !_training.IsReady && RegistryCount() == 0, "return_restores_business_state_and_removes_render_registry");
            await peer.Send(TrainingOp.Reply, Reply(late.RequestId, TrainingOp.Strike, Round(4, status: "player_won", hp: 320, mirror: 0))); await Frame();
            Check(_ui.Page == "business" && _trainingReply is null, "late_reply_after_return_cannot_reopen_training");
            state = await Enter(peer); await peer.Send(TrainingOp.Reply, Reply(state, TrainingOp.StateRequest, Round(4, status: "player_won", hp: 320, mirror: 0))); await Until(() => _training.IsReady && _pendingTraining is null);
            Check(_training.Mirror!.CurrentClip == "death" && _ui.TrainingRoundText.Contains("本人训练获胜"), "reload_terminal_round_shows_training_end");
            RequestTraining(TrainingOp.Strike); Check(_pendingTraining is null, "terminal_round_cannot_attack");
            RequestTraining(TrainingOp.Start); var deathStart = (await peer.Read(TrainingOp.Start)).Json<TrainingCommandRequest>();
            await peer.Send(TrainingOp.Reply, Reply(deathStart.RequestId, TrainingOp.Start, Round(5, "new-round-3"))); await Until(() => _pendingTraining is null);
            RequestTraining(TrainingOp.Strike); var lethal = (await peer.Read(TrainingOp.Strike)).Json<TrainingCommandRequest>();
            var fatalExchange = new TrainingStrikeView[] { new(1, 400, 65, 22, true, 82, false, 400, 400, 320, 0) };
            await peer.Send(TrainingOp.Reply, Reply(lethal.RequestId, TrainingOp.Strike, Round(6, "new-round-3", "player_won", 320, 0, fatalExchange))); await Until(() => _training.Replaying);
            Check(_training.Player!.CurrentClip == "attack" && _training.Mirror!.CurrentClip == "idle" && _ui.TrainingHpText.Contains("镜像 0/320"), "lethal_authoritative_hp_is_immediate_before_visual_death");
            await Until(() => _training.Mirror!.CurrentClip == "hurt"); Check(!_training.Mirror!.Dead, "lethal_attack_replays_hurt_before_death");
            await Until(() => _training.Mirror!.CurrentClip == "death"); Check(_training.Replaying && _training.Mirror.Dead, "lethal_hurt_transitions_to_full_death_clip");
            await Until(() => !_training.Replaying);
            Check(_training.Mirror.TrainingPlaybackPosition >= clips["death"] - .05 && _ui.TrainingHpText.Contains("镜像 0/320"), "death_clip_finishes_without_restarting_or_altering_hp");
            RequestTraining(TrainingOp.Start); var counterStart = (await peer.Read(TrainingOp.Start)).Json<TrainingCommandRequest>();
            await peer.Send(TrainingOp.Reply, Reply(counterStart.RequestId, TrainingOp.Start, Round(7, "new-round-4"))); await Until(() => _pendingTraining is null);
            RequestTraining(TrainingOp.Strike); var counter = (await peer.Read(TrainingOp.Strike)).Json<TrainingCommandRequest>();
            var counterExchange = new TrainingStrikeView[] { new(1, 0, 65, 91, false, -1, false, 0, 0, 320, 320), new(2, 400, 60, 12, true, 80, false, 400, 400, 320, 0) };
            await peer.Send(TrainingOp.Reply, Reply(counter.RequestId, TrainingOp.Strike, Round(8, "new-round-4", "mirror_won", 0, 320, counterExchange))); await Until(() => _training.Replaying);
            Check(_training.Player!.CurrentClip == "attack" && _training.Mirror!.CurrentClip == "idle", "two_way_exchange_starts_with_player_even_when_player_will_lose");
            await Until(() => _training.Mirror!.CurrentClip == "attack"); Check(_training.Player.CurrentClip == "idle", "missed_player_attack_precedes_mirror_counterattack");
            await Until(() => _training.Player.CurrentClip == "hurt"); await Until(() => _training.Player.CurrentClip == "death"); await Until(() => !_training.Replaying);
            Check(_training.Player.Dead && _training.Mirror!.CurrentClip == "idle" && _ui.TrainingRoundText.Contains("镜像训练获胜"), "mirror_counterattack_hurt_death_finishes_training_only");
            Logout(); var logout = (await peer.Read(Op.Logout)).Json<EmptyRequest>(); await Until(() => _training.ActiveLoads == 0);
            Check(_ui.Page == "login" && !_training.IsReady && RegistryCount() == 0 && _training.CreatedScenes == _training.ReleasedScenes, "logout_cleans_actors_clips_and_render_registry");
            await peer.Send(Op.Result, new ActionResult { RequestId = logout.RequestId, RequestOpcode = Op.Logout, Success = true }); await Until(() => !_logoutPending);
        }
        var gate = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously); bool waiting = false;
        _training.BeforePublish = _ => { waiting = true; return gate.Task; };
        using (var peer = await Begin())
        {
            string state = await Enter(peer); await Until(() => waiting); _connection.Notices.Enqueue("training-test-disconnect"); _Process(0); gate.SetResult(); await Until(() => _training.ActiveLoads == 0);
            Check(_ui.Page == "login" && !_training.IsReady && RegistryCount() == 0 && _training.CreatedScenes == _training.ReleasedScenes, "disconnect_before_publish_cleans_candidate_and_prevents_late_scene");
        }
        _training.BeforePublish = null;
        _training.VerifyOverride = (_, _) => Task.FromException(new InvalidDataException("injected_hash_failure"));
        using (var peer = await Begin())
        {
            EnterTraining(); await peer.Read(BusinessOp.NpcClose); await Until(() => _training.Phase == "failed" && _training.ActiveLoads == 0);
            Check(!_training.IsReady && !_training.Replaying && _pendingTraining is null && RegistryCount() == 0, "asset_integrity_failure_leaves_no_scene_pending_or_animation");
            await Return(peer); Check(_ui.Page == "business", "asset_failure_can_return_to_true_business_state"); ConnectionLost();
        }
        _training.VerifyOverride = null;
        string report = JsonSerializer.Serialize(new { assertions, clips, createdScenes = _training.CreatedScenes, releasedScenes = _training.ReleasedScenes, engine = Engine.GetVersionInfo()["string"].AsString(), limits = "scripted loopback transport and real local original models; real server and mouse acceptance separate" }, new JsonSerializerOptions { WriteIndented = true });
        string output = OS.GetEnvironment("TRAINING_QA_REPORT"); if (output.Length > 0) File.WriteAllText(output, report + "\n"); GD.Print(report);
    }
}

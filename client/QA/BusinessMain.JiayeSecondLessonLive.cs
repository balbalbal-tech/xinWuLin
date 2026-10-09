using Godot;
using Jianxia2.Client.SkillVisual;
using Jianxia2.Client.UI;
using Jianxia2.Client.World;
using Jianxia2.Shared;
using System.Text.Json;

namespace Jianxia2.Client.Business;

// QA-only production-controller driver. The private profile must point to an
// unchanged, genuinely earned273+35+279 checkpoint with36 still unlearned.
// Learning, targeting and casting use real retained controls and mouse gestures.
// No injected packets, direct cast/learn method calls, ownership or save edits.
public partial class BusinessMain
{
    private string _jiayeLiveOutput = "", _jiayeLiveStep = "initialization";
    private readonly List<string> _jiayeLiveChecks = [];
    private readonly List<object> _jiayeLiveTimeline = [];
    internal async Task RunJiayeSecondLessonLiveAcceptance()
    {
        _jiayeLiveOutput = OS.GetEnvironment("JIAYE_LIVE_OUTPUT");
        string profile = OS.GetEnvironment("JIAYE_LIVE_PROFILE");
        if (_jiayeLiveOutput.Length == 0 || profile.Length == 0) throw new InvalidOperationException("private_earned_fixture_and_output_required");
        Directory.CreateDirectory(_jiayeLiveOutput);
        using var auth = JsonDocument.Parse(File.ReadAllText(profile));
        JsonElement Auth(string name) => auth.RootElement.EnumerateObject().Single(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase)).Value;
        string username = Auth("username").GetString()!, password = Auth("password").GetString()!;
        uint character = Auth("characterId").GetUInt32();
        var events = new List<ActiveSkillEvent>();
        var clips = new List<(int Skill, string Clip)>();
        void Check(bool value, string name)
        {
            _jiayeLiveStep = name;
            if (!value) throw new InvalidOperationException(name);
            _jiayeLiveChecks.Add(name); GD.Print("PASS JIAYE_LIVE " + name);
        }
        void Save(string name, object data) => File.WriteAllText(Path.Combine(_jiayeLiveOutput, name), JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true }) + "\n");
        async Task Frames(int count = 3) { for (int i = 0; i < count; i++) await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); }
        async Task Until(Func<bool> condition, string name, double seconds = 120)
        {
            _jiayeLiveStep = name; var deadline = DateTime.UtcNow.AddSeconds(seconds);
            while (!condition()) { if (DateTime.UtcNow > deadline) throw new TimeoutException(name); await Frames(1); }
        }
        IEnumerable<Node> Nodes(Node node) => new[] { node }.Concat(node.GetChildren().SelectMany(Nodes));
        Button Find(string name) => Nodes(_ui).OfType<Button>().Single(b => b.Name == name && b.IsVisibleInTree());
        bool Shown(string name) => Nodes(_ui).OfType<Button>().Any(b => b.Name == name && b.IsVisibleInTree());
        void Down(Vector2 point) => GetViewport().PushInput(new InputEventMouseButton { ButtonIndex = MouseButton.Left, ButtonMask = MouseButtonMask.Left, Pressed = true, Position = point, GlobalPosition = point }, true);
        void Up(Vector2 point) => GetViewport().PushInput(new InputEventMouseButton { ButtonIndex = MouseButton.Left, Pressed = false, Position = point, GlobalPosition = point }, true);
        async Task Click(Vector2 point, string name)
        {
            Check(GetViewport().GetVisibleRect().HasPoint(point), "viewport_point_" + name);
            _jiayeLiveTimeline.Add(new { utc = DateTimeOffset.UtcNow, ticks = Time.GetTicksMsec(), kind = "pointer", name, x = point.X, y = point.Y });
            GetViewport().GuiReleaseFocus(); GetViewport().PushInput(new InputEventMouseMotion { Position = point, GlobalPosition = point }, true);
            Down(point); await Frames(1); Up(point); await Frames();
        }
        async Task Press(string name)
        {
            var button = Find(name); Check(!button.Disabled, "retained_control_enabled_" + name);
            await Click(button.GetGlobalTransformWithCanvas() * (button.Size / 2), name);
        }
        async Task KeyPress(Key key)
        {
            GetViewport().PushInput(new InputEventKey { Pressed = true, Keycode = key }, true); await Frames(1);
            GetViewport().PushInput(new InputEventKey { Pressed = false, Keycode = key }, true); await Frames();
        }
        async Task Capture(string name)
        {
            if (DisplayServer.GetName() == "headless") return;
            await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
            using var pixels = GetViewport().GetTexture().GetImage();
            Check(pixels.SavePng(Path.Combine(_jiayeLiveOutput, name + ".png")) == Error.Ok, "captured_" + name);
        }
        async Task Stable()
        {
            await Until(() => _adventureMovement is { Moving: false, Saved: true } && _pendingAdventureMovement is null && HasOrdinaryCombatOwnership &&
                _activeSkillState is { Saved: true, PendingCastId: "" } && _pendingActiveSkill is null && _pendingOrdinaryCombat is null && _pendingStarterStory is null &&
                _pendingNoviceHunting is null && _rabbitTrainingState?.Revision == _activeSkillState.PlayerRevision, "current_production_authorities_settled");
            await Frames();
        }
        async Task Login()
        {
            Authenticate(username, password, false); await Until(() => _authenticated && _ui.Page == "characters", "actual_authentication");
            Send(Op.CharacterSelect, new CharacterSelectRequest { CharacterId = character });
            await Until(() => _inAdventure && _adventure.IsReady && _rabbitTrainingState is { Adopted: true } && _activeSkillState?.RabbitTargets.Count == 10, "actual_world_and_genuine279_targets");
            await Stable();
        }
        async Task MoveNear(Vec3 target)
        {
            MoveAdventure(new Vec3(target.X + .65f, target.Y, target.Z));
            await Stable(); Check(Vec3.Distance(_adventureMovement!.Position, target) <= 1.5, "canonical_range_after_production_movement");
        }
        string Resources() => JsonSerializer.Serialize(new { _activeSkillState!.Gas, _activeSkillState.NextCastSequence, _activeSkillState.CooldownUntilMs,
            _activeSkillState.PendingCastId, _activeSkillState.LastEventId, practice = _activeSkillState.Target,
            rabbits = _activeSkillState.RabbitTargets.Select(t => new { t.EntityId, t.Hp, t.Revision, t.Lifecycle }) });
        async Task SelectPractice()
        {
            string before = Resources();
            await Click(_adventure.OrdinaryActiveSkillScreenPoint ?? throw new InvalidOperationException("practice_point_missing"), "practice_selection");
            Check(_ordinaryTargetSelected && _ordinaryRabbitSelection is null && _adventure.ActiveSkillMonster?.ModelPath == ActiveSkillMonsterAssets.Model, "pointer_selects_actual_practice_target");
            Check(Resources() == before, "practice_selection_has_no_authority_mutation");
        }
        async Task SelectRabbit(int id)
        {
            string before = Resources(); var actor = _adventure.NoviceHuntingActors[id];
            await Click(_adventure.NoviceHuntingScreenPoint(id) ?? throw new InvalidOperationException("rabbit_point_missing"), "rabbit_selection_" + id);
            Check(_ordinaryTargetSelected && _ordinaryRabbitSelection?.LocalId == id && ReferenceEquals(_adventure.ActiveSkillMonster, actor), "pointer_borrows_exact_existing_rabbit_" + id);
            Check(Resources() == before, "rabbit_selection_has_no_authority_mutation_" + id);
        }
        ActiveSkillEventObservedForQa = e =>
        {
            events.Add(e);
            if (e.Kind == "Cast") clips.Add((e.RootSkillId, _adventure.Player?.CurrentClip ?? ""));
            _jiayeLiveTimeline.Add(new { utc = DateTimeOffset.UtcNow, ticks = Time.GetTicksMsec(), kind = "validated_live_event", e, casterClip = _adventure.Player?.CurrentClip, targetClip = _adventure.ActiveSkillMonster?.CurrentClip,
                impacts = _adventure.ActiveSkillVisual?.ImpactCount, jiayeSounds = _adventure.ActiveSkillVisual?.JiayeHitSoundCount });
            Save("validated-live-events.json", events);
        };
        await Login();
        Check(_ordinaryCombatState!.Learned.SequenceEqual(new[] { new CombatLearnedSkill(35, 1, 1) }) && _activeSkillState!.LearnedSkills is null, "genuine35_only_checkpoint_no36_grant");
        Check(_activeSkillState!.Gas >= 7 && _activeSkillState.Target is { Hp: > 100, Lifecycle: "alive" }, "unchanged_finite_gas_and_live_practice_fixture");
        Check(_adventure.Player?.ModelPath == TrainingAssets.Model, "original_male1_actor");
        await KeyPress(Key.F5); await Until(() => _ui.OrdinarySkillsOpen && _pendingOrdinaryCombat is null, "original_skill_journal_before_learning");
        Check(Shown("OrdinaryCombatOwned35") && !Shown("OrdinaryCombatOwned36") && !Shown("OrdinaryCombatCast36_0"), "old35_row_and_slot_only_before_second_lesson");
        await Capture("01-original35-before-learning"); await KeyPress(Key.Escape); await Stable();
        ApproachStarterNpc("martial-teacher");
        await Until(() => _starterStoryReply?.Menu is { NpcKey: "martial-teacher" } && _pendingStarterStory is null && Shown("OrdinaryCombatLessonOpen36"), "actual_teacher_second_lesson_choice");
        await Capture("02-original-teacher-second-choice"); await Press("OrdinaryCombatLessonOpen36");
        await Until(() => _ordinaryCombatState is { CanLearn: true, Saved: true, OfferedSkillId: 36 } && _pendingOrdinaryCombat is null, "current_teacher36_offer_token");
        string beforeLearning = Resources(); int gasBeforeLearning = _activeSkillState!.Gas!.Value;
        await Capture("03-free_second_lesson_source_dialogue"); await Press("OrdinaryCombatLearn36");
        await Until(() => HasOrdinaryCombatOwnership && _pendingOrdinaryCombat is null && _activeSkillState is { LearnedSkills.Count: 2 } && _pendingActiveSkill is null, "saved36_learning_and_shared_active_state");
        Check(_ordinaryCombatState!.Learned.SequenceEqual(new[] { new CombatLearnedSkill(35, 1, 1), new CombatLearnedSkill(36, 1, 1) }), "only35_and36_L1_owned");
        Check(Resources() == beforeLearning && _activeSkillState!.Gas == gasBeforeLearning, "learning36_preserves_gas_sequence_cooldown_target_and_events");
        await Press("OrdinaryCombatLessonClose"); await Stable();
        for (int repeat = 0; repeat < 2; repeat++)
        {
            await KeyPress(Key.F5); await Until(() => _ui.OrdinarySkillsOpen && _pendingOrdinaryCombat is null, "two_skill_journal_refresh_" + repeat);
            Check(Shown("OrdinaryCombatOwned35") && Shown("OrdinaryCombatOwned36"), "original_two_rows_visible_" + repeat);
            await Press("OrdinaryCombatOwned36"); await Capture("04-owned36-detail-" + repeat);
            await Press("OrdinaryCombatOwned35"); await Capture("05-owned35-regression-" + repeat);
            await KeyPress(Key.Escape); await Stable();
        }
        var slot35 = Nodes(_ui).OfType<Control>().Single(n => n.Name == "OrdinaryCombatSourceSlot" && n.IsVisibleInTree());
        var slot36 = Nodes(_ui).OfType<Control>().Single(n => n.Name == "OrdinaryCombatSourceSlot36" && n.IsVisibleInTree());
        var icon35 = SourcePrefabView.ChildComponent<SourcePrefabImage>(slot35, "$Icon")!.Texture as AtlasTexture;
        var icon36 = SourcePrefabView.ChildComponent<SourcePrefabImage>(slot36, "$Icon")!.Texture as AtlasTexture;
        Check(icon35 is not null && icon36 is not null && icon36.Region == new Rect2(710, 1202, 48, 48) && icon35.Region != icon36.Region, "original_distinct35_36_icon_pixels");
        Check(slot35.Position != slot36.Position, "distinct_authored_skill_slots"); await Capture("06-original_two_slot_hud");
        bool nativeVideo = DisplayServer.GetName() != "headless" && OS.GetEnvironment("JIAYE_LIVE_NATIVE_VIDEO") == "1";
        if (nativeVideo)
        {
            var position = DisplayServer.WindowGetPosition(); var size = DisplayServer.WindowGetSize();
            Save("capture-region.json", new { x = position.X, y = position.Y, width = size.X, height = size.Y, viewportOnly = true });
            Save("capture-ready.json", new { utc = DateTimeOffset.UtcNow, credentialsExcluded = true });
            await Until(() => File.Exists(Path.Combine(_jiayeLiveOutput, "capture-started.json")), "native_viewport_recording_first_frame_before_gameplay", 30);
        }

        async Task<bool> CastFromSlot(int skill, string name)
        {
            await Until(() => CanSendActiveSkill(ActiveSkillOp.Cast) && !Find("OrdinaryCombatCast0").Disabled && !Find("OrdinaryCombatCast36_0").Disabled, name + "_one_shared_cooldown_ready");
            int first = events.Count, gas = _activeSkillState!.Gas!.Value; long sequence = _activeSkillState.NextCastSequence;
            var adapter = _adventure.ActiveSkillVisual!; int sounds = adapter.JiayeHitSoundCount, impacts = adapter.ImpactCount;
            bool renderedChant = false, renderedHurt = false;
            var retainedFrames = new List<(string File, Image Pixels)>();
            async Task CaptureCastRasters()
            {
                if (DisplayServer.GetName() == "headless") return;
                // Observe actual frames for this bounded cast; no reconstructed
                // timeline, interpolation or synthetic sound is added.
                var deadline = DateTime.UtcNow.AddSeconds(2.5);
                while (DateTime.UtcNow < deadline)
                {
                    await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
                    string? clip = _adventure.Player?.CurrentClip;
                    int liveParticles = _adventure.ActiveSkillMonster is {} target ? skill == 36
                        ? Nodes(target).OfType<JiayeMeshImpact>().Sum(i => i.VisibleCount)
                        : Nodes(target).OfType<LuohanMeshImpact>().Sum(i => i.VisibleCount) : 0;
                    string? file = null;
                    if (!renderedChant && events.Skip(first).Any(e => e.Kind == "Cast" && e.RootSkillId == skill) && clip == (skill == 36 ? JiayeSourceData.ClipName : LuohanSourceData.ClipName))
                    { renderedChant = true; file = name + "-actual-action.png"; }
                    else if (!renderedHurt && liveParticles > 0 && events.Skip(first).Any(e => e.Kind == "Hurt" && e.StageSkillId == skill))
                    { renderedHurt = true; file = name + "-actual-root-hurt.png"; }
                    if (file is not null)
                    {
                        // PNG compression is deferred until after the cast. It
                        // must not stall the source's0.2s particle lifetime.
                        retainedFrames.Add((file, GetViewport().GetTexture().GetImage()));
                        object? placement = null;
                        if (renderedHurt && skill == 36 && _adventure.ActiveSkillMonster is {} defender)
                        {
                            var effect = Nodes(defender).OfType<JiayeMeshImpact>().Single(i => !i.Finished);
                            var socket = defender.ResolveSourceSocket(JiayeSourceData.HitSocket)!;
                            var camera = Nodes(_adventure).OfType<Camera3D>().Single(c => c.Current);
                            Vector2 screenSocket = camera.UnprojectPosition(socket.GlobalPosition);
                            var source = JiayeSourceData.Load();
                            placement = new { socket = JiayeSourceData.HitSocket, policy = effect.PlacementDiagnostic,
                                actorWorld = defender.GlobalPosition.ToString(), rootLocal = effect.Position.ToString(), rootWorld = effect.GlobalPosition.ToString(),
                                socketWorld = socket.GlobalPosition.ToString(), screenSocket = screenSocket.ToString(),
                                emitters = effect.Samples().Where(s => s.Visible).Select(s => {
                                    var layer = source.Layers.Single(l => l.Id == s.Layer);
                                    Vector2 screen = camera.UnprojectPosition(s.Position);
                                    Vector3 expected = effect.GlobalTransform * layer.Position;
                                    return new { s.Layer, s.Particle, world = s.Position.ToString(), screen = screen.ToString(),
                                        screenDeltaFromSocket = (screen - screenSocket).ToString(), originalReflectedLocal = layer.Position.ToString(),
                                        errorFromAuthoredWorldChain = s.Position.DistanceTo(expected) };
                                }).ToArray() };
                        }
                        _jiayeLiveTimeline.Add(new { utc = DateTimeOffset.UtcNow, ticks = Time.GetTicksMsec(), kind = "actual_post_draw_frame", file, skill, clip, liveParticles,
                            eventId = _activeSkillState?.LastEventId, jiayeHitSoundCalls = adapter.JiayeHitSoundCount, audibleOutputVerified = false, placement });
                    }
                }
            }
            var rasterTask = CaptureCastRasters();
            string control = skill == 36 ? "OrdinaryCombatCast36_0" : "OrdinaryCombatCast0";
            string other = skill == 36 ? "OrdinaryCombatCast0" : "OrdinaryCombatCast36_0";
            await Press(control);
            await Until(() => _pendingActiveSkill is null && _activeSkillState?.NextCastSequence == sequence + 1, name + "_actual_cast_acceptance");
            Check(_activeSkillState!.Gas == gas - 1 && events.Skip(first).Count(e => e.Kind == "Cast") == 1, name + "_single_cast_shared_gas_debit");
            Check(_activeSkillState.PendingCastId.Length > 0 && Find(control).Disabled && Find(other).Disabled, name + "_both_slots_disabled_by_one_pending_cast");
            Check(clips.Last() == (skill, skill == 36 ? JiayeSourceData.ClipName : LuohanSourceData.ClipName), name + "_original_distinct_action_at_live_cast");
            var blocked = Find(other); await Click(blocked.GetGlobalTransformWithCanvas() * (blocked.Size / 2), name + "_opposite_slot_during_pending");
            await Until(() => _activeSkillState?.PendingCastId == "", name + "_root_and_child_terminal");
            Check(_activeSkillState!.NextCastSequence == sequence + 1 && _activeSkillState.Gas == gas - 1, name + "_opposite_pending_click_cannot_cast_or_refill");
            Check(_activeSkillCooldown.RemainingMs > 0 && Find(control).Disabled && Find(other).Disabled, name + "_shared_cooldown_outlives_pending");
            await Click(blocked.GetGlobalTransformWithCanvas() * (blocked.Size / 2), name + "_opposite_slot_during_cooldown");
            Check(_activeSkillState.NextCastSequence == sequence + 1 && _activeSkillState.Gas == gas - 1, name + "_opposite_cooldown_click_cannot_cast");
            var cast = events.Skip(first).Single(e => e.Kind == "Cast"); var records = events.Where(e => e.CastId == cast.CastId).ToArray();
            int rootHurt = records.Count(e => e.Kind == "Hurt" && e.StageSkillId == skill);
            Check(adapter.ImpactCount - impacts == rootHurt && adapter.JiayeHitSoundCount - sounds == (skill == 36 ? rootHurt : 0), name + "_only_real_root_hurt_has_matching_effect_sound");
            Check(records.Where(e => e.StageSkillId != skill).All(e => e.SourcePresentationId == 0), name + "_children_no_cloned_root_presentation");
            await rasterTask;
            foreach (var frame in retainedFrames)
            {
                using var pixels = frame.Pixels;
                Check(pixels.SavePng(Path.Combine(_jiayeLiveOutput, frame.File)) == Error.Ok, "actual_raster_" + frame.File);
            }
            Check(DisplayServer.GetName() == "headless" || renderedChant && (rootHurt == 0 || renderedHurt), name + "_actual_action_and_committed_hurt_rasters");
            await Stable();
            return rootHurt > 0;
        }
        // Check both target-selection directions before any cast can legitimately
        // kill the finite-HP practice target or rabbit. Selection is mutation-free.
        const int firstRabbit = 6;
        Check(_activeSkillState!.RabbitTargets.Single(t=>t.EntityId==firstRabbit).Hp==50,"genuine_unobscured_rabbit6_for35_regression");
        await MoveNear(_activeSkillState.RabbitTargets.Single(t => t.EntityId == firstRabbit).Position);
        await SelectRabbit(firstRabbit); var borrowed = _adventure.NoviceHuntingActors[firstRabbit];
        await SelectPractice(); Check(GodotObject.IsInstanceValid(borrowed) && !borrowed.IsQueuedForDeletion(), "practice_switch_preserves_borrowed_rabbit");
        await SelectRabbit(firstRabbit); Check(ReferenceEquals(_adventure.ActiveSkillMonster, borrowed), "switch_back_preserves_exact_rabbit_actor");
        await MoveNear(_activeSkillState.Target!.Position); await SelectPractice();
        bool practiceHit = false;
        for (int attempt = 0; attempt < 3 && !practiceHit && _activeSkillState!.Target!.Hp > 0; attempt++) practiceHit = await CastFromSlot(36, "07-practice36-" + attempt);
        Check(practiceHit, "genuine36_practice_root_hit_with_original_presentation");
        // The fixture's practiceHP120 is finite. Use a genuinely untouched rabbit
        // for the35 regression rather than editing/reviving a target after36.
        await MoveNear(_activeSkillState!.RabbitTargets.Single(t => t.EntityId == firstRabbit).Position); await SelectRabbit(firstRabbit);
        await CastFromSlot(35, "08-rabbit35-regression");
        const int rabbitId = 2;
        Check(_activeSkillState!.RabbitTargets.Single(t=>t.EntityId==rabbitId).Hp==50,"genuine_unobscured_untouched_rabbit2_for36");
        var rabbitPosition = _activeSkillState.RabbitTargets.Single(t => t.EntityId == rabbitId).Position;
        await MoveNear(rabbitPosition); await SelectRabbit(rabbitId);
        bool rabbitHit = false;
        for (int attempt = 0; attempt < 3 && !rabbitHit && CurrentActiveSkillTarget(_activeSkillState!)!.Hp > 0; attempt++) rabbitHit = await CastFromSlot(36, "09-rabbit36-" + attempt);
        Check(rabbitHit, "genuine36_rabbit_root_hit_with_original_presentation");
        for (int attempt = 0; attempt < 2 && CurrentActiveSkillTarget(_activeSkillState!)!.Hp > 0 && _activeSkillState!.Gas > 0; attempt++)
            await CastFromSlot(36, "09b-rabbit36-terminal-" + attempt);
        Check(CurrentActiveSkillTarget(_activeSkillState!) is { Hp: 0, Lifecycle: "dead" } && _adventure.ActiveSkillMonster is { Dead: true, CurrentClip: "death" }, "genuine36_terminal_rabbit_and_original_death_pose");
        await Capture("09c-original-rabbit-death");
        Check(_activeSkillState!.Gas == gasBeforeLearning - events.Count(e => e.Kind == "Cast"), "all35_36_casts_share_one_finite_unfilled_gas_pool");
        await Until(() => _activeSkillState!.Target!.FetterCount == 0 && _activeSkillState.RabbitTargets.All(t => t.FetterCount == 0), "natural_status_expiry_before_relogin_comparison");
        await Stable();
        if (nativeVideo)
        {
            Save("capture-complete.json", new { utc = DateTimeOffset.UtcNow, gameplayComplete = true });
            await Until(() => File.Exists(Path.Combine(_jiayeLiveOutput, "capture-stopped.json")), "native_video_stopped_before_authentication_screen", 30);
        }
        string finalResources = Resources(); int finalEvents = events.Count;
        var point = _adventure.NoviceHuntingScreenPoint(rabbitId)!.Value; Down(point);
        Logout(); await Until(() => !_authenticated && !_logoutPending && _ui.Page == "login", "actual_logout_retires_context");
        await Login(); Up(_adventure.NoviceHuntingScreenPoint(rabbitId)!.Value); await Frames();
        Check(_ordinaryCombatState!.Learned.Count == 2 && _activeSkillState!.LearnedSkills?.Count == 2, "relogin_retains_genuine_two_skill_ownership");
        Check(Resources() == finalResources, "relogin_no_refill_cast_reset_or_target_reset");
        Check(events.Count == finalEvents && _adventure.ActiveSkillVisual is { ChantCount: 0, ImpactCount: 0, JiayeHitSoundCount: 0 }, "relogin_no_historical_action_effect_or_sound_replay");
        Check(!_ordinaryTargetSelected && !_ordinaryTargetPressed, "old_session_pointer_release_cannot_attack_or_select");
        await Capture("10-relogin-two-skills-no-replay");
        Save("timeline.json", _jiayeLiveTimeline);
        Save("report.json", new { passed = true, count = _jiayeLiveChecks.Count, checks = _jiayeLiveChecks, rendered = DisplayServer.GetName() != "headless", events,
            gasBeforeLearning, finalGas = _activeSkillState.Gas, originalGsExecuted = false, nativeVideo, audibleOutputVerified = false,
            soundEvidence = "Original jyt resource and committed-root-Hurt runtime playback binding only. Silent captures do not prove audible output.",
            scope = "Genuine earned273+35+279 checkpoint; production authentication/controller/TCP and original retained teacher/skill controls. Actual mouse gestures learn36 and cast both roots. No profile edits, grants, injected packets or direct cast/learn invocation." });
        GD.Print("JIAYE_LIVE_PASS " + _jiayeLiveChecks.Count);
    }
    internal void WriteJiayeSecondLessonFailure(Exception error)
    {
        if (_jiayeLiveOutput.Length == 0) return;
        Directory.CreateDirectory(_jiayeLiveOutput);
        File.WriteAllText(Path.Combine(_jiayeLiveOutput, "report.json"), JsonSerializer.Serialize(new {
            passed = false, errorType = error.GetType().Name, step = _jiayeLiveStep, checks = _jiayeLiveChecks, timeline = _jiayeLiveTimeline
        }, new JsonSerializerOptions { WriteIndented = true }));
    }
}

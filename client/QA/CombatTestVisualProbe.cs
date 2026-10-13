using Godot;
using System.Text.Json;
using Jianxia2.Client.Business;
using Jianxia2.Client.SkillVisual;
using Jianxia2.Client.World;
using Jianxia2.Shared;
namespace Jianxia2.Client.QA;

// Synthetic complete Saved receipt groups, real current View/receipt adapter,
// real male1011 and five original target models. No Host or hit formula runs.
public partial class CombatTestVisualProbe : Node3D
{
    private readonly List<string> _checks = [];
    private readonly List<object> _lifetimes = [];
    private string _output = "";
    private int _nonce;
    private void Check(bool pass, string name)
    { if (!pass) throw new InvalidOperationException(name); _checks.Add(name); GD.Print("PASS " + name); }
    private async Task Frames() { await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); }
    private static IEnumerable<Node> Descendants(Node node)
    { yield return node; foreach (Node child in node.GetChildren()) foreach (var nested in Descendants(child)) yield return nested; }
    private static CombatTestCombatSnapshot Combat(CombatTestState state) => state.Combat ?? throw new InvalidDataException("fixture_combat");
    private static CombatTestState Baseline() => new()
    {
        CharacterId = 10, Generation = 1, Enabled = true, Map = 105, ActorRevision = 1, PlayerRevision = 1, Revision = 1,
        Hp = 100, MaxHp = 100, Mana = 100, MaxMana = 100, Stamina = 100, MaxStamina = 100,
        Combat = new() { Epoch = new string('c', 32), RulesSha256 = new string('a', 64), SourceCatalogSha256 = new string('b', 64),
            GsMap = 105, ClientMap = 10008, ServerTimeMs = 1000,
            Monsters = new[] { "小白兔", "小灰兔", "小黑兔", "无赖", "小野猪" }.Select((name, i) => new CombatTestMonsterSnapshot {
                EntityId = 105001 + i, Generation = 1, Revision = 1, TemplateKey = name, SourceKey = "sort" + i, Name = name,
                ModelResource = CombatTestMonsterProjection.ModelForTemplate(name)!, Position = new(.6f + i, 0, 0),
                Level = 1, Hp = 100, MaxHp = 100 }).ToArray() }
    };
    private static CombatTestReply Read(CombatTestState state) => new()
    { RequestId = new string('a', 32), RequestOpcode = CombatTestOp.StateRequest, Saved = true, Accepted = true, State = state };
    private (CombatTestActionRequest Request, CombatTestReply Reply) Cast(CombatTestState before, AdventureMovementState movement,
        int skill, bool lethal = false, bool miss = false, bool playerDeath = false, long targetId = 105001)
    {
        var old = Combat(before); var target = old.Monsters.Single(m => m.EntityId == targetId);
        string nonce = (++_nonce).ToString("x32");
        var request = new CombatTestActionRequest { RequestId = nonce, OperationId = nonce, Action = "cast-skill", Generation = before.Generation,
            ExpectedActorRevision = before.ActorRevision, ExpectedPlayerRevision = before.PlayerRevision, ExpectedTestRevision = before.Revision,
            MovementSession = movement.Session, CombatEpoch = old.Epoch, SkillId = skill, SkillLevel = 1,
            TargetId = target.EntityId, TargetGeneration = target.Generation, ExpectedTargetRevision = target.Revision };
        // These are literal synthetic server observations; no executable damage rule.
        int hpAfter = lethal ? 0 : miss ? target.Hp : target.Hp - 25, playerAfter = playerDeath ? 0 : before.Hp;
        int manaAfter = before.Mana - 10; var events = new List<CombatTestCombatEvent>();
        void Add(string kind, int damage, int hpBefore, int hp, int playerBefore, int playerHp) =>
            events.Add(new(old.LastEventId + events.Count + 1, nonce, kind, skill, 1, targetId, target.Generation,
                damage, hpBefore, hp, playerBefore, playerHp, before.Mana, manaAfter, old.ServerTimeMs + 1000));
        Add("Cast", 0, target.Hp, target.Hp, before.Hp, before.Hp);
        Add(miss ? "Miss" : "Damage", miss ? 0 : target.Hp - hpAfter, target.Hp, hpAfter, before.Hp, before.Hp);
        if (!miss) Add("Hurt", 0, hpAfter, hpAfter, before.Hp, before.Hp);
        if (lethal) Add("Death", 0, 0, 0, before.Hp, before.Hp);
        else if (playerDeath) Add("PlayerDeath", before.Hp, hpAfter, hpAfter, before.Hp, 0);
        Add("Completed", 0, hpAfter, hpAfter, playerAfter, playerAfter);
        var state = before with { ActorRevision = before.ActorRevision + 1, PlayerRevision = before.PlayerRevision + 1,
            Revision = before.Revision + 1, Hp = playerAfter, Mana = manaAfter,
            Combat = old with { ServerTimeMs = old.ServerTimeMs + 1000, Events = events, LastEventId = events[^1].EventId,
                Monsters = old.Monsters.Select(m => m.EntityId == targetId ? m with { Revision = m.Revision + 1, Hp = hpAfter,
                    Lifecycle = hpAfter == 0 ? "dead" : "alive" } : m).ToArray() } };
        return (request, new() { RequestId = nonce, RequestOpcode = CombatTestOp.Command, Accepted = true, Saved = true, State = state });
    }
    public override async void _Ready()
    {
        AdventureView? view = null;
        try
        {
            _output = OS.GetEnvironment("COMBAT_TEST_VISUAL_OUTPUT");
            if (string.IsNullOrEmpty(_output)) throw new InvalidDataException("explicit_visual_probe_output_required");
            Directory.CreateDirectory(_output); AddChild(new SourceRenderOrder());
            await VerifyExactChantRetirement();
            var profile = AdventureMapProfiles.CombatTest;
            var movement = new AdventureMovementState { CharacterId = 10, CharacterGeneration = 1, Session = "visual-fixture",
                GsMap = 105, ClientMap = 10008, PolicyId = profile.Policy, PolicyVersion = profile.Version,
                NavigationSha256 = profile.NavigationHash, Position = new(-.6f, 0, 0), Speed = 4, Saved = true };
            const string mapEpoch = "visual-fixture-map";
            view = new AdventureView(); AddChild(view); view.QaBeginCombatVisual(movement, 1, mapEpoch);
            long epoch = view.LoadEpoch; var history = Cast(Baseline(), movement, 35); var state = history.Reply.State!;
            Check(view.QaCombatVisualReply(Read(state), null, movement, 1, mapEpoch, epoch), "initial_baseline_canonical_applied");
            Check(view.QaVisualAdapter is null && view.QaVisualWatermark == Combat(state).LastEventId, "initial_historical_read_does_not_play_cast");
            Check(view.QaVisualTarget(105001).CurrentClip == "idle", "historical_hurt_does_not_replay_target_reaction");
            Check(view.Player is { NativePresentation: true, SourceMeshCount: 4 }, "actual_male1011_native_meshes");
            Check(view.QaVisualTarget(105001).ModelPath == NoviceHuntingAssets.Model && view.QaVisualTarget(105001).SourceMeshCount > 0, "actual_white_rabbit_native_model");
            foreach (int skill in new[] { 35, 36 })
            {
                var op = Cast(state, movement, skill); int previousChants = view.QaVisualAdapter?.ChantCount ?? 0;
                int previousImpacts = view.QaVisualAdapter?.ImpactCount ?? 0;
                Check(!view.QaCombatVisualReply(op.Reply, op.Request, movement, 1, mapEpoch, epoch + 1), $"skill{skill}_wrong_view_reply_rejected");
                Check(view.QaCombatVisualReply(op.Reply, op.Request, movement, 1, mapEpoch, epoch), $"skill{skill}_current_saved_canonical_applied");
                var adapter = view.QaVisualAdapter ?? throw new InvalidDataException(view.CombatTestVisualDiagnostic);
                var target = view.QaVisualTarget(105001); var caster = view.Player!;
                Check(view.LastCombatTestVisualResult is { CastPlayed: true, ImpactPlayed: true, TargetReactionPlayed: true }, $"skill{skill}_original_modules_played");
                Check(adapter.ChantCount == previousChants + 1 && adapter.ImpactCount == previousImpacts + 1 && adapter.HitSoundCount == previousImpacts + 1, $"skill{skill}_one_chant_impact_sound");
                var stale = adapter.Play(view.LastCombatTestVisualResult!.Receipt with { TargetGeneration = 2 }, caster, 1, target, 1);
                Check(!stale.CastPlayed && !stale.ImpactPlayed && adapter.ChantCount == previousChants + 1, $"skill{skill}_stale_target_generation_no_playback");
                string clip = skill == 35 ? LuohanSourceData.ClipName : JiayeSourceData.ClipName;
                Check(caster.CurrentClip == clip && target.CurrentClip == "hurt", $"skill{skill}_original_cast_and_hurt_clips");
                if (skill == 35)
                {
                    var source = Descendants(caster).OfType<LuohanSourceAnimation>().Single(a => !a.Finished);
                    Check(source.BoundTrackCount == 123, "skill35_original_123_bound_tracks");
                    var before = source.ReadBoundPose("Bip001")!; adapter.Advance(.1);
                    Check(source.Age == .1 && source.ReadBoundPose("Bip001") != before, "skill35_actual_source_pose_advances");
                    Check(Descendants(target).OfType<LuohanMeshImpact>().Any(e => !e.Finished && e.GetParent() == target.ResolveSourceSocket("$hit/0") && e.AllocatedParticleCount == 8), "skill35_real_mesh_effect_at_hit0");
                }
                else
                {
                    var source = Descendants(caster).OfType<JiayeSourceAnimation>().Single(a => !a.Finished);
                    Check(source.BoundTrackCount == 123, "skill36_original_123_bound_tracks");
                    var before = source.ReadBoundPose("Bip001")!; adapter.Advance(.1);
                    Check(source.Age == .1 && source.ReadBoundPose("Bip001") != before, "skill36_actual_source_pose_advances");
                    Check(Descendants(target).OfType<JiayeMeshImpact>().Any(e => !e.Finished && e.GetParent() == target.ResolveSourceSocket("$hit/1") && e.AllocatedParticleCount > 0), "skill36_real_mesh_effect_at_hit1");
                }
                state = op.Reply.State!;
                Check(target.OverheadHealth?.State is { } hp && hp.Hp == Combat(state).Monsters[0].Hp && hp.MaxHp == 100, $"skill{skill}_canonical_hp_not_delayed");
                view.QaCombatVisualReply(Read(state), null, movement, 1, mapEpoch, epoch);
                view.QaCombatVisualReply(op.Reply with { WasReplay = true }, op.Request, movement, 1, mapEpoch, epoch);
                Check(adapter.ChantCount == previousChants + 1 && adapter.ImpactCount == previousImpacts + 1, $"skill{skill}_poll_and_replay_do_not_restart");
                var sounds = Descendants(adapter).OfType<AudioStreamPlayer>().ToArray();
                int soundFinished = 0;
                foreach (var sound in sounds) sound.Finished += () => soundFinished++;
                double soundLength = sounds.Select(a => a.Stream?.GetLength() ?? 0).DefaultIfEmpty(0).Max();
                double originalBudget = soundLength + .05;
                var samplers35 = Descendants(caster).OfType<LuohanSourceAnimation>().ToArray();
                var samplers36 = Descendants(caster).OfType<JiayeSourceAnimation>().ToArray();
                var impacts35 = Descendants(target).OfType<LuohanMeshImpact>().ToArray();
                var impacts36 = Descendants(target).OfType<JiayeMeshImpact>().ToArray();
                adapter.Advance(2);
                Check(samplers35.All(a => a.Finished) && samplers36.All(a => a.Finished), $"skill{skill}_sampler_stops_at_existing_adapter_endpoint");
                Check(impacts35.All(a => a.Finished) && impacts36.All(a => a.Finished), $"skill{skill}_impact_stops_at_original_1_5_seconds");
                ulong waitStart = Time.GetTicksUsec();
                object Lifetime(string phase) => new {
                    skill, phase, originalBudget, wallElapsed = (Time.GetTicksUsec() - waitStart) / 1_000_000d,
                    active = adapter.ActiveVisualCount, soundFinished, explicitVisualAdvance = 2d,
                    processFrames = Engine.GetProcessFrames(), timeScale = Engine.TimeScale,
                    audioDriver = AudioServer.GetDriverName(), mixRate = AudioServer.GetMixRate(),
                    outputLatency = AudioServer.GetOutputLatency(), sinceLastMix = AudioServer.GetTimeSinceLastMix(),
                    untilNextMix = AudioServer.GetTimeToNextMix(),
                    sounds = sounds.Select(a => GodotObject.IsInstanceValid(a) ? new {
                        valid = true, queued = a.IsQueuedForDeletion(), playing = a.Playing, paused = a.StreamPaused,
                        position = (double)a.GetPlaybackPosition(), length = a.Stream?.GetLength() ?? 0 } : new {
                        valid = false, queued = false, playing = false, paused = false, position = 0d, length = 0d }).ToArray(),
                    nodes = Descendants(adapter).Select(n => n.GetType().Name).ToArray() };
                _lifetimes.Add(Lifetime("after_explicit_visual_advance"));
                await ToSignal(GetTree().CreateTimer(originalBudget), SceneTreeTimer.SignalName.Timeout); await Frames();
                _lifetimes.Add(Lifetime("original_scene_timer_returned"));
                // Preserve the existing length + .05 budget. A frame timer that
                // includes pre-creation work must not replace actual elapsed time.
                while ((Time.GetTicksUsec() - waitStart) / 1_000_000d < originalBudget) await Frames();
                _lifetimes.Add(Lifetime("same_wall_budget_reached"));
                Check(adapter.ActiveVisualCount == 0, $"skill{skill}_source_lifetimes_release_nodes");
                Check(soundFinished == sounds.Length, $"skill{skill}_original_audio_finished_signal_observed");
            }
            foreach (long id in new long[] { 105002, 105003, 105004, 105005 })
            {
                var unbound = Cast(state, movement, 35, targetId: id);
                view.QaCombatVisualReply(unbound.Reply, unbound.Request, movement, 1, mapEpoch, epoch); state = unbound.Reply.State!;
                Check(view.LastCombatTestVisualResult is { CastPlayed: true, ImpactPlayed: false, Coverage: "original_cast_only_target_impact_unbound" }, "target" + id + "_cast_only_no_fake_impact");
                view.QaVisualAdapter!.Advance(2); await Frames();
            }
            var lethal = Cast(state, movement, 36, lethal: true);
            view.QaCombatVisualReply(lethal.Reply, lethal.Request, movement, 1, mapEpoch, epoch); state = lethal.Reply.State!;
            var deadTarget = view.QaVisualTarget(105001); var animation = Descendants(deadTarget).OfType<AnimationPlayer>().Single();
            Check(view.LastCombatTestVisualResult is { TargetReactionPlayed: false, TargetDeathPlayed: true } && deadTarget.Dead && deadTarget.CurrentClip == "death", "same_receipt_original_death_without_overwritten_hurt");
            Check(animation.IsPlaying() && animation.CurrentAnimationPosition < .01, "canonical_snapshot_does_not_seek_over_new_death_transition");
            view.QaVisualAdapter!.Advance(2); await Frames();
            // A new fixture is a new scene/generation context, not a client revive.
            var retired = view.QaVisualAdapter; var oldCaster = view.Player!;
            view.QaClearCombatVisual(); await Frames();
            Check(!GodotObject.IsInstanceValid(retired) && !GodotObject.IsInstanceValid(oldCaster), "scene_exit_frees_cast_owner_and_visual_adapter");
            view.QaBeginCombatVisual(movement, 1, mapEpoch); epoch = view.LoadEpoch; state = Baseline();
            view.QaCombatVisualReply(Read(state), null, movement, 1, mapEpoch, epoch);
            var death = Cast(state, movement, 35, playerDeath: true);
            view.QaCombatVisualReply(death.Reply, death.Request, movement, 1, mapEpoch, epoch); state = death.Reply.State!;
            Check(view.QaVisualAdapter!.CasterDeathRetireCount == 1 && !Descendants(view.Player!).OfType<LuohanSourceAnimation>().Any(a => !a.Finished), "player_death_receipt_retires_exact_cast_sampler");
            Check(!view.Player!.Dead && view.LastCombatTestVisualResult!.ImpactPlayed, "receipt_does_not_assign_player_life_and_keeps_confirmed_target_impact");
            view.ApplyWorld(new AdventureWorldState { CharacterId = 10, CharacterGeneration = 1, Sequence = 1, Saved = true,
                GsMap = 105, ClientMap = 10008, PolicyId = movement.PolicyId, PolicyVersion = movement.PolicyVersion,
                NavigationSha256 = movement.NavigationSha256, Movement = movement,
                CombatTestPolicy = CombatTestContract.Policy, Self = new() { CharacterId = 10, CharacterGeneration = 1,
                    AppearanceId = 1011, Gender = "male", Revision = state.PlayerRevision, Hp = 0, MaxHp = 100 } });
            view.QaVisualAdapter.Advance(.2);
            Check(view.Player.Dead && view.Player.CurrentClip == "death", "actual_world_update_owns_player_death_without_sampler_overwrite");
            var remaining = view.QaVisualAdapter; view.QaClearCombatVisual(); await Frames();
            Check(!GodotObject.IsInstanceValid(remaining), "retirement_cancels_live_impact_and_audio_owner");
            Check(!view.QaCombatVisualReply(death.Reply, death.Request, movement, 1, mapEpoch, epoch) && view.QaVisualAdapter is null, "late_old_scene_receipt_never_recreates_visuals");
            view.QueueFree(); await Frames(); view = null;
            Save(true, null); GD.Print("COMBAT_TEST_VISUAL_PROBE_PASS " + _checks.Count); GetTree().Quit(0);
        }
        catch (Exception error)
        {
            if (view is not null && GodotObject.IsInstanceValid(view)) { view.QaClearCombatVisual(); view.QueueFree(); await Frames(); }
            Save(false, error.GetType().Name + ":" + error.Message); GD.PrintErr("COMBAT_TEST_VISUAL_PROBE_FAIL " + error); GetTree().Quit(1);
        }
    }
    private async Task VerifyExactChantRetirement()
    {
        foreach (int skill in new[] { 35, 36 })
        {
            var caster = new ActorView(); AddChild(caster);
            caster.Initialize(20, "", TrainingAssets.Model, Colors.White, nativePresentation: true);
            caster.SetProcess(false); caster.UpdateState(Vector3.Zero, false, false, snap: true);
            var fence = new SkillVisualFence(20, 1, 1);
            Node module;
            Func<long, long, bool> play;
            Action<long> retire;
            Action invalidate;
            if (skill == 35)
            {
                var luohan = new LuohanUnityVisuals { AutomaticAdvance = false }; AddChild(luohan); module = luohan;
                Check(luohan.Activate(fence), "skill35_retirement_module_activated");
                play = (cast, e) => luohan.PlayChant(fence, cast, e, caster); retire = luohan.RetireChant; invalidate = luohan.Invalidate;
            }
            else
            {
                var jiaye = new JiayeUnityVisuals { AutomaticAdvance = false }; AddChild(jiaye); module = jiaye;
                Check(jiaye.Activate(fence), "skill36_retirement_module_activated");
                play = (cast, e) => jiaye.PlayChant(fence, cast, e, caster); retire = jiaye.RetireChant; invalidate = jiaye.Invalidate;
            }
            string clip = skill == 35 ? LuohanSourceData.ClipName : JiayeSourceData.ClipName;
            Check(play(1, 1) && play(2, 2), $"skill{skill}_next_cast_acquires_original_sampler");
            retire(1);
            Check(caster.CurrentClip == clip && (skill == 35 ?
                Descendants(caster).OfType<LuohanSourceAnimation>().Count(a => !a.Finished) == 1 :
                Descendants(caster).OfType<JiayeSourceAnimation>().Count(a => !a.Finished) == 1), $"skill{skill}_old_cast_retirement_does_not_stop_next_cast");
            caster.UpdateState(caster.Position, false, true); retire(2);
            Check(caster.Dead && caster.CurrentClip == "death", $"skill{skill}_retire_after_authority_death_never_restores_idle");
            caster.QueueFree(); await Frames();
            // Keep an actual active module record while its native actor exits.
            // A fresh actor is a fixture replacement, never a production revive.
            caster = new ActorView(); AddChild(caster);
            caster.Initialize(20, "", TrainingAssets.Model, Colors.White, nativePresentation: true);
            caster.SetProcess(false); caster.UpdateState(Vector3.Zero, false, false, snap: true);
            Check(play(3, 3), $"skill{skill}_active_sampler_before_native_exit");
            caster.QueueFree(); await Frames();
            // A late presentation retirement must use Valid checks, never access
            // a freed native actor or resurrect its original source sampler.
            retire(3); invalidate(); module.QueueFree(); await Frames();
            Check(!GodotObject.IsInstanceValid(caster) && !GodotObject.IsInstanceValid(module), $"skill{skill}_retirement_after_native_free_is_safe");
        }
    }
    private void Save(bool passed, string? error)
    {
        if (string.IsNullOrEmpty(_output)) return;
        File.WriteAllText(Path.Combine(_output, "result.json"), JsonSerializer.Serialize(new { passed, error,
            checks = _checks.Count, assertions = _checks, lifetimes = _lifetimes, scope = "synthetic-saved-receipts-real-original-models-production-view-adapter",
            realHost = false, originalMapGeometry = false, screenRenderedPixels = false, audioAudibilityVerified = false,
            producer = CombatTestRuntimeProducer.Capture(GetType().Assembly) }, new JsonSerializerOptions { WriteIndented = true }));
    }
}

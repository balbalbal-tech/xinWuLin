using Godot;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Security.Cryptography;
using System.Text;
using Jianxia2.Shared;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual;
using Jianxia2.Client.SkillVisual.Zhanmo;
using Jianxia2.Client.SkillVisual.Fengmo;
namespace Jianxia2.Client.QA;

// Small native source/owner/receipt probe. Synthetic Saved replies, no UI/TCP or pixel/hearing claim.
public partial class FengmoNodesProbe : Node3D
{
    private readonly List<string> _checks = [];
    private void Check(bool value, string label)
    { if (!value) throw new InvalidDataException("fengmo_probe:" + label); _checks.Add(label); GD.Print("PASS FENGMO " + label); }
    private void Rejects(Action action, string label)
    { bool rejected = false; try { action(); } catch (Exception e) when (e is InvalidDataException or JsonException or ArgumentException) { rejected = true; } Check(rejected, label); }
    private static IEnumerable<Node> Nodes(Node n)
    { yield return n; foreach (Node c in n.GetChildren()) foreach (Node d in Nodes(c)) yield return d; }
    private ActorView Actor(Node3D root, uint id, string model)
    { var a = new ActorView(); root.AddChild(a); a.Initialize(id, "", model, Colors.White, true); a.UpdateState(Vector3.Zero, false, false, true); return a; }
    private void Profiles()
    {
        Check(OriginalSkillUiProjection.Career(1, 2) is { Id: 1 } && OriginalSkillUiProjection.Study(1, 5) is { Id: 105, ClientSkillId: 11040 }, "original_shaolin_sujia_slot105");
        byte[] bytes = AssetFile.Read(ProjectSettings.GlobalizePath("res://"), FengmoPresentationProfile.ProfilePath, CancellationToken.None, 1_500_000);
        var data = FengmoPresentationProfile.Parse(bytes);
        Check(data.IsFengmo && !data.IsYangyan && !data.IsTumo && !data.IsRanmu && data.AppearanceId == 1011 && data.ClipName == "skill_sl_1011_m1" && data.Tracks.Count == 123 && data.Tracks.Sum(t => t.Original.GetProperty("Keys").GetArrayLength()) == 1029, "exact_m1_123tracks_1029keys");
        Check(data.SourceKeyExtent == 1.0333334 && data.PlaybackDurationSeconds == 1.0333334 && data.CastOffsetMilliseconds == 600 && data.OriginalClipSettings.GetProperty("m_StopTime").GetDouble() == 1, "complete_tail_and_distinct_stop600ms");
        void Mutate(Action<JsonNode> change, string label)
        { var root = JsonNode.Parse(bytes)!; change(root); Rejects(() => FengmoPresentationProfile.Parse(JsonSerializer.SerializeToUtf8Bytes(root)), label); }
        Mutate(r => r["GsRootId"] = 162, "reject_derived162");
        Mutate(r => r["UnitySpellId"] = 1038, "reject_wrong_client_identity");
        Mutate(r => r["AppearanceId"] = 10212, "reject_female_reuse");
        Mutate(r => r["Clip"] = "skill_sl_1005_m1", "reject_substitute_clip");
        Mutate(r => r["DefaultNominalCastOffsetMs"] = 633, "reject_inherited633ms");
        Mutate(r => r["DefaultStageDurationsMs"]![1] = 666, "reject_inherited666ms");
        Mutate(r => r["PlaybackDurationSeconds"] = 1, "reject_cut_tail_at_stop1");
        Mutate(r => r["DefaultNominalEndMs"] = 1000, "reject_stop_as_stage_end");
        Rejects(() => ZhanmoSourceData.Parse(bytes), "legacy_profile_cannot_admit_fengmo");
        var old = Jianxia2.Client.SkillVisual.Yangyan.YangyanPresentationProfile.Load();
        Check(old.IsYangyan && !old.IsFengmo && old.CastOffsetMilliseconds == 633, "yangyan_dynamic633ms_preserved");
        Check(!ZhanmoUnityVisuals.Supports(ZhanmoSourceData.FemaleModelPath, 25), "female_source_unbound");
    }
    private void NativeLayers()
    {
        var root = new Node3D(); AddChild(root); var caster = Actor(root, 10, ZhanmoSourceData.MaleModelPath);
        var target = Actor(root, 105004, "res://assets/characters/monster_10019.gltf");
        var wrapper = new ZhanmoUnityVisuals(); root.AddChild(wrapper); int casts = 0, retired = 0;
        try
        {
            Check(wrapper.Begin(1, caster, target, _ => casts++, _ => retired++, 25), "native_begin");
            var sampler = Nodes(caster).OfType<ZhanmoSourceAnimation>().Single(x => !x.Finished); var data = sampler.Data!;
            Check(sampler.BoundTrackCount == 123 && caster.CurrentClip == "skill_sl_1011_m1", "same_actor123_original_tracks");
            var trail = Nodes(wrapper).OfType<ZhanmoWeaponTrail>().Single(x => !x.Finished);
            var socket = caster.ResolveZhanmoReadySocket()!;
            Check(trail.DurationMilliseconds == 900 && trail.ReadyScale == .6f && trail.VertexCount == 90 && trail.IndexCount == 348, "original_ready900ms_scale06_90vertices348indices");
            Check(trail.StartWorld.DistanceTo(socket.GlobalTransform * new Vector3(.0012f, 0, .03f)) < .00001f &&
                trail.EndWorld.DistanceTo(socket.GlobalTransform * new Vector3(-.6936f, -.0144f, .0264f)) < .00001f, "original06_socket_local_endpoints_once");
            Check(wrapper.SoundCount == 1 && wrapper.SoundPlaying && wrapper.Diagnostic.Contains("original_channel_fmgf"), "one_original_channel_fmgf");
            Check(wrapper.Diagnostic.Contains("go_alias_unbound;hit_mesh_unbound") && !FengmoPresentationProfile.HitRenderable, "no_invented_go_or_hit_geometry");
            void To(double t) => wrapper.Advance(1, t - wrapper.Age);
            To(.599); Check(casts == 0, "no_feedback599ms");
            To(.6); Check(casts == 1 && wrapper.CastDue, "cast600ms_once");
            To(.899); Check(!trail.Finished, "ready_visible_before900ms");
            To(.9); Check(trail.Finished && !sampler.Finished, "ready_ends900ms_action_continues");
            To(1.02);
            bool exact = data.Tracks.All(track => {
                var pose = sampler.ReadBoundPose(track.Path) ?? throw new InvalidDataException("pose_unavailable");
                return track.Kind switch {
                    "Position" => pose.Position.DistanceTo(ZhanmoSourceData.Reflect(track.Vector(1.02))) < 1e-5f,
                    "Scale" => pose.Scale.DistanceTo(track.Vector(1.02)) < 1e-5f,
                    "Rotation" => Math.Abs(pose.Rotation.Dot(track.Rotation(1.02))) > .99999f, _ => false };
            });
            Check(exact && !sampler.Finished && caster.CurrentClip == data.ClipName, "tail1020ms_all123poses_match_Hermite_source");
            To(1.033); Check(!sampler.Finished && wrapper.Active, "nominal1033ms_does_not_cut_tail");
            To(1.0333334); Check(sampler.Completed && caster.CurrentClip == "idle" && !wrapper.Active && wrapper.ActiveNodeCount == 0 && !wrapper.SoundPlaying && casts == 1, "full_source_tail_then_cleanup_once");
            Check(!wrapper.Begin(1, caster, target, _ => casts++, _ => retired++, 25), "owner_replay_denied");
            Check(wrapper.Begin(2, caster, target, _ => casts++, _ => retired++, 25), "new_owner_admitted");
            wrapper.Retire(1); Check(wrapper.Active, "stale_retire_keeps_current_owner");
            root.RemoveChild(target); root.AddChild(target); wrapper.Advance(2, 2);
            Check(!wrapper.Active && casts == 1 && !wrapper.SoundPlaying, "target_detach_cancels_pending_and_sound");
            // Two previous users of the optional scale argument retain their exact defaults.
            foreach (int oldSkill in new[] { 24, 27 })
            {
                Check(wrapper.Begin(oldSkill, caster, target, _ => casts++, _ => retired++, oldSkill), "old_skill_begin_" + oldSkill);
                var oldTrail = Nodes(wrapper).OfType<ZhanmoWeaponTrail>().Single(x => !x.Finished);
                Check(oldTrail.ReadyScale == .8f && oldTrail.DurationMilliseconds == (oldSkill == 27 ? 1033 : 1000) && ZhanmoTrailChecks.ExactSocketEndpoints(oldTrail, caster), "old_ready_duration_scale_endpoints_" + oldSkill);
                wrapper.Retire(oldSkill);
            }
            var invalid = new ZhanmoWeaponTrail(); root.AddChild(invalid);
            Rejects(() => invalid.Initialize(caster, 900, float.NaN), "reject_nan_scale");
            Rejects(() => invalid.Initialize(caster, 900, 0), "reject_zero_scale"); invalid.QueueFree();
            Check(wrapper.Begin(28, caster, target, _ => casts++, _ => retired++, 25), "death_setup");
            caster.UpdateState(Vector3.Zero, false, true, true); wrapper.Advance(28, .1);
            Check(!wrapper.Active && casts == 1 && !wrapper.SoundPlaying, "caster_death_cancels_pending_and_sound");
        }
        finally { wrapper.Retire(wrapper.CastOwner); root.QueueFree(); }
    }
    private void Receipts()
    {
        var binding = WenshuReceiptFixture.binding;
        var before = WenshuReceiptFixture.baseline with { EquippedWeaponType = 3, LearnedSkillCount = 1, SkillCatalogSha256 = new string('d', 64),
            LearnedSkillsSha256 = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes("25:1"))).ToLowerInvariant() };
        CombatTestLearnedExecutionSkill[] skills = [new(25, 1, 1, true, false, "test-proxy-single-impact", 8, 11040)];
        var context = CombatTestLearnedExecutionContext.Capture(before, binding.MovementSession, skills, 25);
        Check(context is not null && CombatTestLearnedExecutionContext.Capture(before with { EquippedWeaponType = -1 }, binding.MovementSession, skills, 25) is null, "blade_type3_gs_mask8_required");
        CombatTestVisualReceipts Fresh()
        { var r = new CombatTestVisualReceipts(); if (!r.Bind(binding) || !r.ObserveSnapshot(binding, before)) throw new InvalidDataException("receipt_baseline"); return r; }
        foreach (bool miss in new[] { false, true })
        {
            var m = before.Combat!.Monsters.Single(m => m.EntityId == 105004); int after = miss ? m.Hp : m.Hp - 25;
            var q = WenshuReceiptFixture.Command(25) with { TargetId = m.EntityId, ExpectedTargetRevision = m.Revision, ExpectedActorRevision = before.ActorRevision, ExpectedPlayerRevision = before.PlayerRevision, ExpectedTestRevision = before.Revision };
            var events = new List<CombatTestCombatEvent>();
            void Add(string kind, int damage, int hb, int ha) => events.Add(new(before.Combat.LastEventId + events.Count + 1, q.OperationId, kind, 25, 1, m.EntityId, m.Generation, damage, hb, ha, before.Hp, before.Hp, before.Mana, before.Mana - 1, 1000));
            Add("Cast", 0, m.Hp, m.Hp); Add(miss ? "Miss" : "Damage", m.Hp - after, m.Hp, after); if (!miss) Add("Hurt", 0, after, after); Add("Completed", 0, after, after);
            var state = before with { Revision = before.Revision + 1, ActorRevision = before.ActorRevision + 1, PlayerRevision = before.PlayerRevision + 1, Mana = before.Mana - 1, Combat = before.Combat with {
                Monsters = before.Combat.Monsters.Select(n => n.EntityId == m.EntityId ? n with { Revision = n.Revision + 1, Hp = after } : n).ToArray(), Events = events, LastEventId = events[^1].EventId } };
            var reply = new CombatTestReply { RequestId = q.RequestId, RequestOpcode = CombatTestOp.Command, Accepted = true, Saved = true, State = state };
            Check(!Fresh().TryConsume(binding, reply with { Saved = false }, q, context, out _) && !Fresh().TryConsume(binding, reply with { WasReplay = true }, q, context, out _), "unsaved_replay_denied_" + miss);
            Check(!Fresh().TryConsume(binding, reply, q with { ExpectedTargetRevision = q.ExpectedTargetRevision + 1 }, context, out _), "stale_revision_denied_" + miss);
            Check(!Fresh().TryConsume(binding, reply, q, null, out _) && !Fresh().TryConsume(binding, reply, q, out _), "no_missing_context_or_legacy_admission_" + miss);
            var recovery = Fresh(); Check(recovery.ObserveSnapshot(binding, state) && !recovery.TryConsume(binding, reply, q, context, out _), "snapshot_cannot_replay_" + miss);
            Check(Fresh().TryConsume(binding, reply, q, context, out var batch) && batch.SourceClientSkillId == 11040, "strict_saved_source11040_" + miss);
            var root = new Node3D(); AddChild(root); var caster = Actor(root, binding.CharacterId, ZhanmoSourceData.MaleModelPath); var target = Actor(root, 105004, "res://assets/characters/monster_10019.gltf");
            var adapter = new CombatTestVisualAdapter { AutomaticAdvance = false }; root.AddChild(adapter); var results = new List<CombatTestVisualResult>(); adapter.DeferredPresentationCompleted += results.Add;
            try
            {
                Check(adapter.Activate(binding, before.Combat.Epoch), "activate_" + miss);
                Check(adapter.Play(batch, caster, 1, target, 1) is { CastPlayed: true, FeedbackDeferred: true, ImpactPlayed: false } && adapter.HitSoundCount == 1, "Saved_chant_one_channel_sound_" + miss);
                Check(!adapter.Play(batch, caster, 1, target, 1).CastPlayed && adapter.HitSoundCount == 1, "duplicate_no_second_sound_" + miss);
                adapter.Advance(.599); Check(results.Count == 0, "receipt_feedback_waits599_" + miss); adapter.Advance(.001);
                Check(results.Count == 1 && !results[0].ImpactPlayed && adapter.HitSoundCount == 1 && (miss ? !results[0].TargetReactionPlayed : results[0].TargetReactionPlayed), "one_cast600ms_correct_target_feedback_" + miss);
                adapter.Advance(2); Check(results.Count == 1 && adapter.ActiveVisualCount == 0, "receipt_cleanup_no_replay_" + miss);
                var wrong = new CombatTestVisualAdapter { AutomaticAdvance = false }; root.AddChild(wrong); wrong.Activate(binding, before.Combat.Epoch);
                Check(!wrong.Play(batch with { SourceClientSkillId = 11036 }, caster, 1, target, 1).CastPlayed && wrong.HitSoundCount == 0, "cross_skill_metadata_rejected_" + miss); wrong.Invalidate();
            }
            finally { adapter.Invalidate(); root.QueueFree(); }
        }
    }
    public override async void _Ready()
    {
        bool passed = false, ownsOutput = false; string? error = null; string output = OS.GetEnvironment("JIANXIA_FENGMO_NODES_OUTPUT");
        try
        {
            if (!Path.IsPathFullyQualified(output) || Directory.Exists(output) || File.Exists(output)) throw new InvalidDataException("fresh_absolute_output_required");
            Directory.CreateDirectory(output); ownsOutput = true; Profiles(); NativeLayers(); Receipts();
            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); passed = true;
        }
        catch (Exception e) { error = e.ToString(); GD.PushError("FENGMO " + error); }
        finally
        {
            if (ownsOutput) File.WriteAllText(Path.Combine(output, "RESULT.json"), JsonSerializer.Serialize(new { schema = "fengmo-focused-native-v1", passed, error, checks = _checks.Count, assertions = _checks,
                actualNativeActors = true, syntheticSavedReplies = true, actualWire = false, actualUi = false, actualPixels = false, actualAudibility = false,
                body = 1011, defaultCastMilliseconds = 600, readyDurationMilliseconds = 900, readyScale = .6, clipKeyExtentSeconds = 1.0333334, serializedStopSeconds = 1,
                originalGoAlias = false, originalHitGeometry = false, originalMissile57Subskill162 = false }, new JsonSerializerOptions { WriteIndented = true }));
            GD.Print("FENGMO " + (passed ? "PASS" : "FAIL") + " checks=" + _checks.Count); GetTree().Quit(passed ? 0 : 1);
        }
    }
}

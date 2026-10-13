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
using Jianxia2.Client.SkillVisual.Daxumi;
namespace Jianxia2.Client.QA;

// Small native source/owner/receipt probe. Synthetic Saved replies, no UI/TCP or pixel/hearing claim.
public partial class DaxumiNodesProbe : Node3D
{
    private readonly List<string> _checks = [];
    private void Check(bool value, string label)
    { if (!value) throw new InvalidDataException("daxumi_probe:" + label); _checks.Add(label); GD.Print("PASS DAXUMI " + label); }
    private void Rejects(Action action, string label)
    { bool rejected = false; try { action(); } catch (Exception e) when (e is InvalidDataException or JsonException or ArgumentException) { rejected = true; } Check(rejected, label); }
    private static IEnumerable<Node> Nodes(Node n)
    { yield return n; foreach (Node c in n.GetChildren()) foreach (Node d in Nodes(c)) yield return d; }
    private ActorView Actor(Node3D root, uint id, string model)
    { var a = new ActorView(); root.AddChild(a); a.Initialize(id, "", model, Colors.White, true); a.UpdateState(Vector3.Zero, false, false, true); return a; }
    private void Profiles()
    {
        byte[] bytes = AssetFile.Read(ProjectSettings.GlobalizePath("res://"), DaxumiPresentationProfile.ProfilePath, CancellationToken.None, 1_500_000);
        var data = DaxumiPresentationProfile.Parse(bytes);
        Check(data.IsDaxumi && !data.IsFengmo && !data.IsShanbeng && !data.IsYangyan && !data.IsTumo && !data.IsRanmu && data.AppearanceId == 1011 && data.ClipName == "skill_sl_3014_m1" && data.Tracks.Count == 123 && data.Tracks.Sum(t => t.Original.GetProperty("Keys").GetArrayLength()) == 866, "exact_m1_123tracks_866keys");
        Check(data.SourceKeyExtent == .70000005 && data.PlaybackDurationSeconds == 1 && data.CastOffsetMilliseconds == 433 && data.OriginalClipSettings.GetProperty("m_StopTime").GetDouble() == 1, "distinct_extent700ms_stop1s_Cast433ms");
        void Mutate(Action<JsonNode> change, string label)
        { var root = JsonNode.Parse(bytes)!; change(root); Rejects(() => DaxumiPresentationProfile.Parse(JsonSerializer.SerializeToUtf8Bytes(root)), label); }
        Mutate(r => r["GsRootId"] = 38, "reject_weituo38_reuse");
        Mutate(r => r["UnitySpellId"] = 11072, "reject_wrong_client_identity");
        Mutate(r => r["AppearanceId"] = 10212, "reject_female_reuse");
        Mutate(r => r["Clip"] = "skill_sl_1011_m1", "reject_substitute_clip");
        Mutate(r => r["DefaultNominalCastOffsetMs"] = 633, "reject_inherited633ms");
        Mutate(r => r["DefaultStageDurationsMs"]![1] = 666, "reject_inherited666ms");
        Mutate(r => r["PlaybackDurationSeconds"] = .699, "reject_stage_end_as_playback_stop");
        Mutate(r => r["DefaultNominalEndMs"] = 1000, "reject_stop_as_stage_end");
        Mutate(r => r["Tracks"]!.AsArray().RemoveAt(0), "reject_missing_track");
        Rejects(() => ZhanmoSourceData.Parse(bytes), "legacy_profile_cannot_admit_daxumi");
        Check(ZhanmoSourceData.Load().CastOffsetMilliseconds == 666 &&
            Jianxia2.Client.SkillVisual.Ranmu.RanmuPresentationProfile.Load().CastOffsetMilliseconds == 666 &&
            Jianxia2.Client.SkillVisual.Tumo.TumoPresentationProfile.Load().CastOffsetMilliseconds == 666 &&
            Jianxia2.Client.SkillVisual.Fengmo.FengmoPresentationProfile.Load().CastOffsetMilliseconds == 600 &&
            Jianxia2.Client.SkillVisual.Yangyan.YangyanPresentationProfile.Load().CastOffsetMilliseconds == 633 &&
            Jianxia2.Client.SkillVisual.Shanbeng.ShanbengPresentationProfile.Load().CastOffsetMilliseconds == 500,
            "adjacent_skill24_27_2359_25_2458_2329_default_offsets_unchanged");
        Check(!ZhanmoUnityVisuals.Supports(ZhanmoSourceData.FemaleModelPath, 41), "female_source_unbound");
        string Sha(string path) => Convert.ToHexString(SHA256.HashData(AssetFile.Read(ProjectSettings.GlobalizePath("res://"), path, default, 32_768))).ToLowerInvariant();
        Check(Sha("assets/audio/dxmzA.ogg") == "71815b0965443ab85b6e7f66b08dc045cd3bcdf5a6f35bf63e3ea76ef34030be" &&
            Sha("assets/audio/lhq.ogg") == "d86dd01345623ba9a663ffc0d881574d04b0c683c7f9ee355311e39a02b1524a", "both_original_audio_bytes_exact");
    }
    private void NativeLayers()
    {
        var root = new Node3D(); AddChild(root); var caster = Actor(root, 10, ZhanmoSourceData.MaleModelPath);
        var target = Actor(root, 105004, "res://assets/characters/monster_10019.gltf");
        var wrapper = new ZhanmoUnityVisuals(); root.AddChild(wrapper); int casts = 0, retired = 0;
        try
        {
            Check(wrapper.Begin(1, caster, target, _ => casts++, _ => retired++, 41), "native_begin");
            var sampler = Nodes(caster).OfType<ZhanmoSourceAnimation>().Single(x => !x.Finished); var data = sampler.Data!;
            Check(sampler.BoundTrackCount == 123 && caster.CurrentClip == "skill_sl_3014_m1", "same_actor123_original_tracks");
            Check(wrapper.SoundCount == 1 && wrapper.SoundPlaying && wrapper.DaxumiHitSoundCount == 0 && !Nodes(wrapper).OfType<ZhanmoWeaponTrail>().Any(), "one_channel_dxmzA_zero_hit_no_ready");
            Check(wrapper.Diagnostic.Contains("original_channel_dxmzA") && !Nodes(wrapper).OfType<MeshInstance3D>().Any(), "correct_channel_no_fabricated_Go_or_Hit_mesh");
            void To(double t) => wrapper.Advance(1, t - wrapper.Age);
            void ExactPose(double t, string label)
            {
                bool exact = data.Tracks.All(track => {
                    var pose = sampler.ReadBoundPose(track.Path) ?? throw new InvalidDataException("pose_unavailable");
                    return track.Kind switch {
                        "Position" => pose.Position.DistanceTo(ZhanmoSourceData.Reflect(track.Vector(t))) < 1e-5f,
                        "Scale" => pose.Scale.DistanceTo(track.Vector(t)) < 1e-5f,
                        "Rotation" => Math.Abs(pose.Rotation.Dot(track.Rotation(t))) > .99999f, _ => false };
                });
                Check(exact && !sampler.Finished && caster.CurrentClip == data.ClipName, label);
            }
            To(.217); ExactPose(.217, "all123_native_poses_match_original_Hermite217ms");
            To(.432); Check(casts == 0, "no_feedback432ms");
            To(.433); Check(casts == 1 && wrapper.CastDue && wrapper.DaxumiHitSoundCount == 0, "cast433ms_once_never_invents_Damage_audio");
            To(.8); ExactPose(.70000005, "source_tail_clamped_after_key_extent_until_stop1s");
            To(1); Check(sampler.Completed && caster.CurrentClip == "idle" && !wrapper.Active && wrapper.ActiveNodeCount == 0 && !wrapper.SoundPlaying && casts == 1, "NEW_stop1s_cleanup_no_second_cast");
            Check(!wrapper.Begin(1, caster, target, _ => casts++, _ => retired++, 41), "owner_replay_denied");
            Check(wrapper.Begin(2, caster, target, _ => casts++, _ => retired++, 41), "new_owner_admitted");
            wrapper.Retire(1); Check(wrapper.Active, "stale_retire_keeps_current_owner");
            root.RemoveChild(target); root.AddChild(target); wrapper.Advance(2, 2);
            Check(!wrapper.Active && casts == 1 && !wrapper.SoundPlaying && !wrapper.DaxumiHitSoundPlaying, "target_detach_cancels_pending_and_audio");
            Check(wrapper.Begin(3, caster, target, _ => casts++, _ => retired++, 41), "death_setup");
            caster.UpdateState(Vector3.Zero, false, true, true); wrapper.Advance(3, .1);
            Check(!wrapper.Active && casts == 1 && !wrapper.SoundPlaying && !wrapper.DaxumiHitSoundPlaying, "caster_death_cancels_pending_and_audio");
        }
        finally { wrapper.Retire(wrapper.CastOwner); root.QueueFree(); }
    }
    private void Receipts()
    {
        var binding = WenshuReceiptFixture.binding;
        var before = WenshuReceiptFixture.baseline with { EquippedWeaponType = 0, LearnedSkillCount = 1, SkillCatalogSha256 = new string('d', 64),
            LearnedSkillsSha256 = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes("41:1"))).ToLowerInvariant() };
        CombatTestLearnedExecutionSkill[] skills = [new(41, 1, 1, true, false, "test-proxy-single-impact", 1, 11075)];
        var context = CombatTestLearnedExecutionContext.Capture(before, binding.MovementSession, skills, 41);
        Check(context is not null && CombatTestLearnedExecutionContext.Capture(before with { EquippedWeaponType = -1 }, binding.MovementSession, skills, 41) is null, "fist_type0_required_not_empty_hand");
        CombatTestVisualReceipts Fresh()
        { var r = new CombatTestVisualReceipts(); if (!r.Bind(binding) || !r.ObserveSnapshot(binding, before)) throw new InvalidDataException("receipt_baseline"); return r; }
        foreach (bool miss in new[] { false, true })
        {
            var m = before.Combat!.Monsters.Single(m => m.EntityId == 105004); int after = miss ? m.Hp : m.Hp - 25;
            var q = WenshuReceiptFixture.Command(41) with { TargetId = m.EntityId, ExpectedTargetRevision = m.Revision, ExpectedActorRevision = before.ActorRevision, ExpectedPlayerRevision = before.PlayerRevision, ExpectedTestRevision = before.Revision };
            var events = new List<CombatTestCombatEvent>();
            void Add(string kind, int damage, int hb, int ha) => events.Add(new(before.Combat.LastEventId + events.Count + 1, q.OperationId, kind, 41, 1, m.EntityId, m.Generation, damage, hb, ha, before.Hp, before.Hp, before.Mana, before.Mana - 1, 1000));
            Add("Cast", 0, m.Hp, m.Hp); Add(miss ? "Miss" : "Damage", m.Hp - after, m.Hp, after); if (!miss) Add("Hurt", 0, after, after); Add("Completed", 0, after, after);
            var state = before with { Revision = before.Revision + 1, ActorRevision = before.ActorRevision + 1, PlayerRevision = before.PlayerRevision + 1, Mana = before.Mana - 1, Combat = before.Combat with {
                Monsters = before.Combat.Monsters.Select(n => n.EntityId == m.EntityId ? n with { Revision = n.Revision + 1, Hp = after } : n).ToArray(), Events = events, LastEventId = events[^1].EventId } };
            var reply = new CombatTestReply { RequestId = q.RequestId, RequestOpcode = CombatTestOp.Command, Accepted = true, Saved = true, State = state };
            Check(!Fresh().TryConsume(binding, reply with { Saved = false }, q, context, out _) && !Fresh().TryConsume(binding, reply with { WasReplay = true }, q, context, out _), "unsaved_replay_denied_" + miss);
            Check(!Fresh().TryConsume(binding, reply, q with { ExpectedTargetRevision = q.ExpectedTargetRevision + 1 }, context, out _), "stale_revision_denied_" + miss);
            Check(Fresh().TryConsume(binding, reply, q, context, out var batch) && batch.SourceClientSkillId == 11075, "strict_saved_source11075_" + miss);
            var root = new Node3D(); AddChild(root); var caster = Actor(root, binding.CharacterId, ZhanmoSourceData.MaleModelPath); var target = Actor(root, 105004, "res://assets/characters/monster_10019.gltf");
            var adapter = new CombatTestVisualAdapter { AutomaticAdvance = false }; root.AddChild(adapter); var results = new List<CombatTestVisualResult>(); adapter.DeferredPresentationCompleted += results.Add;
            try
            {
                var wrong = new CombatTestVisualAdapter { AutomaticAdvance = false }; root.AddChild(wrong);
                Check(wrong.Activate(binding, before.Combat.Epoch) && !wrong.Play(batch with { SourceClientSkillId = 11072 }, caster, 1, target, 1).CastPlayed && wrong.SourceChannelSoundCount == 0 && wrong.DaxumiHitSoundCount == 0, "wrong_source_metadata_no_cast_or_audio_" + miss);
                wrong.Invalidate(); wrong.QueueFree();
                Check(adapter.Activate(binding, before.Combat.Epoch), "activate_" + miss);
                Check(adapter.Play(batch, caster, 1, target, 1) is { CastPlayed: true, FeedbackDeferred: true, ImpactPlayed: false } && adapter.SourceChannelSoundCount == 1 && adapter.DaxumiHitSoundCount == 0, "Saved_chant_one_channel_zero_hit_" + miss);
                Check(!adapter.Play(batch, caster, 1, target, 1).CastPlayed && adapter.SourceChannelSoundCount == 1 && adapter.DaxumiHitSoundCount == 0, "duplicate_no_second_sound_" + miss);
                adapter.Advance(.432); Check(results.Count == 0 && adapter.DaxumiHitSoundCount == 0, "receipt_feedback_waits432_" + miss); adapter.Advance(.001);
                Check(results.Count == 1 && !results[0].ImpactPlayed && adapter.SourceChannelSoundCount == 1 && adapter.DaxumiHitSoundCount == (miss ? 0 : 1) && (miss ? !results[0].TargetReactionPlayed : results[0].TargetReactionPlayed), "one_cast433ms_trueDamage_audio_once_Miss_zero_" + miss);
                var wrapper = Nodes(adapter).OfType<ZhanmoUnityVisuals>().Single();
                Check(!wrapper.PlayDaxumiDamageSound(wrapper.CastOwner, batch, 1) && adapter.DaxumiHitSoundCount == (miss ? 0 : 1), "repeat_or_Miss_never_adds_hit_audio_" + miss);
                adapter.RetireTarget(batch.TargetId, 2); Check(wrapper.Active, "stale_target_generation_keeps_current_owner_" + miss);
                adapter.RetireTarget(batch.TargetId, 1); Check(!wrapper.Active && !wrapper.DaxumiHitSoundPlaying && !wrapper.SoundPlaying, "current_generation_retires_postcast_audio_" + miss);
                adapter.Advance(2); Check(results.Count == 1 && adapter.ActiveVisualCount == 0 && adapter.DaxumiHitSoundCount == (miss ? 0 : 1), "receipt_cleanup_no_replay_" + miss);
            }
            finally { adapter.Invalidate(); root.QueueFree(); }
        }
    }
    public override async void _Ready()
    {
        bool passed = false, ownsOutput = false; string? error = null; string output = OS.GetEnvironment("JIANXIA_DAXUMI_NODES_OUTPUT");
        try
        {
            if (!Path.IsPathFullyQualified(output) || Directory.Exists(output) || File.Exists(output)) throw new InvalidDataException("fresh_absolute_output_required");
            Directory.CreateDirectory(output); ownsOutput = true; Profiles(); NativeLayers(); Receipts();
            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); passed = true;
        }
        catch (Exception e) { error = e.ToString(); GD.PushError("DAXUMI " + error); }
        finally
        {
            if (ownsOutput) File.WriteAllText(Path.Combine(output, "RESULT.json"), JsonSerializer.Serialize(new { schema = "daxumi-focused-native-v1", passed, error, checks = _checks.Count, assertions = _checks,
                actualNativeActors = true, syntheticSavedReplies = true, actualWire = false, actualUi = false, actualPixels = false, actualAudibility = false,
                body = 1011, defaultCastMilliseconds = 433, newPlaybackStopMilliseconds = 1000, nominalTableEndMilliseconds = 699, clipKeyExtentSeconds = .70000005, serializedStopSeconds = 1,
                goRenderable = false, readyAndHitFieldsEmpty = true, originalGameplay = false }, new JsonSerializerOptions { WriteIndented = true }));
            GD.Print("DAXUMI " + (passed ? "PASS" : "FAIL") + " checks=" + _checks.Count); GetTree().Quit(passed ? 0 : 1);
        }
    }
}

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
using Jianxia2.Client.SkillVisual.Shixue;
namespace Jianxia2.Client.QA;

// Small native source/owner/receipt probe. Synthetic Saved replies, no UI/TCP or pixel/hearing claim.
public partial class ShixueNodesProbe : Node3D
{
    private readonly List<string> _checks = [];
    private void Check(bool value, string label)
    { if (!value) throw new InvalidDataException("shixue_probe:" + label); _checks.Add(label); GD.Print("PASS SHIXUE " + label); }
    private void Rejects(Action action, string label)
    { bool rejected = false; try { action(); } catch (Exception e) when (e is InvalidDataException or JsonException or ArgumentException) { rejected = true; } Check(rejected, label); }
    private static IEnumerable<Node> Nodes(Node n)
    { yield return n; foreach (Node c in n.GetChildren()) foreach (Node d in Nodes(c)) yield return d; }
    private ActorView Actor(Node3D root, uint id, string model)
    { var a = new ActorView(); root.AddChild(a); a.Initialize(id, "", model, Colors.White, true); a.UpdateState(Vector3.Zero, false, false, true); return a; }
    private void Profiles()
    {
        byte[] bytes = AssetFile.Read(ProjectSettings.GlobalizePath("res://"), ShixuePresentationProfile.DescriptorPath, default, 8192);
        var descriptor = ShixuePresentationProfile.ParseDescriptor(bytes);
        foreach (int body in new[] { 1011, 10212 })
        {
            var curves = Jianxia2.Client.SkillVisual.Yangyan.YangyanPresentationProfile.Load(body);
            var data = descriptor.BindCurves(curves);
            Check(data.Presentation == descriptor && !data.IsYangyan && data.CastOffsetMilliseconds == 366 && curves.CastOffsetMilliseconds == 633 &&
                ReferenceEquals(data.Tracks, curves.Tracks) && data.Tracks.Count == 123 && data.Tracks.Sum(t => t.Original.GetProperty("Keys").GetArrayLength()) == (body == 1011 ? 1128 : 1107), "independent_descriptor_same_exact_curves_" + body);
            Check(data.SourceKeyExtent == 1 && data.PlaybackDurationSeconds == 1 && descriptor.NominalEndMilliseconds == 999 && descriptor.ChannelSoundKey == "lyza" && descriptor.ChannelOffsetMilliseconds == 0, "366ms_lyza0ms_distinct_from_Yangyan_" + body);
            Rejects(() => descriptor.BindCurves(data), "cannot_rebind_descriptor_" + body);
        }
        void Mutate(Action<JsonNode> change, string label)
        { var root = JsonNode.Parse(bytes)!; change(root); Rejects(() => ShixuePresentationProfile.ParseDescriptor(JsonSerializer.SerializeToUtf8Bytes(root)), label); }
        Mutate(r => r["GsRootId"] = 2458, "reject_yangyan_root");
        Mutate(r => r["SourceClientSkillId"] = 11926, "reject_yangyan_client");
        Mutate(r => r["SourceClientSkillId"] = 1035, "reject_cast_as_client");
        Mutate(r => r["OriginalLevelId"] = 12077, "reject_wrong_level");
        Mutate(r => r["OriginalCastId"] = 11926, "reject_wrong_cast");
        Mutate(r => r["CurveIdentity"] = "attack", "reject_generic_attack");
        Mutate(r => r["CastOffsetMs"] = 633, "reject_inherited633ms");
        Mutate(r => r["DefaultStageDurationsMs"]![1] = 633, "reject_wrong_stage");
        Mutate(r => r["ChannelSoundKey"] = "", "reject_inherited_silence");
        Mutate(r => r["ChannelOffsetMs"] = 366, "reject_delayed_channel");
        Mutate(r => r["ChannelSoundBytes"] = 32768, "reject_unbounded_audio");
        Mutate(r => r["WeaponType"] = 3, "reject_yangyan_weapon");
        Mutate(r => r["AppearanceIds"]![1] = 1021, "reject_unverified_body");
        Rejects(() => descriptor.BindCurves(ZhanmoSourceData.Load()), "reject_unrelated_curves");
        Check(ZhanmoSourceData.Load().CastOffsetMilliseconds == 666 &&
            Jianxia2.Client.SkillVisual.Ranmu.RanmuPresentationProfile.Load().CastOffsetMilliseconds == 666 &&
            Jianxia2.Client.SkillVisual.Tumo.TumoPresentationProfile.Load().CastOffsetMilliseconds == 666 &&
            Jianxia2.Client.SkillVisual.Fengmo.FengmoPresentationProfile.Load().CastOffsetMilliseconds == 600 &&
            Jianxia2.Client.SkillVisual.Yangyan.YangyanPresentationProfile.Load().CastOffsetMilliseconds == 633 &&
            Jianxia2.Client.SkillVisual.Shanbeng.ShanbengPresentationProfile.Load().CastOffsetMilliseconds == 500 &&
            Jianxia2.Client.SkillVisual.Daxumi.DaxumiPresentationProfile.Load().CastOffsetMilliseconds == 433,
            "existing_seven_source_profile_offsets_unchanged");
        var audio = AssetFile.Read(ProjectSettings.GlobalizePath("res://"), "assets/audio/lyza.ogg", default, 8779);
        Check(audio.Length == 8779 && Convert.ToHexString(SHA256.HashData(audio)).ToLowerInvariant() == "bc02d2c4e9500a9e11fb8f1e7f4ac4f5280994a7f91536d519338ccb10ef67cd", "exact_original_lyza_bytes");
    }
    private void NativeLayers(int body)
    {
        var root = new Node3D(); AddChild(root); var caster = Actor(root, 10, ZhanmoSourceData.ModelPathFor(body));
        var target = Actor(root, 105004, "res://assets/characters/monster_10019.gltf");
        var wrapper = new ZhanmoUnityVisuals(); root.AddChild(wrapper); int casts = 0, retired = 0;
        try
        {
            Check(wrapper.Begin(1, caster, target, _ => casts++, _ => retired++, 2452), "native_begin");
            var sampler = Nodes(caster).OfType<ZhanmoSourceAnimation>().Single(x => !x.Finished); var data = sampler.Data!;
            Check(sampler.BoundTrackCount == 123 && caster.CurrentClip == Jianxia2.Client.SkillVisual.Yangyan.YangyanPresentationProfile.ClipNameFor(body), "same_actor123_original_tracks");
            Check(wrapper.SoundCount == 1 && wrapper.SoundPlaying && wrapper.DaxumiHitSoundCount == 0 && !Nodes(wrapper).OfType<ZhanmoWeaponTrail>().Any(), "one_channel_lyza_zero_hit_no_ready");
            Check(wrapper.Diagnostic.Contains("original_channel_lyza") && !Nodes(wrapper).OfType<MeshInstance3D>().Any(), "correct_channel_no_fabricated_Go_or_Hit_mesh");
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
            To(.365); Check(casts == 0, "no_feedback365ms");
            To(.366); Check(casts == 1 && wrapper.CastDue && wrapper.DaxumiHitSoundCount == 0, "cast366ms_once_never_invents_Damage_audio");
            To(.8); ExactPose(.8, "original_full_curve_pose800ms");
            To(1); Check(sampler.Completed && caster.CurrentClip == "idle" && !wrapper.Active && wrapper.ActiveNodeCount == 0 && !wrapper.SoundPlaying && casts == 1, "NEW_stop1s_cleanup_no_second_cast");
            Check(!wrapper.Begin(1, caster, target, _ => casts++, _ => retired++, 2452), "owner_replay_denied");
            Check(wrapper.Begin(2, caster, target, _ => casts++, _ => retired++, 2452), "new_owner_admitted");
            wrapper.Retire(1); Check(wrapper.Active, "stale_retire_keeps_current_owner");
            root.RemoveChild(target); root.AddChild(target); wrapper.Advance(2, 2);
            Check(!wrapper.Active && casts == 1 && !wrapper.SoundPlaying && !wrapper.DaxumiHitSoundPlaying, "target_detach_cancels_pending_and_audio");
            Check(wrapper.Begin(3, caster, target, _ => casts++, _ => retired++, 2452), "coarse_setup");
            wrapper.Advance(3, 2); wrapper.Advance(3, 2);
            Check(casts == 2 && !wrapper.Active && !wrapper.SoundPlaying, "coarse_frame_cross366ms_once_then_cleanup");
            Check(wrapper.Begin(4, caster, target, _ => casts++, _ => retired++, 2452), "replacement_old_setup");
            wrapper.Advance(4, .2);
            Check(wrapper.Begin(5, caster, target, _ => casts++, _ => retired++, 2452), "replacement_new_setup");
            wrapper.Advance(4, 2); Check(casts == 2 && wrapper.Active, "old_owner_cannot_advance_replacement");
            wrapper.Advance(5, .366); Check(casts == 3, "replacement_only_own_cast"); wrapper.Retire(5);
            Check(wrapper.Begin(6, caster, target, _ => casts++, _ => retired++, 2452), "death_setup");
            caster.UpdateState(Vector3.Zero, false, true, true); wrapper.Advance(6, .1);
            Check(!wrapper.Active && casts == 3 && !wrapper.SoundPlaying && !wrapper.DaxumiHitSoundPlaying, "caster_death_cancels_pending_and_audio");
        }
        finally { wrapper.Retire(wrapper.CastOwner); root.QueueFree(); }
    }
    private void YangyanRegression(int body)
    {
        var root = new Node3D(); AddChild(root); var caster = Actor(root, 20, ZhanmoSourceData.ModelPathFor(body));
        var target = Actor(root, 105004, "res://assets/characters/monster_10019.gltf");
        var wrapper = new ZhanmoUnityVisuals(); root.AddChild(wrapper); int casts = 0;
        try
        {
            Check(wrapper.Begin(1, caster, target, _ => casts++, _ => { }, 2458), "legacy_yangyan_begin_" + body);
            var data = Nodes(caster).OfType<ZhanmoSourceAnimation>().Single(x => !x.Finished).Data!;
            Check(data.IsYangyan && data.Presentation is null && data.CastOffsetMilliseconds == 633 && wrapper.SoundCount == 0 && !wrapper.SoundPlaying, "legacy_yangyan_identity633ms_silence_" + body);
            wrapper.Advance(1, .632); Check(casts == 0 && wrapper.SoundCount == 0, "legacy_no_cast632ms_" + body);
            wrapper.Advance(1, .001); Check(casts == 1 && wrapper.SoundCount == 0, "legacy_cast633ms_once_silent_" + body);
            wrapper.Advance(1, 1); Check(casts == 1, "legacy_no_repeat_" + body);
        }
        finally { wrapper.Retire(wrapper.CastOwner); root.QueueFree(); }
    }
    private void Receipts()
    {
        var binding = WenshuReceiptFixture.binding;
        var before = WenshuReceiptFixture.baseline with { EquippedWeaponType = 11, LearnedSkillCount = 1, SkillCatalogSha256 = new string('d', 64),
            LearnedSkillsSha256 = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes("2452:1"))).ToLowerInvariant() };
        CombatTestLearnedExecutionSkill[] skills = [new(2452, 1, 1, true, false, "test-proxy-single-impact", 2048, 12077)];
        var context = CombatTestLearnedExecutionContext.Capture(before, binding.MovementSession, skills, 2452);
        Check(context is not null && CombatTestLearnedExecutionContext.Capture(before with { EquippedWeaponType = -1 }, binding.MovementSession, skills, 2452) is null, "weapon_type11_required_not_empty_hand");
        CombatTestVisualReceipts Fresh()
        { var r = new CombatTestVisualReceipts(); if (!r.Bind(binding) || !r.ObserveSnapshot(binding, before)) throw new InvalidDataException("receipt_baseline"); return r; }
        foreach (bool miss in new[] { false, true })
        {
            var m = before.Combat!.Monsters.Single(m => m.EntityId == 105004); int after = miss ? m.Hp : m.Hp - 25;
            var q = WenshuReceiptFixture.Command(2452) with { TargetId = m.EntityId, ExpectedTargetRevision = m.Revision, ExpectedActorRevision = before.ActorRevision, ExpectedPlayerRevision = before.PlayerRevision, ExpectedTestRevision = before.Revision };
            var events = new List<CombatTestCombatEvent>();
            void Add(string kind, int damage, int hb, int ha) => events.Add(new(before.Combat.LastEventId + events.Count + 1, q.OperationId, kind, 2452, 1, m.EntityId, m.Generation, damage, hb, ha, before.Hp, before.Hp, before.Mana, before.Mana - 1, 1000));
            Add("Cast", 0, m.Hp, m.Hp); Add(miss ? "Miss" : "Damage", m.Hp - after, m.Hp, after); if (!miss) Add("Hurt", 0, after, after); Add("Completed", 0, after, after);
            var state = before with { Revision = before.Revision + 1, ActorRevision = before.ActorRevision + 1, PlayerRevision = before.PlayerRevision + 1, Mana = before.Mana - 1, Combat = before.Combat with {
                Monsters = before.Combat.Monsters.Select(n => n.EntityId == m.EntityId ? n with { Revision = n.Revision + 1, Hp = after } : n).ToArray(), Events = events, LastEventId = events[^1].EventId } };
            var reply = new CombatTestReply { RequestId = q.RequestId, RequestOpcode = CombatTestOp.Command, Accepted = true, Saved = true, State = state };
            Check(!Fresh().TryConsume(binding, reply with { Saved = false }, q, context, out _) && !Fresh().TryConsume(binding, reply with { WasReplay = true }, q, context, out _), "unsaved_replay_denied_" + miss);
            Check(!Fresh().TryConsume(binding, reply, q with { ExpectedTargetRevision = q.ExpectedTargetRevision + 1 }, context, out _), "stale_revision_denied_" + miss);
            Check(Fresh().TryConsume(binding, reply, q, context, out var batch) && batch.SourceClientSkillId == 12077, "strict_saved_source12077_" + miss);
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
                adapter.Advance(.365); Check(results.Count == 0 && adapter.DaxumiHitSoundCount == 0, "receipt_feedback_waits365_" + miss); adapter.Advance(.001);
                Check(results.Count == 1 && !results[0].ImpactPlayed && adapter.SourceChannelSoundCount == 1 && adapter.DaxumiHitSoundCount == 0 && (miss ? !results[0].TargetReactionPlayed : results[0].TargetReactionPlayed), "one_cast366ms_no_invented_hit_audio_Miss_safe_" + miss);
                var wrapper = Nodes(adapter).OfType<ZhanmoUnityVisuals>().Single();
                Check(!wrapper.PlayDaxumiDamageSound(wrapper.CastOwner, batch, 1) && adapter.DaxumiHitSoundCount == 0, "repeat_or_Miss_never_adds_hit_audio_" + miss);
                adapter.RetireTarget(batch.TargetId, 2); Check(wrapper.Active, "stale_target_generation_keeps_current_owner_" + miss);
                adapter.RetireTarget(batch.TargetId, 1); Check(!wrapper.Active && !wrapper.DaxumiHitSoundPlaying && !wrapper.SoundPlaying, "current_generation_retires_postcast_audio_" + miss);
                adapter.Advance(2); Check(results.Count == 1 && adapter.ActiveVisualCount == 0 && adapter.DaxumiHitSoundCount == 0, "receipt_cleanup_no_replay_" + miss);
            }
            finally { adapter.Invalidate(); root.QueueFree(); }
        }
    }
    public override async void _Ready()
    {
        bool passed = false, ownsOutput = false; string? error = null; string output = OS.GetEnvironment("JIANXIA_SHIXUE_NODES_OUTPUT");
        try
        {
            if (!Path.IsPathFullyQualified(output) || Directory.Exists(output) || File.Exists(output)) throw new InvalidDataException("fresh_absolute_output_required");
            Directory.CreateDirectory(output); ownsOutput = true; Profiles(); NativeLayers(1011); NativeLayers(10212); YangyanRegression(1011); YangyanRegression(10212); Receipts();
            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); passed = true;
        }
        catch (Exception e) { error = e.ToString(); GD.PushError("SHIXUE " + error); }
        finally
        {
            if (ownsOutput) File.WriteAllText(Path.Combine(output, "RESULT.json"), JsonSerializer.Serialize(new { schema = "shixue-focused-native-v1", passed, error, checks = _checks.Count, assertions = _checks,
                actualNativeActors = true, syntheticSavedReplies = true, actualWire = false, actualUi = false, actualPixels = false, actualAudibility = false,
                bodies = new[] { 1011, 10212 }, defaultCastMilliseconds = 366, newPlaybackStopMilliseconds = 1000, nominalTableEndMilliseconds = 999, clipKeyExtentSeconds = 1, serializedStopSeconds = 1,
                goRenderable = false, readyAndHitFieldsEmpty = true, originalGameplay = false }, new JsonSerializerOptions { WriteIndented = true }));
            GD.Print("SHIXUE " + (passed ? "PASS" : "FAIL") + " checks=" + _checks.Count); GetTree().Quit(passed ? 0 : 1);
        }
    }
}

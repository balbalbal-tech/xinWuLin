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
using Jianxia2.Client.SkillVisual.Shanbeng;
namespace Jianxia2.Client.QA;

// Small native source/owner/receipt probe. Synthetic Saved replies, no UI/TCP or pixel/hearing claim.
public partial class ShanbengNodesProbe : Node3D
{
    private readonly List<string> _checks = [];
    private void Check(bool value, string label)
    { if (!value) throw new InvalidDataException("shanbeng_probe:" + label); _checks.Add(label); GD.Print("PASS SHANBENG " + label); }
    private void Rejects(Action action, string label)
    { bool rejected = false; try { action(); } catch (Exception e) when (e is InvalidDataException or JsonException or ArgumentException) { rejected = true; } Check(rejected, label); }
    private static IEnumerable<Node> Nodes(Node n)
    { yield return n; foreach (Node c in n.GetChildren()) foreach (Node d in Nodes(c)) yield return d; }
    private ActorView Actor(Node3D root, uint id, string model)
    { var a = new ActorView(); root.AddChild(a); a.Initialize(id, "", model, Colors.White, true); a.UpdateState(Vector3.Zero, false, false, true); return a; }
    private void Profiles()
    {
        Check(OriginalSkillUiProjection.Career(10, 11) is { Id: 14 } && OriginalSkillUiProjection.Study(14, 97) is { Id: 1497, ClientSkillId: 11022 }, "original_career14_basic_first_slot1497");
        byte[] bytes = AssetFile.Read(ProjectSettings.GlobalizePath("res://"), ShanbengPresentationProfile.ProfilePath, CancellationToken.None, 1_500_000);
        var data = ShanbengPresentationProfile.Parse(bytes);
        Check(data.IsShanbeng && !data.IsYangyan && !data.IsTumo && !data.IsRanmu && data.AppearanceId == 1011 && data.ClipName == "skill_gb_01_m1" && data.Tracks.Count == 123 && data.Tracks.Sum(t => t.Original.GetProperty("Keys").GetArrayLength()) == 1124, "exact_m1_123tracks_1124keys");
        Check(data.SourceKeyExtent == 1.0666667 && data.PlaybackDurationSeconds == 1.0666667 && data.CastOffsetMilliseconds == 500 && data.OriginalClipSettings.GetProperty("m_StopTime").GetDouble() == 1, "complete_tail_and_distinct_stop500ms");
        void Mutate(Action<JsonNode> change, string label)
        { var root = JsonNode.Parse(bytes)!; change(root); Rejects(() => ShanbengPresentationProfile.Parse(JsonSerializer.SerializeToUtf8Bytes(root)), label); }
        Mutate(r => r["GsRootId"] = 2335, "reject_derived2335");
        Mutate(r => r["UnitySpellId"] = 1038, "reject_wrong_client_identity");
        Mutate(r => r["AppearanceId"] = 10212, "reject_female_reuse");
        Mutate(r => r["Clip"] = "skill_sl_1005_m1", "reject_substitute_clip");
        Mutate(r => r["DefaultNominalCastOffsetMs"] = 633, "reject_inherited633ms");
        Mutate(r => r["DefaultStageDurationsMs"]![1] = 666, "reject_inherited666ms");
        Mutate(r => r["PlaybackDurationSeconds"] = 1, "reject_cut_tail_at_stop1");
        Mutate(r => r["DefaultNominalEndMs"] = 1000, "reject_stop_as_stage_end");
        Rejects(() => ZhanmoSourceData.Parse(bytes), "legacy_profile_cannot_admit_shanbeng");
        var old = Jianxia2.Client.SkillVisual.Yangyan.YangyanPresentationProfile.Load();
        Check(old.IsYangyan && !old.IsShanbeng && old.CastOffsetMilliseconds == 633, "yangyan_dynamic633ms_preserved");
        Check(!ZhanmoUnityVisuals.Supports(ZhanmoSourceData.FemaleModelPath, 2329), "female_source_unbound");
    }
    private void NativeLayers()
    {
        var root = new Node3D(); AddChild(root); var caster = Actor(root, 10, ZhanmoSourceData.MaleModelPath);
        var target = Actor(root, 105004, "res://assets/characters/monster_10019.gltf");
        var wrapper = new ZhanmoUnityVisuals(); root.AddChild(wrapper); int casts = 0, retired = 0;
        try
        {
            Check(wrapper.Begin(1, caster, target, _ => casts++, _ => retired++, 2329), "native_begin");
            var sampler = Nodes(caster).OfType<ZhanmoSourceAnimation>().Single(x => !x.Finished); var data = sampler.Data!;
            Check(sampler.BoundTrackCount == 123 && caster.CurrentClip == "skill_gb_01_m1", "same_actor123_original_tracks");
            Check(wrapper.SoundCount == 1 && wrapper.SoundPlaying && !Nodes(wrapper).OfType<ZhanmoWeaponTrail>().Any(), "one_channel_quan_no_ready_trail");
            Check(wrapper.Diagnostic.Contains("original_channel_quan"), "quan_not_zmdf_selected");
            void To(double t) => wrapper.Advance(1, t - wrapper.Age);
            To(.499); Check(casts == 0, "no_feedback499ms");
            To(.5); Check(casts == 1 && wrapper.CastDue, "cast500ms_once");
            To(1.02);
            bool exact = data.Tracks.All(track => {
                var pose = sampler.ReadBoundPose(track.Path) ?? throw new InvalidDataException("pose_unavailable");
                return track.Kind switch {
                    "Position" => pose.Position.DistanceTo(ZhanmoSourceData.Reflect(track.Vector(1.02))) < 1e-5f,
                    "Scale" => pose.Scale.DistanceTo(track.Vector(1.02)) < 1e-5f,
                    "Rotation" => Math.Abs(pose.Rotation.Dot(track.Rotation(1.02))) > .99999f, _ => false };
            });
            Check(exact && !sampler.Finished && caster.CurrentClip == data.ClipName, "tail1020ms_all123poses_match_Hermite_source");
            To(1.0666667); Check(sampler.Completed && caster.CurrentClip == "idle" && wrapper.Active, "full_tail_completed_before_cleanup");
            To(1.067); Check(!wrapper.Active && wrapper.ActiveNodeCount == 0 && !wrapper.SoundPlaying && casts == 1, "cleanup1067ms_no_second_cast");
            Check(!wrapper.Begin(1, caster, target, _ => casts++, _ => retired++, 2329), "owner_replay_denied");
            Check(wrapper.Begin(2, caster, target, _ => casts++, _ => retired++, 2329), "new_owner_admitted");
            wrapper.Retire(1); Check(wrapper.Active, "stale_retire_keeps_current_owner");
            root.RemoveChild(target); root.AddChild(target); wrapper.Advance(2, 2);
            Check(!wrapper.Active && casts == 1 && !wrapper.SoundPlaying, "target_detach_cancels_pending_and_sound");
            Check(wrapper.Begin(3, caster, target, _ => casts++, _ => retired++, 2329), "death_setup");
            caster.UpdateState(Vector3.Zero, false, true, true); wrapper.Advance(3, .1);
            Check(!wrapper.Active && casts == 1 && !wrapper.SoundPlaying, "caster_death_cancels_pending_and_sound");
        }
        finally { wrapper.Retire(wrapper.CastOwner); root.QueueFree(); }
    }
    private void Receipts()
    {
        var binding = WenshuReceiptFixture.binding;
        var before = WenshuReceiptFixture.baseline with { EquippedWeaponType = 0, LearnedSkillCount = 1, SkillCatalogSha256 = new string('d', 64),
            LearnedSkillsSha256 = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes("2329:1"))).ToLowerInvariant() };
        CombatTestLearnedExecutionSkill[] skills = [new(2329, 1, 1, true, false, "test-proxy-single-impact", 1, 11022)];
        var context = CombatTestLearnedExecutionContext.Capture(before, binding.MovementSession, skills, 2329);
        Check(context is not null && CombatTestLearnedExecutionContext.Capture(before with { EquippedWeaponType = -1 }, binding.MovementSession, skills, 2329) is null, "fist_type0_required_not_empty_hand");
        CombatTestVisualReceipts Fresh()
        { var r = new CombatTestVisualReceipts(); if (!r.Bind(binding) || !r.ObserveSnapshot(binding, before)) throw new InvalidDataException("receipt_baseline"); return r; }
        foreach (bool miss in new[] { false, true })
        {
            var m = before.Combat!.Monsters.Single(m => m.EntityId == 105004); int after = miss ? m.Hp : m.Hp - 25;
            var q = WenshuReceiptFixture.Command(2329) with { TargetId = m.EntityId, ExpectedTargetRevision = m.Revision, ExpectedActorRevision = before.ActorRevision, ExpectedPlayerRevision = before.PlayerRevision, ExpectedTestRevision = before.Revision };
            var events = new List<CombatTestCombatEvent>();
            void Add(string kind, int damage, int hb, int ha) => events.Add(new(before.Combat.LastEventId + events.Count + 1, q.OperationId, kind, 2329, 1, m.EntityId, m.Generation, damage, hb, ha, before.Hp, before.Hp, before.Mana, before.Mana - 1, 1000));
            Add("Cast", 0, m.Hp, m.Hp); Add(miss ? "Miss" : "Damage", m.Hp - after, m.Hp, after); if (!miss) Add("Hurt", 0, after, after); Add("Completed", 0, after, after);
            var state = before with { Revision = before.Revision + 1, ActorRevision = before.ActorRevision + 1, PlayerRevision = before.PlayerRevision + 1, Mana = before.Mana - 1, Combat = before.Combat with {
                Monsters = before.Combat.Monsters.Select(n => n.EntityId == m.EntityId ? n with { Revision = n.Revision + 1, Hp = after } : n).ToArray(), Events = events, LastEventId = events[^1].EventId } };
            var reply = new CombatTestReply { RequestId = q.RequestId, RequestOpcode = CombatTestOp.Command, Accepted = true, Saved = true, State = state };
            Check(!Fresh().TryConsume(binding, reply with { Saved = false }, q, context, out _) && !Fresh().TryConsume(binding, reply with { WasReplay = true }, q, context, out _), "unsaved_replay_denied_" + miss);
            Check(!Fresh().TryConsume(binding, reply, q with { ExpectedTargetRevision = q.ExpectedTargetRevision + 1 }, context, out _), "stale_revision_denied_" + miss);
            Check(Fresh().TryConsume(binding, reply, q, context, out var batch) && batch.SourceClientSkillId == 11022, "strict_saved_source11022_" + miss);
            var root = new Node3D(); AddChild(root); var caster = Actor(root, binding.CharacterId, ZhanmoSourceData.MaleModelPath); var target = Actor(root, 105004, "res://assets/characters/monster_10019.gltf");
            var adapter = new CombatTestVisualAdapter { AutomaticAdvance = false }; root.AddChild(adapter); var results = new List<CombatTestVisualResult>(); adapter.DeferredPresentationCompleted += results.Add;
            try
            {
                Check(adapter.Activate(binding, before.Combat.Epoch), "activate_" + miss);
                Check(adapter.Play(batch, caster, 1, target, 1) is { CastPlayed: true, FeedbackDeferred: true, ImpactPlayed: false } && adapter.HitSoundCount == 1, "Saved_chant_one_channel_sound_" + miss);
                Check(!adapter.Play(batch, caster, 1, target, 1).CastPlayed && adapter.HitSoundCount == 1, "duplicate_no_second_sound_" + miss);
                adapter.Advance(.499); Check(results.Count == 0, "receipt_feedback_waits499_" + miss); adapter.Advance(.001);
                Check(results.Count == 1 && !results[0].ImpactPlayed && adapter.HitSoundCount == 1 && (miss ? !results[0].TargetReactionPlayed : results[0].TargetReactionPlayed), "one_cast500ms_correct_target_feedback_" + miss);
                adapter.Advance(2); Check(results.Count == 1 && adapter.ActiveVisualCount == 0, "receipt_cleanup_no_replay_" + miss);
            }
            finally { adapter.Invalidate(); root.QueueFree(); }
        }
    }
    public override async void _Ready()
    {
        bool passed = false, ownsOutput = false; string? error = null; string output = OS.GetEnvironment("JIANXIA_SHANBENG_NODES_OUTPUT");
        try
        {
            if (!Path.IsPathFullyQualified(output) || Directory.Exists(output) || File.Exists(output)) throw new InvalidDataException("fresh_absolute_output_required");
            Directory.CreateDirectory(output); ownsOutput = true; Profiles(); NativeLayers(); Receipts();
            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); passed = true;
        }
        catch (Exception e) { error = e.ToString(); GD.PushError("SHANBENG " + error); }
        finally
        {
            if (ownsOutput) File.WriteAllText(Path.Combine(output, "RESULT.json"), JsonSerializer.Serialize(new { schema = "shanbeng-focused-native-v1", passed, error, checks = _checks.Count, assertions = _checks,
                actualNativeActors = true, syntheticSavedReplies = true, actualWire = false, actualUi = false, actualPixels = false, actualAudibility = false,
                body = 1011, defaultCastMilliseconds = 500, defaultCleanupMilliseconds = 1067, clipKeyExtentSeconds = 1.0666667, serializedStopSeconds = 1,
                originalYulongConsumption = false, originalRectangleAoe = false, original627Sub2335Chain = false }, new JsonSerializerOptions { WriteIndented = true }));
            GD.Print("SHANBENG " + (passed ? "PASS" : "FAIL") + " checks=" + _checks.Count); GetTree().Quit(passed ? 0 : 1);
        }
    }
}

using Godot;
using System.Security.Cryptography;
using System.Text;
using Jianxia2.Shared;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual;
using Jianxia2.Client.SkillVisual.Zhanmo;

namespace Jianxia2.Client.QA;

// Synthetic source/scheduling negatives only. Five-argument production receipt path.
// User validates local UI/TCP and visible effects separately; this is a focused native probe only.
internal static class YangyanReceiptChecks
{
    private static readonly CombatTestLearnedExecutionSkill[] Skills = [
        new(24, 1, 1, true, false, "test-proxy-single-impact", 8, 11036),
        new(2458, 1, 1, true, false, "test-proxy-single-impact", 8, 11926)];
    private static CombatTestState Before => WenshuReceiptFixture.baseline with {
        EquippedWeaponType = 3, LearnedSkillCount = 2, SkillCatalogSha256 = new string('d', 64),
        LearnedSkillsSha256 = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes("24:1\n2458:1"))).ToLowerInvariant() };
    private static (CombatTestActionRequest Q, CombatTestReply R) Saved(CombatTestState old, long target, int skill, char op, bool miss = false, bool lethal = false)
    {
        var m = old.Combat!.Monsters.Single(m => m.EntityId == target);
        var q = WenshuReceiptFixture.Command(skill) with { RequestId = new string(op, 32), OperationId = new string(op, 32),
            TargetId = target, ExpectedTargetRevision = m.Revision, ExpectedActorRevision = old.ActorRevision,
            ExpectedPlayerRevision = old.PlayerRevision, ExpectedTestRevision = old.Revision };
        int after = miss ? m.Hp : lethal ? 0 : m.Hp - 25;
        var events = new List<CombatTestCombatEvent>();
        void Add(string kind, int damage, int hb, int ha) => events.Add(new(old.Combat.LastEventId + events.Count + 1,
            q.OperationId, kind, skill, 1, target, m.Generation, damage, hb, ha, old.Hp, old.Hp, old.Mana, old.Mana - 1, 1000));
        Add("Cast", 0, m.Hp, m.Hp); Add(miss ? "Miss" : "Damage", m.Hp - after, m.Hp, after);
        if (!miss) Add("Hurt", 0, after, after); if (lethal) Add("Death", 0, 0, 0); Add("Completed", 0, after, after);
        var state = old with { Revision = old.Revision + 1, ActorRevision = old.ActorRevision + 1,
            PlayerRevision = old.PlayerRevision + 1, Mana = old.Mana - 1, Combat = old.Combat with {
            Monsters = old.Combat.Monsters.Select(n => n.EntityId == target ? n with { Revision = n.Revision + 1,
                Hp = after, Lifecycle = lethal ? "dead" : "alive" } : n).ToArray(), Events = events, LastEventId = events[^1].EventId } };
        return (q, new CombatTestReply { RequestId = q.RequestId, RequestOpcode = CombatTestOp.Command, Accepted = true, Saved = true, State = state });
    }
    internal static IReadOnlyList<string> Run(Node3D parent)
    {
        var checks = new List<string>();
        void Check(bool value, string label) { if (!value) throw new InvalidDataException("yangyan_receipt:" + label); checks.Add(label); }
        var binding = WenshuReceiptFixture.binding;
        CombatTestVisualReceipts Fresh(CombatTestState before)
        { var r = new CombatTestVisualReceipts(); Check(r.Bind(binding) && r.ObserveSnapshot(binding, before), "strict_baseline"); return r; }
        ActorView Actor(Node3D root, uint id, string model)
        { var a = new ActorView(); root.AddChild(a); a.Initialize(id, "", model, Colors.White, true); a.UpdateState(Vector3.Zero, false, false, true); return a; }
        var before = Before; var (q, reply) = Saved(before, 105004, 2458, 'a');
        var context = CombatTestLearnedExecutionContext.Capture(before, binding.MovementSession, Skills, 2458);
        Check(context is not null, "true_learned_blade_context");
        Check(CombatTestLearnedExecutionContext.Capture(before with { EquippedWeaponType = 0 }, binding.MovementSession, Skills, 2458) is null, "wrong_weapon_denied");
        Check(CombatTestLearnedExecutionContext.Capture(before, binding.MovementSession, Skills, 2481) is null, "unlearned_child_cannot_capture_context");
        Check(!Fresh(before).TryConsume(binding, reply, q with { ExpectedTargetRevision = q.ExpectedTargetRevision + 1 }, context, out _), "stale_target_revision_denied");
        Check(!Fresh(before).TryConsume(binding, reply with { Saved = false }, q, context, out _), "unsaved_never_presents");
        Check(!Fresh(before).TryConsume(binding, reply with { WasReplay = true }, q, context, out _), "replay_never_presents");
        Check(!Fresh(before).TryConsume(binding, reply, q, null, out _), "missing_learned_context_denied");
        Check(!Fresh(before).TryConsume(binding, reply, q, out _), "legacy_fixture_cannot_admit2458");
        var recovery = Fresh(before); Check(recovery.ObserveSnapshot(binding, reply.State!) && !recovery.TryConsume(binding, reply, q, context, out _), "snapshot_does_not_replay_history");
        foreach (int body in new[] { 1011, 10212 })
        foreach (bool miss in new[] { false, true })
        {
            var root = new Node3D(); parent.AddChild(root);
            var caster = Actor(root, binding.CharacterId, ZhanmoSourceData.ModelPathFor(body));
            var target = Actor(root, 105004, "res://assets/characters/monster_10019.gltf");
            var adapter = new CombatTestVisualAdapter { AutomaticAdvance = false }; root.AddChild(adapter);
            var results = new List<CombatTestVisualResult>(); adapter.DeferredPresentationCompleted += results.Add;
            try
            {
                var (command, saved) = Saved(before, 105004, 2458, 'b', miss);
                Check(Fresh(before).TryConsume(binding, saved, command, context, out var batch), "strict_saved_" + miss);
                Check(batch.SourceClientSkillId == 11926 && adapter.Activate(binding, before.Combat!.Epoch), "explicit_host_mapping_" + miss);
                var initial = adapter.Play(batch, caster, 1, target, 1);
                Check(initial.CastPlayed && initial.FeedbackDeferred && !initial.ImpactPlayed && adapter.HitSoundCount == 0, "chant_only_zero_skill_audio_at_saved_" + miss);
                Check(!adapter.Play(batch, caster, 1, target, 1).CastPlayed && adapter.ZhanmoFeedbackPending, "duplicate_preserves_pending_" + miss);
                adapter.Advance(.632); Check(results.Count == 0 && adapter.HurtCount == 0, "feedback_waits_for633_" + miss);
                adapter.Advance(.001);
                Check(results.Count == 1 && !results[0].FeedbackDeferred && !results[0].ImpactPlayed && adapter.ImpactCount == 0 && adapter.HitSoundCount == 0,
                    "one_real_feedback_no_fabricated_hit_or_extra_audio_" + miss);
                Check(miss ? !results[0].TargetReactionPlayed && results[0].TargetFeedbackDiagnostic.StartsWith("server_miss_no_hit_reaction") : results[0].TargetReactionPlayed,
                    "correct_actual_target_reaction_" + miss);
                adapter.Advance(2); Check(results.Count == 1 && adapter.ChantCount == 1, "one_batch_one_presentation_" + miss);
            }
            finally { adapter.Invalidate(); root.QueueFree(); }
        }
        foreach (string mode in new[] { "source-mismatch", "derived-child", "generation", "target-retire", "view-exit" })
        {
            var root = new Node3D(); parent.AddChild(root);
            var caster = Actor(root, binding.CharacterId, ZhanmoSourceData.MaleModelPath);
            var target = Actor(root, 105004, "res://assets/characters/monster_10019.gltf");
            var adapter = new CombatTestVisualAdapter { AutomaticAdvance = false }; root.AddChild(adapter);
            int callbacks = 0; adapter.DeferredPresentationCompleted += _ => callbacks++;
            try
            {
                Check(Fresh(before).TryConsume(binding, reply, q, context, out var batch) && adapter.Activate(binding, before.Combat!.Epoch), "negative_baseline_" + mode);
                if (mode == "source-mismatch")
                {
                    var result = adapter.Play(batch with { SourceClientSkillId = 11036 }, caster, 1, target, 1);
                    Check(!result.CastPlayed && !result.FeedbackDeferred && adapter.ChantCount == 0 && adapter.HitSoundCount == 0,
                        "wrong_source_mapping_never_starts_yangyan");
                }
                else if (mode == "derived-child")
                {
                    var result = adapter.Play(batch with { SkillId = 2465 }, caster, 1, target, 1);
                    Check(!result.CastPlayed && !result.FeedbackDeferred && adapter.ChantCount == 0 && adapter.HitSoundCount == 0,
                        "derived_child_never_inherits_root_presentation");
                }
                else if (mode == "generation")
                {
                    var result = adapter.Play(batch, caster, 1, target, 2);
                    Check(!result.CastPlayed && !result.TargetReactionPlayed && !adapter.ZhanmoFeedbackPending,
                        "stale_target_generation_never_starts_yangyan");
                }
                else
                {
                    Check(adapter.Play(batch, caster, 1, target, 1).FeedbackDeferred, "negative_has_pending_" + mode);
                    if (mode == "target-retire") adapter.RetireTarget(target.EntityId, 1); else adapter.Invalidate();
                    int afterRetire = callbacks; adapter.Advance(2);
                    Check(!adapter.ZhanmoFeedbackPending && adapter.ActiveVisualCount == 0 && callbacks == afterRetire && adapter.HurtCount == 0,
                        "retirement_never_fires_deferred_hit_" + mode);
                }
            }
            finally { adapter.Invalidate(); root.QueueFree(); }
        }
        // Shared scheduler: GS2458 lethal cast superseded by GS24 before 633ms.
        {
            var root = new Node3D(); parent.AddChild(root);
            var caster = Actor(root, binding.CharacterId, ZhanmoSourceData.MaleModelPath);
            var human = Actor(root, 105004, "res://assets/characters/monster_10019.gltf");
            var rabbit = Actor(root, 105001, "res://assets/characters/monster_10025.gltf");
            var adapter = new CombatTestVisualAdapter { AutomaticAdvance = false }; root.AddChild(adapter);
            var receipts = Fresh(before); var projection = new CombatTestMonsterProjection();
            Check(projection.Bind(binding) && projection.TryApply(binding, before) && adapter.Activate(binding, before.Combat!.Epoch), "cross_skill_baseline");
            int cancelled = 0, completed = 0;
            adapter.DeferredPresentationCompleted += r => { if (r.Diagnostic == "yangyan_owner_retired_before_default_cast") cancelled++; else completed++; };
            adapter.PresentationHoldChanged += () => {
                var m = projection.Frame!.Monsters.Single(x => x.EntityId == 105004);
                if (!adapter.HoldsZhanmoLife(projection.Frame, m, human)) human.ReconcileActiveSkillLife(!m.Alive);
            };
            try
            {
                var (q1, r1) = Saved(before, 105004, 2458, 'c', lethal: true);
                Check(receipts.TryConsume(binding, r1, q1, context, out var b1), "cross_skill_first_receipt");
                Check(adapter.Play(b1, caster, 1, human, 1).FeedbackDeferred && projection.TryApply(binding, r1.State!), "lethal2458_scheduled");
                Check(adapter.HoldsZhanmoLife(projection.Frame!, projection.Frame!.Monsters.Single(x => x.EntityId == 105004), human) && !human.Dead,
                    "canonical_death_keeps_only_exact_pending_pose");
                var (q2, r2) = Saved(r1.State!, 105001, 24, 'd');
                var c2 = CombatTestLearnedExecutionContext.Capture(r1.State, binding.MovementSession, Skills, 24);
                Check(receipts.TryConsume(binding, r2, q2, c2, out var b2), "cross_skill_gs24_receipt");
                Check(adapter.Play(b2, caster, 1, rabbit, 1).FeedbackDeferred && cancelled == 1 && completed == 0 && human.Dead,
                    "gs24_supersedes2458_without_early_fake_cast");
                adapter.Advance(.666); Check(completed == 1 && adapter.HurtCount == 1 && adapter.DeathCount == 0 && caster.CurrentClip == "act_j2_m1", "only_gs24_new_owner_completes");
                adapter.Invalidate(); Check(!adapter.ZhanmoFeedbackPending && adapter.ActiveVisualCount == 0, "view_exit_retires_shared_scheduler");
            }
            finally { adapter.Invalidate(); root.QueueFree(); }
        }
        return checks;
    }
}

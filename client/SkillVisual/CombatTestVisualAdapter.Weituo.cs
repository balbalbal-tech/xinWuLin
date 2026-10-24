using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual.Weituo;

namespace Jianxia2.Client.SkillVisual;

// NEW GS38 -> client11072 presentation join. The server remains an immediate
// single-impact proxy; 166ms is the original table default used as a visual clock,
// not an original network stage or proof of the original two-hit/chain rules.
internal partial class CombatTestVisualAdapter
{
    private WeituoUnityVisuals? _weituo;
    private PendingWeituo? _pendingWeituo;
    private (long Id, int Generation)? _weituoTarget;
    private sealed record PendingWeituo(long Owner, CombatTestVisualBatch Batch, ActorView Caster,
        ActorView Target, int TargetGeneration, Node TargetParent, CombatTestVisualResult Initial);
    internal bool WeituoFeedbackPending => _pendingWeituo is not null;
    internal const string WeituoCoverage = "original_weituo_chant_ready_hit_damage_sound_go_unbound";

    internal bool HoldsWeituoLife(CombatTestMonsterFrame frame, CombatTestMonsterPresentation monster, ActorView actor)
    {
        var p = _pendingWeituo;
        return p is not null && p.Batch.TargetDied && !monster.Alive &&
            _binding == frame.Binding && p.Batch.Binding == frame.Binding &&
            _combatEpoch == frame.CombatEpoch && p.Batch.CombatEpoch == frame.CombatEpoch &&
            frame.LastEventId >= p.Batch.LastEventId && p.Batch.TargetId == monster.EntityId &&
            p.TargetGeneration == monster.Generation && ReferenceEquals(p.Target, actor) &&
            actor.EntityId == monster.EntityId && actor.ModelPath == monster.ModelPath &&
            Valid(actor) && actor.GetParent() == p.TargetParent && _weituo is { Active: true, CastDue: false } &&
            _weituo.CastOwner == p.Owner;
    }
    private CombatTestVisualResult PlayWeituo(CombatTestVisualBatch batch, ActorView caster, ActorView target, int generation)
    {
        if (batch.SourceClientSkillId != 11072 || !CombatTestVisualReceipts.AdmittedSingleImpact(batch))
            return new(batch, false, false, false, false, "original_source_mapping_unbound", "original_gs_client_skill_mapping_mismatch");
        if (!WeituoUnityVisuals.Supports(caster.ModelPath) || caster.Dead || target.Dead)
            return new(batch, false, false, false, false, "original_caster_unbound", "original_cast_actor_unavailable");
        _weituo ??= new WeituoUnityVisuals();
        if (!GodotObject.IsInstanceValid(_weituo) || _weituo.IsQueuedForDeletion())
            return new(batch, false, false, false, false, WeituoCoverage, "weituo_layer_retired");
        if (_weituo.GetParent() is null) AddChild(_weituo);
        long owner = checked(++_localCast);
        caster.FacePoint(target.Position);
        if (!_weituo.Begin(owner, caster, target, CompleteWeituoCastPoint, RetiredWeituo))
            return new(batch, false, false, false, false, WeituoCoverage, _weituo.Diagnostic);
        _weituoTarget = (batch.TargetId, generation); ChantCount++;
        if (batch.Events.Any(e => e.Kind == "PlayerDeath" && e.PlayerHpAfter == 0))
        {
            // An authoritative caster death cannot be postponed by an FX clock.
            _weituo.Retire(owner); _weituoTarget = null; CasterDeathRetireCount++;
            return new(batch, true, false, false, false, WeituoCoverage, "weituo_terminal_caster_feedback_immediate")
                { CasterCastRetired = true, PresentationOwner = owner };
        }
        var result = new CombatTestVisualResult(batch, true, false, false, false, WeituoCoverage, _weituo.Diagnostic)
            { FeedbackDeferred = true, PresentationOwner = owner };
        _pendingWeituo = new(owner, batch, caster, target, generation, target.GetParent(), result);
        return result;
    }
    private void CompleteWeituoCastPoint(long owner)
    {
        if (_pendingWeituo is not { } pending || pending.Owner != owner) return;
        _pendingWeituo = null; // once, including unavailable/retired resources
        CombatTestTargetFeedbackResult? feedback = null;
        bool impact = false;
        string why = "weituo_target_retired_before_cast_point";
        if (_binding == pending.Batch.Binding && _combatEpoch == pending.Batch.CombatEpoch &&
            Valid(pending.Caster) && !pending.Caster.Dead && Valid(pending.Target) && !pending.Target.Dead &&
            pending.Target.GetParent() == pending.TargetParent &&
            _targets.TryGetValue((pending.Batch.TargetId, pending.TargetGeneration), out var current) && ReferenceEquals(current, pending.Target))
        {
            try
            {
                // HealthComponent uses nonzero Damage, and the strict receipt
                // has already matched this same operation/skill/target Hurt.
                var damage = pending.Batch.Events.SingleOrDefault(e => e.Kind == "Damage");
                var hurt = pending.Batch.Events.SingleOrDefault(e => e.Kind == "Hurt");
                if (damage is { Damage: > 0 } && hurt is not null &&
                    damage.OperationId == pending.Batch.OperationId && hurt.OperationId == damage.OperationId &&
                    damage.SkillId == 38 && hurt.SkillId == 38 && damage.TargetId == pending.Batch.TargetId &&
                    hurt.TargetId == damage.TargetId && damage.TargetGeneration == pending.TargetGeneration &&
                    hurt.TargetGeneration == damage.TargetGeneration)
                    impact = _weituo?.ShowImpact(owner) == true;
                why = _weituo?.Diagnostic ?? "weituo_layer_unavailable";
            }
            catch (Exception error) { why = "weituo_impact_failed:" + error.GetType().Name; }
            // Target feedback is independent of optional asset support and must
            // run after Hit binds to the exact still-living target anchor.
            try { feedback = _targetFeedback?.Play(pending.Batch, pending.Target, pending.TargetGeneration); }
            catch (Exception error) { why += ";target_feedback_failed:" + error.GetType().Name; }
        }
        if (impact) ImpactCount++;
        if (feedback?.HurtPlayed == true) HurtCount++;
        if (feedback?.DeathPlayed == true) DeathCount++;
        var result = pending.Initial with {
            ImpactPlayed = impact, TargetReactionPlayed = feedback?.HurtPlayed ?? false,
            TargetDeathPlayed = feedback?.DeathPlayed ?? false, DamageTextShown = feedback?.DamageTextShown ?? false,
            MissTextShown = feedback?.MissTextShown ?? false, TargetFeedbackDiagnostic = feedback?.Diagnostic ?? why,
            FeedbackDeferred = false, Diagnostic = "weituo_new_default_cast_point;go_addressable_unbound;" + why };
        Diagnostic = result.Diagnostic;
        DeferredPresentationCompleted?.Invoke(result);
        PresentationHoldChanged?.Invoke();
    }
    private void RetiredWeituo(long owner)
    {
        _weituoTarget = null;
        if (_pendingWeituo is not { } pending || pending.Owner != owner) return;
        _pendingWeituo = null;
        Diagnostic = "weituo_owner_retired_before_default_cast";
        DeferredPresentationCompleted?.Invoke(pending.Initial with { FeedbackDeferred = false,
            Diagnostic = Diagnostic, TargetFeedbackDiagnostic = "presentation_cancelled_canonical_retained" });
        PresentationHoldChanged?.Invoke();
    }
    private void FlushWeituo()
    { if (_weituo is { Active: true }) _weituo.Retire(_weituo.CastOwner); }
    private void RetireWeituoTarget(long id, int generation)
    {
        // Includes post-impact tail: a new generation must not inherit old Hit.
        if (_weituoTarget == (id, generation)) FlushWeituo();
    }
}

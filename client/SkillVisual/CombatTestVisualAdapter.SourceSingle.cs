using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual.SourceSingle;

namespace Jianxia2.Client.SkillVisual;

internal partial class CombatTestVisualAdapter
{
    private SourceSinglePresentationPlayer? _sourceSingle;
    private PendingSourceSingle? _pendingSourceSingle;
    private (long Id, int Generation)? _sourceSingleTarget;
    private sealed record PendingSourceSingle(long CastOwner, CombatTestVisualBatch Batch, ActorView Target,
        int Generation, Node Parent, CombatTestVisualResult Initial);
    internal bool SourceSingleFeedbackPending => _pendingSourceSingle is not null;
    internal int SourceSingleDamageSoundCount => _sourceSingle?.DamageSoundCount ?? 0;
    internal bool SourceSingleDamageSoundPlaying => _sourceSingle?.DamageSoundPlaying ?? false;
    internal SourceSinglePresentationPlayer? SourceSinglePlayerForInspection => _sourceSingle;

    private static string? SourceSingleCoverage(int skillId, string model)
    {
        // Only compiled approved entries are capabilities. Area skills are never inferred.
        if (!SourceSinglePresentationRegistry.TryGet(skillId, out var profile)) return null;
        return profile.TryGetBody(model, out _) ? profile.Coverage : "original_caster_unbound";
    }
    internal bool HoldsSourceSingleLife(CombatTestMonsterFrame frame, CombatTestMonsterPresentation monster, ActorView actor)
    {
        var p = _pendingSourceSingle;
        return p is not null && p.Batch.TargetDied && !monster.Alive &&
            _binding == frame.Binding && p.Batch.Binding == frame.Binding &&
            _combatEpoch == frame.CombatEpoch && p.Batch.CombatEpoch == frame.CombatEpoch &&
            frame.LastEventId >= p.Batch.LastEventId && p.Batch.TargetId == monster.EntityId &&
            p.Generation == monster.Generation && ReferenceEquals(p.Target, actor) &&
            actor.EntityId == monster.EntityId && actor.ModelPath == monster.ModelPath &&
            Valid(actor) && actor.GetParent() == p.Parent &&
            _sourceSingle is { Active: true, FeedbackDue: false, CastPlayed: true } && _sourceSingle.CastOwner == p.CastOwner;
    }
    private CombatTestVisualResult PlaySourceSingle(CombatTestVisualBatch batch, ActorView caster, ActorView target, int generation)
    {
        if (batch.SkillId == 2439 || batch.ExecutionKind != "test-proxy-single-impact" || batch.AreaTargets.Count != 0 ||
            !SourceSinglePresentationRegistry.TryGet(batch.SkillId, batch.SourceClientSkillId, out var profile) ||
            batch.SkillLevel < profile.MinimumSkillLevel || batch.SkillLevel > profile.MaximumSkillLevel)
            return new(batch, false, false, false, false, "original_source_mapping_unbound", "source_single_identity_or_level_unbound");
        if (!profile.TryGetBody(caster.ModelPath, out _) || caster.Dead || target.Dead)
            return new(batch, false, false, false, false, "original_caster_unbound", "source_single_actor_unavailable");
        // Retire the remaining older wrappers too. Actor leases alone cannot own an older sound/FX tail.
        _luohan?.Invalidate(); _jiaye?.Invalidate(); _wenshu?.Retire(_wenshuOrdinal);
        _wenshuOrdinal = 0; _wenshuTarget = null;
        _sourceSingle ??= new SourceSinglePresentationPlayer();
        if (!GodotObject.IsInstanceValid(_sourceSingle) || _sourceSingle.IsQueuedForDeletion())
            return new(batch, false, false, false, false, profile.Coverage, "source_single_player_retired");
        if (_sourceSingle.GetParent() is null) AddChild(_sourceSingle);
        long owner = checked(++_localCast); caster.FacePoint(target.Position);
        if (!_sourceSingle.Begin(owner, profile, caster, target, CompleteSourceSingle, RetiredSourceSingle))
            return new(batch, false, false, false, false, profile.Coverage, _sourceSingle.Diagnostic);
        if (!_sourceSingle.CastPlayed)
        {
            string diagnostic = _sourceSingle.Diagnostic; _sourceSingle.Retire(owner);
            return new(batch, false, false, false, false, profile.Coverage, diagnostic + ";feedback_immediate_missing_action");
        }
        _sourceSingleTarget = (batch.TargetId, generation); ChantCount++;
        if (batch.Events.Any(e => e.Kind == "PlayerDeath" && e.PlayerHpAfter == 0))
        {
            _sourceSingle.Retire(owner); CasterDeathRetireCount++;
            return new(batch, true, false, false, false, profile.Coverage, "source_single_terminal_caster_feedback_immediate")
                { CasterCastRetired = true, PresentationOwner = owner };
        }
        var result = new CombatTestVisualResult(batch, true, false, false, false, profile.Coverage, _sourceSingle.Diagnostic)
            { FeedbackDeferred = true, PresentationOwner = owner };
        _pendingSourceSingle = new(owner, batch, target, generation, target.GetParent(), result);
        return result;
    }
    private void CompleteSourceSingle(long owner)
    {
        if (_pendingSourceSingle is not { } p || p.CastOwner != owner) return;
        _pendingSourceSingle = null;
        CombatTestTargetFeedbackResult? feedback = null;
        string why = "source_single_target_retired_before_feedback";
        if (_binding == p.Batch.Binding && _combatEpoch == p.Batch.CombatEpoch && Valid(p.Target) && p.Target.GetParent() == p.Parent &&
            _targets.TryGetValue((p.Batch.TargetId, p.Generation), out var current) && ReferenceEquals(current, p.Target))
        {
            try { _sourceSingle?.PlayDamageSound(owner, p.Batch, p.Generation); }
            catch (Exception error) { why = "source_single_damage_sound_unavailable:" + error.GetType().Name; }
            try { feedback = _targetFeedback?.Play(p.Batch, p.Target, p.Generation); }
            catch (Exception error) { why = "source_single_feedback_failed:" + error.GetType().Name; }
        }
        if (feedback?.HurtPlayed == true) HurtCount++;
        if (feedback?.DeathPlayed == true) DeathCount++;
        var result = p.Initial with {
            FeedbackDeferred = false, TargetReactionPlayed = feedback?.HurtPlayed ?? false, TargetDeathPlayed = feedback?.DeathPlayed ?? false,
            DamageTextShown = feedback?.DamageTextShown ?? false, MissTextShown = feedback?.MissTextShown ?? false,
            TargetFeedbackDiagnostic = feedback?.Diagnostic ?? why,
            Diagnostic = "source_single_NEW_saved_default_stage;original_Hit_unresolved_no_substitute;" + (_sourceSingle?.Diagnostic ?? why) };
        Diagnostic = result.Diagnostic; DeferredPresentationCompleted?.Invoke(result); PresentationHoldChanged?.Invoke();
    }
    private void RetiredSourceSingle(long owner)
    {
        if (_sourceSingle?.CastOwner == owner) _sourceSingleTarget = null;
        if (_pendingSourceSingle is not { } p || p.CastOwner != owner) return;
        _pendingSourceSingle = null;
        Diagnostic = "source_single_owner_retired_before_feedback";
        DeferredPresentationCompleted?.Invoke(p.Initial with { FeedbackDeferred = false, Diagnostic = Diagnostic,
            TargetFeedbackDiagnostic = "presentation_cancelled_canonical_retained" });
        PresentationHoldChanged?.Invoke();
    }
    private void FlushSourceSingle()
    { if (_sourceSingle is { Active: true }) _sourceSingle.Retire(_sourceSingle.CastOwner); }
    private void RetireSourceSingleTarget(long id, int generation)
    { if (_sourceSingleTarget == (id, generation)) FlushSourceSingle(); }
}

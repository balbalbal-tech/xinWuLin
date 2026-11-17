using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual.Zhanmo;
using Jianxia2.Client.SkillVisual.Yangyan;

namespace Jianxia2.Client.SkillVisual;

internal partial class CombatTestVisualAdapter
{
    private ZhanmoUnityVisuals? _zhanmo;
    private PendingZhanmo? _pendingZhanmo;
    private (long Id, int Generation)? _daxumiVisualTarget;
    private (long Id, int Generation)? _descriptorVisualTarget;
    internal event Action<CombatTestVisualResult>? DeferredPresentationCompleted;
    internal event Action? PresentationHoldChanged;
    private sealed record PendingZhanmo(long Owner, CombatTestVisualBatch Batch, ActorView Caster, ActorView Target,
        int TargetGeneration, Node TargetParent, CombatTestVisualResult Initial);
    internal bool ZhanmoFeedbackPending => _pendingZhanmo is not null;

    internal bool HoldsZhanmoLife(CombatTestMonsterFrame frame, CombatTestMonsterPresentation monster, ActorView actor)
    {
        var p = _pendingZhanmo;
        return p is not null && p.Batch.TargetDied && !monster.Alive &&
            _binding == frame.Binding && p.Batch.Binding == frame.Binding &&
            _combatEpoch == frame.CombatEpoch && p.Batch.CombatEpoch == frame.CombatEpoch &&
            frame.LastEventId >= p.Batch.LastEventId && p.Batch.TargetId == monster.EntityId &&
            p.TargetGeneration == monster.Generation && ReferenceEquals(p.Target, actor) &&
            actor.EntityId == monster.EntityId && actor.ModelPath == monster.ModelPath &&
            Valid(actor) && actor.GetParent() == p.TargetParent && _zhanmo is { Active: true, CastDue: false } &&
            _zhanmo.CastOwner == p.Owner;
    }
    private CombatTestVisualResult PlayZhanmo(CombatTestVisualBatch batch, ActorView caster, ActorView target, int generation)
    {
        string coverage = batch.SkillId == 2328 ? Yulong.YulongPresentationProfile.Coverage : batch.SkillId == 2360 ? Wubu.WubuPresentationProfile.Coverage : batch.SkillId == 2440 ? Taying.TayingPresentationProfile.Coverage : batch.SkillId == 2438 ? Yangu.YanguPresentationProfile.Coverage : batch.SkillId == 2429 ? Shiduren.ShidurenPresentationProfile.Coverage : batch.SkillId == 2452 ? Shixue.ShixuePresentationProfile.Coverage : batch.SkillId == 41 ? Daxumi.DaxumiPresentationProfile.Coverage : batch.SkillId == 25 ? Fengmo.FengmoPresentationProfile.Coverage : batch.SkillId == 2329 ? Shanbeng.ShanbengPresentationProfile.Coverage : batch.SkillId == 2458 ? Yangyan.YangyanPresentationProfile.Coverage : batch.SkillId == 2359 ? Tumo.TumoPresentationProfile.Coverage : batch.SkillId == 27 ? Ranmu.RanmuPresentationProfile.Coverage : "original_zhanmo_chant_ready_channel_go_hit_unbound";
        if (batch.SkillId is not (24 or 25 or 27 or 41 or 2359 or 2458 or 2329 or 2452 or 2429 or 2438 or 2440 or 2360 or 2328) || batch.SourceClientSkillId != (batch.SkillId == 2328 ? 1034 : batch.SkillId == 2360 ? 11027 : batch.SkillId == 2440 ? 11393 : batch.SkillId == 2438 ? 11391 : batch.SkillId == 2429 ? 11019 : batch.SkillId == 2452 ? 12077 : batch.SkillId == 41 ? 11075 : batch.SkillId == 25 ? 11040 : batch.SkillId == 2329 ? 11022 : batch.SkillId == 2458 ? 11926 : batch.SkillId == 2359 ? 1038 : batch.SkillId == 27 ? 11037 : 11036) || !CombatTestVisualReceipts.AdmittedSingleImpact(batch))
            return new(batch, false, false, false, false, "original_source_mapping_unbound", "original_gs_client_skill_mapping_mismatch");
        if (!ZhanmoUnityVisuals.Supports(caster.ModelPath, batch.SkillId) || caster.Dead || target.Dead)
            return new(batch, false, false, false, false, "original_caster_unbound", "original_cast_actor_unavailable");
        _zhanmo ??= new ZhanmoUnityVisuals();
        if (!GodotObject.IsInstanceValid(_zhanmo) || _zhanmo.IsQueuedForDeletion())
            return new(batch, false, false, false, false, coverage, "zhanmo_layer_retired");
        if (_zhanmo.GetParent() is null) AddChild(_zhanmo);
        long owner = checked(++_localCast);
        caster.FacePoint(target.Position);
        if (!_zhanmo.Begin(owner, caster, target, CompleteZhanmoCastPoint, RetiredZhanmo, batch.SkillId))
            return new(batch, false, false, false, false, coverage, _zhanmo.Diagnostic);
        if (batch.SkillId is 2452 or 2429 or 2438 or 2440 or 2360 or 2328) _descriptorVisualTarget = (batch.TargetId, generation);
        if (batch.SkillId == 41) _daxumiVisualTarget = (batch.TargetId, generation);
        ChantCount++;
        if (batch.Events.Any(e => e.Kind == "PlayerDeath" && e.PlayerHpAfter == 0))
        {
            _zhanmo.Retire(owner); CasterDeathRetireCount++;
            return new(batch, true, false, false, false, coverage, "zhanmo_terminal_caster_feedback_immediate")
                { CasterCastRetired = true, PresentationOwner = owner };
        }
        var result = new CombatTestVisualResult(batch, true, false, false, false, coverage, _zhanmo.Diagnostic)
        { FeedbackDeferred = true, PresentationOwner = owner };
        _pendingZhanmo = new(owner, batch, caster, target, generation, target.GetParent(), result);
        return result;
    }
    private void CompleteZhanmoCastPoint(long owner)
    {
        if (_pendingZhanmo is not { } pending || pending.Owner != owner) return;
        _pendingZhanmo = null; // one attempt, including unavailable/retired native resources
        CombatTestTargetFeedbackResult? feedback = null;
        bool impact = false;
        string why = "zhanmo_target_retired_before_cast_point";
        if (_binding == pending.Batch.Binding && _combatEpoch == pending.Batch.CombatEpoch &&
            Valid(pending.Target) && pending.Target.GetParent() == pending.TargetParent &&
            _targets.TryGetValue((pending.Batch.TargetId, pending.TargetGeneration), out var current) && ReferenceEquals(current, pending.Target))
        {
            // Original catalog audio requires a real nonzero Damage+Hurt receipt.
            // It is independent of Go geometry and executes before target terminal-pose feedback.
            if (pending.Batch.SkillId == 41) try { _zhanmo?.PlayDaxumiDamageSound(owner, pending.Batch, pending.TargetGeneration); }
            catch (Exception error) { why = "daxumi_damage_sound_failed:" + error.GetType().Name; }
            if (pending.Batch.SkillId == 2328) try { _zhanmo?.PlayYulongDamageSound(owner, pending.Batch, pending.TargetGeneration); }
            catch (Exception error) { why = "yulong_damage_sound_unavailable:" + error.GetType().Name; }
            if (pending.Batch.SkillId is 2360 or 2328) try { impact = ShowWubuHit(pending); why = impact ? "original_hit4_started_NEW_compat" : "no_hit_for_nonpositive_or_unbound_target"; }
            catch (Exception error) { why = "wubu_hit_unavailable:" + error.GetType().Name; }
            if (pending.Batch.SkillId == 2458) try
            {
                impact = ShowYangyanPrimaryImpact(pending);
                why = impact ? "yangyan_NEW_adjustable_primary_hit_ring;original_hit_fx_empty" : "yangyan_no_new_effect_for_miss_or_unbound_hit";
            }
            catch (Exception error) { why = "yangyan_temporary_hit_effect_unavailable:" + error.GetType().Name; }
            try { feedback = _targetFeedback?.Play(pending.Batch, pending.Target, pending.TargetGeneration); }
            catch (Exception error) { why = "zhanmo_target_feedback_failed:" + error.GetType().Name; }
        }
        if (impact) ImpactCount++;
        if (feedback?.HurtPlayed == true) HurtCount++;
        if (feedback?.DeathPlayed == true) DeathCount++;
        var result = pending.Initial with {
            ImpactPlayed = impact, TargetReactionPlayed = feedback?.HurtPlayed ?? false, TargetDeathPlayed = feedback?.DeathPlayed ?? false,
            DamageTextShown = feedback?.DamageTextShown ?? false, MissTextShown = feedback?.MissTextShown ?? false,
            TargetFeedbackDiagnostic = feedback?.Diagnostic ?? why, FeedbackDeferred = false,
            Diagnostic = pending.Batch.SkillId == 2328 ? "yulong_NEW_single_proxy566ms;original_shared_4layerHit_NEW_compat;bwqC_positive_Damage_only;" + why : pending.Batch.SkillId == 2360 ? "wubu_NEW_single_proxy500ms;original_4layerHit_NEW_nullSprite_origin_billboard_stretch_PRNG;" + why : pending.Batch.SkillId == 2440 ? "taying_NEW_single_proxy_effect_Cast966ms;Sector_ReferenceScript213_unrestored" : pending.Batch.SkillId == 2438 ? "yangu_NEW_single_proxy_effect_Channel866ms;original_Cast1732ms_Rect_ReferenceAura_unrestored" : pending.Batch.SkillId == 2429 ? "shiduren_NEW_default_cast_point600ms;partial128of136_no_fx_audio" : pending.Batch.SkillId == 2452 ? "shixue_NEW_default_cast_point366ms;ready_go_hit_missile_empty" : pending.Batch.SkillId == 41 ? "daxumi_NEW_default_cast_point433ms;ready_hit_empty;go_mesh_unbound;" + _zhanmo?.Diagnostic : pending.Batch.SkillId == 25 ? "fengmo_default_cast_point600ms;go_alias_unbound;hit_mesh_unbound;missile_subskill_unimplemented" : pending.Batch.SkillId == 2329 ? "shanbeng_default_cast_point500ms;ready_go_hit_missile_empty" : pending.Batch.SkillId == 2458 ? "yangyan_default_cast_point633ms;original_hit_fx_sound_empty;NEW_primary_hit_ring=" + impact + ";" + why : pending.Batch.SkillId == 2359 ? "tumo_default_cast_point;ready_go_hit_missile_empty" : pending.Batch.SkillId == 27 ? "ranmu_default_cast_point;go_hit_empty;missile_audio_event_unbound" : "zhanmo_default_cast_point;go_hit_addressable_unbound" };
        Diagnostic = result.Diagnostic;
        DeferredPresentationCompleted?.Invoke(result);
        PresentationHoldChanged?.Invoke();
    }
    private bool ShowYangyanPrimaryImpact(PendingZhanmo pending)
    {
        var damage = pending.Batch.Events.SingleOrDefault(e => e.Kind == "Damage");
        var hurt = pending.Batch.Events.SingleOrDefault(e => e.Kind == "Hurt");
        if (pending.Batch.SkillId != 2458 || pending.Batch.SourceClientSkillId != 11926 ||
            damage is not { Damage: > 0 } || hurt is null ||
            damage.OperationId != pending.Batch.OperationId || hurt.OperationId != damage.OperationId ||
            damage.SkillId != 2458 || hurt.SkillId != 2458 ||
            damage.TargetId != pending.Batch.TargetId || hurt.TargetId != damage.TargetId ||
            damage.TargetGeneration != pending.TargetGeneration || hurt.TargetGeneration != damage.TargetGeneration ||
            damage.HpBefore <= damage.HpAfter || damage.HpAfter < 0 ||
            (long)damage.HpBefore - damage.HpAfter != damage.Damage ||
            pending.Batch.TargetDied != (damage.HpAfter == 0) ||
            !Valid(pending.Caster) || pending.Caster.Dead || !Valid(pending.Target) || pending.Target.Dead)
            return false;
        var effect = new YangyanPrimaryImpactEffect();
        if (!effect.Initialize(pending.Target)) { effect.Free(); return false; }
        return true;
    }
    private void RetiredZhanmo(long owner)
    {
        if (_zhanmo?.CastOwner == owner) { _daxumiVisualTarget = null; _descriptorVisualTarget = null; }
        if (_pendingZhanmo is not { } pending || pending.Owner != owner) return;
        // The state remains authoritative. Retirement discards this visual
        // schedule; the owning view immediately reconciles the terminal pose.
        _pendingZhanmo = null;
        Diagnostic = pending.Batch.SkillId == 2328 ? "yulong_owner_retired_before566ms" : pending.Batch.SkillId == 2360 ? "wubu_owner_retired_before500ms" : pending.Batch.SkillId == 2440 ? "taying_owner_retired_before_effect_Cast966ms" : pending.Batch.SkillId == 2438 ? "yangu_owner_retired_before_effect_Channel866ms" : pending.Batch.SkillId == 2429 ? "shiduren_owner_retired_before_default_cast" : pending.Batch.SkillId == 2452 ? "shixue_owner_retired_before_default_cast" : pending.Batch.SkillId == 41 ? "daxumi_owner_retired_before_default_cast" : pending.Batch.SkillId == 25 ? "fengmo_owner_retired_before_default_cast" : pending.Batch.SkillId == 2329 ? "shanbeng_owner_retired_before_default_cast" : pending.Batch.SkillId == 2458 ? "yangyan_owner_retired_before_default_cast" : pending.Batch.SkillId == 2359 ? "tumo_owner_retired_before_default_cast" : pending.Batch.SkillId == 27 ? "ranmu_owner_retired_before_default_cast" : "zhanmo_owner_retired_before_default_cast";
        DeferredPresentationCompleted?.Invoke(pending.Initial with { FeedbackDeferred = false,
            Diagnostic = Diagnostic, TargetFeedbackDiagnostic = "presentation_cancelled_canonical_retained" });
        PresentationHoldChanged?.Invoke();
    }
    private void FlushPendingZhanmo()
    {
        FlushSourceSingle();
        FlushWubuHit();
        // A newer admitted cast supersedes the prior actor presentation. It is
        // cancellation, never an invented early original Cast point. Retire's
        // callback releases the exact pose hold and the view reconciles its
        // already-authoritative terminal state immediately.
        if (_zhanmo is { Active: true }) _zhanmo.Retire(_zhanmo.CastOwner);
    }
    private void RetireZhanmoTarget(long id, int generation)
    {
        if (_descriptorVisualTarget == (id, generation) && _zhanmo is { Active: true })
            _zhanmo.Retire(_zhanmo.CastOwner);
        // GS41 may still own a post-Cast catalog sound after pending feedback is consumed.
        if (_daxumiVisualTarget == (id, generation) && _zhanmo is { Active: true })
            _zhanmo.Retire(_zhanmo.CastOwner);
        if (_pendingZhanmo is { } p && p.Batch.TargetId == id && p.TargetGeneration == generation)
            _zhanmo?.Retire(p.Owner);
    }
}

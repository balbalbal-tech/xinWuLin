using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual.Wenshu;

namespace Jianxia2.Client.SkillVisual;

internal sealed record CombatTestVisualResult(CombatTestVisualBatch Receipt, bool CastPlayed, bool ImpactPlayed, bool TargetReactionPlayed,
    bool TargetDeathPlayed, string Coverage, string Diagnostic)
{
    // CastPlayed means the exact sampler was started, not that its full duration
    // was shown. This distinguishes a same-receipt terminal caster interruption.
    internal bool CasterCastRetired { get; init; }
    internal bool FeedbackDeferred { get; init; }
    internal long PresentationOwner { get; init; }
    internal bool DamageTextShown { get; init; }
    internal bool MissTextShown { get; init; }
    internal string TargetFeedbackDiagnostic { get; init; } = "not_consumed";
}

/// <summary>NEW instantaneous test-result presentation. The lower-level original
/// samplers/effects are reused without translating test receipts into ActiveSkill
/// contracts. Original cast length is visual only; HP never enters this node.</summary>
internal partial class CombatTestVisualAdapter : Node
{
    private CombatTestViewBinding? _binding;
    private string _combatEpoch = "";
    private long _localEpoch, _localCast, _lastEvent;
    private SkillVisualFence _fence;
    private readonly Dictionary<(long Id, int Generation), ActorView> _targets = new();
    private ActorView? _caster;
    private LuohanUnityVisuals? _luohan;
    private JiayeUnityVisuals? _jiaye;
    private WenshuUnityVisuals? _wenshu;
    private CombatTestTargetFeedback? _targetFeedback;
    private long _wenshuOrdinal;
    private ActorView? _wenshuTarget;
    internal string Diagnostic { get; private set; } = "inactive";
    internal int ChantCount { get; private set; }
    internal int ImpactCount { get; private set; }
    internal int HurtCount { get; private set; }
    internal int DeathCount { get; private set; }
    internal int DamageTextCount => _targetFeedback?.DamageTextCount ?? 0;
    internal int MissTextCount => _targetFeedback?.MissTextCount ?? 0;
    internal int ActiveFeedbackTextCount => _targetFeedback?.ActiveTextCount ?? 0;
    internal int CasterDeathRetireCount { get; private set; }
    internal int HitSoundCount => (_luohan?.HitSoundCount ?? 0) + (_jiaye?.HitSoundCount ?? 0) + (_wenshu?.HitSoundCount ?? 0) + (_zhanmo?.SoundCount ?? 0) + (_weituo?.HitSoundCount ?? 0) + DaxumiHitSoundCount + YulongDamageSoundCount + SourceSingleDamageSoundCount;
    internal int DaxumiHitSoundCount => _zhanmo?.DaxumiHitSoundCount ?? 0;
    internal int YulongDamageSoundCount => _zhanmo?.YulongDamageSoundCount ?? 0;
    internal bool YulongDamageSoundPlaying => _zhanmo?.YulongDamageSoundPlaying ?? false;
    internal int SourceChannelSoundCount => _zhanmo?.SoundCount ?? 0;
    internal bool AutomaticAdvance { get; set; } = true;
    internal int ActiveVisualCount => (_luohan?.ActiveCount ?? 0) + (_jiaye?.ActiveCount ?? 0) + (_wenshu?.ActiveNodeCount ?? 0) + (_zhanmo?.ActiveNodeCount ?? 0) + (_weituo?.ActiveNodeCount ?? 0) + WubuHitVisibleCount + (_sourceSingle?.ActiveNodeCount ?? 0);

    internal static bool KnownImpactTarget(string modelPath) => modelPath is
        "res://assets/characters/monster_10025.gltf" or "res://assets/characters/monster_10001.gltf";
    private static bool KnownImpactTargetForSkill(int skillId, string modelPath) =>
        skillId == 39 ? WenshuImpactTargets.Supports(modelPath) :
        KnownImpactTarget(modelPath) || (skillId is 35 or 36) && modelPath == HumanoidImpactTargets.Model;
    internal static string Coverage(int skillId, string casterModel, string targetModel) =>
        skillId == 46 ? (casterModel == TrainingAssets.Model ? "NEW_saved_fuhu_caster_only_original_stages_unresolved" : "original_caster_unbound") :
        SourceSingleCoverage(skillId, casterModel) is { } sourceCoverage ? sourceCoverage :
        skillId == 38 ? (Weituo.WeituoUnityVisuals.Supports(casterModel) ? WeituoCoverage : "original_caster_unbound") :
        skillId == 2328 ? (Zhanmo.ZhanmoUnityVisuals.Supports(casterModel, 2328) ? Yulong.YulongPresentationProfile.Coverage : "original_caster_unbound") :
        skillId == 2360 ? (Zhanmo.ZhanmoUnityVisuals.Supports(casterModel, 2360) ? Wubu.WubuPresentationProfile.Coverage : "original_caster_unbound") :
        skillId == 2440 ? (Zhanmo.ZhanmoUnityVisuals.Supports(casterModel, 2440) ? Taying.TayingPresentationProfile.Coverage : "original_caster_unbound") :
        skillId == 2438 ? (Zhanmo.ZhanmoUnityVisuals.Supports(casterModel, 2438) ? Yangu.YanguPresentationProfile.Coverage : "original_caster_unbound") :
        skillId == 2429 ? (Zhanmo.ZhanmoUnityVisuals.Supports(casterModel, 2429) ? Shiduren.ShidurenPresentationProfile.Coverage : "original_caster_unbound") :
        skillId == 2452 ? (Zhanmo.ZhanmoUnityVisuals.Supports(casterModel, 2452) ? Shixue.ShixuePresentationProfile.Coverage : "original_caster_unbound") :
        skillId == 41 ? (Zhanmo.ZhanmoUnityVisuals.Supports(casterModel, 41) ? Daxumi.DaxumiPresentationProfile.Coverage : "original_caster_unbound") :
        skillId == 25 ? (Zhanmo.ZhanmoUnityVisuals.Supports(casterModel, 25) ? Fengmo.FengmoPresentationProfile.Coverage : "original_caster_unbound") :
        skillId == 2329 ? (Zhanmo.ZhanmoUnityVisuals.Supports(casterModel, 2329) ? Shanbeng.ShanbengPresentationProfile.Coverage : "original_caster_unbound") :
        skillId == 2458 ? (Zhanmo.ZhanmoUnityVisuals.Supports(casterModel, 2458) ? Yangyan.YangyanPresentationProfile.Coverage : "original_caster_unbound") :
        skillId == 2359 ? (Zhanmo.ZhanmoUnityVisuals.Supports(casterModel, 2359) ? Tumo.TumoPresentationProfile.Coverage : "original_caster_unbound") :
        skillId == 27 ? (Zhanmo.ZhanmoUnityVisuals.Supports(casterModel, 27) ? Ranmu.RanmuPresentationProfile.Coverage : "original_caster_unbound") :
        skillId == 24 ? (Zhanmo.ZhanmoUnityVisuals.Supports(casterModel) ? "original_zhanmo_chant_ready_channel_go_hit_unbound" : "original_caster_unbound") :
        skillId is not (35 or 36 or 39) ? "original_skill_unbound" :
        casterModel != TrainingAssets.Model ? "original_caster_unbound" :
        KnownImpactTargetForSkill(skillId,targetModel) ? "original_cast_and_whitelisted_impact" : "original_cast_only_target_impact_unbound";

    internal bool Activate(CombatTestViewBinding binding, string combatEpoch)
    {
        if (!IsInsideTree() || !CombatTestMonsterProjection.ValidBinding(binding) ||
            combatEpoch is not { Length: 32 } || !combatEpoch.All(char.IsAsciiHexDigit)) return Reject("invalid_visual_context");
        if (_binding == binding) return _combatEpoch == combatEpoch || Reject("combat_epoch_requires_new_view");
        // The owning AdventureView retires this node on every scene lifecycle change.
        // Replacing a live binding in place is deliberately forbidden.
        if (_binding is not null) return Reject("visual_context_requires_retirement");
        _binding = binding; _combatEpoch = combatEpoch;
        _fence = new(binding.CharacterId, checked(++_localEpoch), binding.CharacterGeneration);
        _targetFeedback ??= new CombatTestTargetFeedback();
        if (_targetFeedback.GetParent() is null) AddChild(_targetFeedback);
        if (!_targetFeedback.Activate(binding, combatEpoch)) { Invalidate(); return Reject("target_feedback_activation_failed"); }
        Diagnostic = "ready"; return true;
    }

    // The caller supplies the currently displayed actor generations, never the
    // generations copied from the batch. This runs BEFORE snapshot terminal-pose
    // reconciliation. After this returns, canonical HP/labels still update now.
    internal CombatTestVisualResult Play(CombatTestVisualBatch batch, ActorView caster, int casterGeneration,
        ActorView target, int targetGeneration)
    {
        CombatTestVisualResult? visual = null;
        CombatTestTargetFeedbackResult? feedback = null;
        bool admitted = false;
        string feedbackFailure = "not_consumed";
        try { visual = PlayOriginal(batch, caster, casterGeneration, target, targetGeneration, out admitted); }
        catch (Exception error)
        {
            // Presentation capability is not authority for target feedback.
            visual = new(batch, false, false, false, false, "original_visual_failed",
                "original_visual_failed:" + error.GetType().Name + ":" + error.Message);
        }
        finally
        {
            // Impact attaches while the current target is still alive. Only
            // afterward may the independent target event select its death clip.
            // Missing/throwing caster assets must not suppress this Saved result.
            if (admitted && visual?.FeedbackDeferred != true)
            {
                try { feedback = _targetFeedback?.Play(batch, target, targetGeneration); }
                catch (Exception error) { feedbackFailure = "target_feedback_failed:" + error.GetType().Name; }
            }
        }
        if (feedback is not null)
        {
            if (feedback.HurtPlayed) HurtCount++;
            if (feedback.DeathPlayed) DeathCount++;
        }
        var result = visual! with {
            TargetReactionPlayed = feedback?.HurtPlayed ?? false,
            TargetDeathPlayed = feedback?.DeathPlayed ?? false,
            DamageTextShown = feedback?.DamageTextShown ?? false,
            MissTextShown = feedback?.MissTextShown ?? false,
            TargetFeedbackDiagnostic = feedback?.Diagnostic ?? feedbackFailure };
        Diagnostic = result.Diagnostic;
        return result;
    }
    private CombatTestVisualResult PlayOriginal(CombatTestVisualBatch batch, ActorView caster, int casterGeneration,
        ActorView target, int targetGeneration, out bool admitted)
    {
        admitted = false;
        CombatTestVisualResult Finish(bool cast, bool impact, bool hurt, bool death, string coverage, string diagnostic)
        { Diagnostic = diagnostic; return new(batch, cast, impact, hurt, death, coverage, diagnostic)
            { CasterCastRetired = cast && batch.Events.Any(e => e.Kind == "PlayerDeath" && e.PlayerHpAfter == 0) }; }
        const string none = "original_visual_not_played";
        if (!CombatTestVisualReceipts.AdmittedSingleImpact(batch))
            return Finish(false,false,false,false,none,"single_impact_execution_receipt_not_admitted");
        if (batch.SkillId == 2439 || batch.ExecutionKind == "test-proxy-circle-pulse" || batch.AreaTargets.Count != 0)
            return Finish(false, false, false, false, none, "single_entry_rejects_area");
        if (_binding is null || batch.Binding != _binding || batch.CombatEpoch != _combatEpoch ||
            casterGeneration != _binding.CharacterGeneration || targetGeneration != batch.TargetGeneration ||
            !Valid(caster) || !Valid(target) || caster.EntityId != _binding.CharacterId ||
            target.EntityId != batch.TargetId || target.ModelPath != batch.TargetModelPath || caster == target)
            return Finish(false, false, false, false, none, "stale_visual_actor_or_context");
        if (batch.FirstEventId <= _lastEvent || batch.Events.Count is < 3 or > 6 ||
            batch.Events[0].Kind != "Cast" || batch.Events[^1].Kind != "Completed")
            return Finish(false, false, false, false, none, "duplicate_or_invalid_visual_batch");
        // Consume before loading: missing assets never make a future poll replay it.
        _lastEvent = batch.LastEventId;
        if (_caster is not null && _caster != caster ||
            _targets.TryGetValue((batch.TargetId, targetGeneration), out var old) && old != target)
            return Finish(false, false, false, false, none, "same_generation_actor_replaced");
        _caster = caster; _targets[(batch.TargetId, targetGeneration)] = target;
        admitted = true; // common identity/once gates passed before any skill-specific capability
        FlushFuhuSavedCaster(); FlushPendingZhanmo(); FlushWeituo();
        if (batch.SkillId == 46) return PlayFuhuSavedCaster(batch, caster, target, targetGeneration);
        if (SourceSingle.SourceSinglePresentationRegistry.TryGet(batch.SkillId, batch.SourceClientSkillId, out _)) return PlaySourceSingle(batch, caster, target, targetGeneration);
        // Routing is configuration; each backend still validates its own mechanism and source identity.
        switch (SourceSkillVisualRouting.BackendFor(batch.SkillId))
        {
            case SourceSkillVisualBackend.Weituo: return PlayWeituo(batch, caster, target, targetGeneration);
            case SourceSkillVisualBackend.Zhanmo: return PlayZhanmo(batch, caster, target, targetGeneration);
        }
        string coverage = Coverage(batch.SkillId, caster.ModelPath, target.ModelPath);
        int expectedSource = batch.SkillId switch { 35 => 11069, 36 => 11070, 39 => 11073, _ => 0 };
        if (expectedSource != 0 && (batch.SourceClientSkillId != expectedSource || !CombatTestVisualReceipts.AdmittedSingleImpact(batch)))
            return Finish(false, false, false, false, "original_source_mapping_unbound", "original_gs_client_skill_mapping_mismatch");
        if (caster.Dead || target.Dead || coverage is "original_skill_unbound" or "original_caster_unbound")
            return Finish(false, false, false, false, coverage, "original_cast_actor_unavailable");
        long ordinal = checked(++_localCast); bool chant = false, impact = false, hurt = false, death = false;
        try
        {
            // These adapters preserve exact original clip bindings, named $hit
            // children, source textures and sounds. No placeholder is created.
            if (!EnsureOriginalLayer(batch.SkillId))
                return Finish(false, false, false, false, coverage, "original_skill_layer_unavailable");
            caster.FacePoint(target.Position);
            if (batch.SkillId == 39)
            {
                // The NEW wrapper reserves an actor-issued animation lease. This
                // logical ordinal stays adapter-local and is never an actor token.
                _wenshuOrdinal = ordinal; _wenshuTarget = target;
                chant = _wenshu!.Begin(ordinal, caster, target);
            }
            else chant = batch.SkillId == 35 ? _luohan!.PlayChant(_fence, ordinal, batch.FirstEventId, caster) :
                _jiaye!.PlayChant(_fence, ordinal, batch.FirstEventId, caster);
            if (!chant) return Finish(false, false, false, false, none,
                batch.SkillId == 39 ? _wenshu!.Diagnostic : batch.SkillId == 35 ? _luohan!.Diagnostic : _jiaye!.Diagnostic);
            ChantCount++;
            if (batch.Events.Any(e => e.Kind == "PlayerDeath" && e.PlayerHpAfter == 0))
            {
                // Only the exact original sampler just started belongs to this
                // receipt. Keep the real target impact; canonical player Dead
                // still comes from the later server World/actor observation.
                _luohan?.RetireChant(ordinal); _jiaye?.RetireChant(ordinal);
                if (batch.SkillId == 39) _wenshu!.RetireChant(ordinal);
                CasterDeathRetireCount++;
            }
            var receivedHurt = batch.Events.SingleOrDefault(e => e.Kind == "Hurt");
            if (receivedHurt is null) return Finish(true, false, false, false, coverage, "original_cast_server_miss");
            if (!KnownImpactTargetForSkill(batch.SkillId,target.ModelPath))
                return Finish(true, false, false, false, coverage, "original_target_impact_unbound");
            if (batch.SkillId == 35)
            {
                // No model10001 body translation is applied to another model.
                _luohan!.ImpactPlacement = target.ModelPath == NoviceHuntingAssets.Model ?
                    LuohanImpactPlacement.ForRabbit() : target.ModelPath == HumanoidImpactTargets.Model ?
                    LuohanImpactPlacement.Humanoid : LuohanImpactPlacement.FromProject();
                impact = _luohan.PlayImpact(_fence, ordinal, receivedHurt.EventId, caster, target);
            }
            else if (batch.SkillId == 39) impact = _wenshu!.ShowImpact(ordinal);
            else
            {
                _jiaye!.ImpactPlacement = target.ModelPath == HumanoidImpactTargets.Model ?
                    JiayeImpactPlacement.Humanoid : JiayeImpactPlacement.Raw;
                impact = _jiaye.PlayImpact(_fence, ordinal, receivedHurt.EventId, caster, target);
            }
            if (!impact) return Finish(true, false, false, false, "original_cast_only_impact_failed",
                batch.SkillId == 39 ? _wenshu!.Diagnostic : batch.SkillId == 35 ? _luohan!.Diagnostic : _jiaye!.Diagnostic);
            ImpactCount++;
            // Server Completed is not an animation-end event. Let the source
            // sampler and 1.5s original effect lifetime finish independently.
            // Retaliation/player HP is display-only here; no AI attack is invented.
            return Finish(chant, impact, hurt, death, coverage, "original_visuals_from_saved_instant_result");
        }
        catch (Exception error)
        {
            _luohan?.CancelCast(ordinal); _jiaye?.CancelCast(ordinal);
            if (batch.SkillId == 39) _wenshu?.Retire(ordinal);
            return Finish(false, false, hurt, death, "original_visual_cancelled_after_failure",
                "original_visual_asset_or_binding_failed:" + error.Message);
        }
    }
    // Load/activate only the exact requested skill layer. A different layer's
    // initialization failure is never a prerequisite for current target feedback.
    private bool EnsureOriginalLayer(int skill)
    {
        if (skill == 35)
        {
            _luohan ??= new LuohanUnityVisuals { AutomaticAdvance=false, ApplyWorldOrderCompatibility=true };
            if (!GodotObject.IsInstanceValid(_luohan) || _luohan.IsQueuedForDeletion()) return false;
            if (_luohan.GetParent() is null) AddChild(_luohan);
            return _luohan.Activate(_fence);
        }
        if (skill == 36)
        {
            _jiaye ??= new JiayeUnityVisuals { AutomaticAdvance=false, ApplyWorldOrderCompatibility=true, ApplyRabbitAnchorCompatibility=true };
            if (!GodotObject.IsInstanceValid(_jiaye) || _jiaye.IsQueuedForDeletion()) return false;
            if (_jiaye.GetParent() is null) AddChild(_jiaye);
            return _jiaye.Activate(_fence);
        }
        if (skill == 39)
        {
            _wenshu ??= new WenshuUnityVisuals { AutomaticAdvance=false };
            if (!GodotObject.IsInstanceValid(_wenshu) || _wenshu.IsQueuedForDeletion()) return false;
            if (_wenshu.GetParent() is null) AddChild(_wenshu);
            return true;
        }
        return false;
    }
    internal void RetireTarget(long id, int generation)
    {
        RetireFuhuSavedTarget(id, generation); RetireSourceSingleTarget(id, generation); RetireWubuHitTarget(id, generation); RetireZhanmoTarget(id, generation); RetireWeituoTarget(id, generation); RetireAreaTarget(id, generation);
        _targetFeedback?.RetireTarget(id, generation);
        if (!_targets.Remove((id, generation), out var target)) return;
        _luohan?.Despawn(target); _jiaye?.Despawn(target);
        if (ReferenceEquals(target,_wenshuTarget))
        { _wenshu?.Retire(_wenshuOrdinal); _wenshuTarget=null; _wenshuOrdinal=0; }
    }
    internal void Invalidate()
    {
        FlushFuhuSavedCaster(); FlushSourceSingle(); FlushWubuHit(); _pendingArea = null; _pendingZhanmo = null; _pendingWeituo = null; FlushWeituo(); _weituoTarget = null;
        if (_zhanmo is { Active: true }) _zhanmo.Retire(_zhanmo.CastOwner);
        _targetFeedback?.Invalidate();
        _luohan?.Invalidate(); _jiaye?.Invalidate(); _binding = null; _combatEpoch = "";
        _wenshu?.Retire(_wenshuOrdinal); _wenshuOrdinal=0; _wenshuTarget=null;
        _targets.Clear(); _caster = null; _lastEvent = 0; Diagnostic = "retired_visual_context";
    }
    public override void _Ready() => ProcessPriority = 25;
    public override void _Process(double delta)
    { if (AutomaticAdvance) Advance(delta); }
    internal void Advance(double delta)
    {
        if (!double.IsFinite(delta) || delta < 0) throw new ArgumentOutOfRangeException(nameof(delta));
        if (_binding is null) return;
        try { if (_sourceSingle is { Active: true }) _sourceSingle.Advance(_sourceSingle.CastOwner, delta); AdvanceWubuHit(delta); if (_weituo is { Active: true }) _weituo.Advance(_weituo.CastOwner, delta); if (_zhanmo is { Active: true }) _zhanmo.Advance(_zhanmo.CastOwner, delta); _luohan?.Advance(delta); _jiaye?.Advance(delta); if (_wenshuOrdinal>0) _wenshu?.Advance(_wenshuOrdinal,delta); }
        catch (Exception error)
        {
            // An original FX failure retires that presentation layer only.
            // Keep the identity/watermark and target feedback alive for later
            // valid receipts; snapshots must never replay the failed effect.
            if (_luohan is not null && GodotObject.IsInstanceValid(_luohan)) _luohan.Invalidate();
            if (_jiaye is not null && GodotObject.IsInstanceValid(_jiaye)) _jiaye.Invalidate();
            if (_wenshu is not null && GodotObject.IsInstanceValid(_wenshu)) _wenshu.Retire(_wenshuOrdinal);
            _wenshuOrdinal=0; _wenshuTarget=null;
            if (_zhanmo is { Active: true }) _zhanmo.Retire(_zhanmo.CastOwner);
            FlushFuhuSavedCaster(); FlushSourceSingle(); FlushWeituo(); FlushWubuHit();
            Diagnostic = "original_visual_tick_retired:" + error.GetType().Name + ":" + error.Message;
        }
    }
    public override void _ExitTree() => Invalidate();
    private static bool Valid(ActorView actor) => GodotObject.IsInstanceValid(actor) && actor.IsInsideTree() &&
        !actor.IsQueuedForDeletion() && actor.NativePresentation && actor.SourceMeshCount > 0;
    private bool Reject(string code) { Diagnostic = code; return false; }
}

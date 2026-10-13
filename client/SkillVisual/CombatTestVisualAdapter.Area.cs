using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual.Zhanmo;

namespace Jianxia2.Client.SkillVisual;

internal partial class CombatTestVisualAdapter
{
    private sealed record AreaActor(ActorView Actor, int Generation, Node Parent);
    private sealed record PendingArea(long Owner, CombatTestVisualBatch Batch,
        Dictionary<long,AreaActor> Actors, Func<long,(ActorView Actor,int Generation)?> Resolve,
        CombatTestVisualResult Initial);
    private PendingArea? _pendingArea;
    internal bool HoldsAreaLife(CombatTestMonsterFrame frame, CombatTestMonsterPresentation monster, ActorView actor)
    {
        var p=_pendingArea;
        return p is not null && !monster.Alive && p.Batch.Binding==frame.Binding && _binding==frame.Binding &&
            p.Batch.CombatEpoch==frame.CombatEpoch && frame.LastEventId>=p.Batch.LastEventId &&
            p.Batch.AreaTargets.Any(r=>r.TargetId==monster.EntityId && r.Generation==monster.Generation && r.Died) &&
            p.Actors.TryGetValue(monster.EntityId,out var shown) && ReferenceEquals(shown.Actor,actor) &&
            shown.Generation==monster.Generation && Valid(actor) && actor.GetParent()==shown.Parent &&
            actor.ModelPath==monster.ModelPath && _zhanmo is {Active:true,CastDue:false} && _zhanmo.CastOwner==p.Owner;
    }
    internal CombatTestVisualResult PlayArea(CombatTestVisualBatch batch, ActorView caster, int casterGeneration,
        Func<long,(ActorView Actor,int Generation)?> resolve)
    {
        CombatTestVisualResult Empty(string why) => new(batch,false,false,false,false,"NEW_circle_pulse_original_cast_unbound",why);
        if (_binding is null || batch.Binding!=_binding || batch.CombatEpoch!=_combatEpoch ||
            casterGeneration!=_binding.CharacterGeneration || !Valid(caster) || caster.EntityId!=_binding.CharacterId ||
            batch.SkillId!=2439 || batch.SourceClientSkillId!=11392 || batch.ExecutionKind!="test-proxy-circle-pulse" ||
            batch.AreaTargets.Count is <1 or >3 || batch.FirstEventId<=_lastEvent)
            return Empty("stale_or_duplicate_area_visual_context");
        _lastEvent=batch.LastEventId;
        if (_caster is not null && !ReferenceEquals(_caster,caster))return Empty("same_generation_area_caster_replaced");
        _caster=caster;
        FlushPendingZhanmo(); FlushWeituo();
        var actors=new Dictionary<long,AreaActor>();
        foreach(var receipt in batch.AreaTargets)
            if(resolve(receipt.TargetId) is {} shown && shown.Generation==receipt.Generation &&
                Valid(shown.Actor) && shown.Actor.ModelPath==receipt.ModelPath && shown.Actor.EntityId==receipt.TargetId)
                actors.Add(receipt.TargetId,new(shown.Actor,shown.Generation,shown.Actor.GetParent()));
        if (!actors.TryGetValue(batch.TargetId,out var main) || caster.Dead || main.Actor.Dead ||
            !ZhanmoUnityVisuals.Supports(caster.ModelPath,2439)) return PlayAreaPulse(batch,actors,resolve);
        try
        {
            _zhanmo??=new ZhanmoUnityVisuals();
            if(!GodotObject.IsInstanceValid(_zhanmo)||_zhanmo.IsQueuedForDeletion())return PlayAreaPulse(batch,actors,resolve);
            if(_zhanmo.GetParent() is null)AddChild(_zhanmo);
            long owner=checked(++_localCast); caster.FacePoint(main.Actor.Position);
            if(!_zhanmo.Begin(owner,caster,main.Actor,CompleteAreaPulse,RetiredArea,2439))return PlayAreaPulse(batch,actors,resolve);
            ChantCount++;
            if(batch.Events.Any(e=>e.Kind=="PlayerDeath" && e.PlayerHpAfter==0))
            {
                _zhanmo.Retire(owner); CasterDeathRetireCount++;
                return PlayAreaPulse(batch,actors,resolve) with {CastPlayed=true,CasterCastRetired=true,PresentationOwner=owner};
            }
            var initial=new CombatTestVisualResult(batch,true,false,false,false,"original_qilin_action_NEW_circle_pulse",
                "qilin_NEW_pulse_waiting_original_cast1000ms") {FeedbackDeferred=true,PresentationOwner=owner};
            _pendingArea=new(owner,batch,actors,resolve,initial);
            return initial;
        }
        catch(Exception)
        { if(_zhanmo is {Active:true})_zhanmo.Retire(_zhanmo.CastOwner); return PlayAreaPulse(batch,actors,resolve); }
    }
    private void CompleteAreaPulse(long owner)
    {
        if(_pendingArea is not {} p || p.Owner!=owner)return;
        _pendingArea=null;
        var result=PlayAreaPulse(p.Batch,p.Actors,p.Resolve) with {CastPlayed=true,PresentationOwner=owner,
            Coverage="original_qilin_action_NEW_circle_pulse",Diagnostic="qilin_NEW_circle_pulse_at_original_cast1000ms;original_area_chain_unrestored"};
        Diagnostic=result.Diagnostic; DeferredPresentationCompleted?.Invoke(result); PresentationHoldChanged?.Invoke();
    }
    private void RetiredArea(long owner)
    {
        if(_pendingArea is not {} p || p.Owner!=owner)return;
        _pendingArea=null;
        Diagnostic="qilin_presentation_cancelled_canonical_retained";
        DeferredPresentationCompleted?.Invoke(p.Initial with {FeedbackDeferred=false,Diagnostic=Diagnostic,
            TargetFeedbackDiagnostic="area_pulse_cancelled_without_replay"});
        PresentationHoldChanged?.Invoke();
    }
    private void RetireAreaTarget(long id,int generation)
    {
        // A retired additional life is skipped individually at the common pulse.
        // Retiring the main target cancels the caster's original source sampler.
        if(_pendingArea is {} p && p.Batch.TargetId==id && p.Batch.TargetGeneration==generation)
            _zhanmo?.Retire(p.Owner);
    }
    private CombatTestVisualResult PlayAreaPulse(CombatTestVisualBatch batch,Dictionary<long,AreaActor> actors,
        Func<long,(ActorView Actor,int Generation)?> resolve)
    {
        bool hurt=false,death=false,damage=false,miss=false;
        var diagnostics=new List<string>();
        foreach(var receipt in batch.AreaTargets)
        {
            var current=resolve(receipt.TargetId);
            if (_binding!=batch.Binding || _combatEpoch!=batch.CombatEpoch || current is not {} shown ||
                shown.Generation!=receipt.Generation || !actors.TryGetValue(receipt.TargetId,out var captured) ||
                !ReferenceEquals(captured.Actor,shown.Actor) || !Valid(shown.Actor) || shown.Actor.GetParent()!=captured.Parent)
            { diagnostics.Add("area_target_life_unavailable"); continue; }
            try {
                var feedback=_targetFeedback?.PlayArea(batch,receipt,shown.Actor,shown.Generation);
                if (feedback is null) { diagnostics.Add("area_target_feedback_unavailable"); continue; }
                hurt|=feedback.HurtPlayed; death|=feedback.DeathPlayed;
                damage|=feedback.DamageTextShown; miss|=feedback.MissTextShown;
                if(feedback.HurtPlayed)HurtCount++; if(feedback.DeathPlayed)DeathCount++;
                diagnostics.Add(feedback.Diagnostic);
            } catch(Exception error) { diagnostics.Add("area_target_feedback_failed:"+error.GetType().Name); }
        }
        Diagnostic="NEW_circle_pulse_immediate_original_cast_unbound";
        return new(batch,false,false,hurt,death,"NEW_circle_pulse_original_cast_unbound",Diagnostic)
        { DamageTextShown=damage, MissTextShown=miss, TargetFeedbackDiagnostic=string.Join(";",diagnostics) };
    }
}

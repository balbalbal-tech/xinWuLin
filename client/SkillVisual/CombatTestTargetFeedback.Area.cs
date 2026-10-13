using System.Globalization;
using Jianxia2.Client.World;

namespace Jianxia2.Client.SkillVisual;

internal partial class CombatTestTargetFeedback
{
    // All targets run at the same pulse; each keeps its own event/life identity.
    // No Cast/Hurt/Death receipt is manufactured to reuse the single-target path.
    internal CombatTestTargetFeedbackResult PlayArea(CombatTestVisualBatch batch,
        CombatTestAreaTargetReceipt receipt, ActorView target, int generation)
    {
        var result = receipt.Result;
        CombatTestTargetFeedbackResult Finish(bool hurt, bool death, bool damage, bool miss, string why)
        { Diagnostic=why; return LastResult=new(batch.FirstEventId,batch.LastEventId,receipt.TargetId,
            receipt.Generation,hurt,death,damage,miss,why); }
        if (_binding is null || batch.Binding!=_binding || batch.CombatEpoch!=_combatEpoch ||
            batch.SkillId!=2439 || batch.SourceClientSkillId!=11392 || batch.ExecutionKind!="test-proxy-circle-pulse" ||
            !batch.AreaTargets.Contains(receipt) || !Valid(target) || generation!=receipt.Generation ||
            target.EntityId!=receipt.TargetId || target.ModelPath!=receipt.ModelPath ||
            result.TargetId!=receipt.TargetId || result.TargetGeneration!=receipt.Generation)
            return Finish(false,false,false,false,"stale_area_target_feedback_context");
        if (result.EventId<=_lastEvent) return Finish(false,false,false,false,"area_target_feedback_already_consumed");
        _lastEvent=result.EventId;
        var key=(receipt.TargetId,generation);
        if (_actors.TryGetValue(key,out var prior)&&!ReferenceEquals(prior,target) || _actors.Count>=64&&!_actors.ContainsKey(key))
            return Finish(false,false,false,false,"area_target_feedback_instance_or_budget_mismatch");
        _actors[key]=target;
        if (target.Dead) return Finish(false,false,false,false,"area_target_feedback_already_terminal");
        bool miss=result.Kind=="AreaMiss", lethal=receipt.Died;
        if (result.Kind is not ("AreaDamage" or "AreaMiss") ||
            (miss ? result.Damage!=0 || result.HpBefore!=result.HpAfter :
                result.Damage<=0 || (long)result.HpBefore-result.HpAfter!=result.Damage))
            return Finish(false,false,false,false,"invalid_area_target_feedback_result");
        bool hurt=false,death=false,shown=false;
        string why=miss?"server_area_miss_no_hit_reaction":lethal?"original_area_death_transition":"original_area_hurt_transition";
        if (!miss)
        {
            string clip=lethal?"death":"hurt";
            try {
                if (target.TrainingClipTrackCount(clip)<=0) throw new InvalidDataException("original_reaction_has_no_tracks");
                target.PlayActiveSkillReaction(clip);
                if (lethal) { death=true; DeathCount++; } else { hurt=true; HurtCount++; }
            } catch(Exception error) { why="original_area_target_clip_unavailable:"+clip+":"+error.GetType().Name; }
        }
        try {
            shown=ShowText(target,miss?"Miss":result.Damage.ToString(CultureInfo.InvariantCulture),miss);
            if (shown) { if (miss) MissTextCount++; else DamageTextCount++; }
            else why+=";target_text_unavailable";
        } catch(Exception error) { why+=";target_text_failed:"+error.GetType().Name; }
        return Finish(hurt,death,shown&&!miss,shown&&miss,why);
    }
}

using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual.Fuhu;
namespace Jianxia2.Client.SkillVisual;

internal partial class CombatTestVisualAdapter
{
    private FuhuUnityVisuals? _fuhuSavedCaster;
    private (long Id,int Generation)? _fuhuSavedTarget;
    // NEW starts only after an exact Saved source-primary result. Not original phase timing.
    private CombatTestVisualResult PlayFuhuSavedCaster(CombatTestVisualBatch batch,ActorView caster,ActorView target,int generation)
    {
        const string coverage="NEW_saved_fuhu_caster_only_original_stages_unresolved";
        if(batch.SkillId!=46||batch.SourceClientSkillId!=11046||batch.SkillLevel!=1||
            batch.ExecutionKind!="new-level60-source-type1-primary"||!CombatTestVisualReceipts.AdmittedSingleImpact(batch)||
            caster.ModelPath!=TrainingAssets.Model||caster.Dead||target.Dead)
            return new(batch,false,false,false,false,coverage,"fuhu_saved_caster_not_admitted");
        // Retire previous presentation tails, not previously committed gameplay.
        FlushSourceSingle();_luohan?.Invalidate();_jiaye?.Invalidate();
        _wenshu?.Retire(_wenshuOrdinal);_wenshuOrdinal=0;_wenshuTarget=null;
        FuhuUnityVisuals? player=null;
        try
        {
            player=new FuhuUnityVisuals();AddChild(player);
            _fuhuSavedCaster=player;_fuhuSavedTarget=(batch.TargetId,generation);
            long owner=checked(++_localCast);caster.FacePoint(target.Position);
            if(!player.Activate(_fence)||!player.PlayChant(_fence,owner,batch.FirstEventId,caster,target))
            {string why=player.Diagnostic;FlushFuhuSavedCaster();return new(batch,false,false,false,false,coverage,why);}
            ChantCount++;
            bool terminal=batch.Events.Any(e=>e.Kind=="PlayerDeath"&&e.PlayerHpAfter==0);
            if(terminal){FlushFuhuSavedCaster();CasterDeathRetireCount++;}
            // No PlayImpact, damage sound, particle emitter or invented stage delay.
            return new(batch,true,false,false,false,coverage,"NEW_fuhu_saved_caster_start;original_ProgressStage_UiSpecial_unresolved;no_Hit_or_audio")
                {CasterCastRetired=terminal,PresentationOwner=owner};
        }
        catch
        {
            FlushFuhuSavedCaster();
            if(player is not null&&GodotObject.IsInstanceValid(player)&&!player.IsQueuedForDeletion())player.QueueFree();
            throw; // existing caller owns presentation-only failure; canonical receipt stays consumed.
        }
    }
    private void RetireFuhuSavedTarget(long id,int generation)
    {if(_fuhuSavedTarget==(id,generation))FlushFuhuSavedCaster();}
    private void FlushFuhuSavedCaster()
    {
        var player=_fuhuSavedCaster;_fuhuSavedCaster=null;_fuhuSavedTarget=null;
        if(player is not null&&GodotObject.IsInstanceValid(player))
        {player.Invalidate();if(!player.IsQueuedForDeletion())player.QueueFree();}
    }
}

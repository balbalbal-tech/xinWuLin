using Godot;
using Jianxia2.Client.World;
namespace Jianxia2.Client.SkillVisual.QA;

public partial class LuohanUnityVisualAcceptance
{
    // Synthetic component contract checks only. Authentic live server evidence is separate.
    private void VerifyWholeActiveAdapter(ActiveSkillVisualAdapter adapter,ActorView caster,ActorView target,Action<bool,string> check)
    {
        var fence=new SkillVisualFence(400,3,12);var casterKey=new SkillVisualActor(400,3);var targetKey=new SkillVisualActor(401,9);
        target.UpdateState(target.Position,false,false);
        check(adapter.Activate(fence)&&adapter.BindActor(casterKey,caster)&&adapter.BindActor(targetKey,target),"whole_adapter_new_fenced_context");
        ActiveSkillVisualEvent Event(long id,ActiveSkillVisualPhase phase,int slot=0,int stage=35,string cast="whole-component",bool lethal=false)=>
            new(fence,cast,id,35,stage,stage==35?11069:0,ActiveSkillVisualAdapter.WholeContract,casterKey,targetKey,phase,slot==0?"":$"{cast}:{slot}",slot,lethal);
        int chants=adapter.ChantCount,impacts=adapter.ImpactCount,hurts=adapter.HurtCount,deaths=adapter.DeathCount,completed=adapter.CompletedCount;
        var start=Event(30,ActiveSkillVisualPhase.CastAccepted);
        var main1=Event(31,ActiveSkillVisualPhase.DamageApplied,1);var hurt1=Event(32,ActiveSkillVisualPhase.TargetHurt,1);
        var main2=Event(33,ActiveSkillVisualPhase.DamageApplied,2);var hurt2=Event(34,ActiveSkillVisualPhase.TargetHurt,2);
        var dispatch=Event(35,ActiveSkillVisualPhase.LogicalStage,3,177);
        var child=Event(36,ActiveSkillVisualPhase.DamageApplied,3,177,lethal:true);var childHurt=Event(37,ActiveSkillVisualPhase.TargetHurt,3,177,lethal:true);
        var death=Event(38,ActiveSkillVisualPhase.TargetDied,3,177,lethal:true);var complete=Event(39,ActiveSkillVisualPhase.CastCompleted);
        check(adapter.Apply(start)&&adapter.Apply(main1)&&adapter.Apply(hurt1),"whole_adapter_main_first_pair");
        check(!adapter.Apply(main1 with{EventId=33}),"whole_adapter_repeated_main_impact_id_rejected");
        check(adapter.Apply(main2)&&adapter.Apply(hurt2),"whole_adapter_second_main_pair_uses_original_impact");
        check(adapter.ChantCount==chants+1&&adapter.ImpactCount==impacts+2&&adapter.HurtCount==hurts+2,"whole_adapter_two_main_impacts_one_source_chant");
        check(!adapter.Apply(child),"whole_adapter_child_damage_without_dispatch_rejected");
        check(adapter.Apply(dispatch)&&adapter.Diagnostic=="177 logical stage; original visual unbound","whole_adapter_child177_explicit_logical_label");
        check(!adapter.Apply(dispatch with{EventId=36}),"whole_adapter_duplicate_child_dispatch_rejected");
        check(!adapter.Apply(Event(36,ActiveSkillVisualPhase.CastAccepted,3,177)),"whole_adapter_child_never_restarts_main_chant");
        check(adapter.Apply(child)&&!adapter.Apply(childHurt with{ImpactId=main1.ImpactId}),"whole_adapter_child_hurt_requires_own_impact");
        check(adapter.Apply(childHurt)&&adapter.ChantCount==chants+1&&adapter.ImpactCount==impacts+2&&adapter.HurtCount==hurts+3,"whole_adapter_child_shared_hurt_without_cloned_skill_effect");
        check(!adapter.Apply(death with{ImpactId=main1.ImpactId,StageSlot=1,StageSkillId=35,UnityPresentationId=11069}),"whole_adapter_death_cannot_bind_earlier_main_impact");
        check(adapter.Apply(death)&&adapter.DeathCount==deaths+1&&target.CurrentClip=="death","whole_adapter_child_lethal_uses_original_monster_death");
        check(adapter.Apply(complete)&&adapter.CompletedCount==completed+1,"whole_adapter_death_then_single_completion");
        check(!adapter.Apply(complete with{EventId=40})&&!adapter.Apply(main2 with{EventId=41}),"whole_adapter_terminal_blocks_duplicate_and_late_events");
        target.UpdateState(target.Position,false,false);
        check(adapter.Apply(Event(41,ActiveSkillVisualPhase.CastAccepted,cast:"whole-interrupted"))&&
            adapter.Apply(Event(42,ActiveSkillVisualPhase.CastInterrupted,cast:"whole-interrupted"))&&
            adapter.Apply(Event(43,ActiveSkillVisualPhase.CastCompleted,cast:"whole-interrupted")),"whole_adapter_interrupted_then_completion");
        check(!adapter.Apply(Event(44,ActiveSkillVisualPhase.DamageApplied,1,cast:"whole-interrupted")),"whole_adapter_interruption_blocks_future_impact");
        check(adapter.Apply(Event(44,ActiveSkillVisualPhase.CastAccepted,cast:"whole-missed"))&&adapter.Apply(Event(45,ActiveSkillVisualPhase.CastMissed,1,cast:"whole-missed")),"whole_adapter_main_miss_is_nonterminal");
        int beforeChild=adapter.ImpactCount;
        check(adapter.Apply(Event(46,ActiveSkillVisualPhase.LogicalStage,3,178,"whole-missed"))&&adapter.Diagnostic=="178 logical stage; original visual unbound","whole_adapter_child178_explicit_logical_label");
        check(adapter.Apply(Event(47,ActiveSkillVisualPhase.DamageApplied,3,178,"whole-missed"))&&adapter.Apply(Event(48,ActiveSkillVisualPhase.TargetHurt,3,178,"whole-missed"))&&
            adapter.Apply(Event(49,ActiveSkillVisualPhase.CastCompleted,cast:"whole-missed"))&&adapter.ImpactCount==beforeChild,"whole_adapter_miss_then_child178_no_main_effect_clone");
        fence=fence with{SelectionEpoch=4};
        check(adapter.Activate(fence)&&adapter.BindActor(casterKey,caster)&&adapter.BindActor(targetKey,target),"whole_adapter_reopened_context");
        start=start with{Fence=fence};main1=main1 with{Fence=fence};hurt1=hurt1 with{Fence=fence};main2=main2 with{Fence=fence};hurt2=hurt2 with{Fence=fence};dispatch=dispatch with{Fence=fence};
        chants=adapter.ChantCount;impacts=adapter.ImpactCount;hurts=adapter.HurtCount;int logical=adapter.LogicalStageCount;
        check(adapter.SeedPendingCast(start,[start,main1,hurt1,main2,hurt2,dispatch]),"whole_adapter_seeds_pending_after_historical_main_and_dispatch");
        check(adapter.ChantCount==chants&&adapter.ImpactCount==impacts&&adapter.HurtCount==hurts&&adapter.LogicalStageCount==logical&&adapter.ActiveVisualCount==0,"whole_adapter_seed_replays_no_chant_hurt_effect_or_logical_event");
        check(!adapter.Apply(hurt2),"whole_adapter_seeded_history_cannot_replay");
        check(adapter.Apply(child with{Fence=fence})&&adapter.Apply(childHurt with{Fence=fence})&&adapter.Apply(death with{Fence=fence})&&adapter.Apply(complete with{Fence=fence}),"whole_adapter_seed_preserves_future_child_and_terminal_events");
        check(adapter.ChantCount==chants&&adapter.ImpactCount==impacts&&adapter.HurtCount==hurts+1,"whole_adapter_future_child_reaction_without_historical_vfx");
    }
}

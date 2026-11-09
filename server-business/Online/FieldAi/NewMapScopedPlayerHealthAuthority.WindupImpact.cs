using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.BusinessHost.ConfiguredWorld;

internal sealed partial class NewMapScopedPlayerHealthAuthority
{
    bool windupImpactEnabled;
    internal void EnableWindupImpact(NewFieldWindupImpactOptions options)
    {
        lock(gate)
        {
            if(retired||busy||pending is not null||transfer is not null||state.Hp<=0||windupImpactEnabled)
                throw new InvalidOperationException("NEW_windup_health_initial_opt_in");
            controller.EnableWindupImpact(gate,options,()=>!retired&&pending is null&&transfer is null&&state.Hp>0?state.LifeSequence:0);
            windupImpactEnabled=true;
        }
    }
    internal bool TryBeginWindup(NewMapScopedFieldAiController.StrikePermit permit,out NewMapScopedFieldAiController.WindupIntent? intent,out NewFieldMonsterSkillCue? cue)
    {
        lock(gate)
        {
            intent=null;cue=null;if(!windupImpactEnabled||retired||busy||pending is not null||transfer is not null||state.Hp<=0)return false;
            NewFieldMonsterSkillCue? result=null;
            try
            {
                busy=true;
                bool ok=controller.TryBeginWindup(permit,(context,selected)=>
                {
                    var rule=selected.Rule.Attack!;var source=selected.Source.Attack!;
                    result=new(NewMapScopedFieldPolicySet.Profile,context,source.DisplaySpellId,source.SourceLevelRecordId,source.AnimationKey,rule.WindupMilliseconds,rule.RecoveryMilliseconds,context.ConsumedCooldownMilliseconds??rule.CooldownMilliseconds);
                },out intent);
                cue=result;return ok&&result is not null;
            }
            catch{retired=true;throw;}
            finally{busy=false;}
        }
    }
    internal bool TryWindupImpact(NewMapScopedFieldAiController.WindupIntent intent,out NewFieldPlayerContact? contact)
    {
        lock(gate)
        {
            contact=null;if(!windupImpactEnabled||retired||busy||pending is not null||transfer is not null||state.Hp<=0)return false;
            NewFieldPlayerContact? result=null;
            try
            {
                busy=true;
                bool hit=controller.TryImpact(intent,(context,selected)=>
                {
                    if(context.ConsumedAtMilliseconds is null||context.ConnectionGeneration!=binding.ConnectionGeneration||context.MapId!=binding.MapId||context.MapEpoch!=binding.MapEpoch||context.InstanceId!=binding.InstanceId||context.CharacterId!=binding.CharacterId||context.PolicyId!=skill.Identity||!ReferenceEquals(context.SourceIdentity,selected.Identity))
                        throw new InvalidOperationException("NEW_windup_impact_exact_source_scope");
                    int damage=Math.Min(state.Hp,healthPolicy.MapOwnedDamage(selected.Identity.PrototypeId,selected.Identity.ModelId));
                    var before=state with{WorldRevision=context.WorldRevision,Cause=null};int hp=state.Hp-damage;
                    var after=state with{WorldRevision=context.WorldRevision,HealthRevision=checked(state.HealthRevision+1),Hp=hp,Phase=hp>0?"Alive":"Dead",DeathNonce=hp>0?"":Guid.NewGuid().ToString("N"),Cause=new(damage,context.EntityId,context.Generation,context.TargetRevision,context.PoseRevision)};
                    NewConfiguredMapOwnedPlayerHealthProtocol.Validate(after);
                    var rule=selected.Rule.Attack!;var source=selected.Source.Attack!;
                    // Internal contact correlation only: the Session publishes cue at start, never at impact.
                    var cue=new NewFieldMonsterSkillCue(NewMapScopedFieldPolicySet.Profile,context,source.DisplaySpellId,source.SourceLevelRecordId,source.AnimationKey,rule.WindupMilliseconds,rule.RecoveryMilliseconds,context.ConsumedCooldownMilliseconds??rule.CooldownMilliseconds);
                    state=after;result=new(before,after,cue);
                });
                contact=result;return hit&&result is not null;
            }
            catch{retired=true;throw;}
            finally{busy=false;}
        }
    }
}

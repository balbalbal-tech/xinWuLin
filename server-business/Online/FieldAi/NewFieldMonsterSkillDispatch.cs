namespace Jianxia2.BusinessHost.ConfiguredWorld;

/// <summary>Informational presentation result, never a capability or HP/MP transaction receipt.
/// The original selected skill level and damage formula remain unavailable.</summary>
internal sealed record NewFieldMonsterSkillCue(string PolicyId,NewFieldAiStrike ServerObservation,
    uint DisplaySpellId,uint SourceLevelRecordId,string Animation,int NewWindupMilliseconds,
    int NewRecoveryMilliseconds,int NewCooldownMilliseconds)
{
    internal int? OriginalSkillLevel=>null;
    internal bool OriginalExecutionRecovered=>false;
    internal bool HealthMutationApplied=>false;
    internal bool MpMutationApplied=>false;
}

/// <summary>Same-Host candidate seam. No timer, packet handler, background task, health writer or save.
/// The controller owns immutable range/cooldown policy and the actual consumption clock;
/// recreating a dispatcher cannot reset cooldown. No local dispatch cooldown ledger exists.</summary>
internal sealed class NewFieldMonsterSkillDispatch
{
    private readonly NewFieldAiController controller;
    private readonly NewFieldMonsterSkillConfiguration configuration;
    internal NewFieldMonsterSkillDispatch(NewFieldAiController controller,NewFieldMonsterSkillConfiguration configuration)
    {ArgumentNullException.ThrowIfNull(controller);ArgumentNullException.ThrowIfNull(configuration);this.controller=controller;this.configuration=configuration;controller.BindStrikePolicy(NewFieldMonsterSkillConfiguration.Profile,configuration.Rule.ContactRange,configuration.Rule.CooldownMilliseconds);}
    internal bool TryCreateCue(NewFieldAiController.StrikePermit permit,out NewFieldMonsterSkillCue? cue)
    {
        NewFieldMonsterSkillCue? result=null;
        bool consumed=controller.TryConsume(permit,context=>
        {
            // Do not trust permit.Context outside TryConsume. The AI owner has just revalidated
            // bound lease identity + trusted Host-provider currentness flag + actual Core handle,
            // map/instance/life/pose revisions, line of sight and cooldown. This is not standalone
            // network authentication: real Host provider binding is a required later integration.
            var rule=configuration.Select(context.SourceIdentity);
            if(rule is null||context.MapId!=rule.MapId||context.PrototypeId!=rule.PrototypeId||
                context.SourceIdentity.EntityId!=context.EntityId||context.SourceIdentity.PrototypeId!=context.PrototypeId)return;
            double dx=context.OwnerX-context.X,dz=context.OwnerZ-context.Z;
            if(dx*dx+dz*dz>rule.ContactRange*rule.ContactRange)return;
            if(context.ConsumedAtMilliseconds is null)throw new InvalidOperationException("monster_skill_requires_consumed_authority");
            // A presentation duration never prolongs the short-lived permit. Any future damage
            // completion needs a new life/pose/owner revalidation plus a durable transaction.
            var next=new NewFieldMonsterSkillCue(NewFieldMonsterSkillConfiguration.Profile,context,
                rule.Source.DisplaySpellId,rule.Source.LevelRecordId,rule.Source.Animation,
                rule.WindupMilliseconds,rule.RecoveryMilliseconds,rule.CooldownMilliseconds);
            result=next;
        });
        cue=result;return consumed&&result is not null;
    }
}

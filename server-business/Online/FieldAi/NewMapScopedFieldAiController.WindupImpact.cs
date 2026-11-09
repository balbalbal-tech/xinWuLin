using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.BusinessHost.ConfiguredWorld;

// Explicitly configured NEW windup-impact timing. Instant remains the default; not original GS timing.
// Existing source-policy windup is a NEW duration, not a recovered GS server event offset.
internal sealed record NewFieldWindupImpactOptions(bool Enabled=false,bool InterruptOnHit=false);
internal sealed partial class NewMapScopedFieldAiController
{
    internal sealed class WindupIntent
    {
        internal readonly NewFieldAiStrike Start;
        internal readonly long PlayerLife,Due,IntentId;
        internal readonly bool ProtectedFromHit;
        internal WindupIntent(NewFieldAiStrike start,long playerLife,long due,bool protectedFromHit=false,long intentId=0){Start=start;PlayerLife=playerLife;Due=due;ProtectedFromHit=protectedFromHit;IntentId=intentId;}
    }
    readonly Dictionary<uint,WindupIntent> windups=new();long nextWindupIntent;
    Func<long>? windupLife;bool beginningWindup,interruptOnHit;
    internal void EnableWindupImpact(object authorityGate,NewFieldWindupImpactOptions options,Func<long> trustedAuthorityLife)
    {
        ArgumentNullException.ThrowIfNull(options);ArgumentNullException.ThrowIfNull(trustedAuthorityLife);
        lock(gate)
        {
            if(!ReferenceEquals(authorityGate,gate)||!options.Enabled||retired||busy||windupLife is not null||slots.Values.Any(s=>s.Pending is not null||s.LastStrike>=0))
                throw new InvalidOperationException("NEW_windup_explicit_once_before_combat");
            if(trustedAuthorityLife()<1)throw new InvalidOperationException("NEW_windup_live_health_required");
            windupLife=trustedAuthorityLife;interruptOnHit=options.InterruptOnHit;
        }
    }
    internal bool TryBeginWindup(StrikePermit permit,Action<NewFieldAiStrike,NewMapScopedFieldPolicySelection> startCue,out WindupIntent? intent)
    {
        ArgumentNullException.ThrowIfNull(startCue);intent=null;
        lock(gate)
        {
            if(windupLife is null||retired||busy||beginningWindup)return false;
            WindupIntent? created=null;
            try
            {
                beginningWindup=true;
                bool accepted=TryConsume(permit,(context,selected)=>
                {
                    long life=windupLife();var rule=selected.Rule.Attack;
                    if(life<1||rule is null||context.ConsumedAtMilliseconds is not long consumed)throw new InvalidOperationException("NEW_windup_exact_health_source");
                    var slot=slots[context.EntityId];
                    created=new(context,life,checked(consumed+rule.WindupMilliseconds),interruptOnHit&&slot.ProtectNextWindup,interruptOnHit?checked(++nextWindupIntent):0);
                    windups.Add(context.EntityId,created);
                    slot.ProtectNextWindup=false; // Consume protection only after this exact intent was installed.
                    startCue(context,selected); // No HP writer; consumed short permit is never kept alive.
                });
                intent=created;return accepted&&created is not null;
            }
            finally{beginningWindup=false;}
        }
    }
    // NEW policy: <=250ms impact lateness, no catch-up burst; range is current at impact.
    // Exact opaque intent once, then a fresh synchronous callback under the actual host gate.
    internal bool TryImpact(WindupIntent intent,Action<NewFieldAiStrike,NewMapScopedFieldPolicySelection> impact)
    {
        ArgumentNullException.ThrowIfNull(impact);
        lock(gate)
        {
            if(intent is null||windupLife is null||!Clock(out long now)||!TryOwner(true,out var frame)||!Synchronize()||
                !windups.TryGetValue(intent.Start.EntityId,out var current)||!ReferenceEquals(current,intent))return false;
            if(now<intent.Due)return false; // A harmless early poll does not cancel the pending event.
            windups.Remove(intent.Start.EntityId); // Every due attempt consumes/cancels the intent, even a miss.
            if(!NewFieldWindupImpactWindow.CanImpact(now,intent.Due)||!slots.TryGetValue(intent.Start.EntityId,out var slot)||
                slot.Target.Generation!=intent.Start.Generation||!ReferenceEquals(slot.Target.Identity,intent.Start.SourceIdentity)||
                !ContactEligible(slot,frame,now))return false;
            try
            {
                busy=true;
                if(windupLife()!=intent.PlayerLife)return false;
                var p=frame.Position;
                var observation=intent.Start with{WorldRevision=p.Revision,OwnerX=p.X,OwnerZ=p.Z,
                    TargetRevision=slot.Target.Revision,PoseRevision=slot.PoseRevision,X=slot.X,Z=slot.Z,ConsumedAtMilliseconds=now};
                impact(observation,slot.Selection);return true;
            }
            catch{Retire();throw;}
            finally{busy=false;}
        }
    }
    // Called only after this controller's real Core committed positive same-life HP loss.
    // At/after Due the hit cannot rewind impact ordering; existing cooldown is never refunded.
    private NewFieldWindupHitFeedback? InterruptPendingWindup(Slot slot,long now)
    {
        if(!interruptOnHit||!windups.TryGetValue(slot.Target.Identity.EntityId,out var intent)||
            now>=intent.Due||intent.Start.Generation!=slot.Target.Generation||
            intent.PlayerLife!=ReadProactiveLife()||retired)return null;
        if(intent.ProtectedFromHit)return new(slot.Target.Identity.EntityId,slot.Target.Generation,intent.PlayerLife,intent.IntentId,"Protected");
        if(!windups.Remove(slot.Target.Identity.EntityId))return null;
        slot.ProtectNextWindup=true;
        return new(slot.Target.Identity.EntityId,slot.Target.Generation,intent.PlayerLife,intent.IntentId,"Interrupted");
    }
    internal WindupIntent[] PendingWindupIntents()
    {lock(gate)return retired||busy?[]:windups.Values.OrderBy(x=>x.Start.EntityId).ToArray();}
    void ExpireWindups(long now)
    {foreach(var id in windups.Where(x=>NewFieldWindupImpactWindow.IsExpired(now,x.Value.Due)).Select(x=>x.Key).ToArray())windups.Remove(id);}
}

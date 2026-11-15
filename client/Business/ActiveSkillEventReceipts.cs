using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

// Validated ingress receipts, with no timers, graphics or local damage calculation.
// Damage advances the packet's running HP once; matching Hurt only observes that result.
internal sealed class ActiveSkillEventReceipts
{
    private readonly Dictionary<string,ActiveSkillEvent> _casts=[];
    private readonly Dictionary<string,ActiveSkillEvent> _damage=[];
    private readonly Dictionary<string,string> _latestDamage=[];
    private readonly Dictionary<string,(int Stage,int Level)> _children=[];
    private readonly Dictionary<string,int> _lastSlot=[];
    private readonly HashSet<string> _hurt=[],_impacts=[],_completed=[],_stopped=[],_dead=[];
    private readonly Dictionary<string,long> _lastEvent=[];
    internal bool ContainsCast(string castId)=>_casts.ContainsKey(castId);
    internal void Clear()
    {_casts.Clear();_damage.Clear();_latestDamage.Clear();_children.Clear();_lastSlot.Clear();_dead.Clear();_hurt.Clear();_impacts.Clear();_completed.Clear();_stopped.Clear();_lastEvent.Clear();}
    internal bool SeedPending(ActiveSkillState state)
    {
        if(state.PendingCastId.Length==0||state.Target is null)return false;
        var history=state.Events.Where(e=>e.CastId==state.PendingCastId).ToArray();
        if(history.Length==0||history[0].Kind!="Cast"||ContainsCast(state.PendingCastId))return false;
        int hp=history[0].HpBefore;
        foreach(var e in history)
            if(!TryAdmit(e,ref hp,e.Kind=="Cast"))return false;
        return hp==ActiveSkillEnvelope.TargetFor(state,history[0].RabbitTarget,history[0].PracticeTarget)?.Hp&&!_completed.Contains(state.PendingCastId)&&!_stopped.Contains(state.PendingCastId);
    }
    internal bool TryAdmit(ActiveSkillEvent e,ref int hp,bool liveCast=false)
    {
        bool whole=ActiveSkillEnvelope.Whole(e.CompatibilityPolicy);
        string key=whole?e.ImpactId:e.CastId;
        if(e.Kind=="Cast")
        {
            if(!liveCast||_casts.ContainsKey(e.CastId)||e.HpBefore!=hp||e.HpAfter!=hp)return false;
            _casts.Add(e.CastId,e);_lastEvent[e.CastId]=e.EventId;return true;
        }
        if(!_casts.TryGetValue(e.CastId,out var cast)||e.EventId<=_lastEvent[e.CastId]||e.TargetId!=cast.TargetId||e.TargetGeneration!=cast.TargetGeneration||
            e.RootSkillId!=cast.RootSkillId||e.RabbitTarget!=cast.RabbitTarget||e.PracticeTarget!=cast.PracticeTarget||e.PlayerRevision<cast.PlayerRevision||e.CasterId!=cast.CasterId||e.CasterGeneration!=cast.CasterGeneration||e.CompatibilityPolicy!=cast.CompatibilityPolicy||!whole&&e.SkillLevel!=cast.SkillLevel)return false;
        if(e.Kind=="FetterExpired")
        {
            if(e.HpBefore!=hp||e.HpAfter!=hp)return false;
            _lastEvent[e.CastId]=e.EventId;return true;
        }
        if(whole&&(e.Kind is "Completed" or "Interrupted")&&e.SkillLevel!=cast.SkillLevel)return false;
        if(_completed.Contains(e.CastId)||(_stopped.Contains(e.CastId)||_dead.Contains(e.CastId))&&e.Kind!="Completed")return false;
        bool awaiting=_latestDamage.TryGetValue(e.CastId,out var latest)&&!_hurt.Contains(latest);
        bool child=e.StageSkillId!=cast.RootSkillId;
        if(whole&&(e.Kind is "Damage" or "Hurt" or "Death" or "Miss"))
        {
            if(child&&_children.GetValueOrDefault(e.CastId)!=(e.StageSkillId,e.SkillLevel)||!child&&(_children.ContainsKey(e.CastId)||e.SkillLevel!=cast.SkillLevel))return false;
        }
        bool admitted=false;
        switch(e.Kind)
        {
            case "Damage":
                admitted=!awaiting&&!_impacts.Contains(key)&&e.Damage>0&&e.HpBefore==hp&&(!whole||e.StageSlot>_lastSlot.GetValueOrDefault(e.CastId));
                if(admitted){_damage.Add(key,e);_impacts.Add(key);_latestDamage[e.CastId]=key;_lastSlot[e.CastId]=e.StageSlot;hp=e.HpAfter;}
                break;
            case "Hurt":
                admitted=awaiting&&latest==key&&_damage.TryGetValue(key,out var damage)&&!_hurt.Contains(key)&&e.EventId>damage.EventId&&
                    e.StageSkillId==damage.StageSkillId&&e.SkillLevel==damage.SkillLevel&&e.Damage==damage.Damage&&e.HpBefore==damage.HpBefore&&e.HpAfter==damage.HpAfter&&e.HpAfter==hp;
                if(admitted)_hurt.Add(key);
                break;
            case "Death":
                admitted=!awaiting&&latest==key&&_hurt.Contains(key)&&_damage[key].HpAfter==0&&e.SkillLevel==_damage[key].SkillLevel&&hp==0&&e.EventId>_damage[key].EventId;
                if(admitted)_dead.Add(e.CastId);
                break;
            case "Miss":
                admitted=!awaiting&&e.HpBefore==hp&&e.HpAfter==hp&&(!whole||e.StageSlot>_lastSlot.GetValueOrDefault(e.CastId)&&_impacts.Add(key));
                if(admitted&&whole)_lastSlot[e.CastId]=e.StageSlot;
                break;
            case "StageDispatched":
                admitted=whole&&!awaiting&&!_children.ContainsKey(e.CastId)&&_lastSlot.GetValueOrDefault(e.CastId)>0&&hp>0&&e.HpBefore==hp&&e.HpAfter==hp;
                if(admitted)_children.Add(e.CastId,(e.StageSkillId,e.SkillLevel));
                break;
            case "StageRejected":
                admitted=whole&&!awaiting&&e.HpBefore==hp&&e.HpAfter==hp;
                if(admitted)_stopped.Add(e.CastId);
                break;
            case "Interrupted":
                // An authoritative external death can change HP without a skill Damage.
                admitted=!awaiting&&e.HpBefore==e.HpAfter&&(e.HpBefore==hp||whole&&e.TerminalReason=="external_target_death"&&e.HpAfter==0);
                if(admitted){hp=e.HpAfter;_stopped.Add(e.CastId);}
                break;
            case "Completed":
                admitted=whole&&!awaiting&&e.HpBefore==hp&&e.HpAfter==hp;
                if(admitted)_completed.Add(e.CastId);
                break;
            case "FetterApplied":
                admitted=!awaiting&&e.HpBefore==hp&&e.HpAfter==hp;
                break;
        }
        if(admitted)_lastEvent[e.CastId]=e.EventId;
        return admitted;
    }
}

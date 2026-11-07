using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
public sealed record NewWorldCombatMotionScope(long ConnectionGeneration,long MapEpoch,string CombatInstanceId);
public enum NewWorldCombatTargetMotion{Hurt,Death,None}
public sealed record NewWorldCombatMotionCue(NewWorldCombatMotionScope Scope,long RequestSequence,long CombatRevision,
    uint TargetEntityId,long TargetGeneration,long TargetRevision,int ServerHp,NewWorldCombatTargetMotion TargetMotion);
// Presentation correlation only. Existing combat model must admit the full server snapshot FIRST.
public sealed class NewWorldCombatMotionState
{
    private sealed record Pending(NewConfiguredCombatAttack Request,NewConfiguredCombatHealthRow Before,long BeforeCombatRevision,NewConfiguredCombatResult? Result);
    private NewWorldCombatMotionScope? scope;private Pending? pending;private long sequenceHighWater;
    public string Diagnostic{get;private set;}="unbound";
    public bool PendingReceipt=>pending is not null;
    private static bool Hex(string? s,int n)=>s?.Length==n&&s.All(char.IsAsciiHexDigit);
    public void Bind(NewWorldCombatMotionScope value)
    {Cancel();if(value.ConnectionGeneration<1||value.MapEpoch<1||!Hex(value.CombatInstanceId,32))throw new InvalidDataException("source_motion_scope");scope=value;Diagnostic="bound_no_motion";}
    public void Clear(){Cancel();scope=null;Diagnostic="cleared";}
    public void Cancel(){pending=null;Diagnostic="cancelled_without_gameplay_change";}
    public bool ObserveIssued(NewWorldCombatMotionScope current,NewConfiguredCombatAttack request,NewConfiguredCombatHealthRow before,long publishedRevision)
    {
        if(scope!=current||pending is not null||request.Version!=1||request.MapEpoch!=current.MapEpoch||request.WorldRevision<1||request.EntityId==0||request.Generation<1||request.TargetRevision<1||request.RequestSequence<=sequenceHighWater||before.EntityId!=request.EntityId||before.Generation!=request.Generation||before.LifeId!=before.Generation||before.TargetRevision!=request.TargetRevision||before.Hp<=0||before.Hp>before.MaxHp||before.MaxHp!=100||publishedRevision<0)return false;
        sequenceHighWater=request.RequestSequence;pending=new(request,before,publishedRevision,null);Diagnostic="issued_waiting_server_result_and_full_health";return true;
    }
    // Call only after the existing gameplay boundary accepted/correlated this result.
    public bool ObserveResult(NewWorldCombatMotionScope current,NewConfiguredCombatResult result)
    {
        if(scope!=current){Cancel();return false;}
        if(pending is not{} p||result.RequestSequence!=p.Request.RequestSequence)return false;
        if(result.Version!=1||result.MapEpoch!=current.MapEpoch||result.Code!="Committed"||result.WorldRevision!=p.Request.WorldRevision||result.CombatRevision<=p.BeforeCombatRevision||!Hex(result.CombatCheckpoint,64))
        {Cancel();Diagnostic="no_motion_for_rejected_unknown_or_mismatched_result";return false;}
        if(p.Result is not null){Cancel();Diagnostic="duplicate_result_retired";return false;}
        pending=p with{Result=result};Diagnostic="committed_waiting_complete_matching_health";return true;
    }
    public NewWorldCombatMotionCue? ObserveCompleteHealth(NewWorldCombatMotionScope current,long combatRevision,IReadOnlyCollection<NewConfiguredCombatHealthRow> rows)
    {
        if(scope!=current){Cancel();return null;}
        if(pending is not{} p)return null;
        // Never trigger on partial pages, initial roster, timer, animation event, or HP alone.
        if(rows.Count!=210||rows.Select(r=>r.EntityId).Distinct().Count()!=210){Diagnostic="partial_or_duplicate_health_no_motion";return null;}
        if(p.Result is null){Diagnostic="health_without_attack_receipt_no_motion";return null;}
        pending=null;
        var now=rows.SingleOrDefault(r=>r.EntityId==p.Request.EntityId);
        if(combatRevision!=p.Result.CombatRevision||now is null||now.Generation!=p.Before.Generation||now.LifeId!=now.Generation||now.TargetRevision<=p.Before.TargetRevision||now.MaxHp!=p.Before.MaxHp||now.Hp<0||now.Hp>=p.Before.Hp)
        {Diagnostic="superseded_or_no_positive_damage_no_motion";return null;}
        Diagnostic="verified_source_motion_ready_not_original_combat_timing";
        return new(current,p.Request.RequestSequence,combatRevision,now.EntityId,now.Generation,now.TargetRevision,now.Hp,now.Hp==0?NewWorldCombatTargetMotion.Death:NewWorldCombatTargetMotion.Hurt);
    }
}

using System.Collections.ObjectModel;
using Jianxia2.Server.GS.WalkDispatch;

namespace Jianxia2.Server.GS.IdleContinuation;

/// <summary>Allocation-only NEW integration helper. Caller MUST hold the existing actor owner
/// gate and prove this callback was reached in an accepted visit. No public execution API.</summary>
internal static class IdleCommitPreparation
{
    internal static bool TryPrepare(IdlePlan plan,WalkInitialState current,
        out IReadOnlyList<IdlePreparedCommit> commits)
    {
        commits=Array.Empty<IdlePreparedCommit>();
        if(!plan.CanApply || !SameRoot(plan.Expected,current)) return false;
        var fresh=FiniteIdleContinuation.PlanAt5bc85e(current);
        if(!fresh.CanApply || fresh.Regenerated!=plan.Regenerated || fresh.Effects.Count!=plan.Effects.Count) return false;
        var result=new List<IdlePreparedCommit>();
        var root=current;
        for(int i=0;i<plan.Effects.Count;i++)
        {
            var effect=plan.Effects[i]; var check=fresh.Effects[i];
            if(effect is IdleAttributeWrite write && check is IdleAttributeWrite expected)
            {
                if(write.PC!=expected.PC || write.Slot!=expected.Slot || write.Mode!=expected.Mode ||
                    write.Argument!=expected.Argument || write.Before!=expected.Before || write.After!=expected.After ||
                    !root.Attributes.TryGetValue((int)write.Slot,out int before) || before!=write.Before) return false;
                var attributes=new Dictionary<int,int>(root.Attributes) { [(int)write.Slot]=write.After };
                root=root with { Attributes=new ReadOnlyDictionary<int,int>(attributes) };
            }
            else if(effect is IdleCounterWrite counter && check is IdleCounterWrite expectedCounter)
            {
                if(counter.PC!=expectedCounter.PC || counter.Before!=expectedCounter.Before || counter.After!=expectedCounter.After ||
                    !root.Idle18C4.IsKnown || root.Idle18C4.Value!=counter.Before || i!=plan.Effects.Count-1) return false;
                root=root with { Idle18C4=Known<int>.Of(counter.After) };
            }
            else return false;
            result.Add(new(effect,root));
        }
        commits=Array.AsReadOnly(result.ToArray()); return true;
    }
    internal static bool SameRoot(WalkInitialState a,WalkInitialState b)
    {
        if(a.SourceId!=b.SourceId || a.OwnerIndex!=b.OwnerIndex || a.Flags138!=b.Flags138 || a.Kind15C!=b.Kind15C ||
            a.Action140!=b.Action140 || a.Callback148!=b.Callback148 || a.Callback150!=b.Callback150 ||
            a.DispatchFlag158!=b.DispatchFlag158 || a.Flags1448!=b.Flags1448 || a.Field14CC!=b.Field14CC ||
            a.Counter18B0!=b.Counter18B0 || a.Idle18C4!=b.Idle18C4 || a.Counter18CC!=b.Counter18CC ||
            a.FieldEFC!=b.FieldEFC || a.C!=b.C || a.D!=b.D || a.S!=b.S || a.Location!=b.Location ||
            a.Context!=b.Context || a.Player!=b.Player || a.Attributes.Count!=b.Attributes.Count) return false;
        foreach(var item in a.Attributes)
            if(!b.Attributes.TryGetValue(item.Key,out int value) || value!=item.Value) return false;
        return true;
    }
}
internal sealed class IdlePreparedCommit
{
    internal IdlePreparedCommit(IdleEffect effect,WalkInitialState rootAfter) { Effect=effect; RootAfter=rootAfter; }
    internal IdleEffect Effect { get; }
    internal WalkInitialState RootAfter { get; }
}

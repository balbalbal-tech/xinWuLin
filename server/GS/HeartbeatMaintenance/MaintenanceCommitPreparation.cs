using System.Collections.ObjectModel;
using Jianxia2.Server.GS.WalkDispatch;

namespace Jianxia2.Server.GS.HeartbeatMaintenance;

/// <summary>Preallocated ordered owner operations. RootAfter updates only canonical attrs/flags;
/// held scalar values belong to the SAME owner backing, never another mutable counter store.</summary>
public sealed class PreparedMaintenanceWrite
{
    internal PreparedMaintenanceWrite(MaintenanceEffect effect,WalkInitialState root,int counter,ushort word)
    { Effect=effect; RootAfter=root; Counter18D4After=counter; Word18B4After=word; }
    public MaintenanceEffect Effect { get; }
    public WalkInitialState RootAfter { get; }
    public int Counter18D4After { get; }
    public ushort Word18B4After { get; }
}
public sealed class PreparedMaintenanceCommit
{
    internal PreparedMaintenanceCommit(MaintenancePlan plan,List<PreparedMaintenanceWrite> writes,WalkInitialState final)
    { Plan=plan; Writes=Array.AsReadOnly(writes.ToArray()); FinalRoot=final; }
    public MaintenancePlan Plan { get; }
    public IReadOnlyList<PreparedMaintenanceWrite> Writes { get; }
    public WalkInitialState FinalRoot { get; }
}
public static class MaintenanceCommitPreparation
{
    /// <summary>NEW allocation-only revalidation. Not a ticket, lock, commit or completion token.
    /// Caller must already hold owner gate and fence root, frame, world and held scalar revisions.
    /// Returning this value never authorizes use on a different owner or later revision.</summary>
    public static PreparedMaintenanceCommit? Prepare(MaintenancePlan plan,WalkInitialState current,
        MaintenanceObservations observed,int currentFrame)
    {
        ArgumentNullException.ThrowIfNull(plan); ArgumentNullException.ThrowIfNull(current); ArgumentNullException.ThrowIfNull(observed);
        if(!ReferenceEquals(plan.RootLifetime,observed.RootLifetime) || plan.Revision!=observed.Revision || plan.Frame!=currentFrame) return null;
        var check=FiniteMaintenance.Prepare(current,observed,currentFrame).Plan;
        if(check is null || check.Effects.Count!=plan.Effects.Count || !check.Trace.SequenceEqual(plan.Trace) ||
            check.FinalFlags1448!=plan.FinalFlags1448 || check.FinalCounter18D4!=plan.FinalCounter18D4 || check.FinalWord18B4!=plan.FinalWord18B4 ||
            check.FinalAttributes.Count!=plan.FinalAttributes.Count || check.FinalAttributes.Any(kv=>!plan.FinalAttributes.TryGetValue(kv.Key,out int value)||value!=kv.Value)) return null;
        for(int i=0;i<plan.Effects.Count;i++) { var a=plan.Effects[i]; var b=check.Effects[i];
            if(a.PC!=b.PC || a.Target!=b.Target || a.Index!=b.Index || a.Before!=b.Before || a.After!=b.After || a.Operand!=b.Operand || a.Mode!=b.Mode) return null; }
        var writes=new List<PreparedMaintenanceWrite>(plan.Effects.Count);
        var root=current with { Attributes=new ReadOnlyDictionary<int,int>(new Dictionary<int,int>(current.Attributes)) };
        int counter=observed.Counter18D4.Value; ushort word=observed.Word18B4.Value;
        foreach(var effect in plan.Effects) {
            switch(effect.Target) {
                case MaintenanceTarget.Attribute:
                    if(!root.Attributes.TryGetValue(effect.Index,out int before) || before!=effect.Before) return null;
                    var attrs=new Dictionary<int,int>(root.Attributes) { [effect.Index]=effect.After };
                    root=root with { Attributes=new ReadOnlyDictionary<int,int>(attrs) }; break;
                case MaintenanceTarget.Flags1448:
                    if(!root.Flags1448.IsKnown || root.Flags1448.Value!=effect.Before) return null;
                    root=root with { Flags1448=Known<int>.Of(effect.After) }; break;
                case MaintenanceTarget.Counter18D4:
                    if(counter!=effect.Before) return null; counter=effect.After; break;
                case MaintenanceTarget.Word18B4:
                    if(word!=effect.Before || effect.After<0 || effect.After>ushort.MaxValue) return null;
                    word=(ushort)effect.After; break;
                default:return null;
            }
            writes.Add(new(effect,root,counter,word));
        }
        return new(plan,writes,root);
    }
}

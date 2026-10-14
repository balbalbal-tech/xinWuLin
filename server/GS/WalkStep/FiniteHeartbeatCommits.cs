using Jianxia2.Server.GS.WalkDispatch;
using Jianxia2.Server.GS.IdleContinuation;
using Jianxia2.Server.GS.HeartbeatMaintenance;
namespace Jianxia2.Server.GS.WalkStep;

public sealed partial class FiniteWalkAuthority
{
    // Private, typed validated stages cannot be supplied by a public caller. All map,
    // field and owner validation completes before the first source write in the stage.
    // Existing walking-only ApplyPreparedRootEffects remains unchanged.
    private sealed record ValidatedIdleStage(IReadOnlyList<IdlePreparedCommit> Commits);
    private sealed record ValidatedMaintenanceStage(IReadOnlyList<PreparedMaintenanceWrite> Writes);
    private void AssertFiniteCommitOwner()
    {
        state.AssertOwner(owner);
        if(!busy || !System.Threading.Monitor.IsEntered(state.Gate) || heldRoot is null || !registrationLive || heldDisposed)
            throw new InvalidOperationException("Active full held owner required.");
    }
    private ValidatedIdleStage ValidateIdlePreparedStage(IReadOnlyList<IdlePreparedCommit> commits)
    {
        AssertFiniteCommitOwner();var before=state.Data;
        foreach(var commit in commits)
        {
            var after=commit.RootAfter;
            bool valid=commit.Effect switch
            {
                IdleAttributeWrite a=>a.Slot is IdleAttributeSlot.Hp or IdleAttributeSlot.Mp or IdleAttributeSlot.Decay3 or IdleAttributeSlot.Decay4 && AttributeOnly(before,after,(int)a.Slot,a.Before,a.After),
                IdleCounterWrite c=>before.Idle18C4.IsKnown && before.Idle18C4.Value==c.Before &&
                    after.Idle18C4==Known<int>.Of(c.After) &&
                    IdleCommitPreparation.SameRoot(before,after with {Idle18C4=before.Idle18C4}),
                _=>false
            };
            if(!valid)throw new InvalidOperationException("Idle prepared effect exceeded its typed target.");
            before=after;
        }
        return new(commits);
    }
    private ValidatedMaintenanceStage ValidateMaintenancePreparedStage(IReadOnlyList<PreparedMaintenanceWrite> writes)
    {
        AssertFiniteCommitOwner();var before=state.Data;
        int counter=unchecked((int)(uint)ReadHeld(0x18d4,4,0x5afb1a));
        int word=(ushort)ReadHeld(0x18b4,2,0x5afb1a);
        foreach(var write in writes)
        {
            var after=write.RootAfter;var e=write.Effect;
            bool valid=e.Target switch
            {
                MaintenanceTarget.Attribute=>e.Index is 2 or 3 or 4 or 0xf or 0x11 && AttributeOnly(before,after,e.Index,e.Before,e.After),
                MaintenanceTarget.Flags1448=>(e.Before&~0x80000)==e.After && before.Flags1448.IsKnown && before.Flags1448.Value==e.Before &&
                    after.Flags1448==Known<int>.Of(e.After) &&
                    IdleCommitPreparation.SameRoot(before,after with {Flags1448=before.Flags1448}),
                MaintenanceTarget.Counter18D4=>counter==e.Before && write.Counter18D4After==e.After &&
                    IdleCommitPreparation.SameRoot(before,after),
                MaintenanceTarget.Word18B4=>word==e.Before && e.After>=0 && e.After<=ushort.MaxValue && write.Word18B4After==e.After &&
                    IdleCommitPreparation.SameRoot(before,after),
                _=>false
            };
            if(!valid)throw new InvalidOperationException("Maintenance prepared effect exceeded its typed target.");
            if(e.Target==MaintenanceTarget.Counter18D4)counter=e.After;
            if(e.Target==MaintenanceTarget.Word18B4)word=e.After;
            if(write.Counter18D4After!=counter || write.Word18B4After!=word)
                throw new InvalidOperationException("Maintenance scalar sequence changed outside its typed target.");
            before=after;
        }
        return new(writes);
    }
    private void ApplyOuterC1Prepared(int beforeValue,int afterValue,WalkInitialState after)
    {
        // This stage has one write: validate everything before it, then commit directly.
        AssertFiniteCommitOwner();
        if((beforeValue&~0x4000)!=(afterValue&~0x4000) || !AttributeOnly(state.Data,after,0xc1,beforeValue,afterValue))
            throw new InvalidOperationException("Outer prepared effect exceeded c1 bit4000 target.");
        state.Data=after;
    }
    private static bool AttributeOnly(WalkInitialState before,WalkInitialState after,int index,int old,int next)
    {
        if(index<0 || index>=0x7cc/4 || !before.Attributes.TryGetValue(index,out var actual) || actual!=old ||
            !after.Attributes.TryGetValue(index,out var value) || value!=next || before.Attributes.Count!=after.Attributes.Count ||
            !IdleCommitPreparation.SameRoot(before,after with {Attributes=before.Attributes}))return false;
        foreach(var entry in before.Attributes)
            if(entry.Key!=index && (!after.Attributes.TryGetValue(entry.Key,out var current) || current!=entry.Value))return false;
        return true;
    }
}

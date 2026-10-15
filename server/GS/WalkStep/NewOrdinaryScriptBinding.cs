using Jianxia2.Server.GS.Actors;
namespace Jianxia2.Server.GS.WalkStep;

public sealed partial class NewOrdinaryNpcRuntime
{
    public void BindFixedLearningSourceScript()
    {
        lock(gate)
        {
            RequireLive();ValidateProjectedSource();
            if(projectedSource is null || poolMembership is null || lastFrame!=0 || completed!=0 || blocked)
                throw new InvalidOperationException("fixed_learning_script_unpublished_projected_owner_required");
            authority.NewBindFixedLearningSourceScript(root);
        }
    }
    public uint ReadFixedLearningSourceScriptId()
    {
        lock(gate)
        {
            RequireLive();ValidateProjectedSource();
            if(blocked)throw new InvalidOperationException("fixed_learning_script_owner_blocked");
            return authority.NewReadFixedLearningSourceScript(root);
        }
    }
}

public sealed partial class FiniteWalkAuthority
{
    internal void NewBindFixedLearningSourceScript(Recovered_NpcFreshConstruction expected)
    {
        lock(state.Gate)
        {
            RefuseReentry();RequireLiveHeldBinding();
            if(!ReferenceEquals(heldRoot,expected) || state.Queue.Count!=0)
                throw new InvalidOperationException("fixed_learning_script_authority_owner");
            long next=checked(revision+1);
            heldRoot!.NewBindFixedLearningScript(owner);
            pending=null;revision=next;
        }
    }
    internal uint NewReadFixedLearningSourceScript(Recovered_NpcFreshConstruction expected)
    {
        lock(state.Gate)
        {
            RefuseReentry();RequireLiveHeldBinding();
            if(!ReferenceEquals(heldRoot,expected))throw new InvalidOperationException("fixed_learning_script_authority_owner");
            return heldRoot!.NewReadFixedLearningScript(owner);
        }
    }
}

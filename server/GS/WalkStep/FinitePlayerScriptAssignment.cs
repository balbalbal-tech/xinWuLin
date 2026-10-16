using Jianxia2.Server.GS.Actors;
namespace Jianxia2.Server.GS.WalkStep;

public sealed partial class FiniteWalkAuthority
{
    internal void AssignPlayerLearningScript(Recovered_NpcFreshConstruction expected,ReadOnlySpan<byte> path,uint scriptId)
    {
        lock(state.Gate)
        {
            RefuseReentry();RequireLiveHeldBinding();ReadCurrentMetricWorld();
            if(!ReferenceEquals(heldRoot,expected))
                throw new InvalidOperationException("player_script_assignment_root_changed");
            long next=checked(revision+1);
            heldRoot!.Recovered_AssignPlayerLearningScriptAtE4b265(owner,path,scriptId);
            pending=null;revision=next;
        }
    }
}
public sealed partial class NewMobileRuntimeRegistry
{
    public void AssignPlayerFixedLearningScript(NewMobileRuntimeHandle handle,ReadOnlySpan<byte> originalPath,uint originalScriptId)
    {
        lock(gate)
        {
            var entry=ResolvePlayerBacking(handle,true);
            if(entry.Player.Read(0x178,4)!=(uint)entry.NpcPoolIndex||entry.Player.Read(0x180,8)!=entry.Topology)
                throw new InvalidOperationException("player_script_assignment_pairing_changed");
            // Source ordering: paired NPC path, paired NPC hash, actual P current ID.
            entry.Authority.AssignPlayerLearningScript(entry.Root,originalPath,originalScriptId);
            entry.Player.WriteCurrentScriptId(originalScriptId);
        }
    }
}

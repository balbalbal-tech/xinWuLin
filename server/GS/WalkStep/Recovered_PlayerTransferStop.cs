using Jianxia2.Server.GS.PlayerPreCheckerCallbacks;
namespace Jianxia2.Server.GS.WalkStep;

/// Real synchronous providers are mandatory. Missing business work must throw,
/// never return successfully from an empty adapter. No default implementation.
public interface IExternal_PlayerTransferStop
{
    uint ReadFrame4d4a8a(ulong actualFrameOwner);
    // Execute the entire 5B628A..5B63A6 companion prefix on this SAME NPC.
    // Resolve actual Player/companion; enqueue command1 or clear actual record
    // when required. A known no-companion branch may return without mutation.
    void RunCompanionPrefix5b628a(ulong npc);
    // Exact 5AAEC6(N,0), including old-action-specific business branches,
    // callback tuple, attribute setter and byte158. Not a generic state reset.
    void InstallActionZero5aaec6(ulong npc);
}

// Diagnostic only: native 5AB1B0 returns ZERO for both outcomes. Case13Returned
// does not prove action0 (e.g. 5AAEC6's action27 branch can return early).
public enum Recovered_TransferStopOutcome { GateRejected, Case13Returned }

/// Exact bounded 640DED -> 5AB1B0(N,13,0,0,0,0,0) shell and 5B6276 stores.
/// Call only after destination NPC insertion/occupancy and before Player lists.
/// Uses the existing live-memory/pool interfaces. Serialized, non-reentrant
/// bindings are required. Exceptions retain every prior write/callee effect.
/// No Host caller, packet publication, metric route cancellation or FIFO change.
public sealed class Recovered_PlayerTransferStop
{
    private readonly IExternal_PlayerCallbackMemory memory;
    private readonly IExternal_PlayerCallbackBoundaries pools;
    private readonly IExternal_PlayerTransferStop calls;
    public Recovered_PlayerTransferStop(IExternal_PlayerCallbackMemory memory,
        IExternal_PlayerCallbackBoundaries pools,IExternal_PlayerTransferStop calls)
    {
        this.memory=memory??throw new ArgumentNullException(nameof(memory));
        this.pools=pools??throw new ArgumentNullException(nameof(pools));
        this.calls=calls??throw new ArgumentNullException(nameof(calls));
    }
    public Recovered_TransferStopOutcome RunAt640ded(ulong npc)
    {
        if((memory.Read32(checked(npc+0x1448))&0x04000000)!=0)
            return Recovered_TransferStopOutcome.GateRejected;
        if(memory.Read32(checked(npc+0x140))==20)
            return Recovered_TransferStopOutcome.GateRejected;
        // Preserve separate reads/short circuit in 5AB237/5AB249. Argument5=0.
        if(memory.Read32(checked(npc+0x140))==5 || memory.Read32(checked(npc+0x140))==6)
            return Recovered_TransferStopOutcome.GateRejected;
        ulong frameOwner=memory.Read64(0x1e8df68);
        memory.Write32(checked(npc+0x18e4),calls.ReadFrame4d4a8a(frameOwner));
        ulong global=memory.Read64(0x1e8e4c8);
        memory.Write32(checked(npc+0x18d8),memory.Read32(checked(global+0x1c)));
        // This apparently unused Player lookup precedes case dispatch in source.
        // Do not remove it: unavailable lookup must stop with stamps retained.
        if(unchecked((int)memory.Read32(checked(npc+0x13c)))>0)
        {
            int index=unchecked((int)memory.Read32(checked(npc+0x13c)));
            global=memory.Read64(0x1e8e4c8);
            ulong pool=memory.Read64(checked(global+0x12a9e0));
            _=pools.ResolvePlayer4d4f3c(pool,index);
        }
        RunStop5b6276(npc);
        // Result at5AB2F0 remains0: no6494B0/PC27, despite5B6276 returning1.
        return Recovered_TransferStopOutcome.Case13Returned;
    }
    public void RunStop5b6276(ulong npc)
    {
        calls.RunCompanionPrefix5b628a(npc);
        memory.Write32(checked(npc+0x18b0),0);
        memory.Write32(checked(npc+0x18c4),0);
        calls.InstallActionZero5aaec6(npc);
    }
}

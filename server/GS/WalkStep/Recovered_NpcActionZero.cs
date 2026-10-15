using Jianxia2.Server.GS.PlayerPreCheckerCallbacks;
namespace Jianxia2.Server.GS.WalkStep;

public interface IExternal_NpcActionZeroMemory : IExternal_PlayerCallbackMemory
{
    void Write64(ulong address,ulong value);
    void Write8(ulong address,byte value);
}
/// Required business providers; no default/no-op implementations. A live adapter
/// must implement full callees, not merely the visible scalar result.
public interface IExternal_NpcActionZeroBusiness
{
    int CheckAction27_5cf304(ulong npc,int zero);
    void LeaveAction27_5cec5c(ulong npc,int a,int b,int c,int d,int e,int one);
    // 60ABE0 attributes,indexC2,value,mode0 includes actual Player flag2 work.
    void SetAttribute60abe0(ulong attributes,int index,uint value,int mode);
}

/// Finite 5AAEC6(N,0): ordinary old action0/1 and exact action27 early-return.
/// Existing WalkDispatcher.NewStop/Install works on finite snapshots and refuses
/// the C2 setter. This leaf reuses shared live memory, adding only 64/8-bit writes;
/// it does not manufacture another WalkState, callback table or attribute owner.
public sealed class Recovered_NpcActionZero
{
    private readonly IExternal_NpcActionZeroMemory memory;
    private readonly IExternal_NpcActionZeroBusiness business;
    private Completion? outstanding;
    private bool running;
    public Recovered_NpcActionZero(IExternal_NpcActionZeroMemory memory,IExternal_NpcActionZeroBusiness business)
    {this.memory=memory??throw new ArgumentNullException(nameof(memory));this.business=business??throw new ArgumentNullException(nameof(business));}

    // Issuer identity/reference is checked; constructing/copying fields cannot
    // mint a valid capability. No public constructor, setters or record cloning.
    public sealed class Completion
    {
        public ulong Npc { get; }
        internal Completion(ulong npc){Npc=npc;}
    }
    /// Null is native action27 early-return. Unsupported paths/provider failures
    /// throw, retain prior effects, and issue no completion. Caller holds its
    /// live-NPC lifetime gate across installation and receipt consumption.
    public Completion? InstallAt5aaec6(ulong npc)
    {
        if(running)throw new InvalidOperationException("Action installation reentry.");
        running=true;outstanding=null;
        try
        {
            if(memory.Read32(checked(npc+0x140))==27)
            {
                if(business.CheckAction27_5cf304(npc,0)==0)return null;
                business.LeaveAction27_5cec5c(npc,0,0,0,0,0,1);
            }
            // Original fresh action7/21 tests precede normal installation.
            // Their business branches are not replaced with ordinary stores.
            uint old=memory.Read32(checked(npc+0x140));
            if(old==7)throw new NotSupportedException("5AAF46 action7 attribute recalculation provider missing.");
            old=memory.Read32(checked(npc+0x140));
            if(old is not (0 or 1))throw new NotSupportedException("5AAFA9 finite old action0/1 domain; action21/other branches unsupported.");
            memory.Write32(checked(npc+0x140),0); //5AB0CE
            // Live table entries, independent reads/stores in original order.
            memory.Write64(checked(npc+0x148),memory.Read64(0x1c225c0));
            memory.Write64(checked(npc+0x150),memory.Read64(0x1c225c8));
            ulong attributes=checked(npc+0x1c0), c2=checked(attributes+0xc2*4);
            if((memory.Read32(c2)&1)!=0)
            {
                // Source re-reads action before branching on7. Under the required
                // serialized no-reentry binding this is the zero just installed.
                if(memory.Read32(checked(npc+0x140))!=0)
                    throw new InvalidOperationException("Action changed inside installation.");
                uint value=memory.Read32(c2)&0xfffffffe;
                business.SetAttribute60abe0(attributes,0xc2,value,0);
            }
            memory.Write8(checked(npc+0x158),1); //5AB19E, only after full setter
            outstanding=new Completion(npc);
            return outstanding;
        }
        finally{running=false;}
    }
    /// NEW single-use action-stage capability validation, no native/metric write.
    /// A new installation attempt revokes the previous capability, even on refusal.
    /// This is NOT proof of companion/transfer stage or continued NPC liveness.
    public bool TryConsumeCompletion(Completion? completion,ulong npc)
    {
        if(running||completion is null||!ReferenceEquals(completion,outstanding)||completion.Npc!=npc)return false;
        outstanding=null;return true;
    }
}

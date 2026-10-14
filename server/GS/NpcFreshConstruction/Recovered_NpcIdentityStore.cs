namespace Jianxia2.Server.GS.Actors;

/// <summary>Owned immutable observation of the latest explicit identity store.
/// It grants no registry membership, uniqueness, authentication or generation.</summary>
public readonly record struct Recovered_NpcIdentityStoreObservation(
    int SourceSite, int Offset, int Width, uint SourceIdentityBits);

public sealed partial class Recovered_NpcFreshConstruction
{
    private Recovered_NpcIdentityStoreObservation? lastIdentityStore;

    /// <summary>Complete 0x4d4878 scalar operation on this same live root.
    /// All uint32 values, including zero, are copied. The caller supplies the value;
    /// no counter, index-derived identity, implicit seed or registry write is created.
    /// NEW live-root guard; caller serializes operations and disposal.</summary>
    public void Recovered_StoreIdentityAt4d4878(uint sourceIdentityBits)
    { lock(NewSerialGate) { 
        NewRequireUnclaimed();
        RequireLive();
        for(int i=0;i<4;i++)
            WriteCurrent(8+i,new(8+i,true,unchecked((byte)(sourceIdentityBits>>(8*i))),null,null));
        lastIdentityStore=new(0x4d488a,8,4,sourceIdentityBits);
     } }

    /// <summary>Bounded one-value history, null before the first store, retained
    /// after disposal. This is separate from all constructor/index/heartbeat history.</summary>
    public Recovered_NpcIdentityStoreObservation? CopyLastIdentityStoreObservation()=>lastIdentityStore;
}

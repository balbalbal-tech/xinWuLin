using Jianxia2.Server.GS.Actors;

namespace Jianxia2.Server.GS.WalkStep;

public sealed partial class NewMobileRuntimeRegistry
{
    // NEW entity ownership boundary. The actual root, child references, FIFO and
    // its already-claimed current authority stay together. No scalar snapshot is
    // used to construct a replacement NPC. Current profiles still destroy this
    // entity on retirement; this does not enable native same-NPC world transfer.
    private sealed class NpcEntity
    {
        internal readonly Recovered_NpcFreshConstruction Root;
        internal readonly FiniteWalkAuthority Authority;
        internal readonly ulong Address;
        internal readonly int PoolIndex;
        internal readonly uint SourceId;
        private readonly NewMobileRuntimeHandle registration;
        private readonly object fifo;
        private bool revoked,disposed;

        internal NpcEntity(NewMobileRuntimeHandle registration,
            Recovered_NpcFreshConstruction root,int poolIndex,FiniteWalkAuthority authority,ulong address)
        {
            this.registration=registration;
            Root=root;Authority=authority;Address=address;PoolIndex=poolIndex;SourceId=root.CurrentIdentityAt08;
            fifo=root.NewMobileQueueIdentity;
            AssertRegistration(registration);
        }

        // Caller holds the owning Registry gate. The capability is the original
        // handle object, not its slot number or a synthetic native address.
        internal void AssertRegistration(NewMobileRuntimeHandle candidate)
        {
            if(revoked||disposed||!ReferenceEquals(candidate,registration)||
                Root.CurrentIdentityAt08!=SourceId||registration.SourceId!=SourceId||
                PoolIndex<=0||Root.CurrentIndexAt0c!=PoolIndex||Address==0||
                !ReferenceEquals(Root.NewMobileQueueIdentity,fifo)||
                !Authority.NewOwnsMobileFifo(Root,fifo))
                throw new InvalidOperationException("Exact live NPC entity registration required.");
        }

        internal void RevokeRegistration(NewMobileRuntimeHandle candidate)
        {
            AssertRegistration(candidate);
            revoked=true; // permanently revoke this capability before unlink
            Authority.InvalidateHeldRegistration();
        }

        internal void DisposeRetired()
        {
            if(!revoked)throw new InvalidOperationException("NPC registration must be revoked before entity destruction.");
            if(disposed)return;
            Authority.DisposeHeldRoot();
            disposed=true;
        }
    }
}

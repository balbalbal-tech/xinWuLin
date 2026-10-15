using System.Collections;
namespace Jianxia2.Server.GS.WalkStep;

// NEW bounded storage ownership. No Host transfer path consumes Detach/Attach yet:
// child objects must first move under the same owner, without copying pointers.
internal sealed class NewOwnedPlayerData
{
    private readonly byte[] bytes;
    private readonly BitArray known;
    private Lease? current;
    private ulong epoch;
    private bool allocated;
    internal NewOwnedPlayerData(int extent)
    {
        if(extent<=0)throw new ArgumentOutOfRangeException(nameof(extent));
        bytes=new byte[extent];known=new BitArray(extent);
    }
    internal sealed class Lease
    {
        internal readonly NewOwnedPlayerData Data;
        internal readonly object Wrapper;
        internal readonly ulong Epoch;
        internal Lease(NewOwnedPlayerData data,object wrapper,ulong epoch)
        {Data=data;Wrapper=wrapper;Epoch=epoch;}
        internal void RequireCurrent(object wrapper)=>Data.Require(this,wrapper);
        internal byte[] Bytes(object wrapper){RequireCurrent(wrapper);return Data.bytes;}
        internal BitArray Known(object wrapper){RequireCurrent(wrapper);return Data.known;}
    }
    private Lease NewLease(object wrapper)
    {
        ArgumentNullException.ThrowIfNull(wrapper);
        ulong next=checked(epoch+1);var lease=new Lease(this,wrapper,next);
        epoch=next;current=lease;return lease;
    }
    internal Lease Claim(object wrapper)
    {
        if(allocated)throw new InvalidOperationException("Player data already allocated");
        var lease=NewLease(wrapper);Array.Clear(bytes);known.SetAll(false);allocated=true;return lease;
    }
    private void Require(Lease lease,object wrapper)
    {
        if(!allocated||!ReferenceEquals(current,lease)||!ReferenceEquals(lease.Data,this)||
           !ReferenceEquals(lease.Wrapper,wrapper)||lease.Epoch!=epoch)
            throw new InvalidOperationException("Player data wrapper is revoked");
    }
    // These limited core operations require the owning registry's serialization.
    // They are not exposed by Registry and cannot transfer half-owned Player children.
    internal void Detach(Lease lease,object wrapper){Require(lease,wrapper);current=null;}
    internal Lease Attach(object wrapper)
    {
        if(!allocated||current is not null)throw new InvalidOperationException("Player data is not detached");
        return NewLease(wrapper);
    }
    internal Lease PrepareReplacement(Lease previous,object previousWrapper,object nextWrapper)
    {
        Require(previous,previousWrapper);ArgumentNullException.ThrowIfNull(nextWrapper);
        return new Lease(this,nextWrapper,checked(epoch+1)); // no authority granted
    }
    internal void ValidateReplacement(Lease previous,object previousWrapper,Lease next,object nextWrapper)
    {
        Require(previous,previousWrapper);
        if(!ReferenceEquals(next.Data,this)||!ReferenceEquals(next.Wrapper,nextWrapper)||next.Epoch!=checked(epoch+1))
            throw new InvalidOperationException("Exact prepared Player replacement required");
    }
    internal void Replace(Lease previous,object previousWrapper,Lease next,object nextWrapper)
    {
        ValidateReplacement(previous,previousWrapper,next,nextWrapper);
        epoch=next.Epoch;current=next; // one switch, no detached interval or allocation
    }
    internal void Release(Lease lease,object wrapper)
    {
        Require(lease,wrapper);current=null;allocated=false;known.SetAll(false);Array.Clear(bytes);
    }
}

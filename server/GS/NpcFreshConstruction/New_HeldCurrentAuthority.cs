using System.Runtime.CompilerServices;
[assembly: InternalsVisibleTo("GsFoundation.WalkStep")]

namespace Jianxia2.Server.GS.Actors;

// NEW internal typed adapter. Only the WalkStep assembly may implement/attach it;
// no public arbitrary-memory writer or callback is exposed.
internal interface INewHeldCurrentAuthority
{
    object Owner { get; }
    object Gate { get; }
    bool TryRead(int offset,out Recovered_NpcCurrentByte value);
}

public sealed partial class Recovered_NpcFreshConstruction
{
    private INewHeldCurrentAuthority? currentAuthority;
    private object NewSerialGate=>queue.OwnedRawQueue.SyncRoot;
    internal void NewAssertUnclaimed(){RequireLive();NewRequireUnclaimed();}
    private void NewRequireUnclaimed()
    { if(currentAuthority is not null) throw new InvalidOperationException("Held root is exclusively authority-owned."); }
    internal void NewAssertAuthority(object owner)
    {
        RequireLive();
        if(currentAuthority is null || !ReferenceEquals(currentAuthority.Owner,owner) ||
            !System.Threading.Monitor.IsEntered(currentAuthority.Gate))
            throw new InvalidOperationException("Live held-root owner gate required.");
    }
    internal Recovered_RawNpcCommandQueue NewHeldQueue
    { get { RequireLive();NewRequireUnclaimed();return queue.OwnedRawQueue; } }
    internal void NewClaimCurrentAuthority(INewHeldCurrentAuthority authority)
    {
        RequireLive();NewRequireUnclaimed();
        if(!System.Threading.Monitor.IsEntered(authority.Gate)) throw new InvalidOperationException("Claim gate required.");
        currentAuthority=authority;
    }
    internal bool NewTryReadScalar(object owner,int offset,int width,out ulong bits)
    {
        NewAssertAuthority(owner);bits=0;
        if(width is <1 or >8 || offset<0 || offset>RepresentedExtent-width) throw new ArgumentOutOfRangeException(nameof(offset));
        for(int i=0;i<width;i++)
        {
            var b=ReadCurrent(offset+i);
            if(!b.IsKnown || b.Value is null) return false;
            bits|=(ulong)b.Value.Value<<(8*i);
        }
        return true;
    }
    // null: unknown, true: source-known null, false: source-known nonnull.
    internal bool? NewPointerIsNull(object owner,int offset)
    {
        NewAssertAuthority(owner);
        if(currentReferences.ContainsKey(offset)) return false;
        if(!NewTryReadScalar(owner,offset,8,out var bits)) return null;
        return bits==0;
    }
    internal void NewWriteTimerStampAt58b432(object owner,uint frame)
    {
        NewAssertAuthority(owner);
        for(int i=0;i<4;i++)WriteCurrent(0xef8+i,new(0xef8+i,true,unchecked((byte)(frame>>(8*i))),null,null));
    }
    internal void NewDisposeOwned(object owner)
    { NewAssertAuthority(owner);if(sourceRegionNode?.ManagedOwner is not null)throw new InvalidOperationException("Unlink original F0 node before retiring its held root.");NewReleaseOwnedResources(); }
}

using Jianxia2.Server.GS.WalkDispatch;
using Jianxia2.Server.GS.MovementProbe;

namespace Jianxia2.Server.GS.WalkStep;

/// <summary>Owner-private direct-clear source resolver. It never plans/applies a movement step.
/// A lease is valid only during this owner's serialized dispatcher visit.</summary>
internal sealed class OwnedWalkEstablishmentResolver : IWalkEstablishmentResolver
{
    private readonly WalkState state;
    private readonly object owner;
    private readonly WalkRootSeed root;
    private WalkWorldSnapshot? world;
    private object? activeLease;
    private WalkEstablishmentRequest? usedRequest;
    internal WalkEstablishmentResolution? LastResolution { get; private set; }
    internal OwnedWalkEstablishmentResolver(WalkState state,object owner,WalkRootSeed root)
    { this.state=state; this.owner=owner; this.root=root; }
    internal void Begin(object lease,WalkWorldSnapshot snapshot)
    {
        if(activeLease is not null) throw new InvalidOperationException("Resolver lease is nonreentrant.");
        activeLease=lease; world=snapshot; usedRequest=null; LastResolution=null;
    }
    internal void End() { activeLease=null; world=null; usedRequest=null; }
    public WalkEstablishmentResolution Resolve(WalkEstablishmentRequest request)
    { LastResolution=ResolveCore(request); return LastResolution; }
    private WalkEstablishmentResolution ResolveCore(WalkEstablishmentRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        WalkEstablishmentResolution Unsupported(uint pc,string reason)=>new WalkEstablishmentResolution.Unsupported(request,pc,reason);
        if(activeLease is null || world is null || usedRequest is not null || !System.Threading.Monitor.IsEntered(state.Gate))
            return Unsupported(0x5b698e,"No matching exclusive owner dispatch lease.");
        usedRequest=request;
        state.AssertOwner(owner);
        var current=state.ReadOwned(owner);
        if(!WalkRootComparison.Equal(current,request.PrefixSnapshot) || request.QueueMutationVersion!=state.Queue.MutationVersion ||
            request.PrefixSnapshot.QueueCount!=state.Queue.Count)
            return Unsupported(0x5b698e,"Resolver prefix/root/FIFO observation is stale.");
        if(!root.RootPoolIndex0C.IsKnown || !root.PoolCount.IsKnown || root.RootPoolIndex0C.Value<=0 ||
            root.RootPoolIndex0C.Value>=root.PoolCount.Value || !root.PoolSlotRootIdentity.IsKnown ||
            root.PoolSlotRootIdentity.Value!=root.Identity || !root.ContextOwnerRootIdentity.IsKnown ||
            root.ContextOwnerRootIdentity.Value!=root.Identity)
            return Unsupported(0x4bb42e,"Pool/context observations do not bind this same root.");
        if(!current.Location.IsKnown || !current.Context.IsKnown || !current.C.IsKnown || !current.Flags138.IsKnown)
            return Unsupported(0x5e9ea4,"Unknown resolver root/location/context/command.");
        if((current.Flags138.Value&0x400)==0 && (!root.OwnsCurrentOccupancy.IsKnown || !root.OwnsCurrentOccupancy.Value))
            return Unsupported(0x5fff72,"Missing actual current occupancy ownership.");
        var location=current.Location.Value;
        if(world.Map<0 || world.Region<0 || world.Region>=world.RegionCount || location.Map!=world.Map || location.Region!=world.Region ||
            location.CellX is <0 or >15 || location.CellY is <0 or >31 || location.OffsetX is <0 or >32768 || location.OffsetY is <0 or >32768 ||
            (long)world.OriginX+location.CellX*32!=location.BaseX || (long)world.OriginY+location.CellY*32!=location.BaseY)
            return Unsupported(0x5ffd94,"Resolver location does not match authoritative region.");
        long fx=(long)location.BaseX*1024+location.OffsetX,fy=(long)location.BaseY*1024+location.OffsetY;
        if(fx<int.MinValue || fx>int.MaxValue || fy<int.MinValue || fy>int.MaxValue || request.FixedX!=fx || request.FixedY!=fy)
            return Unsupported(0x5ffe12,"Resolver fixed coordinates differ from exact prefix.");
        if(request.TargetX<world.OriginX || (long)request.TargetX>=(long)world.OriginX+512 ||
            request.TargetY<world.OriginY || (long)request.TargetY>=(long)world.OriginY+1024)
            return Unsupported(0x5e9ea4,"Cross-region establishment target is unsupported.");
        int direction,dx,dy;
        try
        {
            direction=SourceDirectionMath.Quantize((int)(fx>>10),(int)(fy>>10),request.TargetX,request.TargetY);
            dx=SourceDirectionMath.XComponent(direction)*request.ProbeStep;
            dy=SourceDirectionMath.YComponent(direction)*request.ProbeStep;
        }
        catch(ArgumentOutOfRangeException) { return Unsupported(0x516d81,"Resolver arithmetic/quantizer domain unsupported."); }
        catch(OverflowException) { return Unsupported(0x516d81,"Resolver arithmetic domain unsupported."); }
        int x=location.CellX,y=location.CellY;
        int localX=location.OffsetX+dx,localY=location.OffsetY+dy;
        if(localX<0) --x; else if(localX>=32768) ++x;
        if(localY<0) --y; else if(localY>=32768) ++y;
        if(x is <0 or >15 || y is <0 or >31) return Unsupported(0x6da294,"Establishment probe crosses region.");
        var terrain=new OwnedSnapshotTerrain(world,world.CreateShadow());
        var probe=Recovered_MovementProbe.Probe(new(location.Region,location.CellX,location.CellY,
            location.OffsetX,location.OffsetY,dx,dy),terrain);
        if(probe.Status!=ProbeStatus.SourceReturn) return Unsupported((uint)probe.SourceSite,probe.Reason);
        if(probe.SourceCode!=0) return Unsupported(0x5e9fc5,"Nonzero establishment probe enters unsupported obstacle search.");
        return new WalkEstablishmentResolution.Supported(request,1,request.ContextBefore,
            request.ContextBefore with { Word14=0 },request.PreservedDirection,(sbyte)direction,
            new(10,dx,dy,0,"Source5e9ea4 clear probe; immutable authoritative owner snapshot during active dispatch lease."));
    }
}

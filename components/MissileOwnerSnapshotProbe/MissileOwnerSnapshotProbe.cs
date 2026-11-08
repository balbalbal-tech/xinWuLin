using Jianxia2.Server.GS.WalkStep;
namespace Jianxia2.SourceComponents;
public readonly record struct OwnerProbeObservation(string Identity,long Revision,int World,int Region,byte? Terrain);
/// <summary>NEW read-only diagnostic bridge. No missile write, occupancy copy-owner or
/// runtime registration. Returned evidence is not permission to commit a later move.</summary>
public sealed class MissileOwnerSnapshotProbe
{
    private readonly Func<WalkWorldSnapshot> capture;
    private readonly int world,region;
    private string? identity;
    private long lastRevision=-1;
    private readonly object gate=new();
    // Reads the already supplied live owner's public capture API, never constructs/registers it.
    public MissileOwnerSnapshotProbe(NewSourceStationaryRegionOwner owner,int expectedWorld,int region)
        :this(()=>owner.InspectRegion(region),expectedWorld,region)
    {ArgumentNullException.ThrowIfNull(owner);}
    private MissileOwnerSnapshotProbe(Func<WalkWorldSnapshot> capture,int world,int region)
    {
        ArgumentNullException.ThrowIfNull(capture);
        if(world<0||region<0)throw new ArgumentOutOfRangeException(nameof(world));
        this.capture=capture;this.world=world;this.region=region;
    }
    // Explicit observation seam, not a claim that an arbitrary delegate is a real owner.
    public static MissileOwnerSnapshotProbe FromObservedReader(Func<WalkWorldSnapshot> reader,int world,int region)
        =>new(reader,world,region);
    public OwnerProbeObservation Inspect(int x,int y,int withinX,int withinY)
    {
        if(x<0||x>15||y<0||y>31)throw new ArgumentOutOfRangeException(nameof(x));
        lock(gate)
        {
            var snapshot=capture()??throw new InvalidOperationException("Missing owner snapshot");
            if(snapshot.Map!=world||snapshot.Region!=region||snapshot.RegionCount<=region||snapshot.Revision<0||
                string.IsNullOrWhiteSpace(snapshot.Identity)||
                identity is not null&&snapshot.Identity!=identity||snapshot.Revision<lastRevision)
                throw new InvalidOperationException("Foreign or stale region snapshot");
            var raw=snapshot.CopyStaticCells()[x*32+y];
            var first=snapshot.CopyOverlay(0x1570)[y*16+x];
            var second=snapshot.CopyOverlay(0x1170)[y*16+x];
            var value=MissileCellProbe.Inspect(new(raw.HasValue?unchecked((int)raw.Value):null,first,second),withinX,withinY);
            identity=snapshot.Identity;lastRevision=snapshot.Revision;
            return new(identity,lastRevision,world,region,value);
        }
    }
}

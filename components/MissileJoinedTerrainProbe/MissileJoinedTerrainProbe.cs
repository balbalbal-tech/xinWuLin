using Jianxia2.Server.GS.WalkStep;
namespace Jianxia2.SourceComponents;
public readonly record struct JoinedTerrainDiagnostic(StaticRegionReadIdentity StaticIdentity,string PackageSha256,
    string SnapshotIdentity,long SnapshotRevision,byte? Terrain);
/// <summary>Read-only cross-source diagnostic. Geometry agreement is NOT proof of a shared
/// Host epoch or authorization for a later move. No writes or runtime registration.</summary>
public sealed class MissileJoinedTerrainProbe
{
    private readonly MissileWorldStaticReader terrain;
    private readonly Func<WalkWorldSnapshot> capture;
    private readonly int region;
    private readonly object gate=new();
    private string? identity;
    private long revision=-1;
    public MissileJoinedTerrainProbe(MissileWorldStaticReader terrain,NewSourceStationaryRegionOwner owner,int region)
        :this(terrain,()=>owner.InspectRegion(region),region)
    {ArgumentNullException.ThrowIfNull(owner);if(owner.WorldSlot!=terrain.DescribeRegion(region).World)throw new ArgumentException("World slot mismatch");}
    private MissileJoinedTerrainProbe(MissileWorldStaticReader terrain,Func<WalkWorldSnapshot> capture,int region)
    {ArgumentNullException.ThrowIfNull(terrain);ArgumentNullException.ThrowIfNull(capture);_=terrain.DescribeRegion(region);this.terrain=terrain;this.capture=capture;this.region=region;}
    public static MissileJoinedTerrainProbe FromObservedReader(MissileWorldStaticReader terrain,Func<WalkWorldSnapshot> capture,int region)
        =>new(terrain,capture,region);
    public JoinedTerrainDiagnostic Inspect(int x,int y,int u,int v)
    {
        if(x<0||x>15||y<0||y>31)throw new ArgumentOutOfRangeException(nameof(x));
        lock(gate)
        {
            var current=capture()??throw new InvalidOperationException("Missing snapshot");
            var spatial=terrain.DescribeRegion(region);
            if(current.Map!=spatial.World||current.Region!=spatial.Region||current.RegionCount!=spatial.RegionCount||
                current.OriginX!=spatial.OriginX||current.OriginY!=spatial.OriginY||current.Revision<0||current.Revision<revision||
                string.IsNullOrWhiteSpace(current.Identity)||identity is not null&&identity!=current.Identity)
                throw new InvalidOperationException("Snapshot identity, revision or geometry mismatch");
            var raw=terrain.ReadRawCell(spatial.World,region,x,y);
            var snapshotRaw=current.CopyStaticCells()[x*32+y];
            if(raw.HasValue&&snapshotRaw.HasValue&&raw.Value!=snapshotRaw.Value)throw new InvalidOperationException("Static terrain observations conflict");
            // A missing original member remains unknown; do not borrow unrelated snapshot raw as fallback.
            int offset=y*16+x;
            byte? value=MissileCellProbe.Inspect(new(raw.HasValue?unchecked((int)raw.Value):null,
                current.CopyOverlay(0x1570)[offset],current.CopyOverlay(0x1170)[offset]),u,v);
            identity=current.Identity;revision=current.Revision;
            return new(spatial,terrain.PackageSha256,identity,revision,value);
        }
    }
}

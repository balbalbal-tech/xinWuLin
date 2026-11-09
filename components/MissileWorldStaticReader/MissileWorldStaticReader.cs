using System.Security.Cryptography;
using Jianxia2.GS;
using Jianxia2.MobileWorldRegions;
using Jianxia2.Server.GS.Maps;
namespace Jianxia2.SourceComponents;
/// <summary>NEW read-only original-grid source bound to an existing public topology owner.
/// Never fills live Host arrays, activates regions or substitutes missing overlays.</summary>
public readonly record struct StaticRegionReadIdentity(int World,int Region,int RegionCount,int SourceMapId,long OriginX,long OriginY);
public sealed class MissileWorldStaticReader
{
    private readonly New_MobileWorldRegionOwner world;
    private readonly Recovered_KapkArchive archive;
    private readonly Dictionary<int,Recovered_RegionGridSnapshot?> cache=[];
    private readonly object gate=new();
    public string PackageSha256 {get;}
    public MissileWorldStaticReader(New_MobileWorldRegionOwner world,byte[] originalPak,string expectedSha256)
    {
        ArgumentNullException.ThrowIfNull(world);ArgumentNullException.ThrowIfNull(originalPak);
        var copy=(byte[])originalPak.Clone();PackageSha256=Convert.ToHexString(SHA256.HashData(copy)).ToLowerInvariant();
        if(!string.Equals(PackageSha256,expectedSha256,StringComparison.OrdinalIgnoreCase))throw new InvalidDataException("Unexpected original grid package");
        _=world.Regions;this.world=world;archive=new(copy);
    }
    public StaticRegionReadIdentity DescribeRegion(int regionIndex)
    {
        lock(gate)
        {
            var regions=world.Regions;
            if(regionIndex<0||regionIndex>=regions.Count)throw new ArgumentOutOfRangeException(nameof(regionIndex));
            var r=regions[regionIndex];
            if(!ReferenceEquals(r.World,world)||r.RegionArrayIndex!=regionIndex)throw new InvalidOperationException("Region identity mismatch");
            return new(world.WorldIndex,regionIndex,regions.Count,world.Descriptor.MapId,r.OriginX,r.OriginY);
        }
    }
    public uint? ReadRawCell(int expectedWorldIndex,int regionIndex,int x,int y)
    {
        lock(gate)
        {
            var regions=world.Regions; // actual lifetime check, including cached reads
            if(expectedWorldIndex!=world.WorldIndex)throw new InvalidOperationException("Foreign world slot");
            if(regionIndex<0||regionIndex>=regions.Count||x<0||x>15||y<0||y>31)throw new ArgumentOutOfRangeException(nameof(regionIndex));
            var region=regions[regionIndex];
            if(!ReferenceEquals(region.World,world)||region.RegionArrayIndex!=regionIndex)throw new InvalidOperationException("Region identity mismatch");
            if(!cache.TryGetValue(regionIndex,out var grid))
            {
                var path=world.Descriptor.GetRegionPath(region.Coordinate);
                if(!archive.TryFind(path,out var entry)){cache.Add(regionIndex,null);return null;}
                var plan=Recovered_RegionGrid.DescribePresent(Recovered_MapInputs.ParseRegion(archive.Extract(entry)));
                // Only an observed full section replacement is exposed. Missing/clear/retain are not empty terrain.
                grid=plan.BarrierAt170==Recovered_GridWrite.Replace?plan.Apply(new(new uint[512],new uint[512])):null;
                cache.Add(regionIndex,grid);
            }
            return grid?.ReadBarrierRaw(x,y);
        }
    }
    public MissileCellLayerObservation ObserveWithoutOverlays(int expectedWorldIndex,MissileCellQuery query)
    {
        uint? raw=ReadRawCell(expectedWorldIndex,query.Region,query.CellX,query.CellY);
        return new(raw.HasValue?unchecked((int)raw.Value):null,null,null);
    }
}

using Jianxia2.SourceComponents;
using Jianxia2.MobileMetric;
using Jianxia2.Shared;
using Jianxia2.MobileWorldRegions;
using Jianxia2.GS;
using Jianxia2.Server.GS.Maps;
using System.Buffers.Binary;
using Jianxia2.Server.GS.WalkStep;
int checks=0;void Check(bool b){checks++;if(!b)throw new Exception("check "+checks);}
var root=Path.GetFullPath(args[0]);var pakBytes=File.ReadAllBytes(Path.Combine(root,"maps_s.pak"));var pak=new Recovered_KapkArchive(pakBytes);
var map=MobileMapDefinition.Resolve(25,true);var navigation=MetricNavigation.Load(Path.Combine(root,map.NavigationRelativePath),map);
using var worlds=New_MobileWorldRegionSet.Load(pak.Read("\\maps\\map_list.ini"u8),"[WorldList]\nWorld_100=1\n"u8.ToArray(),1,[1],[new(navigation,pak.Read(Convert.FromHexString("5c6d6170735cbdadc4cfc7f85cc8aad6dd2e776f72")))]);
var world=worlds.FindBySourceMapId(100)!;var reader=new MissileWorldStaticReader(world,pakBytes,"97cc93524607372b46f6dfa5186ec38905714bb6a932f5e47864aeeeb87e3585");
var actual=world.Regions.Single(r=>r.Coordinate.X==90&&r.Coordinate.Y==85);Check(actual.RegionArrayIndex==14);Check(world.Regions.Count==540);

var spatial=reader.DescribeRegion(actual.RegionArrayIndex);
WalkWorldSnapshot Snapshot(long revision,byte? occupancy,string identity="observed-A",int originShift=0,uint? conflicting=null)
{
 var raw=new uint?[512];if(conflicting.HasValue)raw[0]=conflicting;
 var first=Enumerable.Repeat(occupancy,512).ToArray();var second=Enumerable.Repeat<byte?>(0,512).ToArray();
 return new(identity,revision,spatial.World,spatial.Region,spatial.RegionCount,checked((int)spatial.OriginX+originShift),checked((int)spatial.OriginY),raw,new int?[512],second,new byte?[512],first,"synthetic occupancy over exact real topology");
}

int cellX=-1,cellY=-1;for(int x=0;x<16;x++)for(int y=0;y<32;y++){uint raw=reader.ReadRawCell(spatial.World,spatial.Region,x,y)!.Value;if((raw&15)==0){cellX=x;cellY=y;}}
Check(cellX>=0);
var images=Enumerable.Range(0,2).Select(_=>new byte[0x120]).ToArray();foreach(var b in images){BinaryPrimitives.WriteInt32LittleEndian(b.AsSpan(0x2c,4),-1);b[0x24]=1;BinaryPrimitives.WriteInt32LittleEndian(b.AsSpan(0xa8,4),10);}
var owner=MissileCreationSlice.FromFreshIndexInitialization(spatial.World,images);owner.BindRegionObservation(spatial.Region,true);owner.CreateFromCoordinateObservation(new(spatial.Region,cellX,cellY,100,100));
var current=Snapshot(0,null);var join=MissileJoinedTerrainProbe.FromObservedReader(reader,()=>current,spatial.Region);var neighbors=new Dictionary<RegionNeighborKey,int>();var before=owner.CopyBody(1);
Check(owner.SimulateObservedMovement(1,new(0,0),join,0,null,1,0,neighbors).Boundary==ObservedSimulationBoundary.SubstepBoundary);
Check(owner.CopyBody(1).SequenceEqual(before));
for(int i=1;i<=100;i++)
{
 current=Snapshot(i,0);var predicted=owner.SimulateObservedMovement(1,new(0,0),join,0,null,i,0,neighbors);
 Check(predicted.Boundary==ObservedSimulationBoundary.PredictedPosition&&predicted.PredictedPosition?.Fraction9c==100+10*i);
 Check(predicted.TerrainEvidence?.SnapshotRevision==i&&predicted.TerrainEvidence?.StaticIdentity==spatial);
 Check(owner.CopyBody(1).SequenceEqual(before)&&owner.ActiveCount==1&&owner.Members(spatial.Region).SequenceEqual(new[]{1}));
}
current=Snapshot(101,1);var occupied=owner.SimulateObservedMovement(1,new(0,0),join,0,null,1,0,neighbors);Check(occupied.TerrainEvidence?.Terrain==5&&occupied.Boundary==ObservedSimulationBoundary.PredictedPosition);
Check(owner.SimulateObservedMovement(1,new(0,0),join,1,null,1,0,neighbors).NativeSubstepReturn==null);
Check(owner.SimulateObservedMovement(1,new(0,0),join,1,1,1,0,neighbors).NativeSubstepReturn==1);
Check(owner.CopyBody(1).SequenceEqual(before));worlds.Dispose();bool rejected=false;try{owner.SimulateObservedMovement(1,new(0,0),join,0,null,1,0,neighbors);}catch(InvalidOperationException){rejected=true;}Check(rejected&&owner.CopyBody(1).SequenceEqual(before));
Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(new{checks,passed=true,heldBodiesUnchanged=true,actualStaticTopology=true,syntheticDynamicSnapshots=true,hostIntegrated=false}));

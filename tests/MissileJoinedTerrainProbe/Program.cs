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
int captures=0;var current=Snapshot(0,0);var join=MissileJoinedTerrainProbe.FromObservedReader(reader,()=>{captures++;return current;},actual.RegionArrayIndex);
int openX=-1,openY=-1;
for(int x=0;x<16;x++)for(int y=0;y<32;y++)
{
 uint raw=reader.ReadRawCell(spatial.World,spatial.Region,x,y)!.Value;
 var expected=MissileCellProbe.Inspect(new(unchecked((int)raw),0,0),0,0);var result=join.Inspect(x,y,0,0);
 Check(result.Terrain==expected&&result.StaticIdentity==spatial&&result.SnapshotRevision==0);
 if(expected==0){openX=x;openY=y;}
}
Check(captures==512&&openX>=0);
current=Snapshot(1,1);Check(join.Inspect(openX,openY,0,0).Terrain==5);
current=Snapshot(2,null);Check(join.Inspect(openX,openY,0,0).Terrain==null);
foreach(var bad in new[]{Snapshot(3,0,"wrong"),Snapshot(1,0),Snapshot(3,0,originShift:1),Snapshot(3,0,conflicting:0xdeadbeef)})
{current=bad;bool rejected=false;try{join.Inspect(0,0,0,0);}catch(InvalidOperationException){rejected=true;}Check(rejected);}
current=Snapshot(4,0);Check(join.Inspect(openX,openY,0,0).Terrain==0);
worlds.Dispose();bool stopped=false;try{join.Inspect(0,0,0,0);}catch(InvalidOperationException){stopped=true;}Check(stopped);
Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(new{checks,passed=true,actualPublicTopology=true,syntheticDynamicSnapshots=true,sharedHostEpochProven=false,npcRegistrationAttempted=false,readOnly=true}));

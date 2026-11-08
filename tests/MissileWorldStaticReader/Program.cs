using Jianxia2.SourceComponents;
using Jianxia2.MobileMetric;
using Jianxia2.Shared;
using Jianxia2.MobileWorldRegions;
using Jianxia2.GS;
using Jianxia2.Server.GS.Maps;
using System.Buffers.Binary;
int checks=0;void Check(bool b){checks++;if(!b)throw new Exception("check "+checks);}
var root=Path.GetFullPath(args[0]);var pakBytes=File.ReadAllBytes(Path.Combine(root,"maps_s.pak"));var pak=new Recovered_KapkArchive(pakBytes);
var map=MobileMapDefinition.Resolve(25,true);var navigation=MetricNavigation.Load(Path.Combine(root,map.NavigationRelativePath),map);
using var worlds=New_MobileWorldRegionSet.Load(pak.Read("\\maps\\map_list.ini"u8),"[WorldList]\nWorld_100=1\n"u8.ToArray(),1,[1],[new(navigation,pak.Read(Convert.FromHexString("5c6d6170735cbdadc4cfc7f85cc8aad6dd2e776f72")))]);
var world=worlds.FindBySourceMapId(100)!;var reader=new MissileWorldStaticReader(world,pakBytes,"97cc93524607372b46f6dfa5186ec38905714bb6a932f5e47864aeeeb87e3585");
var actual=world.Regions.Single(r=>r.Coordinate.X==90&&r.Coordinate.Y==85);Check(actual.RegionArrayIndex==14);Check(world.Regions.Count==540);
var section=Recovered_MapInputs.ParseRegion(pak.Read(world.Descriptor.GetRegionPath(actual.Coordinate))).CopySectionBytes(0);
for(int x=0;x<16;x++)for(int y=0;y<32;y++)
{
 Check(reader.ReadRawCell(world.WorldIndex,actual.RegionArrayIndex,x,y)==BinaryPrimitives.ReadUInt32LittleEndian(section.AsSpan((x*32+y)*4,4)));
 var o=reader.ObserveWithoutOverlays(world.WorldIndex,new(actual.RegionArrayIndex,x,y));Check(o.Overlay1570==null&&o.Overlay1170==null);
}
int missing=0;foreach(var r in world.Regions)if(!pak.TryFind(world.Descriptor.GetRegionPath(r.Coordinate),out _)){Check(reader.ReadRawCell(world.WorldIndex,r.RegionArrayIndex,0,0)==null);missing++;break;}
Check(missing==1);bool rejected=false;try{reader.ReadRawCell(world.WorldIndex+1,14,0,0);}catch(InvalidOperationException){rejected=true;}Check(rejected);
worlds.Dispose();rejected=false;try{reader.ReadRawCell(world.WorldIndex,14,0,0);}catch(InvalidOperationException){rejected=true;}Check(rejected);
Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(new{checks,passed=true,realTopologyRegionIndex=14,originalRegionX=90,originalRegionY=85,npcRegistrationAttempted=false,hostArraysWritten=false}));

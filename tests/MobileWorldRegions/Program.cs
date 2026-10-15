using Jianxia2.MobileMetric;
using Jianxia2.Shared;
using Jianxia2.MobileWorldRegions;

int checks=0;
void Check(bool condition) {if(!condition)throw new Exception($"check {checks+1}");checks++;}
void Reject(Action action) {try{action();}catch(Exception e) when(e is InvalidOperationException or InvalidDataException or NotSupportedException or ArgumentException){checks++;return;}throw new Exception("expected rejection");}
string root=args.Length==1?Path.GetFullPath(args[0]):Path.GetFullPath(Path.Combine(AppContext.BaseDirectory,"../../../../../"));
var eastMap=MobileMapDefinition.Resolve(25,true);var westMap=MobileMapDefinition.Resolve(8,true);
var eastNav=MetricNavigation.Load(Path.Combine(root,eastMap.NavigationRelativePath),eastMap);
var westNav=MetricNavigation.Load(Path.Combine(root,westMap.NavigationRelativePath),westMap);
byte[] mapList=Convert.FromBase64String("W0xpc3RdDQoxMDA9va3Ez8f4XMiq1t0NCjEwNT29rcTPx/hcyKrW3biuzvcNCg==");
byte[] eastWor=Convert.FromBase64String("W01BSU5dDQpjb2xvcj0yNTUsMjU1LDI1NSwyNTUNCmV2ZW50Pciq1t0NCnJlY3Q9NzYsODUsMTA1LDEwMg0KdmVyc29uPTANCndpbmRzcGVlZD0wLjEwMDAwMCwwLjAyMDAwMCwwLjAwMDAwMA0KDQo=");
byte[] westWor=Convert.FromBase64String("W01BSU5dDQpjb2xvcj0yNTUsMjU1LDI1NSwyNTUNCmV2ZW50PdW9trfXqrrNxr0NCnJlY3Q9ODUsODcsMTAxLDEwMQ0KdmVyc29uPTANCndpbmRzcGVlZD0wLjEwMDAwMCwwLjAwMDAwMCwwLjAwMDAwMA0KDQo=");
byte[] deployment="[WorldList]\nWorld_105=1\nWorld_100=1\n"u8.ToArray(); // NEW finite deployment, not historic server state.
using var set=New_MobileWorldRegionSet.Load(mapList,deployment,1,[1],[new(eastNav,eastWor),new(westNav,westWor)]);
var east=set.FindBySourceMapId(100)!;var west=set.FindBySourceMapId(105)!;
Check(set.Count==2&&west.WorldIndex==0&&east.WorldIndex==1);
Check(ReferenceEquals(east.Map,eastMap)&&ReferenceEquals(east.Navigation,eastNav));
Check(ReferenceEquals(west.Map,westMap)&&ReferenceEquals(west.Navigation,westNav));
Check(east.Regions.Count==540&&west.Regions.Count==255);
Check(ReferenceEquals(set.ResolveWorldIndex(1),east)&&ReferenceEquals(set.FindBySourceMapId(100),east));
var origin=east.LocateNativePoint(76*512,85*1024)!;
Check(origin.RegionArrayIndex==0&&origin.CellX==0&&origin.CellY==0&&origin.OffsetXQ10==0&&origin.OffsetYQ10==0);
Check(ReferenceEquals(origin.World,east)&&ReferenceEquals(origin.Region,east.Regions[0]));
Check(origin.PackedRegionIdentity==east.Regions[0].PackedRegionIdentity&&origin.PackedRegionIdentity==((85u<<16)|76));
Check(east.Regions[0].OriginX==76*512&&east.Regions[0].OriginY==85*1024);
Check(east.ReadNeighborIndexAt128(east.Regions[0],0)==30&&east.ReadNeighborIndexAt128(east.Regions[0],2)==-1);
Check(east.LocateNativePoint(75*512,85*1024)==null);
Reject(()=>east.ResolveRegion(west.ReadRegionArray(west),0));
Reject(()=>east.ReadNeighborIndexAt128(west.Regions[0],0));
Reject(()=>{_ = east.ReceiverFields;});
var bad=(byte[])eastWor.Clone();bad[0]^=1;
Reject(()=>New_MobileWorldRegionSet.Load(mapList,deployment,1,[1],[new(eastNav,bad),new(westNav,westWor)]));
byte[] wrongList="[List]\n100=wrong\n105=wrong\n"u8.ToArray();
Reject(()=>New_MobileWorldRegionSet.Load(wrongList,deployment,1,[1],[new(eastNav,eastWor),new(westNav,westWor)]));
var oldRegion=east.Regions[0];set.Dispose();
Reject(()=>east.LocateNativePoint(76*512,85*1024));
Reject(()=>{_=oldRegion.RegionArrayIndex;});
Reject(()=>set.ResolveWorldIndex(0));
Console.WriteLine($"PASS {checks} actual navigation/WOR owned-world checks; no Host or AOI send.");

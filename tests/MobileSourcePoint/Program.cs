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
Check(New_MobileSourcePointProjection.ScriptIntegerToNative(1594,3198)==(51008,102336));
Check(New_MobileSourcePointProjection.ScriptIntegerToNative(-1,int.MaxValue)==(-32,-32));
Check(east.LocateNativePoint(1447,2800)==null);
Check(west.LocateNativePoint(1000<<5,1000<<5)==null);
var eastAnchor=new MetricPoint(eastMap.BusinessAnchorX,eastMap.BusinessAnchorZ);
var eastProjection=new New_MobileSourcePointProjection(east,eastAnchor,1607,2970,"NEW-test-existing-east-affine");
var es=eastProjection.Classify(eastNav,eastAnchor)!;
Check(es.ClassifiedNativeX==51424&&es.ClassifiedNativeY==95040);
Check(ReferenceEquals(es.Location.World,east)&&ReferenceEquals(es.Location.Region,east.Regions[es.Location.RegionArrayIndex]));
var sourceArrival=MobileWalkPortal.ForMap(25);
var westAnchor=new MetricPoint(sourceArrival.TargetX,sourceArrival.TargetZ);
// Explicit test pairing; no claim these separate versions share an original entry.
var westProjection=new New_MobileSourcePointProjection(west,westAnchor,1594,3198,"NEW-test-selected-west-anchor-pair");
var ws=westProjection.Classify(westNav,westAnchor)!;
Check(ws.ClassifiedNativeX==51008&&ws.ClassifiedNativeY==102336);
Check(ws.Location.RegionArrayIndex==218&&ws.Location.CellX==10&&ws.Location.CellY==30);
Check(ReferenceEquals(ws.Location.World,west)&&ReferenceEquals(ws.Location.Region,west.Regions[218]));
var spawn=new MetricPoint(westMap.SpawnX,westMap.SpawnZ);
var ss=westProjection.Classify(westNav,spawn)!;
Check(ss!=null&&ss.Metric==spawn&&ss.ClassifiedNativeX!=32000);
Check(MetricProjection.TryBusinessMirror(spawn,westMap,out var before)&&before.ScriptX==1000&&before.ScriptY==1000);
Check(westProjection.Classify(westNav,new(double.NaN,0))==null);
Check(westProjection.Classify(westNav,new(9999,9999))==null);
Reject(()=>westProjection.Classify(eastNav,westAnchor));
Reject(()=>new New_MobileSourcePointProjection(west,westAnchor,1000,1000,"NEW-invalid-outside"));
Reject(()=>new New_MobileSourcePointProjection(west,westAnchor,1594,3198,""));
Reject(()=>new New_MobileSourcePointProjection(west,new(9999,9999),1594,3198,"NEW-invalid-nav"));
// A valid anchor near the WOR edge must reject shifted points outside, never clamp.
var edge=new New_MobileSourcePointProjection(west,spawn,1631,2784,"NEW-test-edge");
Check(edge.Classify(westNav,westAnchor)==null);
Reject(()=>{_=west.ReceiverFields;});
var finiteEast=New_MobileSourcePointProjection.CreateFiniteNewPolicy(east);
var finiteWest=New_MobileSourcePointProjection.CreateFiniteNewPolicy(west);
Check(finiteEast.MetricAnchor==eastAnchor&&finiteEast.AnchorNativeX==51424&&finiteEast.AnchorNativeY==95040);
Check(finiteWest.MetricAnchor==westAnchor&&finiteWest.AnchorNativeX==51008&&finiteWest.AnchorNativeY==102336);
Check(finiteWest.MetricAnchor!=spawn);
Check(finiteWest.Classify(westNav,westAnchor)!.Location.RegionArrayIndex==218);
set.Dispose();
Reject(()=>westProjection.Classify(westNav,westAnchor));
Reject(()=>new New_MobileSourcePointProjection(west,westAnchor,1594,3198,"NEW-retired"));
Console.WriteLine($"PASS {checks} source point/real navigation/WOR checks; no Host mutation or AOI.");

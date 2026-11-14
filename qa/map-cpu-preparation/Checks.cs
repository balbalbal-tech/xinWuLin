using System.Text.Json;
using Jianxia2.Client.World;
void Check(bool b){if(!b)throw new Exception("cpu_preparation_assertion");}
string ground="""{"schemaVersion":1,"mask":270532609,"queriesHitTriggers":true,"queriesHitBackfaces":false,"shapes":[]}""";
string nav="""{"kind":"unity-native-navmesh-v16","vertices":[0,0,4,0,4,4,0,4],"polygons":[{"vertices":[0,1,2,3]}],"portals":[],"spawn":[2,2],"bounds":[0,0,4,4],"indices":[0,1,2,0,2,3]}""";
NewMapCpuPreparation prepared;
using(var g=JsonDocument.Parse(ground))using(var n=JsonDocument.Parse(nav))prepared=NewMapCpuPreparation.Prepare(g.RootElement,n.RootElement);
Check(prepared.Navigation.IsNative&&prepared.Navigation.Contains(2,2));
Check(prepared.Ground.ShapeCount==0&&prepared.Ground.SurfaceCount==0);
Check(prepared.SpawnX==2&&prepared.SpawnZ==2&&prepared.Bounds!.SequenceEqual(new float[]{0,0,4,4}));
Check(prepared.Vertices.SequenceEqual(new float[]{0,0,4,0,4,4,0,4})&&prepared.Indices.SequenceEqual(new[]{0,1,2,0,2,3}));
using(var g=JsonDocument.Parse(ground))using(var n=JsonDocument.Parse(nav.Replace("[0,0,4,4]","[]")))Check(NewMapCpuPreparation.Prepare(g.RootElement,n.RootElement).Bounds is null);
using(var g=JsonDocument.Parse(ground.Replace("270532609","0")))using(var n=JsonDocument.Parse("{}")){try{NewMapCpuPreparation.Prepare(g.RootElement,n.RootElement);throw new Exception("expected ground first");}catch(InvalidDataException e){Check(e.Message=="ground_source_query_policy");}}
using(var g=JsonDocument.Parse(ground))using(var n=JsonDocument.Parse(nav.Replace("unity-native-navmesh-v16","triangles"))){try{NewMapCpuPreparation.Prepare(g.RootElement,n.RootElement);throw new Exception("expected native required");}catch(InvalidDataException e){Check(e.Message=="Expected native navigation sidecar");}}
Console.WriteLine("7 pure CPU preparation checks passed; constructed data, not source bundle validation");

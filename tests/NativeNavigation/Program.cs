using System.Diagnostics;
using System.Text.Json;
using Jianxia2.Shared;
int checks=0;
void Check(bool ok,string name){checks++;if(!ok)throw new Exception(name);}
NavigationMesh Parse(string json){using var doc=JsonDocument.Parse(json);return NavigationMesh.FromJson(doc.RootElement);}
var disconnected=Parse("""{"vertices":[0,0,1,0,1,1,0,1,1.01,0,2,0,2,1,1.01,1],"indices":[0,1,2,0,2,3,4,5,6,4,6,7]}""");
Check(disconnected.Contains(.5f,.5f),"inside");Check(!disconnected.Contains(1.005f,.5f),"hole");
Check(!disconnected.ContainsSegment(new(.5f,0,.5f),new(1.5f,0,.5f)),"swept hole");Check(disconnected.FindPath(new(.5f,0,.5f),new(1.5f,0,.5f))==null,"disconnected");
Check(!disconnected.Contains(float.NaN,0),"nonfinite contains");Check(disconnected.FindPath(new(),new(float.PositiveInfinity,0,0))==null,"nonfinite path");
Check(disconnected.Closest(new(.5f,7,.5f))==new Vec3(.5f,7,.5f),"closest retains interior and Y");
var longGap=Parse("""{"vertices":[0,0,50000,0,50000,1,0,1,50000.01,0,100000,0,100000,1,50000.01,1],"indices":[0,1,2,0,2,3,4,5,6,4,6,7]}""");
Check(!longGap.ContainsSegment(new(1,0,.5f),new(99999,0,.5f)),"long ray must not scale tolerance over thin hole");
Check(!disconnected.Contains(float.MaxValue,0),"oversized finite point rejected");
Check(!disconnected.ContainsSegment(new(-float.MaxValue,0,0),new(float.MaxValue,0,0)),"oversized finite segment rejected");

var corridor=Parse("""{"vertices":[-1,-1,5,-1,5,1,-1,1,3,1,3,5,5,5],"indices":[0,1,2,0,2,4,0,4,3,4,2,6,4,6,5]}""");
var route=corridor.FindPath(new(0,0,0),new(4,0,4));Check(route is {Count:>1},"forced detour");var anchor=new Vec3();foreach(var p in route!){Check(corridor.ContainsSegment(anchor,p),"every detour segment safe");anchor=p;}
var root=args.Length>0?Path.GetFullPath(args[0]):Path.GetFullPath("client/assets/maps");var timer=Stopwatch.StartNew();int maps=0,total=0,paths=0;
foreach(string file in Directory.EnumerateFiles(root,"navigation.json.gz",SearchOption.AllDirectories).Order())
{
    var nav=NavigationMesh.Load(file);Check(nav.IsNative,"native sidecar");total+=nav.PolygonCount;maps++;
    using var map=JsonDocument.Parse(NavigationMesh.ReadPayload(file));var sp=map.RootElement.GetProperty("navigation").GetProperty("spawn");var spawn=new Vec3(sp[0].GetSingle(),0,sp[1].GetSingle());
    Check(nav.Contains(spawn.X,spawn.Z),"validated native camp walkable "+file);
    var points=nav.SampleSpawnPoints(spawn,5,10,40);Check(points.Count==5,"five reachable spawns "+file);
    foreach(var p in points){var way=nav.FindPath(spawn,p);Check(way is {Count:>0},"reachable native spawn");var a=spawn;foreach(var b in way!){Check(nav.ContainsSegment(a,b),"native swept path");a=b;}paths++;}
    Console.WriteLine($"PASS {Path.GetFileName(Path.GetDirectoryName(file))} polygons={nav.PolygonCount} spawn=({spawn.X},{spawn.Z})");
}
Check(maps==29,"all supported maps");Check(total==73287,"all native source polygons");Console.WriteLine($"PASS {maps} maps / {total} native polygons / {paths} source paths / {checks} assertions in {timer.Elapsed.TotalSeconds:F2}s");

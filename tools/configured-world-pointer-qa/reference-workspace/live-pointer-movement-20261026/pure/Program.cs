using System.Text.Json;
using System.Security.Cryptography;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
using Jianxia2.BusinessHost.ConfiguredWorld;
var root=Path.GetFullPath(args[0]);
string cfg=Path.Combine(root,"semantic-integration-20261025/src/config/configured-world/maps.v1.json"), assets=Path.Combine(root,"configured-world-client-build-20261026/assets/maps");
var catalog=NewConfiguredWorldCatalog.Load(cfg,assets);
var json=new JsonSerializerOptions(JsonSerializerDefaults.Web){WriteIndented=true};
static double Distance(P a,P b)=>Math.Sqrt((a.X-b.X)*(a.X-b.X)+(a.Z-b.Z)*(a.Z-b.Z));
static string Sha(string p)=>Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(p))).ToLowerInvariant();
List<P>? Route(uint id,P a,P b){var q=catalog.FindPath(id,a.X,a.Z,b.X,b.Z);return q?.Select(v=>new P(v.X,v.Z)).ToList();}
static double Length(P a,IEnumerable<P> points){double l=0;foreach(var b in points){l+=Distance(a,b);a=b;}return l;}
static List<P> Steps(P a,IEnumerable<P> points){var result=new List<P>();foreach(var b in points){var d=Distance(a,b);int n=(int)Math.Ceiling(d/1.75);for(int i=1;i<=n;i++)result.Add(new(a.X+(b.X-a.X)*i/n,a.Z+(b.Z-a.Z)*i/n));a=b;}return result;}
if(args.Length>1&&args[1]=="verify"){
 var trace=JsonDocument.Parse(File.ReadAllText(args[2])); var errors=new List<object>();int samples=0,authoritative=0,acceptedRoutes=0,renderSegments=0;P? currentPoint=null;uint currentMap=0;long currentEpoch=0,currentRevision=0;List<P>? pendingRoute=null,activeRoute=null;P? routeStart=null,pendingStart=null;double lastProgress=0;
 foreach(var line in File.ReadLines(args[3])){
  var row=JsonDocument.Parse(line).RootElement;string? direction=row.GetProperty("direction").GetString();int op=row.GetProperty("opcode").GetInt32();var payload=row.GetProperty("payload");
  if(direction=="c2s"&&op==63002&&currentPoint is not null){pendingStart=currentPoint;pendingRoute=Route(currentMap,currentPoint,new(payload.GetProperty("targetX").GetDouble(),payload.GetProperty("targetZ").GetDouble()));continue;}
  if(direction=="s2c"&&op==63005){pendingRoute=null;pendingStart=null;continue;}
  if(direction!="s2c"||(op!=63003&&op!=63001))continue;
  var p=payload.GetProperty("position");uint id=p.GetProperty("clientMapId").GetUInt32();var point=new P(p.GetProperty("x").GetDouble(),p.GetProperty("z").GetDouble());long epoch=p.GetProperty("mapEpoch").GetInt64(),revision=p.GetProperty("revision").GetInt64();authoritative++;
  if(!catalog.Contains(id,point.X,point.Z))errors.Add(new{type="authoritative_outside_navigation",id,epoch,point});
  if(epoch!=currentEpoch||id!=currentMap){activeRoute=null;pendingRoute=null;routeStart=null;lastProgress=0;}
  else if(revision>currentRevision&&pendingRoute is not null){activeRoute=pendingRoute;routeStart=pendingStart;pendingRoute=null;lastProgress=0;acceptedRoutes++;}
  if(activeRoute is not null&&routeStart is not null){
   double closest=double.PositiveInfinity,progress=0,cumulative=0;P a=routeStart;
   foreach(var b in activeRoute){double dx=b.X-a.X,dz=b.Z-a.Z,len=Distance(a,b),u=len<1e-9?0:Math.Clamp(((point.X-a.X)*dx+(point.Z-a.Z)*dz)/(len*len),0,1);var foot=new P(a.X+dx*u,a.Z+dz*u);double d=Distance(point,foot);if(d<closest){closest=d;progress=cumulative+len*u;}cumulative+=len;a=b;}
   if(closest>.002||progress+.002<lastProgress)errors.Add(new{type="authoritative_pose_not_on_ordered_accepted_native_route",id,epoch,point,closest,progress,lastProgress});lastProgress=Math.Max(lastProgress,progress);
  }
  currentPoint=point;currentMap=id;currentEpoch=epoch;currentRevision=revision;
 }
 P? lastHero=null;long lastInstance=0;uint lastMap=0;
 foreach(var s in trace.RootElement.GetProperty("samples").EnumerateArray()){
  uint id=s.GetProperty("mapId").GetUInt32();var p=s.GetProperty("hero");var point=new P(p[0].GetDouble(),-p[2].GetDouble());long instance=s.GetProperty("heroInstanceId").GetInt64();samples++;
  if(!catalog.Contains(id,point.X,point.Z))errors.Add(new{type="rendered_hero_outside_navigation",id,point,t=s.GetProperty("t").GetInt64()});
  if(lastHero is not null&&lastMap==id&&lastInstance==instance){renderSegments++;if(!catalog.ContainsSegment(id,lastHero.X,lastHero.Z,point.X,point.Z))errors.Add(new{type="rendered_hero_segment_crosses_navigation_boundary",id,from=lastHero,to=point,t=s.GetProperty("t").GetInt64()});}
  lastHero=point;lastMap=id;lastInstance=instance;
 }
 if(authoritative==0||samples==0||acceptedRoutes==0)errors.Add(new{type="missing_runtime_evidence"});
 var result=new{status=errors.Count==0?"PASS":"FAIL",scope="Exact pinned native NavigationMesh point/segment checks; each server pose on ordered reconstructed accepted native route; rendered hero X/-Z points and same-instance consecutive segments",authoritativeSamples=authoritative,acceptedRoutes,renderedSamples=samples,renderSegments,errors=errors.Take(1000),errorCount=errors.Count,gpuPixelsVerified=false};Console.WriteLine(JsonSerializer.Serialize(result,json));Environment.Exit(errors.Count==0?0:1);
}
var maps=new List<object>();
foreach(uint id in new uint[]{25,8,35}){
 var m=catalog.RequirePlayable(id);var spawn=new P(m.EntryX!.Value,m.EntryZ!.Value);var entry=new P(spawn.X+2.15,spawn.Z);if(!catalog.ContainsSegment(id,spawn.X,spawn.Z,entry.X,entry.Z))throw new Exception("anchor_not_legal");var nearby=new List<P>();
 for(int i=0;i<24;i++){double a=i*Math.PI/12;var p=new P(entry.X+1.4*Math.Cos(a),entry.Z+1.4*Math.Sin(a));if(Distance(spawn,p)>1.4&&catalog.ContainsSegment(id,entry.X,entry.Z,p.X,p.Z)&&Route(id,entry,p) is not null)nearby.Add(p);}
 if(nearby.Count<3)throw new Exception("insufficient_legal_click_targets:"+id);
 object? boundary=null;double best=double.PositiveInfinity;
 for(int i=0;i<48;i++){double a=i*Math.PI/24;P prior=entry;for(int j=1;j<=120;j++){var p=new P(entry.X+j*.2*Math.Cos(a),entry.Z+j*.2*Math.Sin(a));if(!catalog.Contains(id,p.X,p.Z)){
  var approach=new P(prior.X-.6*Math.Cos(a),prior.Z-.6*Math.Sin(a));var outside=new P(p.X+.35*Math.Cos(a),p.Z+.35*Math.Sin(a));var route=Route(id,entry,approach);
  if(route is not null&&!catalog.Contains(id,outside.X,outside.Z)&&Length(entry,route)<best&&Length(entry,route)<45){best=Length(entry,route);boundary=new{approach,outside,approachPath=route,approachClicks=Steps(entry,route),returnClicks=Steps(approach,Route(id,approach,entry)!),pathLength=best,outsideContains=false,outsideFindPathIsNull=Route(id,approach,outside)is null};}break;
 }prior=p;}}
 if(boundary is null)throw new Exception("no_bounded_boundary:"+id);
 // Search local source polygon centres, not invented obstacle coordinates.
 using var doc=JsonDocument.Parse(NavigationMesh.ReadPayload(Path.Combine(assets,m.ResourceName,"navigation.json.gz")));var nav=doc.RootElement.GetProperty("navigation");var vertices=nav.GetProperty("vertices");var centers=new List<P>();
 foreach(var poly in nav.GetProperty("polygons").EnumerateArray()){var ix=poly.GetProperty("vertices").EnumerateArray().Select(x=>x.GetInt32()).ToArray();var c=new P(ix.Average(x=>vertices[x*2].GetDouble()),ix.Average(x=>vertices[x*2+1].GetDouble()));if(Distance(entry,c)<18)centers.Add(c);}
 centers=centers.OrderBy(p=>Distance(p,entry)).Take(180).ToList();object? detour=null;int queried=0;
 foreach(var a in centers){if(detour is not null)break;var toA=Route(id,entry,a);if(toA is null||Length(entry,toA)>35)continue;foreach(var b in centers){if(queried++>24000)break;if(Distance(a,b) is <.8 or >2.4||catalog.ContainsSegment(id,a.X,a.Z,b.X,b.Z))continue;var route=Route(id,a,b);if(route is null||Length(a,route)>12)continue;detour=new{start=a,target=b,approachClicks=Steps(entry,toA),returnClicks=Steps(b,Route(id,b,entry)!),route,directSegmentWalkable=false,pathLength=Length(a,route)};break;}}
 maps.Add(new{mapId=id,name=m.DisplayName,spawn,anchor=entry,nearbyTargets=nearby,boundary,detour,nativePolygonCount=nav.GetProperty("polygons").GetArrayLength(),navigationSha256=m.NavigationSha256,cameraSize=JsonDocument.Parse(File.ReadAllText(Path.Combine(assets,m.ResourceName,"map.json"))).RootElement.GetProperty("camera").GetProperty("size").GetDouble(),detourSearchPairs=queried});
}
var plan=new{version=1,scope="NEW configured world actual pointer pipeline; navigation-derived bounded QA coordinates, not gameplay changes",route=new[]{25,8,35},configSha256=Sha(cfg),sharedDllSha256=Sha(Path.Combine(root,"configured-world-client-build-20261026/.godot/mono/temp/bin/Debug/Jianxia2.Shared.dll")),hostDllSha256=Sha(Path.Combine(root,"semantic-integration-20261025/src/server-business/Online/bin/Release/net8.0/Jianxia2.BusinessHost.dll")),clientDllSha256=Sha(Path.Combine(root,"configured-world-client-build-20261026/.godot/mono/temp/bin/Debug/Jianxia2.Client.dll")),arrivalTolerance=.045,renderArrivalTolerance=.06,mouseProjectionTolerance=.002,maps};
File.WriteAllText(Path.Combine(root,"live-pointer-movement-20261026/qa/plan.json"),JsonSerializer.Serialize(plan,json)+"\n");Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",maps=maps.Count,plan="qa/plan.json",engineStarted=false,listenersStarted=false},json));
record P(double X,double Z);

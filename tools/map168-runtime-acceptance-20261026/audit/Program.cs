using System.Text.Json;
using System.Security.Cryptography;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
using Jianxia2.BusinessHost.ConfiguredWorld;

var root=Path.GetFullPath(args[0]);var mode=args.Length>1?args[1]:"generate";
string task=Path.Combine(root,"map168-runtime-acceptance-20261026"),integration=Path.Combine(root,"experimental-road-profile-integration-20261026");
string cfg=Path.Combine(integration,"overlay/tests/ExperimentalRoadProfile/data/maps.NEW168.integration-test.json");
string originalCfg=Path.Combine(root,"semantic-integration-20261025/src/config/configured-world/maps.v1.json");
string assets=Path.Combine(root,"configured-world-client-build-20261026/assets/maps");
string roadFile=Path.Combine(integration,"overlay/docs/experimental-road-profile/NEW-navigation168.json");
byte[] roadBytes=File.ReadAllBytes(roadFile);
byte[] ReadNative(NewConfiguredMap m)=>File.ReadAllBytes(Path.Combine(assets,m.ResourceName,"navigation.json.gz"));
var catalog=NewConfiguredWorldCatalog.Compile(File.ReadAllBytes(cfg),ReadNative,_=>roadBytes,NewConfiguredWorldNavigationUse.IsolatedMap168PointRoadTest);
var original=NewConfiguredWorldCatalog.Compile(File.ReadAllBytes(originalCfg),ReadNative);
var road=catalog.ExperimentalNavigationForEvaluation(168)??throw new Exception("missing_actual_road_adapter");
var json=new JsonSerializerOptions(JsonSerializerDefaults.Web){WriteIndented=true};
string Sha(string p)=>Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(p))).ToLowerInvariant();
double Dist(P a,P b)=>Math.Sqrt((a.X-b.X)*(a.X-b.X)+(a.Z-b.Z)*(a.Z-b.Z));
List<P>? Route(uint id,P a,P b)=>catalog.FindAuthoritativePath(id,a.X,a.Z,b.X,b.Z)?.Select(p=>new P(p.X,p.Z)).ToList();
double Length(P start,IEnumerable<P> points){double n=0;foreach(var p in points){n+=Dist(start,p);start=p;}return n;}
List<P> Steps(P start,IEnumerable<P> points){var result=new List<P>();foreach(var p in points){int n=Math.Max(1,(int)Math.Ceiling(Dist(start,p)/1.25));for(int i=1;i<=n;i++)result.Add(new(start.X+(p.X-start.X)*i/n,start.Z+(p.Z-start.Z)*i/n));start=p;}return result;}
var nativeEvidence=new List<object>();
if(original.NativeNavigationCount!=29||catalog.NativeNavigationCount!=29||catalog.PlayableMaps.Count!=30)throw new Exception("29_native_plus_one_explicit_168_required");
foreach(var m in original.PlayableMaps){var row=catalog.RequirePlayable(m.ClientMapId);var oldStatus=original.NavigationStatus(m.ClientMapId);var status=catalog.NavigationStatus(m.ClientMapId);
 if(!status.OriginalNativeNavigation||status.Kind!=oldStatus.Kind||row.NavigationSha256!=m.NavigationSha256||row.EntryX!=m.EntryX||row.EntryZ!=m.EntryZ)throw new Exception("native_map_changed:"+m.ClientMapId);
 nativeEvidence.Add(new{m.ClientMapId,m.ResourceName,m.NavigationSha256,status.Kind,status.OriginalNativeNavigation,entryEqual=true});}
using var geometryDoc=JsonDocument.Parse(roadBytes);var geometry=geometryDoc.RootElement.GetProperty("geometry");var vv=geometry.GetProperty("verticesUnityXYZ");var ix=geometry.GetProperty("triangleIndices").EnumerateArray().Select(x=>x.GetInt32()).ToArray();
var vertices=Enumerable.Range(0,vv.GetArrayLength()/3).Select(i=>new P(vv[i*3].GetDouble(),vv[i*3+2].GetDouble())).ToArray();
var centers=Enumerable.Range(0,ix.Length/3).Select(i=>new P((vertices[ix[i*3]].X+vertices[ix[i*3+1]].X+vertices[ix[i*3+2]].X)/3,(vertices[ix[i*3]].Z+vertices[ix[i*3+1]].Z+vertices[ix[i*3+2]].Z)/3)).ToArray();
double SegmentDistance(P p,P a,P b){double dx=b.X-a.X,dz=b.Z-a.Z,d=dx*dx+dz*dz,u=d<1e-30?0:Math.Clamp(((p.X-a.X)*dx+(p.Z-a.Z)*dz)/d,0,1);return Dist(p,new(a.X+u*dx,a.Z+u*dz));}
double RoadDistance(P p){if(road.Contains(p.X,p.Z))return 0;double d=double.PositiveInfinity;for(int i=0;i<ix.Length;i+=3)for(int j=0;j<3;j++)d=Math.Min(d,SegmentDistance(p,vertices[ix[i+j]],vertices[ix[i+(j+1)%3]]));return d;}
double FloatAllowance(P p)=>Math.Max(1e-7,2*Math.Max(Math.Abs((double)MathF.BitIncrement((float)p.X)-(float)p.X),Math.Abs((double)MathF.BitIncrement((float)p.Z)-(float)p.Z)));
bool RenderSegmentRepresentable(P from,P to,out double firstGap){
 double allowance=Math.Max(FloatAllowance(from),FloatAllowance(to));var intervals=new List<(double Lo,double Hi)>();
 double Cross(P a,P b,P p)=>(b.X-a.X)*(p.Z-a.Z)-(b.Z-a.Z)*(p.X-a.X);
 for(int i=0;i<ix.Length;i+=3){double lo=0,hi=1;bool valid=true;
  for(int j=0;j<3;j++){var a=vertices[ix[i+j]];var b=vertices[ix[i+(j+1)%3]];double start=Cross(a,b,from)-allowance*Dist(a,b),delta=Cross(a,b,to)-Cross(a,b,from);
   if(Math.Abs(delta)<1e-20){if(start>0){valid=false;break;}}
   else{double t=-start/delta;if(delta>0)hi=Math.Min(hi,t);else lo=Math.Max(lo,t);if(lo>hi){valid=false;break;}}
  }if(valid&&hi>=0&&lo<=1)intervals.Add((Math.Max(0,lo),Math.Min(1,hi)));
 }
 double covered=0;foreach(var interval in intervals.OrderBy(v=>v.Lo)){if(interval.Lo>covered+1e-10){firstGap=covered;return false;}covered=Math.Max(covered,interval.Hi);if(covered>=1-1e-10){firstGap=1;return true;}}
 firstGap=covered;return false;
}

if(mode=="audit"){
 var errors=new List<object>();var representational=new List<object>();int serverCount=0,renderCount=0,acceptedRoutes=0,renderSegments=0;P? current=null,pendingStart=null,routeStart=null;List<P>? pending=null,active=null;uint map=0;long epoch=0,revision=0;double lastProgress=0;
 foreach(string line in File.ReadLines(args[3])){
  var row=JsonDocument.Parse(line).RootElement;string? direction=row.GetProperty("direction").GetString();int opcode=row.GetProperty("opcode").GetInt32();var payload=row.GetProperty("payload");
  if(direction=="c2s"&&opcode==63002&&current is not null){pendingStart=current;pending=Route(map,current,new(payload.GetProperty("targetX").GetDouble(),payload.GetProperty("targetZ").GetDouble()));continue;}
  if(direction=="s2c"&&opcode==63005){pending=null;pendingStart=null;continue;}
  if(direction!="s2c"||opcode is not(63001 or 63003))continue;
  var pos=payload.GetProperty("position");uint nextMap=pos.GetProperty("clientMapId").GetUInt32();long nextEpoch=pos.GetProperty("mapEpoch").GetInt64(),nextRevision=pos.GetProperty("revision").GetInt64();var point=new P(pos.GetProperty("x").GetDouble(),pos.GetProperty("z").GetDouble());serverCount++;
  if(!catalog.Contains(nextMap,point.X,point.Z))errors.Add(new{type="authoritative_double_outside",nextMap,point});
  if(nextMap!=map||nextEpoch!=epoch){active=null;pending=null;routeStart=null;lastProgress=0;}
  else if(nextRevision>revision&&pending is not null){active=pending;routeStart=pendingStart;pending=null;lastProgress=0;acceptedRoutes++;}
  if(active is not null&&routeStart is not null){double best=double.PositiveInfinity,progress=0,total=0;P a=routeStart;foreach(var b in active){double len=Dist(a,b),dx=b.X-a.X,dz=b.Z-a.Z,u=len<1e-12?0:Math.Clamp(((point.X-a.X)*dx+(point.Z-a.Z)*dz)/(len*len),0,1);double d=Dist(point,new(a.X+u*dx,a.Z+u*dz));if(d<best){best=d;progress=total+u*len;}total+=len;a=b;}
   if(best>.002||progress+.002<lastProgress)errors.Add(new{type="authoritative_not_ordered_accepted_route",nextMap,point,best,progress,lastProgress});lastProgress=Math.Max(lastProgress,progress);}
  current=point;map=nextMap;epoch=nextEpoch;revision=nextRevision;
 }
 using var trace=JsonDocument.Parse(File.ReadAllBytes(args[2]));P? last=null;uint lastMap=0;long lastInstance=0,lastFrame=-1;
 foreach(var sample in trace.RootElement.GetProperty("samples").EnumerateArray()){
  uint id=sample.GetProperty("mapId").GetUInt32();var xyz=sample.GetProperty("hero");var point=new P(xyz[0].GetDouble(),-xyz[2].GetDouble());long instance=sample.GetProperty("heroInstanceId").GetInt64(),frame=sample.GetProperty("frame").GetInt64();renderCount++;
  if(id==168){double d=RoadDistance(point),allowance=FloatAllowance(point);if(d>allowance)errors.Add(new{type="render_road_distance_beyond_float_representation",point,d,allowance});else if(d>0)representational.Add(new{point,d,allowance});
   if(Math.Abs(xyz[1].GetDouble()-.29)>.0001)errors.Add(new{type="render_height_mismatch",actual=xyz[1].GetDouble(),expected=.29});
  }else if(!catalog.Contains(id,point.X,point.Z))errors.Add(new{type="render_native_outside",id,point});
  if(last is not null&&lastMap==id&&lastInstance==instance){renderSegments++;
   if(frame!=lastFrame+1)errors.Add(new{type="render_frame_sampling_gap",id,lastFrame,frame});
   if(id==168&&!catalog.ContainsSegment(id,last.X,last.Z,point.X,point.Z)){
    // Exact interval union over the pinned original triangles, offset by only
    // two float-display ULPs. No sampled gaps and no authority-policy relaxation.
    if(!RenderSegmentRepresentable(last,point,out double gap))errors.Add(new{type="render_lerp_chord_cuts_road",from=last,to=point,firstUncoveredParameter=gap});
   }else if(id!=168&&!catalog.ContainsSegment(id,last.X,last.Z,point.X,point.Z))errors.Add(new{type="render_native_chord_outside",id,from=last,to=point});
  }last=point;lastMap=id;lastInstance=instance;lastFrame=frame;
 }
 if(serverCount==0||renderCount==0||acceptedRoutes==0)errors.Add(new{type="runtime_evidence_missing"});
 Console.WriteLine(JsonSerializer.Serialize(new{status=errors.Count==0?"PASS":"FAIL",serverStrictRoadCheck=true,renderFloatRepresentationAllowanceOnly=true,renderChordCheck="analytic_original_triangle_interval_union_with_two_display_ULPs",navigationRulesRelaxed=false,serverCount,renderCount,acceptedRoutes,renderSegments,representationalBoundarySamples=representational.Count,representationalExamples=representational.Take(10),errors=errors.Take(1000),errorCount=errors.Count},json));return errors.Count==0?0:1;
}
if(mode!="generate")throw new Exception("expected generate or audit");
var entry=catalog.Entry(168);var spawn=new P(entry.X,entry.Z);var anchor=new P(spawn.X+2.15,spawn.Z);
if(!catalog.ContainsSegment(168,spawn.X,spawn.Z,anchor.X,anchor.Z))throw new Exception("map168_anchor_not_legal");
var nearby=new List<P>();for(int i=0;i<24;i++){double a=i*Math.PI/12;var p=new P(anchor.X+1.2*Math.Cos(a),anchor.Z+1.2*Math.Sin(a));if(Dist(spawn,p)>1.5&&catalog.ContainsSegment(168,anchor.X,anchor.Z,p.X,p.Z))nearby.Add(p);}
if(nearby.Count<3)throw new Exception("nearby_click_targets_missing");
object? boundary=null;double bestBoundary=double.PositiveInfinity;
for(int i=0;i<64;i++){double a=i*Math.PI/32;P before=anchor;for(int k=1;k<=160;k++){var p=new P(anchor.X+k*.2*Math.Cos(a),anchor.Z+k*.2*Math.Sin(a));if(!catalog.Contains(168,p.X,p.Z)){
 var approach=new P(before.X-.6*Math.Cos(a),before.Z-.6*Math.Sin(a));var outside=new P(p.X+.35*Math.Cos(a),p.Z+.35*Math.Sin(a));var route=Route(168,anchor,approach);var back=Route(168,approach,anchor);
 if(route is not null&&back is not null&&!catalog.Contains(168,outside.X,outside.Z)&&Route(168,approach,outside)is null&&Length(anchor,route)<bestBoundary){bestBoundary=Length(anchor,route);boundary=new{approach,outside,approachClicks=Steps(anchor,route),returnClicks=Steps(approach,back),pathLength=bestBoundary,outsideContains=false,outsideFindPathIsNull=true};}break;
 }before=p;}}
object? detour=null;double bestDetour=double.PositiveInfinity;int pairs=0;
var points=centers.OrderBy(p=>Dist(anchor,p)).ToArray();
foreach(var a in points){var approach=Route(168,anchor,a);if(approach is null||Length(anchor,approach)>35)continue;foreach(var b in points){pairs++;if(Dist(a,b)is <.8 or >2.4||catalog.ContainsSegment(168,a.X,a.Z,b.X,b.Z))continue;var route=Route(168,a,b);var back=Route(168,b,anchor);if(route is null||back is null||Length(a,route)>12)continue;double score=Length(anchor,approach)+Length(a,route)+Length(b,back);if(score>=bestDetour)continue;bestDetour=score;detour=new{start=a,target=b,approachClicks=Steps(anchor,approach),returnClicks=Steps(b,back),route,directSegmentWalkable=false,pathLength=Length(a,route),combinedPathLength=score};}}
if(boundary is null||detour is null)throw new Exception("real_road_boundary_or_detour_missing");
var map25=catalog.RequirePlayable(25);var nativeSpawn=new P(map25.EntryX!.Value,map25.EntryZ!.Value);var nativeAnchor=new P(nativeSpawn.X+2.15,nativeSpawn.Z);
if(!catalog.ContainsSegment(25,nativeSpawn.X,nativeSpawn.Z,nativeAnchor.X,nativeAnchor.Z))throw new Exception("native25_anchor");
string mapDir=Path.Combine(root,"map168-render-source-recovery-20261026/overlay/client/assets/maps/10168_yanzhixiaozhu");
using var renderDoc=JsonDocument.Parse(NavigationMesh.ReadPayload(Path.Combine(mapDir,"rendering.json.gz")));using var mapDoc=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(mapDir,"map.json")));
var draws=renderDoc.RootElement.GetProperty("draws");
var plan=new{schema="map168-real-input-acceptance-v1",scope="25->168->25; real mouse pipeline, TCP authority and source-art public scene nodes",navigationUse=NewConfiguredWorldNavigationUseParser.RoadTest,configSha256=Sha(cfg),originalConfigSha256=Sha(originalCfg),candidateSha256=Sha(roadFile),sharedDllSha256=Sha(Path.Combine(integration,"build/shared/bin/Release/net8.0/Jianxia2.Shared.dll")),nativeMapCount=29,nativeMaps=nativeEvidence,
 route=new[]{25,168,25},map25=new{mapId=25,name=map25.DisplayName,spawn=nativeSpawn,anchor=nativeAnchor},map168=new{mapId=168,name=catalog.RequirePlayable(168).DisplayName,spawn,entryY=0,visualYOffset=.29,anchor,nearbyTargets=nearby,boundary,detour,detourSearchPairs=pairs},arrivalTolerance=.045,renderArrivalTolerance=.06,mouseProjectionTolerance=.002,
 render168=new{resourceMapId=10168,drawCount=draws.GetArrayLength(),textureCount=mapDoc.RootElement.GetProperty("textures").EnumerateObject().Count(),drawNames=draws.EnumerateArray().Select((d,i)=>"Source_"+d.GetProperty("id").GetInt64()+"_"+i).ToArray(),mapSha256=Sha(Path.Combine(mapDir,"map.json")),groundSha256=Sha(Path.Combine(mapDir,"ground.json.gz")),renderingSha256=Sha(Path.Combine(mapDir,"rendering.json.gz"))},engineExecuted=false,listenersStarted=false};
File.WriteAllText(Path.Combine(task,"qa/plan.json"),JsonSerializer.Serialize(plan,json)+"\n");
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS_PURE_PLAN_GENERATION_NOT_RUNTIME",nativeMaps=29,testPlayableMaps=30,roadTriangles=ix.Length/3,nearbyTargets=nearby.Count,bestBoundary,bestDetour,detourSearchPairs=pairs,draws=draws.GetArrayLength(),textures=mapDoc.RootElement.GetProperty("textures").EnumerateObject().Count(),engineExecuted=false,listenersStarted=false},json));return 0;
record P(double X,double Z);

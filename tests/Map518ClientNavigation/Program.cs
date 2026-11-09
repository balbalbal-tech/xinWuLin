using System.Text.Json;
using Jianxia2.Shared;
int checks=0,paths=0,segments=0;
void Check(bool ok,string message){checks++;if(!ok)throw new Exception(message);}
string file=args[0];var native=NavigationMesh.Load(file);
using var doc=JsonDocument.Parse(NavigationMesh.ReadPayload(file));var nav=doc.RootElement.GetProperty("navigation");
Check(native.IsNative&&native.PolygonCount==301,"original native 301 polygons");
var spawn=nav.GetProperty("spawn");var start=new Vec3(spawn[0].GetSingle(),0,spawn[1].GetSingle());
Check(native.Contains(start.X,start.Z),"original759 entry inside native nav");
Check(!native.Contains(1,1),"outside point rejected");
Check(native.FindPath(start,new(1,0,1)) is null,"outside path rejected");
Check(native.FindPath(start,new(float.NaN,0,0)) is null,"nonfinite path rejected");
var v=nav.GetProperty("vertices");
foreach(var polygon in nav.GetProperty("polygons").EnumerateArray()){
 var ids=polygon.GetProperty("vertices").EnumerateArray().Select(x=>x.GetInt32()).ToArray();
 var target=new Vec3(ids.Average(i=>v[i*2].GetSingle()),0,ids.Average(i=>v[i*2+1].GetSingle()));
 Check(native.Contains(target.X,target.Z),"source center inside");
 var route=native.FindPath(start,target);Check(route is {Count:>0},"path from original entry");
 Vec3 anchor=start;
 foreach(var p in route!){Check(native.ContainsSegment(anchor,p),"whole segment stays in native nav");anchor=p;segments++;}
 Check(Vec3.Distance(anchor,target)<0.0001f,"exact requested target");paths++;
}
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS_ACTUAL_CLIENT_NAVIGATION_COMPONENT_NOT_OPEN",checks,paths,segments,polygons=native.PolygonCount,sourceTeleportPoint=759,mapOpened=false}));

using System.IO.Compression;
using System.Text.Json;
using Jianxia2.Shared;
using Jianxia2.Client.World;
int checks=0,centers=0,hits=0;
void Check(bool b,string s){checks++;if(!b)throw new Exception(s);}
using var stream=File.OpenRead(args[0]);using var gz=new GZipStream(stream,CompressionMode.Decompress);using var doc=JsonDocument.Parse(gz);
var ground=SourceGroundSampler.FromJson(doc.RootElement);Check(ground.ShapeCount==1,"inactive box excluded");
var shape=doc.RootElement.GetProperty("shapes")[0];var vertices=shape.GetProperty("vertices");var ix=shape.GetProperty("indices");
Check(vertices.GetArrayLength()==405 && ix.GetArrayLength()==399,"original mesh geometry");
Vec3 P(int i)=>new(vertices[i*3].GetSingle(),vertices[i*3+1].GetSingle(),vertices[i*3+2].GetSingle());
for(int i=0;i<ix.GetArrayLength();i+=3){
 var a=P(ix[i].GetInt32());var b=P(ix[i+1].GetInt32());var c=P(ix[i+2].GetInt32());
 double normal=(b.Z-a.Z)*(c.X-a.X)-(b.X-a.X)*(c.Z-a.Z);
 if(normal<=1e-12)continue;
 var center=new Vec3((a.X+b.X+c.X)/3,(a.Y+b.Y+c.Y)/3,(a.Z+b.Z+c.Z)/3);
 Check(ground.TrySampleActorGround(center,out var y),"upward source triangle centroid hit");
 Check(Math.Abs(y-center.Y)<1e-5,"source mesh height unchanged");centers++;
}
Check(centers>0,"nonempty upward mesh");
foreach(var field in new[]{"queriesHitTriggers","queriesHitBackfaces"}){
 var changed=System.Text.Json.Nodes.JsonNode.Parse(doc.RootElement.GetRawText())!;
 changed[field]=field=="queriesHitBackfaces";
 bool rejected=false;try{using var bad=JsonDocument.Parse(changed.ToJsonString());SourceGroundSampler.FromJson(bad.RootElement);}catch(InvalidDataException){rejected=true;}
 Check(rejected,"changed policy rejected: "+field);
}

Check(ground.TrySampleActorGround(new(26.525400161743164f,0,35.26380157470703f),out var entryY),"original759 entry ground");
Check(!ground.TrySampleActorGround(new(-100,0,-100),out _),"outside rejected");
Check(!ground.TryRaycastDown(new(26.5254f,-1,35.2638f),10,SourceGroundSampler.GroundMask,out _),"backface rejected");
Check(!ground.TryRaycastDown(new(26.5254f,1,35.2638f),10,1,out _),"layer0 excludes road28");
using var ns=File.OpenRead(args[1]);using var ng=new GZipStream(ns,CompressionMode.Decompress);using var nd=JsonDocument.Parse(ng);var nav=nd.RootElement.GetProperty("navigation");var nv=nav.GetProperty("vertices");
foreach(var poly in nav.GetProperty("polygons").EnumerateArray()){
 var ids=poly.GetProperty("vertices").EnumerateArray().Select(x=>x.GetInt32()).ToArray();var p=new Vec3(ids.Average(i=>nv[i*2].GetSingle()),0,ids.Average(i=>nv[i*2+1].GetSingle()));
 if(ground.TrySampleActorGround(p,out _))hits++;
}
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS_SOURCE_GROUND_COMPONENT_NOT_OPEN",checks,sourceTriangles=ix.GetArrayLength()/3,upwardCentroids=centers,ground.SurfaceCount,originalEntryGroundY=entryY,navigationCenterGroundHits=hits,navigationCenters=301,mapOpened=false}));

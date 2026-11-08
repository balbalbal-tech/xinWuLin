using Jianxia2.Client.UI;
int checks=0;
void Check(bool ok,string name){if(!ok)throw new Exception("FAIL "+name);checks++;}
var map=new OriginalWorldMapLocalMap(25,25,"fixture",-100,-100,100,100,1000,1000);
var point=new WorldMapCatalogNpc(25,1,"配置点",3,4);
Check(WorldMapEntityDistance.TryMeasure(25,0,0,map,point,out var distance)&&distance==5,"3-4-5 static coordinate distance");
Check(WorldMapEntityDistance.TryMeasure(25,3,4,map,point,out distance)&&distance==0,"zero is a display value, not arrival proof");
Check(WorldMapEntityDistance.TryMeasure(25,6,8,map,point,out distance)&&distance==5,"symmetric direction");
Check(!WorldMapEntityDistance.TryMeasure(8,0,0,map,point,out _),"different current map cannot compare coordinate spaces");
Check(!WorldMapEntityDistance.TryMeasure(25,0,0,map,point with{MapId=8},out _),"remote configuration point rejected");
Check(!WorldMapEntityDistance.TryMeasure(25,null,0,map,point,out _)&&!WorldMapEntityDistance.TryMeasure(25,0,null,map,point,out _),"unknown position rejected");
Check(!WorldMapEntityDistance.TryMeasure(25,0,0,null,point,out _)&&!WorldMapEntityDistance.TryMeasure(25,0,0,map,null,out _),"unknown calibration or point rejected");
foreach(double bad in new[]{double.NaN,double.PositiveInfinity,double.NegativeInfinity,-101,101})
{
 Check(!WorldMapEntityDistance.TryMeasure(25,bad,0,map,point,out _),"invalid x rejected");
 Check(!WorldMapEntityDistance.TryMeasure(25,0,bad,map,point,out _),"invalid z rejected");
 Check(!WorldMapEntityDistance.TryMeasure(25,0,0,map,point with{X=bad},out _),"invalid target x rejected");
 Check(!WorldMapEntityDistance.TryMeasure(25,0,0,map,point with{Z=bad},out _),"invalid target z rejected");
}
foreach(var invalid in new[]{map with{MinX=double.NaN},map with{MaxZ=double.PositiveInfinity},map with{MinX=101},map with{MinZ=100},map with{MapId=8}})
 Check(!WorldMapEntityDistance.TryMeasure(25,0,0,invalid,point,out _),"invalid projection rejected");
var enormous=map with{MinX=-double.MaxValue,MaxX=double.MaxValue,MinZ=-double.MaxValue,MaxZ=double.MaxValue};
Check(!WorldMapEntityDistance.TryMeasure(25,-double.MaxValue,0,enormous,point with{X=double.MaxValue},out _),"overflow distance rejected");
Check(WorldMapEntityDistance.TryMeasure(25,0,0,enormous,point with{X=1e200,Z=1e200},out distance)&&double.IsFinite(distance)&&Math.Abs(distance/1e200-Math.Sqrt(2))<1e-14,"stable norm avoids unnecessary squared overflow");
int maps=0;
for(uint id=1;id<=600;id++)
{
 var source=OriginalWorldMapLocalMap.Resolve(id);if(source is null)continue;maps++;
 var far=new WorldMapCatalogNpc(id,1,"source corner",source.MaxX,source.MaxZ);
 double dx=source.MaxX-source.MinX,dz=source.MaxZ-source.MinZ,expected=Math.Sqrt(dx*dx+dz*dz);
 Check(WorldMapEntityDistance.TryMeasure(id,source.MinX,source.MinZ,source,far,out distance)&&Math.Abs(distance-expected)<1e-8,"source corner norm");
 Check(WorldMapEntityDistance.TryMeasure(id,(source.MinX+source.MaxX)/2,(source.MinZ+source.MaxZ)/2,source,far,out distance)&&Math.Abs(distance-expected/2)<1e-8,"source midpoint norm");
 Check(!WorldMapEntityDistance.TryMeasure(id,source.MinX-1,source.MinZ,source,far,out _),"source outside point rejected");
}
Check(maps==173,"all source calibrations exercised");
Console.WriteLine($"PASS TOTAL {checks} WORLD_MAP_ENTITY_DISTANCE; {maps} source maps; display-only math, no movement");

using Jianxia2.SourceComponents;
using System.Text.Json;
int checks=0;
void Check(bool b){checks++;if(!b)throw new Exception("check "+checks);}
var empty=new Dictionary<RegionNeighborKey,int>();
int[] xs=[-17,-1,0,15,16,32],ys=[-33,-1,0,31,32,64];
foreach(int x in xs)foreach(int y in ys)
{
 var table=new Dictionary<RegionNeighborKey,int>();int region=1,ex=x,ey=y;
 if(x<0||x>15){table[new(1,x<0?0x130:0x140)]=2;region=2;ex+=x<0?16:-16;}
 if(y<0||y>31){table[new(region,y<0?0x138:0x128)]=3;region=3;ey+=y<0?32:-32;}
 var input=new MissileCellFields(1,x,y,32768,-1);
 var r=MissileRegionResolution.Inspect(input,table);
 Check(r.CommitFields==new MissileCellFields(region,ex,ey,32768,-1));
 Check(input==new MissileCellFields(1,x,y,32768,-1));
 foreach(var key in table.Keys.ToArray())
 {
  var missing=new Dictionary<RegionNeighborKey,int>(table);missing.Remove(key);
  Check(MissileRegionResolution.Inspect(input,missing).Boundary==RegionResolutionBoundary.MissingObservation);
  missing[key]=-1;
  Check(MissileRegionResolution.Inspect(input,missing).Boundary==RegionResolutionBoundary.ReturnZero);
 }
}
var diagonal=new MissileCellFields(1,16,32,0,0);
var wrong=new Dictionary<RegionNeighborKey,int>{{new(1,0x140),2},{new(1,0x128),3}};
Check(MissileRegionResolution.Inspect(diagonal,wrong).RequiredObservation==new RegionNeighborKey(2,0x128));
Check(MissileRegionResolution.Inspect(diagonal with{Region90=-1},empty).Boundary==RegionResolutionBoundary.ReturnZero);
// Three real component sources composed under explicit synthetic observations.
var old=new MissileCellFields(1,15,31,32760,32760);
var move=MissileMoveSubstep.Inspect(new(2,null,0,null,10,1,2,2));
var projected=MissileCellProjection.Inspect(old,0,move.DeltaX!.Value,move.DeltaY!.Value);
var neighbors=new Dictionary<RegionNeighborKey,int>{{new(1,0x140),2},{new(2,0x128),3}};
var completed=MissileRegionResolution.Inspect(projected.Locals!.Value,neighbors);
Check(completed.CommitFields==new MissileCellFields(3,0,0,12,12));
Check(MissileMoveSubstep.FinishObservedPositionUpdate(1)==0);
Check(old==new MissileCellFields(1,15,31,32760,32760));
Console.WriteLine(JsonSerializer.Serialize(new{checks,passed=true,scope="three compiled components, synthetic neighbor observations, no live writes"}));

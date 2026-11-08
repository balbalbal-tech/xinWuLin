using Jianxia2.Client.UI;
int checks=0;
void Check(bool ok,string name){if(!ok)throw new Exception(name);Console.WriteLine($"PASS {++checks}: {name}");}
bool Near(double a,double b)=>Math.Abs(a-b)<1e-8;
Check(WorldMapLocalZoom.TryViewportCenter(1000,800,400,200,300,100,out var center)&&center==new WorldMapLocalScrollTarget(.5,.25),"capture visible center");
Check(WorldMapLocalZoom.TryRestoreViewportCenter(center,1200,960,400,200,out var target)&&target==new WorldMapLocalScrollTarget(400,140),"zoom preserves normalized center");
Check(WorldMapLocalZoom.TryViewportCenter(1200,960,400,200,target.Horizontal,target.Vertical,out var roundtrip)&&roundtrip==center,"round trip center");
Check(WorldMapLocalZoom.TryViewportCenter(200,100,400,200,0,0,out var fit)&&fit==new WorldMapLocalScrollTarget(.5,.5),"fitted image center excludes blank space");
Check(WorldMapLocalZoom.TryRestoreViewportCenter(fit,600,300,400,200,out target)&&target==new WorldMapLocalScrollTarget(100,50),"fit to zoom centers newly scrollable image");
Check(WorldMapLocalZoom.TryRestoreViewportCenter(new(1,0),500,300,400,200,out target)&&target==new WorldMapLocalScrollTarget(100,0),"edge clamp");
Check(WorldMapLocalZoom.TryRestoreViewportCenter(center,200,100,400,200,out target)&&target==default,"fit reset has no scroll");
Check(WorldMapLocalZoom.TryRestoreViewportCenter(center,1200,960,600,300,out target)&&target==new WorldMapLocalScrollTarget(300,90),"new page dimensions used");
foreach(double bad in new[]{double.NaN,double.PositiveInfinity,double.NegativeInfinity,0,-1,(double)int.MaxValue+1})
{
 Check(!WorldMapLocalZoom.TryViewportCenter(bad,800,400,200,0,0,out _),$"invalid canvas {bad}");
 Check(!WorldMapLocalZoom.TryViewportCenter(1000,800,400,bad,0,0,out _),$"invalid page {bad}");
 Check(!WorldMapLocalZoom.TryRestoreViewportCenter(center,1000,bad,400,200,out _),$"invalid restore extent {bad}");
}
foreach(double bad in new[]{double.NaN,double.PositiveInfinity,-1,601})
 Check(!WorldMapLocalZoom.TryViewportCenter(1000,800,400,200,bad,0,out _),$"invalid scroll {bad}");
foreach(double bad in new[]{double.NaN,double.NegativeInfinity,-.1,1.1})
 Check(!WorldMapLocalZoom.TryRestoreViewportCenter(new(.5,bad),1000,800,400,200,out _),$"invalid ratio {bad}");
for(int step=0;step<=10;step++)
{
 var map=OriginalWorldMapLocalMap.Resolve(25)!;
 Check(WorldMapLocalZoom.TryLayout(map,560,210,step,out var layout)&&
   WorldMapLocalZoom.TryRestoreViewportCenter(center,layout.CanvasWidth,layout.CanvasHeight,200,100,out var offset)&&
   offset.Horizontal>=0&&offset.Vertical>=0,$"real Quanzhou zoom step {step}");
}
Check(Near(center.Horizontal,.5),"capture remains immutable");
Console.WriteLine($"PASS TOTAL {checks} WORLD_MAP_ZOOM_CENTER");

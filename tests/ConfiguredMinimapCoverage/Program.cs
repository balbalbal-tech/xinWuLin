using Jianxia2.Client.UI;
using System.Globalization;
using System.Text.Json;
int checks=0;
void Check(bool ok,string name){if(!ok)throw new Exception("FAIL "+name);checks++;}
bool Near(double a,double b)=>Math.Abs(a-b)<1e-8;
int calibrated=0;
for(uint id=1;id<=600;id++)
{
 var source=OriginalWorldMapLocalMap.Resolve(id);var map=ConfiguredWorldMinimapMap.Resolve(id);
 if(source is null){Check(map is null,$"unknown calibration {id}");continue;}
 calibrated++;Check(map is not null,$"resolved {id}");
 Check(map!.Width==source.Width*2&&map.Height==source.Height*2&&map.TexturePath==source.TexturePath,$"source logical scale/path {id}");
 foreach(double t in new[]{0,.02,.25,.5,.75,.98,1})
 {
  double x=source.MinX+(source.MaxX-source.MinX)*t,z=source.MinZ+(source.MaxZ-source.MinZ)*(1-t);
  var p=ConfiguredWorldMinimapProjection.Project(id,x,z,true)!;
  Check(p is not null,$"finite source position {id}:{t}");
  Check(p!.CropX>=0&&p.CropX<=map.Width-246&&p.CropY>=0&&p.CropY<=map.Height-206,$"crop bounds {id}:{t}");
  Check(p.MarkerX>=0&&p.MarkerX<=246&&p.MarkerY>=0&&p.MarkerY<=206,$"marker bounds {id}:{t}");
  double px=p.CropX+p.MarkerX,py=p.CropY+p.MarkerY;
  Check(Near(px/map.Width,t)&&Near(py/map.Height,t),$"original source coordinate reconstruction {id}:{t}");
 }
 var center=ConfiguredWorldMinimapProjection.Project(id,(source.MinX+source.MaxX)/2,(source.MinZ+source.MaxZ)/2,true)!;
 Check(Near(center.MarkerX,123)&&Near(center.MarkerY,103),$"center follows player {id}");
 Check(ConfiguredWorldMinimapProjection.Project(id,source.MinX-1,source.MinZ,true) is null,$"outside left rejected {id}");
 Check(ConfiguredWorldMinimapProjection.Project(id,source.MinX,source.MaxZ+1,true) is null,$"outside top rejected {id}");
 Check(ConfiguredWorldMinimapProjection.Project(id,source.MinX,source.MinZ,false) is null,$"retired observation rejected {id}");
}
Check(calibrated==173,"all pinned source calibrations checked");
foreach(uint id in new uint[]{8,25})
{
 var map=MobileMinimapMap.Resolve(id)!;
 foreach(double t in new[]{0,.02,.25,.5,.75,.98,1})
 {
  double x=map.MinX+(map.MaxX-map.MinX)*t,z=map.MinZ+(map.MaxZ-map.MinZ)*(1-t);
  var old=MobileMinimapProjection.Project(id,x,z,true)!;var current=ConfiguredWorldMinimapProjection.Project(id,x,z,true)!;
  Check(Near(old.CropX,current.CropX)&&Near(old.CropY,current.CropY)&&Near(old.MarkerX,current.MarkerX)&&Near(old.MarkerY,current.MarkerY)&&old.Caption==current.Caption,$"legacy two-map exact equivalence {id}:{t}");
 }
}
foreach(double bad in new[]{double.NaN,double.PositiveInfinity,double.NegativeInfinity})
 Check(ConfiguredWorldMinimapProjection.Project(25,bad,1,true) is null&&ConfiguredWorldMinimapProjection.Project(25,1,bad,true) is null,"nonfinite observation rejected");
Check(ConfiguredWorldMinimapProjection.Project(uint.MaxValue,0,0,true) is null,"unknown map never borrows another image");
Check(MobileMinimapMap.Resolve(1) is null,"original mobile scope remains unchanged");
var before=CultureInfo.CurrentCulture;
try{CultureInfo.CurrentCulture=CultureInfo.GetCultureInfo("ar-SA");Check(ConfiguredWorldMinimapProjection.Project(25,1,1,true)!.Caption=="泉州\nX 1 / Z 1 · 本机呈现","caption remains invariant");}
finally{CultureInfo.CurrentCulture=before;}
if(args.Length!=1)throw new ArgumentException("repository root required");
var root=Path.GetFullPath(args[0]);
using var manifest=JsonDocument.Parse(File.ReadAllText(Path.Combine(root,"client/assets/ui/source/worldmap/provenance.json")));
int available=0;
foreach(var asset in manifest.RootElement.GetProperty("assets").EnumerateArray())
{
 string destination=asset.GetProperty("destination").GetString()!;
 if(!destination.Contains("/local/",StringComparison.Ordinal))continue;
 uint id=uint.Parse(Path.GetFileNameWithoutExtension(destination),CultureInfo.InvariantCulture);
 var map=ConfiguredWorldMinimapMap.Resolve(id)!;
 Check(map is not null&&map.TexturePath=="res://"+destination[7..],"manifest image maps to exact configured path");
 Check(File.Exists(Path.Combine(root,destination)),"manifest image physically present");available++;
}
Check(available>=29,"all existing original local maps covered; later exact image additions remain compatible");
Console.WriteLine($"PASS TOTAL {checks} CONFIGURED_MINIMAP_COVERAGE; {calibrated} calibrated maps; {available} materialized source images; no engine or movement");

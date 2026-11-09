using System.Globalization;
using Jianxia2.Client.UI;
int checks=0,maps=0;
void Check(bool ok,string message){checks++;if(!ok)throw new Exception(message);}
CultureInfo.CurrentCulture=CultureInfo.GetCultureInfo("fr-FR");
for(uint id=1;id<=518;id++)
{
    var map=OriginalWorldMapLocalMap.Resolve(id);if(map is null)continue;maps++;
    foreach(var point in new[]{(map.MinX,map.MinZ),(map.MaxX,map.MaxZ),((map.MinX+map.MaxX)/2,(map.MinZ+map.MaxZ)/2)})
    {
        Check(WorldMapCoordinateDraft.TryCurrent(id,point.Item1,point.Item2,map,out var x,out var z),$"map {id}");
        Check(double.Parse(x,CultureInfo.InvariantCulture)==point.Item1&&double.Parse(z,CultureInfo.InvariantCulture)==point.Item2,"exact round trip including edges");
        Check(x.Length<=32&&z.Length<=32&&!x.Contains(',')&&!z.Contains(','),"fits controls invariant");
    }
    Check(!WorldMapCoordinateDraft.TryCurrent(id+1000,map.MinX,map.MinZ,map,out _,out _),"remote map rejected");
    Check(!WorldMapCoordinateDraft.TryCurrent(id,map.MinX-1,map.MinZ,map,out _,out _),"out of bounds rejected");
}
Check(maps==173,"all original calibrations");
var m=new OriginalWorldMapLocalMap(1,1,"test",-100000,-100000,100000,100000,1,1);
foreach(var bad in new double?[]{null,double.NaN,double.PositiveInfinity,double.NegativeInfinity,100001,-100001})
{
    Check(!WorldMapCoordinateDraft.TryCurrent(1,bad,0,m,out var x,out var z)&&x==""&&z=="","invalid x clears output");
    Check(!WorldMapCoordinateDraft.TryCurrent(1,0,bad,m,out _,out _),"invalid z");
}
foreach(var bad in new[]{m with{MinX=double.NaN},m with{MaxX=double.PositiveInfinity},m with{MinZ=double.NegativeInfinity},m with{MaxZ=double.NaN},m with{MaxX=m.MinX},m with{MinZ=m.MaxZ},m with{MinX=m.MaxX+1}})
    Check(!WorldMapCoordinateDraft.TryCurrent(1,0,0,bad,out _,out _),"invalid calibration");
Check(!WorldMapCoordinateDraft.TryCurrent(1,0,0,null,out _,out _),"missing calibration");
Check(!WorldMapCoordinateDraft.TryCurrent(0,0,0,m with{MapId=0},out _,out _),"unknown map");
Check(WorldMapCoordinateDraft.TryCurrent(1,-100000,100000,m,out _,out _),"parser limit inclusive");
Console.WriteLine($"PASS {checks} assertions across {maps} original calibrations");

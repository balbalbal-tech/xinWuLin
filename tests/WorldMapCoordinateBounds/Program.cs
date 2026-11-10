using System.Globalization;
using System.Text.RegularExpressions;
using Jianxia2.Client.UI;
int checks=0;void Check(bool ok,string name){checks++;if(!ok)throw new Exception(name);}
var maps=Enumerable.Range(1,600).Select(id=>OriginalWorldMapLocalMap.Resolve((uint)id)).OfType<OriginalWorldMapLocalMap>().ToArray();
Check(maps.Length==173,"all pinned source calibrations");
foreach(string culture in new[]{"en-US","fr-FR","ar-SA"})
{
 CultureInfo.CurrentCulture=CultureInfo.GetCultureInfo(culture);
 foreach(var map in maps)
 {
  string text=WorldMapCoordinateBounds.Describe(map);
  var match=Regex.Match(text,@"^X (.+)～(.+) / Z (.+)～(.+)$");
  Check(match.Success,"axes and source endpoint ordering");
  var original=new[]{map.MinX,map.MaxX,map.MinZ,map.MaxZ};
  for(int i=0;i<4;i++)
  {
   string number=match.Groups[i+1].Value;
   Check(double.TryParse(number,NumberStyles.Float,CultureInfo.InvariantCulture,out double parsed)&&double.IsFinite(parsed),"finite invariant endpoint");
   Check(BitConverter.DoubleToInt64Bits(parsed)==BitConverter.DoubleToInt64Bits(original[i]),"source double exactly retained");
   Check(number.Length<=32,"endpoint fits actual coordinate input limit");
   Check(Math.Abs(parsed)<=100000,"source endpoint within unchanged numeric cap");
   double min=i<2?map.MinX:map.MinZ,max=i<2?map.MaxX:map.MaxZ;
   Check(parsed>=min&&parsed<=max,"displayed endpoint satisfies unchanged source bounds");
  }
 }
}
foreach(var (id,axis) in new[]{(2u,0),(14u,2)})
{
 var map=OriginalWorldMapLocalMap.Resolve(id)!;
 double min=axis==0?map.MinX:map.MinZ;
 string legacy=min.ToString("0.0",CultureInfo.InvariantCulture);
 Check(double.Parse(legacy,CultureInfo.InvariantCulture)<min,"current old one-decimal label falls outside source boundary");
 Check(WorldMapCoordinateBounds.Describe(map).Contains(min.ToString("R",CultureInfo.InvariantCulture)),"reported bad label is fixed");
}
string view=File.ReadAllText(args[0]);
Check(view.Contains("string bounds=WorldMapCoordinateBounds.Describe(projection);"),"actual View uses tested bounds formatter");
Check(view.Contains("范围：\"+bounds")&&view.Contains("有限数字（小数点用 .）：\"+bounds"),"tooltip and invalid-draft hint share same exact bounds");
Check(view.Contains("x>=projection.MinX&&x<=projection.MaxX&&z>=projection.MinZ&&z<=projection.MaxZ"),"strict target bounds preserved");
Check(view.Contains("MaxLength=32"),"actual input retains 32-character budget");
Console.WriteLine($"PASS {checks} WORLD_MAP_COORDINATE_BOUNDS; {maps.Length} original maps, 3 cultures; source-linked formatting and View binding only");

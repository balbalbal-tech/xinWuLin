global using System;
global using System.Collections.Generic;
global using System.Linq;
using Jianxia2.Client.UI;
static class Program {
 static void Main(){
  var map=new OriginalWorldMapLocalMap(25,100,80,10,110,20,100);
  foreach(var row in new[]{("bad","60","X 请输入"),("60","NaN","Z 请输入"),("111","60","X 超出校准范围 10 至 110"),("60","19","Z 超出校准范围 20 至 100")}){
   if(WorldMapCoordinateInspect.TryLocate(map,row.Item1,row.Item2,200,160,100,80,out _,out var why)||!why.StartsWith(row.Item3))throw new Exception(why);
   Console.WriteLine("PASS "+row.Item3);
  }
  if(!WorldMapCoordinateInspect.TryLocate(map,"60","60",200,160,100,80,out var point,out var text)||point.X!=100||point.Y!=80||!text.Contains("地图 25"))throw new Exception("success result");
  Console.WriteLine("PASS success map identity and unchanged projection");
 }
}

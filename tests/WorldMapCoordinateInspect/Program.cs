global using System;
global using System.Collections.Generic;
global using System.Linq;
using Jianxia2.Client.UI;
static class Program
{
 static readonly OriginalWorldMapLocalMap Map=new(25,100,80,10,110,20,100);
 static bool Locate(string x,string z,out WorldMapLocalEntityTarget target)=>WorldMapCoordinateInspect.TryLocate(Map,x,z,200,160,100,80,out target,out _);
 static void Check(bool value,string name){if(!value)throw new Exception(name);Console.WriteLine("PASS "+name);}
 static void Main(){
  Check(Locate("60","60",out var t)&&t.X==100&&t.Y==80&&t.Horizontal==50&&t.Vertical==40,"center with Z inversion");
  Check(Locate("10","100",out t)&&t.X==0&&t.Y==0&&t.Horizontal==0&&t.Vertical==0,"top-left boundary");
  Check(Locate("110","20",out t)&&t.X==200&&t.Y==160&&t.Horizontal==100&&t.Vertical==80,"bottom-right boundary");
  Check(!Locate("110.0001","20",out _),"outside is rejected not clamped");
  Check(!Locate("NaN","20",out _)&&!Locate("Infinity","20",out _),"nonfinite rejected");
  Check(!Locate("","20",out _)&&!Locate("1,5","20",out _),"empty and locale-comma rejected");
  Check(Locate("6e1","6e1",out t)&&t.X==100&&t.Y==80,"invariant exponent accepted");
  Check(!WorldMapCoordinateInspect.TryLocate(Map,"60","60",200,160,0,80,out _,out _),"unlaid-out viewport rejected");
  Check(!WorldMapCoordinateInspect.TryLocate(Map with{MaxX=10},"10","60",200,160,100,80,out _,out _),"invalid calibration rejected");
 }
}

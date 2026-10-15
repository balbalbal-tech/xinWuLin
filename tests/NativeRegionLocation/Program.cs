using Jianxia2.Server.GS.Maps;
using Jianxia2.Server.GS.RegionTopology;
int checks=0;void Check(bool value){if(!value)throw new Exception("native_location");checks++;}
byte[] wor100 = Convert.FromBase64String("W01BSU5dDQpjb2xvcj0yNTUsMjU1LDI1NSwyNTUNCmV2ZW50Pciq1t0NCnJlY3Q9NzYsODUsMTA1LDEwMg0KdmVyc29uPTANCndpbmRzcGVlZD0wLjEwMDAwMCwwLjAyMDAwMCwwLjAwMDAwMA0KDQo=");
byte[] wor105 = Convert.FromBase64String("W01BSU5dDQpjb2xvcj0yNTUsMjU1LDI1NSwyNTUNCmV2ZW50PdW9trfXqrrNxr0NCnJlY3Q9ODUsODcsMTAxLDEwMQ0KdmVyc29uPTANCndpbmRzcGVlZD0wLjEwMDAwMCwwLjAwMDAwMCwwLjAwMDAwMA0KDQo=");
byte[] list="[List]\n100=a\n105=b\n"u8.ToArray(),cfg="[WorldList]\nWorld_100=1\nWorld_105=1\n"u8.ToArray();
foreach(int map in new[]{100,105})
{
 var d=Recovered_MapInputs.DescribeMap(map,list,cfg,map==100?wor100:wor105,1,new[]{1});
 var w=new object();var slots=Enumerable.Range(0,d.Rect.Count).Select(_=>new object()).ToArray();
 var t=new Recovered_RectangularRegionTopology(w,d.Rect,slots);
 int x=d.Rect.Left*512,y=d.Rect.Top*1024;
 var a=Recovered_NativeRegionLocation.Resolve(t,w,x,y)!;
 Check(ReferenceEquals(a.Region,slots[0])&&ReferenceEquals(a.World,w));
 Check(a.RegionArrayIndex==0&&a.CellX==0&&a.CellY==0&&a.OffsetXQ10==0&&a.OffsetYQ10==0);
 var edge=Recovered_NativeRegionLocation.Resolve(t,w,(d.Rect.Right+1)*512-1,(d.Rect.Bottom+1)*1024-1)!;
 Check(edge.RegionArrayIndex==d.Rect.Count-1&&ReferenceEquals(edge.Region,slots[^1]));
 Check(edge.CellX==15&&edge.CellY==31&&edge.OffsetXQ10==31*1024&&edge.OffsetYQ10==31*1024);
 Check(edge.PackedRegionIdentity==((uint)d.Rect.Right|((uint)d.Rect.Bottom<<16)));
 Check(Recovered_NativeRegionLocation.Resolve(t,w,(d.Rect.Right+1)*512,y)==null);
 Check(Recovered_NativeRegionLocation.Resolve(t,w,x,(d.Rect.Bottom+1)*1024)==null);
 var nextRow=Recovered_NativeRegionLocation.Resolve(t,w,x,y+1024)!;
 Check(nextRow.RegionArrayIndex==d.Rect.Width&&nextRow.NativeRegionArrayByteOffset==(long)d.Rect.Width*0x1f88);
 try{_ = Recovered_NativeRegionLocation.Resolve(t,new object(),x,y);throw new Exception();}catch(InvalidOperationException){checks++;}
}
Console.WriteLine($"PASS {checks} actual WOR native coordinate/owned topology checks; no live world transfer");

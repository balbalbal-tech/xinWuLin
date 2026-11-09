using Jianxia2.SourceComponents;
using System.Text.Json;
int checks=0;void Check(bool b){checks++;if(!b)throw new Exception($"check {checks}");}
int Mask(int bits)=>(bits&7)<<4|(bits>>3)<<11;
for(int r=0;r<64;r++)for(int a=0;a<64;a++)foreach(int identity in new[]{0,1,-1})
{
 int required=Mask(r),observed=Mask(a);var o=new Owner();
 bool actual=BlueCastStateWindow.ContinuesReached6a1a22(p=>p==0x3c?required:0,null,()=>identity,p=>{Check(p==0xc1);return observed;},o,()=>throw new Exception());
 bool expected=identity==0||required==0||(((required&0x70)==0||(required&observed&0x70)!=0||(observed&0x40)!=0)&&((required&0x3800)==0||(required&observed&0x3800)!=0));
 Check(actual==expected);
}
{
 var o=new Owner{Previous=35,Deadline=100};int originals=0;
 Check(BlueCastStateWindow.ContinuesReached6a1a22(p=>{originals++;throw new Exception();},p=>p switch{0x3c=>0x800,0x4c=>35876,8=>38,_=>throw new Exception()},()=>1,p=>0x800,o,()=>100));Check(originals==0);
 Check(!BlueCastStateWindow.ContinuesReached6a1a22(p=>0x800,null,()=>1,p=>0x40,o,()=>throw new Exception())); // bit40 only exempts lower group
}
{
 var o=new Owner();int reads=0;var trace=new List<string>();
 bool result=BlueCastStateWindow.ContinuesReached6a1a22(p=>{trace.Add($"d{p:x}");if(p==0x4c)return 0;return ++reads switch{1=>0x10,2=>0x10,3=>0x20,4=>0x800,5=>0x1000,_=>throw new Exception()};},null,()=>{trace.Add("identity");return 1;},p=>{trace.Add("attribute");return 0x1040;},o,()=>throw new Exception());
 Check(result);Check(string.Join(",",trace)=="identity,d3c,attribute,d3c,d3c,d3c,d3c,d4c");
}
using(var doc=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"source-rows.json"))))
foreach(var row in doc.RootElement.GetProperty("rows").EnumerateArray())
{
 int id=row.GetProperty("ID").GetInt32(),former=row.GetProperty("FormerSkillID").GetInt32(),special=row.GetProperty("SpecialStateLimit").GetInt32();
 foreach(int previous in new[]{0,35,36,38,39,42,32768})foreach(int now in new[]{99,100,101})
 {
  var o=new Owner{Skill=(ushort)previous,Level=1};
  BlueCastDeadline.RunReached5beb8d(o,null,()=>64,(s,l)=>2,()=>18);
  bool actual=BlueCastStateWindow.ContinuesReached6a1a22(p=>p switch{8=>id,0x4c=>former,0x3c=>special,_=>throw new Exception()},null,()=>0,p=>throw new Exception(),o,()=>now);
  bool match=previous>0&&previous<32768&&(previous==id||row.GetProperty("ConsumerTenBitCandidates").EnumerateArray().Any(x=>x.GetInt32()==previous));
  Check(actual==(match&&now<=100));
 }
}
Console.WriteLine($"BlueCastStateWindow: {checks} checks passed");
sealed class Owner:IBlueCastWindowOwner,IBlueCastDeadlineOwner
{
 public ushort Previous,Skill;public byte Level;public int Deadline;
 public ushort ReadWord13a2()=>Previous;public int ReadDword13a4()=>Deadline;
 public ushort ReadWord(int p)=>p==0x1388?Skill:throw new Exception();public byte ReadByte(int p)=>p==0x138a?Level:throw new Exception();
 public int ReadAttribute(int p)=>p==0x110?0:throw new Exception();
 public void WriteWord(int p,ushort v){if(p!=0x13a2)throw new Exception();Previous=v;}public void WriteDword(int p,int v){if(p!=0x13a4)throw new Exception();Deadline=v;}
}

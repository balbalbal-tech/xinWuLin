using Jianxia2.SourceComponents;
using GsAiStaticRecovery.RelatedObject;
using System.Text.Json;
int checks=0;void Check(bool b){checks++;if(!b)throw new Exception($"check{checks}");}
for(int v=0;v<256;v++)foreach(byte start in new byte[]{0,1,255})
{
 byte a=start,b=start;int reads=0;bool pass=BlueCastType27Gate.ContinuesReached6a1402(()=>{reads++;return(byte)v;},ref a,ref b);
 Check(pass==(v!=0));Check(a==(v==0?start:0)&&b==(v==0?start:0));Check(reads==1);
}
{
 byte a=1,b=2;Check(!BlueCastType27Gate.ContinuesReached6a1402(null,ref a,ref b));Check(a==1&&b==2);
 try{BlueCastType27Gate.ContinuesReached6a1402(()=>throw new InvalidOperationException(),ref a,ref b);throw new Exception();}catch(InvalidOperationException){}Check(a==1&&b==2);
}
using var doc=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"source-rows.json")));
foreach(var row in doc.RootElement.GetProperty("rows").EnumerateArray())
{
 Check(row.GetProperty("type").GetInt32()==27&&row.GetProperty("dispatch").GetString()=="0x6a1402");
 var m=new Memory();var resolver=new RelatedObjectCore(m);
 m.I[0x1138]=0;byte a=1,b=1;ulong captured=resolver.Resolve5FFB94(0x1000);
 Check(captured==0);Check(!BlueCastType27Gate.ContinuesReached6a1402(null,ref a,ref b));
 m.I[0x1138]=0x200;m.I[0x113c]=1;m.U[0x1e8e4c8]=0x2000;m.U[0x2000+0x12a9e0]=0x3000;m.I[0x3008]=2;m.U[0x3000]=0x4000;m.U[0x4008]=0x5000;
 captured=resolver.Resolve5FFB94(0x1000);Check(captured==0x5000);m.B[0x5144]=0;
 Func<byte> reader=()=>m.B[captured+0x144];Check(!BlueCastType27Gate.ContinuesReached6a1402(reader,ref a,ref b));Check(a==1&&b==1);
 m.B[0x5144]=128;m.U[0x4008]=0x6000; // no fresh resolution: actual captured object's byte remains authoritative for this reached branch
 Check(BlueCastType27Gate.ContinuesReached6a1402(reader,ref a,ref b));Check(a==0&&b==0);
 Check(!m.Reads.Contains(0x2000+0x12a9e8));
}
Console.WriteLine($"BlueCastType27Gate: {checks} checks passed");
sealed class Memory:IRelatedMemory
{
 public Dictionary<ulong,int>I=new();public Dictionary<ulong,ulong>U=new();public Dictionary<ulong,byte>B=new();public List<ulong>Reads=new();
 public int ReadI32(ulong p){Reads.Add(p);return I[p];}public ulong ReadU64(ulong p){Reads.Add(p);return U[p];}
}

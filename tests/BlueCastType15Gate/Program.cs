using Jianxia2.SourceComponents;
using System.Text.Json;
int checks=0;void Check(bool b){checks++;if(!b)throw new Exception($"check{checks}");}
for(int flags=0;flags<65536;flags++)
{
 int reads=0;Check(BlueCastType15Gate.ContinuesReached6a13db(()=>{reads++;return flags;})==((flags&8)==0));Check(reads==1);
}
foreach(int flags in new[]{int.MinValue,int.MaxValue,-1,-9})Check(BlueCastType15Gate.ContinuesReached6a13db(()=>flags)==((flags&8)==0));
int live=0;Check(BlueCastType15Gate.ContinuesReached6a13db(()=>live));live=8;Check(!BlueCastType15Gate.ContinuesReached6a13db(()=>live));
try{BlueCastType15Gate.ContinuesReached6a13db(()=>throw new InvalidOperationException());throw new Exception();}catch(InvalidOperationException){checks++;}
using var doc=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"source-rows.json")));
foreach(var row in doc.RootElement.GetProperty("rows").EnumerateArray())
{
 Check(row.GetProperty("type").GetInt32()==15&&row.GetProperty("dispatch").GetString()=="0x6a13db");
 Check(BlueCastType15Gate.ContinuesReached6a13db(()=>0));Check(!BlueCastType15Gate.ContinuesReached6a13db(()=>8));
}
Console.WriteLine($"BlueCastType15Gate: {checks} checks passed");

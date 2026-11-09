using Jianxia2.SourceComponents;
using System.Text.Json;
using System.Text;
using System.Buffers.Binary;
int checks=0;void Check(bool b){checks++;if(!b)throw new Exception("check "+checks);}
var dir="docs/skill-effect-record-producer-20261108/source";
SkillEffectRecords Make(byte[] image)=>new(image,File.ReadAllBytes(dir+"/names-3.bin"),File.ReadAllBytes(dir+"/names-4.bin"),File.ReadAllBytes(dir+"/names-5.bin"));
var p=Make(new byte[0x180e0]);using var rows=JsonDocument.Parse(File.ReadAllText("docs/skill695-source-records-20261108/generated.json"));
foreach(var row in rows.RootElement.GetProperty("rows").EnumerateArray())if(row.GetProperty("category").GetInt32()==3&&row.GetProperty("index").GetInt32()==1)p.Append(3,row.GetProperty("level").GetInt32(),Encoding.ASCII.GetBytes(row.GetProperty("value").GetString()!));
for(int level=1;level<=20;level++){
 var before=p.CopyImage();var r=p.WriteReachedZeroCoefficientFactor(level,0);Check(r.RawFactorAt44==2000*level);var after=p.CopyImage();int at=0x1dd8+level*0x5a0+0x44;
 for(int i=0;i<after.Length;i++)if(i<at||i>=at+4)Check(before[i]==after[i]);
 Check(BinaryPrimitives.ReadInt32LittleEndian(p.CopyRecord(0,level,0).AsSpan(0x44))==r.RawFactorAt44);
}
// Every unsupported nonzero coefficient rejects before any write.
foreach(int offset in Enumerable.Range(0,9).Select(i=>0x14+4*i)){
 var image=p.CopyImage();BinaryPrimitives.WriteInt32LittleEndian(image.AsSpan(0x1dd8+0x5a0+offset),1);var q=Make(image);bool blocked=false;try{q.WriteReachedZeroCoefficientFactor(1,0);}catch(InvalidOperationException){blocked=true;}Check(blocked&&image.SequenceEqual(q.CopyImage()));
}
foreach(int z in new[]{int.MinValue,-1,0,int.MaxValue}){
 var image=p.CopyImage();BinaryPrimitives.WriteInt32LittleEndian(image.AsSpan(0x1dd8+0x5a0+0x38),z);var q=Make(image);Check(q.WriteReachedZeroCoefficientFactor(1,0).RawFactorAt44==z);
}
Console.WriteLine(JsonSerializer.Serialize(new{checks,passed=true,realSourceRows=20,modifierExecuted=false,damageExecuted=false,hostIntegrated=false}));

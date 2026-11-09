using Jianxia2.SourceComponents;
using System.Text.Json;
using System.Text;
using System.Buffers.Binary;
int checks=0;void Check(bool b){checks++;if(!b)throw new Exception("check "+checks);}
var names="docs/skill-effect-record-producer-20261108/source";
var owner=new SkillEffectRecords(new byte[0x180e0],File.ReadAllBytes(names+"/names-3.bin"),File.ReadAllBytes(names+"/names-4.bin"),File.ReadAllBytes(names+"/names-5.bin"));
using var data=JsonDocument.Parse(File.ReadAllText("docs/skill695-source-records-20261108/generated.json"));int actualRecords=0;
foreach(var row in data.RootElement.GetProperty("rows").EnumerateArray()){
 int level=row.GetProperty("level").GetInt32(),category=row.GetProperty("category").GetInt32(),index=row.GetProperty("index").GetInt32();var value=row.GetProperty("value");
 if(category==3&&index==1){Check(value.ValueKind==JsonValueKind.String);var text=value.GetString()!;var expected="damage_life,"+string.Join(',',Enumerable.Repeat("0",9))+","+(2000*level)+",0,0,0,100,100";Check(text==expected);Check(owner.Append(category,level,Encoding.ASCII.GetBytes(text)));actualRecords++;}
 else if(category==2&&index<3){Check(value.GetString()==(index==1?"missle_vanish_after_collide,1":"missle_damage_interval,-1"));}
 else Check(value.ValueKind==JsonValueKind.Number&&value.GetInt32()==-1);
}
for(int level=1;level<=20;level++){
 Check(owner.Count(0,level)==1&&owner.Count(1,level)==0&&owner.Count(2,level)==0);
 var record=owner.CopyRecord(0,level,0);int R(int at)=>BinaryPrimitives.ReadInt32LittleEndian(record.AsSpan(at,4));
 Check(R(0x38)==2000*level&&R(0x0c)==100&&R(0x10)==100);
 var table=File.ReadAllBytes(names+"/names-3.bin");var name=table.AsSpan(R(0x3c)*32,32);Check(name[..name.IndexOf((byte)0)].SequenceEqual("damage_life"u8));
}
Check(actualRecords==20);
Console.WriteLine(JsonSerializer.Serialize(new{checks,passed=true,sourceGeneratedRecords=actualRecords,damageExecuted=false,hostIntegrated=false}));

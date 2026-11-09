using Jianxia2.SourceComponents;using System.Text.Json;using System.Text;using System.Buffers.Binary;
int checks=0;void Check(bool b){checks++;if(!b)throw new Exception($"check {checks}");}
string dir="docs/skill-effect-record-producer-20261108/source";var n3=File.ReadAllBytes(dir+"/names-3.bin");var n4=File.ReadAllBytes(dir+"/names-4.bin");var n5=File.ReadAllBytes(dir+"/names-5.bin");
SkillEffectRecords Make(byte[] bytes)=>new(bytes,n3,n4,n5);
var source=Make(new byte[0x180e0]);using var json=JsonDocument.Parse(File.ReadAllText("docs/skill695-source-records-20261108/generated.json"));
foreach(var row in json.RootElement.GetProperty("rows").EnumerateArray())if(row.GetProperty("category").GetInt32()==3&&row.GetProperty("index").GetInt32()==1)source.Append(3,row.GetProperty("level").GetInt32(),Encoding.ASCII.GetBytes(row.GetProperty("value").GetString()!));
for(int level=1;level<=20;level++)
{
 source.WriteReachedZeroCoefficientFactor(level,0);source.ApplyReachedDamageFactorModifier(level,0,695,new SkillModifierMap(Array.Empty<ModifierEntry>()));source.WriteReachedNonProxyProbability(level,0,4,20,20,0,0,0);
 for(uint ticket=0;ticket<100;ticket++)
 {
  var gate=new DamageRecordAdmission(source,level);int draws=0;var result=gate.Next(bound=>{Check(bound==100);draws++;return ticket;});Check(draws==1&&result.Result==DamageAdmissionResult.RecordAcceptedAt5c6311&&result.RecordIndex==0&&gate.Remaining==1);
  try{gate.Next(_=>throw new Exception());throw new Exception();}catch(InvalidOperationException){checks++;}
 }
}
SkillEffectRecords Synthetic(params (int id,int probability)[] items){byte[] b=new byte[0x180e0];BinaryPrimitives.WriteInt32LittleEndian(b.AsSpan(0x1d84+4),items.Length);for(int i=0;i<items.Length;i++){int at=0x1dd8+0x5a0+i*0x48;BinaryPrimitives.WriteInt32LittleEndian(b.AsSpan(at+0x3c),items[i].id);BinaryPrimitives.WriteInt32LittleEndian(b.AsSpan(at+0x40),items[i].probability);}return Make(b);}
var sorted=new DamageRecordAdmission(Synthetic((11,0),(0,100),(10,0),(10,-1)),1);Check(sorted.Order.SequenceEqual(new[]{1,2,3,0}));int count=0;
Check(sorted.Next(_=>{count++;return 99;}).Result==DamageAdmissionResult.GlobalGatePassedSkip);
for(int i=0;i<3;i++){Check(sorted.Next(_=>throw new Exception()).Result==DamageAdmissionResult.RecordAcceptedAt5c6311);sorted.ContinueReached5cc925(sorted.Remaining);}
Check(count==1&&sorted.Remaining==3&&sorted.Next(_=>throw new Exception()).Result==DamageAdmissionResult.Finished);
foreach(int probability in new[]{int.MinValue,-1,0,1,99,100,int.MaxValue})for(uint ticket=0;ticket<100;ticket++)
{
 var gate=new DamageRecordAdmission(Synthetic((10,probability)),1);int draws=0;var step=gate.Next(_=>{draws++;return ticket;});Check(draws==1&&(step.Result==DamageAdmissionResult.RecordAcceptedAt5c6311)==((int)ticket<probability));Check(gate.Remaining==((int)ticket<probability?1:0));
}
var globalFail=new DamageRecordAdmission(Synthetic((0,0),(10,100)),1);Check(globalFail.Next(_=>0).Result==DamageAdmissionResult.GlobalGateFailedExit&&globalFail.Remaining==0);Check(globalFail.Next(_=>throw new Exception()).Result==DamageAdmissionResult.Finished);
var fault=new DamageRecordAdmission(Synthetic((10,100)),1);try{fault.Next(_=>throw new ApplicationException());throw new Exception();}catch(ApplicationException){}Check(fault.Faulted);
Console.WriteLine($"PASS {checks} checks; actual695 record probability admission consumes Rand100; no effect body/HP/Host.");

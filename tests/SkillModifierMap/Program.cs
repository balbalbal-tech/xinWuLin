using Jianxia2.SourceComponents;
using System.Text.Json;
using System.Text;
using System.Numerics;
using System.Buffers.Binary;
int checks=0;void Check(bool b){checks++;if(!b)throw new Exception("check "+checks);}
int Wrap(BigInteger n){n&=uint.MaxValue;if(n>int.MaxValue)n-=BigInteger.One<<32;return (int)n;}
int[] edges=[int.MinValue,-101,-100,-1,0,1,99,100,int.MaxValue];
foreach(int value in edges)foreach(int flat in edges)foreach(int percent in edges){var m=new SkillModifierMap([new(2,695,4,4,flat,percent,1)]);int expected=Wrap((BigInteger)flat+Wrap((BigInteger)value*Wrap((BigInteger)100+percent))/100);Check(m.Adjust(2,695,4,value)==expected);Check(m.Adjust(1,695,4,value)==value);}
var map=new SkillModifierMap([new(2,695,4,88,3,10,1),new(2,701,4,4,1,0,0)]);
Check(map.Accumulate(new(695,695,0,2,4,7,-5,0)));Check(map.Inspect(2,695,4)==new ModifierEntry(2,695,4,4,17,0,3));
Check(map.Accumulate(new(695,0,701,2,4,1,2,0)));Check(map.Inspect(2,701,4)!.Value.FlatAt4==1);
Check(map.Accumulate(new(695,999,0,2,4,1,1,0)));Check(map.Inspect(2,999,4)==new ModifierEntry(2,999,4,4,1,1,1));
Check(!map.Accumulate(null));Check(map.Accumulate(new(1,2,3,9,4,1,1,0)));Check(map.Adjust(-1,695,4,123)==123);
var dir="docs/skill-effect-record-producer-20261108/source";var owner=new SkillEffectRecords(new byte[0x180e0],File.ReadAllBytes(dir+"/names-3.bin"),File.ReadAllBytes(dir+"/names-4.bin"),File.ReadAllBytes(dir+"/names-5.bin"));
using var rows=JsonDocument.Parse(File.ReadAllText("docs/skill695-source-records-20261108/generated.json"));
foreach(var row in rows.RootElement.GetProperty("rows").EnumerateArray())if(row.GetProperty("category").GetInt32()==3&&row.GetProperty("index").GetInt32()==1){int level=row.GetProperty("level").GetInt32();owner.Append(3,level,Encoding.ASCII.GetBytes(row.GetProperty("value").GetString()!));owner.WriteReachedZeroCoefficientFactor(level,0);var rec=owner.CopyRecord(0,level,0);int effect=BinaryPrimitives.ReadInt32LittleEndian(rec.AsSpan(0x3c));var modifiers=new SkillModifierMap([new(2,695,effect,effect,50,25,1)]);int adjusted=owner.ApplyReachedDamageFactorModifier(level,0,695,modifiers);Check(adjusted==2500*level+50);var after=owner.CopyRecord(0,level,0);for(int i=0;i<0x44;i++)Check(rec[i]==after[i]);}
Console.WriteLine(JsonSerializer.Serialize(new{checks,passed=true,realSkillRecords=20,modifierObservationsSynthetic=true,damageExecuted=false,hostIntegrated=false}));

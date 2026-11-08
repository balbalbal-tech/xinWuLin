using Jianxia2.SourceComponents;
using System.Text.Json;using System.Text;using System.Buffers.Binary;using System.Numerics;
int checks=0;void Check(bool b){checks++;if(!b)throw new Exception($"check {checks}");}
string names="docs/skill-effect-record-producer-20261108/source";
var n3=File.ReadAllBytes(names+"/names-3.bin");var n4=File.ReadAllBytes(names+"/names-4.bin");var n5=File.ReadAllBytes(names+"/names-5.bin");
SkillEffectRecords Make(byte[] image)=>new(image,n3,n4,n5);
var source=Make(new byte[0x180e0]);using var json=JsonDocument.Parse(File.ReadAllText("docs/skill695-source-records-20261108/generated.json"));
foreach(var row in json.RootElement.GetProperty("rows").EnumerateArray())if(row.GetProperty("category").GetInt32()==3&&row.GetProperty("index").GetInt32()==1)source.Append(3,row.GetProperty("level").GetInt32(),Encoding.ASCII.GetBytes(row.GetProperty("value").GetString()!));
for(int level=1;level<=20;level++)
{
 source.WriteReachedZeroCoefficientFactor(level,0);var record=source.CopyRecord(0,level,0);int effect=BinaryPrimitives.ReadInt32LittleEndian(record.AsSpan(0x3c));
 // Explicit nonempty synthetic modifier observation, not an inferred empty live NPC map.
 var modifier=new SkillModifierMap(new[]{new ModifierEntry(2,695,effect,effect,7,50,1)});int factor=source.ApplyReachedDamageFactorModifier(level,0,695,modifier);Check(factor==3000*level+7);
 foreach(short actorLevel in new short[]{short.MinValue,-1,0,1,99,short.MaxValue})
 {
  var before=source.CopyImage();var result=source.WriteReachedNonProxyProbability(level,0,4,actorLevel,80,5,int.MaxValue,int.MinValue);Check(result.ProbabilityAt40==100);
  var after=source.CopyImage();int at=0x1dd8+level*0x5a0;Check(BinaryPrimitives.ReadInt32LittleEndian(after.AsSpan(at+0x44))==factor);
  Check(before.AsSpan(0,at+0x40).SequenceEqual(after.AsSpan(0,at+0x40))&&before.AsSpan(at+0x44).SequenceEqual(after.AsSpan(at+0x44)));
 }
}
int Wrap(BigInteger value){value&=uint.MaxValue;return unchecked((int)(uint)value);}
int[] values={int.MinValue,-101,-1,0,1,99,100,101,int.MaxValue};var template=source.CopyImage();int offset=0x1dd8+0x5a0;
for(int t=0;t<729;t++)
{
 var image=(byte[])template.Clone();int[] p=Enumerable.Range(0,5).Select(i=>values[(t*(i+1)+i)%values.Length]).ToArray();for(int i=0;i<5;i++)BinaryPrimitives.WriteInt32LittleEndian(image.AsSpan(offset+i*4),p[i]);
 short actor=(short)(t%2==0?short.MinValue:short.MaxValue);int target=values[t%9],allowance=values[(t/9)%9],x=values[(t/81)%9],y=values[(t+3)%9];
 int diff=Wrap((BigInteger)actor-target);if(diff<0){diff=Wrap((BigInteger)diff+allowance);if(diff>0)diff=0;}
 int sum=Wrap((BigInteger)(Wrap((BigInteger)p[0]*x)/100)+Wrap((BigInteger)p[1]*diff)+(Wrap((BigInteger)p[2]*y)/100));
 int expected=Wrap((BigInteger)(Wrap((BigInteger)sum*p[3])/100)+p[4]);if(expected<0)expected=0;
 var actual=Make(image).WriteReachedNonProxyProbability(1,0,4,actor,target,allowance,x,y);Check(actual.LevelDifference==diff&&actual.ProbabilityAt40==expected);
}
var rejected=Make(template);try{rejected.WriteReachedNonProxyProbability(1,0,13,1,1,0,0,0);throw new Exception();}catch(NotSupportedException){checks++;}Check(rejected.CopyImage().SequenceEqual(template));
Console.WriteLine($"PASS {checks} checks;20 pinned695 Lua rows -> mutable factor/modifier/probability; not damage/Host.");

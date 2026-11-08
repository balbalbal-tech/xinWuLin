using Jianxia2.SourceComponents;
using System.Buffers.Binary;
int n=0;void Check(bool b){n++;if(!b)throw new Exception($"check {n}");}
byte[] raw=File.ReadAllBytes(args[0]);int[] sourceKeys={80,81,83,85,86,87};
for(int missing=-1;missing<6;missing++)
{
 var r=new BuffLevelRules();int calls=0;var stop=r.AppendPinnedOriginal(raw,id=>{calls++;return missing>=0&&id==sourceKeys[missing]?0:1;});Check(r.Count==(missing<0?6:0));Check(calls==(missing<0?6:missing+1));Check(stop==(missing<0?BuffRuleLoadStop.EndOfGroups:BuffRuleLoadStop.InvalidSkill));
}
var rules=new BuffLevelRules();rules.AppendPinnedOriginal(raw,_=>1);foreach(int k in sourceKeys)Check(rules.Contains(k));Check(!rules.Contains(695));Check(!rules.RequiresComparison(695,_=>0));Check(rules.RequiresComparison(695,_=>80)); // explicit unresolved family mapping
int read=0;var stop2=rules.AppendReachedGroups(i=>{read++;return i switch{0=>new[]{100,100},1=>new[]{101,102},2=>new[]{103},_=>null};},id=>id==102?0:1);Check(stop2==BuffRuleLoadStop.InvalidSkill&&read==2&&rules.Contains(100)&&!rules.Contains(101)&&!rules.Contains(103)&&rules.Count==7);
byte[] corrupt=(byte[])raw.Clone();corrupt[0]^=1;try{rules.AppendPinnedOriginal(corrupt,_=>1);throw new Exception();}catch(ArgumentException){Check(rules.Count==7);}
// Fixed original rule membership guards real held comparison, without inventing live metadata.
byte[] payload=new byte[160];BinaryPrimitives.WriteInt32LittleEndian(payload.AsSpan(4),10);var owner=new HeldEffectActivation();owner.AppendObserved(HeldEffectList.A98,new(payload){Skill18=80});
var candidate=new ActivationRecord(new byte[160]){Skill18=80};Check(rules.RequiresComparison(80,_=>0)&&owner.HasStrongerReached60b252(candidate,_=>0));
Console.WriteLine($"PASS {n} checks; six original keys, acceptance and family mapping remain explicit observations.");

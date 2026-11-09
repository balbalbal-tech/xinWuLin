using Jianxia2.SourceComponents;
using System.Numerics;
int checks=0;void Check(bool b){checks++;if(!b)throw new Exception($"check {checks}");}
long W(BigInteger x){var u=(x%((BigInteger)1<<64)+((BigInteger)1<<64))%((BigInteger)1<<64);return u>long.MaxValue?(long)(u-((BigInteger)1<<64)):(long)u;}
foreach(long amount in new[]{long.MinValue,long.MaxValue,-101L,-1L,0L,1L,1001L})
foreach(int coefficient in new[]{int.MinValue,-101,0,17,100,int.MaxValue})
foreach(int aa in new[]{-1,0,1,2})foreach(int a9 in new[]{-1,0,1,2})
{
 var target=new Target(new(){[0xaa]=aa,[0xa9]=a9,[0x43]=coefficient,[0x42]=coefficient,[0x1dd]=coefficient});
 var owner=new DamageCountedScaling(amount);owner.RunReached5ca10c(target);
 long expect=amount;var trace=new List<string>{"raa"};
 if(aa>0){expect=W((BigInteger)expect*unchecked(100+coefficient))/100;trace.AddRange(new[]{"r43","waa:-1:1"});}
 trace.Add("r1dd");if(coefficient>0){trace.Add("r1dd");expect=W((BigInteger)expect*unchecked(100-coefficient))/100;}
 trace.Add("ra9");if(a9>0){expect=W((BigInteger)expect*unchecked(100-coefficient))/100;trace.AddRange(new[]{"r42","wa9:-1:1"});}
 Check(owner.Amount==expect&&owner.Completed&&!owner.Faulted);Check(target.Trace.SequenceEqual(trace));
 Check(target.Values[0xaa]==(aa>0?aa-1:aa)&&target.Values[0xa9]==(a9>0?a9-1:a9));
 try{owner.RunReached5ca10c(target);throw new Exception("replayed");}catch(InvalidOperationException){checks++;}
}
var live=new Target(new(){[0xaa]=1,[0x43]=50,[0x1dd]=10,[0xa9]=1,[0x42]=20});
live.AfterWrite=id=>{if(id==0xaa)live.Values[0x1dd]=50;};
var chain=new DamageCountedScaling(101);chain.RunReached5ca10c(live);Check(chain.Amount==60&&live.Values[0xaa]==0&&live.Values[0xa9]==0);
var faultTarget=new Target(new(){[0xaa]=1,[0x43]=100}){AfterWrite=_=>throw new ApplicationException()};
var fault=new DamageCountedScaling(100);try{fault.RunReached5ca10c(faultTarget);}catch(ApplicationException){}
Check(fault.Faulted&&!fault.Completed&&fault.Amount==200&&faultTarget.Values[0xaa]==0);Check(faultTarget.Trace.Count==3);
Console.WriteLine($"PASS {checks}; reached amount, mutable counters, no HP/Host claim");
sealed class Target(Dictionary<int,int> values):ICountedDamageTarget
{
 public Dictionary<int,int> Values=values;public List<string>Trace=new();public Action<int>?AfterWrite;
 public int ReadAttribute(int id){Trace.Add($"r{id:x}");return Values.GetValueOrDefault(id);}
 // Explicit synthetic attribute owner, not the full original 60abe0 side effects.
 public void Write60abe0(int id,int value,int mode){Trace.Add($"w{id:x}:{value}:{mode}");Values[id]=unchecked(Values[id]+value);AfterWrite?.Invoke(id);}
}

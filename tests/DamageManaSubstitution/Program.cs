using Jianxia2.SourceComponents;
int checks=0;void Check(bool b){checks++;if(!b)throw new Exception($"check {checks}");}
DamageCountedScaling Begin(long amount){var o=new DamageCountedScaling(amount);o.RunReached5ca10c(new Target(new()));o.ContinueAt5ca2e9(11,_=>throw new Exception(),_=>throw new Exception(),()=>0,()=>0);o.ContinueAt5ca5fe(_=>0,_=>0,()=>null,_=>null,_=>99);return o;}
foreach(int b4 in new[]{-1,0,1,50,100})foreach(int b3 in new[]{-1,0,1,10,100})
foreach(int resist in new[]{0,50,100,200})foreach(int mana in new[]{0,5,1000})
{
 var target=new Target(new(){[0xb4]=b4,[0xb3]=b3,[0x1e5]=resist,[0xf]=mana});var o=Begin(1000);o.ContinueAt5ca8d1(target);
 long expected=1000;int? delta=null;
 if(b4>0&&b3>0){int adjusted=b4*(100-Math.Min(100,resist))/100;int cap=Math.Min(adjusted*1000/(10*b3),mana);expected-=cap*b3/10;delta=-cap;}
 Check(o.Amount==expected&&o.ManaDelta==delta&&o.ManaCompleted);Check(target.Trace.SequenceEqual(delta.HasValue?new[]{"rb4","rb3","r1e5","rf",$"wf:{delta}:1"}:new[]{"rb4","rb3"}));
 Check(target.Values[0xf]==mana+(delta??0));
}
// Rounding must occur in float before truncating, rather than integer percent math.
var rounded=new Target(new(){[0xb4]=16777217,[0xb3]=10,[0x1e5]=0,[0xf]=int.MaxValue});var big=Begin(100);big.ContinueAt5ca8d1(rounded);Check(big.ManaDelta==-16777216);
// CVTTSS2SI out-of-range result is MIN, then downstream arithmetic retains signed behavior.
var overflow=new Target(new(){[0xb4]=int.MaxValue,[0xb3]=10,[0x1e5]=int.MinValue,[0xf]=100});var edge=Begin(1);edge.ContinueAt5ca8d1(overflow);Check(edge.ManaDelta==21474836&&edge.Amount==21474837);
var f=new Target(new(){[0xb4]=50,[0xb3]=10,[0xf]=1000}){Fail=true};var failed=Begin(1000);try{failed.ContinueAt5ca8d1(f);}catch(ApplicationException){}
Check(failed.Faulted&&!failed.ManaCompleted&&failed.Amount==500&&f.Values[0xf]==500);
try{failed.ContinueAt5ca8d1(f);throw new Exception("replay");}catch(InvalidOperationException){checks++;}
Console.WriteLine($"PASS {checks}; ordered contiguous mana substitution, explicit synthetic target writer");
sealed class Target(Dictionary<int,int> values):ICountedDamageTarget
{
 public Dictionary<int,int>Values=values;public List<string>Trace=new();public bool Fail;
 public int ReadAttribute(int id){Trace.Add($"r{id:x}");return Values.GetValueOrDefault(id);}
 public void Write60abe0(int id,int value,int mode){Trace.Add($"w{id:x}:{value}:{mode}");Values[id]=unchecked(Values[id]+value);if(Fail)throw new ApplicationException();}
}

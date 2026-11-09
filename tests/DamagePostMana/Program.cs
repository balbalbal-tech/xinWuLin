using Jianxia2.SourceComponents;
int checks=0;void Check(bool b){checks++;if(!b)throw new Exception($"check {checks}");}
DamageCountedScaling Begin(long amount){var o=new DamageCountedScaling(amount);o.RunReached5ca10c(new Target(0,0,0));o.ContinueAt5ca2e9(11,_=>0,_=>0,()=>0,()=>0);o.ContinueAt5ca5fe(_=>0,_=>0,()=>null,_=>null,_=>99);if(o.NextBoundary==DamageAfterRandom.BeforePositiveEffectAt5ca8d1)o.ContinueAt5ca8d1(new Target(0,0,0));return o;}
foreach(long a in new[]{1L,5L,1000L,long.MaxValue})foreach(int b in new[]{int.MinValue,-100,-1,0,1,100,int.MaxValue})foreach(int current in new[]{-10,0,100})
{
 var o=Begin(a);var t=new Target(b,current,100);o.ContinueTo5cb2f0(null,t);int expected=current;
 if(b!=0){int d=unchecked((int)(unchecked(a*(long)b)/100));if(d==0)d=1;expected=unchecked(current+d);if(expected>100)expected=100;}
 Check(t.Current==expected&&o.Amount==a&&o.ReachedSeriesMatrix);Check(t.Trace[0]=="rb5"&&t.Trace.Count(x=>x=="rb5")== (b==0?1:2));
}
var bypass=Begin(-5);var untouched=new Target(100,1,100);bypass.ContinueTo5cb2f0(new object(),untouched);Check(bypass.ReachedSeriesMatrix&&untouched.Trace.Count==0);
var blocked=Begin(100);var blockedTarget=new Target(100,0,100);try{blocked.ContinueTo5cb2f0(new object(),blockedTarget);throw new Exception();}catch(NotSupportedException){}
Check(blocked.Faulted&&blockedTarget.Trace.Count==0&&!blocked.ReachedSeriesMatrix);
var reread=Begin(100);var live=new Target(100,0,10){SecondMaximum=7};reread.ContinueTo5cb2f0(null,live);Check(live.Current==7&&live.Trace.SequenceEqual(new[]{"rb5","rb5","wf:100:1","rf","re","re","wf:7:0"}));
Console.WriteLine($"PASS {checks}; explicit null-owner branch plus real ordered mana restoration dependency");
sealed class Target(int factor,int current,int max):ICountedDamageTarget
{
 public int Current=current;public List<string>Trace=new();public int?SecondMaximum;private int maxReads;
 public int ReadAttribute(int id){Trace.Add($"r{id:x}");return id switch{0xb5=>factor,0xf=>Current,0xe=>++maxReads>1?SecondMaximum??max:max,_=>0};}
 public void Write60abe0(int id,int value,int mode){Trace.Add($"w{id:x}:{value}:{mode}");Current=mode==0?value:unchecked(Current+value);}
}

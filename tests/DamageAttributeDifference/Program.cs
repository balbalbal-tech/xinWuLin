using Jianxia2.SourceComponents;
using System.Numerics;
int checks=0;void Check(bool b){checks++;if(!b)throw new Exception($"check {checks}");}
long W(BigInteger x,int width){var modulus=(BigInteger)1<<width;var u=(x%modulus+modulus)%modulus;return(long)(u>=(modulus>>1)?u-modulus:u);}
foreach(long initial in new[]{long.MinValue,long.MaxValue,-1001L,0L,1L,1001L})
foreach(int s in new[]{int.MinValue,-1,0,1,100,int.MaxValue})
foreach(int t in new[]{int.MinValue,0,50,int.MaxValue})
foreach(int kind in new[]{0,5})foreach(int effect in new[]{9,10,11,12,13})
{
 var owner=new DamageCountedScaling(initial);owner.RunReached5ca10c(new Empty());var trace=new List<string>();
 owner.ContinueAt5ca2e9(effect,id=>{trace.Add($"s{id:x}");return s;},id=>{trace.Add($"t{id:x}");return t;},()=>{trace.Add("tk");return kind;},()=>{trace.Add("sk");return kind;});
 long expected=initial;
 if(effect is 10 or 12 or 13){int diff=(int)W((BigInteger)s-t,32),sum=(int)W((BigInteger)Math.Max(0,diff)*5,32);int den=(int)W((BigInteger)sum+100,32);Check(den!=0);int q=(int)W((BigInteger)sum*(kind==5?300:2000),32)/den;expected=W((BigInteger)initial*(int)W((BigInteger)q+1000,32),64)/1000;Check(owner.DifferenceSum==sum);Check(trace.Take(10).SequenceEqual(Enumerable.Range(0,5).SelectMany(i=>new[]{$"s{0x191+2*i:x}",$"t{0x192+2*i:x}"})));Check(trace.Count==(kind==5?12:11));}
 else Check(trace.Count==0&&owner.DifferenceSum==null);
 Check(owner.Amount==expected&&owner.DifferenceCompleted&&!owner.Faulted);
}
var mutable=new Mutable();var combined=new DamageCountedScaling(1000);combined.RunReached5ca10c(mutable);
combined.ContinueAt5ca2e9(10,_=>mutable.Bonus,_=>0,()=>5,()=>5);
Check(combined.Amount==1650&&mutable.Counter==0); // 1500 then sum50 gives quotient100
var bad=new DamageCountedScaling(100);bad.RunReached5ca10c(new Empty());int[] values={int.MaxValue,int.MaxValue-98,0,0,0};
try{bad.ContinueAt5ca2e9(10,id=>values[(id-0x191)/2],_=>0,()=>5,()=>5);throw new Exception("divide accepted");}catch(NotSupportedException){}
Check(bad.Faulted&&bad.DifferenceSum==-100&&bad.Amount==100&&!bad.DifferenceCompleted);
try{bad.ContinueAt5ca2e9(11,_=>0,_=>0,()=>0,()=>0);throw new Exception("replay");}catch(InvalidOperationException){checks++;}
Console.WriteLine($"PASS {checks}; actual contiguous counted-to-difference owner, synthetic actor observations");
sealed class Empty:ICountedDamageTarget{public int ReadAttribute(int id)=>0;public void Write60abe0(int id,int value,int mode)=>throw new Exception();}

sealed class Mutable:ICountedDamageTarget{public int Counter=1,Bonus;public int ReadAttribute(int id)=>id==0xaa?Counter:id==0x43?50:0;public void Write60abe0(int id,int value,int mode){Counter+=value;Bonus=10;}}

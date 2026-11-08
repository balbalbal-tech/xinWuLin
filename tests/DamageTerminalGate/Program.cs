using Jianxia2.SourceComponents;
using System.Numerics;
int checks=0;
void Check(bool b){checks++;if(!b)throw new Exception($"check {checks}");}
long Wrap(BigInteger x){var u=(x%((BigInteger)1<<64)+((BigInteger)1<<64))%((BigInteger)1<<64);return u>long.MaxValue?(long)(u-((BigInteger)1<<64)):(long)u;}
foreach(long amount in new[]{long.MinValue,long.MaxValue,-1001L,-1L,0L,1L,2000L,40000L})
foreach(int threshold in new[]{int.MinValue,-1,0,1,50,100,101,int.MaxValue})
foreach(uint ticket in new uint[]{0,1,49,50,99})
foreach(int first in new[]{int.MinValue,-101,-100,0,100,int.MaxValue})
{
 var x=new DamageTerminalScale(amount);var trace=new List<string>();
 x.RunReached5cb7c1(7,()=>{trace.Add("prob");return threshold;},n=>{Check(n==100);trace.Add("rand");return ticket;},()=>{trace.Add("first");return first;},()=>{trace.Add("second");return 1173;});
 bool pass=(int)ticket<threshold;
 long a=pass?Wrap((BigInteger)amount*unchecked(100+first))/100:amount;
 long expected=Wrap((BigInteger)a*1173)/1000;if(expected<=0)expected=1;
 Check(x.Amount==expected);Check(x.FirstScaledLow32==unchecked((int)a));
 Check(x.ObservedFlag34C==(pass?1:7));Check(x.ReachedFlag34C==pass);
 Check(string.Join(',',trace)==(pass?"prob,rand,first,second":"prob,rand,second"));
 try{x.RunReached5cb7c1(0,()=>0,_=>0,()=>0,()=>0);throw new Exception("replay");}catch(InvalidOperationException){checks++;}
}
var fault=new DamageTerminalScale(100);
try{fault.RunReached5cb7c1(9,()=>100,_=>0,()=>100,()=>throw new ApplicationException());}catch(ApplicationException){}
Check(fault.GateFaulted&&fault.Amount==200&&fault.ObservedFlag34C==1);
try{fault.ApplyReachedSecondResult(1000);throw new Exception("fault replay");}catch(InvalidOperationException){checks++;}
Console.WriteLine($"PASS {checks} checks; explicit reached amounts, not source-to-HP damage");

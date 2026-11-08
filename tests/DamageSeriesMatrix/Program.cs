using Jianxia2.SourceComponents;
int checks=0;void Check(bool b){checks++;if(!b)throw new Exception($"check {checks}");}
DamageCountedScaling Begin(long amount){var o=new DamageCountedScaling(amount);o.RunReached5ca10c(new Empty());o.ContinueAt5ca2e9(11,_=>0,_=>0,()=>0,()=>0);o.ContinueAt5ca5fe(_=>0,_=>0,()=>null,_=>null,_=>99);if(o.NextBoundary==DamageAfterRandom.BeforePositiveEffectAt5ca8d1)o.ContinueAt5ca8d1(new Empty());o.ContinueTo5cb2f0(null,new Empty());return o;}
byte[] table=File.ReadAllBytes(args[0]);Check(table.Length==49);
foreach(int row in Enumerable.Range(0,7))foreach(int column in Enumerable.Range(0,7))foreach(int flag in new[]{0,1})foreach(long amount in new[]{-5000000000L,-101L,1L,1001L,5000000000L})
{
 var o=Begin(amount);int reads=0;o.ContinueAt5cb2f0(row,flag,table,id=>id==0x9c?row:0,id=>{Check(id==0x9b);reads++;return column;});
 int coefficient=table[row*7+column];long expected;
 if(flag!=0||row!=0&&row==column)expected=unchecked(amount*(long)coefficient)/100;
 else if(coefficient<=100)expected=unchecked((int)(unchecked(amount*(long)coefficient)/100));
 else{double v=((coefficient-100)*(row==0?0.6:0.4)+100.0)*(double)amount/100.0;expected=v>=2147483648.0||v< -2147483648.0?int.MinValue:(int)v;}
 Check(o.Amount==expected&&o.ReachedTerminalGate&&!o.Faulted);
 // Real composed endpoint: no injected amount between recovered matrix and gate.
 var terminal=new DamageTerminalScale(o.Amount);int samples=0;terminal.RunReached5cb7c1(0,()=>0,n=>{samples++;return 99;},()=>throw new Exception(),()=>1000);
 long terminalExpected=unchecked(expected*1000)/1000;if(terminalExpected<=0)terminalExpected=1;
 Check(terminal.Amount==terminalExpected&&samples==1);
}
var overrideOwner=Begin(1000);var trace=new List<string>();int count=0;
overrideOwner.ContinueAt5cb2f0(99,0,table,id=>{trace.Add($"s{id:x}");return ++count==1?1:200;},id=>{trace.Add($"t{id:x}");return 6;});Check(overrideOwner.Amount==2000&&trace.SequenceEqual(new[]{"t9b","s143","s143"}));
var unsupported=Begin(100);try{unsupported.ContinueAt5cb2f0(7,1,table,_=>0,_=>0);throw new Exception();}catch(NotSupportedException){}
Check(unsupported.Faulted&&!unsupported.ReachedTerminalGate);
Console.WriteLine($"PASS {checks}; original49-byte matrix to actual terminal gate, explicit actor observations");
sealed class Empty:ICountedDamageTarget{public int ReadAttribute(int id)=>0;public void Write60abe0(int i,int v,int m)=>throw new Exception();}

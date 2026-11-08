using Jianxia2.SourceComponents;
int checks=0; void Check(bool b){checks++;if(!b)throw new Exception("check "+checks);}
// Independent signed high-half multiply and shifts from the original instructions.
long Div100(long n){long high=(long)(((Int128)n*unchecked((long)0xa3d70a3d70a3d70bUL))>>64);return unchecked((unchecked(high+n)>>6)-(n>>63));}
long Div1000(long n){long high=(long)(((Int128)n*0x20c49ba5e353f7cfL)>>64);return unchecked((high>>7)-(n>>63));}
int[] factors={int.MinValue,int.MinValue+100,-1001,-101,-100,-99,-1,0,1,99,100,999,1000,1001,int.MaxValue-100,int.MaxValue};
long[] amounts={long.MinValue,long.MinValue+1,int.MinValue,-1001,-100,-1,0,1,99,100,999,1000,int.MaxValue,(long)int.MaxValue+1,long.MaxValue};
foreach(long amount in amounts)foreach(int first in factors)foreach(int second in factors){
 var s=new DamageTerminalScale(amount);long p=unchecked(amount*(long)unchecked(first+100));long expected=Div100(p);
 s.ApplyReachedFirstResult(first);Check(s.Amount==expected&&s.ReachedFlag34C);
 long q=unchecked(expected*(long)second);long final=Div1000(q);if(final<=0)final=1;
 s.ApplyReachedSecondResult(second);Check(s.Amount==final&&s.FirstScaledLow32==unchecked((int)expected));
}
var owner=new DamageTerminalScale(1001);bool blocked=false;try{owner.ApplyReachedSecondResult(1000);}catch(InvalidOperationException){blocked=true;}Check(blocked&&owner.Amount==1001);
owner.ApplyReachedFirstResult(50);Check(owner.Amount==1501);owner.ApplyReachedSecondResult(500);Check(owner.Amount==750);
blocked=false;try{owner.ApplyReachedFirstResult(0);}catch(InvalidOperationException){blocked=true;}Check(blocked&&owner.Amount==750);
blocked=false;try{owner.ApplyReachedSecondResult(1000);}catch(InvalidOperationException){blocked=true;}Check(blocked&&owner.Amount==750);
Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(new{checks,passed=true,originalInstructionOracle=true,upstreamAmountSynthetic=true,hostIntegrated=false}));

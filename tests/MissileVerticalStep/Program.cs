using Jianxia2.SourceComponents;
using System.Text.Json;
int checks=0;
void Check(bool value){checks++;if(!value)throw new Exception("check "+checks);}
int[] heights=[int.MinValue,int.MinValue+1,-181,-1,0,1,179,180,181,int.MaxValue-127,int.MaxValue];
foreach(int h in heights)for(int v=0;v<256;v++)for(int a=0;a<256;a++)
{
 var input=new MissileVerticalFields(h,(byte)v,(byte)a);
 var result=MissileVerticalStep.Evaluate(input);
 // Independent wider-integer oracle, modulo 2^32 then signed interpretation.
 long sum=(long)h+(v<128?v:v-256);
 long bits=((sum%4294967296L)+4294967296L)%4294967296L;
 long signed=bits>=2147483648L?bits-4294967296L:bits;
 int expected=v==0?h:(int)Math.Max(signed,0);
 byte velocity=(byte)(v==0?v:(v-a+256)%256);
 Check(result.Fields==new MissileVerticalFields(expected,velocity,(byte)a));
 Check(result.Wrote0cAnd14==(v!=0));
}
// Conditional supplied states, NOT a claim of source table initialization or frame count.
foreach(var sample in new[]{(v:-60,n:3),(v:-36,n:5),(v:-18,n:10)})
{
 var s=new MissileVerticalFields(180,unchecked((byte)sample.v),0);
 for(int i=0;i<sample.n;i++)s=MissileVerticalStep.Evaluate(s).Fields;
 Check(s.Field0c==0);
}
var stopped=new MissileVerticalFields(-1,0,255);
Check(MissileVerticalStep.Evaluate(stopped)==new MissileVerticalResult(stopped,false));
Console.WriteLine(JsonSerializer.Serialize(new{checks,passed=true,scope="conditional active-callback raw-field leaf only"}));

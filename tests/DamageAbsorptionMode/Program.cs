using Jianxia2.SourceComponents;
int checks=0;void Check(bool b){checks++;if(!b)throw new Exception("check "+checks);}
int[] edges={int.MinValue,-1,0,1,int.MaxValue};
foreach(int a in edges)foreach(int b in edges)foreach(int c in edges)foreach(int d in edges){var o=new DamageAbsorption(0,255,11,22);o.WriteReachedComparedMode(a,b,c,d);Check(o.Target1250==(unchecked(a-b)<unchecked(c-d)?1:0));}
foreach(byte old in new byte[]{0,1,2,255})foreach(int mode in new[]{int.MinValue,-1,0,1,2,int.MaxValue})foreach(int result in new[]{int.MinValue,-1,0,1,int.MaxValue}){
 var o=new DamageAbsorption(0,old,11,22);int calls=0;
 o.WriteReachedSelectedMode(mode,p=>{calls++;Check(p==50);return result;});
 byte expected=mode==0?(byte)0:mode==1?(byte)1:result!=0?(byte)1:old;
 Check(o.Target1250==expected);Check(calls==((mode==0||mode==1)?0:1));
 var r=o.ApplyReachedPostScale(10,5,0);Check(r.Amount==(expected<=1?1:5));Check(o.Reserve172==(expected==0?7:11));Check(o.Reserve173==(expected==1?18:22));
}
var held=new DamageAbsorption(0,255,10,10);held.WriteReachedSelectedMode(2,_=>0);Check(held.ApplyReachedPostScale(10,8,0).Amount==8);
held.WriteReachedComparedMode(0,0,1,0);Check(held.ApplyReachedPostScale(10,8,0).Amount==1&&held.Reserve173==3);
held.WriteReachedSelectedMode(2,_=>0);Check(held.Target1250==1);Check(held.ApplyReachedPostScale(10,5,0).Amount==2&&held.Reserve173==0);
Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(new{checks,passed=true,sameHeldModeAndAbsorption=true,localsAndProbabilitySynthetic=true,hostIntegrated=false}));

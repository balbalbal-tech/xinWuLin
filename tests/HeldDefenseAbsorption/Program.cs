using Jianxia2.SourceComponents;
using System.Text.Json;
int checks=0;void Check(bool b){checks++;if(!b)throw new Exception("check "+checks);}
int[] seed=new int[0x174];seed[0x172]=30;seed[0x173]=60;
var owner=new NonPlayerDefenseRefresh(seed);int calls=0;int Source(){calls++;return 10;}
owner.WriteReachedDefendSeries(6,0,0);owner.RefreshReachedNonPlayer(new(4,20,10,0));
var one=owner.ApplyReachedAbsorption(10,20,0,Source);Check(one.Amount==1&&owner.ReadAttribute(0x172)==1&&calls==1);
owner.WriteReachedDefendSeries(6,1,0);owner.RefreshReachedNonPlayer(new(4,20,10,0));
var two=owner.ApplyReachedAbsorption(10,20,0,Source);Check(two.Amount==19&&owner.ReadAttribute(0x172)==0&&calls==1);
Check(seed[0x172]==30); // snapshot isolation, no external alias
int[] defenses={-1,0,5,6,7};int[] reserves={int.MinValue,-1,0,1,20,int.MaxValue};long[] amounts={long.MinValue,-1,0,1,2,20,int.MaxValue,long.MaxValue};int[] sourceValues={int.MinValue,-1,0,1,int.MaxValue};
foreach(int defense in defenses)foreach(int reserve in reserves)foreach(long amount in amounts)foreach(int source in sourceValues)foreach(byte mode in new byte[]{0,1,2,255})foreach(int effect in new[]{10,11}){
 int[] attrs=new int[0x174];attrs[0x9b]=defense;attrs[0x172]=reserve;attrs[0x173]=reserve;
 var target=new NonPlayerDefenseRefresh(attrs);var reference=new DamageAbsorption(defense,mode,reserve,reserve);int reads=0;
 var got=target.ApplyReachedAbsorption(effect,amount,mode,()=>{reads++;return source;});var want=reference.ApplyReachedPostScale(effect,amount,source);
 Check(got.Amount==want.Amount&&got.WrittenAttribute==want.WrittenAttribute&&got.WriterValue==want.WriterValue&&got.WriterMode==want.WriterMode);
 Check(target.ReadAttribute(0x172)==reference.Reserve172&&target.ReadAttribute(0x173)==reference.Reserve173);
 Check(reads==((effect==10&&defense==6)?1:0));
}
bool rejected=false;var shortOwner=new NonPlayerDefenseRefresh(new int[0x2c4/4]);try{shortOwner.ApplyReachedAbsorption(10,20,0,()=>throw new Exception());}catch(ArgumentException){rejected=true;}Check(rejected);
Console.WriteLine(JsonSerializer.Serialize(new{checks,passed=true,sameHeldAttributes=true,templateObservationSynthetic=true,processedAmountSynthetic=true,hostIntegrated=false}));

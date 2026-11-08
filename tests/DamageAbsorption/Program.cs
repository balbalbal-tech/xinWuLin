using Jianxia2.SourceComponents;
int checks=0;void Check(bool b){checks++;if(!b)throw new Exception("check "+checks);}
foreach(int effect in new[]{10,11})foreach(int kind in new[]{5,6,7})foreach(byte mode in new byte[]{0,1,2,255})foreach(int reserve in new[]{int.MinValue,-1,0,1,99,100,int.MaxValue})foreach(long input in new[]{long.MinValue,-1L,0,1,2,99,100,(long)int.MaxValue+1,long.MaxValue})foreach(int bonus in new[]{int.MinValue,-1,0,1,int.MaxValue}){
 var o=new DamageAbsorption(kind,mode,reserve,reserve);var r=o.ApplyReachedPostScale(effect,input,bonus);
 long amount=effect==10&&kind==6?unchecked(input+bonus):input;
 long consumed=amount>1&&mode<2&&reserve>0?Math.Min((long)reserve,amount-1):0;
 Check(r.Amount==amount-consumed);Check(o.Reserve172==(mode==0?reserve-consumed:reserve));Check(o.Reserve173==(mode==1?reserve-consumed:reserve));
 if(consumed>0){Check(r.WrittenAttribute==(mode==0?0x172:0x173));Check(r.WriterMode==(consumed==reserve?0:1));}else Check(r.WrittenAttribute==null);
}
var shield=new DamageAbsorption(0,0,30,90);Check(shield.ApplyReachedPostScale(10,20,0)==new AbsorptionResult(1,0x172,-19,1));Check(shield.Reserve172==11);
Check(shield.ApplyReachedPostScale(10,12,0)==new AbsorptionResult(1,0x172,0,0));Check(shield.Reserve172==0&&shield.Reserve173==90);
// Actual held arithmetic -> held absorption -> existing bucket and HP writer.
var scale=new DamageTerminalScale(120);scale.ApplyReachedFirstResult(0);scale.ApplyReachedSecondResult(1000);
var absorber=new DamageAbsorption(6,1,500,30);var tail=absorber.ApplyReachedPostScale(10,scale.Amount,10);Check(tail.Amount==100&&absorber.Reserve173==0);
var hp=new FiniteHpAttributeWriter(new(100,0,0,0,0,0,0));var bucket=new LifeDamageBucket(hp,0,0,0);bucket.StageReachedLifeTail(10,tail.Amount,2000);Check(bucket.ApplyReachedHpWriter().Written&&hp.Hp2==0);
Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(new{checks,passed=true,heldAbsorptionToHp=true,upstreamAmountAndNpcSynthetic=true,hostIntegrated=false}));

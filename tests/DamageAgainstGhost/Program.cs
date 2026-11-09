using Jianxia2.SourceComponents;
int checks=0;void Check(bool b){checks++;if(!b)throw new Exception("check "+checks);}
int[] values={int.MinValue,int.MinValue+1,-100,-1,0,1,100,int.MaxValue-1,int.MaxValue};
foreach(int old in values)foreach(int value in values)foreach(int mode in new[]{int.MinValue,-1,0,1,int.MaxValue}){
 var o=new DamageAgainstGhost(old);o.ApplyReachedEffect(value,mode);int delta=mode==0?value:unchecked(-value);
 long wide=(long)old+delta;int expected=(int)Math.Clamp(wide,int.MinValue,int.MaxValue);Check(o.Attribute94==expected);
 foreach(int defense in new[]{5,6,7})foreach(int effect in new[]{10,11}){
  var target=new DamageAbsorption(defense,255,0,0);var r=target.ApplyReachedPostScale(effect,100,o.Attribute94);
  Check(r.Amount==(defense==6&&effect==10?100L+expected:100));
 }
}
var held=new DamageAgainstGhost(7);held.ApplyReachedEffect(10,0);Check(held.Attribute94==17);held.ApplyReachedEffect(10,1);Check(held.Attribute94==7);
held.ApplyReachedEffect(int.MinValue,-1);Check(held.Attribute94==int.MinValue+7);
held.ApplyReachedEffect(int.MinValue,1);Check(held.Attribute94==int.MinValue);
Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(new{checks,passed=true,producerToAbsorptionComposed=true,initialNpcAndEffectSynthetic=true,hostIntegrated=false}));

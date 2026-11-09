using Jianxia2.SourceComponents;
using System.Text.Json;
int checks=0;void Check(bool b){checks++;if(!b)throw new Exception("check "+checks);}
int[] values={int.MinValue,-1,0,1,2,20,int.MaxValue};int[] beforeValues={int.MinValue,int.MinValue+1,-100,-1,0,1,100,int.MaxValue-1,int.MaxValue};
foreach(int attr in new[]{0x172,0x173})foreach(int before in beforeValues)foreach(int value in values)foreach(int mode in new[]{int.MinValue,-1,0,1,int.MaxValue}){
 var attrs=new int[0x174];attrs[attr]=before;var owner=new NonPlayerDefenseRefresh(attrs);var result=owner.ApplyReachedReserveEffect(attr,value,mode);
 long wide=(long)before+(mode==0?(long)value:-(long)value);int expected=value<=0?before:(int)Math.Clamp(wide,int.MinValue,int.MaxValue);bool clamped=value>0&&mode!=0&&expected<0;if(clamped)expected=0;
 Check(owner.ReadAttribute(attr)==expected&&result.After==expected);Check(result.Applied==(value>0)&&result.ClampedAfterRemoval==clamped);Check(owner.ReadAttribute(attr==0x172?0x173:0x172)==0);
}
var held=new NonPlayerDefenseRefresh(new int[0x174]);held.ApplyReachedReserveEffect(0x172,50,0);held.ApplyReachedReserveEffect(0x173,100,0);
Check(held.ApplyReachedAbsorption(10,20,0,()=>throw new Exception()).Amount==1);Check(held.ReadAttribute(0x172)==31);
held.ApplyReachedReserveEffect(0x172,50,1);Check(held.ReadAttribute(0x172)==0&&held.ReadAttribute(0x173)==100);
Check(held.ApplyReachedAbsorption(10,20,0,()=>throw new Exception()).Amount==20);
Check(held.ApplyReachedAbsorption(11,120,1,()=>throw new Exception()).Amount==20&&held.ReadAttribute(0x173)==0);
held.ApplyReachedReserveEffect(0x173,100,1);Check(held.ReadAttribute(0x173)==0); // removal is subtract-then-clamp, not restoration
var negative=new NonPlayerDefenseRefresh(Enumerable.Repeat(-100,0x174).ToArray());negative.ApplyReachedReserveEffect(0x172,20,0);Check(negative.ReadAttribute(0x172)==-80); // add does not clamp negative existing state
Console.WriteLine(JsonSerializer.Serialize(new{checks,passed=true,producerAbsorptionRemovalSameOwner=true,effectValueSynthetic=true,hostIntegrated=false}));

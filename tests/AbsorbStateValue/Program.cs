using Jianxia2.SourceComponents;
using System.Text.Json;
int checks=0;void Check(bool b){checks++;if(!b)throw new Exception("check "+checks);}
int DivideNative32(int v){long prod=(long)v*0x51eb851f;return unchecked((int)((prod>>32)>>5)-(v>>31));}
long DivideNative64(long v){Int128 product=(Int128)v*unchecked((long)0xa3d70a3d70a3d70bUL);long high=(long)(product>>64);return unchecked((high+v)>>6)-(v>>63);}
int[] values={int.MinValue,-500000,-1,0,1,500000,int.MaxValue};int[] kinds={int.MinValue,7,8,9,10,11,12,13,14,int.MaxValue};
foreach(int effect in new[]{0x172,0x173})foreach(int value in values)foreach(int setting in values)foreach(int penalty in values)foreach(int kind in kinds){
 var attrs=new int[0x174];attrs[0x4e]=setting;attrs[0x4f]=setting;attrs[0x4b]=setting;var target=new NonPlayerDefenseRefresh(attrs);
 int expected=kind>=8&&kind<=13?DivideNative32(unchecked(value*unchecked(100+setting-penalty))):unchecked((int)DivideNative64((long)value*unchecked(100-penalty)));
 int got=target.PrepareReachedAbsorbStateValue(effect,value,kind,penalty);Check(got==expected);Check(target.ReadAttribute(effect)==0);
}
var owner=new NonPlayerDefenseRefresh(new int[0x174]);int prepared=owner.PrepareReachedAbsorbStateValue(0x172,500000,0,20);Check(prepared==400000&&owner.ReadAttribute(0x172)==0);
// Separate reached activation, not an automatic shortcut across registration gates.
int separatelyObservedAcceptedValue=400000;owner.ApplyReachedReserveEffect(0x172,separatelyObservedAcceptedValue,0);Check(owner.ApplyReachedAbsorption(10,100000,0,()=>throw new Exception()).Amount==1);Check(owner.ReadAttribute(0x172)==300001);
owner.ApplyReachedReserveEffect(0x172,separatelyObservedAcceptedValue,1);Check(owner.ReadAttribute(0x172)==0);
Check(owner.PrepareReachedAbsorbStateValue(0x172,int.MaxValue,8,0)!=owner.PrepareReachedAbsorbStateValue(0x172,int.MaxValue,0,0));
Console.WriteLine(JsonSerializer.Serialize(new{checks,passed=true,processedRecordSynthetic=true,registrationNotExecuted=true,hostIntegrated=false}));

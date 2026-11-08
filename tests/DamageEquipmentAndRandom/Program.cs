using Jianxia2.SourceComponents;
int checks=0;void Check(bool b){checks++;if(!b)throw new Exception($"check {checks}");}
DamageCountedScaling Begin(long amount,int effect){var o=new DamageCountedScaling(amount);o.RunReached5ca10c(new Empty());o.ContinueAt5ca2e9(effect,_=>0,_=>0,()=>0,()=>0);return o;}
foreach(long amount in new[]{long.MinValue,long.MaxValue,-5L,0L,1L,5L,1001L})
foreach(int half in new[]{int.MinValue,0,1,100,int.MaxValue})
foreach(int twice in new[]{int.MinValue,0,1,100,int.MaxValue})
foreach(uint ticket in new uint[]{0,99})foreach(int effect in new[]{9,10,11,12})
{
 var trace=new List<string>();var o=Begin(amount,effect);long before=o.Amount;
 o.ContinueAt5ca5fe(id=>{trace.Add($"s{id:x}");return 0;},id=>{trace.Add($"t{id:x}");return id==0xdf?half:twice;},()=>throw new Exception("owner skipped"),_=>throw new Exception("item skipped"),n=>{Check(n==100);trace.Add("rand");return ticket;});
 long expected=before;if((int)ticket<Math.Max(0,half))expected/=2;if((int)ticket<twice)expected=unchecked(expected<<1);
 Check(o.Amount==expected&&o.EquipmentCompleted);Check(o.NextBoundary==(expected>0&&effect is 9 or 10 or 11?DamageAfterRandom.BeforePositiveEffectAt5ca8d1:DamageAfterRandom.BypassTo5cb2f0));
 Check(string.Join(',',trace)==(effect==11?"tdf,se0,rand,t18b,rand":"se2,s90,tdf,se0,rand,t18b,rand"));
}
foreach(byte type in new byte[]{0,1,31,32,33,255})
{
 var item=new Item(type);var o=Begin(100,10);int ownerCalls=0;
 o.ContinueAt5ca5fe(id=>id switch{0xe2=>10,0x90=>50,0x33=>-1,0x91=>0,_=>0},id=>id==0xe1?3:0,()=>{ownerCalls++;return new Owner();},id=>{Check(id==27);return item;},_=>99);
 Check(o.Amount==(type==1?157:150)&&ownerCalls==1&&item.Reads==2);
}
var fault=Begin(100,10);try{fault.ContinueAt5ca5fe(id=>id==0xe2?20:0,_=>throw new ApplicationException(),()=>new Owner(),_=>new Item(1),_=>0);}catch(ApplicationException){}
Check(fault.Faulted&&fault.Amount==120&&!fault.EquipmentCompleted);
try{fault.ContinueAt5ca5fe(_=>0,_=>0,()=>null,_=>null,_=>0);throw new Exception("replay");}catch(InvalidOperationException){checks++;}
Console.WriteLine($"PASS {checks}; contiguous finite amount to original post-RNG boundary");
sealed class Empty:ICountedDamageTarget{public int ReadAttribute(int id)=>0;public void Write60abe0(int id,int v,int m)=>throw new Exception();}
sealed class Owner:IDamageEquipmentOwner{public int Query76997c(int selector)=>selector==2?27:throw new Exception();}
sealed class Item(byte type):IDamageEquipmentItem{public int Reads;public byte ReadType74cf86(){Reads++;return type;}}

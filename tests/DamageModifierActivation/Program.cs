using Jianxia2.SourceComponents;
using System.Buffers.Binary;
int n=0;void C(bool b){n++;if(!b)throw new Exception($"check {n}");}
var rules=DamageModifierAdmission.FromFixedRuleSource(File.ReadAllBytes(args[0]));
byte[] Item(int id,int value){byte[] b=new byte[8];BinaryPrimitives.WriteInt16LittleEndian(b,(short)id);BinaryPrimitives.WriteInt32LittleEndian(b.AsSpan(4),value);return b;}
int Pack(int k,int v)=>unchecked(k<<16|v);
var items=new List<byte>();foreach(int id in new[]{368,369,445,446})
{
 var admitted=rules.PrepareAcceptedItem(id,Pack(695,20),100,0,()=>0,_=>0,true,Item(id,0))!;
 C(BinaryPrimitives.ReadInt32LittleEndian(admitted.AsSpan(4))==Pack(695,20));items.AddRange(admitted);
}
int clears=0;var target=new DamageModifierMaps(_=>0,(id,v,m)=>{C(id==0x12b&&v==2&&m==0);clears++;});
var record=ActivationRecord.CreateReached70f453(items.ToArray(),4,695);
var held=new HeldEffectActivation();held.AppendObserved(HeldEffectList.A98,record);
void Run(bool removal)
{
 var dispatch=new DamageModifierDispatch(record.Items3C.Span,4,removal,target,rules,2);
 while(dispatch.Stop!=ModifierDispatchStop.PostLoop)
 {C(dispatch.Stop==ModifierDispatchStop.Ready);dispatch.DispatchCurrent(_=>1,_=>1);if(!removal){C(dispatch.Stop==ModifierDispatchStop.PostHandler);dispatch.ContinueFixedSourceTail();}}
 C(dispatch.Index==4);
}
// Explicit reached item-loop callback: context/entry gates and later post-loop
// work are NOT claimed by this harness or by the held owner setting Active36.
held.EnableReached60dbae(_=>null,_=>0,_=>Run(false));
foreach(int offset in new[]{0x990,0x9c0,0x9f0,0xa20})C(target.Read4f3770(offset,695)==20);
C(record.Active36==1);held.DisableReached60d976(_=>Run(true));
foreach(int offset in new[]{0x990,0x9c0,0x9f0,0xa20})C(target.Contains4f3858(offset,695)&&target.Read4f3770(offset,695)==0);
C(record.Active36==0&&clears==4);
var absent=new DamageModifierMaps(_=>0,(_,_,_)=>{});var revoke=new DamageModifierDispatch(Item(368,Pack(695,5)),1,true,absent,rules,2);revoke.DispatchCurrent(_=>1,_=>throw new Exception());C(absent.Read4f3770(0x990,695)==-5&&revoke.Stop==ModifierDispatchStop.PostLoop);
var unknown=new DamageModifierDispatch(Item(367,20),1,false,target,rules,2);unknown.DispatchCurrent(_=>1,_=>1);C(unknown.Stop==ModifierDispatchStop.UnknownBinding&&unknown.Index==0);
var bad=new DamageModifierDispatch(Item(368,Pack(695,5)),1,false,target,rules,2);try{bad.DispatchCurrent(_=>throw new ApplicationException(),_=>1);}catch(ApplicationException){}C(bad.Stop==ModifierDispatchStop.Faulted);
foreach(int id in new[]{-1,0,642}){var skip=new DamageModifierDispatch(Item(id,5),1,false,target,rules,2);skip.DispatchCurrent(_=>throw new Exception(),_=>throw new Exception());C(skip.Stop==ModifierDispatchStop.PostLoop);}
Console.WriteLine($"PASS {n}; fixed-source368 admission + owned four-handler item activation/removal; explicit loop-entry/post-loop and Host boundaries");

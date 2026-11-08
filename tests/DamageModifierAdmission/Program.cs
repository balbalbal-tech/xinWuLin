using Jianxia2.SourceComponents;
using System.Buffers.Binary;
int n=0;void C(bool b){n++;if(!b)throw new Exception($"check {n}");}
byte[] source=File.ReadAllBytes(args[0]);var gate=DamageModifierAdmission.FromFixedRuleSource(source);
foreach(int id in new[]{369,445,446})foreach(int time in new[]{int.MinValue,-1,0,1,int.MaxValue})foreach(int v in new[]{int.MinValue,-1,0,1,int.MaxValue})
{
 int value=v,duration=time;C(gate.Admit710f22(id,true,ref value,ref duration));C(value==v&&duration==time);
 C(!gate.Admit710f22(id,false,ref value,ref duration));C(value==v&&duration==time);
}
source[0]^=1;bool denied=false;try{DamageModifierAdmission.FromFixedRuleSource(source);}catch(NotSupportedException){denied=true;}C(denied);
var items=new List<byte>();
foreach(int id in new[]{369,445,446})
{
 byte[] item=new byte[8];BinaryPrimitives.WriteInt16LittleEndian(item,(short)id);item[2]=0xa5;item[3]=0x5a;
 var accepted=gate.PrepareAcceptedItem(id,154665060,100,50,()=>0,_=>throw new Exception(),true,item)!;
 C(accepted[2]==0xa5&&accepted[3]==0x5a);C(BinaryPrimitives.ReadInt32LittleEndian(accepted.AsSpan(4))==(id==369?154665060:77332530));items.AddRange(accepted);
 C(gate.PrepareAcceptedItem(id,154665060,100,50,()=>0,_=>0,false,item)==null);
}
// Explicit reached constructor boundary: not a claim that unimplemented duration
// routing between accepted STATE items and70f453 was executed.
var record=ActivationRecord.CreateReached70f453(items.ToArray(),3,695);
C(record.Count34==3&&record.Items3C.Span[..24].SequenceEqual(items.ToArray()));
var held=new HeldEffectActivation();int calls=0;
// Explicit reached new-registration domain with observed empty mutex list and
// absent target player. CD4 starts0, so append/mark does not activate handlers.
var stop=held.RegisterNewReached60b7d0(HeldEffectList.A98,record,1,0,_=>null,_=>throw new Exception(),(_,_)=>0,_=>1,(_,_)=>throw new Exception(),()=>null,_=>calls++);
C(stop==NewRegistrationStop.Returned60c601&&held.HasRegistrationMarkBB8(695));C(record.Active36==0&&calls==0);
Console.WriteLine($"PASS {n}; fixed source admission and preserved accepted items -> explicit reached constructor/registration; activation and Host not claimed");

using Jianxia2.SourceComponents;
using System.Buffers.Binary;
int n=0;void Check(bool b){n++;if(!b)throw new Exception($"check {n}");}
for(int active=0;active<256;active++)for(int count=0;count<256;count++)
{
 var owner=new HeldEffectActivation();var record=new ActivationRecord([],(byte)active){Count34=(byte)count};owner.AppendObserved(HeldEffectList.A98,record);int calls=0;
 owner.DisableReached60d976(c=>{calls++;Check(owner.CD4==0&&record.Active36==0);Check(c.SignedCount==(count<128?count:count-256)&&c.Stack10==1&&c.Stack18 is null&&c.Stack20==0);});Check(calls==(active==0?0:1));Check(record.Active36==0);
 owner.DisableReached60d976(_=>throw new Exception("replayed removal"));
}
var live=new HeldEffectActivation();var sequence=new List<int>();ActivationRecord Rec(int id)=>new([],1){Skill18=id};
live.AppendObserved(HeldEffectList.A98,Rec(1));live.AppendObserved(HeldEffectList.AC8,Rec(3));live.AppendObserved(HeldEffectList.B58,Rec(4));
live.DisableReached60d976(c=>{sequence.Add(c.Record.Skill18);if(c.Record.Skill18==1)live.AppendObserved(HeldEffectList.A98,Rec(2));});Check(sequence.SequenceEqual(new[]{1,2,3,4}));
var faulty=new HeldEffectActivation();var a=Rec(1);var b=Rec(2);faulty.AppendObserved(HeldEffectList.A98,a);faulty.AppendObserved(HeldEffectList.A98,b);
try{faulty.DisableReached60d976(_=>throw new ApplicationException());}catch(ApplicationException){Check(faulty.Faulted&&a.Active36==0&&b.Active36==1);}
try{faulty.EnableReached60dbae(_=>null,_=>0,_=>{});throw new Exception();}catch(InvalidOperationException){Check(true);}
// Known reached reserve handlers composed with actual held flags, NOT a claim of full dispatch.
var target=new NonPlayerDefenseRefresh(new int[0x174]);var cycle=new HeldEffectActivation();
byte[] items=new byte[8];BinaryPrimitives.WriteInt16LittleEndian(items,0x172);BinaryPrimitives.WriteInt32LittleEndian(items.AsSpan(4),500);
var effect=new ActivationRecord(items){Skill18=695,Count34=1};cycle.AppendObserved(HeldEffectList.A98,effect);
void Apply(ActivationCall c)=>target.ApplyReachedReserveEffect(0x172,500,0);
void Revoke(DeactivationCall c)=>target.ApplyReachedReserveEffect(0x172,500,1);
cycle.EnableReached60dbae(_=>null,_=>0,Apply);Check(target.ReadAttribute(0x172)==500);
target.ApplyReachedAbsorption(10,101,0,()=>0);Check(target.ReadAttribute(0x172)==400);
cycle.DisableReached60d976(Revoke);Check(target.ReadAttribute(0x172)==0&&effect.Active36==0);
cycle.DisableReached60d976(_=>throw new Exception());Check(target.ReadAttribute(0x172)==0);
// Explicit stand-in for the REQUIRED middle recomputation. Never automatically re-enable.
target.ApplyReachedReserveEffect(0x172,7,0);
cycle.EnableReached60dbae(_=>null,_=>0,Apply);Check(target.ReadAttribute(0x172)==507&&effect.Active36==1);
Console.WriteLine($"PASS {n} checks; state retained, no unlink, full revoke and NPC pool are explicit boundaries.");

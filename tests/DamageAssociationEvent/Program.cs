using Jianxia2.SourceComponents;
int checks=0;void C(bool b){checks++;if(!b)throw new Exception($"check {checks}");}
foreach(int index in new[]{-1,0,1,65535})foreach(bool exists in new[]{false,true})foreach(byte level in new byte[]{0,1,127,128,255})
{
 var r=new DamageAssociationRegistration();var source=new Npc();var target=new Npc();r.RunReached94f49e(target,source,new(),1,65535,level,new byte[84],new byte[68]);r.ContinueAt94f5b7(new Owner(),1,(_,_)=>{},(_,_)=>throw new Exception());int lookups=0,dispatches=0;
 r.ContinueEventAt94f60e(selector=>{C(selector==11);return index;},id=>{lookups++;C(id==index);return exists?new object():null;},a=>{dispatches++;C(a.SkillId==65535&&a.SignedLevel==unchecked((sbyte)level)&&a.EventType==10&&a.Extra0==-1&&a.Extra1==-1&&ReferenceEquals(a.Source,source)&&ReferenceEquals(a.Target,target));});
 C(lookups==(index>0?1:0)&&dispatches==(index>0&&exists?1:0));C(r.ReachedCallerReturn1&&r.EventDispatched868b00==(dispatches==1));
 try{r.ContinueEventAt94f60e(_=>1,_=>new(),_=>{});throw new Exception();}catch(InvalidOperationException){checks++;}
}
var failure=new DamageAssociationRegistration();failure.RunReached94f49e(new Npc(),new Npc(),new(),1,1,1,new byte[84],new byte[68]);failure.ContinueAt94f5b7(new Owner(),0,(_,_)=>{},(_,_)=>{});try{failure.ContinueEventAt94f60e(_=>1,_=>new(),_=>throw new ApplicationException());}catch(ApplicationException){}C(failure.Faulted&&!failure.ReachedCallerReturn1&&!failure.EventDispatched868b00);
Console.WriteLine($"PASS {checks}; same registration identity→selector11 gate→exact868b00 arguments; no live equipment/Host");
sealed class Npc:IAssociationNewNpc{public int ReadIndex4d48bc()=>1;public int ReadIdentity4b9eca()=>2;public void WriteOwnerIndexE8(int v){}public void WriteOwnerIdentityEc(int v){}}
sealed class Owner:IAssociationCapacityOwner{public byte? ReadNpcD2After4e3452()=>null;public int ReadCapacity68e0()=>100;public void WriteCapacity68e0(int v){}public int ReadMaximum68e4()=>100;public int ReadClient2fc()=>1;}

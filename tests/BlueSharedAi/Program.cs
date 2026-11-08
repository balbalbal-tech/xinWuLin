using Jianxia2.SourceComponents;
int n=0;void C(bool b){n++;if(!b)throw new Exception($"check {n}");}
var registry=new BlueSharedAiRegistry();int calls=0;object context=new();
foreach(int index in new[]{1,3,4,5,6,7,10})
{
 var ai=new BlueSharedAi(index,(self,ctx)=>{C(ReferenceEquals(ctx,context));C(((BlueSharedAi)self).Parameter8==index);calls++;});
 C(ai.Parameter8==-1&&ai.InitializeE0b932(1,999)==0&&ai.Parameter8==-1);registry.InstallReachedConstructed(ai);C(ai.Parameter8==index&&ReferenceEquals(ai,registry.LookupObserved(index)));
 ai.ReadVirtual30()(ai);C(ai.Parameter8==index);
}
var one=new Owner{Ai=registry.LookupObserved(3),Context=context};var two=new Owner{Ai=registry.LookupObserved(3),Context=context};C(ReferenceEquals(one.Ai,two.Ai));
int frame=10;C(BlueAiUpdate.Run58b392(one,()=>frame)==1&&one.Last==10);C(BlueAiUpdate.Run58b392(two,()=>frame)==1&&calls==2);
one.Interval=5;frame=15;C(BlueAiUpdate.Run58b392(one,()=>frame)==0&&calls==2);frame=16;C(BlueAiUpdate.Run58b392(one,()=>frame)==1&&calls==3);
foreach(bool haveAi in new[]{false,true})foreach(bool haveContext in new[]{false,true})
{
 var o=new Owner{Ai=haveAi?registry.LookupObserved(1):null,Context=haveContext?context:null};int reads=0;C(BlueAiUpdate.Run58b392(o,()=>++reads==1?20:21)==1&&o.Last==21&&reads==2);C(o.AiReads==(haveAi&&haveContext?3:1)&&o.ContextReads==(haveAi?(haveContext?2:1):0));
}
var wrap=new Owner{Last=int.MaxValue,Interval=0};C(BlueAiUpdate.Run58b392(wrap,()=>int.MinValue)==1&&wrap.Last==int.MinValue);
var negative=new Owner{Last=0,Interval=-1};C(BlueAiUpdate.Run58b392(negative,()=>-1)==0);
var failed=new Owner{Last=0,Ai=new BlueSharedAi(3,(_,_)=>throw new ApplicationException()),Context=context};bool threw=false;try{BlueAiUpdate.Run58b392(failed,()=>10);}catch(ApplicationException){threw=true;}C(threw&&failed.Last==0);
// One NPC's AI replacement uses the same global identity, not a new object.
var slot=new Slot{Ai=registry.LookupObserved(1)};NpcBlueTail.Replace58b1bcMode0(slot,registry.LookupObserved(3));C(ReferenceEquals(slot.Ai,one.Ai));
// NEW synthetic dependency smoke test: real bounded parser, not a host stub.
var template=new NpcTemplateRawTable(System.Text.Encoding.ASCII.GetBytes("h\n"+new string('\t',15)+"12;34\t56\n"),false);
var attack=NpcAttackTemplateSource.ReadReachedRow(template,1);
C(attack.Physical68==(34<<16)+12);C(attack.Magic6c==56);
C(!Jianxia2.BusinessHost.SourceMonsterDropCountText.TryParse(new string('1',64),out _));
C(!Jianxia2.BusinessHost.SourceMonsterDropCountText.TryParse("非ASCII",out _));
Console.WriteLine($"PASS {n}; seven reached shared AI projections -> initialized identity -> unsigned update gate/actual callback; e09052 and Host unresolved");
sealed class Owner:IBlueUpdateOwner{public int Last,Interval,AiReads,ContextReads;public IBlueUpdateObject?Ai;public object?Context;public int ReadLastFrame0()=>Last;public int ReadInterval1c()=>Interval;public IBlueUpdateObject?ReadAiA8(){AiReads++;return Ai;}public object?ReadContextB8(){ContextReads++;return Context;}public void WriteLastFrame0(int v)=>Last=v;}
sealed class Slot:IBlueAiSlot{public IBlueAiObject?Ai;public IBlueAiObject?ReadCurrentA8()=>Ai;public void WriteCurrentA8(IBlueAiObject?v)=>Ai=v;}

using Jianxia2.SourceComponents;
int n=0;void C(bool b){n++;if(!b)throw new Exception($"check {n}");}
byte[] raw=File.ReadAllBytes("docs/npc-blue-movement-execution-20261108/blue_boss_settings.original.txt");C(Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(raw)).ToLowerInvariant()=="7c25abfa00225963e451e267026e1efc4828b20b8bc7d130cf668e340967900c");
var table=new NpcTemplateRawTable(raw,false);
for(int row=1;row<table.RowCount;row++)
{
 ushort Read(int column){table.TryReadCell(row,column,out var v);return unchecked((ushort)NpcDefendTemplateLookup.ReadReachedIntegerCell(true,v.Span,0));}
 ushort Word(int offset)=>Read(offset switch{4=>2,6=>3,8=>4,0x14=>10,_=>throw new Exception()});
 var owner=new Npc();var replacement=new Ai();owner.Slot.Current=new Ai();var old=owner.Slot.Current;
 var attributes=new DamageModifierMaps(id=>owner.Fields.GetValueOrDefault(id),(id,v,m)=>owner.Fields[id]=v);
 NpcBlueAttributes.RunReached90632a(attributes,o=>Read(o switch{2=>1,0xc=>6,0xe=>7,0x10=>8,0x12=>9,_=>throw new Exception()}),owner);
 int selected=-1;NpcBlueTail.RunReached90663a(owner,Word,i=>{selected=i;return replacement;});
 C(owner.Exp==unchecked(100*(100+Word(4)))/100);C(Word(6)==5&&selected==3&&ReferenceEquals(owner.Slot.Current,replacement));
 C(old.Calls==1&&owner.Slot.Reads==3);C(owner.Fields[0x1220]==5&&!owner.Fields.ContainsKey(0xf18));
}
int[] mapping={-1,1,5,6,4,3,7,10};
foreach(int selector in new[]{0,1,2,3,4,5,6,7,8,65535})
{
 var owner=new Npc();int index=-1;NpcBlueTail.RunReached90663a(owner,o=>o==6?(ushort)selector:(ushort)0,i=>{index=i;return null;});
 C(index==(selector<8?mapping[selector]:-1));C(owner.Slot.Writes==(selector is >=1 and <=7?1:0));
}
var fail=new Npc();var oldFail=new Ai{Fail=true};fail.Slot.Current=oldFail;bool failed=false;try{NpcBlueTail.RunReached90663a(fail,o=>o==4?(ushort)50:o==6?(ushort)1:o==0x14?(ushort)2:(ushort)9,_=>null);}catch(ApplicationException){failed=true;}
C(failed&&fail.Exp==150&&fail.Fields[0x1220]==2&&ReferenceEquals(fail.Slot.Current,oldFail)&&!fail.Fields.ContainsKey(0xf18));
var a=new Ai();var b=new Ai();var changingSlot=new Slot{ObservedReads=new Queue<Ai?>(new[]{a,a,b})};NpcBlueTail.Replace58b1bcMode0(changingSlot,null);C(a.Calls==0&&b.Calls==1&&changingSlot.Writes==1);
var changed=new Npc{Exp=int.MaxValue};int dropReads=0,speedReads=0;NpcBlueTail.RunReached90663a(changed,o=>o switch{4=>65535,6=>0,0x14=>(ushort)(++dropReads==1?1:2),8=>(ushort)(++speedReads==1?1:3),_=>throw new Exception()},_=>throw new Exception());C(changed.Fields[0x1220]==2&&changed.Fields[0xf18]==3);C(changed.Exp==unchecked(int.MaxValue*65635)/100);
Console.WriteLine($"PASS {n}; 99 original rows -> experience/drop/AI replacement/attack speed; old slot callback retained, no live AI registry/Host");
sealed class Ai:IBlueAiObject{public int Calls;public bool Fail;public Action<IBlueAiObject>ReadVirtual30()=>target=>{((Ai)target).Calls++;if(Fail)throw new ApplicationException();};}
sealed class Slot:IBlueAiSlot{public Ai?Current;public Queue<Ai?>?ObservedReads;public int Reads,Writes;public IBlueAiObject?ReadCurrentA8(){Reads++;return ObservedReads is not null?ObservedReads.Dequeue():Current;}public void WriteCurrentA8(IBlueAiObject?v){Writes++;Current=(Ai?)v;}}
sealed class Npc:IBlueTailNpc,IBlueAttributeFields{public int Exp=100;public Slot Slot=new();public Dictionary<int,int>Fields=new();public int ReadExperience12e4()=>Exp;public void WriteExperience12e4(int v)=>Exp=v;public void WriteDword(int o,int v)=>Fields[o]=v;public void WriteWord(int o,ushort v)=>Fields[o]=v;public IBlueAiSlot AiEf8=>Slot;}

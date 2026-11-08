using Jianxia2.SourceComponents;
using System.Security.Cryptography;
int n=0;void C(bool b){n++;if(!b)throw new Exception($"check {n}");}
byte[] raw=File.ReadAllBytes("server-business/Online/CombatTestMap/Resources/npcs.original.txt");
C(Convert.ToHexString(SHA256.HashData(raw)).ToLowerInvariant()=="914d9c98314152137be8bb196849efd6bae02d0ce95cbeedba2d60a2f01b8e47");
var table=new NpcTemplateRawTable(raw,false);int bound=0;
for(int row=1;row<table.RowCount;row++)
{
 if(!table.TryReadCell(row,0,out var name)||name.IsEmpty||name.Length>63)continue;
 var t=NpcTemplateMovement.ReadReachedRow(table,row);if(t.Kind44==5)continue;
 var fields=new Dictionary<int,int>();var log=new List<int>();var calls=new Calls{Kind=t.Kind44};
 var owner=new DamageModifierMaps(id=>fields.GetValueOrDefault(id),(id,v,m)=>{fields[id]=v;log.Add(id);});
 NpcTemplateMovement.BindReached5ad5fb(t,b=>{calls.D5=b;log.Add(0xd5);},()=>calls.D5,owner);
 C(log.SequenceEqual(new[]{0xd5,0x99,0x9a}));C(fields[0x99]==unchecked((sbyte)t.Speed4e)&&fields[0x9a]==fields[0x99]);
 DamageIllusionRefresh.Run60a824(owner,calls);C(fields[0x9a]==0&&fields[0x99]==Math.Max(1,(int)unchecked((sbyte)t.Speed4e)));bound++;
 // Current mutable byte, not the original template, controls subsequent ordinary refresh.
 calls.D5=200;DamageIllusionRefresh.Run60a824(owner,calls);C(fields[0x99]==1);
}
foreach(int val in new[]{-1,0,127,128,255,256})
{
 var t=new NpcTemplateRawTable(System.Text.Encoding.ASCII.GetBytes($"name\tk\ta\tb\tc\ts\nx\t2\t\t\t\t{val}\n"),false);
 var p=NpcTemplateMovement.ReadReachedRow(t,1);C(p.Speed4e==unchecked((byte)val));
}
byte live=0;var writes=new Dictionary<int,int>();
NpcTemplateMovement.BindReached5ad5fb(new(2,10),b=>live=b,()=>live,new DamageModifierMaps(_=>0,(id,v,m)=>{writes[id]=v;if(id==0x99)live=255;}));
C(writes[0x99]==10&&writes[0x9a]==-1);
bool rejected=false;try{NpcTemplateMovement.BindReached5ad5fb(new(5,17),_=>throw new Exception(),()=>throw new Exception(),new DamageModifierMaps(_=>0,(_,_,_)=>throw new Exception()));}catch(NotSupportedException){rejected=true;}C(rejected);
Console.WriteLine($"PASS {n}; {bound} original reached row projections -> mutable D5 -> original60a824; no full template manager/NPC construction/Host");
sealed class Calls:IDamageIllusionRefreshCalls
{
 public int Kind;public byte D5;
 public int ReadNpcField(int o)=>o switch{0x15c=>Kind,0xd5=>D5,0xe8=>0,_=>throw new Exception()};
 public int ReadGlobal(int o)=>throw new Exception();public IIllusionLinkedNpc?Lookup4bb42e(int i)=>throw new Exception();
 public object?Resolve5ffb94()=>null;public int Index4b9edc(object p)=>throw new Exception();public void EventB101da(int t,int a,int z)=>throw new Exception();
}

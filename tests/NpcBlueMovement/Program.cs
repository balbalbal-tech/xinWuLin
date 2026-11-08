using Jianxia2.SourceComponents;
using System.Security.Cryptography;
int n=0;void C(bool b){n++;if(!b)throw new Exception($"check {n}");}
byte[] raw=File.ReadAllBytes("docs/npc-blue-movement-execution-20261108/blue_boss_settings.original.txt");
C(Convert.ToHexString(SHA256.HashData(raw)).ToLowerInvariant()=="7c25abfa00225963e451e267026e1efc4828b20b8bc7d130cf668e340967900c");
var table=new NpcTemplateRawTable(raw,false);C(table.RowCount==100);
byte[] npcBytes=File.ReadAllBytes("server-business/Online/CombatTestMap/Resources/npcs.original.txt");C(Convert.ToHexString(SHA256.HashData(npcBytes)).ToLowerInvariant()=="914d9c98314152137be8bb196849efd6bae02d0ce95cbeedba2d60a2f01b8e47");
var npcTable=new NpcTemplateRawTable(npcBytes,false);
int npcRow=1;while(true){var p=NpcTemplateMovement.ReadReachedRow(npcTable,npcRow);npcTable.TryReadCell(npcRow,0,out var name);if(!name.IsEmpty&&p.Kind44==0)break;npcRow++;}
var original=NpcTemplateMovement.ReadReachedRow(npcTable,npcRow);
for(int row=1;row<table.RowCount;row++)
{
 ushort word=NpcBlueMovement.ReadReachedMoveSpeed(table,row);C(word==0);
 byte d5=0;var f=new Dictionary<int,int>();var trace=new List<string>();
 var owner=new DamageModifierMaps(id=>f.GetValueOrDefault(id),(id,v,m)=>{f[id]=v;trace.Add($"w{id:x}");});
 NpcTemplateMovement.BindReached5ad5fb(original,b=>d5=b,()=>d5,owner);trace.Clear();
 NpcBlueMovement.ApplyReached9062be(()=>{trace.Add("d5");return d5;},()=>{trace.Add("word");return word;},b=>{trace.Add("set");d5=b;},owner);
 C(trace.SequenceEqual(new[]{"d5","word","set","d5","w99","d5","w9a"}));C(d5==original.Speed4e);
 DamageIllusionRefresh.Run60a824(owner,new Calls(()=>d5));C(f[0x99]==Math.Max(1,(int)unchecked((sbyte)d5))&&f[0x9a]==0);
}
foreach(byte initial in new byte[]{0,127,128,255})foreach(ushort add in new ushort[]{0,1,127,256,65535})
{
 byte d5=initial;var f=new Dictionary<int,int>();var owner=new DamageModifierMaps(_=>0,(id,v,m)=>f[id]=v);
 NpcBlueMovement.ApplyReached9062be(()=>d5,()=>add,b=>d5=b,owner);C(d5==unchecked((byte)(initial+add)));C(f[0x99]==unchecked((sbyte)d5)&&f[0x9a]==f[0x99]);
}
foreach(int input in new[]{-1,0,65535,65536})
{
 var observed=new NpcTemplateRawTable(System.Text.Encoding.ASCII.GetBytes($"MoveSpeed\n{input}\n"),false);
 C(NpcBlueMovement.ReadReachedMoveSpeed(observed,1)==unchecked((ushort)input));
}
byte changing=10;var writes=new Dictionary<int,int>();NpcBlueMovement.ApplyReached9062be(()=>changing,()=>1,b=>changing=b,new DamageModifierMaps(_=>0,(id,v,m)=>{writes[id]=v;if(id==0x99)changing=255;}));C(writes[0x99]==11&&writes[0x9a]==-1);
Console.WriteLine($"PASS {n}; 99 original selected-row observations -> mutable D5 byte addition -> original refresh; selector extra slot/Host unresolved");
sealed class Calls(Func<byte> read):IDamageIllusionRefreshCalls{public int ReadNpcField(int o)=>o==0x15c?0:o==0xd5?read():throw new Exception();public int ReadGlobal(int o)=>throw new Exception();public IIllusionLinkedNpc?Lookup4bb42e(int i)=>throw new Exception();public object?Resolve5ffb94()=>null;public int Index4b9edc(object p)=>throw new Exception();public void EventB101da(int t,int a,int z)=>throw new Exception();}

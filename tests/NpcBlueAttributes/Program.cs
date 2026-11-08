using Jianxia2.SourceComponents;
using System.Security.Cryptography;
int n=0;void C(bool b){n++;if(!b)throw new Exception($"check {n}");}
byte[] raw=File.ReadAllBytes("docs/npc-blue-movement-execution-20261108/blue_boss_settings.original.txt");C(Convert.ToHexString(SHA256.HashData(raw)).ToLowerInvariant()=="7c25abfa00225963e451e267026e1efc4828b20b8bc7d130cf668e340967900c");
var table=new NpcTemplateRawTable(raw,false);var columns=new Dictionary<int,int>{{2,1},{0xc,6},{0xe,7},{0x10,8},{0x12,9}};
for(int row=1;row<table.RowCount;row++)
{
 ushort Word(int offset){table.TryReadCell(row,columns[offset],out var cell);return unchecked((ushort)NpcDefendTemplateLookup.ReadReachedIntegerCell(true,cell.Span,0));}
 var f=new Dictionary<int,int>{{1,100},{0x1b,40},{0x1a,30},{0x1f,20},{0x1e,10},{0x21,50},{0x20,25}};var original=new Dictionary<int,int>(f);var fields=new Fields();
 var owner=new DamageModifierMaps(id=>f.GetValueOrDefault(id),(id,v,m)=>f[id]=v);byte d5=8;
 NpcBlueMovement.ApplyReached9062be(()=>d5,()=>NpcBlueMovement.ReadReachedMoveSpeed(table,row),b=>d5=b,owner);
 NpcBlueAttributes.RunReached90632a(owner,Word,fields);C(d5==8&&f[0x99]==8&&f[0x9a]==8);
 foreach(var pair in new[]{(1,2),(0x1b,0x10),(0x1a,0x12),(0x1f,0xc),(0x1e,0xc),(0x21,0xe),(0x20,0xe)})C(f[pair.Item1]==unchecked(original[pair.Item1]*(100+Word(pair.Item2)))/100);
 C(f[2]==f[1]&&fields.D[0x1808]==f[1]);C(fields.W[0x1820]==unchecked((ushort)f[0x1b]));C(fields.D[0x1814]==f[0x1f]&&fields.D[0x1824]==f[0x20]);
}
// Writer effects are reread for attack caches, but life and defence use original local results.
var state=new Dictionary<int,int>{{1,123},{0x1b,70000},{0x1a,-123},{0x1f,int.MaxValue},{0x1e,-101},{0x21,99},{0x20,1}};var cache=new Fields();var log=new List<string>();
var own=new DamageModifierMaps(id=>{log.Add($"r{id:x}");return state.GetValueOrDefault(id);},(id,v,m)=>{log.Add($"w{id:x}");state[id]=unchecked(v+7);});
NpcBlueAttributes.RunReached90632a(own,o=>{log.Add($"p{o:x}");return 1;},cache);
C(cache.D[0x1808]==124&&state[1]==131&&state[2]==131);C(cache.W[0x1820]==unchecked((ushort)70700));C(cache.D[0x1814]==state[0x1f]&&cache.D[0x1810]==state[0x1e]);
C(state[0x1f]==unchecked(int.MaxValue*101)/100+7&&cache.D[0x181c]==-124);
C(log.IndexOf("r1f")<log.IndexOf("r1e")&&log.IndexOf("w1e")<log.IndexOf("w1f"));C(log.Count(x=>x=="pc")==2&&log.Count(x=>x=="pe")==2);
Console.WriteLine($"PASS {n}; 99 original blue rows -> ordered wrap32 attribute scaling/caches; stops90663a before experience/AI, no Host");
sealed class Fields:IBlueAttributeFields{public Dictionary<int,int>D=new();public Dictionary<int,ushort>W=new();public void WriteDword(int o,int v)=>D[o]=v;public void WriteWord(int o,ushort v)=>W[o]=v;}

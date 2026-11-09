using Jianxia2.SourceComponents;
using System.Text.Json;
using System.Security.Cryptography;
int checks=0;void C(bool b){checks++;if(!b)throw new Exception($"check {checks}");}
string dir=args[0];byte[] raw=File.ReadAllBytes(Path.Combine(dir,"corpse_revival.original.txt"));
byte[] prefix=System.Text.Encoding.ASCII.GetBytes($"blob {raw.Length}\0");C(Convert.ToHexString(SHA1.HashData(prefix.Concat(raw).ToArray())).ToLowerInvariant()=="81fa1b4784d39b491213bea3c47a21a3a383cda2");
var owner=new DamageAssociationClasses();var rows=System.Text.Encoding.Latin1.GetString(raw).Split(new[]{"\r\n"},StringSplitOptions.RemoveEmptyEntries);var columns=rows[0].Split('\t');int nameIndex=Array.IndexOf(columns,"NpcTemplateName"),typeIndex=Array.IndexOf(columns,"CorpseType");
using var expected=JsonDocument.Parse(File.ReadAllText(Path.Combine(dir,"expected.json")));var expectedRows=expected.RootElement.GetProperty("entries").EnumerateArray().ToArray();
C(expectedRows.Length==175&&rows.Length==176);
for(int i=1;i<rows.Length;i++){var fields=rows[i].Split('\t');byte[] name=System.Text.Encoding.Latin1.GetBytes(fields[nameIndex]);uint key=owner.AssignReached94ca38(name,int.Parse(fields[typeIndex]));C(key==Convert.ToUInt32(expectedRows[i-1].GetProperty("key").GetString(),16));C(owner.Read5d716e(unchecked((int)key))==int.Parse(fields[typeIndex]));}
C(owner.Count==174);int before=owner.Count;C(owner.Read5d716e(0)==-1&&owner.Count==before);
C(DamageAssociationClasses.NameKey4b306a("ABC"u8)==DamageAssociationClasses.NameKey4b306a("abc\0ignored"u8));C(DamageAssociationClasses.NameKey4b306a(new byte[]{128})==0x92345f43);C(DamageAssociationClasses.NameKey4b306a([])==0);
uint overwritten=owner.AssignReached94ca38("A"u8,258);owner.AssignReached94ca38("a"u8,255);C(owner.Read5d716e((int)overwritten)==-1);
// Drive the existing nonempty held damage branch using actual source class keys.
int[] keys=new int[3];foreach(var row in expectedRows){int type=row.GetProperty("corpse_type").GetInt32();keys[type]=unchecked((int)Convert.ToUInt32(row.GetProperty("key").GetString(),16));}
for(int group=0;group<3;group++)
{
 var o=new DamageCountedScaling(101);var empty=new Empty();o.RunReached5ca10c(empty);o.ContinueAt5ca2e9(11,_=>0,_=>0,()=>0,()=>0);o.ContinueAt5ca5fe(_=>0,_=>0,()=>null,_=>null,_=>99);o.ContinueAt5ca8d1(empty);
 var npc=new Npc();o.ContinueNonNullHeldAt5caa7b(new Entries(keys[group]),_=>100,owner.Read5d716e,_=>npc,(_,packet,_)=>C(packet[9]==2));C(o.Amount==0&&npc.Hp==899&&o.ReachedTeamDistribution);
}
Console.WriteLine($"PASS {checks}; 175 original byte names,174 keys, three original classes drive held execution; no live NPC binding");
sealed class Empty:ICountedDamageTarget{public int ReadAttribute(int id)=>0;public void Write60abe0(int i,int v,int m)=>throw new Exception();}
sealed class Entries(int key):IHeldDamageEntries{public int ReadCount52cf82()=>1;public HeldDamageEntry ReadEntry52cfbc(int i)=>new(1,key);}
sealed class Npc:IHeldDamageNpc{public int Hp=1000;public int ReadIdentity4b9eca()=>1;public void Write60abe0(int a,int v,int m){if(a!=2||m!=1)throw new Exception();Hp+=v;}}

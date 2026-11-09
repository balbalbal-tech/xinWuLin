using Jianxia2.SourceComponents;
using System.Buffers.Binary;
using System.Security.Cryptography;
int n=0;void C(bool b){n++;if(!b)throw new Exception($"check {n}");}
byte[] raw=File.ReadAllBytes("server-business/Online/CombatTestMap/Resources/npcs.original.txt");
C(Convert.ToHexString(SHA256.HashData(raw)).ToLowerInvariant()=="914d9c98314152137be8bb196849efd6bae02d0ce95cbeedba2d60a2f01b8e47");
var table=new NpcTemplateRawTable(raw,false);int physicalRow=2;while(!table.TryReadCell(physicalRow-1,0,out var cell)||cell.IsEmpty)physicalRow++;
var selected=MissileNpcTemplateRow.ResolveReached6ab184(new Rows(physicalRow),1,table)!.Value;
var o=new Owner();var calls=new Calls(o);int result=MissileNpcLifetimeBinding.BindReached6ab2f7(o,selected.Name32,-10,20,7,calls);
C(result==1);C(o.Read(0xec)==111&&o.Read(0xe8)==222);C(o.Read(0x98)==-10&&o.Read(0x9c)==20);C(o.Read(0x1840)==136);
C(o.Log.Take(4).SequenceEqual(new[]{"guid","write:ec:111","index","write:e8:222"}));
C(o.Log.TakeLast(3).SequenceEqual(new[]{"frame","selector:20:7","write:1840:136"}));
for(int i=0;i<o.Bytes.Length;i++)
 if(!(i>=0xac&&i<=0xcb)&&!(i>=0xe8&&i<0xf0)&&!(i>=0x98&&i<0xa0)&&!(i>=0x1840&&i<0x1844))C(o.Bytes[i]==0x5a);
int nul=Array.IndexOf(selected.Name32,(byte)0);C(o.Bytes.AsSpan(0xac,nul).SequenceEqual(selected.Name32.AsSpan(0,nul)));C(o.Bytes.AsSpan(0xac+nul,32-nul).ToArray().All(b=>b==0));
foreach(int d in new[]{-1,0,1,int.MinValue,int.MaxValue})
{ o=new();calls=new(o){Duration=d,Frame=int.MaxValue};MissileNpcLifetimeBinding.BindReached6ab2f7(o,selected.Name32,1,2,-3,calls);C(o.Read(0x1840)==unchecked(int.MaxValue+d*18)); }
// Embedded NUL must zero-pad even when later source bytes are nonzero.
byte[] embedded=Enumerable.Repeat((byte)65,32).ToArray();embedded[1]=0;embedded[31]=0;
o=new();calls=new(o);MissileNpcLifetimeBinding.BindReached6ab2f7(o,embedded,1,2,1,calls);C(o.Bytes[0xac]==65);C(o.Bytes.AsSpan(0xad,31).ToArray().All(b=>b==0));
// Exceptions preserve completed writes, do not fabricate a lifetime or roll back earlier fields.
o=new();calls=new(o){FailSelector=true};try{MissileNpcLifetimeBinding.BindReached6ab2f7(o,selected.Name32,4,5,2,calls);throw new Exception();}catch(InvalidOperationException){C(o.Read(0xec)==111&&o.Read(0x98)==4);C(o.Read(0x1840)==0x5a5a5a5a);}
o=new();calls=new(o);try{MissileNpcLifetimeBinding.BindReached6ab2f7(o,new byte[31],0,0,1,calls);throw new Exception();}catch(ArgumentException){C(o.Log.Count==0);}
Console.WriteLine($"PASS {n} checks; original physical row name -> explicit observed NPC fields; construction/registration/Host not executed");
class Rows(int row):IMissileNpcEffectRows{public int ReadCount(int l)=>1;public int ReadRecordDword(int l,int i,int f)=>f==0x3c?0x25b:row;}
class Owner:IMissileCreatedNpc
{
 public byte[]Bytes=Enumerable.Repeat((byte)0x5a,0x1850).ToArray();public List<string>Log=new();
 public int Read(int o)=>BinaryPrimitives.ReadInt32LittleEndian(Bytes.AsSpan(o,4));
 public void WriteDword(int o,int v){Log.Add($"write:{o:x}:{v}");BinaryPrimitives.WriteInt32LittleEndian(Bytes.AsSpan(o,4),v);}
 public void WriteByte(int o,byte v){Log.Add($"byte:{o:x}:{v}");Bytes[o]=v;}
}
class Calls(Owner owner):IMissileNpcLifetimeCalls
{
 public int Frame=100,Duration=2;public bool FailSelector;
 public int CasterGuid4b9eca(){owner.Log.Add("guid");return 111;}
 public int CasterIndex4b9edc(){owner.Log.Add("index");return 222;}
 public int ReadGlobalFrame1c(){owner.Log.Add("frame");return Frame;}
 public int OriginalSkillVirtual20(int s,int l){owner.Log.Add($"selector:{s}:{l}");Frame=999;if(FailSelector)throw new InvalidOperationException();return Duration;}
}

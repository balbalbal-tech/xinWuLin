using Jianxia2.SourceComponents;
using System.Buffers.Binary;
using System.Text;
int checks=0;void Check(bool b){checks++;if(!b)throw new Exception("check "+checks);}
int R(byte[] b,int at)=>BinaryPrimitives.ReadInt32LittleEndian(b.AsSpan(at,4));
var dir="docs/skill-effect-record-producer-20261108/source";
SkillEffectRecords Make(){var b=Enumerable.Repeat((byte)0x5a,0x180e0).ToArray();foreach(int offset in new[]{0x1d84,0x93f8,0x10a6c})Array.Clear(b,offset,0x54);return new(b,File.ReadAllBytes(dir+"/names-3.bin"),File.ReadAllBytes(dir+"/names-4.bin"),File.ReadAllBytes(dir+"/names-5.bin"));}
foreach(int category in new[]{3,4,5})foreach(int level in new[]{0,1,20}){
 var p=Make();var before=p.CopyImage();Check(p.Append(category,level,Encoding.ASCII.GetBytes(",,common_probability,,,1, -2,+3x,nonnumeric,5,6,7,8,9,10,11,12,13,14,15,999")));
 Check(p.Count(category-3,level)==1);var r=p.CopyRecord(category-3,level,0);Check(R(r,0x3c)==(category==5?578:0));
 for(int i=0;i<15;i++)Check(R(r,i<10?0x14+4*i:4*(i-10))==(i==1?-2:i==3?0:i+1));
 Check(r.Skip(0x40).All(x=>x==0x5a));
 Check(p.Append(category,level,"unknown,7"u8));r=p.CopyRecord(category-3,level,1);Check(R(r,0x3c)==0x5a5a5a5a&&R(r,0x14)==7&&R(r,0x18)==0x5a5a5a5a);
 for(int i=2;i<20;i++)Check(p.Append(category,level,"common_probability"u8));var full=p.CopyImage();Check(!p.Append(category,level,"common_probability,9"u8)&&full.SequenceEqual(p.CopyImage()));
}
var q=Make();Check(q.Append(5,3,"imme_life_point_add,2147483647,-2147483648\0,66"u8));var rr=q.CopyRecord(-1,3,0);Check(R(rr,0x3c)==579&&R(rr,0x14)==int.MaxValue&&R(rr,0x18)==int.MinValue&&R(rr,0x1c)==0x5a5a5a5a);
var saved=q.CopyImage();bool blocked=false;try{q.Append(3,0,"common_probability,2147483648"u8);}catch(OverflowException){blocked=true;}Check(blocked&&saved.SequenceEqual(q.CopyImage()));
Check(!q.Append(2,0,"common_probability"u8));
Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(new{checks,passed=true,originalNamesUsed=true,productionSkillStringsLoaded=false,hostIntegrated=false}));

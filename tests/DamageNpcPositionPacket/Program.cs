using Jianxia2.SourceComponents;
using System.Buffers.Binary;
int checks=0;void C(bool b){checks++;if(!b)throw new Exception($"check {checks}");}
foreach(int cx in new[]{-1,0,15,int.MaxValue})foreach(int cy in new[]{-1,0,31})foreach(int ox in new[]{-1025,-1,0,1023,32767})foreach(int oy in new[]{-1025,0,32767})
{
 var p=new Npc{Cx=cx,Cy=cy,Ox=ox,Oy=oy};var world=new World();byte[] b=DamageNpcPositionPacket.BuildReached64a280(p,p,i=>{C(i==2);return world;},999,999);
 int x=unchecked(1000+(cx<<5)+(ox>>10)),y=unchecked(2000+(cy<<5)+(oy>>10));C(b.Length==13&&b[0]==0x25&&BinaryPrimitives.ReadInt32LittleEndian(b.AsSpan(1))==123);C(BinaryPrimitives.ReadInt32LittleEndian(b.AsSpan(5))==unchecked(x+(y<<24)));C(BinaryPrimitives.ReadInt32LittleEndian(b.AsSpan(9))==((y&0xffff00)>>8));C(string.Join(",",p.Trace)=="uid,virtual,74,90,8c,84,80,7c,74");
}
var non=new Npc{NpcFlag=false};int a=7,d=8;DamageNpcPositionPacket.Read640600(non,_=>throw new Exception(),ref a,ref d);C(a==7&&d==8);
var missing=new Npc{WorldId=-1};DamageNpcPositionPacket.Read640600(missing,_=>throw new Exception(),ref a,ref d);C(a==-1&&d==-1);
foreach(int region in new[]{-1,1,99}){var p=new Npc{Region=region};DamageNpcPositionPacket.Read640600(p,_=>new World(),ref a,ref d);C(a==0&&d==0);}
var changed=new Npc{SecondWorld=-2};try{DamageNpcPositionPacket.Read640600(changed,i=>{C(i==-2);throw new ApplicationException();},ref a,ref d);}catch(ApplicationException){checks++;}
var bound=new Npc();var registration=new DamageAssociationRegistration();registration.RunReached94f49e(bound,bound,new(),1,1,1,new byte[84],new byte[68]);byte[]? captured=null;
registration.ContinueAt94f5b7(new Capacity(),0,(n,arg)=>{C(ReferenceEquals(n,bound)&&arg==-1);captured=DamageNpcPositionPacket.BuildReached64a280(n,(IDamageNpcPosition)n,_=>new World(),0,0);},(_,_)=>throw new Exception());C(captured is {Length:13}&&registration.ReachedAssociationEvent94f60e);
Console.WriteLine($"PASS {checks}; live field reads→original region arithmetic→25 prefix only; not sendable/full NPC notification");
sealed class World:IDamagePositionWorld{public int ReadRegionCount28()=>1;public int ReadRegionOrigin(int r,int o)=>o==0x168?1000:2000;}
sealed class Npc:IAssociationNewNpc,IDamageNpcPosition
{
 public List<string>Trace=new();public int Cx,Cy,Ox,Oy,Region,WorldId=2;public int?SecondWorld;public bool NpcFlag=true;int reads;
 public void WriteOwnerIndexE8(int v){}public void WriteOwnerIdentityEc(int v){}
 public int ReadIndex4d48bc()=>7;public int ReadIdentity4b9eca(){Trace.Add("uid");return 123;}public bool IsNpcVirtual10(){Trace.Add("virtual");return NpcFlag;}
 public int ReadField(int o){Trace.Add(o.ToString("x"));return o switch{0x74=>++reads>1?SecondWorld??WorldId:WorldId,0x90=>Oy,0x8c=>Ox,0x84=>Cy,0x80=>Cx,0x7c=>Region,_=>throw new Exception()};}
}

sealed class Capacity:IAssociationCapacityOwner{public byte?ReadNpcD2After4e3452()=>null;public int ReadCapacity68e0()=>100;public void WriteCapacity68e0(int v){}public int ReadMaximum68e4()=>100;public int ReadClient2fc()=>1;}

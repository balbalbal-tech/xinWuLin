using Jianxia2.SourceComponents;
using System.Buffers.Binary;
int n=0;void C(bool b){n++;if(!b)throw new Exception($"check {n}");}
foreach(int flags in new[]{0,2,4,6,int.MinValue,-1})foreach(int value in new[]{int.MinValue,-50,0,50,int.MaxValue})
{
 var fields=new Dictionary<int,int>{{0xc1,flags},{0x169,17},{0x16b,19}};var log=new List<string>();
 var source=new DamageModifierMaps(id=>{log.Add($"r:{id:x}");return fields.GetValueOrDefault(id);},(id,v,m)=>{C(m==0);log.Add($"w:{id:x}");fields[id]=v;});
 var reserve=new DamageIllusionReserve(source);var calls=new Calls(log);
 reserve.Set728ad2(value,0);reserve.Set728b3c(80,0);C(fields[0x169]==17&&fields[0x16b]==19);
 log.Clear();reserve.Transition728ba6(0,new byte[]{1,2,3,4},calls);
 C(fields[0xc1]==(flags|2)&&fields[0x169]==((flags&2)==0?value:17));
 var packet=calls.Packet??throw new Exception("Missing packet");C(packet.AsSpan(5).SequenceEqual(new byte[]{1,2,3,4})&&packet[0]==0x29&&BinaryPrimitives.ReadInt32LittleEndian(packet.AsSpan(1))==123);
 C(log[^1]=="refresh"&&log[^2]=="send");
 int boost=fields[0x169];var damage=new DamageRawNormalization(2000);damage.RunReached5c89f0(source,()=>6,_=>695,695,11,0,0,0);
 C(damage.Raw308==(boost==0?2000:unchecked(2000*unchecked(100+boost))/100));C(fields[0x169]==0);
 reserve.Transition728ba6(0,new byte[]{1,2,3,4},calls);C(fields[0x169]==0); // cannot replenish while bit2 remains set
 reserve.Transition728ba6(-1,Array.Empty<byte>(),calls);C(fields[0xc1]==((flags|2)&~6)&&fields[0x16b]==0&&log[^1]=="refresh"&&log[^2]=="notify");
 reserve.Transition728ba6(0,new byte[]{1,2,3,4},calls);C(fields[0x169]==value&&fields[0x16b]==80);
}
var state=new Dictionary<int,int>();var owned=new DamageModifierMaps(id=>state.GetValueOrDefault(id),(id,v,m)=>state[id]=v);var broken=new DamageIllusionReserve(owned);broken.Set728ad2(50,0);
try{broken.Transition728ba6(0,new byte[4],new Calls(new()){FailSend=true});}catch(ApplicationException){}
C(broken.Faulted&&state[0x169]==50&&state[0xc1]==2);
Console.WriteLine($"PASS {n}; original reserve producers -> same owner copy/consume/reapply sequencing -> raw receiver; notification/refresh dependencies explicit");
sealed class Calls(List<string> log):IDamageIllusionCalls
{
 public byte[]? Packet;public bool FailSend;
 public int Identity4b9eca(){log.Add("identity");return 123;}
 public void Notify64a1ae(int a){if(a!=-1)throw new Exception();log.Add("notify");}
 public void Send64844a(ReadOnlyMemory<byte> p,int budget){if(budget!=100)throw new Exception();Packet=p.ToArray();log.Add("send");if(FailSend)throw new ApplicationException();}
 public void Refresh60a824(){log.Add("refresh");}
}

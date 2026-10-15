using Jianxia2.Server.GS.CheckerRouting;
using Jianxia2.Server.GS.InplaceAttributeCallers;
int checks=0;
void Check(bool b){checks++;if(!b)throw new Exception($"check {checks}");}
var p=new Recovered_PlayerIndexPermutation(6);
Check(p.Next(0)==0);
p.Add(4);p.Add(2);p.Add(5);
Check(p.Next(0)==4&&p.Next(4)==2&&p.Next(2)==5&&p.Next(5)==0);
p.Remove(4);
Check(p.Next(0)==5&&p.Next(5)==2); // Last fills first hole, not sorted/list-remove.
Check(!p.Contains(4)&&p.Contains(2)&&p.Count==2);
p.Add(4);Check(p.Next(2)==4&&p.Count==3);
p.Add(4);p.Remove(3);Check(p.Count==3);
p.Clear();Check(p.Count==0&&p.ReadPositionSlot(1)==5);
p.Add(2);Check(p.Next(0)==2&&p.ReadSlotPosition(2)==1);
try{p.Add(0);throw new Exception("accepted sentinel");}catch(ArgumentOutOfRangeException){Check(p.Count==1);}
var m=new Memory();var read=new Recovered_PlayerPoolOrder(m);
// Two explicitly supplied source blocks. Not a claim about actual Host registration.
m.U32[108]=8;m.U32[112]=4;m.U32[116]=2;m.U64[124]=200;
m.U32[208]=4;m.U32[212]=0;m.U64[200]=300;m.U32[304]=0;
m.U32[224]=4;m.U32[228]=1;m.U64[216]=400;m.U32[404]=0;m.U32[408]=2;
Check(read.Next(100,0)==6);
Check(m.Events.SequenceEqual(new ulong[]{108,112,112,116,124,208,200,304,212,116,124,224,216,404,228,216,408,112}));
m.Events.Clear();Check(read.Next(100,-1)==0&&m.Events.Count==0);
m.U64[100]=500;m.U64[548]=0x123456789;
Check(read.Find(100,6)==0x123456789);
m.Events.Clear();Check(read.Find(100,8)==0&&m.Events.SequenceEqual(new ulong[]{108}));
m.U32.Remove(112);try{read.Next(100,0);throw new Exception("defaulted missing");}catch(KeyNotFoundException){Check(true);}
Console.WriteLine($"PASS {checks}");
sealed class Memory:IRecovered_CheckerRawMemory
{
 public Dictionary<ulong,uint> U32=new();public Dictionary<ulong,ulong> U64=new();public List<ulong> Events=new();
 public uint Read32(ulong a){Events.Add(a);return U32[a];}
 public ulong Read64(ulong a){Events.Add(a);return U64[a];}
 public byte Read8(ulong a)=>throw new NotSupportedException();public ushort Read16(ulong a)=>throw new NotSupportedException();
}

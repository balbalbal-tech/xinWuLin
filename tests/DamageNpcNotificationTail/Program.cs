using Jianxia2.SourceComponents;
using System.Buffers.Binary;
int checks=0;void C(bool b){checks++;if(!b)throw new Exception($"check {checks}");}
foreach(int max in new[]{-1,0,1,100,10000,10001,123456})foreach(int hp in new[]{-100,0,1,555,100000})foreach(int flags in new[]{0,16,0x8000,0x200000,0x208010})
{
 byte[] prefix=new byte[13];prefix[0]=0x25;BinaryPrimitives.WriteInt32LittleEndian(prefix.AsSpan(9),123);
 var state=new State{Max=max,Hp=hp,Flags=flags};var tail=new DamageNpcNotificationTail(prefix);tail.ContinueAt64a2db(state,_=>1);var packet=tail.Snapshot();int pct=max>10000?hp/(max/100):max>0?unchecked(hp*100)/max:0;
 int expected=unchecked(123+((pct&255)<<16)+(63<<24)+((flags&16)!=0?0x40000000:0));C(BinaryPrimitives.ReadInt32LittleEndian(packet.AsSpan(9))==expected);
 int word=7+16+((flags&0x8000)!=0?0x2000+(5<<8):0x1000+(9<<8))+((flags&0x200000)!=0?64:0)+8;
 C(BinaryPrimitives.ReadUInt16LittleEndian(packet.AsSpan(13))==word&&BinaryPrimitives.ReadUInt16LittleEndian(packet.AsSpan(15))==31);C(state.Clears==((flags&16)!=0?1:0)&&tail.Complete&&packet.Length==17);
}
// Different first/second flag reads: packet bit uses first, mutation gate uses second.
var changed=new State{Flag16=new Queue<int>(new[]{0,1})};var c=new DamageNpcNotificationTail(new byte[13]);c.ContinueAt64a2db(changed,null);C(changed.Clears==1&&(BinaryPrimitives.ReadInt32LittleEndian(c.Snapshot().AsSpan(9))&0x40000000)==0);
var failed=new DamageNpcNotificationTail(new byte[13]);var f=new State{MaxReads=new Queue<int>(new[]{10001,0})};try{failed.ContinueAt64a2db(f,null);}catch(NotSupportedException){}C(failed.Faulted&&!failed.Complete&&f.Clears==0);
// Short-circuit state5 suppresses state6; no player callback in absent-player branch.
var shortc=new State{State5=1};var t=new DamageNpcNotificationTail(new byte[13]);t.ContinueAt64a2db(shortc,null);C(shortc.Read6==0);
var refreshed=new State{Flags=16,ChangeSeriesOnClear=true};var refreshedPacket=new DamageNpcNotificationTail(new byte[13]);refreshedPacket.ContinueAt64a2db(refreshed,null);C((BinaryPrimitives.ReadUInt16LittleEndian(refreshedPacket.Snapshot().AsSpan(13))&7)==3);
var same=new State();byte[] produced=DamageNpcPositionPacket.BuildReached64a280(same,same,_=>new World(),0,0);var composed=new DamageNpcNotificationTail(produced);composed.ContinueAt64a2db(same,null);C(composed.Complete&&BinaryPrimitives.ReadInt32LittleEndian(composed.Snapshot().AsSpan(1))==123);
Console.WriteLine($"PASS {checks}; native HP branches,live flag consumption and seventeen-byte state packet; no delivery/Host");
sealed class State:IDamageNotificationState,IAssociationNpcIdentity,IDamageNpcPosition
{
 public int ReadIndex4d48bc()=>7;public int ReadIdentity4b9eca()=>123;public bool IsNpcVirtual10()=>true;public int ReadField(int offset)=>0;
 public int Max=100,Hp=50,Flags,Clears,State5,Read6,Series=15;public bool ChangeSeriesOnClear;public Queue<int>?MaxReads,Flag16;
 public int Attribute4d483a(int id)=>id switch{1=>MaxReads?.Dequeue()??Max,2=>Hp,0x9b=>Series,0xc1=>0x4002,_=>throw new Exception()};
 public byte ReadDirection94()=>255;
 public int Flag4d48e2(int m)=>m==16&&Flag16 is not null?Flag16.Dequeue():Flags&m;
 public void SetFlag5a9398(int m,int v){if(m!=16||v!=0)throw new Exception();Clears++;Flags&=~16;if(ChangeSeriesOnClear)Series=3;}
 public int State4d4906(int s){if(s==6)Read6++;return s==5?State5:0;}
 public int ReadAction133c()=>21;public int Query5cdbf8()=>25;public int Query5d0d24()=>31;
}

sealed class World:IDamagePositionWorld{public int ReadRegionCount28()=>1;public int ReadRegionOrigin(int r,int o)=>100;}

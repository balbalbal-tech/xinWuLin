using System.Buffers.Binary;
namespace Jianxia2.SourceComponents;
public interface IDamageNotificationState
{
    int Attribute4d483a(int id);
    byte ReadDirection94();
    int Flag4d48e2(int mask);
    void SetFlag5a9398(int mask,int value);
    int State4d4906(int state);
    int ReadAction133c();
    int Query5cdbf8();
    int Query5d0d24();
}
public sealed class DamageNpcNotificationTail
{
    private readonly byte[] bytes=new byte[17];
    public bool Started {get;private set;}
    public bool Complete {get;private set;}
    public bool Faulted {get;private set;}
    public DamageNpcNotificationTail(ReadOnlySpan<byte> reachedPrefix)
    {
        if(reachedPrefix.Length!=13)throw new ArgumentException("Reached thirteen-byte prefix required.");
        reachedPrefix.CopyTo(bytes);
    }
    public byte[] Snapshot()=>(byte[])bytes.Clone();
    public void ContinueAt64a2db(IDamageNotificationState npc,Func<int,int>? playerFlag4d49b8)
    {
        if(Started)throw new InvalidOperationException("Packet construction cannot be replayed.");
        Started=true;
        int Divide(int a,int b){if(b==0||(a==int.MinValue&&b==-1))throw new NotSupportedException("Native signed division fault domain.");return a/b;}
        void AddPacked(int value){int old=BinaryPrimitives.ReadInt32LittleEndian(bytes.AsSpan(9));BinaryPrimitives.WriteInt32LittleEndian(bytes.AsSpan(9),unchecked(old+value));}
        try
        {
            if(npc.Attribute4d483a(1)>10000)
            {
                int hp=npc.Attribute4d483a(2),max=npc.Attribute4d483a(1);
                AddPacked((Divide(hp,max/100)&255)<<16);
            }
            else if(npc.Attribute4d483a(1)>0)
            {
                int numerator=unchecked(npc.Attribute4d483a(2)*100),denominator=npc.Attribute4d483a(1);
                AddPacked((Divide(numerator,denominator)&255)<<16);
            }
            AddPacked((npc.ReadDirection94()&63)<<24);
            AddPacked(npc.Flag4d48e2(16)!=0?0x40000000:0);
            if(npc.Flag4d48e2(16)!=0)npc.SetFlag5a9398(16,0);
            BinaryPrimitives.WriteUInt16LittleEndian(bytes.AsSpan(13),0);
            int flags=npc.Attribute4d483a(0x9b)&7;
            if(npc.State4d4906(5)==0&&npc.State4d4906(6)==0)flags+=16;
            if(npc.Flag4d48e2(0x8000)!=0)flags+=0x2000+((npc.ReadAction133c()&15)<<8);
            else flags+=0x1000+((npc.Query5cdbf8()&15)<<8);
            if(npc.Flag4d48e2(0x200000)!=0)flags+=64;
            if(playerFlag4d49b8 is not null&&playerFlag4d49b8(4)!=0)flags+=8;
            BinaryPrimitives.WriteUInt16LittleEndian(bytes.AsSpan(13),unchecked((ushort)flags));
            BinaryPrimitives.WriteUInt16LittleEndian(bytes.AsSpan(15),0);
            int stateFlags=0,c1=npc.Attribute4d483a(0xc1);
            if((c1&2)!=0)stateFlags|=1;
            if((c1&0x4000)!=0)stateFlags|=(npc.Query5d0d24()&15)<<1;
            BinaryPrimitives.WriteUInt16LittleEndian(bytes.AsSpan(15),(ushort)stateFlags);
            Complete=true;
        }
        catch{Faulted=true;throw;}
    }
}

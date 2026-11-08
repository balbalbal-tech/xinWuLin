using System.Buffers.Binary;
namespace Jianxia2.SourceComponents;
// Explicit observed BSS owner; loading g_ViewStateSkillId is NOT implemented.
public sealed partial class EffectViewNotification
{
    private readonly ushort[] slots;
    public EffectViewNotification(ReadOnlySpan<ushort> completeObservedSlots)
    {
        if(completeObservedSlots.Length!=164*6)throw new ArgumentException("Complete 164x6 table required.");
        slots=completeObservedSlots.ToArray();
    }
    public ushort this[int row,int column]
    {
        get=>slots[Offset(row,column)]; set=>slots[Offset(row,column)]=value;
    }
    private static int Offset(int row,int col)
    {if((uint)row>=164||(uint)col>=6)throw new ArgumentOutOfRangeException();return row*6+col;}
    public static byte[] BuildReached64c4f2(int row,int mode,int remaining)
    {
        byte[] packet=new byte[7];packet[0]=0x4d;
        BinaryPrimitives.WriteUInt16LittleEndian(packet.AsSpan(1),unchecked((ushort)((mode<<15)+row)));
        BinaryPrimitives.WriteInt32LittleEndian(packet.AsSpan(3),remaining);return packet;
    }
    public void NotifyReached70f7a0(int skill,int mode,int remaining,Func<int,int> query5d7250,Func<int> readRecipient2FC,Action<int,byte[]> send130B20)
    {
        ArgumentNullException.ThrowIfNull(query5d7250);ArgumentNullException.ThrowIfNull(readRecipient2FC);ArgumentNullException.ThrowIfNull(send130B20);
        for(int row=0;row<164;row++)for(int col=0;col<6;col++)
        {
            if(slots[row*6+col]!=skill)continue;
            int kind=query5d7250(skill); // queried separately for each matching row
            int duration=kind==15||kind==16||remaining>0x2c7ea00?-1:remaining;
            byte[] packet=BuildReached64c4f2(row,mode,duration);
            send130B20(readRecipient2FC(),packet);
            break; // only inner loop; other matching rows still notify
        }
    }
}

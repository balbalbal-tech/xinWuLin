using GsAiStaticRecovery.CommandProducer;
namespace GsAiStaticRecovery.CommandConsumer;
public static class ConsumerQueueCore
{
    // 5DAA8E..5DAACC. Snapshot scalar reuse is safe here: one count, one head read.
    public static ICommandSlotImage? Peek5DAA8E(ICommandQueueImage q)
    {
        sbyte count=q.ReadI8(0x78);if(count<=0)return null;
        sbyte head=q.ReadI8(0x79);
        int offset=RecoveredCommandLeaves.PeekByteOffset(count,head)!.Value;
        return q.SlotAddressAtByteOffset(offset);
    }
    // 5DAACC..5DAB2A. Clear ONLY current command DWORD before advancing metadata.
    public static void Pop5DAACC(ICommandQueueImage q)
    {
        if(q.ReadI8(0x78)<=0)return;
        sbyte head=q.ReadI8(0x79);
        q.SlotAddressAtByteOffset((long)head*24)!.WriteI32(0,0);
        Advance5DAB44(q);
        sbyte count=q.ReadI8(0x78);
        q.WriteI8(0x78,unchecked((sbyte)(count-1)));
    }
    // 5DAB44..5DAB92. Increment/wrap BYTE and store, THEN reread before remainder.
    public static void Advance5DAB44(ICommandQueueImage q)
    {
        sbyte first=q.ReadI8(0x79);
        q.WriteI8(0x79,unchecked((sbyte)(first+1)));
        sbyte second=q.ReadI8(0x79);
        q.WriteI8(0x79,(sbyte)(second%5));
    }
}

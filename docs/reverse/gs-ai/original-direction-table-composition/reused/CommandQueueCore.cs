namespace GsAiStaticRecovery.CommandProducer;

public static class CommandQueueCore
{
    // 5DAA0C..5DAA8E. THREE count reads, including a fresh byte increment read.
    // A snapshot AppendByteOffset call cannot preserve this observation order.
    public static ICommandSlotImage? Append5DAA0C(ICommandQueueImage q)
    {
        if(q.ReadI8(0x78)>4)return null; // signed byte; negatives not sanitized
        int head=q.ReadI8(0x79);
        int countForIndex=q.ReadI8(0x78);
        sbyte index=unchecked((sbyte)((head+countForIndex)%5));
        sbyte countForIncrement=q.ReadI8(0x78);
        q.WriteI8(0x78,unchecked((sbyte)(countForIncrement+1)));
        return q.SlotAddressAtByteOffset((long)index*24);
    }
    // 5DAB2A..5DAB44. Metadata only, count then head; no slot clearing loop.
    public static void Clear5DAB2A(ICommandQueueImage q)
    {q.WriteI8(0x78,0);q.WriteI8(0x79,0);}
}

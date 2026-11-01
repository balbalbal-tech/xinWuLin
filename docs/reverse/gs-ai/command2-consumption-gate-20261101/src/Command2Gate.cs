using GsAiStaticRecovery.CommandConsumer;
using GsAiStaticRecovery.CommandProducer;
namespace GsAiStaticRecovery.Command2Gate;
public interface ICommand2GateMemory { int ReadSlotI32(ICommandSlotImage captured,int offset); }
// Fixed command2 / nonlinked-kind7 / nonaction7 slice of 5AE9EE.
// No generic command interpreter, skill execution or unknown-success fallback.
public sealed class Command2GateCore(ICommand2GateMemory memory)
{
    void Read2(ICommandSlotImage slot)
    {
        if(memory.ReadSlotI32(slot,0)!=2)
            throw new InvalidOperationException("required fixed command2 at original read");
    }
    public int Gate5AE9EE(IConsumerActorImage actor,ICommandSlotImage captured)
    {
        // Original fresh comparisons8,9,18,24,25,3, all false for admitted2.
        Read2(captured);Read2(captured);Read2(captured);
        Read2(captured);Read2(captured);Read2(captured);
        if(actor.ReadI32(0x15c)==7)throw new InvalidOperationException("required linked-kind7 gate");
        uint action=unchecked((uint)actor.ReadI32(0x140));
        // Unsigned switch >21 goes straight to final block; negative bits included.
        switch(action)
        {
            case 2:
                Read2(captured);Read2(captured); // original comparisons10,11
                return 0;
            case 8:case 9:case 10:case 11:case 14:case 15:case 16:return 0;
            case 21:
                Read2(captured);Read2(captured);Read2(captured); // 3,14,2
                ConsumerQueueCore.Pop5DAACC(actor.QueueAddress144C());
                return 0; // legitimate pop clears command; no post-pop exact2 check
            case 7:throw new InvalidOperationException("required action7 gate");
            default:
                Read2(captured); // final block5AF2E1 command3 comparison
                return 1;
        }
    }
}

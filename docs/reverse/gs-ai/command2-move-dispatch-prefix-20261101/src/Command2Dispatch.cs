using GsAiStaticRecovery.CommandConsumer;
namespace GsAiStaticRecovery.Command2MoveDispatch;
public interface IDispatchByteMemory { void WriteU8(IConsumerActorImage actor,long offset,byte value); }
// New bounded command2 dispatch wrapper; no arbitrary injected successful move.
public sealed class Command2Dispatch(IDispatchByteMemory memory)
{
    public int Dispatch5AE43E(IConsumerActorImage actor)
    {
        memory.WriteU8(actor,0x158,0);
        ulong first=actor.ReadU64(0x12f0);
        ulong second=actor.ReadU64(0x12f8);
        ulong third=actor.ReadU64(0x1300);
        if(unchecked((uint)actor.ReadI32(0x12f0))!=2)
            throw new InvalidOperationException("required fixed command2 dispatch arm");
        int result=MovePreparePrefix.Prepare5B63E0(actor);
        // Original byte XOR1 test: exactly1 preserves, all other values restore.
        // Not finally: a later Required/fault preserves all already reached writes.
        if(unchecked((byte)actor.ReadI8(0x158))!=1)
        {
            actor.WriteU64(0x12f0,first);
            actor.WriteU64(0x12f8,second);
            actor.WriteU64(0x1300,third);
        }
        return result;
    }
}

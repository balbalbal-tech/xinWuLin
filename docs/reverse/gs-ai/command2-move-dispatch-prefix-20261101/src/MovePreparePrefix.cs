using GsAiStaticRecovery.CommandProducer;
using GsAiStaticRecovery.CommandConsumer;
namespace GsAiStaticRecovery.Command2MoveDispatch;
public sealed class MovePrepareContinuationRequired():InvalidOperationException("required MovePrepare continuation at5B643F; no movement");
// Only the instruction-backed command2 initial rejection block. All later
// action/skill/attribute/navigation work remains Required, never success.
public static class MovePreparePrefix
{
    static void Read2(IConsumerActorImage actor)
    {
        if(actor.ReadI32(0x12f0)!=2)throw new InvalidOperationException("required fixed command2 at original MovePrepare read");
    }
    public static int QueueCount5D6EDA(ICommandQueueImage queue)=>queue.ReadI8(0x78);
    public static int Prepare5B63E0(IConsumerActorImage actor)
    {
        Read2(actor); //5B63F4 original comparison18
        Read2(actor); //5B6403 original comparison24
        if(QueueCount5D6EDA(actor.QueueAddress144C())>1)return 0;
        throw new MovePrepareContinuationRequired(); //5B643F, before4D4906(action27)
    }
}

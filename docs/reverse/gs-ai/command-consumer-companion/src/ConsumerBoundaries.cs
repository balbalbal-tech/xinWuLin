using GsAiStaticRecovery.Approach;
using GsAiStaticRecovery.CommandProducer;
using GsAiStaticRecovery.RecursivePredicate;
namespace GsAiStaticRecovery.CommandConsumer;

public interface IConsumerActorImage:ICommandActorImage
{
    ulong ReadU64(long offset);
    void WriteU64(long offset,ulong value);
}
public interface IConsumerMemory
{
    ulong ReadSlotU64(ICommandSlotImage slot,int offset);
    IConsumerVirtual20 ReadSlot20(ICommandSkillVTable table);
}
public interface IConsumerVirtual20
{int Invoke(ICommandSkillImage receiver,int selector,int level,IConsumerActorImage actor);}
public interface IConsumerRoots
{
    ICommandSkillManager ReadSkillManager(); // GOT1E8D920, every call separately
    IConsumerPacketSender ReadPacketSender2950(); // GOT1E8C9E8 then pure +2950
}
public interface IConsumerPacketSender
{void Send64935A(IConsumerActorImage actor,byte command,int p1,int p2,int p3,int p4,int p5);}
public interface IConsumerNative
{
    int Gate5AE9EE(IConsumerActorImage actor,ICommandSlotImage slot);
    int Dispatch5AE43E(IConsumerActorImage actor);
    int Timing6AA83C(ICommandSkillImage skill,int actorIndex,int level,int mode,int finalArgument);
    void AfterNormalization5D75D0(IConsumerActorImage actor);
    void ExtraCommand25_5CE15A(IConsumerActorImage actor,int zero);
    IPredicateActorImage? Resolve5FFB94(IConsumerActorImage actor);
}
public interface IConsumerFloat32
{
    Fp32Bits Cvtsi2ss(int value);
    Fp32Bits Divss(Fp32Bits numerator,Fp32Bits denominator);
    Fp32Bits Mulss(Fp32Bits left,Fp32Bits right);
    int Cvttss2si(Fp32Bits value);
}
public interface IConsumerConstantImage
{
    // Original static ELF word is0000c842 (binary32 100); do not assign units.
    // Required explicit read keeps its position AFTER DIVSS and BEFORE MULSS.
    Fp32Bits Read13939A8();
}

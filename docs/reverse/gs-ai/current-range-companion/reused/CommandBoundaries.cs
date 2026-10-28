using GsAiStaticRecovery.RecursivePredicate;
namespace GsAiStaticRecovery.CommandProducer;

public readonly record struct CommandRequest32(int Command,int P1,int P2,int P3,int P4,int P5,byte P6,byte P7);
public interface ICommandActorImage:IPredicateActorImage
{
    short ReadI16(long offset);
    sbyte ReadI8(long offset);
    void WriteI32(long offset,int value);
    // Pure address projection, no implicit metadata read/default/repair.
    ICommandQueueImage QueueAddress144C();
}
public interface ICommandQueueImage
{
    sbyte ReadI8(int offset);
    void WriteI8(int offset,sbyte value);
    // Original q+signedOffset, not a capacity-checked managed array.
    ICommandSlotImage? SlotAddressAtByteOffset(long offset);
}
public interface ICommandSlotImage {void WriteI32(int offset,int value);}
public interface ICommandRoots
{
    ICommandGlobalImage ReadGlobalVariable(); // fresh GOT1E8E4C8
    object? ReadWorldSetRootAddress(); // GOT1E8DF68 before unused Frame receiver
    ICommandSkillManager ReadSkillManager(); // GOT1E8D920
}
public interface ICommandGlobalImage
{
    IPredicatePoolImage? ReadRelatedPool12A9E0();
    int ReadI32(int offset);
}
public interface ICommandSkillManager
{
    ICommandSkillImage? Lookup6C0140(int id,int level,int mode,int finalArgument);
}
public interface ICommandSkillImage {ICommandSkillVTable ReadVTable00();}
public interface ICommandSkillVTable
{
    ICommandVirtual10 ReadSlot10();
    ICommandVirtual18 ReadSlot18();
}
public interface ICommandVirtual10 {int Invoke(ICommandSkillImage receiver,int selector);}
public interface ICommandVirtual18 {int Invoke(ICommandSkillImage receiver,int selector,int level);}
public interface ICommandProducerNative
{
    // Full1812B callee is NOT recovered by this bounded companion. Mandatory.
    int Gate5ACCE2(ICommandActorImage actor,int command,int p1,int p2,int p3,int p4);
    // Invoked before append when fresh action==23. Effects remain required.
    int Action23Effect5BB940(ICommandActorImage actor);
}

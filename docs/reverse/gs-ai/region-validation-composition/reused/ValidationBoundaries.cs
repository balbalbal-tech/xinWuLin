using GsAiStaticRecovery.CommandProducer;
using GsAiStaticRecovery.CandidateGate;
using GsAiStaticRecovery.RecursivePredicate;
using GsAiStaticRecovery.Position;
namespace GsAiStaticRecovery.CommandValidation;

// Multiple preexisting storage views MUST denote the same original actor. No
// production wrapper, snapshot, fake state or virtual current-AI binding is supplied.
public interface IValidationActorImage:ICommandActorImage,IGateActorImage { }
public interface IValidationMemory
{
    sbyte ReadI8(IPredicateActorImage actor,long offset);
}
public interface IValidationTemplateImage { byte ReadU8(int offset); }
public interface IValidationSkillManager { int Query5D7250(int id); }
public interface IValidationTemplateManager { IValidationTemplateImage Lookup5F816A(int templateId); }
public interface IValidationRegionManager { int RegionUid64140A(int subworld,int region,uint uid); }
public interface IValidationSender { void Send64F77A(int index,int value,int zero); }
public interface IValidationRoots
{
    object ReadMessageAddressAE100(); // GOT1E8D1C0 +AE100, pure address after root load
    IValidationSkillManager ReadSkillManager(); // fresh GOT1E8D920
    IValidationRegionManager ReadRegionManager3420(); // GOT1E8C9E8 +3420
    IPredicatePoolImage? ReadActorPool12A9E8(); // GOT1E8E4C8 then root+12A9E8
    IValidationTemplateManager ReadTemplateManager(); // GOT1E8CFB0
    IPositionWorldTable ReadWorldTable5AD3B7(); // GOT1E8DF68 then root+0
    IValidationSender ReadSender2950(); // GOT1E8C9E8 +2950
}
public interface IValidationNative
{
    IPredicateActorImage? Resolve5FFB94(IPredicateActorImage actor);
    void Notify4E7A20(IPredicateActorImage receiver,object messageAddress,int three);
    int Direction5D787E(int signedDirection,int sixtyFour);
    int Direction5D7854(int signedDirection,int sixtyFour);
    int Navigate5EA968(IValidationActorImage actor,int memberOffset,int x,int y,int one);
    object DispatcherC8D948();
    // Fixed ELF VA is an opaque address token, NOT a dereferenced managed/native pointer.
    void InvokeC8DA2A(object dispatcher,int fourteen,ulong fixedAddress,
        IPredicateActorImage related,int skillId,int zero5,object? null6,int zero7);
}

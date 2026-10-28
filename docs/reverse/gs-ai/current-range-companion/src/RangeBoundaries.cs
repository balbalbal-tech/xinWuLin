using GsAiStaticRecovery.CommandProducer;
namespace GsAiStaticRecovery.CurrentRange;
public interface ICurrentRangeRoots
{
    ICommandSkillManager ReadSkillManager(); // fresh GOT1E8D920 after level then ID
}
public interface ICurrentRangeMemory
{
    ICurrentRangeVirtual20 ReadSlot20(ICommandSkillVTable table);
}
public interface ICurrentRangeVirtual20
{
    int Invoke(ICommandSkillImage receiver,int selector,int signedLevel,ICommandActorImage actor);
}

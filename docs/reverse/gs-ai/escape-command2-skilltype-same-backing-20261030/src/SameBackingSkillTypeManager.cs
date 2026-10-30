using GsAiStaticRecovery.CommandValidation;
using GsAiStaticRecovery.SkillType;
using GsAiStaticRecovery.SkillMap;

// TEST-ONLY manager-address capture and memory projection, not a skill effect.
// Query and tree algorithms are existing published source files, linked unchanged.
sealed class SameBackingSkillTypeManager:IValidationSkillManager
{
    readonly ulong manager;
    readonly SkillTypeQuery query;
    public SameBackingSkillTypeManager(Backing backing,ulong capturedManager)
    {
        manager=capturedManager;
        var image=new Memory(backing);
        query=new SkillTypeQuery(image,new SkillMapFind(image));
    }
    public int Query5D7250(int id)=>query.Query5D7250(manager,id);
    sealed class Memory(Backing backing):ISkillTypeMemory
    {
        public int ReadI32(ulong address)=>backing.ReadI32(address);
        public ulong ReadU64(ulong address)=>backing.ReadU64(address);
    }
}

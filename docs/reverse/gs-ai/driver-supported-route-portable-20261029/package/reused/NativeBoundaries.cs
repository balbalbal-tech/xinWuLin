namespace GsAiStaticRecovery.Compiled;

// Offset image access, NOT a recovered portable struct layout. Implementations must
// preserve native aliasing, signs and side effects. There is no production adapter.
public interface IActorImage
{
    int ReadI32(int offset);
    short ReadI16(int offset);
    uint ReadU32(int offset);
    void WriteI32(int offset,int value);
    void WriteU32(int offset,uint value);
    void WriteU8(int offset,byte value);
}
public interface IHolderImage
{
    uint ReadU32(int offset);
    void WriteU32(int offset,uint value);
    object? ReadCurrentA8();
    IActorImage? ReadOwnerB8();
}
public interface ISkillImage { }
public readonly record struct Point32(int X,int Y);
public readonly record struct SkillChoice(int Slot,int Id,int Level);
public readonly record struct CommandRequest(int Command,int P1,int P2,int P3,int P4,int P5,byte P6,byte P7);

// ALL members are mandatory, with no defaults. A fake implementation exists ONLY
// in the tests and rejects every call not explicitly scripted for that test.
public interface IActiveAttack2Native
{
    int ReadGlobalI32(int offset); // exact direct reads of GlobalVariable, not a callee
    uint Frame4D4A8A();
    int DispatchAiVirtual10(object vtableOwner,object receiver,IActorImage actor);
    int ActorVirtual10(IActorImage actor); // e0907c; KNpc pinned v10→5d74e8
    void RestoreBaseline58B2A4(IActorImage actor); // holder=actor+EF8
    void SwitchCurrent58B248(IActorImage actor,int registry); // baseline retained
    int RegionUid64140A(int subworld,int region,uint uid);
    IActorImage? PoolLookup4BB42E(int index);
    int ActionEquals4D4906(IActorImage actor,int action);
    int Flags1448And4D48E2(IActorImage actor,int mask);
    int Flags138And2004B9EEE(IActorImage actor);
    int RecursivePredicate5D0C1A(IActorImage actor);
    int Attribute4D483A(IActorImage actor,int attribute); // receiver=actor+1C0
    IActorImage? Search641C32(IActorImage actor,int vision); // region/relation search boundary
    int Index4D48BC(IActorImage actor);
    uint Uid4B9ECA(IActorImage actor);
    int Distance4CA0A4(int actorIndex,int targetIndex);
    Point32 Position5FFC8A(IActorImage actor);
    Point32 ApproachPoint641FAA(Point32 actor,Point32 target,int standOff);
    int CurrentSkillRange56D66A(IActorImage actor);
    int LibcRand44BEE8(); // native rand outputs; not the LCG below
    uint LcgF628C6(uint bound); // required RNG state ownership; no injected default seed
    void Command5ACA52(IActorImage actor,CommandRequest request); // request, never assumed acceptance
    int CurrentSkillId56D63C(IActorImage actor); // signed WORD getter
    int CurrentSkillLevel56D652(IActorImage actor); // signed BYTE getter
    int TrySetCurrent5C115E(IActorImage actor,int id,int level); // return deliberately ignored
    ISkillImage? SkillLookup6C0140(int id,int level,int mode,int finalArgument);
    int SkillVirtual10(ISkillImage skill,int selector);
    int SkillVirtual18(ISkillImage skill,int selector,int level);
    int TemplateId4D48CE(IActorImage actor);
    int BossOverride935066(int templateId,int ratio,int actor1840,IActorImage actor,
        int actorStateOffset,ref int id,ref int level,byte[] text64);
    ulong Strlen44B3D8(byte[] text64); // native unterminated-buffer behavior is outside safe model domain
    void TextEffect5AB1B0(IActorImage actor,int kind,byte[] text64,ulong length,int p4,int p5,int p6);
    int OwnedSkill56D5EE(IActorImage actor,int id); // actor+14D8
    int OwnedSkillValue4F24E6(IActorImage actor,int id,int selector);
    int RegisterSkill6B2E4C(IActorImage actor,int id,int level,int p3,int p4); // ignored return
}

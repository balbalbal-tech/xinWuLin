namespace Jianxia2.BusinessScripts;

// Internal, synchronous capabilities. The Host implementation validates the real
// selection/Player/paired-root/target lease at each original source read or write.
internal enum NpcTalkPhase
{
    CenterConvert=1,CenterDate=2,NewDayModule=3,CenterBitWrite=4,Mission=5,TargetMain=6,NamedChoice=7
}
internal readonly record struct NpcTalkWorldPosition(int MapId,int X,int Y);
internal abstract class NpcTalkPlayerLease
{
    internal abstract void ValidateLive();
    internal abstract int ReadPlayerIndex();
    internal abstract int ReadPlayerIdSigned();
    internal abstract int ReadSubWorldIndex();
    internal abstract NpcTalkWorldPosition ReadWorldPosition();
    internal abstract ReadOnlyMemory<byte>? ReadTargetNameBytes();
    internal abstract int ReadSubSystemOpen(int index);
    internal abstract int ReadLifeSkillLevel(int category,int skill);
    internal abstract int ReadLevel();
    internal abstract void IssueTalk(int count,ReadOnlyMemory<byte> callback,ReadOnlyMemory<byte> text);
    internal abstract void IssueSay(ReadOnlyMemory<byte> title,IReadOnlyList<ReadOnlyMemory<byte>> options);
    internal abstract uint ReadRestrictionStateFlag();
    internal abstract uint ReadRestrictionElapsed();
    internal abstract int ReadLastLoginTime();
    internal abstract int ReadTeamSize();
    internal abstract int ReadTask(int key);
    internal abstract void WriteTask(int key,int value,int access);
    internal abstract NpcTalkScriptBorrow BorrowCurrentScript(uint scriptId);
    internal abstract void SetCurrentNpcScript(VerifiedNpcScriptIdentity script);
}
internal abstract class NpcTalkScriptBorrow
{
    // Call only after the native protected invocation and stack restoration have
    // returned, for either ordinary success or ordinary Lua error. No menu reset.
    internal abstract void RestoreAfterOrdinaryReturn();
}
internal abstract class NpcTalkTargetLease
{
    internal abstract void ValidateLive();
    internal abstract int ReadNpcIndex();
    internal abstract ReadOnlyMemory<byte> ReadNameBytes();
    internal abstract NpcTalkWorldPosition ReadWorldPosition();
    internal abstract int ResolveSubWorldIndex(int mapId);
    internal abstract int ReadMapTemplate(int worldIndex);
    internal abstract VerifiedNpcScriptIdentity? ReadScript();
}

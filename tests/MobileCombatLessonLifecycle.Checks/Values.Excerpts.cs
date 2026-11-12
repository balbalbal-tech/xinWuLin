using Jianxia2.Shared;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Client.Networking.OrdinaryObjects;
namespace Jianxia2.Client.Networking.MobileBootstrap;
public enum MobileCombatPracticeLoadState { Unknown,Loading,Ready,Error }
public enum MobileCombatPracticeEventKind { Cast,Hurt,Death,Chant,Channel,ChantCancelled,Stop }
public sealed record MobileCombatPracticeSnapshot(MobileCombatPracticeLoadState State,OrdinaryCombatState? Lesson,string Error);
public sealed record MobileCombatPracticeEvent(long Sequence,MobileCombatPracticeEventKind Kind,long ScopeEpoch,ObjGuid CasterGuid,New_OrdinaryObject Target,object TargetCreation,uint SkillId,long Damage,long FinalHp,Vector3f? CastDirection=null,Vector3f? CastPosition=null,uint CastSerial=0,ulong CastInstance=0,long ImpactOrdinal=0)
{
    // Actual176 field; zero means unavailable, never inferred from damage.
    public int AttackResult { get; init; }
    public int TargetRefreshCount { get; init; }
    public bool IsCanceled { get; init; }
    public int InterruptBy { get; init; }
    public object? CasterCreation { get; init; }
}
public sealed record MobileCombatRetaliationEvent(long Sequence,long ScopeEpoch,New_OrdinaryObject Attacker,object AttackerCreation,object AttackerDeath,ObjGuid HeroGuid,object HeroCreation,long Damage,long FinalHp,uint SkillId)
{ public object? HeroDeathIdentity { get; init; } }
public enum MobileBootstrapPhase { Disconnected, Connected, Authenticated, Selecting, Loading, AwaitingEnter, InMap, AwaitingLoad, Leaving, Failed }
public readonly record struct MobileCombatCooldownSnapshot(bool Known, long RemainingMs, long DurationMs);

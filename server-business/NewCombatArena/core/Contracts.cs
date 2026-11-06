using System.Collections.Immutable;
using XinWuLin.SourceAlignedDamage;

namespace XinWuLin.NewCombatArena;

public sealed record ArenaCreation(bool Accepted, string Code, TestArena? Arena);
public sealed record AttackCommand(Guid CommandId, Guid ScenarioId, Guid AttackerId, Guid TargetId,
    long ExpectedArenaRevision, long ExpectedAttackerRevision, long ExpectedTargetRevision, long LogicalTimeMilliseconds);
public sealed record ActorSnapshot(Guid CharacterId, int Level, int CurrentHp, int MaximumHp,
    long Revision, long ReadyAtMilliseconds);
public sealed record ArenaSnapshot(string PolicyId, string AttributeProfileId, string StorageNamespace,
    Guid ScenarioId, long Revision, uint ProbabilitySeed, long LastAcceptedTimeMilliseconds,
    int ReceiptCount, int ReceiptLimit, ImmutableArray<ActorSnapshot> Actors);
public sealed record AttackReceipt(AttackCommand Command, string PolicyId, string AttributeProfileId,
    long ArenaRevisionBefore, long ArenaRevisionAfter, long AttackerRevisionAfter, long TargetRevisionAfter,
    bool TargetDied, DamageResolution Arithmetic);
public sealed record AttackResult(bool Accepted, string Code, bool Replay, AttackReceipt? Receipt);

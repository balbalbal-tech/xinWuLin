using XinWuLin.SourceAlignedDamage;

namespace XinWuLin.NewCombatWorldAggregate;

public readonly record struct PlanePosition(double X,double Z);
public sealed record WorldDefinition(Guid WorldId,uint MapId,long MapEpoch,Guid OwnerId,int OwnerLevel,
    Guid TargetId,int TargetLevel,uint InitialProbabilitySeed);
public sealed record WorldAttackIntent(Guid RequestId,Guid WorldId,uint MapId,long MapEpoch,Guid TargetId,
    long ExpectedWorldRevision,long ExpectedOwnerCombatRevision,long ExpectedOwnerMovementRevision,
    long ExpectedTargetGeneration,long ExpectedTargetCombatRevision,long ExpectedTargetPoseRevision);
public sealed record WorldActor(Guid Id,int Level,int Hp,int MaximumHp,long CombatRevision);
public sealed record WorldSnapshot(string PolicyId,string AttributeProfileId,Guid WorldId,uint MapId,long MapEpoch,
    long Revision,uint ProbabilitySeed,long LastAcceptedTimeMilliseconds,long OwnerReadyAtMilliseconds,
    WorldActor Owner,PlanePosition OwnerPosition,long OwnerMovementRevision,
    WorldActor Target,PlanePosition TargetPosition,long TargetGeneration,long TargetPoseRevision,
    long? TargetDiedAtMilliseconds,int ReceiptCount);
public sealed record WorldAttackReceipt(WorldAttackIntent Intent,long AcceptedTimeMilliseconds,
    WorldSnapshot Before,WorldSnapshot After,DamageResolution Arithmetic,bool TargetDied);
public sealed record WorldAttackResult(bool Accepted,string Code,bool Replay,WorldAttackReceipt? Receipt,WorldSnapshot Current);
public sealed record WorldUpdateResult(bool Accepted,string Code,WorldSnapshot Current);
public sealed record WorldCreation(bool Accepted,string Code,SyntheticWorld? World,SyntheticWorld.OwnerHandle? Handle);

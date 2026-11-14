using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31Combat;
using XinWuLin.All31SourceMonsters;

namespace Jianxia2.BusinessHost.ConfiguredWorld;

// NEW isolated policy, not a recovered GS AI type or source spell entitlement.
internal sealed record NewFieldAiPolicy(double Speed=2.4,double Leash=12,double Range=1.5,
    int StrikeCooldownMilliseconds=1000,int AggroMilliseconds=15000,int MaximumStepMilliseconds=250)
{
    internal const string Id="NEW-map3-prototype1183-retaliate-chase-preview-v1";
    internal void Validate()
    {
        if(!double.IsFinite(Speed)||Speed is <=0 or >5||!double.IsFinite(Leash)||Leash is <2 or >30||
            !double.IsFinite(Range)||Range is <=0 or >1.5||Range>=Leash||StrikeCooldownMilliseconds is <500 or >10000||
            AggroMilliseconds is <1000 or >60000||MaximumStepMilliseconds is <1 or >250)
            throw new InvalidDataException("NEW_field_ai_policy");
    }
}
// Trusted Host callback data, never a packet. Lease must be the exact bound store lease;
// LeaseCurrent must come from its current authenticated owner, not a client-supplied flag.
internal sealed record NewFieldAiOwner(object Lease,long ConnectionGeneration,string CharacterId,
    NewConfiguredWorldPosition Position,bool Authenticated,bool LeaseCurrent,bool RosterAcknowledged,bool Alive);
internal sealed record NewFieldAiHealthBinding(long ConnectionGeneration,uint MapId,long MapEpoch,string InstanceId,string CharacterId);
internal enum NewFieldAiMode { Idle, Chasing, Returning, Blocked, Dead, DisabledNoNavigation, Retired }
internal sealed record NewFieldAiPose(uint EntityId,long Generation,long TargetRevision,long PoseRevision,
    double X,double Z,NewFieldAiMode Mode);
internal sealed record NewFieldAiStrike(string PolicyId,string InstanceId,uint MapId,long MapEpoch,
    long ConnectionGeneration,string CharacterId,long WorldRevision,double OwnerX,double OwnerZ,
    uint EntityId,uint PrototypeId,long Generation,long TargetRevision,long PoseRevision,double X,double Z,long IssuedAtMilliseconds,MonsterRow SourceIdentity)
{ internal long? ConsumedAtMilliseconds { get; init; } internal int? ConsumedCooldownMilliseconds {get;init;} }



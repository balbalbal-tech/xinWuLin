using XinWuLin.All31SourceMonsters;
namespace Jianxia2.BusinessHost.ConfiguredWorld;
internal sealed record NewFieldAiStrike(string PolicyId,string InstanceId,uint MapId,long MapEpoch,
    long ConnectionGeneration,string CharacterId,long WorldRevision,double OwnerX,double OwnerZ,
    uint EntityId,uint PrototypeId,long Generation,long TargetRevision,long PoseRevision,double X,double Z,long IssuedAtMilliseconds,MonsterRow SourceIdentity)
{ internal long? ConsumedAtMilliseconds { get; init; } internal int? ConsumedCooldownMilliseconds {get;init;} }

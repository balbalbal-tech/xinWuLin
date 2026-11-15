using System.Text.Json.Serialization;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.OrdinarySparring;

internal sealed class StoredOrdinarySparring
{
 [JsonRequired] public int Version{get;set;}=OrdinarySparringContract.Version;
 [JsonRequired] public string PolicyId{get;set;}=OrdinarySparringContract.Policy;
 [JsonRequired] public OrdinarySparringEnrollment Enrollment{get;set;}=null!;
 [JsonRequired] public List<OrdinarySparringHit> Hits{get;set;}=[];
}
internal sealed record OrdinarySparringEnrollment(
 string RequestId,string RequestSha256,OrdinarySparringRequest Intent,
 uint CharacterId,int Generation,string CreationSha256,string EncounterId,
 int Sect,int Route,int Hp,int MaxHp,long TrainingCompletionRevision,
 long ActorRevisionBefore,long PlayerRevisionBefore,long AcceptedUnixMs,AdventurePosition Position);
internal sealed record OrdinarySparringHit(
 string RequestId,string RequestSha256,OrdinarySparringRequest Intent,
 string EncounterId,int Sequence,long ActorRevisionBefore,long PlayerRevisionBefore,
 long AcceptedUnixMs,AdventurePosition Position,int TargetHpBefore,int TargetHpAfter,
 int PlayerHpBefore,int PlayerHpAfter,int CounterDamage);

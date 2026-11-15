using System.Text.Json.Serialization;
namespace Jianxia2.BusinessHost.OrdinaryPractice;

internal static class OrdinaryPracticeContract
{
    internal const string Id="new-ordinary-basic-practice-rounds-v1";
    internal const int Version=1,MaxRounds=128,Targets=10,Hp=50,Damage=10,CooldownMs=700,RoundWaitMs=5000,TrainingExperience=100;
    internal const int HitsPerRound=Targets*(Hp/Damage);
    internal const long RoundReserveBytes=262144;
}
internal sealed class StoredPracticeRound
{
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public StoredPracticeSkillTimeline? SkillTimeline{get;set;}
    [JsonRequired]public int Generation{get;set;}
    [JsonRequired]public string RequestId{get;set;}="";
    [JsonRequired]public string RequestSha256{get;set;}="";
    [JsonRequired]public string SessionToken{get;set;}="";
    [JsonRequired]public long PositionXQ16{get;set;}
    [JsonRequired]public long PositionYQ16{get;set;}
    [JsonRequired]public string MovementSession{get;set;}="";
    [JsonRequired]public long ExpectedPlayerRevision{get;set;}
    [JsonRequired]public long ExpectedActorRevision{get;set;}
    [JsonRequired]public long StartedUnixMs{get;set;}
    [JsonRequired]public long CompletedUnixMs{get;set;}
    [JsonRequired]public List<StoredPracticeHit> Hits{get;set;}=[];
}
internal sealed record StoredPracticeHit(
    [property:JsonRequired]string RequestId,
    [property:JsonRequired]string RequestSha256,
    [property:JsonRequired]string SessionToken,
    [property:JsonRequired]string MovementSession,
    [property:JsonRequired]long PositionXQ16,
    [property:JsonRequired]long PositionYQ16,
    [property:JsonRequired]int Generation,
    [property:JsonRequired]int LocalId,
    [property:JsonRequired]long ExpectedPlayerRevision,
    [property:JsonRequired]long ExpectedActorRevision,
    [property:JsonRequired]long UnixMs,
    [property:JsonRequired]int HpBefore,
    [property:JsonRequired]int HpAfter,
    [property:JsonRequired]long ExperienceBefore,
    [property:JsonRequired]long ExperienceAfter);

using System.Text.Json.Serialization;
using Jianxia2.BusinessHost.Adventure;
namespace Jianxia2.BusinessHost.OrdinaryCombat;

// One successful local lesson, durably committed with its combat learned entry,
// resource owner and practice target. Never a source302 or sect admission receipt.
internal sealed class StoredOrdinaryCombatLesson
{
    [JsonRequired] public string PolicyId{get;set;}=OrdinaryCombatTrainingPolicy.Id;
    [JsonRequired] public string CombatNamespace{get;set;}=OrdinaryCombatTrainingPolicy.Namespace;
    [JsonRequired] public uint CharacterId{get;set;}
    [JsonRequired] public int Generation{get;set;}
    [JsonRequired] public string CreationSha256{get;set;}="";
    [JsonRequired] public Jianxia2.Shared.OrdinaryCombatLearnRequest Intent{get;set;}=null!;
    [JsonRequired] public string RequestId{get;set;}="";
    [JsonRequired] public string RequestSha256{get;set;}="";
    [JsonRequired] public long ExpectedActorRevision{get;set;}
    [JsonRequired] public long ExpectedPlayerRevision{get;set;}
    [JsonRequired] public long LearnedUnixMs{get;set;}
    [JsonRequired] public long Training273CompletionRevision{get;set;}
    [JsonRequired] public AdventurePosition LearnedPosition{get;set;}
    [JsonRequired] public int SectAtLearning{get;set;}
    [JsonRequired] public int RouteAtLearning{get;set;}
    [JsonRequired] public int HpAtLearning{get;set;}
    [JsonRequired] public long ExperienceAtLearning{get;set;}
    [JsonRequired] public long PotentialAtLearning{get;set;}
    [JsonRequired] public long CashAtLearning{get;set;}
}

using System.Text.Json.Serialization;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessScripts;
namespace Jianxia2.BusinessHost.OrdinaryCombat;

// One bounded NEW upgrade, not original Shaolin acquisition or a generic tree.
internal static class Ordinary36UpgradeContract
{
    internal const string Id="new-ordinary-gs36-l1-to-l2-paid-lesson-v1";
    internal const int Version=1,Skill=36,FromLevel=1,ToLevel=2,MinimumPlayerLevel=18;
    internal const long ExperienceCost=2000,CashCost=1000;
}
internal sealed class StoredOrdinary36Upgrade
{
    [JsonRequired] public int Version{get;set;}=Ordinary36UpgradeContract.Version;
    [JsonRequired] public string PolicyId{get;set;}=Ordinary36UpgradeContract.Id;
    [JsonRequired] public string RequestId{get;set;}="";
    [JsonRequired] public Jianxia2.Shared.Ordinary36UpgradeRequest Intent{get;set;}=null!;
    [JsonRequired] public string RequestSha256{get;set;}="";
    [JsonRequired] public uint CharacterId{get;set;}
    [JsonRequired] public int Generation{get;set;}
    [JsonRequired] public string CreationSha256{get;set;}="";
    [JsonRequired] public long AcceptedUnixMs{get;set;}
    [JsonRequired] public long ExpectedActorRevision{get;set;}
    [JsonRequired] public long ExpectedPlayerRevision{get;set;}
    [JsonRequired] public long ExpectedCombatRevision{get;set;}
    [JsonRequired] public long CastSequenceCut{get;set;}
    [JsonRequired] public string MovementSession{get;set;}="";
    [JsonRequired] public long PositionRevision{get;set;}
    [JsonRequired] public string LearningToken{get;set;}="";
    [JsonRequired] public long ExperienceBefore{get;set;}
    [JsonRequired] public long ExperienceAfter{get;set;}
    [JsonRequired] public long CashBefore{get;set;}
    [JsonRequired] public long CashAfter{get;set;}
    [JsonRequired] public StoredAdventurePlayer PrefixPlayer{get;set;}=null!;
    [JsonRequired] public LearningActor PrefixActor{get;set;}=null!;
    [JsonRequired] public StoredActiveSkillOwner PrefixOwner{get;set;}=null!;
    [JsonRequired] public string PrefixPlayerSha256{get;set;}="";
    [JsonRequired] public string PrefixActorSha256{get;set;}="";
    [JsonRequired] public string PrefixOwnerSha256{get;set;}="";
}

internal sealed record Ordinary36UpgradeReference(
    [property:JsonRequired] string ReceiptSha256,
    [property:JsonRequired] long ExpectedActorRevision,
    [property:JsonRequired] long ExpectedPlayerRevision,
    [property:JsonRequired] long ExpectedCombatRevision,
    [property:JsonRequired] long CastSequenceCut,
    [property:JsonRequired] long AcceptedUnixMs);

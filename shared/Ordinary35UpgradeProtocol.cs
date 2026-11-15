using System.Text.Json.Serialization;
namespace Jianxia2.Shared;

public static class Ordinary35UpgradeOp
{ public const ushort Open=2438,Commit=2439; }

public sealed record Ordinary35UpgradeRequest:OrdinaryCombatOpenRequest
{
    [JsonRequired] public string LearningToken{get;init;}="";
    [JsonRequired] public long ExpectedActorRevision{get;init;}
    [JsonRequired] public long ExpectedPlayerRevision{get;init;}
    [JsonRequired] public long ExpectedCombatRevision{get;init;}
}
public sealed record Ordinary35UpgradeView(
    int Version,string PolicyId,int CurrentLevel,int TargetLevel,int RequiredPlayerLevel,long ExperienceCost,long CashCost,
    bool Completed,bool CanUpgrade,string Code,long CombatRevision,string LearningToken,long ContactExpiresUnixMs);

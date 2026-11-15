using System.Text.Json.Serialization;
namespace Jianxia2.Shared;

public static class Ordinary36UpgradeOp
{ public const ushort Open=2455,Commit=2456; }

public sealed record Ordinary36UpgradeRequest:OrdinaryCombatOpenRequest
{
    [JsonRequired] public string LearningToken{get;init;}="";
    [JsonRequired] public long ExpectedActorRevision{get;init;}
    [JsonRequired] public long ExpectedPlayerRevision{get;init;}
    [JsonRequired] public long ExpectedCombatRevision{get;init;}
}
public sealed record Ordinary36UpgradeView(
    int Version,string PolicyId,int CurrentLevel,int TargetLevel,int RequiredPlayerLevel,long ExperienceCost,long CashCost,
    bool Completed,bool CanUpgrade,string Code,long CombatRevision,string LearningToken,long ContactExpiresUnixMs);

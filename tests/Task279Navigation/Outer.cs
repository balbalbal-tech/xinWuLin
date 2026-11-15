global using System;
global using System.Linq;
global using System.Collections.Generic;
using System.Text.Json;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
// Exact method/constant/record excerpts. No substitute validation, root or asset loader.
internal static class AdventureEnvelope
{
    internal static bool Object(JsonElement value, params string[] names)
    {
        if (value.ValueKind != JsonValueKind.Object) return false;
        var expected = names.ToHashSet(StringComparer.Ordinal);
        foreach (var property in value.EnumerateObject()) if (!expected.Remove(property.Name)) return false;
        return expected.Count == 0;
    }
    internal const string MovementPolicy = "new-quanzhou-gs100-unity10025-v1";
    internal const string NavigationHash = "ff2144f41bddeb2e9f55f1076893e7d0776a91b9bfab05b5f1fdf8866e6ad293";
}
internal static class ActiveSkillEnvelope
{
    internal static bool OptionalObject(JsonElement value,string[] optional,params string[] required)
    {
        if(value.ValueKind!=JsonValueKind.Object)return false;
        var missing=required.ToHashSet(StringComparer.Ordinal);var allowed=missing.Concat(optional).ToHashSet(StringComparer.Ordinal);
        foreach(var field in value.EnumerateObject()){if(!allowed.Remove(field.Name))return false;missing.Remove(field.Name);}
        return missing.Count==0;
    }
    internal static bool PracticeShape(JsonElement r)=>r.ValueKind==JsonValueKind.Null||AdventureEnvelope.Object(r,"characterId","characterGeneration","creationSha256","roundGeneration","beginRequestSha256","localId");
    internal static bool ValidPracticeReference(PracticeTargetRef? r)=>r is{CharacterId:>0,CharacterGeneration:>0,RoundGeneration:>=2,LocalId:>=1 and <=10,CreationSha256.Length:64,BeginRequestSha256.Length:64}&&r.CreationSha256.All(Uri.IsHexDigit)&&r.BeginRequestSha256.All(Uri.IsHexDigit);
    internal const string RabbitPolicy="new-owned-gs35-novice-rabbit-v1";
    internal static bool ValidRabbitReference(OwnedRabbitTargetRef? r)=>r is {PolicyId:RabbitPolicy,Kind:"owned-novice-rabbit",CharacterId:>0,CharacterGeneration:>0,Admission279Revision:>0,LocalId:>=1 and <=10,TargetGeneration:1,GsMap:100,ClientMap:10025};
}
public sealed record TaskJournalPracticeDestination(int TargetId, int Generation, string Name, Vec3 Position);
public sealed record TaskJournalPracticeNavigationResult(string Code, TaskJournalPracticeDestination? Destination)
{
    public bool CanNavigate => Destination is not null;
}


using System.Text.Json;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
// Exact source slices; only the dependencies of the actual novice envelope. No service/controller doubles.
internal static class AdventureEnvelope {
    internal static bool Object(JsonElement value, params string[] names)
    {
        if (value.ValueKind != JsonValueKind.Object) return false;
        var expected = names.ToHashSet(StringComparer.Ordinal);
        foreach (var property in value.EnumerateObject()) if (!expected.Remove(property.Name)) return false;
        return expected.Count == 0;
    }
}
internal static class ActiveSkillEnvelope {
    internal const string RabbitPolicy="new-owned-gs35-novice-rabbit-v1";
    internal static bool ValidRabbitReference(OwnedRabbitTargetRef? r)=>r is {PolicyId:RabbitPolicy,Kind:"owned-novice-rabbit",CharacterId:>0,CharacterGeneration:>0,Admission279Revision:>0,LocalId:>=1 and <=10,TargetGeneration:1,GsMap:100,ClientMap:10025};
}

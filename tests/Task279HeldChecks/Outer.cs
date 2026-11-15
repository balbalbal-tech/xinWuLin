global using System;
global using System.Linq;
global using System.Collections.Generic;
using System.Text.Json;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
// Exact AdventureEnvelope excerpts needed to compile the actual StarterStoryEnvelope; not the full Adventure boundary.
internal static class AdventureEnvelope
{
    internal static bool Object(JsonElement value, params string[] names)
    {
        if (value.ValueKind != JsonValueKind.Object) return false;
        var expected = names.ToHashSet(StringComparer.Ordinal);
        foreach (var property in value.EnumerateObject()) if (!expected.Remove(property.Name)) return false;
        return expected.Count == 0;
    }
    private static bool Hash(string? hash) => hash is { Length: 64 } && hash.All(c => char.IsAsciiHexDigit(c) && !char.IsAsciiLetterUpper(c));
    internal const string CreationPolicy = "new-quanzhou-player-onboarding-v1";
    internal const string FemaleCreationPolicy = "new-quanzhou-female-onboarding-v2";
    internal static bool AppearanceValid(uint appearance, string gender) => (appearance, gender) is (1011, "male") or (10212, "female");
    private static bool PlayerPolicyValid(AdventurePlayerSummary player) =>
        (player.AppearanceId,player.Gender,player.PolicyId,player.PolicyVersion) is (1011,"male",CreationPolicy,1) or (10212,"female",FemaleCreationPolicy,2);
    internal static bool PlayerValid(AdventurePlayerSummary? player) => player is not null && player.CharacterId != 0 && player.CharacterGeneration > 0 &&
        player.Revision is >= 1 and <= 1_000_000_000 && AppearanceValid(player.AppearanceId,player.Gender) && player.Sect >= 0 && player.Route >= 0 &&
        player.Hp >= 0 && player.MaxHp > 0 && player.Hp <= player.MaxHp && player.Experience >= 0 && PlayerPolicyValid(player) && Hash(player.PolicySha256);
}

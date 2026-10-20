using System.Security.Cryptography;
namespace Jianxia2.BusinessHost.ActiveSkills;

// GS Lua coefficients and Unity effect delays are separately pinned. Combining
// them is this explicitly NEW, finite L1 policy, not the native GS visit clock.
internal static class WuyingThreeImpactSource
{
    internal readonly record struct Impact(int Ordinal, int GsSkillId, int UnityEffectId, int DelayMilliseconds, int DamageX);
    internal static IReadOnlyList<Impact> Impacts { get; } = Array.AsReadOnly(new[]
    {
        new Impact(1, 42, 189, 0, 30),
        new Impact(2, 188, 201, 300, 30),
        new Impact(3, 189, 202, 600, 85)
    });
    internal static Impact ForOrdinal(int ordinal) => ordinal is >= 1 and <= 3 ? Impacts[ordinal - 1] :
        throw new NotSupportedException("wuying_three_ordinal_outside_closed_plan");
    internal static IReadOnlyDictionary<int, string> OriginalSha256 { get; } =
        new System.Collections.ObjectModel.ReadOnlyDictionary<int, string>(new Dictionary<int, string>
        {
            [42] = "1178b6cf12b87a1f9ded607b7c6a65bf6af8a3b230e44d410c1aff7bb97e33d4",
            [188] = "ffcc54d4ac123c5f5d433b9e7bbe1ae41515b9899f1ac65ff53f3ac4687c1591",
            [189] = "92e7fb8eab86bdd6c3034773a4882e417550131448d50905e55f8d39b7741e2c",
            [190] = "b4e56723828862411c2076f7eba0761a527e1859ca8c18042d67fcb601a67b52",
            [191] = "ea7b401e6804db15736f980de3b938307412a09e6511766388586bfe6821afb2"
        });
    internal static void Validate()
    {
        if (!Impacts.Select(i => i.GsSkillId).SequenceEqual(new[] { 42, 188, 189 }) ||
            !Impacts.Select(i => i.DamageX).SequenceEqual(new[] { 30, 30, 85 }) ||
            !Impacts.Select(i => i.DelayMilliseconds).SequenceEqual(new[] { 0, 300, 600 }))
            throw new InvalidDataException("wuying_three_source_identity");
    }
    internal static void ValidateOriginalSources(string combatSkillsResourceRoot)
    {
        Validate();
        foreach (var source in OriginalSha256)
        {
            var bytes = File.ReadAllBytes(Path.Combine(combatSkillsResourceRoot, "wuying", source.Key + ".lua"));
            if (!Convert.ToHexString(SHA256.HashData(bytes)).Equals(source.Value, StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("wuying_three_source_hash_" + source.Key);
        }
    }
}

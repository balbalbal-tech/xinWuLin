using Jianxia2.Server.GS.PassiveRegeneration1228;
namespace Jianxia2.Server.GS.PassiveAdmission1228;

/// <summary>Explicit result of native find(skillId) versus end(). null input is
/// unknown; Missing is the observed source miss and alone yields native zero.</summary>
public sealed record NativeIntLookup(bool Present, int? Value)
{
    public static NativeIntLookup Missing() => new(false, null);
    public static NativeIntLookup Found(int value) => new(true, value);
}

public sealed record LevelResolution(int Modifier, int SourceMaximum, int ReturnedEffective,
    byte StoredEffectiveByte, bool SupportedByFrozenKernel);

internal static class NativeFact
{
    internal static T Read<T>(Known<T>? fact, ExecutionPurpose purpose, string name)
    {
        if (fact is null || string.IsNullOrWhiteSpace(fact.Evidence) || !Enum.IsDefined(purpose))
            throw new Unsupported1228Input("unknown_native_" + name);
        if (fact.Origin != InputOrigin.OriginalSourceEstablished &&
            !(purpose == ExecutionPurpose.OracleFixture && fact.Origin == InputOrigin.OracleFixture))
            throw new Unsupported1228Input("native_origin_required_" + name);
        return fact.Value;
    }
    internal static Known<T> Derived<T>(T value, string evidence, ExecutionPurpose purpose)
        => new(value, purpose == ExecutionPurpose.OracleFixture ? InputOrigin.OracleFixture : InputOrigin.OriginalSourceEstablished, evidence);
}

public static class Recovered_Level1228
{
    // Current pinned skills.txt: MaxLevel=8. The header has none of
    // MaxLevelBeforeReborn/MaxLevel_Reborn_1..5. Source loader 6bf210..6bf394
    // explicitly passes MaxLevel as their default, so EVERY selector byte at
    // player+268 selects8. This is not a universal rule for a different table.
    public static LevelResolution Resolve(int learnedBase, Known<NativeIntLookup>? observedModifier,
        ExecutionPurpose purpose)
    {
        if (learnedBase is < 1 or > 8) throw new Unsupported1228Input("unsupported_learned_base");
        var lookup = NativeFact.Read(observedModifier, purpose, "modifier_find1228");
        if (lookup is null || lookup.Present != lookup.Value.HasValue)
            throw new Unsupported1228Input("invalid_native_modifier_lookup");
        int modifier = lookup.Present ? lookup.Value!.Value : 0; // cb5967 observed end() branch.
        int maximum = unchecked(8 + modifier); // 6c40b8..6c40be, signed32 wrap.
        int sum = unchecked(learnedBase + modifier); // 6b58da..6b58e0.
        int effective = Math.Min(maximum, sum); // 5d816b signed minimum, no lower clamp.
        byte stored = unchecked((byte)effective); // 6b590e; return remains signed int.
        return new(modifier, maximum, effective, stored,
            maximum is >= 1 and <= 8 && effective is >= 1 and <= 8 && stored == effective);
    }
}

public sealed record RandomDraw(uint Before, uint After, uint Bound, uint Value, string Site);

/// <summary>Exact f628c6 uint32 LCG. Supply the actual server-global seed and
/// share this owner across actors. This class does not choose/reseed an initial
/// value, emulate libc rand(), or claim original startup seed provenance.</summary>
public sealed class Recovered_GlobalLcg
{
    public uint Seed { get; private set; }
    public InputOrigin SeedOrigin { get; }
    public Recovered_GlobalLcg(Known<uint>? observedSeed, ExecutionPurpose purpose)
    {
        Seed = NativeFact.Read(observedSeed, purpose, "global_lcg_seed");
        SeedOrigin = observedSeed!.Origin;
    }
    internal void RequirePurpose(ExecutionPurpose purpose)
    {
        if (purpose == ExecutionPurpose.SourceFaithfulHost && SeedOrigin != InputOrigin.OriginalSourceEstablished)
            throw new Unsupported1228Input("fixture_random_cannot_enter_source_host");
    }

    public RandomDraw Next(uint bound, string site)
    {
        uint before = Seed;
        if (bound == 0) return new(before, before, bound, 0, site);
        Seed = unchecked(Seed * 0xf25U + 0x7385U);
        return new(before, Seed, bound, Seed % bound, site);
    }
}

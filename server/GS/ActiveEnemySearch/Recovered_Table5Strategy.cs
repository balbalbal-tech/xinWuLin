namespace Jianxia2.Server.GS.ActiveEnemySearch;

/// <summary>Source descriptors and pure decision leaves only. This creates no native
/// AI object, grants no root ownership and installs no callback.</summary>
public static class Recovered_Table5Strategy
{
    // 5ade9e selects registry 3. Factory 55491e calls dfcec0, which sets
    // KActiveAttack2AI vptr to 1c25ad0 after e08b78 zeroes its member slots.
    private static readonly StrategyDescription Table5 = new(5, 3, 0x5ade9e, 0xdfcec0, 0x1c25ac0,
        Array.AsReadOnly(new[]
        {
            new StrategyMember(0x20, 0x49, 0xe09c58),
            new StrategyMember(0x30, 0x59, 0xe09e1c),
            new StrategyMember(0x50, 0x79, 0xe0a656),
            new StrategyMember(0xa0, 0xc1, 0xe0b0fa),
            new StrategyMember(0x80, 0xc9, 0xe0b1e8),
            new StrategyMember(0xb0, 0xa1, 0xe0aa56),
            new StrategyMember(0xc0, 0xe1, 0xe0b4d0),
        }));

    public static StrategyResolution Resolve(SearchObserved<short> tableAi)
    {
        if (!tableAi.IsKnown) return new(null, 0x5add88, "Unknown template +7c AI value.");
        return tableAi.Value == 5
            ? new(Table5, 0x5ade9e, "Table 5 -> registry 3 -> KActiveAttack2AI; descriptor only.")
            : new(null, 0x5add88, "Only table AI 5 is represented; registry IDs are not table values.");
    }

    /// <summary>Pure e099cf..e09a6b leaf, entered only after the original selected-index
    /// pool relookup. Does not execute e09052, resolve pointers or write efc/f00/f20/f24.</summary>
    public static PostfilterResult EvaluateAcquisitionPostfilter(AcquisitionPostfilterObservations input)
    {
        ArgumentNullException.ThrowIfNull(input);
        PostfilterResult Stop(uint pc, string name) => new(PostfilterDisposition.Unsupported, pc, "Unknown " + name);
        PostfilterResult Reject(uint pc) => new(PostfilterDisposition.Rejected, pc, "Source postfilter rejected.");
        if (!input.ResolvedTargetIsNull.IsKnown) return Stop(0xe099cf, "selected-index pool relookup");
        if (input.ResolvedTargetIsNull.Value) return Reject(0xe099d4);
        if (!input.Distance4CA0A4.IsKnown) return Stop(0xe099f6, "4ca0a4 distance result");
        if (!input.VisionF10.IsKnown) return Stop(0xe099ff, "source +f10");
        if (input.Distance4CA0A4.Value >= input.VisionF10.Value) return Reject(0xe09a07);
        if (!input.SourceFlags138.IsKnown) return Stop(0xe09a10, "source +138");
        if ((input.SourceFlags138.Value & 0x200) != 0) return Eligible();
        if (!input.SourceD6.IsKnown) return Stop(0xe09a1d, "source signed +d6");
        if (!input.TargetAttributeC0.IsKnown) return Stop(0xe09a39, "target attribute c0");
        if (input.SourceD6.Value > input.TargetAttributeC0.Value) return Eligible();
        if (!input.TargetD6.IsKnown) return Stop(0xe09a51, "target signed +d6");
        return input.SourceD6.Value > input.TargetD6.Value ? Eligible() : Reject(0xe09a5b);
        static PostfilterResult Eligible() => new(PostfilterDisposition.EligibleForSourceWrites, 0xe09a71,
            "Pure condition true. Source writes and current-owner validation are NOT implemented.");
    }

    public static UnsupportedLiveResult EnterHeldEf8Callback() => new(0x58b41b,
        "Unsupported: EF8 AI ownership, callback binding and common-loop entry are not recovered.");
    public static UnsupportedLiveResult ContinueCommand3() => new(0xe0a268,
        "Unsupported: native skill selection, command3 construction and execution are not recovered.");
}

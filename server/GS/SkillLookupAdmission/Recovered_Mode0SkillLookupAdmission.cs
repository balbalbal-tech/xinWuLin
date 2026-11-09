namespace Jianxia2.Server.GS.SkillLookupAdmission;

/// <summary>Explicit observations at original mode-0 lookup, not a table, owner,
/// registered skill or caller-supplied execution capability. Missing is not zero.</summary>
public readonly record struct Mode0SkillLookupObservations(
    bool Mode0EntryObserved,
    int? ResolvedManagerIndex,
    int? RequestedLevel,
    int? ObservedManagerMaxExpandAt30);

public enum Mode0SkillLookupDisposition
{
    Mode0EntryUnavailable,
    ManagerIndexUnavailable,
    ReturnNullNonPositiveIndex,
    RequestedLevelUnavailable,
    ReturnNullNonPositiveLevel,
    ManagerMaximumUnavailable,
    ReturnNullAboveManagerMaximum,
    CacheLookupBoundary
}

/// <summary>Pure branch result. CacheLookupBoundary is not successful lookup:
/// cache ownership, allocation, virtual initialization and casts remain unknown.</summary>
public readonly record struct Mode0SkillLookupDecision(
    Mode0SkillLookupDisposition Disposition,
    uint SourcePc,
    bool ObservedIndexConsumed,
    bool ObservedLevelConsumed,
    bool ObservedMaximumConsumed)
{
    public bool GrantsRuntimeAuthority => false;
}

/// <summary>Recovered signed branch leaf 6c0493..6c04e4 only. No original binary,
/// memory, table lookup, callback, allocation, cache or script is executed.</summary>
public static class Recovered_Mode0SkillLookupAdmission
{
    public static Mode0SkillLookupDecision Evaluate(Mode0SkillLookupObservations observed)
    {
        if (!observed.Mode0EntryObserved)
            return new(Mode0SkillLookupDisposition.Mode0EntryUnavailable, 0x6c047f, false, false, false);
        if (!observed.ResolvedManagerIndex.HasValue)
            return new(Mode0SkillLookupDisposition.ManagerIndexUnavailable, 0x6c0493, false, false, false);
        // 6c0493 cmp index,0; 6c0497 jg 6c04a3, else 6c0499 return-null path.
        if (observed.ResolvedManagerIndex.Value <= 0)
            return new(Mode0SkillLookupDisposition.ReturnNullNonPositiveIndex, 0x6c0499, true, false, false);
        if (!observed.RequestedLevel.HasValue)
            return new(Mode0SkillLookupDisposition.RequestedLevelUnavailable, 0x6c04a3, true, false, false);
        // 6c04a3 cmp level,0; 6c04a7 jle 6c04da.
        if (observed.RequestedLevel.Value <= 0)
            return new(Mode0SkillLookupDisposition.ReturnNullNonPositiveLevel, 0x6c04da, true, true, false);
        if (!observed.ObservedManagerMaxExpandAt30.HasValue)
            return new(Mode0SkillLookupDisposition.ManagerMaximumUnavailable, 0x6c04d2, true, true, false);
        // 6c04d2 loads actual record+30; 6c04d5 cmp maximum,level;
        // 6c04d8 jge 6c04e4, else return-null. No subtraction or unsigned cast.
        if (observed.ObservedManagerMaxExpandAt30.Value < observed.RequestedLevel.Value)
            return new(Mode0SkillLookupDisposition.ReturnNullAboveManagerMaximum, 0x6c04da, true, true, true);
        return new(Mode0SkillLookupDisposition.CacheLookupBoundary, 0x6c04e4, true, true, true);
    }
}

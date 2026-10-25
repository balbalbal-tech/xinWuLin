namespace Jianxia2.BusinessHost;

[Flags]
internal enum OrdinaryWeaponRestrictionMismatch
{
    None=0, Route=1, Sex=2, Body=4, Detail8Sex2=8, Detail10Sex1=16
}

// Evidence view of a recovered SUBSET, never permission to equip or migrate saves.
// Native 763f18 contains many additional gates and a CanEquip script callback.
internal record SourceEquipmentRestrictionEvidence(
    int PhysicalLine,string RawRowSha256,int Detail,
    int RawSex,int RawBody,int RawRoute,short NativeSex,short NativeBody,short NativeRoute)
{
    internal IReadOnlyList<SourceRestrictionInteger> NumericEvidence { get; init; } = Array.Empty<SourceRestrictionInteger>();

    // Inputs are original signed actor bytes, NOT reconstruction alias-body IDs.
    // Lua GetBody exposes nativeBody+1. These independent flags intentionally do
    // not claim the first native failure reason or full native CanEquip outcome.
    internal OrdinaryWeaponRestrictionMismatch CompareRecoveredSubset(sbyte nativeSex,sbyte nativeBody,sbyte nativeRoute)
    {
        var result=OrdinaryWeaponRestrictionMismatch.None;
        if(NativeRoute>0&&NativeRoute!=nativeRoute)result|=OrdinaryWeaponRestrictionMismatch.Route;
        if(NativeSex>0&&NativeSex!=nativeSex)result|=OrdinaryWeaponRestrictionMismatch.Sex;
        if(NativeBody>=0&&NativeBody!=nativeBody)result|=OrdinaryWeaponRestrictionMismatch.Body;
        if(Detail==8&&nativeSex==2)result|=OrdinaryWeaponRestrictionMismatch.Detail8Sex2;
        if(Detail==10&&nativeSex==1)result|=OrdinaryWeaponRestrictionMismatch.Detail10Sex1;
        return result;
    }
}

// Compatibility view for the independently traced ordinary-weapon branch.
internal sealed record OrdinaryWeaponRestrictionEvidence(
    int PhysicalLine,string RawRowSha256,int Detail,
    int RawSex,int RawBody,int RawRoute,short NativeSex,short NativeBody,short NativeRoute)
    : SourceEquipmentRestrictionEvidence(PhysicalLine,RawRowSha256,Detail,
        RawSex,RawBody,RawRoute,NativeSex,NativeBody,NativeRoute);

internal static class OrdinaryWeaponRestrictionEvidenceView
{
    // Read from the already authenticated source row, with an intentionally strict
    // decimal/blank/ASCII-whitespace-only domain. Unsupported atoi spellings are not silently imitated.
    internal static OrdinaryWeaponRestrictionEvidence Restrictions(this GsWeaponSourceRow row)
    {
        ArgumentNullException.ThrowIfNull(row);
        if(row.Cells.Count!=30||row.Number(1,0,0)!=0)throw new InvalidDataException("weapon_restriction_source_domain");
        int detail=row.Number(2,0,14);
        var value=ReadAuthenticated(row.PhysicalLine,row.RawRowSha256,detail,row.Cells);
        return new(value.PhysicalLine,value.RawRowSha256,value.Detail,value.RawSex,value.RawBody,value.RawRoute,
            value.NativeSex,value.NativeBody,value.NativeRoute) { NumericEvidence=value.NumericEvidence };
    }

    // Caller must bind exact pinned table, physical row and tuple first. Only
    // ordinary weapons and individually traced equipment families use this field mapping.
    // Ornament 119..121 and armory 113..117 have separately traced constructor branches.
    // Armory 117 uses the generic loader; 113..116 use its dedicated loader branch.
    // Left-pearl 122 uses its dedicated property loader then shared restriction reads,
    // and a separately traced three-copy constructor with a direct return path.
    // Gang-token 155 uses the generic path; its post-copy helper is separately
    // traced to preserve these fields (not permission to equip or generate RNG).
    internal static SourceEquipmentRestrictionEvidence ReadAuthenticated(
        int physicalLine,string rawRowSha256,int detail,IReadOnlyList<string> cells)
    {
        if(cells.Count!=30||!(detail is >=0 and <=14 or >=100 and <=103 or 105 or >=108 and <=110 or >=113 and <=117 or >=119 and <=122 or 155))
            throw new InvalidDataException("equipment_restriction_source_domain");
        var numeric=new[]{SourceRestrictionInteger.Read(cells[15]),SourceRestrictionInteger.Read(cells[16]),SourceRestrictionInteger.Read(cells[27])};
        if(numeric.Any(n=>n.Value is null))throw new InvalidDataException("weapon_restriction_numeric_evidence_domain");
        int sex=numeric[0].Value!.Value,body=numeric[1].Value!.Value,route=numeric[2].Value!.Value;
        // Native template stores int32, subtracts one from body, then construction
        // narrows to the low16 bits. Preserve signed comparisons after narrowing.
        return new(physicalLine,rawRowSha256,detail,sex,body,route,
            unchecked((short)sex),unchecked((short)(body-1)),unchecked((short)route))
            { NumericEvidence=Array.AsReadOnly(numeric) };
    }
}

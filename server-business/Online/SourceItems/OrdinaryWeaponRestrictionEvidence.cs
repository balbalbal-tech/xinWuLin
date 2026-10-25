using System.Globalization;
namespace Jianxia2.BusinessHost;

[Flags]
internal enum OrdinaryWeaponRestrictionMismatch
{
    None=0, Route=1, Sex=2, Body=4, Detail8Sex2=8, Detail10Sex1=16
}

// Evidence view of a recovered SUBSET, never permission to equip or migrate saves.
// Native 763f18 contains many additional gates and a CanEquip script callback.
internal sealed record OrdinaryWeaponRestrictionEvidence(
    int PhysicalLine,string RawRowSha256,int Detail,
    int RawSex,int RawBody,int RawRoute,short NativeSex,short NativeBody,short NativeRoute)
{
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

internal static class OrdinaryWeaponRestrictionEvidenceView
{
    // Read from the already authenticated source row, with an intentionally strict
    // decimal/blank domain. Unsupported atoi spellings are not silently imitated.
    internal static OrdinaryWeaponRestrictionEvidence Restrictions(this GsWeaponSourceRow row)
    {
        ArgumentNullException.ThrowIfNull(row);
        if(row.Cells.Count!=30||row.Number(1,0,0)!=0)throw new InvalidDataException("weapon_restriction_source_domain");
        int detail=row.Number(2,0,14);
        int Read(int column)
        {
            string value=row.Cells[column];
            if(value.Length==0)return 0; // Native integer getter's supplied default.
            if(!int.TryParse(value,NumberStyles.AllowLeadingSign,CultureInfo.InvariantCulture,out int parsed)||
                parsed.ToString(CultureInfo.InvariantCulture)!=value)
                throw new InvalidDataException("weapon_restriction_numeric_evidence_domain");
            return parsed;
        }
        int sex=Read(15),body=Read(16),route=Read(27);
        // Native template stores int32, subtracts one from body, then construction
        // narrows to the low16 bits. Preserve signed comparisons after narrowing.
        return new(row.PhysicalLine,row.RawRowSha256,detail,sex,body,route,
            unchecked((short)sex),unchecked((short)(body-1)),unchecked((short)route));
    }
}

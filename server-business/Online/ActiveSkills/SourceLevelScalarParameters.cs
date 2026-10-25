using System.Globalization;
namespace Jianxia2.BusinessHost.ActiveSkills;

// Parameter-only compiler for the existing four-record root-stage scalar shape.
// Units remain raw source units. No clock conversion, cast/level or effect admission.
internal sealed record SourceLevelScalarParameters(int BurstRaw,int PersistRaw,int NextWaitRaw,int MissileCount)
{
    internal static SourceLevelScalarParameters Compile(IReadOnlyList<(string Category,int Index,string Value)> records)
    {
        ArgumentNullException.ThrowIfNull(records);
        if(records.Count>384)throw new InvalidDataException("root_scalar_record_budget");
        var selected=records.Where(r=>r.Category is "SKILL_LEVEL_BASE_ATTRIB" or "SKILL_LEVEL_MISSLE_ATTRIB").ToArray();
        string[] categories=["SKILL_LEVEL_BASE_ATTRIB","SKILL_LEVEL_BASE_ATTRIB","SKILL_LEVEL_BASE_ATTRIB","SKILL_LEVEL_MISSLE_ATTRIB"];
        string[] names=["skill_burst_time","skill_effect_persist_time","skill_nextskill_wait_time","skill_missle_num"];
        int[] indices=[1,2,3,1];
        if(selected.Length!=4)throw new InvalidDataException("root_scalar_shape");
        var values=new int[4];
        for(int i=0;i<4;i++)
        {
            var row=selected[i];var fields=row.Value?.Split(',');
            if(row.Category!=categories[i]||row.Index!=indices[i]||fields is not {Length:2}||fields[0]!=names[i]||
                !int.TryParse(fields[1],NumberStyles.AllowLeadingSign,CultureInfo.InvariantCulture,out values[i])||
                values[i].ToString(CultureInfo.InvariantCulture)!=fields[1]||values[i]<0)
                throw new InvalidDataException("root_scalar_field");
        }
        if(values[3]<1)throw new InvalidDataException("root_scalar_missile_count");
        return new(values[0],values[1],values[2],values[3]);
    }
}

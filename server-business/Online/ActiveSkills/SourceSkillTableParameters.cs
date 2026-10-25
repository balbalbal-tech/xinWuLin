using System.Globalization;
namespace Jianxia2.BusinessHost.ActiveSkills;

// Three explicit master-table cells. Empty is unknown, never a zero/default.
// This compiler does not interpret target masks, units, ownership or admission.
internal sealed record SourceSkillTableParameters(int UseAr,int UseRange,int MissileWaitRaw)
{
    internal static SourceSkillTableParameters Compile(IReadOnlyList<string> columns,IReadOnlyList<string> cells)
    {
        ArgumentNullException.ThrowIfNull(columns);ArgumentNullException.ThrowIfNull(cells);
        if(columns.Count!=61||cells.Count!=61||columns[17]!="UseAR"||columns[26]!="MissleWaitTime"||columns[39]!="UseRange")
            throw new InvalidDataException("skill_table_parameter_columns");
        int Read(int index)
        {
            string text=cells[index];
            if(!int.TryParse(text,NumberStyles.None,CultureInfo.InvariantCulture,out int value)||
                value.ToString(CultureInfo.InvariantCulture)!=text)
                throw new InvalidDataException("skill_table_parameter_canonical_int32");
            return value;
        }
        int ar=Read(17),range=Read(39),wait=Read(26);
        if(ar is not(0 or 1)||range<=0)throw new InvalidDataException("skill_table_parameter_domain");
        return new(ar,range,wait);
    }
}

using System.Globalization;
namespace Jianxia2.BusinessHost.ActiveSkills;

// Six explicit nonblank master cells, not generic empty/default precedence.
// Missile prototype/count and raw times remain data; no clock is interpreted.
internal sealed record SourceOrdinaryTableParameters(int DamageType,int UseRange,int BurstRaw,int MissilePrototype,int MissileWaitRaw,int MissileCount)
{
    internal static SourceOrdinaryTableParameters Compile(IReadOnlyList<string> columns,IReadOnlyList<string> cells)
    {
        ArgumentNullException.ThrowIfNull(columns);ArgumentNullException.ThrowIfNull(cells);
        if(columns.Count!=61||cells.Count!=61||columns[10]!="DamageType"||columns[39]!="UseRange"||columns[41]!="BurstTime"||columns[25]!="MissleID"||columns[26]!="MissleWaitTime"||columns[45]!="MissleNum")
            throw new InvalidDataException("ordinary_table_columns");
        int Read(int index)
        {
            string text=cells[index];
            if(!int.TryParse(text,NumberStyles.None,CultureInfo.InvariantCulture,out int value)||
                value.ToString(CultureInfo.InvariantCulture)!=text)throw new InvalidDataException("ordinary_table_canonical_int32");
            return value;
        }
        var value=new SourceOrdinaryTableParameters(Read(10),Read(39),Read(41),Read(25),Read(26),Read(45));
        if(value.DamageType!=0||value.UseRange<1||value.MissilePrototype<1||value.MissileCount<1)
            throw new InvalidDataException("ordinary_table_domain");
        return value;
    }
}

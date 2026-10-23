using System.Globalization;
using Jianxia2.BusinessHost.Training;
namespace Jianxia2.BusinessHost.ActiveSkills;

// Source data only, not a handler registration or permission to apply damage.
// damage_life stores A..F,M,X,Y,Z,PA,PB,PC,PD,PX. M is a separate cap;
// it is never silently folded into FactorCoefficients or treated as a clock.
internal sealed record SourceDamageLifeParameters(FactorCoefficients Coefficients,int Maximum,
    int PA,int PB,int PC,int PD,int PX)
{
    internal static SourceDamageLifeParameters Parse(TumoSourceRecord record)
    {
        ArgumentNullException.ThrowIfNull(record);
        if(record.Category!="SKILL_MAGIC_DAMAGE_ATTRIB"||record.Value is null)
            throw new InvalidDataException("source_damage_life_category");
        string[] fields=record.Value.Split(',');
        if(fields.Length!=16||fields[0]!="damage_life")
            throw new InvalidDataException("source_damage_life_shape");
        var f=new int[15];
        for(int i=0;i<f.Length;i++)
            if(!int.TryParse(fields[i+1],NumberStyles.AllowLeadingSign,CultureInfo.InvariantCulture,out f[i])||
                f[i].ToString(CultureInfo.InvariantCulture)!=fields[i+1])
                throw new InvalidDataException("source_damage_life_canonical_int32");
        return new(new(f[0],f[1],f[2],f[3],f[4],f[5],f[7],f[8],f[9]),f[6],f[10],f[11],f[12],f[13],f[14]);
    }
}

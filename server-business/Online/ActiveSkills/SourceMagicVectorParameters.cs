using System.Globalization;
namespace Jianxia2.BusinessHost.ActiveSkills;

// Canonical source vector data only. A parsed name is not an effect registration.
// Factors retain source order A..F,M,X,Y,Z,PA,PB,PC,PD,PX, including separate M.
internal sealed class SourceMagicVectorParameters
{
    internal string Value {get;}
    internal IReadOnlyList<int> Factors {get;}
    internal int X=>Factors[7];
    internal int Z=>Factors[9];
    internal int PB=>Factors[11];
    internal int PX=>Factors[14];
    private SourceMagicVectorParameters(string value,int[] factors)
    {Value=value;Factors=Array.AsReadOnly(factors);}
    internal static SourceMagicVectorParameters Parse(string value,string expectedName)
    {
        ArgumentNullException.ThrowIfNull(value);ArgumentNullException.ThrowIfNull(expectedName);
        if(value.Length is <1 or >319||expectedName.Length is <1 or >128)
            throw new InvalidDataException("source_magic_vector_budget");
        var fields=value.Split(',');
        if(fields.Length!=16||fields[0]!=expectedName)
            throw new InvalidDataException("source_magic_vector_shape");
        var factors=new int[15];
        for(int i=0;i<15;i++)
            if(!int.TryParse(fields[i+1],NumberStyles.AllowLeadingSign,CultureInfo.InvariantCulture,out factors[i])||
                factors[i].ToString(CultureInfo.InvariantCulture)!=fields[i+1])
                throw new InvalidDataException("source_magic_vector_canonical_int32");
        return new(value,factors);
    }
}
internal sealed record SourceRootMagicParameters(SourceMagicVectorParameters Damage,SourceMagicVectorParameters State)
{
    internal static SourceRootMagicParameters Compile(IReadOnlyList<(string Category,int Index,string Value)> records)
    {
        ArgumentNullException.ThrowIfNull(records);
        if(records.Count>384)throw new InvalidDataException("root_magic_record_budget");
        if(records.Any(r=>r.Category is not("SKILL_LEVEL_BASE_ATTRIB" or "SKILL_LEVEL_COST_ATTRIB" or "SKILL_LEVEL_MISSLE_ATTRIB" or "SKILL_MAGIC_DAMAGE_ATTRIB" or "SKILL_MAGIC_STATE_ATTRIB" or "SKILL_MAGIC_IMME_ATTRIB")))
            throw new InvalidDataException("root_magic_unknown_category");
        var magic=records.Where(r=>r.Category is "SKILL_MAGIC_DAMAGE_ATTRIB" or "SKILL_MAGIC_STATE_ATTRIB" or "SKILL_MAGIC_IMME_ATTRIB").ToArray();
        if(magic.Length!=2||magic[0].Category!="SKILL_MAGIC_DAMAGE_ATTRIB"||magic[1].Category!="SKILL_MAGIC_STATE_ATTRIB"||magic.Any(r=>r.Index!=1))
            throw new InvalidDataException("root_magic_effect_shape");
        return new(SourceMagicVectorParameters.Parse(magic[0].Value,"damage_life"),SourceMagicVectorParameters.Parse(magic[1].Value,"state_fetter"));
    }
}

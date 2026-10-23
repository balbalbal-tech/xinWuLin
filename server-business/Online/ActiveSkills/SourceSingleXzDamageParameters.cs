namespace Jianxia2.BusinessHost.ActiveSkills;

// A parameter compiler, not admission. The caller owns source identity, level,
// actor/target domains, scheduling and every non-damage part of the skill.
internal static class SourceSingleXzDamageParameters
{
    internal static SourceDamageLifeParameters Compile(IReadOnlyList<(string Category,int Index,string Value)> records)
    {
        ArgumentNullException.ThrowIfNull(records);
        if(records.Any(r=>r.Category is not("SKILL_LEVEL_BASE_ATTRIB" or "SKILL_LEVEL_COST_ATTRIB" or
            "SKILL_LEVEL_MISSLE_ATTRIB" or "SKILL_MAGIC_DAMAGE_ATTRIB" or "SKILL_MAGIC_STATE_ATTRIB" or "SKILL_MAGIC_IMME_ATTRIB")))
            throw new NotSupportedException("single_xz_unknown_category");
        if(records.Count>384)throw new InvalidDataException("single_xz_record_budget");
        // Never turn an unknown companion, immediate or state operation into a
        // damage-only skill. Empty categories are represented by no records.
        if(records.Any(r=>r.Category is "SKILL_MAGIC_STATE_ATTRIB" or "SKILL_MAGIC_IMME_ATTRIB"))
            throw new NotSupportedException("single_xz_companion_effect");
        var damage=records.Where(r=>r.Category=="SKILL_MAGIC_DAMAGE_ATTRIB").ToArray();
        if(damage.Length!=1||damage[0].Index!=1)
            throw new NotSupportedException("single_xz_damage_count_or_index");
        var p=SourceDamageLifeParameters.Parse(new(damage[0].Category,damage[0].Index,damage[0].Value));
        var f=p.Coefficients;
        if(p.Maximum!=0||f.A!=0||f.B!=0||f.C!=0||f.D!=0||f.E!=0||f.F!=0||f.Y!=0||f.X<0||f.Z<0||p.PA!=0||p.PC!=0)
            throw new NotSupportedException("single_xz_parameter_domain");
        return p;
    }
}

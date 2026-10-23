using System.Globalization;
using Jianxia2.BusinessHost.Training;

namespace Jianxia2.BusinessHost.ActiveSkills;

// Parameters only for the already admitted GS2336/2337 L1 consumers. Callers
// retain their complete original-source guards before passing Source.Value.
// This neither admits an actor/cast nor widens SourceDamageLifeParameters.
internal sealed record LegacySourceDamageMonsterParameters(FactorCoefficients Coefficients,
    int PA, int PB, int PC, int PD, int PX)
{
    internal static LegacySourceDamageMonsterParameters Parse(TumoSourceConfiguration source)
    {
        ArgumentNullException.ThrowIfNull(source);
        if (source.SkillId is not (2336 or 2337) || source.Level != 1 || source.Records is not { Count: 5 })
            throw new InvalidDataException("source_monster_parameters_domain");
        string[] categories = ["SKILL_LEVEL_BASE_ATTRIB", "SKILL_LEVEL_BASE_ATTRIB", "SKILL_LEVEL_COST_ATTRIB",
            "SKILL_LEVEL_MISSLE_ATTRIB", "SKILL_MAGIC_DAMAGE_ATTRIB"];
        int[] indices = [1, 2, 1, 1, 1];
        for (int i = 0; i < categories.Length; i++)
            if (source.Records[i] is not { } record || record.Category != categories[i] ||
                record.Index != indices[i] || record.Value is null)
                throw new InvalidDataException("source_monster_parameters_record_order");
        string[] fields = source.Records[4].Value.Split(',');
        if (fields.Length != 16 || fields[0] != "damage_life_monster")
            throw new InvalidDataException("source_monster_parameters_shape");
        var f = new int[15];
        for (int i = 0; i < f.Length; i++)
            if (!int.TryParse(fields[i + 1], NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out f[i]) ||
                f[i].ToString(CultureInfo.InvariantCulture) != fields[i + 1])
                throw new InvalidDataException("source_monster_parameters_canonical_int32");
        // Both existing consumers prove M=0. Do not silently introduce a cap.
        if (f[6] != 0) throw new InvalidDataException("source_monster_parameters_cap_not_supported");
        return new(new(f[0], f[1], f[2], f[3], f[4], f[5], f[7], f[8], f[9]),
            f[10], f[11], f[12], f[13], f[14]);
    }
}

using GsFoundation.PlayerZeroAttackSource;
using Jianxia2.BusinessHost.Training;
using Jianxia2.Shared;
using SourceAttack = GsFoundation.PlayerZeroAttackSource.PlayerZeroAttackSource;

namespace Jianxia2.BusinessHost.ActiveSkills;

// Per-impact pure provider. Public admission, two whole commits, resource policy,
// target lifetime and scheduling belong to a future distinct Lieyang plan owner.
internal static class LieyangRootCombatArithmetic
{
    internal const string Contract = "NEW-lieyang1056-1069-L1-real-blade-Type0-Series7-two-source-provider-v1";
    internal const string CanonicalRules =
        "GS1056-L1-damage_life-X100;GS1069-L1-damage_life-X120;PB20-PD100-PX100;" +
        "source-Type0-Series7-UseAR1;real1001-source0,3,53-instance1-generation1;" +
        "NEW-level1-route0-fivebase10-Dacheng-accuracy120-hitcap95;" +
        "NEW-zero-owner-modifiers-no-pet-Series7-table-indices0,0-fixeddef4-percent3-penetration10;" +
        "NEW-independent-external1664525+1013904223-probability3877+29573;" +
        "NEW-hit-actor-sample-twoP0-overrides-raw-weapon-factor-critical;" +
        "source-specific-ordinal-no-shared-root-Resolve-alias-no-cost-capability;" +
        "slow15-persistRaw3-proc1070-and-missile442-not-applied";
    internal static void ValidateSource() => LieyangSource.ValidateSource();
    internal static void ValidateSource(string root) => LieyangSource.ValidateSource(root);
    internal static BladePhysicalAttackSnapshot Capture(OnlineState state, uint id) =>
        ZhanmoRootCombatArithmetic.Capture(state, id);
    internal static void ValidateSnapshot(OnlineState state, uint id, BladePhysicalAttackSnapshot? snapshot) =>
        ZhanmoRootCombatArithmetic.ValidateSnapshot(state, id, snapshot);
    private static ExplicitZeroAttackDomain Domain() => ExplicitZeroAttackDomain.Require(
        ExplicitZeroAttackDomain.RequiredOwnerByteOffsets.ToArray().ToDictionary(x => x, _ => 0), true);

    // Independently sealed original L1 records, never caller/saved fields or a
    // mutable NEW cost-profile source. Full companion records are witnesses only.
    private static readonly Lazy<SourceDamageLifeParameters> PrimaryParameters=new(()=>LoadOriginalParameters(1056));
    private static readonly Lazy<SourceDamageLifeParameters> SecondaryParameters=new(()=>LoadOriginalParameters(1069));
    internal static SourceDamageLifeParameters OriginalParameters(int sourceSkillId)=>sourceSkillId switch
    {
        1056=>PrimaryParameters.Value,
        1069=>SecondaryParameters.Value,
        _=>throw new NotSupportedException("lieyang_original_parameter_source")
    };
    private static SourceDamageLifeParameters LoadOriginalParameters(int sourceSkillId)
    {
        ValidateSource(); // Retain all four original scripts plus master/helper gates.
        string root=Path.Combine(AppContext.BaseDirectory,"CombatSkills","Resources");
        return ReadOriginalParameters(sourceSkillId,File.ReadAllBytes(Path.Combine(root,"native","skillfunctions.lua")),
            File.ReadAllBytes(Path.Combine(root,"lieyang",sourceSkillId.ToString(System.Globalization.CultureInfo.InvariantCulture)+".lua")));
    }
    internal static SourceDamageLifeParameters ReadOriginalParameters(int sourceSkillId,byte[] helper,byte[] script)
    {
        LieyangSource.ValidateLua(sourceSkillId,script);
        // The reader authenticates the helper before its bounded, nonexecuting parse.
        var records=SourceSkillLiteralReader.ReadLevel(helper,script,1,7)
            .Select(r=>new TumoSourceRecord(r.Category,r.Index,r.Value)).ToArray();
        return CompileOriginalParameters(sourceSkillId,records);
    }
    internal static SourceDamageLifeParameters CompileOriginalParameters(int sourceSkillId,IReadOnlyList<TumoSourceRecord> records)
    {
        ArgumentNullException.ThrowIfNull(records);
        TumoSourceRecord[] exact=sourceSkillId switch
        {
            1056=>[new("SKILL_MAGIC_DAMAGE_ATTRIB",1,"damage_life,0,0,0,0,0,0,0,100,0,0,0,20,0,100,100")],
            1069=>[
                new("SKILL_LEVEL_BASE_ATTRIB",1,"skill_sub_skill1_probability,0"),
                new("SKILL_LEVEL_BASE_ATTRIB",2,"skill_sub_skill1_factor,0"),
                new("SKILL_LEVEL_BASE_ATTRIB",3,"skill_effect_persist_time,3"),
                new("SKILL_MAGIC_DAMAGE_ATTRIB",1,"damage_life,0,0,0,0,0,0,0,120,0,0,0,20,0,100,100"),
                new("SKILL_MAGIC_STATE_ATTRIB",1,"state_slow,0,0,0,0,0,0,0,0,0,15,0,20,0,100,100")],
            _=>throw new NotSupportedException("lieyang_original_parameter_source")
        };
        if(records.Count!=exact.Length)throw new InvalidDataException("lieyang_exact_source_configuration");
        var snapshot=records.ToArray();
        if(!snapshot.SequenceEqual(exact))throw new InvalidDataException("lieyang_exact_source_configuration");
        // M remains its own source field, not a mechanic/clock; the sealed L1 value is0.
        return SourceDamageLifeParameters.Parse(snapshot.Single(r=>r.Category=="SKILL_MAGIC_DAMAGE_ATTRIB"));
    }

    internal static BladeRootCombatTrace Resolve(int ordinal, BladePhysicalAttackSnapshot s, int hp,
        uint probabilitySeed, uint externalSeed, MobileBladeTargetHealthPolicy health, MobileDachengPassiveGrant? grant)
    {
        ArgumentNullException.ThrowIfNull(s);
        var plan = LieyangSource.CandidateImpact(ordinal);
        if (!MobileBladeRootEnduranceContract.IsKnownHealthPolicy(health) || hp < 1 || hp > health.MaxHp ||
            s.Version != 1 || s.InventoryRevision < 1 || s.PlayerLevel != 1 || s.PlayerRoute != 0 ||
            s.Detail != 3 || s.Durability != 70 || s.WeaponGuid == 0 || s.WeaponSerial != s.WeaponGuid ||
            s.SourceInstanceId != 1 || s.SourceGeneration != 1 ||
            s.Attributes != BladeRootCombatArithmetic.ProjectTestAttributes(1, 0))
            throw new NotSupportedException("lieyang_finite_domain");
        var rebuilt = GsFoundation.EquipmentAttackSource.EquipmentAttackSource.RebuildOrdinaryWeapon(
            MobileTumoEquipmentPolicy.Template, s.ItemSeed, s.CreationTime);
        if (s.PhysicalPacked != rebuilt.PhysicalPacked || s.MagicPacked != rebuilt.MagicPacked || s.WeaponSeries != rebuilt.Series)
            throw new InvalidDataException("lieyang_actual_blade");
        var projected = SourceAttack.Project(new(5, s.PlayerRoute, s.Attributes,
            new(true, 1, true, s.Detail, s.Durability, 1, s.PhysicalPacked, s.MagicPacked), s.WeaponSeries), Domain());
        if (projected.Physical != s.Physical || projected.Magic != s.Magic)
            throw new InvalidDataException("lieyang_actual_projection");
        int accuracy = BladeRootCombatArithmetic.DachengAccuracy(grant);
        int rate = TrainingArithmetic.HitRate(new(accuracy, 0, 0, 0, 10, 10, 5, 95));
        var parameters=OriginalParameters(plan.SourceSkillId);
        var hit = TrainingArithmetic.DrawProbability(probabilitySeed, rate);
        uint probability = hit.NextSeed, external = externalSeed;
        int probabilityDraws = 1, externalDraws = 0;
        int? actorDraw = null, weaponDraw = null, attack = null, weapon = null, raw = null;
        ProbabilityDraw? maximum = null, midpoint = null, factor = null;
        BladeRootCombatSettlement? settled = null;
        int chance = TrainingArithmetic.Probability(new(parameters.PA,parameters.PB,parameters.PC,parameters.PD,parameters.PX,0,0,1));
        if (!hit.Passed) return Trace("miss");
        int Rand()
        {
            external = unchecked(external * 1664525u + 1013904223u);
            int value = (int)(external >> 1); externalDraws++;
            if (externalDraws == 1 && s.Physical.Minimum != s.Physical.Maximum) actorDraw = value;
            else weaponDraw = value;
            return value;
        }
        uint Override(uint limit)
        {
            if (limit != 100) throw new NotSupportedException("lieyang_override_limit");
            var next = TrainingArithmetic.DrawProbability(probability, 0);
            probability = next.NextSeed; probabilityDraws++;
            if (maximum is null) maximum = next;
            else if (midpoint is null) midpoint = next;
            else throw new InvalidDataException("lieyang_override_count");
            return (uint)next.Draw;
        }
        var sample = SourceAttack.Sample(projected, Domain(), 0, 0, Rand, Override);
        if (sample.ProbabilityLcgDraws != 2 || sample.Values.ExternalRandDraws != externalDraws)
            throw new InvalidDataException("lieyang_sample_count");
        attack = sample.Values.Attack; weapon = sample.Values.Weapon;
        raw = TrainingArithmetic.Factor(new(new(0, 0, 0, 0, 0),
            parameters.Coefficients, attack.Value, weapon.Value, 1));
        factor = TrainingArithmetic.DrawProbability(probability, chance);
        probability = factor.Value.NextSeed; probabilityDraws++;
        if (!factor.Value.Passed) return Trace("factor_miss");
        if (TrainingArithmetic.SeriesFactor(0, 0) != 100) throw new InvalidDataException("lieyang_series_table");
        settled = BladeRootCombatArithmetic.SettleKnownRawFactor(raw.Value, hp, probability);
        probability = settled.CriticalDraw.NextSeed; probabilityDraws++;
        return Trace("hit");

        BladeRootCombatTrace Trace(string outcome) => new(Contract, plan.SourceSkillId, 11931, 1,
            s.PlayerLevel, s.PlayerRoute, s.Attributes, raw, chance, rate, probabilitySeed, probability,
            probabilityDraws, hit, factor, settled, hp, settled?.HpAfter ?? hp, settled?.Damage ?? 0, outcome)
        {
            DachengPassive = grant,
            PhysicalAttack = new(s, externalSeed, external, externalDraws, actorDraw, weaponDraw,
                maximum, midpoint, attack, weapon, raw)
        };
    }
}

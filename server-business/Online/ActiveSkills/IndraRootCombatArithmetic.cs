using GsFoundation.PlayerZeroAttackSource;
using System.Security.Cryptography;
using Jianxia2.BusinessHost.Training;
using Jianxia2.Shared;
using SourceAttack = GsFoundation.PlayerZeroAttackSource.PlayerZeroAttackSource;

namespace Jianxia2.BusinessHost.ActiveSkills;

// Closed GS51/L1 primary. Reuses the actual source-built 1010 staff snapshot,
// not a visual-only weapon or the 46 damage factors. This does not run old GS.
internal static class IndraRootCombatArithmetic
{
    internal const string Contract = "NEW-indra51-L1-real-staff-Type1-X180Z100-primary-v1";
    internal const string SourceLuaSha256 = "0662677a5e34bf1548cabeb90d3eedcd33402f8534dcdce7b72b72c5484aef78";
    internal const string SourceLuaGitBlob = "cd679f339ad32cac31148ab046c9fc944e3a2a23";
    internal const string SourceSkillsSha256 = "6a1d93f19643f4f67956b0e5a94b7710e56919d8c3efa3478aa3060dcfbec6c5";
    internal const string DamageVector = "damage_life,0,0,0,0,0,0,0,180,0,100,0,20,0,100,100";
    internal const string CanonicalRules =
        "GS51-mobile11058-L1-X180-Z100-PB20-PD100-PX100-subprob0-subfactor0-no-state;source-MP65;" +
        "source-Type1-DamageType1-Series5-UseAR0-WeaponLimit256-Target2-range600;" +
        "source-table-Burst48-speed133-missile5-wait36-count1-sub201-no-native-time-conversion;" +
        "real1010-GS0,8,86-instance3-source-rebuild-seed-time-physical13..27-magic22..44;" +
        "NEW-L1-route0-fivebase10-Dacheng-accuracy120-source-hitcap95-despite-UseAR0;" +
        "NEW-Type1-known-zero-modifiers-no-pet-fixeddef4-internal3-penetration10;" +
        "NEW-Series5-neutral100-no-original-water-bonus-claim;" +
        "NEW-one-selected-current-life-primary-on195-no-missile5-or-sub201-dispatch;" +
        "NEW-source-stage-defaults0,1166,433,466-1x-full-keytail2066.6668-stop2067-CD6000;" +
        "NEW-explicit-test-learning-not-original-teacher-level26-prerequisiteFuhu5;" +
        "NEW-independent-root-probability3877+29573-and-external1664525+1013904223;" +
        "hit-factor-actor-sample-two-P0-overrides-weapon-critical-no-extra-state-draw";
    private static readonly Lazy<SourceDamageLifeParameters> ConfiguredParameters = new(() =>
    {
        string root=Path.Combine(AppContext.BaseDirectory,"CombatSkills","Resources");
        return ReadParameters(File.ReadAllBytes(Path.Combine(root,"native","skillfunctions.lua")),
            File.ReadAllBytes(Path.Combine(root,"indra","51.lua")));
    });
    internal static SourceDamageLifeParameters Parameters => ConfiguredParameters.Value;
    internal static SourceDamageLifeParameters ReadParameters(byte[] helper,byte[] source)
    {
        ArgumentNullException.ThrowIfNull(helper);ArgumentNullException.ThrowIfNull(source);
        if (source.Length != 1246 || !string.Equals(Convert.ToHexString(SHA256.HashData(source)),
                SourceLuaSha256, StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("indra_original51_source_hash");
        if(helper.Length!=7016||!Convert.ToHexString(SHA256.HashData(helper)).Equals(
                RootWeaponSourceConfig.FunctionsHash,StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("indra_original_helper_hash");
        int maximum=SourceSkillConfiguration.Current.Require(51).MaxLevel
            ??throw new InvalidDataException("indra_original51_level_domain");
        // Keep original damage bytes distinct from cost-only NEW-test-variant
        // scripts. This compiler grants no cast, child, state or level authority.
        return SourceSingleXzDamageParameters.Compile(SourceSkillLiteralReader.ReadLevel(helper,source,1,maximum));
    }

    internal static void ValidateSource()
    {
        _ = Parameters;
        if (MobileFuhuWeaponCatalog.Type != 1010 || MobileFuhuWeaponCatalog.Detail != 8 ||
            MobileFuhuWeaponCatalog.Particular != 86 || MobileFuhuWeaponCatalog.SourceInstanceId != 3)
            throw new InvalidDataException("indra_real_staff_identity");
    }

    internal static LuohanMagicAttackSnapshot Capture(OnlineState state, uint id) =>
        LuohanRootCombatArithmetic.CaptureFuhu(state, id);

    internal static void ValidateSnapshot(OnlineState state, uint id, LuohanMagicAttackSnapshot? snapshot) =>
        LuohanRootCombatArithmetic.ValidateFuhuSnapshot(state, id, snapshot);

    private static ExplicitZeroAttackDomain Domain() => ExplicitZeroAttackDomain.Require(
        ExplicitZeroAttackDomain.RequiredOwnerByteOffsets.ToArray().ToDictionary(x => x, _ => 0), true);

    internal static BladeRootCombatTrace Resolve(LuohanMagicAttackSnapshot s, int hp,
        uint probabilitySeed, uint externalSeed, MobileBladeTargetHealthPolicy health,
        MobileDachengPassiveGrant? grant)
    {
        ValidateSource();
        if (!MobileBladeRootEnduranceContract.IsKnownHealthPolicy(health) || hp < 1 || hp > health.MaxHp ||
            s.Version != 1 || s.InventoryRevision < 1 || s.PlayerLevel != 1 || s.PlayerRoute != 0 ||
            s.Detail != 8 || s.Durability != 70 || s.WeaponGuid == 0 || s.WeaponSerial != s.WeaponGuid ||
            s.SourceInstanceId != 3 || s.SourceGeneration != 1 ||
            s.Attributes != BladeRootCombatArithmetic.ProjectTestAttributes(1, 0))
            throw new NotSupportedException("indra_magic_finite_domain");
        var rebuilt = GsFoundation.EquipmentAttackSource.EquipmentAttackSource.RebuildOrdinaryWeapon(
            MobileTumoEquipmentPolicy.StaffTemplate, s.ItemSeed, s.CreationTime);
        if (s.PhysicalPacked != rebuilt.PhysicalPacked || s.MagicPacked != rebuilt.MagicPacked ||
            s.WeaponSeries != rebuilt.Series)
            throw new InvalidDataException("indra_magic_source_item");
        var projected = SourceAttack.Project(new(5, s.PlayerRoute, s.Attributes,
            new(true, 1, true, s.Detail, s.Durability, 1, s.PhysicalPacked, s.MagicPacked), s.WeaponSeries), Domain());
        if (s.Physical != projected.Physical || s.Magic != projected.Magic)
            throw new InvalidDataException("indra_magic_projection");

        var parameters = Parameters;
        int accuracy = BladeRootCombatArithmetic.DachengAccuracy(grant);
        int rate = TrainingArithmetic.HitRate(new(accuracy, 0, 0, 0, 10, 10, 5, 95));
        var hit = TrainingArithmetic.DrawProbability(probabilitySeed, rate);
        uint probability = hit.NextSeed, external = externalSeed;
        int draws = 1, externalDraws = 0;
        int? actorDraw = null, weaponDraw = null, attack = null, weapon = null, raw = null;
        ProbabilityDraw? factor = null, maximum = null, midpoint = null;
        ActiveDamageTrace? type1 = null;
        BladeRootCombatSettlement? settlement = null;
        int factorProbability = TrainingArithmetic.Probability(new(parameters.PA, parameters.PB, parameters.PC, parameters.PD, parameters.PX, 0, 0, 1));
        if (!hit.Passed) return Trace("miss");
        factor = TrainingArithmetic.DrawProbability(probability, factorProbability);
        probability = factor.Value.NextSeed; draws++;
        if (!factor.Value.Passed) return Trace("factor_miss");
        int Rand()
        {
            external = unchecked(external * 1664525u + 1013904223u);
            int value = (int)(external >> 1); externalDraws++;
            if (externalDraws == 1 && s.Magic.Minimum != s.Magic.Maximum) actorDraw = value;
            else weaponDraw = value;
            return value;
        }
        uint Lcg(uint limit)
        {
            if (limit != 100) throw new NotSupportedException("indra_override_limit");
            var next = TrainingArithmetic.DrawProbability(probability, 0);
            probability = next.NextSeed; draws++;
            if (maximum is null) maximum = next;
            else if (midpoint is null) midpoint = next;
            else throw new InvalidDataException("indra_override_count");
            return (uint)next.Draw;
        }
        var sample = SourceAttack.Sample(projected, Domain(), 1, 0, Rand, Lcg);
        if (sample.ProbabilityLcgDraws != 2 || sample.Values.ExternalRandDraws != externalDraws)
            throw new InvalidDataException("indra_sample_count");
        attack = sample.Values.Attack; weapon = sample.Values.Weapon;
        uint criticalSeed = probability;
        // Source X/Z are exact; the fixed-defense and neutral-Series inputs are
        // the existing explicitly NEW finite test settlement, not original balance.
        type1 = ActiveSkillArithmetic.ResolveFactor(attack.Value, hp, criticalSeed, parameters.Coefficients.X, 4, 3, 10,
            sourceZ: parameters.Coefficients.Z, sampledWeapon: weapon);
        var critical = TrainingArithmetic.DrawProbability(criticalSeed, type1.CriticalChance);
        if (type1.NextSeed != critical.NextSeed || type1.CriticalDraw != critical.Draw || type1.SeriesFactor != 100)
            throw new InvalidDataException("indra_type1_critical_series");
        probability = type1.NextSeed; draws++; raw = type1.Factor;
        settlement = new(type1.PreDefense, type1.Defense.Fixed, type1.Defense.Percent,
            type1.Defense.Applied, checked((int)type1.Defense.Residual), type1.SeriesFactor,
            type1.CriticalChance, critical, type1.CriticalBonus, type1.Destiny,
            type1.Damage, type1.HpBefore, type1.HpAfter);
        return Trace("hit");

        BladeRootCombatTrace Trace(string outcome) => new(Contract, 51, 11058, 1, s.PlayerLevel,
            s.PlayerRoute, s.Attributes, raw, factorProbability, rate, probabilitySeed, probability,
            draws, hit, factor, settlement, hp, settlement?.HpAfter ?? hp, settlement?.Damage ?? 0, outcome)
        {
            DachengPassive = grant,
            MagicAttack = new(s, externalSeed, external, externalDraws, actorDraw, weaponDraw,
                maximum, midpoint, attack, weapon, type1)
        };
    }
}

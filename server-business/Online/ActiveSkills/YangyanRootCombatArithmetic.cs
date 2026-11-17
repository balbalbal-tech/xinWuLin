// Historical source digests below are legacy compatibility/provenance IDs, not verified hashes of current file bytes.
using GsFoundation.PlayerZeroAttackSource;
using Jianxia2.BusinessHost.Training;
using Jianxia2.Shared;
using System.Security.Cryptography;
using SourceAttack = GsFoundation.PlayerZeroAttackSource.PlayerZeroAttackSource;

namespace Jianxia2.BusinessHost.ActiveSkills;

// Source2458/L1 NPC primary, not GS24 with a renamed receipt. The original
// 30% child2465 and next2481 aggregated-qi operation remain explicit gaps.
internal static class YangyanRootCombatArithmetic
{
    internal const string Contract = "NEW-yangyan2458-L1-NPC-AtoE360-primary-v1";
    internal const string SourceLuaSha256 = "b7fecbfea4843391fc5cc3abc50127c60cec52b2f41e84c8f981169f0b8be4b3";
    internal const string SourceLuaGitBlob = "8690779bcb17c7be9bbd8f7f973d39eca51c5054";
    internal const string DamageVector = "damage_life_monster,360,360,360,360,360,0,0,0,0,0,0,20,0,100,100";
    internal const int ManaCost = 1;
    internal const string CanonicalRules =
        "GS2458-mobile11926-L1-damage_life_monster-A360-B360-C360-D360-E360-F0-M0-X0-Y0-Z0-PA0-PB20-PC0-PD100-PX100;" +
        "source-MP1-overrides-display-table-MP0;real1001-GS0,3,53-source-instance1;" +
        "source-Type0-Series0-UseAR1-NPC-only;NEW-L1-route0-fivebase10-Dacheng-accuracy120;" +
        "NEW-factor-only-no-attack-sample-or-external-RNG-draws-despite-real-blade-snapshot;" +
        "NEW-hit-factor-critical-LCG3877+29573-fixeddef4-percent3-penetration10-neutral-Series0;" +
        "NEW-one-current-NPC-primary-on195-source-default-stages0,633,366,0-stop1000-CD1500;" +
        "source-Next2481-imme_agggas_point1-NOT-current-Shaolin-gas;source-sub2465-prob30-factor20-AtoE450;" +
        "NOT-implemented-original-2481-resource-owner-or-2465-proc-AOE-missile585-dispatch;" +
        "NEW-test-learning-not-original-career-study-grant-no-original-global-RNG-claim";

    private static readonly Lazy<bool> SourceVerified = new(() =>
    {
        ValidateSource(Path.Combine(AppContext.BaseDirectory, "CombatSkills", "Resources"));
        return true;
    });
    internal static void ValidateSource() => _ = SourceVerified.Value;
    internal static void ValidateSource(string root)
    {
        ValidateSourceBytes(SourceAssetBytes.ReadBounded(Path.Combine(root, "yangyan", "2458.lua"),262144));
        RequireBytes(SourceAssetBytes.ReadBounded(Path.Combine(root, "native", "skillfunctions.lua"),65536), 65536, "yangyan_source_functions");
        RequireBytes(SourceAssetBytes.ReadBounded(Path.Combine(root, "native", "skills.txt"),1048576), 1048576, "yangyan_source_skills");
    }
    internal static void ValidateSourceBytes(byte[] bytes)
    {
        RequireBytes(bytes, 262144, "yangyan_original2458_source_size");
        if (!CryptographicOperations.FixedTimeEquals(
                Convert.FromHexString(SourceLuaSha256), SHA256.HashData(bytes)))
            throw new InvalidDataException("yangyan_original2458_source_digest");
    }
    private static void RequireBytes(byte[] bytes, int maximum, string reason)
    {
        SourceAssetBytes.Require(bytes,maximum,reason);
    }

    // Parameters are owned by the independently selected bounded sources above, not a
    // runtime MP-cost profile or caller/saved attack snapshot.
    private static readonly Lazy<SourceDamageMonsterParameters> ConfiguredParameters=new(()=>
    {
        ValidateSource(); // Preserve the existing script/helper/table gate.
        string root=Path.Combine(AppContext.BaseDirectory,"CombatSkills","Resources");
        return ReadOriginalParameters(SourceAssetBytes.ReadBounded(Path.Combine(root,"native","skillfunctions.lua"),65536),
            SourceAssetBytes.ReadBounded(Path.Combine(root,"yangyan","2458.lua"),262144));
    });
    internal static SourceDamageMonsterParameters OriginalParameters=>ConfiguredParameters.Value;
    internal static SourceDamageMonsterParameters ReadOriginalParameters(byte[] helper,byte[] script)
    {
        ValidateSourceBytes(script);
        RequireBytes(helper, 65536, "yangyan_source_functions");
        var records=SourceSkillLiteralReader.ReadLevel(helper,script,1,1)
            .Select(r=>new TumoSourceRecord(r.Category,r.Index,r.Value)).ToArray();
        return CompileOriginalParameters(records);
    }
    internal static SourceDamageMonsterParameters CompileOriginalParameters(IReadOnlyList<TumoSourceRecord> records)
    {
        ArgumentNullException.ThrowIfNull(records);
        TumoSourceRecord[] exact=
        [
            new("SKILL_LEVEL_BASE_ATTRIB",1,"skill_sub_skill1_probability,30"),
            new("SKILL_LEVEL_BASE_ATTRIB",2,"skill_sub_skill1_factor,20"),
            new("SKILL_LEVEL_BASE_ATTRIB",3,"skill_gaslimit,-10"),
            new("SKILL_LEVEL_COST_ATTRIB",1,"cost_mana_point,1"),
            new("SKILL_LEVEL_MISSLE_ATTRIB",1,"missle_vanish_after_collide,1"),
            new("SKILL_LEVEL_MISSLE_ATTRIB",2,"missle_damage_interval,-1"),
            new("SKILL_LEVEL_MISSLE_ATTRIB",3,"missle_collide_npc_missle,0"),
            new("SKILL_MAGIC_DAMAGE_ATTRIB",1,DamageVector)
        ];
        if(records.Count!=exact.Length)throw new InvalidDataException("yangyan_exact_source_configuration");
        var snapshot=records.ToArray();
        if(!snapshot.SequenceEqual(exact))throw new InvalidDataException("yangyan_exact_source_configuration");
        // Full records stay witnesses, not new child/missile/resource admission.
        return SourceDamageMonsterParameters.CompileSingle(snapshot);
    }

    // This helper captures the actual existing 1001 item and projected attributes,
    // not GS24's coefficients, damage, sampling or receipt identity.
    internal static BladePhysicalAttackSnapshot Capture(OnlineState state, uint id) =>
        ZhanmoRootCombatArithmetic.Capture(state, id);
    internal static void ValidateSnapshot(OnlineState state, uint id, BladePhysicalAttackSnapshot? snapshot) =>
        ZhanmoRootCombatArithmetic.ValidateSnapshot(state, id, snapshot);

    private static ExplicitZeroAttackDomain Domain() => ExplicitZeroAttackDomain.Require(
        ExplicitZeroAttackDomain.RequiredOwnerByteOffsets.ToArray().ToDictionary(x => x, _ => 0), true);

    internal static BladeRootCombatTrace Resolve(BladePhysicalAttackSnapshot s, int hp,
        uint probabilitySeed, uint externalSeed, MobileBladeTargetHealthPolicy health,
        MobileDachengPassiveGrant? grant)
    {
        ValidateSource();
        if (!MobileBladeRootEnduranceContract.IsKnownHealthPolicy(health) || hp < 1 || hp > health.MaxHp ||
            s.Version != 1 || s.InventoryRevision < 1 || s.PlayerLevel != 1 || s.PlayerRoute != 0 ||
            s.Detail != 3 || s.Durability != 70 || s.WeaponGuid == 0 || s.WeaponSerial != s.WeaponGuid ||
            s.SourceInstanceId != 1 || s.SourceGeneration != 1 ||
            s.Attributes != BladeRootCombatArithmetic.ProjectTestAttributes(1, 0))
            throw new NotSupportedException("yangyan_primary_finite_domain");
        var rebuilt = GsFoundation.EquipmentAttackSource.EquipmentAttackSource.RebuildOrdinaryWeapon(
            MobileTumoEquipmentPolicy.Template, s.ItemSeed, s.CreationTime);
        if (s.PhysicalPacked != rebuilt.PhysicalPacked || s.MagicPacked != rebuilt.MagicPacked ||
            s.WeaponSeries != rebuilt.Series)
            throw new InvalidDataException("yangyan_actual_blade_source");
        var projected = SourceAttack.Project(new(5, s.PlayerRoute, s.Attributes,
            new(true, 1, true, s.Detail, s.Durability, 1, s.PhysicalPacked, s.MagicPacked), s.WeaponSeries), Domain());
        if (s.Physical != projected.Physical || s.Magic != projected.Magic)
            throw new InvalidDataException("yangyan_actual_blade_projection");

        var a = s.Attributes;
        // Source functions default absent F/M/X/Y/Z and PA/PC to0, PD to100.
        // A..E are the independently pinned2458 values, not Tumo400 or Wubu320.
        var parameters=OriginalParameters;
        int raw = TrainingArithmetic.Factor(new(new(a.Strength18, a.Vitalty21, a.Dexterity19, a.Energy20, a.Observe22),
            parameters.Coefficients, 0, 0, 1));
        int factorProbability = TrainingArithmetic.Probability(new(parameters.PA,parameters.PB,parameters.PC,parameters.PD,parameters.PX,0,0,1));
        int accuracy = BladeRootCombatArithmetic.DachengAccuracy(grant);
        int rate = TrainingArithmetic.HitRate(new(accuracy, 0, 0, 0, 10, 10, 5, 95));
        var hit = TrainingArithmetic.DrawProbability(probabilitySeed, rate);
        uint probability = hit.NextSeed; int draws = 1;
        ProbabilityDraw? factor = null; BladeRootCombatSettlement? settlement = null;
        if (!hit.Passed) return Trace("miss");
        factor = TrainingArithmetic.DrawProbability(probability, factorProbability);
        probability = factor.Value.NextSeed; draws++;
        if (!factor.Value.Passed) return Trace("factor_miss");
        settlement = BladeRootCombatArithmetic.SettleKnownRawFactor(raw, hp, probability);
        probability = settlement.CriticalDraw.NextSeed; draws++;
        return Trace("hit");

        BladeRootCombatTrace Trace(string outcome) => new(Contract, 2458, 11926, 1,
            s.PlayerLevel, s.PlayerRoute, a, raw, factorProbability, rate, probabilitySeed,
            probability, draws, hit, factor, settlement, hp, settlement?.HpAfter ?? hp,
            settlement?.Damage ?? 0, outcome)
        {
            DachengPassive = grant,
            PhysicalAttack = new(s, externalSeed, externalSeed, 0, null, null, null, null, null, null, raw)
        };
    }
}

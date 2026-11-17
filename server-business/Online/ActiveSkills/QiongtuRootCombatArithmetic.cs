// Historical source digests below are legacy compatibility/provenance IDs, not verified hashes of current file bytes.
using Jianxia2.BusinessHost.Training;
using Jianxia2.Shared;

namespace Jianxia2.BusinessHost.ActiveSkills;

// Separate exact2336 monster-primary candidate. No registration, cost debit,
// cast receipt, missile dispatch or child2340 admission occurs in this helper.
internal static class QiongtuRootCombatArithmetic
{
    internal const string Contract = "NEW-qiongtu2336-L1-real1009-NPC-AtoE432-primary-v1";
    internal const string SourceLuaGitBlob = "afac5b83b699eff9ff9cdae41c6b3eb21e525a76";
    internal const string DamageVector = "damage_life_monster,432,432,432,432,432,0,0,0,0,0,0,20,0,100,100";
    internal const int ManaCost = 1;
    internal const string CanonicalRules =
        "source2336-mobile11802-L1-MP1-monster-A432-B432-C432-D432-E432-F0-M0-X0-Y0-Z0-PA0-PB20-PC0-PD100-PX100;" +
        "source-GsType1-DamageType0-Series0-UseAR1-WeaponMask32;real1009-GS0,5,29-instance8-not-blade;" +
        "source-ValidObject128-Missile69-single-MissileWait16-Sub2340-prob30-factor20;" +
        "NEW-private-root-primary-only-NOT-source-missile69-or-child2340-proc-dispatch;" +
        "NEW-level1-route0-fivebase10-Dacheng-accuracy120-fixeddef4-percent3-penetration10-neutralSeries0;" +
        "NEW-factor-only-no-weapon-sample-no-external-draw-despite-validated-real-stick-snapshot;" +
        "NEW-independent-private-hit-factor-critical-LCG3877+29573-not-original-global-RNG;" +
        "NOT-ADMITTED-learning-cost-cooldown-wire-history-hooks-pending-separate-public-contract";

    private static readonly Lazy<TumoSourceConfiguration> Source = new(() =>
    {
        string root = Path.Combine(AppContext.BaseDirectory, "CombatSkills", "Resources");
        ValidateSourceTableBytes(SourceAssetBytes.ReadBounded(Path.Combine(root, "native", "skills.txt"),1048576));
        var config = QiongtuSourceConfig.ReadOriginalLiteral(2336, 1,
            SourceAssetBytes.ReadBounded(Path.Combine(root, "native", "skillfunctions.lua"),65536),
            SourceAssetBytes.ReadBounded(Path.Combine(root, "qiongtu", "2336.lua"),262144));
        ValidateConfiguration(config); return config;
    });
    private static readonly Lazy<SourceDamageMonsterParameters> Parameters = new(() =>
        SourceDamageMonsterParameters.Parse(Source.Value));
    internal static void ValidateSource() => _ = Source.Value;
    internal static void ValidateSourceTableBytes(byte[] bytes)
    {
        SourceAssetBytes.Require(bytes, 1048576, "skill_table_size");
    }
    internal static void ValidateConfiguration(TumoSourceConfiguration config)
    {
        TumoSourceRecord[] expected =
        [
            new("SKILL_LEVEL_BASE_ATTRIB",1,"skill_sub_skill1_probability,30"),
            new("SKILL_LEVEL_BASE_ATTRIB",2,"skill_sub_skill1_factor,20"),
            new("SKILL_LEVEL_COST_ATTRIB",1,"cost_mana_point,1"),
            new("SKILL_LEVEL_MISSLE_ATTRIB",1,"missle_collide_npc_missle,0"),
            new("SKILL_MAGIC_DAMAGE_ATTRIB",1,DamageVector)
        ];
        if (config.SkillId != 2336 || config.Level != 1 || config.ManaPointCost != ManaCost ||
            config.Records is null || !config.Records.SequenceEqual(expected))
            throw new InvalidDataException("qiongtu_exact_original_source_configuration");
    }
    // Reuse only the already closed real1009 inventory/snapshot producer.116's
    // source parameters, mana, attack sampling and damage are never called.
    internal static BladePhysicalAttackSnapshot Capture(OnlineState state, uint id) =>
        RootWeaponLiveCombatAdapter.Capture(116, state, id);
    internal static void ValidateSnapshot(OnlineState state, uint id, BladePhysicalAttackSnapshot? snapshot) =>
        RootWeaponLiveCombatAdapter.ValidateSnapshot(116, state, id, snapshot);
    internal static BladeRootCombatTrace Resolve(BladePhysicalAttackSnapshot s, int hp,
        uint probabilitySeed, uint externalSeed, MobileBladeTargetHealthPolicy health,
        MobileDachengPassiveGrant? grant,int primaryDamageCapPercent=0)
    {
        ValidateSource();
        // This shape validation rebuilds the original1009 instance and projected
        // values; using it does not evaluate116 or advance either RNG stream.
        RootWeaponCombatArithmetic.ValidateHistoricalSnapshot(116, s, s);
        if (!MobileBladeRootEnduranceContract.IsKnownHealthPolicy(health) || hp < 1 || hp > health.MaxHp)
            throw new NotSupportedException("qiongtu_known_current_monster_health_domain");
        var a = s.Attributes;
        var parameters = Parameters.Value;
        int raw = TrainingArithmetic.Factor(new(new(a.Strength18, a.Vitalty21, a.Dexterity19, a.Energy20, a.Observe22),
            parameters.Coefficients, 0, 0, 1));
        int chance = TrainingArithmetic.Probability(new(parameters.PA, parameters.PB, parameters.PC, parameters.PD, parameters.PX, 0, 0, 1));
        int rate = TrainingArithmetic.HitRate(new(BladeRootCombatArithmetic.DachengAccuracy(grant), 0, 0, 0, 10, 10, 5, 95));
        var hit = TrainingArithmetic.DrawProbability(probabilitySeed, rate);
        uint probability = hit.NextSeed; int draws = 1;
        ProbabilityDraw? factor = null; BladeRootCombatSettlement? settlement = null;
        if (!hit.Passed) return Trace("miss");
        factor = TrainingArithmetic.DrawProbability(probability, chance); probability = factor.Value.NextSeed; draws++;
        if (!factor.Value.Passed) return Trace("factor_miss");
        settlement = BladeRootCombatArithmetic.SettleKnownRawFactor(raw, hp, probability);
        if(primaryDamageCapPercent is <0 or >100)throw new InvalidDataException("qiongtu_primary_cap_percent");
        if(primaryDamageCapPercent>0&&hp>1)
        {
            int cap=Math.Min(hp-1,checked(health.MaxHp*primaryDamageCapPercent/100));
            int damage=Math.Min(settlement.Damage,cap);
            settlement=settlement with{Damage=damage,HpAfter=checked(hp-damage)};
        }
        probability = settlement.CriticalDraw.NextSeed; draws++;
        return Trace("hit");
        BladeRootCombatTrace Trace(string outcome) => new(Contract, 2336, 11802, 1,
            s.PlayerLevel, s.PlayerRoute, a, raw, chance, rate, probabilitySeed, probability, draws,
            hit, factor, settlement, hp, settlement?.HpAfter ?? hp, settlement?.Damage ?? 0, outcome)
        {
            DachengPassive = grant,
            PhysicalAttack = new(s, externalSeed, externalSeed, 0, null, null, null, null, null, null, raw)
        };
    }

    // Explicit NEW child arithmetic. The source identifies probability 30 and
    // factor 20, but does not establish the child's runtime effect formula.
    // This adjustable rule applies 20% of the committed primary damage and
    // clamps it to the same target life. It has no independent RNG draws.
    internal static BladeRootCombatTrace ResolveChild(BladeRootCombatTrace parent,int hp,uint seed)
    {
        if(parent.SourceSkillId!=2336||parent.Damage<1||hp<1)throw new InvalidDataException("qiongtu_child_parent_receipt");
        int requested=checked((int)((long)parent.Damage*MobileQiongtuSubskillContract.FactorPercent/100));
        int damage=Math.Min(hp,requested);int after=checked(hp-damage);
        var sentinel=new ProbabilityDraw(seed,-1,false);
        var settlement=new BladeRootCombatSettlement(requested,0,0,0,requested,100,0,sentinel,0,1000,damage,hp,after);
        return new(MobileQiongtuSubskillContract.PolicyId,MobileQiongtuSubskillContract.ChildSkillId,11802,MobileQiongtuSubskillContract.ChildLevel,parent.ActualPlayerLevel,parent.ActualPlayerRoute,
            parent.Attributes,requested,0,100,seed,seed,0,new ProbabilityDraw(seed,-1,true),null,settlement,hp,after,damage,"hit")
        {DachengPassive=parent.DachengPassive};
    }
}

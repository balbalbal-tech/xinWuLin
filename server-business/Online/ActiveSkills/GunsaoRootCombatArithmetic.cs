using System.Security.Cryptography;
using Jianxia2.BusinessHost.Training;
using Jianxia2.Shared;

namespace Jianxia2.BusinessHost.ActiveSkills;

// Reconstructed from backed-up2336 finite adapter using newly verified2337 data.
// Separate exact2337 monster-primary candidate; new recovery verification pending. No registration, cost debit,
// cast receipt, missile dispatch or child2342 admission occurs in this helper.
internal static class GunsaoRootCombatArithmetic
{
    internal const string Contract = "NEW-gunsao2337-L1-real1009-NPC-AtoE162-primary-v1";
    internal const string SourceLuaGitBlob = "d0c7c8f18210cf35dde5019aeec968bb8eb6f96c";
    internal const string DamageVector = "damage_life_monster,162,162,162,162,162,0,0,0,0,0,0,20,0,100,100";
    internal const int ManaCost = 1;
    internal const string CanonicalRules =
        "source2337-mobile11803-L1-MP1-monster-A162-B162-C162-D162-E162-F0-M0-X0-Y0-Z0-PA0-PB20-PC0-PD100-PX100;" +
        "source-GsType1-DamageType0-Series0-UseAR1-WeaponMask32;real1009-GS0,5,29-instance8-not-blade;" +
        "source-ValidObject128-Missile596-single-MissileWait16-Sub2342-prob30-factor20;" +
        "NEW-private-root-primary-only-NOT-source-missile596-or-child2342-proc-dispatch;" +
        "NEW-level1-route0-fivebase10-Dacheng-accuracy120-fixeddef4-percent3-penetration10-neutralSeries0;NEW-bounded-Type0-defense-ordering-not-source-GsType1-dispatch;" +
        "NEW-factor-only-no-weapon-sample-no-external-draw-despite-validated-real-stick-snapshot;" +
        "NEW-independent-private-hit-factor-critical-LCG3877+29573-not-original-global-RNG;" +
        "NOT-ADMITTED-learning-cost-cooldown-wire-history-hooks-pending-separate-public-contract";

    private static readonly Lazy<TumoSourceConfiguration> Source = new(() =>
    {
        string root = Path.Combine(AppContext.BaseDirectory, "CombatSkills", "Resources");
        ValidateSourceTableBytes(File.ReadAllBytes(Path.Combine(root, "native", "skills.txt")));
        var config = GunsaoSourceConfig.ReadOriginalLiteral(2337, 1,
            File.ReadAllBytes(Path.Combine(root, "native", "skillfunctions.lua")),
            File.ReadAllBytes(Path.Combine(root, "gunsao", "2337.lua")));
        ValidateConfiguration(config); return config;
    });
    private static readonly Lazy<SourceDamageMonsterParameters> Parameters = new(() =>
        SourceDamageMonsterParameters.Parse(Source.Value));
    internal static void ValidateSource() => _ = Source.Value;
    internal static void ValidateSourceTableBytes(byte[] bytes)
    {
        if(bytes.Length!=470245 || !Convert.ToHexString(SHA256.HashData(bytes)).Equals(
            "6a1d93f19643f4f67956b0e5a94b7710e56919d8c3efa3478aa3060dcfbec6c5",StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("gunsao_source_skill_table_pin");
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
        if (config.SkillId != 2337 || config.Level != 1 || config.ManaPointCost != ManaCost ||
            config.Records is null || !config.Records.SequenceEqual(expected))
            throw new InvalidDataException("gunsao_exact_original_source_configuration");
    }
    // Reuse only the already closed real1009 inventory/snapshot producer.116's
    // source parameters, mana, attack sampling and damage are never called.
    internal static BladePhysicalAttackSnapshot Capture(OnlineState state, uint id) =>
        RootWeaponLiveCombatAdapter.Capture(116, state, id);
    internal static void ValidateSnapshot(OnlineState state, uint id, BladePhysicalAttackSnapshot? snapshot) =>
        RootWeaponLiveCombatAdapter.ValidateSnapshot(116, state, id, snapshot);
    internal static BladeRootCombatTrace Resolve(BladePhysicalAttackSnapshot s, int hp,
        uint probabilitySeed, uint externalSeed, MobileBladeTargetHealthPolicy health,
        MobileDachengPassiveGrant? grant)
    {
        ValidateSource();
        // This shape validation rebuilds the original1009 instance and projected
        // values; using it does not evaluate116 or advance either RNG stream.
        RootWeaponCombatArithmetic.ValidateHistoricalSnapshot(116, s, s);
        if (!MobileBladeRootEnduranceContract.IsKnownHealthPolicy(health) || hp < 1 || hp > health.MaxHp)
            throw new NotSupportedException("gunsao_known_current_monster_health_domain");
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
        probability = settlement.CriticalDraw.NextSeed; draws++;
        return Trace("hit");
        BladeRootCombatTrace Trace(string outcome) => new(Contract, 2337, 11803, 1,
            s.PlayerLevel, s.PlayerRoute, a, raw, chance, rate, probabilitySeed, probability, draws,
            hit, factor, settlement, hp, settlement?.HpAfter ?? hp, settlement?.Damage ?? 0, outcome)
        {
            DachengPassive = grant,
            PhysicalAttack = new(s, externalSeed, externalSeed, 0, null, null, null, null, null, null, raw)
        };
    }
}

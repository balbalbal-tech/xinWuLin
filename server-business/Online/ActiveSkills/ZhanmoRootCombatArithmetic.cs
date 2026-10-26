using System.Text.Json.Serialization;
using GsFoundation.PlayerBaseAttributes;
using GsFoundation.PlayerZeroAttackSource;
using GsFoundation.EquipmentAttackSource;
using Jianxia2.BusinessHost.Training;
using Jianxia2.Shared;
using SourceAttack = GsFoundation.PlayerZeroAttackSource.PlayerZeroAttackSource;

namespace Jianxia2.BusinessHost.ActiveSkills;

internal sealed record BladePhysicalAttackSnapshot(
    [property:JsonRequired] int Version,
    [property:JsonRequired] long InventoryRevision,
    [property:JsonRequired] uint WeaponGuid,
    [property:JsonRequired] uint WeaponSerial,
    [property:JsonRequired] long SourceInstanceId,
    [property:JsonRequired] int SourceGeneration,
    [property:JsonRequired] uint ItemSeed,
    [property:JsonRequired] uint CreationTime,
    [property:JsonRequired] int Detail,
    [property:JsonRequired] ushort Durability,
    [property:JsonRequired] int PhysicalPacked,
    [property:JsonRequired] int MagicPacked,
    [property:JsonRequired] int WeaponSeries,
    [property:JsonRequired] int PlayerLevel,
    [property:JsonRequired] int PlayerRoute,
    [property:JsonRequired] ProjectedFiveAttributes Attributes,
    [property:JsonRequired] AttackPair Physical,
    [property:JsonRequired] AttackPair Magic);

// No attack is sampled on a hit-roll miss. In that case SampledAttack/Weapon
// and both RawFactor fields remain null. Old two-root records still serialize
// their original integer values. Both seeds remain explicit.
internal sealed record BladePhysicalAttackTrace(
    [property:JsonRequired] BladePhysicalAttackSnapshot Snapshot,
    [property:JsonRequired] uint ExternalSeedBefore,
    [property:JsonRequired] uint ExternalSeedAfter,
    [property:JsonRequired] int ExternalDrawCount,
    [property:JsonRequired] int? AttackExternalDraw,
    [property:JsonRequired] int? WeaponExternalDraw,
    [property:JsonRequired] ProbabilityDraw? MaximumOverrideDraw,
    [property:JsonRequired] ProbabilityDraw? MidpointOverrideDraw,
    [property:JsonRequired] int? SampledAttack,
    [property:JsonRequired] int? SampledWeapon,
    [property:JsonRequired] int? EvaluatedRawFactor);

internal static class ZhanmoRootCombatArithmetic
{
    internal const string Contract = "NEW-zhanmo24-L1-real-blade-Type0-Series7-indices0-v1";
    internal const string CanonicalRules = "source24-mobile11036-L1-MP2-damage_life-X180;"+
        "actual-level1-route0;NEW-fivebase10-cap0-flat0-percent0-injury0;"+
        "NEW-all-listed-owner-modifiers0-no-pet-active1;real-source-blade-0,3,53-rebuilt-pair;"+
        "source-player-project-kind5-Type0-mode0;source-attack-then-two-P0-override-then-rawWeapon;"+
        "NEW-private-independent-rand-shaped1664525+1013904223-and-probability3877+29573;"+
        "NEW-hit100-dodge0-effectiveLevelDiff0;source-hit10,10,5,95;"+
        "NEW-Type0-fixeddef4-percentdef3-penetration10-identity-adjustment;"+
        "source-Series7-table-NEW-indices0,0;NEW-critical0-destiny0;"+
        "source-factor-X180-M0-PB20-PD100-PX100;no-enmity-child160-missile56-special-state";
    private static readonly Lazy<ZhanmoRootFactor> Factor = new(() =>
    {
        string root = Path.Combine(AppContext.BaseDirectory, "CombatSkills", "Resources");
        return ZhanmoRootFactor.Parse(TumoSourceConfig.ReadOriginalLiteral("zhanmo",24, 1,
            File.ReadAllBytes(Path.Combine(root, "native", "skillfunctions.lua")),
            File.ReadAllBytes(Path.Combine(root, "zhanmo", "24.lua"))));
    });
    private static ExplicitZeroAttackDomain Domain() => ExplicitZeroAttackDomain.Require(
        ExplicitZeroAttackDomain.RequiredOwnerByteOffsets.ToArray().ToDictionary(x => x, _ => 0), true);
    private static EquippedWeapon Item(BladePhysicalAttackSnapshot s) =>
        new(true, 1, true, s.Detail, s.Durability, 1, s.PhysicalPacked, s.MagicPacked);
    private static ProjectedPlayerAttack Project(BladePhysicalAttackSnapshot s) =>
        SourceAttack.Project(new(5, s.PlayerRoute, s.Attributes, Item(s), s.WeaponSeries), Domain());

    internal static BladePhysicalAttackSnapshot Capture(OnlineState state, uint id)
    {
        if (!MobileBladeRootCombatPolicy.WorldEnabled(state) || !MobileTumoEquipmentPolicy.View(state, id).Approved)
            throw new InvalidOperationException("zhanmo_known_equipped_source_blade_required");
        return CaptureSource(state, id);
    }
    private static BladePhysicalAttackSnapshot CaptureSource(OnlineState state, uint id)
    {
        MobileTumoEquipmentPolicy.ValidatePlayer(state, id);
        var owner = MobileTumoEquipmentPolicy.Find(state, id)!; var item = owner.Item;
        int level = state.Gameplay.Actors[id].Level, route = state.AdventurePlayers[id].Route;
        var attributes = BladeRootCombatArithmetic.ProjectTestAttributes(level, route);
        var s = new BladePhysicalAttackSnapshot(1, owner.Revision, item.Guid, item.Serial, item.SourceInstanceId,
            item.SourceGeneration, item.ItemSeed, item.CreationTime, MobileTumoWeaponCatalog.Detail,
            item.CurrentDurability, item.PhysicalPacked, item.MagicPacked, item.Series, level, route, attributes, default, default);
        var projected = Project(s);
        return s with { Physical = projected.Physical, Magic = projected.Magic };
    }
    internal static void ValidateSnapshot(OnlineState state, uint id, BladePhysicalAttackSnapshot? s)
    {
        if (s is null) throw new InvalidDataException("zhanmo_attack_snapshot_required");
        var current = CaptureSource(state, id);
        // Completed casts remain valid after a later legal unequip/re-equip.
        // The source instance is immutable; only its inventory revision may grow.
        if (s.InventoryRevision < 1 || s.InventoryRevision > current.InventoryRevision ||
            (s with { InventoryRevision = current.InventoryRevision }) != current)
            throw new InvalidDataException("zhanmo_attack_snapshot_source_identity");
    }
    // The only callers select one of these exact root/continuation specifications.
    // Sampling, RNG order, defense and health settlement share this one body.
    private sealed record PhysicalRootSpec(int Source, int Display, string Contract, bool SourceSeries7);
    private static readonly PhysicalRootSpec OrdinaryStaffSpec = new(6, 11277, OrdinaryStaffRootCombatArithmetic.Contract, true);
    internal static BladeRootCombatTrace ResolveOrdinaryStaff(BladePhysicalAttackSnapshot s,int hp,uint probabilitySeed,uint externalSeed,
        MobileBladeTargetHealthPolicy health,MobileDachengPassiveGrant? grant)=>
        ResolveCore(OrdinaryStaffSpec,s,hp,probabilitySeed,externalSeed,health,grant);
    private static readonly PhysicalRootSpec OrdinaryGloveSpec = new(2, 11001, OrdinaryGloveRootCombatArithmetic.Contract, true);
    internal static BladeRootCombatTrace ResolveOrdinaryGlove(BladePhysicalAttackSnapshot s,int hp,uint probabilitySeed,uint externalSeed,
        MobileBladeTargetHealthPolicy health,MobileDachengPassiveGrant? grant)=>
        ResolveCore(OrdinaryGloveSpec,s,hp,probabilitySeed,externalSeed,health,grant);
    private static readonly PhysicalRootSpec OrdinaryBladeSpec = new(3, 11017, OrdinaryBladeRootCombatArithmetic.Contract, true);
    internal static BladeRootCombatTrace ResolveOrdinaryBlade(BladePhysicalAttackSnapshot s,int hp,uint probabilitySeed,uint externalSeed,
        MobileBladeTargetHealthPolicy health,MobileDachengPassiveGrant? grant)=>
        ResolveCore(OrdinaryBladeSpec,s,hp,probabilitySeed,externalSeed,health,grant);
    internal static BladeRootCombatTrace ResolveConfiguredBlade(BladePhysicalAttackSnapshot s,int hp,uint probabilitySeed,uint externalSeed,MobileBladeTargetHealthPolicy health,MobileDachengPassiveGrant? grant)=>
        ResolveCore(new(3,11017,ConfiguredWeaponCombatContract.Sha256,true),s,hp,probabilitySeed,externalSeed,health,grant,true);
    private static readonly PhysicalRootSpec ZhanmoSpec = new(24, 11036, Contract, true);
    private static readonly PhysicalRootSpec RanmuSpec = new(27, 11037, RanmuRootCombatArithmetic.Contract, false);
    private static readonly PhysicalRootSpec FengmoSpec = new(25, 11040, FengmoRootCombatArithmetic.Contract, true);
    private static readonly PhysicalRootSpec WuchangSpec = new(28, 11041, WuchangRootCombatArithmetic.Contract, true);
    private static readonly PhysicalRootSpec DamoSpec = new(31, 11038, DamoRootCombatArithmetic.Contract, true);
    private static readonly PhysicalRootSpec DamoNextSpec = new(172, 11038, DamoNextCombatArithmetic.Contract, true);
    private static readonly PhysicalRootSpec WuchangNextSpec = new(1910, 11041, WuchangNextCombatArithmetic.Contract, false);
    internal static BladeRootCombatTrace Resolve(BladePhysicalAttackSnapshot s, int currentHp,
        uint probabilitySeed, uint externalSeed, MobileBladeTargetHealthPolicy health) =>
        ResolveSource(24, s, currentHp, probabilitySeed, externalSeed, health);
    internal static BladeRootCombatTrace ResolveSource(int source, BladePhysicalAttackSnapshot s, int currentHp,
        uint probabilitySeed, uint externalSeed, MobileBladeTargetHealthPolicy health, MobileDachengPassiveGrant? dachengPassive = null) =>
        ResolveCore(source switch { 24 => ZhanmoSpec, 27 => RanmuSpec, 25 => FengmoSpec, 28 => WuchangSpec, 31 => DamoSpec, 172 => DamoNextSpec, 1910 => WuchangNextSpec,
            _ => throw new NotSupportedException("blade_physical_root_source") },
            s, currentHp, probabilitySeed, externalSeed, health, dachengPassive);
    private static BladeRootCombatTrace ResolveCore(PhysicalRootSpec spec, BladePhysicalAttackSnapshot s, int currentHp,
        uint probabilitySeed, uint externalSeed, MobileBladeTargetHealthPolicy health, MobileDachengPassiveGrant? dachengPassive,bool configured=false)
    {
        if (!MobileBladeRootEnduranceContract.IsKnownHealthPolicy(health) || currentHp < 1 || currentHp > health.MaxHp ||
            s.Version != (configured?2:1) || configured&&(spec.Source!=3||!MobileDachengPassiveContract.IsGrantValid(dachengPassive)) || s.PlayerLevel != 1 || s.PlayerRoute != 0 || s.Detail != (spec.Source==2?0:spec.Source==6?8:3) || s.Durability == 0 ||
            s.WeaponGuid == 0 || s.WeaponSerial == 0 || (configured?s.SourceInstanceId is<10 or>int.MaxValue:s.SourceInstanceId != (spec.Source==2?2:spec.Source==6?3:1)) || s.SourceGeneration != 1 ||
            s.Attributes != BladeRootCombatArithmetic.ProjectTestAttributes(s.PlayerLevel, s.PlayerRoute))
            throw new NotSupportedException("zhanmo_actual_finite_attack_domain");
        var projected = configured?SourceAttack.Project(new(5,s.PlayerRoute,s.Attributes,new(true,checked((int)s.SourceInstanceId),true,s.Detail,s.Durability,1,s.PhysicalPacked,s.MagicPacked),s.WeaponSeries),Domain()):Project(s);
        if (projected.Physical != s.Physical || projected.Magic != s.Magic)
            throw new InvalidDataException("zhanmo_projected_attack_mismatch");
        int accuracy = BladeRootCombatArithmetic.DachengAccuracy(dachengPassive);
        int rate = TrainingArithmetic.HitRate(new(accuracy, 0, 0, 0, 10, 10, 5, 95));
        var hit = TrainingArithmetic.DrawProbability(probabilitySeed, rate);
        uint external = externalSeed, probability = hit.NextSeed;
        int externalDraws = 0, probabilityDraws = 1;
        int? actorDraw = null, weaponDraw = null, attack = null, weapon = null, raw = null;
        ProbabilityDraw? maximum = null, midpoint = null, factorDraw = null;
        BladeRootCombatSettlement? settled = null;
        if (!hit.Passed) return Trace("miss");
        int NextExternal()
        {
            external = unchecked(external * 1664525u + 1013904223u);
            int value = (int)(external >> 1); externalDraws++;
            if (externalDraws == 1 && s.Physical.Minimum != s.Physical.Maximum) actorDraw = value;
            else weaponDraw = value;
            return value;
        }
        uint NextProbability(uint limit)
        {
            if (limit != 100) throw new NotSupportedException("zhanmo_probability_limit");
            var next = TrainingArithmetic.DrawProbability(probability, 0); probability = next.NextSeed; probabilityDraws++;
            if (maximum is null) maximum = next; else if (midpoint is null) midpoint = next;
            else throw new InvalidDataException("zhanmo_override_draw_count");
            return (uint)next.Draw;
        }
        var sampled = SourceAttack.Sample(projected, Domain(), 0, 0, NextExternal, NextProbability);
        if (sampled.ProbabilityLcgDraws != 2 || sampled.Values.ExternalRandDraws != externalDraws)
            throw new InvalidDataException("zhanmo_source_sample_draws");
        attack = sampled.Values.Attack; weapon = sampled.Values.Weapon;
        KnownBladeFactorInt K(int v) => KnownBladeFactorInt.FromKnown(v);
        int factorProbability;
        if (spec.Source is 2 or 3 or 6)
        {
            // Original ordinary Lua X100; no skill PB20 or GS24 X180.
            raw = attack.Value; factorProbability = 100;
        }
        else if (spec.Source == 24)
        {
            var result = Factor.Value.Evaluate(new(K(attack.Value), K(weapon.Value), K(0)));
            raw = result.RawFactor; factorProbability = result.FactorProbability;
        }
        else if (spec.Source == 25)
        {
            var result = FengmoRootCombatArithmetic.Evaluate(attack.Value, weapon.Value);
            raw = result.RawFactor; factorProbability = result.FactorProbability;
        }
        else if (spec.Source == 28)
        {
            var result = WuchangRootCombatArithmetic.Evaluate(attack.Value, weapon.Value);
            raw = result.RawFactor; factorProbability = result.FactorProbability;
        }
        else if (spec.Source == 31)
        {
            var result = DamoRootCombatArithmetic.Evaluate(attack.Value, weapon.Value);
            raw = result.RawFactor; factorProbability = result.FactorProbability;
        }
        else if (spec.Source == 172)
        {
            var result = DamoNextCombatArithmetic.Evaluate(attack.Value, weapon.Value);
            raw = result.RawFactor; factorProbability = result.FactorProbability;
        }
        else if (spec.Source == 1910)
        {
            var result = WuchangNextCombatArithmetic.Evaluate(attack.Value, weapon.Value);
            raw = result.RawFactor; factorProbability = result.FactorProbability;
        }
        else
        {
            var result = RanmuRootCombatArithmetic.Evaluate(attack.Value, weapon.Value);
            raw = result.RawFactor; factorProbability = result.FactorProbability;
        }
        factorDraw = TrainingArithmetic.DrawProbability(probability, factorProbability);
        probability = factorDraw.Value.NextSeed; probabilityDraws++;
        if (!factorDraw.Value.Passed) return Trace("factor_miss");
        // Sources24/25/28/31 retain their original Series7/table branch with NEW0/0.
        // Source27 has original Series1 and source1910 has blank/0 Series.
        // Their explicit NEW neutral100 policies do not recover those dispatches.
        if (spec.SourceSeries7 && TrainingArithmetic.SeriesFactor(0, 0) != 100)
            throw new InvalidDataException("zhanmo_series_table");
        settled = BladeRootCombatArithmetic.SettleKnownRawFactor(raw.Value, currentHp, probability);
        probability = settled.CriticalDraw.NextSeed; probabilityDraws++;
        return Trace("hit");

        BladeRootCombatTrace Trace(string outcome) => new(spec.Contract, spec.Source, spec.Display, 1, s.PlayerLevel, s.PlayerRoute,
            s.Attributes, raw, 100, rate, probabilitySeed, probability, probabilityDraws, hit, factorDraw, settled,
            currentHp, settled?.HpAfter ?? currentHp, settled?.Damage ?? 0, outcome)
        { DachengPassive = dachengPassive, PhysicalAttack = new(s, externalSeed, external, externalDraws, actorDraw, weaponDraw, maximum, midpoint, attack, weapon, raw) };
    }
}

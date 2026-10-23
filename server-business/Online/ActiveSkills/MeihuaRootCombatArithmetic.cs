using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Serialization;
using GsFoundation.PlayerBaseAttributes;
using GsFoundation.PlayerZeroAttackSource;
using Jianxia2.BusinessHost.Training;
using Jianxia2.Shared;
using SourceAttack = GsFoundation.PlayerZeroAttackSource.PlayerZeroAttackSource;

namespace Jianxia2.BusinessHost.ActiveSkills;

// All five scalars are mandatory and nullable deliberately: omitted and null
// values must fail, not silently become zero or the old test profile's ten.
// The public owner bridge supplies this witness from its named persisted policy.
internal sealed record MeihuaAttributeWitness(
    [property: JsonRequired] int Version,
    [property: JsonRequired] string ProducerId,
    [property: JsonRequired] string ProducerHash,
    [property: JsonRequired] string WorldPolicy,
    [property: JsonRequired] string WorldHash,
    [property: JsonRequired] uint Character,
    [property: JsonRequired] int Generation,
    [property: JsonRequired] int PlayerLevel,
    [property: JsonRequired] int PlayerRoute,
    [property: JsonRequired] long ActorRevision,
    [property: JsonRequired] long PlayerRevision,
    [property: JsonRequired] long WeaponOwnerRevision,
    [property: JsonRequired] int? Strength,
    [property: JsonRequired] int? RootBone,
    [property: JsonRequired] int? Dexterity,
    [property: JsonRequired] int? Energy,
    [property: JsonRequired] int? Observe);

internal sealed record MeihuaRootSnapshot(
    [property: JsonRequired] int Version,
    [property: JsonRequired] MeihuaAttributeWitness Attributes,
    [property: JsonRequired] LuohanMagicAttackSnapshot Glove);

internal sealed record MeihuaRootResolution(
    [property: JsonRequired] MeihuaRootSnapshot Snapshot,
    [property: JsonRequired] BladeRootCombatTrace Combat,
    [property: JsonRequired] uint ExternalSeedBefore,
    [property: JsonRequired] uint ExternalSeedAfter,
    [property: JsonRequired] int ExternalDrawCount);

internal static class MeihuaRootCombatArithmetic
{
    internal const string Contract = "NEW-meihua2374-L1-NPC-explicit-five-Type1-primary-v1";
    internal const string ProducerId = "NEW-root-L1-route0-finite-attributes-v1";
    internal const string ProducerRules =
        "NEW-explicit-world-owned-five-projected-values-not-original-birth;" +
        "five-nullable-required-no-defaults-0..10050;L1-route0;" +
        "bind-world-policy-hash-character-generation-actor-player-weapon-owner-revisions;" +
        "source-factor-order-strength-rootbone-dexterity-energy-observe;" +
        "owner-must-persist-producer-and-recompute-values-from-its-declared-policy";
    internal static readonly string ProducerHash =
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(ProducerRules))).ToLowerInvariant();
    internal const string CanonicalRules =
        "GS2374-mobile11063-L1-NPC-only-damage_life_monster-AtoE200-FMXYZ0-PB20-PD100-PX100;" +
        "source-Type1-Series0-UseAR1-MP1-Gas0-gaslimit-10-real1005-glove;" +
        "mandatory-explicit-projected-five-attributes-with-producer-witness-no-X30-or-five10-fallback;" +
        "NEW-single-current-NPC-primary-on195-source-stage0,133,566,0;" +
        "NEW-hit-factor-critical-private-LCG3877+29573-external-stream-unchanged;" +
        "NEW-no-attack-sampling-because-X-F-PA0-not-native-draw-order;" +
        "source-Type1-defense-NEW-fixed4-percent3-penetration10-neutral-Series0-100;" +
        "NEW-L1-route0-effective-level-difference0-dodge0-accuracy-from-accepted-Dacheng;" +
        "NEW-critical-modifiers0-destiny-modifiers0;" +
        "source2377-imme_agggas_point1-and-Unity678-Recovery-not-applied-no-PVP-AOE-missile-combo";

    internal static void ValidateSource() => MeihuaSource.ValidateSource();
    private static ExplicitZeroAttackDomain Domain() => ExplicitZeroAttackDomain.Require(
        ExplicitZeroAttackDomain.RequiredOwnerByteOffsets.ToArray().ToDictionary(x => x, _ => 0), true);

    internal static ProjectedFiveAttributes RequireAttributes(MeihuaAttributeWitness? a)
    {
        if (a is null) throw new InvalidDataException("meihua_attribute_witness_required");
        if (a.Version != 1 || a.ProducerId != ProducerId || a.ProducerHash != ProducerHash)
            throw new InvalidDataException("meihua_attribute_producer_identity");
        if (string.IsNullOrWhiteSpace(a.WorldPolicy) || a.WorldPolicy.Length > 256 ||
            !IsHash(a.WorldHash) || a.Character == 0 || a.Generation < 1 ||
            a.PlayerLevel != 1 || a.PlayerRoute != 0 || a.ActorRevision < 1 ||
            a.PlayerRevision < 1 || a.WeaponOwnerRevision < 1)
            throw new InvalidDataException("meihua_attribute_owner_fence");
        int Read(int? value, string name)
        {
            if (!value.HasValue) throw new NotSupportedException("meihua_attribute_unknown_" + name);
            if (value.Value is < 0 or > 10050)
                throw new NotSupportedException("meihua_attribute_out_of_domain_" + name);
            return value.Value;
        }
        return new(Read(a.Strength, "strength"), Read(a.Dexterity, "dexterity"),
            Read(a.Energy, "energy"), Read(a.RootBone, "root_bone"), Read(a.Observe, "observe"));
    }
    private static bool IsHash(string? s) => s is { Length: 64 } &&
        s.All(c => c is >= '0' and <= '9' or >= 'a' and <= 'f');

    private static ProjectedPlayerAttack Project(LuohanMagicAttackSnapshot s) => SourceAttack.Project(
        new(5, s.PlayerRoute, s.Attributes,
            new(true, 1, true, s.Detail, s.Durability, 1, s.PhysicalPacked, s.MagicPacked),
            s.WeaponSeries), Domain());

    // No producer here. The owner bridge must explicitly provide and retain a
    // witness. This API cannot grant a skill or make a missing stat known.
    internal static MeihuaRootSnapshot Capture(OnlineState state, uint id, MeihuaAttributeWitness? witness)
    {
        var values = RequireAttributes(witness);
        var a = witness!;
        ValidateOwner(state, id, a, historical: false);
        if (MobileTumoEquipmentPolicy.View(state, id) is not { Approved: true, Type: MobileLuohanWeaponCatalog.Type })
            throw new InvalidOperationException("meihua_actual_glove_equipped_required");
        var item = MobileTumoEquipmentPolicy.Instance(state, id, MobileLuohanWeaponCatalog.Type);
        var glove = new LuohanMagicAttackSnapshot(1, a.WeaponOwnerRevision, item.Guid, item.Serial,
            item.SourceInstanceId, item.SourceGeneration, item.ItemSeed, item.CreationTime, 0,
            item.CurrentDurability, item.PhysicalPacked, item.MagicPacked, item.Series,
            a.PlayerLevel, a.PlayerRoute, values, default, default);
        var attack = Project(glove);
        var result = new MeihuaRootSnapshot(1, a, glove with { Physical = attack.Physical, Magic = attack.Magic });
        ValidateSnapshotShape(result);
        return result;
    }

    private static void ValidateOwner(OnlineState state, uint id, MeihuaAttributeWitness a, bool historical)
    {
        if (!MobileBladeRootCombatPolicy.WorldEnabled(state) ||
            state.MobileTumoWorld is not { } world ||
            !state.AdventurePlayers.TryGetValue(id, out var player) ||
            !state.Gameplay.Actors.TryGetValue(id, out var actor) ||
            MobileTumoEquipmentPolicy.Find(state, id) is not { } owner ||
            a.Character != id || a.Generation != player.CharacterGeneration ||
            a.WorldPolicy != world.Policy || a.WorldHash != world.Sha256 ||
            a.PlayerLevel != actor.Level || a.PlayerRoute != player.Route ||
            (historical
                ? a.ActorRevision > actor.Revision || a.PlayerRevision > player.Revision || a.WeaponOwnerRevision > owner.Revision
                : a.ActorRevision != actor.Revision || a.PlayerRevision != player.Revision || a.WeaponOwnerRevision != owner.Revision))
            throw new InvalidDataException("meihua_attribute_live_owner_mismatch");
        MobileTumoEquipmentPolicy.ValidatePlayer(state, id);
    }

    internal static void ValidateSnapshot(OnlineState state, uint id, MeihuaRootSnapshot? snapshot)
    {
        ValidateSnapshotShape(snapshot);
        var s = snapshot!;
        ValidateOwner(state, id, s.Attributes, historical: true);
        // Historical replay validates the persistent source instance, not which
        // weapon happens to be currently equipped after later legal exchanges.
        var item = MobileTumoEquipmentPolicy.Instance(state, id, MobileLuohanWeaponCatalog.Type);
        var g = s.Glove;
        if (g.WeaponGuid != item.Guid || g.WeaponSerial != item.Serial ||
            g.SourceInstanceId != item.SourceInstanceId || g.SourceGeneration != item.SourceGeneration ||
            g.ItemSeed != item.ItemSeed || g.CreationTime != item.CreationTime ||
            g.Durability != item.CurrentDurability || g.PhysicalPacked != item.PhysicalPacked ||
            g.MagicPacked != item.MagicPacked || g.WeaponSeries != item.Series)
            throw new InvalidDataException("meihua_historical_glove_instance_mismatch");
        // The caller must additionally replay its persisted attribute producer:
        // a policy hash is an identity witness, not proof of its scalar contents.
    }

    internal static void ValidateProducerReplay(MeihuaRootSnapshot? snapshot, MeihuaAttributeWitness? reproduced)
    {
        ValidateSnapshotShape(snapshot);
        _ = RequireAttributes(reproduced);
        if (snapshot!.Attributes != reproduced)
            throw new InvalidDataException("meihua_attribute_producer_replay");
    }

    internal static void ValidateSnapshotShape(MeihuaRootSnapshot? snapshot)
    {
        if (snapshot is null || snapshot.Version != 1 || snapshot.Glove is null)
            throw new InvalidDataException("meihua_snapshot_required");
        var values = RequireAttributes(snapshot.Attributes);
        var s = snapshot.Glove;
        if (s.Version != 1 || s.InventoryRevision != snapshot.Attributes.WeaponOwnerRevision ||
            s.PlayerLevel != 1 || s.PlayerRoute != 0 || s.Detail != 0 || s.Durability != 70 ||
            s.WeaponGuid != MobileLuohanWeaponCatalog.WireGuid(snapshot.Attributes.Character) ||
            s.WeaponSerial != s.WeaponGuid || s.SourceInstanceId != 2 || s.SourceGeneration != 1 ||
            s.Attributes != values)
            throw new InvalidDataException("meihua_glove_snapshot_identity");
        var rebuilt = GsFoundation.EquipmentAttackSource.EquipmentAttackSource.RebuildOrdinaryWeapon(
            MobileTumoEquipmentPolicy.GloveTemplate, s.ItemSeed, s.CreationTime);
        if (s.PhysicalPacked != rebuilt.PhysicalPacked || s.MagicPacked != rebuilt.MagicPacked ||
            s.WeaponSeries != rebuilt.Series)
            throw new InvalidDataException("meihua_glove_source_rebuild");
        var projected = Project(s);
        if (s.Physical != projected.Physical || s.Magic != projected.Magic)
            throw new InvalidDataException("meihua_explicit_attribute_attack_projection");
    }

    // NPC-only is a mandatory typed input, not inferred from caller names.
    // Current target UID/epoch/creation/range and stage ownership remain the Host's
    // transactional responsibility; this pure function never mutates HP.
    internal static MeihuaRootResolution Resolve(MeihuaRootSnapshot snapshot, bool targetIsNpc,
        int hp, uint probabilitySeed, uint externalSeed, MobileBladeTargetHealthPolicy health,
        MobileDachengPassiveGrant? grant)
    {
        ValidateSource();
        ValidateSnapshotShape(snapshot);
        if (!targetIsNpc) throw new NotSupportedException("meihua_damage_life_monster_npc_only");
        if (!MobileBladeRootEnduranceContract.IsKnownHealthPolicy(health) || hp < 1 || hp > health.MaxHp)
            throw new NotSupportedException("meihua_target_health_domain");
        var parameters = MeihuaSource.Parameters;
        var a = snapshot.Glove.Attributes;
        // Real A/B/C/D/E positions: strength/root-bone/dexterity/energy/observe.
        int raw = TrainingArithmetic.Factor(new(
            new(a.Strength18, a.Vitalty21, a.Dexterity19, a.Energy20, a.Observe22),
            parameters.Coefficients, 0, 0, 1));
        int factorProbability = TrainingArithmetic.Probability(new(parameters.PA, parameters.PB, parameters.PC, parameters.PD, parameters.PX, 0, 0, 1));
        int accuracy = BladeRootCombatArithmetic.DachengAccuracy(grant);
        int hitRate = TrainingArithmetic.HitRate(new(accuracy, 0, 0, 0, 10, 10, 5, 95));
        var hit = TrainingArithmetic.DrawProbability(probabilitySeed, hitRate);
        uint probability = hit.NextSeed;
        int draws = 1;
        ProbabilityDraw? factor = null;
        BladeRootCombatSettlement? settlement = null;
        if (!hit.Passed) return Result("miss");
        factor = TrainingArithmetic.DrawProbability(probability, factorProbability);
        probability = factor.Value.NextSeed; draws++;
        if (!factor.Value.Passed) return Result("factor_miss");
        checked
        {
            // Source Type1 defense, with separately named NEW finite defense
            // inputs and neutral Series0. Do not pass raw as fake sampled Attack.
            int preDefense = Math.Max(raw, 1);
            var defense = ActiveSkillArithmetic.Defense(preDefense, 4, 3, 10);
            const int neutralSeries = 100;
            long afterSeries = defense.Residual * neutralSeries / 100;
            var criticalValues = new CriticalAttributes(0, 0, 0, 0, 0, 0);
            int chance = TrainingArithmetic.CriticalChance(criticalValues);
            var critical = TrainingArithmetic.DrawProbability(probability, chance);
            probability = critical.NextSeed; draws++;
            int bonus = critical.Passed ? TrainingArithmetic.CriticalDamageBonus(criticalValues) : 0;
            long afterCritical = critical.Passed ? afterSeries * (100 + bonus) / 100 : afterSeries;
            int destiny = TrainingArithmetic.DestinyPerThousand(new(0, 0));
            long afterDestiny = afterCritical * destiny / 1000;
            int damage = (int)Math.Min(Math.Max(afterDestiny, 1), hp);
            settlement = new(preDefense, defense.Fixed, defense.Percent, defense.Applied,
                (int)defense.Residual, neutralSeries, chance, critical, bonus, destiny, damage, hp, hp - damage);
        }
        return Result("hit");

        MeihuaRootResolution Result(string outcome) => new(snapshot,
            new BladeRootCombatTrace(Contract, 2374, 11063, 1, 1, 0, a, raw,
                factorProbability, hitRate, probabilitySeed, probability, draws, hit, factor, settlement,
                hp, settlement?.HpAfter ?? hp, settlement?.Damage ?? 0, outcome)
            { DachengPassive = grant },
            externalSeed, externalSeed, 0);
    }
}

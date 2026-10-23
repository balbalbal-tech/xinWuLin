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
internal sealed record BawangAttributeWitness(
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

internal sealed record BawangRootSnapshot(
    [property: JsonRequired] int Version,
    [property: JsonRequired] BawangAttributeWitness Attributes,
    [property: JsonRequired] BladePhysicalAttackSnapshot Glove);

internal sealed record BawangRootResolution(
    [property: JsonRequired] BawangRootSnapshot Snapshot,
    [property: JsonRequired] BladeRootCombatTrace Combat,
    [property: JsonRequired] uint ExternalSeedBefore,
    [property: JsonRequired] uint ExternalSeedAfter,
    [property: JsonRequired] int ExternalDrawCount);

internal static class BawangRootCombatArithmetic
{
    internal const string Contract = "NEW-bawang107-L1-real1005-explicit-five-physical-primary-v1";
    internal const string ProducerId = "NEW-bawang107-L1-route0-finite-attributes-v1";
    internal const string ProducerRules =
        "NEW-explicit-world-owned-five-projected-values-not-original-birth;" +
        "five-nullable-required-no-defaults-0..10050;L1-route0;" +
        "bind-world-policy-hash-character-generation-actor-player-weapon-owner-revisions;" +
        "source-factor-order-strength-rootbone-dexterity-energy-observe;" +
        "owner-must-persist-producer-and-recompute-values-from-its-declared-policy";
    internal static readonly string ProducerHash =
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(ProducerRules))).ToLowerInvariant();
    internal const string CanonicalRules =
        "source107-mobile11793-L1-damage_life-AtoEFMYZ0-X180-PA0-PB20-PC0-PD100-PX100-MP4;" +
        "source-GsType1-GsDamageType0-GsSeries7-UseAR1-WeaponMask1-distinct-fields-not-settlement-alias;" +
        "real1005-glove-detail0-source-instance2-generation1-original-template-seed-time-durability70;" +
        "mandatory-explicit-five-attributes-with-producer-witness-no-five10-or-X30-fallback;" +
        "source-player-kind5-physical-Type0-mode0-actor-sample-then-two-P0-overrides-then-rawWeapon;" +
        "NEW-independent-external1664525+1013904223-and-probability3877+29573-not-original-global-RNG;" +
        "NEW-L1-route0-NPC-only-Dacheng-accuracy-dodge0-effective-leveldiff0-source-hitcap95;" +
        "NEW-Type0-settlement-fixeddef4-percent3-penetration10-neutral-Series7-indices0,0-critical0-destiny0;" +
        "no-RNG-sample-on-hit-miss;retain-source-physical-proof-on-miss-with-null-sampled-and-raw-values;" +
        "source-vertigo15-persist1-unexecuted-no-control-owner;child236-L1-probability0-factor0-no-proc-draw;" +
        "no-missile61-or-AOE-or-PVP-dispatch;source-raw-range96-and-interval18-not-milliseconds";
    internal static readonly string ArithmeticRulesSha256 =
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(CanonicalRules))).ToLowerInvariant();

    internal static void ValidateSource() => BawangSource.ValidateSource();
    private static ExplicitZeroAttackDomain Domain() => ExplicitZeroAttackDomain.Require(
        ExplicitZeroAttackDomain.RequiredOwnerByteOffsets.ToArray().ToDictionary(x => x, _ => 0), true);

    internal static ProjectedFiveAttributes RequireAttributes(BawangAttributeWitness? a)
    {
        if (a is null) throw new InvalidDataException("bawang_attribute_witness_required");
        if (a.Version != 1 || a.ProducerId != ProducerId || a.ProducerHash != ProducerHash)
            throw new InvalidDataException("bawang_attribute_producer_identity");
        if (string.IsNullOrWhiteSpace(a.WorldPolicy) || a.WorldPolicy.Length > 256 ||
            !IsHash(a.WorldHash) || a.Character == 0 || a.Generation < 1 ||
            a.PlayerLevel != 1 || a.PlayerRoute != 0 || a.ActorRevision < 1 ||
            a.PlayerRevision < 1 || a.WeaponOwnerRevision < 1)
            throw new InvalidDataException("bawang_attribute_owner_fence");
        int Read(int? value, string name)
        {
            if (!value.HasValue) throw new NotSupportedException("bawang_attribute_unknown_" + name);
            if (value.Value is < 0 or > 10050)
                throw new NotSupportedException("bawang_attribute_out_of_domain_" + name);
            return value.Value;
        }
        return new(Read(a.Strength, "strength"), Read(a.Dexterity, "dexterity"),
            Read(a.Energy, "energy"), Read(a.RootBone, "root_bone"), Read(a.Observe, "observe"));
    }
    private static bool IsHash(string? s) => s is { Length: 64 } &&
        s.All(c => c is >= '0' and <= '9' or >= 'a' and <= 'f');

    private static ProjectedPlayerAttack Project(BladePhysicalAttackSnapshot s) => SourceAttack.Project(
        new(5, s.PlayerRoute, s.Attributes,
            new(true, 1, true, s.Detail, s.Durability, 1, s.PhysicalPacked, s.MagicPacked),
            s.WeaponSeries), Domain());

    // No producer here. The owner bridge must explicitly provide and retain a
    // witness. This API cannot grant a skill or make a missing stat known.
    internal static BawangRootSnapshot Capture(OnlineState state, uint id, BawangAttributeWitness? witness)
    {
        var values = RequireAttributes(witness);
        var a = witness!;
        ValidateOwner(state, id, a, historical: false);
        if (MobileTumoEquipmentPolicy.View(state, id) is not { Approved: true, Type: MobileLuohanWeaponCatalog.Type })
            throw new InvalidOperationException("bawang_actual_glove_equipped_required");
        var item = MobileTumoEquipmentPolicy.Instance(state, id, MobileLuohanWeaponCatalog.Type);
        var glove = new BladePhysicalAttackSnapshot(1, a.WeaponOwnerRevision, item.Guid, item.Serial,
            item.SourceInstanceId, item.SourceGeneration, item.ItemSeed, item.CreationTime, 0,
            item.CurrentDurability, item.PhysicalPacked, item.MagicPacked, item.Series,
            a.PlayerLevel, a.PlayerRoute, values, default, default);
        var attack = Project(glove);
        var result = new BawangRootSnapshot(1, a, glove with { Physical = attack.Physical, Magic = attack.Magic });
        ValidateSnapshotShape(result);
        return result;
    }

    private static void ValidateOwner(OnlineState state, uint id, BawangAttributeWitness a, bool historical)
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
            throw new InvalidDataException("bawang_attribute_live_owner_mismatch");
        MobileTumoEquipmentPolicy.ValidatePlayer(state, id);
    }

    internal static void ValidateSnapshot(OnlineState state, uint id, BawangRootSnapshot? snapshot)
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
            throw new InvalidDataException("bawang_historical_glove_instance_mismatch");
        // The caller must additionally replay its persisted attribute producer:
        // a policy hash is an identity witness, not proof of its scalar contents.
    }

    internal static void ValidateProducerReplay(BawangRootSnapshot? snapshot, BawangAttributeWitness? reproduced)
    {
        ValidateSnapshotShape(snapshot);
        _ = RequireAttributes(reproduced);
        if (snapshot!.Attributes != reproduced)
            throw new InvalidDataException("bawang_attribute_producer_replay");
    }

    internal static void ValidateSnapshotShape(BawangRootSnapshot? snapshot)
    {
        if (snapshot is null || snapshot.Version != 1 || snapshot.Glove is null)
            throw new InvalidDataException("bawang_snapshot_required");
        var values = RequireAttributes(snapshot.Attributes);
        var s = snapshot.Glove;
        if (s.Version != 1 || s.InventoryRevision != snapshot.Attributes.WeaponOwnerRevision ||
            s.PlayerLevel != 1 || s.PlayerRoute != 0 || s.Detail != 0 || s.Durability != 70 ||
            s.WeaponGuid != MobileLuohanWeaponCatalog.WireGuid(snapshot.Attributes.Character) ||
            s.WeaponSerial != s.WeaponGuid || s.SourceInstanceId != 2 || s.SourceGeneration != 1 ||
            s.Attributes != values)
            throw new InvalidDataException("bawang_glove_snapshot_identity");
        var rebuilt = GsFoundation.EquipmentAttackSource.EquipmentAttackSource.RebuildOrdinaryWeapon(
            MobileTumoEquipmentPolicy.GloveTemplate, s.ItemSeed, s.CreationTime);
        if (s.PhysicalPacked != rebuilt.PhysicalPacked || s.MagicPacked != rebuilt.MagicPacked ||
            s.WeaponSeries != rebuilt.Series)
            throw new InvalidDataException("bawang_glove_source_rebuild");
        var projected = Project(s);
        if (s.Physical != projected.Physical || s.Magic != projected.Magic)
            throw new InvalidDataException("bawang_explicit_attribute_attack_projection");
    }

    // Current target epoch/creation/range and stage ownership remain the Host's
    // transactional responsibility. This pure function never writes HP or state.
    internal static BawangRootResolution Resolve(BawangRootSnapshot snapshot, bool targetIsNpc,
        int hp, uint probabilitySeed, uint externalSeed, MobileBladeTargetHealthPolicy health,
        MobileDachengPassiveGrant? grant)
    {
        ValidateSource();
        ValidateSnapshotShape(snapshot);
        if (!targetIsNpc) throw new NotSupportedException("bawang_NEW_primary_npc_only");
        if (!MobileBladeRootEnduranceContract.IsKnownHealthPolicy(health) || hp < 1 || hp > health.MaxHp)
            throw new NotSupportedException("bawang_target_health_domain");
        var s = snapshot.Glove;
        var projected = Project(s);
        int rate = TrainingArithmetic.HitRate(new(BladeRootCombatArithmetic.DachengAccuracy(grant),0,0,0,10,10,5,95));
        var hit = TrainingArithmetic.DrawProbability(probabilitySeed,rate);
        uint probability=hit.NextSeed, external=externalSeed;
        int draws=1, externalDraws=0;
        int? actorDraw=null, weaponDraw=null, attack=null, weapon=null, raw=null;
        ProbabilityDraw? maximum=null, midpoint=null, factor=null;
        BladeRootCombatSettlement? settled=null;
        if (!hit.Passed) return Result("miss");
        int Rand()
        {
            external=unchecked(external*1664525u+1013904223u);
            int value=(int)(external>>1); externalDraws++;
            if (externalDraws==1 && s.Physical.Minimum!=s.Physical.Maximum) actorDraw=value;
            else weaponDraw=value;
            return value;
        }
        uint Override(uint limit)
        {
            if (limit!=100) throw new InvalidDataException("bawang_source_override_limit");
            var n=TrainingArithmetic.DrawProbability(probability,0); probability=n.NextSeed; draws++;
            if (maximum is null) maximum=n;
            else if (midpoint is null) midpoint=n;
            else throw new InvalidDataException("bawang_source_override_count");
            return (uint)n.Draw;
        }
        var sample=SourceAttack.Sample(projected,Domain(),0,0,Rand,Override);
        if (sample.ProbabilityLcgDraws!=2 || sample.Values.ExternalRandDraws!=externalDraws)
            throw new InvalidDataException("bawang_source_sample_count");
        attack=sample.Values.Attack; weapon=sample.Values.Weapon;
        var a=s.Attributes;
        var parameters=BawangSource.Parameters;
        raw=TrainingArithmetic.Factor(new(new(a.Strength18,a.Vitalty21,a.Dexterity19,a.Energy20,a.Observe22),
            parameters.Coefficients,attack.Value,weapon.Value,1));
        int chance=TrainingArithmetic.Probability(new(parameters.PA,parameters.PB,parameters.PC,parameters.PD,parameters.PX,attack.Value,0,1));
        if (chance!=100) throw new InvalidDataException("bawang_source_factor_probability");
        factor=TrainingArithmetic.DrawProbability(probability,chance); probability=factor.Value.NextSeed; draws++;
        if (!factor.Value.Passed) return Result("factor_miss");
        if (TrainingArithmetic.SeriesFactor(0,0)!=100) throw new InvalidDataException("bawang_source_series7_table");
        // Generic already-reviewed bounded settlement primitives, not another
        // skill's Resolve, factor coefficients or snapshot producer.
        settled=BladeRootCombatArithmetic.SettleKnownRawFactor(raw.Value,hp,probability);
        probability=settled.CriticalDraw.NextSeed; draws++;
        return Result("hit");

        BawangRootResolution Result(string outcome) => new(snapshot,
            new BladeRootCombatTrace(Contract,107,11793,1,s.PlayerLevel,s.PlayerRoute,s.Attributes,
                raw,100,rate,probabilitySeed,probability,draws,hit,factor,settled,
                hp,settled?.HpAfter??hp,settled?.Damage??0,outcome)
            { DachengPassive=grant, PhysicalAttack=new(s,externalSeed,external,externalDraws,
                actorDraw,weaponDraw,maximum,midpoint,attack,weapon,raw) },
            externalSeed,external,externalDraws);
    }
}

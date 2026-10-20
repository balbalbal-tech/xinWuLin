using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.Shared;
using GsFoundation.PlayerZeroAttackSource;
using SourceAttack = GsFoundation.PlayerZeroAttackSource.PlayerZeroAttackSource;

int checks = 0;
void Check(bool value, string name)
{
    if (!value) throw new InvalidOperationException(name);
    checks++;
    Console.WriteLine("PASS " + name);
}
void Reject(Action action, string name)
{
    bool rejected = false;
    try { action(); }
    catch (Exception e) when (e is InvalidDataException or InvalidOperationException or NotSupportedException or ArgumentException)
    { rejected = true; }
    Check(rejected, name);
}
WuyingRootCombatArithmetic.ValidateSource();
Check(WuyingSource.GasCost == 3 && WuyingSource.ManaCost == 0 && WuyingSource.DamageX == 30 &&
    WuyingSource.StateVector == "" && WuyingSource.NextSkillId == 188 &&
    WuyingSource.LuaMissileCount == 3 && WuyingSource.LuaNextWaitRaw == 6 &&
    WuyingSource.TableNextWaitRaw == 12, "original42_distinct_table_Lua_and_absent_state");
Check(WuyingSource.UnityStageMilliseconds.SequenceEqual(new[] { 0, 0, 566, 133 }) &&
    WuyingSource.UnityDamageEffectIds.SequenceEqual(new[] { 189, 201, 202 }) &&
    WuyingSource.UnityDamageDelayMilliseconds.SequenceEqual(new[] { 0, 300, 600 }),
    "original_Unity_three_effects_retained_as_evidence_not_local_damage_callbacks");
const uint itemSeed = 12345, creation = 6789;
var item = GsFoundation.EquipmentAttackSource.EquipmentAttackSource.RebuildOrdinaryWeapon(
    MobileTumoEquipmentPolicy.GloveTemplate, itemSeed, creation);
var attributes = BladeRootCombatArithmetic.ProjectTestAttributes(1, 0);
var domain = ExplicitZeroAttackDomain.Require(
    ExplicitZeroAttackDomain.RequiredOwnerByteOffsets.ToArray().ToDictionary(x => x, _ => 0), true);
var projected = SourceAttack.Project(new(5, 0, attributes,
    new(true, 1, true, 0, 70, 1, item.PhysicalPacked, item.MagicPacked), item.Series), domain);
var snapshot = new LuohanMagicAttackSnapshot(1, 1, 23456, 23456, 2, 1, itemSeed, creation, 0, 70,
    item.PhysicalPacked, item.MagicPacked, item.Series, 1, 0, attributes, projected.Physical, projected.Magic);
var health = MobileBladeRootEnduranceContract.TargetHealth;
var grant = MobileDachengPassiveContract.Grant;
BladeRootCombatTrace Resolve(uint seed, int hp = 1440) =>
    WuyingRootCombatArithmetic.Resolve(snapshot, hp, seed, 12345, health, grant);
var hit = Enumerable.Range(0, 4096).Select(i => Resolve((uint)i)).First(t => t.Outcome == "hit");
var miss = Enumerable.Range(0, 4096).Select(i => Resolve((uint)i)).First(t => t.Outcome == "miss");
Check(hit.SourceSkillId == 42 && hit.DisplaySkillId == 11076 &&
    hit.Contract == WuyingRootCombatArithmetic.Contract && hit.PhysicalAttack is null,
    "distinct_GS42_11076_contract_not_relabelled35");
var magic = hit.MagicAttack!;
var expected = ActiveSkillArithmetic.ResolveFactor(magic.SampledAttack!.Value, health.MaxHp,
    magic.MidpointOverrideDraw!.Value.NextSeed, 30, 4, 3, 10, sampledWeapon: magic.SampledWeapon);
Check(hit.RawFactor == magic.SampledAttack * 30 / 100 && magic.Type1Settlement == expected &&
    hit.Damage == expected.Damage && hit.HpAfter == health.MaxHp - hit.Damage,
    "actual_sampled_Type1_X30_not_fixed_or_X95");
Check(hit.DrawCount == 5 && magic.ExternalDrawCount == 2 && hit.HitRate == 95 &&
    magic.DaxumiAmplifier is null && magic.Snapshot == snapshot, "five_probability_two_external_no_state_or_extra_hit_draw");
Check(miss.Damage == 0 && miss.HpBefore == miss.HpAfter && miss.DrawCount == 1 &&
    miss.RawFactor is null && miss.MagicAttack is { ExternalDrawCount: 0, SampledAttack: null, SampledWeapon: null, Type1Settlement: null } &&
    miss.MagicAttack.ExternalSeedBefore == miss.MagicAttack.ExternalSeedAfter,
    "miss_consumes_only_hit_draw_no_audio_damage_or_sampling_authority");
Check(Resolve(hit.SeedBefore) == hit, "deterministic_replay_equal_no_side_effect");
var low = Resolve(hit.SeedBefore, 1);
Check(low.HpBefore == 1 && low.Damage is >= 0 and <= 1 && low.HpAfter is >= 0 and <= 1,
    "lethal_clamped_to_live_HP");
var old35 = LuohanRootCombatArithmetic.Resolve(snapshot, health.MaxHp, hit.SeedBefore, 12345, health, grant);
Check(old35.SourceSkillId == 35 && old35.DisplaySkillId == 11069 && old35.RawFactor == magic.SampledAttack * 95 / 100 &&
    old35.SeedAfter == hit.SeedAfter && old35.MagicAttack!.ExternalSeedAfter == magic.ExternalSeedAfter &&
    old35.MagicAttack.SampledAttack == magic.SampledAttack && old35.MagicAttack.SampledWeapon == magic.SampledWeapon,
    "old35_preserved_same_sampling_stream_distinct_X95");
foreach (var (bad, label) in new[]
{
    (snapshot with { Detail = 3 }, "blade"),
    (snapshot with { SourceInstanceId = 3 }, "wrong_instance"),
    (snapshot with { SourceGeneration = 2 }, "wrong_generation"),
    (snapshot with { MagicPacked = snapshot.MagicPacked + 1 }, "tampered_magic"),
    (snapshot with { PhysicalPacked = snapshot.PhysicalPacked + 1 }, "tampered_physical"),
    (snapshot with { WeaponSeries = snapshot.WeaponSeries + 1 }, "tampered_series"),
    (snapshot with { Durability = 0 }, "broken_weapon"),
    (snapshot with { PlayerLevel = 2 }, "unknown_level"),
    (snapshot with { PlayerRoute = 4 }, "unknown_route"),
    (snapshot with { WeaponSerial = snapshot.WeaponGuid + 1 }, "wrong_serial"),
})
    Reject(() => WuyingRootCombatArithmetic.Resolve(bad, 1440, 1, 1, health, grant), "reject_" + label);
Reject(() => Resolve(1, 0), "reject_dead_target");
Reject(() => Resolve(1, 1441), "reject_outside_health_domain");
Reject(() => WuyingRootCombatArithmetic.Resolve(snapshot, 1440, 1, 1,
    health with { MaxHp = 9999 }, grant), "reject_unapproved_health_policy");
Reject(() => WuyingRootCombatArithmetic.Resolve(snapshot, 1440, 1, 1,
    health, grant with { Accuracy = 999 }), "reject_forged_passive");
Console.WriteLine($"WUYING_ARITHMETIC_PASS {checks}");

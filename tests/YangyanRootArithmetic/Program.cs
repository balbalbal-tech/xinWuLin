using System.Text;
using System.Text.RegularExpressions;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.Training;
using Jianxia2.Shared;
using GsFoundation.PlayerZeroAttackSource;
using EA = GsFoundation.EquipmentAttackSource.EquipmentAttackSource;
using PA = GsFoundation.PlayerZeroAttackSource.PlayerZeroAttackSource;

int checks = 0;
void Check(bool value, string label) { if (!value) throw new Exception(label); checks++; Console.WriteLine("PASS " + label); }
void Reject(Action action, string label)
{
    bool rejected = false;
    try { action(); } catch (Exception e) when (e is InvalidDataException or NotSupportedException) { rejected = true; }
    Check(rejected, label);
}
byte[] original = File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, "CombatSkills/Resources/yangyan/2458.lua"));
YangyanRootCombatArithmetic.ValidateSource();
string source = Encoding.Latin1.GetString(original);
foreach (char axis in "abcde")
    Check(Regex.IsMatch(source, @"damage_factor_" + axis + @"=\{\{1,360\},\{1,360\}\}"), "raw_GS2458_exact_360_axis_" + axis);
Check(source.Contains("\"cost_mana_point\",{{1,1},{1,1}}") && YangyanRootCombatArithmetic.ManaCost == 1,
    "raw_GS_MP1_not_display_table_MP0");
Check(source.Contains("magic=\"damage_life_monster\"") &&
    source.Contains("probability_factor_b={{1,20},{1,20}}") &&
    source.Contains("probability_factor_x={{1,100},{1,100}}"), "raw_NPC_damage_name_and_probability");
Check(YangyanRootCombatArithmetic.DamageVector == "damage_life_monster,360,360,360,360,360,0,0,0,0,0,0,20,0,100,100",
    "dedicated_exact_vector_not_tumo400_or_wubu320");
var changed = original.ToArray(); changed[0] ^= 1;
Reject(() => YangyanRootCombatArithmetic.ValidateSourceBytes(changed), "any_changed_original_byte_rejected");
Reject(() => YangyanRootCombatArithmetic.ValidateSourceBytes(original[..^1]), "truncated_original_rejected");
Check(source.Contains("\"skill_sub_skill1_probability\",{{1,30},{1,30}}") &&
    source.Contains("\"skill_sub_skill1_factor\",{{1,20},{1,20}}") &&
    YangyanRootCombatArithmetic.CanonicalRules.Contains("NOT-implemented-original-2481-resource-owner-or-2465-proc"),
    "source_children_preserved_as_explicit_coverage_gap");

var attrs = BladeRootCombatArithmetic.ProjectTestAttributes(1, 0);
const uint itemSeed = 7354, created = 1700000000;
var rebuilt = EA.RebuildOrdinaryWeapon(MobileTumoEquipmentPolicy.Template, itemSeed, created);
var domain = ExplicitZeroAttackDomain.Require(ExplicitZeroAttackDomain.RequiredOwnerByteOffsets.ToArray().ToDictionary(x => x, _ => 0), true);
var projected = PA.Project(new(5, 0, attrs, new(true, 1, true, 3, 70, 1, rebuilt.PhysicalPacked, rebuilt.MagicPacked), rebuilt.Series), domain);
var snapshot = new BladePhysicalAttackSnapshot(1, 1, 0x66000001, 0x66000001, 1, 1, itemSeed, created, 3, 70,
    rebuilt.PhysicalPacked, rebuilt.MagicPacked, rebuilt.Series, 1, 0, attrs, projected.Physical, projected.Magic);
var health = MobileBladeRootEnduranceContract.TargetHealth;
BladeRootCombatTrace? hit = null, miss = null;
for (uint p = 1; p < 1000 && (hit is null || miss is null); p++)
{
    var trace = YangyanRootCombatArithmetic.Resolve(snapshot, health.MaxHp, p, 99, health, null);
    if (trace.Outcome == "hit") hit = trace;
    if (trace.Outcome == "miss") miss = trace;
}
Check(hit is not null && miss is not null, "real_probability_hit_and_miss_paths");
var h = hit!; var m = miss!;
Check(h.SourceSkillId == 2458 && h.DisplaySkillId == 11926 && h.Contract == YangyanRootCombatArithmetic.Contract,
    "dedicated_original_root_identity_not_GS24_or_2359");
Check(h.RawFactor == 180 && h.FactorProbability == 100 && h.HitRate == 95,
    "five_NEW_base10_source_AtoE360_factor180_and_existing_hit_cap95");
Check(h.PhysicalAttack?.Snapshot == snapshot && h.MagicAttack is null, "actual_blade_snapshot_not_staff_or_glove");
Check(h.PhysicalAttack is { ExternalSeedBefore: 99, ExternalSeedAfter: 99, ExternalDrawCount: 0,
    SampledAttack: null, SampledWeapon: null, MaximumOverrideDraw: null, MidpointOverrideDraw: null },
    "zero_X_F_no_invented_attack_sampling_or_external_draws");
Check(h.DrawCount == 3 && h.FactorDraw is { Passed: true } && h.Settlement is not null,
    "hit_consumes_only_hit_factor_critical_in_NEW_primary_schedule");
Check(m.DrawCount == 1 && m.Damage == 0 && m.HpAfter == health.MaxHp &&
    m.FactorDraw is null && m.Settlement is null && m.PhysicalAttack!.ExternalDrawCount == 0,
    "miss_has_no_later_draw_or_damage");
Check(h.Settlement == BladeRootCombatArithmetic.SettleKnownRawFactor(180, health.MaxHp, h.FactorDraw!.Value.NextSeed),
    "dedicated_raw180_uses_exact_shared_finite_Type0_settlement");
Check(h.HpAfter == health.MaxHp - h.Damage && h.Damage > 0, "authoritative_damage_hp_clamp");
Check(YangyanRootCombatArithmetic.Resolve(snapshot, health.MaxHp, h.SeedBefore, 99, health, null) == h,
    "same_snapshot_and_seeds_are_exactly_replayable");
Check(YangyanRootCombatArithmetic.Resolve(snapshot, 1, h.SeedBefore, 99, health, null) is { Damage: 1, HpAfter: 0 },
    "lethal_primary_clamps_to_remaining_HP_without_hidden_child");
Reject(() => YangyanRootCombatArithmetic.Resolve(snapshot with { Detail = 8 }, health.MaxHp, 1, 99, health, null), "staff_rejected");
Reject(() => YangyanRootCombatArithmetic.Resolve(snapshot with { SourceInstanceId = 2 }, health.MaxHp, 1, 99, health, null), "wrong_source_item_rejected");
Reject(() => YangyanRootCombatArithmetic.Resolve(snapshot with { WeaponSerial = 123 }, health.MaxHp, 1, 99, health, null), "serial_mismatch_rejected");
Reject(() => YangyanRootCombatArithmetic.Resolve(snapshot with { PhysicalPacked = snapshot.PhysicalPacked + 1 }, health.MaxHp, 1, 99, health, null), "forged_packed_item_rejected");
Reject(() => YangyanRootCombatArithmetic.Resolve(snapshot with { Physical = default }, health.MaxHp, 1, 99, health, null), "forged_projection_rejected");
Reject(() => YangyanRootCombatArithmetic.Resolve(snapshot with { PlayerLevel = 2 }, health.MaxHp, 1, 99, health, null), "unproved_level_rejected");
Reject(() => YangyanRootCombatArithmetic.Resolve(snapshot with { InventoryRevision = 0 }, health.MaxHp, 1, 99, health, null), "missing_inventory_revision_rejected");
Reject(() => YangyanRootCombatArithmetic.Resolve(snapshot with { Durability = 0 }, health.MaxHp, 1, 99, health, null), "broken_blade_rejected");
Reject(() => YangyanRootCombatArithmetic.Resolve(snapshot, 0, 1, 99, health, null), "dead_target_rejected");
Reject(() => YangyanRootCombatArithmetic.Resolve(snapshot, health.MaxHp + 1, 1, 99, health, null), "maximum_HP_overflow_rejected");
Reject(() => YangyanRootCombatArithmetic.Resolve(snapshot, 1, 1, 99, health with { MaxHp = 100 }, null), "unknown_target_health_policy_rejected");
Console.WriteLine($"FINALPASS YANGYAN_PRIMARY {checks}; source-built narrow arithmetic only, not Host/TCP/menu25 acceptance");

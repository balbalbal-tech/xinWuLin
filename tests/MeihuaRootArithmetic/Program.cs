using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using GsFoundation.PlayerZeroAttackSource;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.Shared;
using SourceAttack = GsFoundation.PlayerZeroAttackSource.PlayerZeroAttackSource;

if (args.Length != 1) throw new ArgumentException("read-only prior cloud-test business-world.json required");
int checks = 0;
void Check(bool value, string name)
{ if (!value) throw new InvalidOperationException(name); checks++; Console.WriteLine("PASS MEIHUA " + name); }
void Reject(Action f, string reason)
{
    try { f(); throw new Exception("expected rejection " + reason); }
    catch (Exception e) when (e is InvalidDataException or NotSupportedException or InvalidOperationException or JsonException)
    { Check(e is JsonException || e.Message == reason, "reject_" + reason); }
}
string resources = Path.Combine(AppContext.BaseDirectory, "CombatSkills", "Resources");
MeihuaSource.ValidateSource(resources);
Check(MeihuaSource.SkillId == 2374 && MeihuaSource.DisplaySkillId == 11063 &&
    MeihuaSource.Type == 1 && MeihuaSource.Series == 0 && MeihuaSource.ManaCost == 1 &&
    MeihuaSource.GasCost == 0 && MeihuaSource.GasLimitRaw == -10, "independent_source_identity_cost_type");
using (var lua = new PinnedLuaQuery(File.ReadAllBytes(Path.Combine(resources, "native", "skillfunctions.lua")),
    File.ReadAllBytes(Path.Combine(resources, "meihua", "2374.lua"))))
{
    Check(lua.Query(0, 1) == "skill_gaslimit,-10" && lua.Query(0, 2) is null, "original_Lua_gas_limit_not_gas_cost");
    Check(lua.Query(1, 1) == "cost_mana_point,1" && lua.Query(1, 2) is null, "original_Lua_MP1_not_display_MP0");
    Check(lua.Query(2, 1) == "missle_vanish_after_collide,1" &&
        lua.Query(2, 2) == "missle_damage_interval,-1" &&
        lua.Query(2, 3) == "missle_collide_npc_missle,0" && lua.Query(2, 4) is null, "original_three_missile_config_rows");
    Check(lua.Query(3, 1) == MeihuaSource.DamageVector && lua.Query(3, 2) is null,
        "original_full_AtoE200_X0_damage_vector");
    Check(lua.Query(4, 1) is null && lua.Query(5, 1) is null, "root_has_no_state_or_immediate_magic");
}
using (var lua = new PinnedLuaQuery(File.ReadAllBytes(Path.Combine(resources, "native", "skillfunctions.lua")),
    File.ReadAllBytes(Path.Combine(resources, "meihua", "2377.lua"))))
{
    Check(lua.Query(3, 1) is null && lua.Query(4, 1) is null, "next2377_not_second_damage");
    var immediate = lua.Query(5, 1);
    Console.WriteLine("SOURCE_2377 " + immediate);
    Check(immediate == MeihuaSource.NextImmediateVector && lua.Query(5, 2) is null,
        "next2377_aggregated_qi1_source_only_not_Shaolin_gas");
}

// Read the earlier synthetic cloud-test world without modifying or publishing it.
byte[] original = File.ReadAllBytes(args[0]);
var state = JsonSerializer.Deserialize<OnlineState>(original, BusinessStore.Json)!;
uint id = state.Characters.Keys.Single();
var player = state.AdventurePlayers[id]; var actor = state.Gameplay.Actors[id];
var owner = MobileTumoEquipmentPolicy.Find(state, id)!; var world = state.MobileTumoWorld!;
var witness = new MeihuaAttributeWitness(1, MeihuaRootCombatArithmetic.ProducerId,
    MeihuaRootCombatArithmetic.ProducerHash, world.Policy, world.Sha256, id,
    player.CharacterGeneration, actor.Level, player.Route, actor.Revision, player.Revision,
    owner.Revision, 11, 22, 33, 44, 55);
// These are explicit TEST values, not a new production grant or original birth.
var snapshot = MeihuaRootCombatArithmetic.Capture(state, id, witness);
MeihuaRootCombatArithmetic.ValidateSnapshot(state, id, snapshot);
Check(snapshot.Glove.Attributes == new GsFoundation.PlayerBaseAttributes.ProjectedFiveAttributes(11, 33, 44, 22, 55),
    "capture_uses_explicit_rootbone_and_all_five_inputs_not_five10");
Check(snapshot.Glove.WeaponGuid == MobileLuohanWeaponCatalog.WireGuid(id) &&
    snapshot.Glove.SourceInstanceId == 2 && snapshot.Glove.Detail == 0, "actual_existing_glove_source_instance");
Check(original.SequenceEqual(File.ReadAllBytes(args[0])), "read_only_cloud_test_fixture_unchanged");
MeihuaRootCombatArithmetic.ValidateProducerReplay(snapshot, witness);
Check(true, "producer_replay_requires_all_exact_values_and_witness_fields");
Reject(() => MeihuaRootCombatArithmetic.ValidateProducerReplay(snapshot, witness with { RootBone = 23 }),
    "meihua_attribute_producer_replay");
Reject(() => MeihuaRootCombatArithmetic.ValidateProducerReplay(snapshot, witness with { ActorRevision = witness.ActorRevision + 1 }),
    "meihua_attribute_producer_replay");
// Legal later revisions do not reinterpret or invalidate the accepted values.
actor.Revision += 2; player.Revision += 3;
state.MobileTumoWeapons![id] = owner with { Revision = owner.Revision + 1 };
MeihuaRootCombatArithmetic.ValidateSnapshot(state, id, snapshot);
Check(true, "historical_snapshot_accepts_later_actor_player_equipment_revisions");
Reject(() => MeihuaRootCombatArithmetic.Capture(state, id, witness), "meihua_attribute_live_owner_mismatch");
actor.Revision -= 2; player.Revision -= 3; state.MobileTumoWeapons[id] = owner;
Reject(() => MeihuaRootCombatArithmetic.ValidateSnapshot(state, id,
    snapshot with { Attributes = witness with { ActorRevision = witness.ActorRevision + 1 } }),
    "meihua_attribute_live_owner_mismatch");
Check(snapshot.Attributes == witness, "historical_snapshot_not_rewritten_by_current_revisions");
foreach (var (missing, reason) in new[] {
    (witness with { Strength = null }, "strength"), (witness with { RootBone = null }, "root_bone"),
    (witness with { Dexterity = null }, "dexterity"), (witness with { Energy = null }, "energy"),
    (witness with { Observe = null }, "observe") })
    Reject(() => MeihuaRootCombatArithmetic.Capture(state, id, missing), "meihua_attribute_unknown_" + reason);
Reject(() => MeihuaRootCombatArithmetic.Capture(state, id, null), "meihua_attribute_witness_required");
Reject(() => MeihuaRootCombatArithmetic.Capture(state, id, witness with { Strength = -1 }),
    "meihua_attribute_out_of_domain_strength");
Reject(() => MeihuaRootCombatArithmetic.Capture(state, id, witness with { RootBone = 10051 }),
    "meihua_attribute_out_of_domain_root_bone");
Reject(() => MeihuaRootCombatArithmetic.Capture(state, id, witness with { ProducerId = "original-birth" }),
    "meihua_attribute_producer_identity");
Reject(() => MeihuaRootCombatArithmetic.Capture(state, id, witness with { ProducerHash = new string('a', 64) }),
    "meihua_attribute_producer_identity");
foreach (var bad in new[] { witness with { Character = id + 1 }, witness with { Generation = witness.Generation + 1 },
    witness with { WorldHash = new string('0', 64) }, witness with { ActorRevision = witness.ActorRevision + 1 },
    witness with { PlayerRevision = witness.PlayerRevision + 1 },
    witness with { WeaponOwnerRevision = witness.WeaponOwnerRevision + 1 } })
    Reject(() => MeihuaRootCombatArithmetic.Capture(state, id, bad), "meihua_attribute_live_owner_mismatch");

var health = MobileBladeRootEnduranceContract.TargetHealth; var grant = MobileDachengPassiveContract.Grant;
MeihuaRootResolution Resolve(MeihuaRootSnapshot s, uint seed, int hp = 1440) =>
    MeihuaRootCombatArithmetic.Resolve(s, true, hp, seed, 0x87654321, health, grant);
var hit = Enumerable.Range(0, 128).Select(i => Resolve(snapshot, (uint)i)).First(x => x.Combat.Outcome == "hit");
var miss = Enumerable.Range(0, 128).Select(i => Resolve(snapshot, (uint)i)).First(x => x.Combat.Outcome == "miss");
Check(hit.Combat.SourceSkillId == 2374 && hit.Combat.DisplaySkillId == 11063 &&
    hit.Combat.Contract == MeihuaRootCombatArithmetic.Contract && hit.Snapshot == snapshot,
    "distinct_root_identity_and_full_producer_witness_in_resolution");
Check(hit.Combat.RawFactor == 330 && hit.Combat.FactorProbability == 100,
    "all_five_200_percent_factor330_not_sampled_X30");
Check(hit.Combat.DrawCount == 3 && miss.Combat.DrawCount == 1 && miss.Combat.Damage == 0,
    "independent_named_NEW_hit_factor_critical_schedule");
Check(hit.ExternalDrawCount == 0 && hit.ExternalSeedAfter == hit.ExternalSeedBefore &&
    miss.ExternalSeedAfter == miss.ExternalSeedBefore && hit.Combat.MagicAttack is null &&
    hit.Combat.PhysicalAttack is null, "no_fake_attack_sample_or_external_draw");
Check(hit.Combat.Settlement is { FixedDefenseAfterPenetration: 3, PercentDefenseAmount: 9,
    AppliedDefense: 12, AfterDefense: 318, SeriesPercent: 100 }, "Type1_raw_defense_and_explicit_NEW_neutral_Series0");
Check(hit.Combat.HpAfter == 1440 - hit.Combat.Damage && hit.Combat.Damage > 0, "pure_damage_HP_settlement");
var lethal = Resolve(snapshot, hit.Combat.SeedBefore, 5);
Check(lethal.Combat.Damage == 5 && lethal.Combat.HpAfter == 0, "lethal_clamp_no_negative_HP");
Reject(() => MeihuaRootCombatArithmetic.Resolve(snapshot, false, 100, 1, 2, health, grant),
    "meihua_damage_life_monster_npc_only");
Reject(() => Resolve(snapshot, 1, 0), "meihua_target_health_domain");
Reject(() => Resolve(snapshot with { Attributes = witness with { RootBone = 23 } }, 1),
    "meihua_glove_snapshot_identity");
Reject(() => Resolve(snapshot with { Glove = snapshot.Glove with { SourceInstanceId = 1 } }, 1),
    "meihua_glove_snapshot_identity");
Reject(() => Resolve(snapshot with { Glove = snapshot.Glove with { MagicPacked = 0 } }, 1),
    "meihua_glove_source_rebuild");
foreach (var changed in new[] { witness with { Strength = 12 }, witness with { RootBone = 23 },
    witness with { Dexterity = 34 }, witness with { Energy = 45 }, witness with { Observe = 56 } })
{
    var s = MeihuaRootCombatArithmetic.Capture(state, id, changed);
    Check(Resolve(s, hit.Combat.SeedBefore).Combat.RawFactor == 332,
        "each_explicit_attribute_changes_factor_independently");
}
var ten = MeihuaRootCombatArithmetic.Capture(state, id,
    witness with { Strength = 10, RootBone = 10, Dexterity = 10, Energy = 10, Observe = 10 });
Check(Resolve(ten, hit.Combat.SeedBefore).Combat.RawFactor == 100 &&
    Resolve(ten, hit.Combat.SeedBefore) != hit, "five10_only_when_explicit_caller_input");
var encoded = JsonSerializer.SerializeToUtf8Bytes(hit, BusinessStore.Json);
Check(JsonSerializer.Deserialize<MeihuaRootResolution>(encoded, BusinessStore.Json) == hit,
    "full_resolution_exact_JSON_roundtrip");
var node = JsonNode.Parse(encoded)!.AsObject();
node["Snapshot"]!["Attributes"]!.AsObject().Remove("RootBone");
Reject(() => JsonSerializer.Deserialize<MeihuaRootResolution>(node.ToJsonString(), BusinessStore.Json),
    "missing_JsonRequired_rootbone");
Check(Resolve(snapshot, hit.Combat.SeedBefore) == hit, "deterministic_full_trace_replay");
Check(original.SequenceEqual(File.ReadAllBytes(args[0])), "no_save_mutation_by_any_provider_test");
Console.WriteLine("MEIHUA_ROOT_ARITHMETIC_PASS " + checks);

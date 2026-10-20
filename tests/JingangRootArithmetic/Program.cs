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
{ if (!value) throw new InvalidOperationException(name); checks++; Console.WriteLine("PASS JINGANG " + name); }
void Reject(Action f, string reason)
{
    try { f(); throw new Exception("expected rejection " + reason); }
    catch (Exception e) when (e is InvalidDataException or NotSupportedException or InvalidOperationException or JsonException)
    { Check(e is JsonException || e.Message == reason, "reject_" + reason); }
}
string resources = Path.Combine(AppContext.BaseDirectory, "CombatSkills", "Resources");
JingangSource.ValidateSource(resources);
Check(JingangSource.SkillId==2376&&JingangSource.DisplaySkillId==11065&&JingangSource.Type==1&&JingangSource.Series==0&&JingangSource.ManaCost==0&&JingangSource.SourceCostGasPoint==2,"source_table_cost2_not_empty_Lua_free_or_Shaolin_Gas");
Reject(()=>JingangSource.RequireExecutableCostOwner(),"jingang_source_cost_owner_not_integrated");
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
var rows=File.ReadAllLines(Path.Combine(resources,"native","skills.txt"),Encoding.GetEncoding(936));
var headers=rows[0].Split('\t');
Dictionary<string,string> Row(int wanted) => headers.Select((h,i)=>(h,i)).Where(x=>x.h.Length>0).ToDictionary(x=>x.h,x=>rows.Skip(1).Select(r=>r.Split('\t')).Single(v=>v[0]==wanted.ToString())[x.i]);
var rootRow=Row(2376);var childRow=Row(2380);
Check(rootRow["DefaultAttrib1"]=="cost_gas_point"&&rootRow["DefaultValue1"]=="2"&&rootRow["DefaultAttrib2"]=="skill_cast_interval"&&rootRow["DefaultValue2"]=="1","actual_pinned_table_cost2_and_raw_interval1_not_display0");
Check(rootRow["Type"]=="1"&&rootRow["Series"]=="0"&&rootRow["UseAR"]=="1"&&rootRow["WeaponLimit"]=="1"&&rootRow["Route"]=="4","actual_pinned_root_type_series_AR_weapon_original_route4");
Check(rootRow["MissleID"]=="634"&&rootRow["MissleWaitTime"]=="6"&&rootRow["MissleNum"]=="1"&&rootRow["BurstTime"]=="22"&&rootRow["BurstSpeed"]=="150","actual_pinned_missile_raw6_burst22_not_converted_to_ms");
Check(rootRow["SubSkill1ID"]=="2380"&&rootRow["SubSkill2ID"]==""&&rootRow["NextSkillID"]==""&&rootRow["NextSkillWaitTime"]=="","actual_pinned_sub2380_no_next_chain");
Check(childRow["Type"]=="1"&&childRow["UseAR"]=="0"&&childRow["SubSkill1ID"]==""&&childRow["NextSkillID"]==""&&childRow["BurstSpeed"]=="100","actual_pinned_child_AR0_and_distinct_speed100");
Check(rootRow["UseRange"]=="160"&&rootRow["EffectRadius"]=="1"&&rootRow["ValidObject"]=="128","actual_pinned_selector_range_fields_not_invented_AOE");

using(var lua=new PinnedLuaQuery(File.ReadAllBytes(Path.Combine(resources,"native","skillfunctions.lua")),File.ReadAllBytes(Path.Combine(resources,"jingang","2376.lua"))))
{
 Check(lua.Query(0,1)=="skill_sub_skill1_probability,30"&&lua.Query(0,2)=="skill_sub_skill1_factor,20"&&lua.Query(0,3)is null,"original_subskill30_factor20_preserved_not_dispatch");
 Check(lua.Query(1,1)is null,"Lua_empty_cost_does_not_override_original_table_cost2");
 Check(lua.Query(2,1)=="missle_vanish_after_collide,1"&&lua.Query(2,2)=="missle_damage_interval,-1"&&lua.Query(2,3)=="missle_collide_npc_missle,0"&&lua.Query(2,4)is null,"original_three_missile_rows_not_a_live_missile");
 Check(lua.Query(3,1)==JingangSource.DamageVector&&lua.Query(3,2)is null,"original_AtoE280_primary_vector_no_X30");
 Check(lua.Query(4,1)is null&&lua.Query(5,1)is null,"no_root_state_or_immediate_magic");
}
using(var lua=new PinnedLuaQuery(File.ReadAllBytes(Path.Combine(resources,"native","skillfunctions.lua")),File.ReadAllBytes(Path.Combine(resources,"jingang","2380.lua"))))
{
 string? child=lua.Query(3,1);Console.WriteLine("SOURCE_2380 "+child);
 Check(child==JingangSource.ChildDamageVector&&lua.Query(3,2)is null,"distinct_child_AtoE350_not_folded_into_primary");
 Check(lua.Query(4,1)is null&&lua.Query(5,1)is null,"child_no_state_or_immediate_magic");
}

// Read the earlier synthetic cloud-test world without modifying or publishing it.
byte[] original = File.ReadAllBytes(args[0]);
var state = JsonSerializer.Deserialize<OnlineState>(original, BusinessStore.Json)!;
uint id = state.MobileTumoCasts!.Single(x => x.Value.Casts.Count > 0).Key;
var player = state.AdventurePlayers[id]; var actor = state.Gameplay.Actors[id];
var owner = MobileTumoEquipmentPolicy.Find(state, id)!; var world = state.MobileTumoWorld!;
var witness = new JingangAttributeWitness(1, JingangRootCombatArithmetic.ProducerId,
    JingangRootCombatArithmetic.ProducerHash, world.Policy, world.Sha256, id,
    player.CharacterGeneration, actor.Level, player.Route, actor.Revision, player.Revision,
    owner.Revision, 11, 22, 33, 44, 55);
// These are explicit TEST values, not a new production grant or original birth.
var snapshot = JingangRootCombatArithmetic.Capture(state, id, witness);
JingangRootCombatArithmetic.ValidateSnapshot(state, id, snapshot);
Check(snapshot.Glove.Attributes == new GsFoundation.PlayerBaseAttributes.ProjectedFiveAttributes(11, 33, 44, 22, 55),
    "capture_uses_explicit_rootbone_and_all_five_inputs_not_five10");
Check(snapshot.Glove.WeaponGuid == MobileLuohanWeaponCatalog.WireGuid(id) &&
    snapshot.Glove.SourceInstanceId == 2 && snapshot.Glove.Detail == 0, "actual_existing_glove_source_instance");
Check(original.SequenceEqual(File.ReadAllBytes(args[0])), "read_only_cloud_test_fixture_unchanged");
JingangRootCombatArithmetic.ValidateProducerReplay(snapshot, witness);
Check(true, "producer_replay_requires_all_exact_values_and_witness_fields");
Reject(() => JingangRootCombatArithmetic.ValidateProducerReplay(snapshot, witness with { RootBone = 23 }),
    "jingang_attribute_producer_replay");
Reject(() => JingangRootCombatArithmetic.ValidateProducerReplay(snapshot, witness with { ActorRevision = witness.ActorRevision + 1 }),
    "jingang_attribute_producer_replay");
// Legal later revisions do not reinterpret or invalidate the accepted values.
actor.Revision += 2; player.Revision += 3;
state.MobileTumoWeapons![id] = owner with { Revision = owner.Revision + 1 };
JingangRootCombatArithmetic.ValidateSnapshot(state, id, snapshot);
Check(true, "historical_snapshot_accepts_later_actor_player_equipment_revisions");
Reject(() => JingangRootCombatArithmetic.Capture(state, id, witness), "jingang_attribute_live_owner_mismatch");
actor.Revision -= 2; player.Revision -= 3; state.MobileTumoWeapons[id] = owner;
Reject(() => JingangRootCombatArithmetic.ValidateSnapshot(state, id,
    snapshot with { Attributes = witness with { ActorRevision = witness.ActorRevision + 1 } }),
    "jingang_attribute_live_owner_mismatch");
Check(snapshot.Attributes == witness, "historical_snapshot_not_rewritten_by_current_revisions");
foreach (var (missing, reason) in new[] {
    (witness with { Strength = null }, "strength"), (witness with { RootBone = null }, "root_bone"),
    (witness with { Dexterity = null }, "dexterity"), (witness with { Energy = null }, "energy"),
    (witness with { Observe = null }, "observe") })
    Reject(() => JingangRootCombatArithmetic.Capture(state, id, missing), "jingang_attribute_unknown_" + reason);
Reject(() => JingangRootCombatArithmetic.Capture(state, id, null), "jingang_attribute_witness_required");
Reject(() => JingangRootCombatArithmetic.Capture(state, id, witness with { Strength = -1 }),
    "jingang_attribute_out_of_domain_strength");
Reject(() => JingangRootCombatArithmetic.Capture(state, id, witness with { RootBone = 10051 }),
    "jingang_attribute_out_of_domain_root_bone");
Reject(() => JingangRootCombatArithmetic.Capture(state, id, witness with { ProducerId = "original-birth" }),
    "jingang_attribute_producer_identity");
Reject(() => JingangRootCombatArithmetic.Capture(state, id, witness with { ProducerHash = new string('a', 64) }),
    "jingang_attribute_producer_identity");
foreach (var bad in new[] { witness with { Character = id + 1 }, witness with { Generation = witness.Generation + 1 },
    witness with { WorldHash = new string('0', 64) }, witness with { ActorRevision = witness.ActorRevision + 1 },
    witness with { PlayerRevision = witness.PlayerRevision + 1 },
    witness with { WeaponOwnerRevision = witness.WeaponOwnerRevision + 1 } })
    Reject(() => JingangRootCombatArithmetic.Capture(state, id, bad), "jingang_attribute_live_owner_mismatch");

var health = MobileBladeRootEnduranceContract.TargetHealth; var grant = MobileDachengPassiveContract.Grant;
JingangRootResolution Resolve(JingangRootSnapshot s, uint seed, int hp = 1440) =>
    JingangRootCombatArithmetic.Resolve(s, true, hp, seed, 0x87654321, health, grant);
var hit = Enumerable.Range(0, 128).Select(i => Resolve(snapshot, (uint)i)).First(x => x.Combat.Outcome == "hit");
var miss = Enumerable.Range(0, 128).Select(i => Resolve(snapshot, (uint)i)).First(x => x.Combat.Outcome == "miss");
Check(hit.Combat.SourceSkillId == 2376 && hit.Combat.DisplaySkillId == 11065 &&
    hit.Combat.Contract == JingangRootCombatArithmetic.Contract && hit.Snapshot == snapshot,
    "distinct_root_identity_and_full_producer_witness_in_resolution");
Check(hit.Combat.RawFactor == 460 && hit.Combat.FactorProbability == 100,
    "all_five_280_per_term_truncated_factor460_not_sampled_X30");
Check(hit.Combat.DrawCount == 3 && miss.Combat.DrawCount == 1 && miss.Combat.Damage == 0,
    "independent_named_NEW_hit_factor_critical_schedule");
Check(hit.ExternalDrawCount == 0 && hit.ExternalSeedAfter == hit.ExternalSeedBefore &&
    miss.ExternalSeedAfter == miss.ExternalSeedBefore && hit.Combat.MagicAttack is null &&
    hit.Combat.PhysicalAttack is null, "no_fake_attack_sample_or_external_draw");
Check(hit.Combat.Settlement is { FixedDefenseAfterPenetration: 3, PercentDefenseAmount: 13,
    AppliedDefense: 16, AfterDefense: 444, SeriesPercent: 100 }, "Type1_raw_defense_and_explicit_NEW_neutral_Series0");
Check(hit.Combat.HpAfter == 1440 - hit.Combat.Damage && hit.Combat.Damage > 0, "pure_damage_HP_settlement");
var lethal = Resolve(snapshot, hit.Combat.SeedBefore, 5);
Check(lethal.Combat.Damage == 5 && lethal.Combat.HpAfter == 0, "lethal_clamp_no_negative_HP");
Reject(() => JingangRootCombatArithmetic.Resolve(snapshot, false, 100, 1, 2, health, grant),
    "jingang_damage_life_monster_npc_only");
Reject(() => Resolve(snapshot, 1, 0), "jingang_target_health_domain");
Reject(() => Resolve(snapshot with { Attributes = witness with { RootBone = 23 } }, 1),
    "jingang_glove_snapshot_identity");
Reject(() => Resolve(snapshot with { Glove = snapshot.Glove with { SourceInstanceId = 1 } }, 1),
    "jingang_glove_snapshot_identity");
Reject(() => Resolve(snapshot with { Glove = snapshot.Glove with { MagicPacked = 0 } }, 1),
    "jingang_glove_source_rebuild");
foreach (var (changed,expected) in new[] { (witness with { Strength = 12 },463), (witness with { RootBone = 23 },463),
    (witness with { Dexterity = 34 },463), (witness with { Energy = 45 },463), (witness with { Observe = 56 },462) })
{
    var s = JingangRootCombatArithmetic.Capture(state, id, changed);
    Check(Resolve(s, hit.Combat.SeedBefore).Combat.RawFactor == expected,
        "each_explicit_attribute_changes_factor_independently");
}
var fractional=JingangRootCombatArithmetic.Capture(state,id,witness with{Strength=1,RootBone=1,Dexterity=1,Energy=1,Observe=1});
Check(Resolve(fractional,hit.Combat.SeedBefore).Combat.RawFactor==10,"source_per_term_integer_truncation_not_sum14");
var ten = JingangRootCombatArithmetic.Capture(state, id,
    witness with { Strength = 10, RootBone = 10, Dexterity = 10, Energy = 10, Observe = 10 });
Check(Resolve(ten, hit.Combat.SeedBefore).Combat.RawFactor == 140 &&
    Resolve(ten, hit.Combat.SeedBefore) != hit, "five10_only_when_explicit_caller_input");
var encoded = JsonSerializer.SerializeToUtf8Bytes(hit, BusinessStore.Json);
Check(JsonSerializer.Deserialize<JingangRootResolution>(encoded, BusinessStore.Json) == hit,
    "full_resolution_exact_JSON_roundtrip");
var node = JsonNode.Parse(encoded)!.AsObject();
node["Snapshot"]!["Attributes"]!.AsObject().Remove("RootBone");
Reject(() => JsonSerializer.Deserialize<JingangRootResolution>(node.ToJsonString(), BusinessStore.Json),
    "missing_JsonRequired_rootbone");
Check(Resolve(snapshot, hit.Combat.SeedBefore) == hit, "deterministic_full_trace_replay");
Check(original.SequenceEqual(File.ReadAllBytes(args[0])), "no_save_mutation_by_any_provider_test");
Console.WriteLine("JINGANG_ROOT_ARITHMETIC_PASS " + checks);

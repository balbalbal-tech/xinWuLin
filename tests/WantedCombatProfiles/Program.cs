using System.Text;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost.MonsterConfiguration;
using Jianxia2.BusinessHost.Training;
using Jianxia2.BusinessHost.WantedCombat;

if (args.Length != 1) throw new ArgumentException("repository-root required");
string repositoryRoot = Path.GetFullPath(args[0]);
string path = Path.Combine(repositoryRoot, "config", "wanted-combat-v1.json");
string json = File.ReadAllText(path);
var profiles = WantedCombatProfiles.Load(path);
int assertions = 0;
void Check(bool condition, string label)
{
    assertions++;
    if (!condition) throw new Exception("wanted_combat_profiles:" + label);
}
void Throws<T>(Action action, string label) where T : Exception
{
    assertions++;
    try { action(); }
    catch (T) { return; }
    throw new Exception("wanted_combat_profiles_missing_exception:" + label);
}
string Change(Action<JsonObject> mutate)
{
    var value = JsonNode.Parse(json)!.AsObject();
    mutate(value);
    return value.ToJsonString();
}
void Reject(Action<JsonObject> mutate, string label)
    => Throws<InvalidDataException>(() => WantedCombatProfiles.Parse(Change(mutate)), label);
JsonObject Stats(JsonObject document) => document["monsters"]![0]!["profile"]!["stats"]!.AsObject();

Check(profiles.ProfileSetId == "new-wanted-combat-v1" && profiles.Revision == 3, "explicit_new_identity");
Check(profiles.Sha256.Length == 64 && profiles.Sha256.All(char.IsAsciiHexDigit), "sha256_format");
Check(WantedCombatProfiles.Parse(json).Sha256 == profiles.Sha256, "load_parse_same_bytes_same_hash");
Check(WantedCombatProfiles.Parse(json + " ").Sha256 != profiles.Sha256, "exact_bytes_binding_includes_whitespace");
profiles.RequireBinding(profiles.ProfileSetId, profiles.Revision, profiles.Sha256);
Throws<InvalidDataException>(() => profiles.RequireBinding("new-other", profiles.Revision, profiles.Sha256), "binding_wrong_set");
Throws<InvalidDataException>(() => profiles.RequireBinding(profiles.ProfileSetId, 4, profiles.Sha256), "binding_wrong_revision");
Throws<InvalidDataException>(() => profiles.RequireBinding(profiles.ProfileSetId, profiles.Revision, new string('0', 64)), "binding_wrong_hash");
var altered = WantedCombatProfiles.Parse(Change(d => Stats(d)["maxHp"] = 241));
Check(altered.RequireMonster(1036).Stats.MaxHp == 241, "new_values_are_configurable");
Throws<InvalidDataException>(() => altered.RequireBinding(profiles.ProfileSetId, profiles.Revision, profiles.Sha256), "value_edit_invalidates_live_binding");
var nextRevision = WantedCombatProfiles.Parse(Change(d => d["revision"] = 4));
Check(nextRevision.Revision == 4, "explicit_profile_set_revision_allowed");

var catalog = WantedKillerCatalog.Load(Path.Combine(repositoryRoot, "server-business", "Online", "MonsterConfiguration", "Sources"));
Check(profiles.Monsters.Keys.Order().SequenceEqual(catalog.EligibleTemplates(70).Select(t => t.KillerId)), "exact_four_source_candidates");
Check(!catalog.CanCreateCombatActor, "source_catalog_still_does_not_supply_original_combat");
Throws<InvalidOperationException>(catalog.RequireCombatEvidence, "original_evidence_gap_stays_blocked");
Check(catalog.EligibleTemplates(70).All(template => template.LevelBucket == 70), "companion_joins_source_table_level_not_effective_actor_level");
byte[] companionSource = File.ReadAllBytes(Path.Combine(repositoryRoot,"server-business","Online","WantedCombat","DeathSources","settings","task","killer","killer_par_mode.txt"));
Check(Convert.ToHexString(SHA256.HashData(companionSource)).Equals("9660f7aa446103fa87d3f9e624177aa59083b568df49e3b076f955779eca6bec",StringComparison.OrdinalIgnoreCase), "pinned_companion_table_bytes");
Check(Encoding.GetEncoding(936).GetString(companionSource).Split('\n').Select(row => row.TrimEnd('\r')).Contains("70\t1006\t杀手同伴70"), "source_bucket70_companion1006_identity");
WantedCombatStats[] expected =
[
    new(240,30,46,65,90,12,10,0,0), new(270,32,48,70,95,14,12,0,0),
    new(300,34,51,75,100,16,15,0,0), new(330,36,54,80,105,18,18,0,0)
];
for (int i = 0; i < expected.Length; i++)
{
    var profile = profiles.RequireMonster(1036 + i);
    Check(profile.Stats == expected[i], "explicit_monster_values_" + (1036 + i));
    Check(profile.Revision == 1 && profile.Provenance.StartsWith("NEW ", StringComparison.Ordinal), "explicit_monster_provenance_" + i);
}
Check(profiles.TestPlayerProfile.Stats == new WantedCombatStats(180,60,101,70,100,16,20,10,0), "explicit_training_based_player_fixture");
Check(profiles.TestPlayerProfile.Id.StartsWith("new-test-player-", StringComparison.Ordinal), "fixture_is_not_default_player_identity");
Check(profiles.Companions.Count == 1 && profiles.RequireCompanion(1006).Stats == new WantedCombatStats(120,22,35,60,85,8,8,0,0), "explicit_new_companion_design");
Check(profiles.RequireCompanion(1006).Id.StartsWith("new-wanted-companion-", StringComparison.Ordinal), "distinct_companion_profile_namespace");
Throws<InvalidDataException>(() => profiles.RequireMonster(0), "no_zero_template_fallback");
Throws<InvalidDataException>(() => profiles.RequireMonster(1040), "no_unsupported_template_fallback");
Throws<InvalidDataException>(() => profiles.RequireMonster(1006), "companion_id_not_a_primary_template");
Throws<InvalidDataException>(() => profiles.RequireCompanion(1036), "primary_id_not_a_companion_template");
Throws<InvalidDataException>(() => profiles.RequireCompanion(1007), "other_source_companion_outside_first_group");
Throws<NotSupportedException>(() => ((IDictionary<int, WantedCombatProfile>)profiles.Monsters).Add(1040, profiles.TestPlayerProfile), "immutable_monster_dictionary");
Throws<NotSupportedException>(() => ((IDictionary<int, WantedCombatProfile>)profiles.Companions).Add(1007, profiles.TestPlayerProfile), "immutable_companion_dictionary");
var derivedStats = profiles.RequireMonster(1036).Stats with { MaxHp = 999 };
Check(derivedStats.MaxHp == 999 && profiles.RequireMonster(1036).Stats.MaxHp == 240, "record_copy_does_not_change_loaded_profile");

foreach (string key in JsonNode.Parse(json)!.AsObject().Select(property => property.Key).ToArray())
    Reject(d => d.Remove(key), "required_root_" + key);
foreach (string key in JsonNode.Parse(json)!["policy"]!.AsObject().Select(property => property.Key).ToArray())
    Reject(d => d["policy"]!.AsObject().Remove(key), "required_policy_" + key);
foreach (string key in JsonNode.Parse(json)!["monsters"]![0]!["profile"]!.AsObject().Select(property => property.Key).ToArray())
    Reject(d => d["monsters"]![0]!["profile"]!.AsObject().Remove(key), "required_profile_" + key);
foreach (string key in JsonNode.Parse(json)!["monsters"]![0]!["profile"]!["stats"]!.AsObject().Select(property => property.Key).ToArray())
    Reject(d => Stats(d).Remove(key), "required_stats_" + key);
Reject(d => d["schemaVersion"] = 2, "unknown_schema_version");
Reject(d => d["revision"] = 0, "missing_revision_not_inferred");
Reject(d => d["profileSetId"] = "original-monsters", "original_identity_not_admitted");
Reject(d => d["provenanceKind"] = "original-GS", "original_stats_claim_not_admitted");
Reject(d => d["provenance"] = "recovered original stats", "provenance_requires_new_marker");
Reject(d => d["provenance"] = "NEW control\ncharacter", "provenance_control_character");
Reject(d => d["monsters"] = null, "null_monsters");
Reject(d => d["companions"] = null, "null_companions");
Reject(d => d["companions"]!.AsArray().Clear(), "missing_first_group_companion");
Reject(d => d["companions"]!.AsArray().Add(d["companions"]![0]!.DeepClone()), "duplicate_companion");
Reject(d => d["companions"]![0] = null, "null_companion_entry");
Reject(d => d["companions"]![0]!["templateId"] = 1007, "unsupported_companion_template");
Reject(d => d["companions"]![0]!["sourceTemplateName"] = "杀手同伴80", "wrong_companion_source_name");
Reject(d => d["companions"]![0]!["profile"] = null, "null_companion_profile");
Reject(d => d["companions"]![0]!["profile"]!["id"] = "new-wanted-monster-1006-v1", "wrong_companion_profile_namespace");
Reject(d => d["companions"]![0]!["profile"]!["stats"]!["maxHp"] = 0, "companion_stats_share_bounds");
Reject(d => d["policy"] = null, "null_policy");
Reject(d => d["testPlayerProfile"] = null, "null_fixture");
Reject(d => d["testPlayerProfile"]!["id"] = "new-player-default", "fixture_label_required");
Reject(d => d["monsters"]!.AsArray().RemoveAt(3), "incomplete_monster_set");
Reject(d => d["monsters"]!.AsArray().Add(d["monsters"]![0]!.DeepClone()), "extra_monster");
Reject(d => d["monsters"]![1] = null, "null_monster");
Reject(d => d["monsters"]![1] = d["monsters"]![0]!.DeepClone(), "duplicate_template");
Reject(d => d["monsters"]![0]!["templateId"] = 1040, "unknown_template");
Reject(d => d["monsters"]![0]!["sourceTemplateName"] = "杀手99", "incorrect_source_template_name");
Reject(d => d["monsters"]![0]!["profile"] = null, "null_monster_profile");
Reject(d => d["monsters"]![0]!["profile"]!["stats"] = null, "null_monster_stats");
Reject(d => d["monsters"]![1]!["profile"]!["id"] = d["monsters"]![0]!["profile"]!["id"]!.GetValue<string>(), "duplicate_profile_id");
Reject(d => d["monsters"]![0]!["profile"]!["revision"] = -1, "invalid_profile_revision");
Reject(d => d["monsters"]![0]!["profile"]!["provenance"] = "original stats", "profile_requires_new_provenance");
Reject(d => d["unsupportedLegacySwitch"] = true, "unknown_root_member");
Reject(d => d["policy"]!["reflection"] = true, "unknown_policy_member");
Reject(d => d["monsters"]![0]!["profile"]!["originalLevel"] = 70, "unknown_profile_member");
Reject(d => Stats(d)["camp"] = 0, "unknown_stats_member");
Reject(d => d["schemaVersion"] = "1", "numeric_strings_rejected");
Throws<InvalidDataException>(() => WantedCombatProfiles.Parse(json.Replace("\"schemaVersion\": 1", "\"schemaVersion\": 1, \"schemaVersion\": 1", StringComparison.Ordinal)), "duplicate_root_property");
Throws<InvalidDataException>(() => WantedCombatProfiles.Parse(json.Replace("\"maxHp\": 240", "\"maxHp\": 240, \"maxHp\": 241", StringComparison.Ordinal)), "duplicate_nested_property");
Throws<InvalidDataException>(() => WantedCombatProfiles.Parse(json.Replace("\"schemaVersion\": 1", "\"schemaVersion\": 1, \"SchemaVersion\": 1", StringComparison.Ordinal)), "case_variant_not_alias");
Throws<InvalidDataException>(() => WantedCombatProfiles.Parse(json + "{}"), "trailing_second_document");
Throws<InvalidDataException>(() => WantedCombatProfiles.Parse(json.Replace("\"schemaVersion\": 1", "/*comment*/\"schemaVersion\": 1", StringComparison.Ordinal)), "comments_rejected");
Throws<InvalidDataException>(() => WantedCombatProfiles.Parse(new string(' ', WantedCombatProfiles.MaximumBytes + 1)), "bounded_string_input");
Throws<InvalidDataException>(() => WantedCombatProfiles.Parse(new string('界', WantedCombatProfiles.MaximumBytes / 2)), "utf8_byte_budget");
Throws<InvalidDataException>(() => WantedCombatProfiles.Parse("\ud800"), "invalid_utf16_input");

foreach (var (key, value) in new (string, int)[]
{
    ("maxHp",0),("maxHp",1_000_001),("attackMinimum",0),("attackMinimum",100_001),
    ("attackMaximumExclusive",30),("attackMaximumExclusive",100_002),("hit",-1),("hit",1_000_001),
    ("dodge",0),("dodge",1_000_001),("fixedDefense",-1),("fixedDefense",100_001),
    ("percentDefense",-1),("percentDefense",101),("penetrationPercent",-1),("penetrationPercent",101),
    ("series",-1),("series",1),("series",6)
}) Reject(d => Stats(d)[key] = value, "rejected_bound_" + key + "_" + value);

foreach (string key in new[] { "requireSameAuthoritativeMap", "ordinaryNonProxy" })
    Reject(d => d["policy"]![key] = false, "cannot_disable_" + key);
Reject(d => d["policy"]!["legacyBranchesEnabled"] = true, "cannot_enable_legacy_branches");
Reject(d => d["policy"]!["magicType"] = 11, "cannot_select_unknown_magic_branch");
foreach (string key in new[] { "contract", "targetPermission", "coordinateSpace", "specialStates", "killAttribution", "deathReceipt", "lifecycleOwner" })
    Reject(d => d["policy"]![key] = "unknown", "cannot_select_unsupported_" + key);
foreach (double radius in new[] { -1d, 0d, 4096.0001d })
    Reject(d => d["policy"]!["attackRadiusRawCoordinates"] = radius, "radius_bound_" + radius);
foreach (string key in new[] { "playerCooldownMilliseconds", "npcCadenceMilliseconds" })
{
    foreach (int invalid in new[] { -1, 0, 99, 60_001 })
        Reject(d => d["policy"]![key] = invalid, "timing_bound_" + key + "_" + invalid);
    foreach (int valid in new[] { 100, 60_000 })
        Check(WantedCombatProfiles.Parse(Change(d => d["policy"]![key] = valid)).Revision == 3, "finite_timing_boundary_" + key + "_" + valid);
}
Throws<InvalidDataException>(() => (profiles.Policy with { AttackRadiusRawCoordinates = double.NaN }).Validate(), "nan_radius");
Throws<InvalidDataException>(() => (profiles.Policy with { AttackRadiusRawCoordinates = double.PositiveInfinity }).Validate(), "infinite_radius");
var revisedRadius = WantedCombatProfiles.Parse(Change(d => d["policy"]!["attackRadiusRawCoordinates"] = 4096));
Check(revisedRadius.Policy.AttackRadiusRawCoordinates == 4096, "radius_upper_limit_configurable");
var policy = profiles.Policy;
Check(policy.AttackRadiusRawCoordinates == 32 && policy.MagicType == 10, "new_radius_and_magic_type");
Check(policy.PlayerCooldownMilliseconds == 600 && policy.NpcCadenceMilliseconds == 1500, "new_configurable_server_timing");
Check(policy.TargetPermission == WantedCombatPolicy.OwnerOnly && policy.KillAttribution == WantedCombatPolicy.OwnerOnly, "current_owner_target_and_credit_only");
Check(policy.DeathReceipt == "persistent-once-per-actor" && policy.LifecycleOwner == "server-host", "host_once_death_contract");
Check(policy.IsWithinAttackRadius(204,1453,3468,204,1453,3468), "same_authoritative_position");
Check(policy.IsWithinAttackRadius(204,1453,3468,204,1485,3468), "inclusive_axis_radius");
Check(policy.IsWithinAttackRadius(204,1453,3468,204,1433,3444), "inside_diagonal_radius");
Check(!policy.IsWithinAttackRadius(204,1453,3468,204,1485.00001,3468), "outside_axis_radius");
Check(!policy.IsWithinAttackRadius(204,1453,3468,204,1485,3500), "square_corner_outside_circle");
Check(!policy.IsWithinAttackRadius(204,1453,3468,205,1453,3468), "different_authoritative_maps");
Check(!policy.IsWithinAttackRadius(0,0,0,0,0,0), "unknown_map_rejected");
Check(!policy.IsWithinAttackRadius(204,double.NaN,0,204,0,0), "nan_attacker_coordinate");
Check(!policy.IsWithinAttackRadius(204,0,0,204,0,double.PositiveInfinity), "infinite_target_coordinate");
Check(!policy.IsWithinAttackRadius(204,double.MaxValue,0,204,-double.MaxValue,0), "difference_overflow_rejected");
var tinyRadius = policy with { AttackRadiusRawCoordinates = double.Epsilon };
Check(tinyRadius.IsWithinAttackRadius(204,0,0,204,double.Epsilon,0), "tiny_finite_axis_boundary");
Check(!tinyRadius.IsWithinAttackRadius(204,0,0,204,double.Epsilon,double.Epsilon), "tiny_finite_diagonal_does_not_underflow_into_range");

// V1 safe arithmetic range, both fixtures and independently fixed boundary combinations.
var minimum = new WantedCombatStats(1,1,2,0,1,0,0,0,0);
var maximum = new WantedCombatStats(1_000_000,100_000,100_001,1_000_000,1_000_000,100_000,100,100,0);
minimum.Validate(); maximum.Validate();
var fighters = expected.Concat(new[] { profiles.RequireCompanion(1006).Stats, profiles.TestPlayerProfile.Stats, minimum, maximum }).ToArray();
foreach (var attacker in fighters)
foreach (var target in fighters)
{
    int chance = TrainingArithmetic.HitRate(new(attacker.Hit,target.Dodge,0,0,10,10,5,95));
    Check(chance is >= 5 and <= 95, "safe_hit_admission");
    foreach (int draw in new[] { 0, int.MaxValue })
    {
        int attack = TrainingArithmetic.SampleAttack(new(attacker.AttackMinimum,attacker.AttackMaximumExclusive,0,draw,AttackOverride.None));
        Check(attack >= attacker.AttackMinimum && attack < attacker.AttackMaximumExclusive, "exclusive_attack_bound");
        var input = new SettlementInput(TrainingArithmeticContract.NewWantedOrdinaryV1,
            attack,target.FixedDefense,target.PercentDefense,attacker.PenetrationPercent,attacker.Series,target.Series,
            new(0,0,0,0,0,0),new(0,0),target.MaxHp,0,0,0);
        var actual = TrainingArithmetic.ResolveSettlement(input,0);
        var previousContract = TrainingArithmetic.ResolveSettlement(input with { Contract = TrainingArithmeticContract.NewTrainingNoSpecialStateV1 },0);
        Check(actual == previousContract, "new_contract_preserves_existing_bounded_arithmetic");
        Check(actual.Damage >= 1 && actual.Damage <= target.MaxHp && actual.HpAfter >= 0, "hp_bounds");
    }
}
var literal = TrainingArithmetic.ResolveSettlement(new(TrainingArithmeticContract.NewWantedOrdinaryV1,
    60,12,10,10,0,0,new(0,0,0,0,0,0),new(0,0),240,0,0,0),0);
Check(literal.FixedDefenseAfterPenetration == 10 && literal.PercentageDefense == 6 && literal.Damage == 44 && literal.HpAfter == 196, "independent_fixture_settlement_constant");
Check(literal.NextSeed == 29573 && !literal.CriticalDraw.Passed, "critical_zero_still_consumes_draw");

string temporary = Path.Combine(Path.GetTempPath(), "wanted-profiles-" + Guid.NewGuid().ToString("N"));
Directory.CreateDirectory(temporary);
try
{
    string fixture = Path.Combine(temporary,"profiles.json");
    File.WriteAllText(fixture,json + new string(' ', WantedCombatProfiles.MaximumBytes - Encoding.UTF8.GetByteCount(json)),new UTF8Encoding(false));
    Check(WantedCombatProfiles.Load(fixture).Monsters.Count == 4, "exact_file_byte_limit");
    File.AppendAllText(fixture," ");
    Throws<InvalidDataException>(() => WantedCombatProfiles.Load(fixture), "file_one_byte_over_budget");
    File.WriteAllBytes(fixture,[0xff,0xfe,0xff]);
    Throws<InvalidDataException>(() => WantedCombatProfiles.Load(fixture), "invalid_utf8_file");
}
finally { Directory.Delete(temporary,true); }

int existingTrainingAssertions = TrainingArithmeticChecks.Run();
Console.WriteLine(JsonSerializer.Serialize(new
{
    success = true,
    profileAssertions = assertions,
    existingTrainingAssertions,
    totalAssertions = assertions + existingTrainingAssertions,
    configurationSha256 = profiles.Sha256,
    scope = "NEW strict combat profiles and pure bounded arithmetic only; no actor lifecycle, player import, live host, original GS, original combat-stat or coordinate-transform claim"
},new JsonSerializerOptions { WriteIndented = true }));

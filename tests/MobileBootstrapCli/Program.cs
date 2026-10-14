using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost;

// Read-only CLI parse/validation + private temporary save marker tests only.
// This does not start a Host/socket, load Lua, run a renderer or alter any real save.
if (args.Length != 1) throw new ArgumentException("EXACT_GODOT_PROJECTION_JSON");
string projection = Path.GetFullPath(args[0]);
string source = File.ReadAllText(projection);
string temporary = Path.Combine(Path.GetTempPath(), "mobile-cli-independent-" + Guid.NewGuid().ToString("N"));
Directory.CreateDirectory(temporary);
var passed = new List<string>();
void Check(bool ok, string label) { if (!ok) throw new InvalidOperationException(label); passed.Add(label); }
void Reject(Action action, string label)
{
    bool rejected = false;
    try { action(); }
    catch (Exception e) when (e is InvalidDataException or ArgumentException or JsonException) { rejected = true; }
    Check(rejected, label);
}
string[] Valid(string? file = null) => ["--mobile-bootstrap-profile", "godot-static-bootstrap-v1", "--mobile-bootstrap-projection", file ?? projection,
    "--business-data", "not-opened/data", "--maps", "not-opened/maps.pak", "--data-dir", Path.Combine(temporary, "save-not-opened"),
    "--adventure-navigation", "not-opened/navigation.json.gz", "--port", "9002"];
string Mutation(Action<JsonObject> mutate)
{
    var node = JsonNode.Parse(source)!.AsObject(); mutate(node);
    string path = Path.Combine(temporary, Guid.NewGuid().ToString("N") + ".json"); File.WriteAllText(path, node.ToJsonString()); return path;
}
void RejectMutation(Action<JsonObject> mutate, string label) => Reject(() => MobileBootstrapLaunch.ReadProjection(Mutation(mutate)), label);
try
{
    Check(MobileBootstrapLaunch.Parse([]) is null, "no_mobile_flags_preserves_default_legacy_profile");
    Check(MobileBootstrapLaunch.Parse(["--maps", "ordinary", "--enable-ordinary-combat"]) is null, "ordinary_cli_is_not_reinterpreted_by_mobile_parser");
    var parsed = MobileBootstrapLaunch.Parse(Valid())!;
    Check(parsed.Audience == MobileBootstrapAudience.GodotStaticBootstrap && parsed.PollMilliseconds == 5, "explicit_finite_godot_audience_selected");
    Check(new MobileBootstrapOptions(parsed.Projection).Audience == MobileBootstrapAudience.HeadlessFixture, "headless_fixture_default_preserved");
    Check(!Directory.Exists(Path.Combine(temporary, "save-not-opened")), "parse_does_not_create_save_or_open_resources");
    Check(parsed.Projection.HeroCreateConfigId == 1011 && parsed.Projection.HeroPrototypeId == 900 && parsed.Projection.HeroModelId == 0,
        "hero900_retained_only_as_explicit_diagnostic_input");
    foreach (string key in new[] { "--mobile-bootstrap-profile", "--mobile-bootstrap-projection", "--business-data", "--maps", "--data-dir", "--adventure-navigation" })
    {
        var a = Valid().ToList(); int i = a.IndexOf(key); a.RemoveRange(i, 2);
        Reject(() => MobileBootstrapLaunch.Parse(a.ToArray()), "missing_required_" + key[2..]);
    }
    Reject(() => MobileBootstrapLaunch.Parse([.. Valid(), "--port", "9003"]), "duplicate_cli_option_rejected");
    Reject(() => MobileBootstrapLaunch.Parse([.. Valid(), "--maps"]), "missing_option_value_rejected");
    Reject(() => MobileBootstrapLaunch.Parse([.. Valid(), "--mobile-bootstrap-typo", "x"]), "unknown_mobile_flag_rejected");
    foreach (var pair in new[] {
        new[] { "--import-characters", "anything.json" }, new[] { "--enable-ordinary-combat", "true" },
        new[] { "--enable-path-movement-qa", "true" }, new[] { "--combat-qa-seed", "1" },
        new[] { "--active-skill-qa-seed", "1" }, new[] { "--starter-story-data", "x" },
        new[] { "--enable-shaolin-travel", "true" }, new[] { "--starter-town-teacher-policy", "x" } })
        Reject(() => MobileBootstrapLaunch.Parse([.. Valid(), .. pair]), "incompatible_option_rejected_" + pair[0][2..]);
    foreach (string port in new[] { "-1", "65536", "x", "1.5", "+1", " 9002" })
    {
        var a = Valid(); a[^1] = port; Reject(() => MobileBootstrapLaunch.Parse(a), "invalid_port_rejected_" + passed.Count);
    }
    var alternate = Valid(); alternate[1] = "headless";
    Reject(() => MobileBootstrapLaunch.Parse(alternate), "unknown_profile_rejected_without_headless_bypass");
    foreach (string field in new[] { "schema", "profile", "gsMapId", "mobileMapId", "godotResourceMapId", "heroPrototypePolicy", "displaySource", "spawnSourceUrl", "avatarSourceUrl", "projection" })
        RejectMutation(n => n.Remove(field), "missing_document_field_" + field);
    foreach (string field in new[] { "heroCreateConfigId", "heroPrototypeId", "heroModelId", "creatureSpawnId", "creaturePrototypeId", "creatureModelId", "creatureName", "creaturePosition", "creatureDirection", "nativeX", "nativeY", "nativeDirection64", "instanceType", "sourceSha256", "creatureLevel" })
        RejectMutation(n => n["projection"]!.AsObject().Remove(field), "missing_projection_field_" + field);
    foreach (string field in new[] { "gsMapId", "mobileMapId", "godotResourceMapId" })
        RejectMutation(n => n[field] = 999, "wrong_map_metadata_" + field);
    foreach (string field in new[] { "heroCreateConfigId", "heroModelId", "creatureSpawnId", "creaturePrototypeId", "creatureModelId", "nativeX", "nativeY", "nativeDirection64", "instanceType", "creatureLevel" })
        RejectMutation(n => n["projection"]![field] = 42, "wrong_display_tuple_" + field);
    RejectMutation(n => n["projection"]!["heroPrototypeId"] = 0, "zero_hero_prototype_rejected");
    var arbitrary = MobileBootstrapLaunch.ReadProjection(Mutation(n => n["projection"]!["heroPrototypeId"] = 1234567));
    Check(arbitrary.HeroPrototypeId == 1234567, "godot_does_not_require_unproved_unity_prototype_row900");
    RejectMutation(n => n["projection"]!["creatureName"] = "other", "wrong_npc_source_name_rejected");
    RejectMutation(n => n["projection"]!["creaturePosition"]!["x"] = 74, "wrong_npc_position_rejected");
    RejectMutation(n => n["projection"]!["creatureDirection"]!["z"] = -1, "wrong_fixture_direction_rejected");
    RejectMutation(n => n["projection"]!["creaturePosition"]!.AsObject().Remove("y"), "missing_vector_component_rejected");
    RejectMutation(n => n["projection"]!["sourceSha256"] = new string('0', 64), "wrong_source_digest_rejected");
    RejectMutation(n => n["displaySource"]!["url"] = "https://example.invalid/other", "wrong_source_url_rejected");
    RejectMutation(n => n["heroPrototypePolicy"] = "recovered-unity", "false_prototype_provenance_rejected");
    RejectMutation(n => n["extra"] = 1, "unknown_document_property_rejected");
    RejectMutation(n => n["projection"]!["extra"] = 1, "unknown_projection_property_rejected");
    RejectMutation(n => n["projection"]!["heroModelId"] = "0", "numeric_string_not_coerced");
    string duplicate = Path.Combine(temporary, "duplicate.json");
    File.WriteAllText(duplicate, source.Replace("\"heroModelId\": 0", "\"heroModelId\": 0, \"heroModelId\": 0"));
    Reject(() => MobileBootstrapLaunch.ReadProjection(duplicate), "duplicate_nested_json_property_rejected");
    string oversize = Path.Combine(temporary, "oversize.json"); File.WriteAllText(oversize, new string(' ', 32769));
    Reject(() => MobileBootstrapLaunch.ReadProjection(oversize), "oversize_projection_rejected");

    // Exercise the actual Host's finite options guard without constructing a Host.
    var validate = typeof(BusinessServer).GetMethod("ValidateMobileBootstrapOptions", BindingFlags.NonPublic | BindingFlags.Static)
        ?? throw new MissingMethodException("production_options_guard");
    void Guard(BusinessServerOptions value)
    {
        try { validate.Invoke(null, [value]); }
        catch (TargetInvocationException e) when (e.InnerException is not null) { System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(e.InnerException).Throw(); }
    }
    var options = new BusinessServerOptions("not-opened/data", "not-opened/save", "not-opened/maps", 0,
        AdventureNavigationPath: "not-opened/nav", MobileBootstrap: parsed);
    Guard(options); Check(true, "production_guard_admits_finite_godot_options");
    Guard(options with { MobileBootstrap = null }); Check(true, "production_guard_leaves_legacy_options_alone");
    Reject(() => Guard(options with { MobileBootstrap = parsed with { Audience = (MobileBootstrapAudience)999 } }), "invalid_audience_enum_rejected");
    Reject(() => Guard(options with { MobileBootstrap = parsed with { PollMilliseconds = 0 } }), "zero_poll_rejected");
    Reject(() => Guard(options with { MobileBootstrap = parsed with { PollMilliseconds = 1001 } }), "excess_poll_rejected");
    Reject(() => Guard(options with { MobileBootstrap = parsed with { Projection = parsed.Projection with { InstanceType = 2 } } }), "godot_host_wrong_instance_rejected");
    Reject(() => Guard(options with { AdventureNavigationPath = null }), "navigation_required_for_mobile_host");
    foreach (var incompatible in new[] { options with { CombatTestEnabled = true }, options with { AdventurePathEnabled = true },
        options with { OrdinaryCombatEnabled = true }, options with { FactionTravelEnabled = true },
        options with { CombatQaInitialSeed = 1 }, options with { ActiveSkillQaInitialSeed = 1 },
        options with { StarterTownTeacherGuardPolicy = "unexpected" } })
        Reject(() => Guard(incompatible), "production_guard_rejects_gameplay_combination_" + passed.Count);

    string fresh = Path.Combine(temporary, "fresh-save"); MobileBootstrapLaunch.PrepareSaveDirectory(fresh);
    string marker = Path.Combine(fresh, MobileBootstrapLaunch.SaveMarker);
    Check(File.Exists(marker), "fresh_separate_save_marker_created");
    byte[] markerBytes = File.ReadAllBytes(marker); File.WriteAllText(Path.Combine(fresh, "existing-data-sentinel"), "preserve me");
    MobileBootstrapLaunch.PrepareSaveDirectory(fresh);
    Check(File.ReadAllBytes(marker).SequenceEqual(markerBytes) && File.ReadAllText(Path.Combine(fresh, "existing-data-sentinel")) == "preserve me", "matching_save_marker_reopen_does_not_rewrite_existing_data");
    string empty = Path.Combine(temporary, "existing-empty"); Directory.CreateDirectory(empty);
    Reject(() => MobileBootstrapLaunch.PrepareSaveDirectory(empty), "existing_unmarked_empty_directory_not_adopted");
    string legacy = Path.Combine(temporary, "legacy-save"); Directory.CreateDirectory(legacy); File.WriteAllText(Path.Combine(legacy, "store.json"), "{\"mode\":\"legacy\"}");
    byte[] legacyBytes = File.ReadAllBytes(Path.Combine(legacy, "store.json"));
    Reject(() => MobileBootstrapLaunch.PrepareSaveDirectory(legacy), "existing_legacy_save_not_adopted");
    Check(!File.Exists(Path.Combine(legacy, MobileBootstrapLaunch.SaveMarker)) && File.ReadAllBytes(Path.Combine(legacy, "store.json")).SequenceEqual(legacyBytes), "legacy_save_left_byte_identical_without_marker");
    File.WriteAllText(marker, File.ReadAllText(marker).Replace(MobileBootstrapLaunch.Profile, "other-profile"));
    byte[] wrongMarker = File.ReadAllBytes(marker);
    Reject(() => MobileBootstrapLaunch.PrepareSaveDirectory(fresh), "mismatched_save_marker_rejected");
    Check(File.ReadAllBytes(marker).SequenceEqual(wrongMarker), "mismatched_marker_not_relabelled");
    Reject(() => MobileBootstrapLaunch.PrepareSaveDirectory("relative-save"), "relative_save_directory_rejected_before_creation");
    Console.WriteLine(JsonSerializer.Serialize(new { status = "PASS", kind = "CLI_PREFLIGHT_AND_TEMP_SAVE_ONLY", tests = passed.Count, passed,
        projectionSha256 = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(projection))).ToLowerInvariant(), productionHostRun = false, godotRun = false }));
}
finally { Directory.Delete(temporary, true); }

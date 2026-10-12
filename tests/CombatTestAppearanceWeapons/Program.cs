using System.Text.Json;
using System.Security.Cryptography;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.CombatTest;
using Jianxia2.BusinessHost.CombatTestItems;
using Jianxia2.Shared;

if (args.Length != 2) throw new ArgumentException("report.json and composed production tree required");
QaEnvironment.Initialize(Path.GetFullPath(args[1]));
string reportPath = Path.GetFullPath(args[0]);
string reportDirectory = Path.GetDirectoryName(reportPath)!;
Directory.CreateDirectory(reportDirectory);
string root = Path.Combine(reportDirectory, "appearance-grant-fixtures-" + Guid.NewGuid().ToString("N"));
if (Directory.Exists(root)) throw new IOException("appearance_fixture_directory_already_exists");
if (OperatingSystem.IsWindows()) Directory.CreateDirectory(root);
else Directory.CreateDirectory(root, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
int checks = 0; bool passed = false;
void Check(bool value, string label) { if (!value) throw new InvalidOperationException("assertion:" + label); checks++; Console.WriteLine("PASS " + label); }
byte[] Bytes(OnlineState s) => JsonSerializer.SerializeToUtf8Bytes(s, BusinessStore.Json);
OnlineState Copy(OnlineState s) => JsonSerializer.Deserialize<OnlineState>(Bytes(s), BusinessStore.Json)!;
void Invalid(Action action, string label)
{
    try { action(); } catch (InvalidDataException) { Check(true, label); return; }
    throw new InvalidOperationException("accepted:" + label);
}
CombatTestActionRequest Act(AppearanceFixture f, string action, Func<CombatTestActionRequest, CombatTestActionRequest>? configure = null)
{
    f.Clock.Advance();
    if (CombatTestService.RequiresNpc(action)) Check(f.Service.Open(f.Caller).Accepted, "open_" + action);
    var q = f.Request(action); if (configure is not null) q = configure(q);
    var result = f.Service.Command(f.Caller, q);
    Check(result is { Accepted: true, Saved: true, WasReplay: false }, "commit_" + action + ":" + result.Code); return q;
}
void RejectedUnchanged(AppearanceFixture f, CombatTestActionRequest q, string code)
{
    byte[] before = Bytes(f.Store.State), disk = File.ReadAllBytes(f.File);
    var result = f.Service.Command(f.Caller, q);
    Check(!result.Accepted && result.Code == code, "reject_" + code + ":" + result.Code);
    Check(before.SequenceEqual(Bytes(f.Store.State)) && disk.SequenceEqual(File.ReadAllBytes(f.File)), "unchanged_" + code);
}
void ReplayUnchanged(AppearanceFixture f, CombatTestActionRequest q)
{
    byte[] before = Bytes(f.Store.State), disk = File.ReadAllBytes(f.File);
    Check(f.Service.Command(f.Caller, q) is { Accepted: true, Saved: true, WasReplay: true }, "durable_replay_" + q.Action);
    Check(before.SequenceEqual(Bytes(f.Store.State)) && disk.SequenceEqual(File.ReadAllBytes(f.File)), "replay_zero_mutation_" + q.Action);
}
void ColdTamper(string name, OnlineState valid, Action<OnlineState> mutate)
{
    var copy = Copy(valid); mutate(copy); string folder = Path.Combine(root, name); Directory.CreateDirectory(folder);
    string file = Path.Combine(folder, "business-world.json"); File.WriteAllBytes(file, Bytes(copy)); byte[] before = File.ReadAllBytes(file);
    Invalid(() => { using var rejected = QaEnvironment.OpenStore(folder, true); }, "cold_reject_" + name);
    Check(before.SequenceEqual(File.ReadAllBytes(file)), "cold_reject_keeps_bytes_" + name);
}
try
{
    var source = new CombatTestAppearanceWeaponCatalog(QaEnvironment.ItemsRoot);
    Check(source.Items.Select(d => d.Key).SequenceEqual(new[] { "0/3/53", "0/8/86" }), "exact_two_source_triples");
    Check(source.Items[0] is { Name: "戒刀", RequiredLevel: 1, Weight: 30, PhysicalMin: 20, PhysicalMax: 40, MagicMin: 0, MagicMax: 0 }, "source_blade_stats");
    Check(source.Items[1] is { Name: "锡杖", RequiredLevel: 1, Weight: 30, PhysicalMin: 13, PhysicalMax: 27, MagicMin: 22, MagicMax: 44 }, "source_staff_stats");
    Check(CombatTestItemPins.Items.Count == 22 && CombatTestItemPolicy.CatalogSha256 == "206486df4b0c80d19e5304e88b106dfe1c23fb1684fed915233e90f5c38a7649", "legacy_catalog_and_hash_unchanged");
    GrantBoundaryChecks.Run(Check);

    string oldPath = Path.Combine(root, "legacy-to-additive"); CombatTestActionRequest legacyGrant, newGrant;
    using (var f = new AppearanceFixture(oldPath))
    {
        legacyGrant = Act(f, "grant-equipment"); Act(f, "level-60"); Act(f, "grant-potions");
        Check(f.Store.State.AdventurePlayers[1].Inventory.Items.Count == 49 && f.Store.State.AdventurePlayers[1].Inventory.Equipment.Count == 5,
            "legacy_only_inventory_49_and_default_slots_5");
        Check(f.Store.State.CombatTestWorld!.Players[1].Items!.Grants.All(g => g.CatalogSha256 is null), "legacy_grants_require_no_added_catalog_field");
        using var saved = JsonDocument.Parse(File.ReadAllBytes(f.File));
        var grants = saved.RootElement.GetProperty("CombatTestWorld").GetProperty("Players").GetProperty("1").GetProperty("Items").GetProperty("Grants");
        Check(grants.EnumerateArray().All(g => !g.TryGetProperty("CatalogSha256", out _)), "serialized_legacy_grants_have_original_shape");
    }
    // Preserve the exact legacy bytes before the already-tested incremental save overwrites them.
    string legacyEvidence = Path.Combine(root, "legacy-before-additive");
    Directory.CreateDirectory(legacyEvidence);
    File.Copy(Path.Combine(oldPath, "business-world.json"), Path.Combine(legacyEvidence, "business-world.json"), false);
    using (var f = new AppearanceFixture(oldPath, false))
    {
        Check(f.Store.State.AdventurePlayers[1].Inventory.Items.Count == 49, "actual_legacy_cold_reader_retains_49_items");
        ReplayUnchanged(f, legacyGrant);
        var before = Copy(f.Store.State); var oldInventory = before.AdventurePlayers[1].Inventory;
        newGrant = Act(f, "grant-appearance-weapons");
        var inventory = f.Store.State.AdventurePlayers[1].Inventory;
        Check(inventory.Items.Count == 51 && oldInventory.Items.All(k => JsonSerializer.Serialize(k.Value, BusinessStore.Json) == JsonSerializer.Serialize(inventory.Items[k.Key], BusinessStore.Json)),
            "additive_grant_preserves_every_legacy_item");
        Check(inventory.Equipment.OrderBy(k => k.Key).SequenceEqual(oldInventory.Equipment.OrderBy(k => k.Key)), "additive_grant_preserves_all_selected_equipment");
        Check(inventory.FreeCells == oldInventory.FreeCells - 2 && inventory.CurrentWeight == oldInventory.CurrentWeight + 60, "additive_exact_two_cells_and_source_weight");
        Check(f.Store.State.CombatTestWorld!.Players[1].Items!.Grants.Single(g => g.Action == "grant-appearance-weapons").CatalogSha256 == CombatTestAppearanceWeaponCatalog.CatalogSha256,
            "additive_auditable_catalog_receipt");
        ReplayUnchanged(f, newGrant); ReplayUnchanged(f, legacyGrant);
        RejectedUnchanged(f, newGrant with { Action = "grant-equipment" }, "combat_test_operation_conflict");
        Check(f.Service.Open(f.Caller).Accepted, "repeat_menu_opens");
        Check(f.Service.View(f.Caller)!.Menu.Single(m => m.Action == "grant-appearance-weapons") is { Enabled: false, Code: "combat_test_appearance_weapons_already_owned" },
            "one_time_menu_disabled_after_grant");
        RejectedUnchanged(f, f.Request("grant-appearance-weapons"), "combat_test_appearance_weapons_already_owned");
        var valid = Copy(f.Store.State);
        ColdTamper("missing-new-catalog", valid, s => s.CombatTestWorld!.Players[1].Items!.Grants.Single(g => g.Action == "grant-appearance-weapons").CatalogSha256 = null);
        ColdTamper("wrong-new-catalog", valid, s => s.CombatTestWorld!.Players[1].Items!.Grants.Single(g => g.Action == "grant-appearance-weapons").CatalogSha256 = CombatTestItemPolicy.CatalogSha256);
        ColdTamper("wrong-new-source-name", valid, s => s.AdventurePlayers[1].Inventory.Items.Values.Single(i => i.Genre == 0 && i.Detail == 3 && i.Particular == 53).Name = "替换武器");
        ColdTamper("wrong-grant-group", valid, s =>
        {
            var ledger = s.CombatTestWorld!.Players[1].Items!;
            ledger.Grants.Single(g => g.Action == "grant-equipment").Deltas.AddRange(ledger.Grants.Single(g => g.Action == "grant-appearance-weapons").Deltas);
        });
        Act(f, "learn-all-skills");
        foreach (int page in Enumerable.Range(0, 26)) Check(WireJson.Encode(new CombatTestReply { State = f.Service.View(f.Caller, page) }).Length <= FrameCodec.MaxPayload,
            "51_item_skill_page_wire_budget_" + page);
    }
    using (var f = new AppearanceFixture(oldPath, false))
    {
        Check(f.Store.State.AdventurePlayers[1].Inventory.Items.Count == 51, "new_grant_actual_cold_reader_retains_all_51");
        ReplayUnchanged(f, newGrant); ReplayUnchanged(f, legacyGrant);
    }

    using (var f = new AppearanceFixture(Path.Combine(root, "grant-fences")))
    {
        f.Service.Open(f.Caller); var q = f.Request("grant-appearance-weapons");
        f.Contact = false; RejectedUnchanged(f, q, "combat_test_npc_out_of_range"); f.Contact = true;
        RejectedUnchanged(f, q with { ExpectedPlayerRevision = q.ExpectedPlayerRevision + 1 }, "combat_test_revision_stale");
        RejectedUnchanged(f, q with { TargetMap = 105 }, "combat_test_extraneous_fields");
        RejectedUnchanged(f, q with { SkillId = 35 }, "combat_test_extraneous_fields");
        RejectedUnchanged(f, q with { ItemInstanceId = 1 }, "combat_test_item_target_invalid");
        f.Service.BeforeStageForTest = _ => f.Authenticated = false;
        byte[] before = Bytes(f.Store.State), disk = File.ReadAllBytes(f.File);
        Check(!f.Service.Command(f.Caller, q).Accepted && before.SequenceEqual(Bytes(f.Store.State)) && disk.SequenceEqual(File.ReadAllBytes(f.File)), "new_grant_final_owner_fence");
        f.Authenticated = true; f.Service.BeforeStageForTest = null;
        Check(f.Service.Command(f.Caller, q) is { Accepted: true, Saved: true }, "same_grant_after_restored_authority_commits_once");
    }

    string faultPath = Path.Combine(root, "atomic-fault"); CombatTestActionRequest recover;
    using (var f = new AppearanceFixture(faultPath))
    {
        f.Service.Open(f.Caller); recover = f.Request("grant-appearance-weapons");
        byte[] before = Bytes(f.Store.State), disk = File.ReadAllBytes(f.File);
        f.Store.BeforeReplace = () => throw new IOException("test before replace");
        var result = f.Service.Command(f.Caller, recover);
        Check(!result.Accepted && !result.Saved && !f.Service.Faulted && before.SequenceEqual(Bytes(f.Store.State)) && disk.SequenceEqual(File.ReadAllBytes(f.File)), "new_grant_pre_replace_failure_is_atomic_retryable");
        f.Store.BeforeReplace = null; f.Store.AfterWholeTransitionReplace = () => throw new IOException("test after replace");
        result = f.Service.Command(f.Caller, recover);
        Check(!result.Accepted && !result.Saved && f.Service.Faulted && f.Store.WholeTransitionUnpublished, "new_grant_post_replace_requires_recovery");
        Check(before.SequenceEqual(Bytes(f.Store.State)) && !disk.SequenceEqual(File.ReadAllBytes(f.File)) && f.Service.View(f.Caller) is null, "new_grant_post_replace_never_publishes_stale_state");
    }
    using (var f = new AppearanceFixture(faultPath, false))
    {
        Check(f.Store.State.AdventurePlayers[1].Inventory.Items.Count == 2, "recovered_grant_exact_two_items"); ReplayUnchanged(f, recover);
    }

    foreach (int detail in new[] { 3, 8 })
    {
        string path = Path.Combine(root, "equipped-combat-" + detail);
        using (var f = new AppearanceFixture(path))
        {
            Act(f, "grant-appearance-weapons");
            long weapon = f.Store.State.AdventurePlayers[1].Inventory.Items.Values.Single(i => i.Detail == detail).InstanceId;
            Act(f, "equip", q => q with { ItemInstanceId = weapon, ItemGeneration = 1, EquipmentSlot = 2 });
            Check(f.Store.State.Gameplay.Actors[1].Level == 1 && CombatTestItemPolicy.EquippedStats(f.Store.State.AdventurePlayers[1]).WeaponType == detail,
                "source_level1_appearance_weapon_equips_" + detail);
            Act(f, "level-60"); Act(f, "grant-equipment"); Act(f, "learn-all-skills");
            Check(f.Store.State.AdventurePlayers[1].Inventory.Equipment[2] == weapon && f.Store.State.AdventurePlayers[1].Inventory.Items.Count == 21,
                "default_loadout_preserves_selected_appearance_weapon_" + detail);
            Act(f, "travel-out");
            var t = f.Store.State.CombatTestWorld!.Players[1]; var monster = t.Combat!.Monsters.Values.First();
            // Canonical stopped position fixture; this does not claim TCP movement coverage.
            var p = f.Store.State.AdventurePlayers[1]; var a = f.Store.State.Gameplay.Actors[1];
            p.Position = monster.Position; p.Revision++; a.Map = p.Position.Map; a.X = p.Position.ScriptX; a.Y = p.Position.ScriptY; a.Revision++; f.Store.Save();
            var skill = CombatTestCatalog.Definitions.First(s => CombatTestCombatService.Executable(s) && CombatTestCombatService.WeaponAllowed(s.WeaponRequirement, detail));
            Act(f, "cast-skill", q => q with { SkillId = skill.SkillId, SkillLevel = 1, CombatEpoch = t.Combat.Epoch,
                TargetId = monster.EntityId, TargetGeneration = monster.Generation, ExpectedTargetRevision = monster.Revision });
            f.Store.ValidateCombatTestExtra!(f.Store.State);
        }
        using (var store = QaEnvironment.OpenStore(path, true))
        {
            BusinessStore.Validate(store.State); store.ValidateCombatTestExtra!(store.State);
            Check(CombatTestItemPolicy.EquippedStats(store.State.AdventurePlayers[1]).WeaponType == detail, "appearance_weapon_actual_combat_history_cold_load_" + detail);
        }
    }
    var report = new { status = "passed", checks, scope = "actual production service/store grants, cold reads, replay, source catalog and synthetic private grant capacity boundaries; not TCP or Godot appearance rendering" };
    string json = JsonSerializer.Serialize(report); File.WriteAllText(args[0], json + "\n"); Console.WriteLine(json); passed = true;
}
finally
{
    // Evidence-only R2: keep original bytes from real save/recovery paths, including
    // intentionally invalid snapshots. No gameplay assertion or ordering changes.
    var invalidScenarios = new HashSet<string>(StringComparer.Ordinal)
        { "missing-new-catalog", "wrong-new-catalog", "wrong-new-source-name", "wrong-grant-group" };
    var originalSaves = Directory.EnumerateFiles(root, "business-world.json", SearchOption.AllDirectories)
        .OrderBy(path => Path.GetRelativePath(root, path), StringComparer.Ordinal)
        .Select(path => new
        {
            relativePath = Path.GetRelativePath(root, path).Replace('\\', '/'),
            scenario = Path.GetFileName(Path.GetDirectoryName(path)),
            expectedColdRead = invalidScenarios.Contains(Path.GetFileName(Path.GetDirectoryName(path))!) ? "rejected" : "accepted",
            bytes = new FileInfo(path).Length,
            sha256 = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))).ToLowerInvariant()
        }).ToArray();
    string manifestPath = Path.Combine(root, "original-save-manifest.json");
    File.WriteAllText(manifestPath, JsonSerializer.Serialize(new
    {
        version = 1, status = passed ? "passed" : "failed", reportPath, fixtureRoot = root, originalSaves,
        provenance = "Unmodified bytes retained from actual suite saves; legacy-before-additive is the exact byte copy made before its incremental grant. Tamper cases are deliberately invalid."
    }, new JsonSerializerOptions { WriteIndented = true }) + "\n");
    Console.WriteLine("FIXTURES_RETAINED=" + root);
    Console.WriteLine("ORIGINAL_SAVES_MANIFEST=" + manifestPath);
    if (!passed) Console.Error.WriteLine("FAILED_FIXTURES_RETAINED=" + root);
}

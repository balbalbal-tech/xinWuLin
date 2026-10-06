using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.WantedCombat;
using Jianxia2.BusinessHost.WantedCombat.Experience;
using Jianxia2.BusinessHost.WantedQuest;
using Jianxia2.Shared;

if (args.Length != 1) throw new ArgumentException("usage: WantedExperienceImport.Tests repository-root");
string root = Path.GetFullPath(args[0]);
var catalog = OrdinaryExperienceCatalog.Load(Path.Combine(root, "server-business/Online/WantedCombat/ExperienceSources"));
var profiles = WantedCombatProfiles.Load(Path.Combine(root, "config/wanted-combat-v1.json"));
string temporary = Path.Combine(Path.GetTempPath(), "wanted-experience-import-" + Guid.NewGuid().ToString("N"));
Directory.CreateDirectory(temporary);
if (!OperatingSystem.IsWindows()) File.SetUnixFileMode(temporary, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
int assertions = 0, nextFixture = 0;
byte[] baseline;
void Check(bool condition, string label) { assertions++; if (!condition) throw new Exception("wanted_experience_import:" + label); }
void Throws<T>(Action action, string label, string? code = null) where T : Exception
{
    assertions++;
    try { action(); }
    catch (T exception) { if (code is null || exception.Message == code) return; throw new Exception(label + ":unexpected_code:" + exception.Message, exception); }
    throw new Exception("wanted_experience_import_missing_rejection:" + label);
}
byte[] Bytes(OnlineState state) => JsonSerializer.SerializeToUtf8Bytes(state, BusinessStore.Json);
T Clone<T>(T input) => JsonSerializer.Deserialize<T>(JsonSerializer.SerializeToUtf8Bytes(input, BusinessStore.Json), BusinessStore.Json)!;
KnownExperiencePolicy Policy() => new()
{
    Version = 1, ProvenanceKind = "new-test-fixture", Observation = "Explicit isolated configured global cap observation",
    ConfiguredGlobalCap = 0, CatalogSha256 = ExperienceAuthority.PinnedCatalogSha256
};
KnownExperienceFacts Facts() => new()
{
    Selector = 0, Predicate5 = false, Predicate6 = false, Observation = "Explicit ordinary selector and both predicate observations; not derived from HP",
    ProvenanceKind = "new-test-fixture"
};
ImportedWantedExperiencePlayer Player(uint id = 1, long revision = 1) => new()
{ CharacterId = id, CharacterGeneration = 1, ExpectedCombatRevision = revision, Facts = Facts() };
TrustedWantedExperienceImport Input(params ImportedWantedExperiencePlayer[] entries) => new()
{ Version = 1, Policy = Policy(), Players = entries.Length == 0 ? [Player()] : entries.ToList() };
LocalAccount Account(string username) => new()
{
    Username = username, Salt = Convert.ToBase64String(RandomNumberGenerator.GetBytes(16)),
    PasswordHash = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32)), Iterations = PasswordCredentials.Iterations
};
BusinessStore Open(out string path)
{
    path = Path.Combine(temporary, "case-" + nextFixture++);
    Directory.CreateDirectory(path); File.WriteAllBytes(Path.Combine(path, "business-world.json"), baseline);
    return new(path);
}
void AtomicRejection(BusinessStore store, string path, TrustedWantedExperienceImport input, string label, string? code = null)
{
    byte[] memory = Bytes(store.State), disk = File.ReadAllBytes(Path.Combine(path, "business-world.json"));
    Throws<InvalidDataException>(() => store.ImportWantedExperience(input, catalog), label, code);
    Check(memory.SequenceEqual(Bytes(store.State)), label + "_memory_unchanged");
    Check(disk.SequenceEqual(File.ReadAllBytes(Path.Combine(path, "business-world.json"))), label + "_disk_unchanged");
}
void OnlyExperienceAuthorityChanged(byte[] before, byte[] after, params uint[] ids)
{
    var old = JsonNode.Parse(before)!.AsObject(); var next = JsonNode.Parse(after)!.AsObject();
    next["WantedCombat"]!.AsObject().Remove("ExperiencePolicy");
    foreach (uint id in ids)
    {
        var oldPlayer = old["WantedCombat"]!["Players"]![id.ToString()]!;
        var nextPlayer = next["WantedCombat"]!["Players"]![id.ToString()]!.AsObject();
        nextPlayer.Remove("ExperienceFacts");
        nextPlayer["NextLevelExperience"] = oldPlayer["NextLevelExperience"]!.DeepClone();
        nextPlayer["Revision"] = oldPlayer["Revision"]!.DeepClone();
    }
    Check(JsonNode.DeepEquals(old, next), "only_policy_facts_derived_threshold_and_combat_revision_change");
}

try
{
    using (var seed = new BusinessStore(Path.Combine(temporary, "seed")))
    {
        string first = "fixture" + Convert.ToHexString(RandomNumberGenerator.GetBytes(8)).ToLowerInvariant();
        string second = "fixture" + Convert.ToHexString(RandomNumberGenerator.GetBytes(8)).ToLowerInvariant();
        seed.State.Accounts.Add(first, Account(first)); seed.State.Accounts.Add(second, Account(second)); seed.Save();
        seed.Import(FixtureData.Characters(first, second));
        seed.ImportWantedLifecycle(FixtureData.Profiles(), Path.Combine(root, "server-business/Online/WantedQuest"));
        seed.ImportWantedCombat(FixtureData.Combat(profiles, ordinaryPlayer: true), profiles);
        baseline = File.ReadAllBytes(Path.Combine(temporary, "seed/business-world.json"));
    }
    Check(!System.Text.Encoding.UTF8.GetString(baseline).Contains("ExperiencePolicy", StringComparison.Ordinal) &&
          !System.Text.Encoding.UTF8.GetString(baseline).Contains("ExperienceFacts", StringComparison.Ordinal), "legacy_serialization_omits_new_null_fields");
    var policy = Policy(); var facts = Facts();
    Check((policy with { ConfiguredGlobalCap = 99 }).ConfiguredGlobalCap == 99 && policy.ConfiguredGlobalCap == 0, "policy_record_copy_isolated");
    Check((facts with { Predicate5 = true }).Predicate5 && !facts.Predicate5, "facts_record_copy_isolated");
    foreach (int cap in new[] { int.MinValue, -1, 0, 1, 99, int.MaxValue }) (policy with { ConfiguredGlobalCap = cap }).Validate(catalog);
    Check(catalog.Threshold(87) == 477_764_379 && catalog.StorageCap == 2_000_000_000, "pinned_original_threshold_and_storage_cap");

    // JsonRequired rejects absent false/zero facts and every other required field.
    var serialized = JsonSerializer.SerializeToNode(Input(), BusinessStore.Json)!.AsObject();
    foreach (string path in new[] { "", "Policy", "Players/0", "Players/0/Facts" })
    {
        JsonObject At(JsonObject document) => path switch
        { "" => document, "Policy" => document["Policy"]!.AsObject(), "Players/0" => document["Players"]![0]!.AsObject(), _ => document["Players"]![0]!["Facts"]!.AsObject() };
        foreach (string key in At(serialized).Select(pair => pair.Key).ToArray())
        {
            var changed = serialized.DeepClone().AsObject(); At(changed).Remove(key);
            Throws<JsonException>(() => JsonSerializer.Deserialize<TrustedWantedExperienceImport>(changed, BusinessStore.Json), "missing_required_" + path + "/" + key);
        }
        var unknown = serialized.DeepClone().AsObject(); At(unknown)["UnknownAuthority"] = true;
        Throws<JsonException>(() => JsonSerializer.Deserialize<TrustedWantedExperienceImport>(unknown, BusinessStore.Json), "unknown_member_" + path);
    }
    foreach (var invalid in new[]
    {
        Input() with { Version = 2 }, Input() with { Policy = null! }, Input() with { Players = null! }, Input() with { Players = [] },
        Input() with { Policy = policy with { Version = 0 } }, Input() with { Policy = policy with { CatalogSha256 = new string('0', 64) } },
        Input() with { Policy = policy with { ProvenanceKind = "inferred-from-HP" } }, Input() with { Policy = policy with { Observation = "" } },
        Input() with { Policy = policy with { Observation = new string('x', 513) } }, Input() with { Policy = policy with { Observation = "unknown\ncap" } },
        Input(Player() with { Facts = null! }), Input(Player() with { Facts = facts with { Selector = 1 } }),
        Input(Player() with { Facts = facts with { Observation = " " } }), Input(Player() with { Facts = facts with { ProvenanceKind = "unknown" } }),
        Input(Player() with { CharacterId = 3 }), Input(Player() with { CharacterGeneration = 2 }),
        Input(Player() with { ExpectedCombatRevision = 0 }), Input(Player() with { ExpectedCombatRevision = 2 }),
        Input(Player(), Player()), Input(Player(), Player(2) with { Facts = facts with { Selector = -1 } }),
        Input() with { Players = [null!] }, Input() with { Players = Enumerable.Repeat(Player(), 101).ToList() }
    })
    {
        using var store = Open(out string path); AtomicRejection(store, path, invalid, "strict_or_batch_import");
    }
    foreach (var mutation in new Action<OnlineState>[]
    {
        state => state.Gameplay.Actors.Remove(1), state => state.Characters.Remove(1),
        state => state.WantedCombat!.Players.Remove(1), state => state.Accounts.Remove(state.Characters[1].Account),
        state => state.Gameplay.Actors[1].Id = 2,
        state => state.Gameplay.Actors[1].Generation++, state => state.WantedCombat!.Players[1].CharacterGeneration++,
        state => state.WantedCombat!.Players[1].Revision = long.MaxValue,
        state => state.Gameplay.Actors[1].Level = 100, state => state.Gameplay.Actors[1].Level = 0,
        state => state.WantedCombat!.Players[1].ObservedLevel = 85,
        state => state.WantedCombat!.Players[1].Experience = -1, state => state.WantedCombat!.Players[1].Experience = 2_000_000_001
    })
    {
        using var store = Open(out string path); mutation(store.State); AtomicRejection(store, path, Input(), "actual_actor_domain_required");
    }
    {
        using var store = Open(out string path); store.State.WantedCombat!.Players[1].Revision = long.MaxValue;
        AtomicRejection(store, path, Input(Player(revision: long.MaxValue)), "combat_revision_exhaustion_rejected_before_increment", "wanted_experience_import_actor_or_revision");
    }
    {
        using var store = Open(out string path); store.State.WantedCombat = null;
        AtomicRejection(store, path, Input(), "unknown_combat_world_is_not_created", "wanted_experience_combat_unknown");
    }
    foreach (var mutation in new Action<OnlineState>[]
    {
        state => state.WantedLifecycles[1].RecoveryBlocked = true,
        state => state.WantedLifecycles[1].RecoveryRequired = true,
        state => state.WantedLifecycles[1].PendingEntry = "OnDeath",
        state => state.WantedLifecycles[1].PendingEffect = "ModifyExp",
        state => state.WantedLifecycles[1].Stage = "interrupted",
        state => state.WantedLifecycles[1].Stage = "accepting",
        state => state.WantedLifecycles[1].PreActiveFailure = new(),
        state => state.Wanted[1] = new() { PendingEntry = "Killer_Fight" },
        state => state.WantedTurnIns[1] = new() { PendingEffect = "Earn" }
    })
    {
        using var store = Open(out string path); mutation(store.State);
        AtomicRejection(store, path, Input(), "interrupted_source_blocks_import", "wanted_experience_import_source_pending");
    }
    foreach (string deathState in new[] { "pending", "dispatching", "failed" })
    {
        using var store = Open(out string path);
        store.State.WantedCombat!.Entities[1] = new() { OwnerCharacterId = 1, Death = new() { State = deathState } };
        AtomicRejection(store, path, Input(), "unfinished_death_blocks_import", "wanted_experience_import_source_pending");
    }
    foreach (long experience in new[] { 0L, 477_764_379L, 1_999_999_999L, 2_000_000_000L })
    {
        string path;
        using (var store = Open(out path))
        {
            var player = store.State.WantedCombat!.Players[1]; player.Experience = experience; player.NextLevelExperience = 2_000_000_001;
            player.Hp = 0; player.Status = "downed"; store.Save();
            byte[] before = Bytes(store.State);
            var input = Input(Player() with { Facts = facts with { Predicate5 = true, Predicate6 = true } });
            Check(store.ImportWantedExperience(input, catalog).SequenceEqual(new uint[] { 1 }), "only_requested_player_imported");
            player = store.State.WantedCombat!.Players[1];
            Check(player.Experience == experience && player.NextLevelExperience == 477_764_379 && player.ObservedLevel == 86 &&
                  player.Revision == 2 && player.Hp == 0 && player.Status == "downed" && player.ExperienceFacts == input.Players[0].Facts,
                  "source_authority_preserves_existing_effects_and_explicit_predicates");
            Check(store.State.WantedCombat.Players[2].ExperienceFacts is null && store.State.WantedCombat.Players[2].NextLevelExperience == 10_000_000,
                  "other_player_remains_legacy");
            OnlyExperienceAuthorityChanged(before, Bytes(store.State), 1);
            AtomicRejection(store, path, Input(Player(revision: 2)), "facts_cannot_be_replaced", "wanted_experience_facts_already_established");
            AtomicRejection(store, path, Input(Player(2)) with { Policy = policy with { ConfiguredGlobalCap = 99 } },
                "established_global_cap_cannot_change", "wanted_experience_policy_already_established");
            AtomicRejection(store, path, Input(Player(2)) with { Policy = policy with { Observation = "Different provenance observation" } },
                "policy_must_match_every_field", "wanted_experience_policy_already_established");
            Check(store.ImportWantedExperience(Input(Player(2)), catalog).SequenceEqual(new uint[] { 2 }), "matching_global_policy_adds_other_known_player");
        }
        using var reloaded = new BusinessStore(path);
        Check(reloaded.State.WantedCombat!.ExperiencePolicy == policy && reloaded.State.WantedCombat.Players[1].Experience == experience &&
              reloaded.State.WantedCombat.Players[2].ExperienceFacts == facts, "authority_and_accumulated_exp_survive_restart");
        WantedWorldService.Validate(reloaded.State.WantedCombat, reloaded.State, profiles, catalog);
    }
    {
        using var store = Open(out string path);
        Throws<IOException>(() => { using var other = new BusinessStore(path); }, "same_store_exclusive_lease");
        byte[] memory = Bytes(store.State), disk = File.ReadAllBytes(Path.Combine(path, "business-world.json"));
        store.BeforeReplace = () => throw new IOException("injected_atomic_replace_failure");
        Throws<IOException>(() => store.ImportWantedExperience(Input(Player(), Player(2)), catalog), "atomic_replace_failure");
        Check(memory.SequenceEqual(Bytes(store.State)) && disk.SequenceEqual(File.ReadAllBytes(Path.Combine(path, "business-world.json"))),
            "failed_replace_preserves_whole_memory_and_disk");
        Check(!Directory.EnumerateFiles(path, "*.tmp").Any(), "failed_replace_removes_temporary_file");
        store.BeforeReplace = null;
        Check(store.ImportWantedExperience(Input(Player(), Player(2)), catalog).Count == 2, "same_batch_retry_after_io_failure_commits_once");
    }
    foreach (int level in new[] { 1, 99 })
    {
        using var store = Open(out string path);
        store.State.Gameplay.Actors[1].Level = level; store.State.WantedCombat!.Players[1].ObservedLevel = level; store.Save();
        store.ImportWantedExperience(Input(), catalog);
        Check(store.State.Gameplay.Actors[1].Level == level && store.State.WantedCombat.Players[1].NextLevelExperience == catalog.Threshold(level + 1),
            "level_boundary_uses_next_row_without_level_change_" + level);
        if (level == 99) Check(store.State.WantedCombat.Players[1].NextLevelExperience == catalog.StorageCap, "row100_is_storage_cap_not_level100_permission");
    }
    {
        using var store = Open(out string path);
        // Synthetic capacity fixture, not claimed to be a completed source flow.
        for (uint id = 3; id <= 130; id++) store.State.WantedLifecycles[id] = new() { Tasks = new() { [1100] = 1 } };
        Check(!OnlineSnapshotCapacity.CanAdmit(store.State, 0), "existing_source_reservations_exhaust_shared_room");
        AtomicRejection(store, path, Input(), "import_honors_shared_reserved_snapshot_budget", "online_snapshot_budget");
    }
    {
        using var store = Open(out string path);
        var state = store.State; var world = state.WantedCombat!;
        for (uint id = 3; id <= 250; id++)
        {
            string account = "budget" + ((id - 3) / 4);
            if (!state.Accounts.ContainsKey(account)) state.Accounts.Add(account, Account(account));
            state.Characters[id] = state.Characters[1] with { Id = id, Account = account, Name = "Budget" + id };
            var actor = Clone(state.Gameplay.Actors[1]); actor.Id = id; state.Gameplay.Actors[id] = actor;
            var player = Clone(world.Players[1]); player.CharacterId = id; world.Players[id] = player;
        }
        state.NextCharacterId = 251;
        WantedCombatEventView Event(long sequence, int textLength) => new(sequence, "source", 0, 0, "system", "system", false, 0, 0, 0, new string('x', textLength));
        foreach (var player in world.Players.Values)
        {
            player.Events = Enumerable.Range(1, 10).Select(index => Event(index, 1000)).ToList(); player.NextEventSequence = 11;
        }
        int WorldBytes() => JsonSerializer.SerializeToUtf8Bytes(world, BusinessStore.Json).Length;
        int targetBytes = WantedWorldService.MaximumBytes - 64;
        Check(WorldBytes() > targetBytes, "capacity_fixture_starts_above_world_limit");
        var owners = world.Players.Values.Reverse().ToArray(); int cursor = 0;
        while (WorldBytes() > targetBytes)
        {
            var player = owners[cursor];
            player.Events.RemoveAt(player.Events.Count - 1); player.NextEventSequence--;
            if (player.Events.Count == 0) cursor++;
        }
        int gap = targetBytes - WorldBytes();
        var padding = owners.First(player => player.Events.Count > 0);
        if (gap > 0)
        {
            padding.Events.Add(Event(padding.NextEventSequence++, 1));
            int remaining = targetBytes - WorldBytes();
            if (remaining >= 0) padding.Events[^1] = Event(padding.NextEventSequence - 1, 1 + remaining);
            else
            {
                padding.Events.RemoveAt(padding.Events.Count - 1); padding.NextEventSequence--;
                padding.Events[^1] = Event(padding.NextEventSequence - 1, padding.Events[^1].Text.Length + gap);
            }
        }
        Check(WorldBytes() == targetBytes, "valid_snapshot_is_64_bytes_below_world_limit");
        store.Save();
        AtomicRejection(store, path, Input(), "import_honors_exact_world_section_capacity", "wanted_combat_store_budget_or_duplicate_encounter");
    }
    Console.WriteLine(JsonSerializer.Serialize(new
    {
        success = true, assertions, catalogSha256 = catalog.Sha256,
        scope = "Explicit immutable known facts and stop-only whole-store import; actual owner/generation/revision, missing/unknown/duplicate rejection, interrupted-source guards, shared capacity, exclusive lease and failed-replace atomicity. No source death execution or native GS claim."
    }, new JsonSerializerOptions { WriteIndented = true }));
}
finally { if (Directory.Exists(temporary)) Directory.Delete(temporary, true); }

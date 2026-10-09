using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.Shared;

internal sealed partial class StarterTownSuite
{
    private const string FixtureExportEnvironment = "JX2_HEADGEAR_EARNED_FIXTURE_DIR";
    private string? fixtureExport;
    private bool ContinueAfterFixtureExport=>fixtureExport is not null&&Environment.GetEnvironmentVariable("JX2_HEADGEAR_EARNED_FIXTURE_CONTINUE_TESTS")=="1";
    private const UnixFileMode PrivateDirectoryMode = UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute;
    private const UnixFileMode PrivateFileMode = UnixFileMode.UserRead | UnixFileMode.UserWrite;

    private void PrepareFixtureExport()
    {
        string? requested = Environment.GetEnvironmentVariable(FixtureExportEnvironment);
        if (string.IsNullOrEmpty(requested)) return;
        // This is intentionally a disposable test-only Unix export, never a path
        // into the checkout, a historical save, or a production resume interface.
        if (OperatingSystem.IsWindows() || !Path.IsPathFullyQualified(requested))
            throw new InvalidOperationException("earned_fixture_requires_private_tmp_directory");
        string path = Path.TrimEndingDirectorySeparator(Path.GetFullPath(requested));
        if (Path.GetDirectoryName(path) != "/tmp" || new DirectoryInfo("/tmp").LinkTarget is not null ||
            new DirectoryInfo(path).LinkTarget is not null || File.Exists(path))
            throw new InvalidOperationException("earned_fixture_requires_direct_nonsymlink_tmp_directory");
        if (report == path || report.StartsWith(path + Path.DirectorySeparatorChar, StringComparison.Ordinal) ||
            path.StartsWith(report + Path.DirectorySeparatorChar, StringComparison.Ordinal))
            throw new InvalidOperationException("earned_fixture_report_must_be_separate");
        if (!Directory.Exists(path)) Directory.CreateDirectory(path, PrivateDirectoryMode);
        if (new DirectoryInfo(path).LinkTarget is not null || File.GetUnixFileMode(path) != PrivateDirectoryMode ||
            Directory.EnumerateFileSystemEntries(path).Any())
            throw new InvalidOperationException("earned_fixture_requires_empty_mode0700_directory");
        fixtureExport = path;
    }

    private async Task VerifyFixtureReady(TrainingHostFixture fixture, TrainingHostWire client)
    {
        var movement = await TrainingHostFixture.State(client);
        var crafting = (await client.Call(OrdinaryCraftingOp.StateRequest, new EmptyRequest())).Json<OrdinaryCraftingReply>().State;
        var growth = (await client.Call(OrdinaryGrowthOp.StateRequest, new EmptyRequest())).Json<OrdinaryGrowthReply>().State;
        Check(movement is { Moving: false, Saved: true }, "earned fixture has stopped saved movement");
        Check(crafting is { Pending: null, LastReceipt.Status: "completed" }, "earned fixture craft timer terminal");
        Check(growth is { PendingTimer: false } && (growth.Level == 10 && growth.Experience == 358 && growth.Potential == 28 || growth.Level == 1 && growth.Experience == 2930 && growth.Potential == 0), "earned fixture growth timer terminal for actual gender journey");
    }

    private void ExportEarnedFixture(string gender, string save, AuthRequest credentials, uint character, long clock)
    {
        if (OperatingSystem.IsWindows()) throw new PlatformNotSupportedException("earned_fixture_unix_only");
        // Called only after the final cold-verification host has been disposed.
        // Take the same exclusive lease to prove that there is no live writer.
        using var lease = new FileStream(Path.Combine(save, "business-world.lock"), FileMode.Open, FileAccess.ReadWrite, FileShare.None);
        byte[] committed = File.ReadAllBytes(Path.Combine(save, "business-world.json"));
        var state = JsonSerializer.Deserialize<OnlineState>(committed, BusinessStore.Json) ?? throw new InvalidDataException("earned_fixture_empty_save");
        BusinessStore.Validate(state);
        var player = state.AdventurePlayers[character];
        var actor = state.Gameplay.Actors[character];
        Check(state.Accounts.Count == 1 && state.Characters.Count == 1 && state.Characters[character].Account == credentials.Username &&
            state.Characters[character].ProvenanceKind == Jianxia2.BusinessHost.Adventure.AdventureInitialPolicy.ProvenanceKind,
            "earned fixture exact fresh account and normal character");
        Check(player.OrdinaryStorage?.Receipts.Count is null or 0 && (player.Inventory.StorageSlots?.All(id => id == 0) ?? true),
            "earned fixture exported before any storage transfer");
        Check(player.OrdinaryCrafting!.Receipts.Count == 1 && player.OrdinaryCrafting.Receipts.Single().Status == "completed" &&
            (player.OrdinaryGrowth?.Receipts.Count ?? 0) == (gender == "male" ? 9 : 0) && (player.OrdinaryGrowth?.Receipts.All(r => r.Timer.Completed) ?? true),
            "earned fixture only actual282 consumed craft and actual gender upgrades");
        long bagId = player.NoviceHunting!.Completions[281].GrantedItem;
        Check(player.HeadgearUse is null && player.Inventory.BagSlots.Contains(bagId) &&
            Jianxia2.BusinessHost.NoviceHunting.NovicePolicy.IsHeadgear(player.Inventory.Items[bagId]),
            "earned fixture contains exact unconsumed281 reward before UI");
        string output = Path.Combine(fixtureExport!, gender);
        string destinationSave = Path.Combine(output, "save");
        Directory.CreateDirectory(output, PrivateDirectoryMode);
        Directory.CreateDirectory(destinationSave, PrivateDirectoryMode);
        WritePrivate(Path.Combine(destinationSave, "business-world.json"), committed);
        string digest = Convert.ToHexString(SHA256.HashData(committed)).ToLowerInvariant();
        Check(File.ReadAllBytes(Path.Combine(destinationSave, "business-world.json")).SequenceEqual(committed),
            "earned fixture committed bytes copied without editing");
        WritePrivate(Path.Combine(output, "auth.json"), JsonSerializer.SerializeToUtf8Bytes(new
        { username = credentials.Username, password = credentials.Password, characterId = character, gender },
            new JsonSerializerOptions { WriteIndented = true }));
        // The manifest is written last as the completed-export marker. The
        // adjacent auth file is private; never log or copy it into reports.
        var manifest = new
        {
            schema = "headgear-earned-fixture-v1",
            exportedAtUtc = DateTimeOffset.UtcNow,
            gender,
            characterId = character,
            authRelativePath = "auth.json",
            earnedHeadgear = new { bagId, bagCell = player.Inventory.BagSlots.IndexOf(bagId), nextInstanceId = player.Inventory.NextInstanceId,
                task281 = player.NoviceHunting.Completions[281], item = player.Inventory.Items[bagId], headgearDomainAbsent = player.HeadgearUse is null },
            save = new { relativePath = "save/business-world.json", sha256 = digest, byteLength = committed.Length },
            clock = new { epochUtc = DateTimeOffset.UnixEpoch, timestampTicks = clock, timestampFrequency = TimeSpan.TicksPerSecond,
                utcOffsetTicks = 0L, utcNow = DateTimeOffset.UnixEpoch.AddTicks(clock) },
            ready = new { coldLoginVerified = true, hostDisposed = true, movementStopped = true, craftPending = false, growthPending = false,
                level = actor.Level, experience = player.Experience, potential = actor.Potential, copper = actor.Economy!.Cash,
                storageReceiptCount = player.OrdinaryStorage?.Receipts.Count ?? 0, storageEnabledDuringJourney = gender != "female",
                resumeStorageEnabled = true },
            authority = "Fresh actual TCP registration/create/select, earned261-282, actual rabbit deaths/tail pickup/consumption, receipt-backed282 craft, gender-specific manual upgrades; exact same committed save cold-verified before export. No seed/import or historical user save.",
            fidelity = new { originalGsExecuted = false, originalStoryLuaExecuted = false, pinnedGrowthLuaExecuted = true }
        };
        WritePrivate(Path.Combine(output, "fixture.json"), JsonSerializer.SerializeToUtf8Bytes(manifest, new JsonSerializerOptions { WriteIndented = true }));
        Console.WriteLine("PASS " + gender + " fresh earned fixture exported privately before storage stress");
    }

    private static void WritePrivate(string path, byte[] bytes)
    {
        if (OperatingSystem.IsWindows()) throw new PlatformNotSupportedException("earned_fixture_unix_only");
        using var stream = new FileStream(path, new FileStreamOptions { Mode = FileMode.CreateNew, Access = FileAccess.Write,
            Share = FileShare.None, UnixCreateMode = PrivateFileMode });
        stream.Write(bytes);
        stream.Flush(true);
        if (File.GetUnixFileMode(path) != PrivateFileMode) throw new InvalidOperationException("earned_fixture_private_file_mode_required");
    }

    private void WriteFixtureExportReport()
    {
        File.WriteAllText(Path.Combine(report, "report.json"), JsonSerializer.Serialize(new
        {
            passed = true, reconstruction = true, mode = "fresh-earned-fixture-export", assertions, movements, movementTicks, committedHits, committedDeaths,
            genders = args.Length == 4 ? new[] { args[3] } : new[] { "male", "female" },
            authority = "Fresh real TCP ordinary261-282 and gender-specific manual upgrades, cold login verified, host disposed, exact committed bytes exported privately before storage stress",
            storageTests = false, storageTransfers, coldStorageReplays, fixtureSchema = "headgear-earned-fixture-v1",
            originalGsExecuted = false, originalStoryLuaExecuted = false, pinnedGrowthLuaExecuted = true, godotExecuted = false, globalGameClaim = false
        }, new JsonSerializerOptions { WriteIndented = true }));
        Console.WriteLine($"PASS reconstructed OrdinaryStorageHost earned fixture export {assertions} assertions; storage stress intentionally not run");
    }
}

using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.OrdinaryGrowth;
using Jianxia2.BusinessHost.Quest283Transactions;
using Jianxia2.Shared;

internal sealed partial class StarterTownSuite
{
    private const UnixFileMode PrivateDirectoryMode = UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute;
    private const UnixFileMode PrivateFileMode = UnixFileMode.UserRead | UnixFileMode.UserWrite;
    private string fixtureExport = "";

    private void PreparePrivateExport()
    {
        if (OperatingSystem.IsWindows() || !Path.IsPathFullyQualified(args[3]))
            throw new InvalidOperationException("private_export_requires_absolute_unix_tmp_path");
        fixtureExport = Path.TrimEndingDirectorySeparator(Path.GetFullPath(args[3]));
        if (Path.GetDirectoryName(fixtureExport) != "/tmp" || new DirectoryInfo("/tmp").LinkTarget is not null ||
            new DirectoryInfo(fixtureExport).LinkTarget is not null || File.Exists(fixtureExport))
            throw new InvalidOperationException("private_export_requires_direct_nonsymlink_tmp_directory");
        if (report == fixtureExport || report.StartsWith(fixtureExport + "/", StringComparison.Ordinal) ||
            fixtureExport.StartsWith(report + "/", StringComparison.Ordinal))
            throw new InvalidOperationException("private_export_and_report_must_be_separate");
        if (!Directory.Exists(fixtureExport)) Directory.CreateDirectory(fixtureExport, PrivateDirectoryMode);
        if (File.GetUnixFileMode(fixtureExport) != PrivateDirectoryMode || Directory.EnumerateFileSystemEntries(fixtureExport).Any())
            throw new InvalidOperationException("private_export_requires_empty0700_directory");
    }

    private async Task ExportCheckpoint(TrainingHostFixture f, TrainingHostWire c, AuthRequest auth, uint id, string label)
    {
        if (OperatingSystem.IsWindows()) throw new PlatformNotSupportedException("private_fixture_unix_only");
        await Settle(f, c);
        var movement = await TrainingHostFixture.State(c);
        var active = await Combat(c);
        Check(movement is { Moving: false, Saved: true } && active.PendingCastId == "", "checkpoint stable stopped actor");
        BusinessStore.Validate(f.Host.Store.State);
        byte[] bytes = File.ReadAllBytes(f.StoreFile);
        string fingerprint = Quest283Admission.Fingerprint(f.Host.Store.State);
        long ticks = f.Clock.GetTimestamp(), now = f.Clock.GetUtcNow().ToUnixTimeMilliseconds();
        string outRoot = Path.Combine(fixtureExport, label), save = Path.Combine(outRoot, "save");
        Directory.CreateDirectory(outRoot, PrivateDirectoryMode);
        Directory.CreateDirectory(save, PrivateDirectoryMode);
        string destination = Path.Combine(save, "business-world.json");
        WritePrivate(destination, bytes);
        int level, alive, skillDeaths, gas, receiptCount;
        long experience;
        using (var cold = new BusinessStore(save))
        {
            Check(Quest283Admission.Fingerprint(cold.State) == fingerprint, "cold full BusinessStore exactly matches durable live graph");
            var p = cold.State.AdventurePlayers[id]; var a = cold.State.Gameplay.Actors[id];
            var owner = cold.State.ActiveSkills[id];
            Check(cold.State.Accounts.Count == 1 && cold.State.Characters.Count == 1 && cold.State.Characters[id].Account == auth.Username,
                "one actual authenticated ordinary owner");
            Check(owner.OrdinaryTraining is not null && owner.SecondLesson is not null && owner.Learned.Keys.Order().SequenceEqual(new[] { 35, 36 }), "two genuine lesson histories");
            var n = p.NoviceHunting!;
            alive = n.Rabbits.Count(r => r.Hp > 0);
            skillDeaths = n.Combat?.Receipts.Count(r => r.Source is not null && r.Death is not null && r.HpAfter == 0)??0;
            gas = p.CombatResources!.Gas;
            Check((BasicOnly?n.Version==1&&n.Combat is null:n.Version==2) && alive == 5 && n.Rabbits.Count(r => r.PickupRevision > 0) == 5 && (BasicOnly?skillDeaths==0:skillDeaths>=1) && gas >= ReservedGas,
                "real LiveRabbit graph with skill death, five survivors and reserved gas");
            Check(n.Completions[282].Consumed.Count == 1 && p.OrdinaryCrafting!.Receipts.Count == 1 &&
                p.OrdinaryCrafting.Receipts.Single() is { Status: "completed" } receipt && receipt.ItemInstanceId == n.Completions[282].Consumed.Single().InstanceId,
                "actual282 consumes actual completed craft");
            level = a.Level; experience = p.Experience; receiptCount = p.OrdinaryGrowth?.Receipts.Count ?? 0;
            Check(receiptCount == level - 1 && (p.OrdinaryGrowth?.Receipts.All(r => r.Timer.Completed) ?? level == 1), "only real completed growth history");
            Check(experience == 2920 - Enumerable.Range(2, level - 1).Sum(l => OrdinaryGrowthPolicy.Costs[l]), "exact five-death earned EXP");
            Check(p.Sect == 0 && p.OrdinaryProgression is null && p.Tasks[3017] == 7 && p.Tasks[3359] == 20, "pre283 unmodified progression");
            var prepared = Quest283Admission.PrepareAccept(cold, id, new Quest283Request("fixture-read-only-283", a.Generation, a.Revision, p.Revision), now);
            Check(prepared.Ready, "read-only283 admission:" + prepared.Code);
            prepared.Prepared!.RequireUnchanged(cold);
            Check(Quest283Admission.Fingerprint(cold.State) == fingerprint, "read-only283 preparation leaves whole graph unchanged");
        }
        Check(File.ReadAllBytes(destination).SequenceEqual(bytes), "cold validation did not rewrite checkpoint");

        // Cold authenticated host verification uses a disposable exact clone,
        // leaving the exported file's committed bytes and provenance unchanged.
        string verifySave = Path.Combine(temporary, "verify-" + label);
        Directory.CreateDirectory(verifySave, PrivateDirectoryMode);
        WritePrivate(Path.Combine(verifySave, "business-world.json"), bytes);
        await using (var coldHost = new TrainingHostFixture(root, maps, verifySave, initialClockTicks: ticks))
        {
            await coldHost.Host.StartAsync(); await using var wire = await coldHost.Login(auth);
            await TrainingHostFixture.Select(wire, id);
            var story = await StoryState(wire); var hunt = await Hunting(wire); var combat = await Combat(wire);
            Check(story.State!.Level == level && story.State.Experience == experience &&
                story.State.Tasks.Where(t => t.TaskId <= 282).All(t => t.Completed), "cold authenticated real282 chain");
            Check(hunt.Targets.Count(t => t.Hp > 0) == alive && combat.Gas == gas && combat.PendingCastId == "", "cold live combat survivor/resource retention");
            BusinessStore.Validate(coldHost.Host.Store.State);
        }
        Check(File.ReadAllBytes(destination).SequenceEqual(bytes) && Quest283Admission.Fingerprint(f.Host.Store.State) == fingerprint,
            "cold-login probe changes neither live generator nor exported durable input");

        WritePrivate(Path.Combine(outRoot, "auth.json"), JsonSerializer.SerializeToUtf8Bytes(new
        { username = auth.Username, password = auth.Password, characterId = id, gender = "male" }));
        string sha = Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
        var manifest = new
        {
            schema = "quest283-live-earned-fixture-v1", label, characterId = id, gender = "male",
            authRelativePath = "auth.json", save = new { relativePath = "save/business-world.json", sha256 = sha, byteLength = bytes.Length },
            clock = new { timestampTicks = ticks, timestampFrequency = TimeSpan.TicksPerSecond, utcOffsetTicks = 0L, unixMs = now },
            ready = new { level, experience, growthReceiptCount = receiptCount, aliveRabbits = alive, skillDeathReceipts = skillDeaths,
                gas, learned = new[] { 35, 36 }, actualEarned282 = true, coldLoginVerified = true, copiedExactCommittedBytes = true, pending = false },
            privacy = "Private disposable fixture. Never publish auth, save, source tokens, seed values or this private directory."
        };
        WritePrivate(Path.Combine(outRoot, "fixture.json"), JsonSerializer.SerializeToUtf8Bytes(manifest));
        // A parallel exact-byte layout preserves the older transaction runner's
        // checkpoint naming. This is a copy, never a transformed profile.
        string compat = Path.Combine(fixtureExport, "quest283-checkpoints");
        Directory.CreateDirectory(compat, PrivateDirectoryMode);
        WritePrivate(Path.Combine(compat, label + ".json"), bytes);
        WritePrivate(Path.Combine(compat, label + "-manifest.json"), JsonSerializer.SerializeToUtf8Bytes(new
        {
            schema = "quest283-real-earned-checkpoint-v1", label, characterId = id, unixMs = now, sha256 = sha,
            actualEarned282 = true, level, growthReceiptCount = receiptCount, pending = false,
            liveCombat = true, learned = new[] { 35, 36 }, aliveRabbits = alive, skillDeathReceipts = skillDeaths, gas
        }));
        checkpoints.Add(new { label, level, experience, growthReceipts = receiptCount, aliveRabbits = alive, skillDeathReceipts = skillDeaths,
            gas, coldBusinessStoreVerified = true, coldAuthenticatedHostVerified = true, ready283 = true });
        Console.WriteLine("PASS " + label + "; real35/36 graph; basicOnly="+BasicOnly+"; five live rabbits; private exact-byte export");
    }

    private static void WritePrivate(string path, byte[] bytes)
    {
        if (OperatingSystem.IsWindows()) throw new PlatformNotSupportedException("private_fixture_unix_only");
        using var stream = new FileStream(path, new FileStreamOptions
        { Mode = FileMode.CreateNew, Access = FileAccess.Write, Share = FileShare.None, UnixCreateMode = PrivateFileMode });
        stream.Write(bytes); stream.Flush(true);
        if (File.GetUnixFileMode(path) != PrivateFileMode) throw new InvalidOperationException("private_file_requires0600");
    }
}

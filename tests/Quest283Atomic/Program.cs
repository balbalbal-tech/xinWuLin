using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.OrdinaryGrowth;
using Jianxia2.BusinessHost.OrdinaryProgression;
using Jianxia2.BusinessHost.Quest283Transactions;
using Jianxia2.Shared;

if (args.Length != 3) throw new ArgumentException("usage: Quest283Atomic.Tests ROOT PRIVATE_REAL_CHECKPOINT_DIRECTORY FRESH_REPORT");
new AtomicSuite(Path.GetFullPath(args[0]), Path.GetFullPath(args[1]), Path.GetFullPath(args[2])).Run();

internal sealed class TestClock(long unixMs) : TimeProvider
{
    internal long UnixMs = unixMs;
    internal Action? BeforeRead;
    public override DateTimeOffset GetUtcNow() { BeforeRead?.Invoke(); return DateTimeOffset.FromUnixTimeMilliseconds(UnixMs); }
}
internal sealed class Fixture : IDisposable
{
    internal readonly string DirectoryPath, FilePath;
    internal readonly byte[] Original;
    internal readonly BusinessStore Store;
    internal readonly TestClock Clock;
    internal readonly uint Id;
    internal readonly Quest283Caller Caller;
    internal readonly Quest283Transaction Service;
    internal bool Owner = true, Contact = true, Saved = true;
    internal Action? AuthorityHook, ContactHook;
    internal Fixture(string checkpoints, string label)
    {
        using var manifest = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(checkpoints, label + "-manifest.json")));
        Id = manifest.RootElement.GetProperty("characterId").GetUInt32();
        Clock = new(manifest.RootElement.GetProperty("unixMs").GetInt64());
        Original = File.ReadAllBytes(Path.Combine(checkpoints, label + ".json"));
        string sha = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(Original)).ToLowerInvariant();
        if (sha != manifest.RootElement.GetProperty("sha256").GetString() || !manifest.RootElement.GetProperty("actualEarned282").GetBoolean())
            throw new InvalidDataException("real_checkpoint_manifest_mismatch");
        DirectoryPath = Path.Combine(Path.GetTempPath(), "quest283-atomic-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(DirectoryPath);
        if (!OperatingSystem.IsWindows()) File.SetUnixFileMode(DirectoryPath, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
        FilePath = Path.Combine(DirectoryPath, "business-world.json");
        File.WriteAllBytes(FilePath, Original);
        if (!OperatingSystem.IsWindows()) File.SetUnixFileMode(FilePath, UnixFileMode.UserRead | UnixFileMode.UserWrite);
        Store = new(DirectoryPath);
        Caller = new(Id, 1, Store.State.Characters[Id].Account, 1);
        // Explicit TEST AUTHORITY/CONTACT only. These callbacks do not assert
        // actual玄慈/10007/session reachability or production host integration.
        Service = new(Store, (c, _) => { AuthorityHook?.Invoke(); return Owner && c == Caller ? null : "test_owner_lost"; },
            (_, _) => { ContactHook?.Invoke(); return Contact ? null : "test_contact_lost"; }, () => Saved, Clock);
    }
    internal StoredAdventurePlayer Player => Store.State.AdventurePlayers[Id];
    internal Jianxia2.BusinessScripts.LearningActor Actor => Store.State.Gameplay.Actors[Id];
    internal Quest283Request Request(string id) => new(id, 1, Actor.Revision, Player.Revision);
    internal Quest283Result Apply(Quest283Action action, Quest283Request request) => Service.Apply(Caller, action, request);
    internal string Live => Quest283Admission.Fingerprint(Store.State);
    internal byte[] Disk => File.ReadAllBytes(FilePath);
    public void Dispose() { Store.Dispose(); Directory.Delete(DirectoryPath, true); }
}
internal sealed partial class AtomicSuite(string root, string checkpoints, string report)
{
    private int checks;
    private readonly List<string> scenarios = [];
    private void Check(bool value, string name) { checks++; if (!value) throw new InvalidOperationException("FAIL " + name); }
    private void Scenario(string name, Action action) { action(); scenarios.Add(name); Console.WriteLine("PASS " + name); }
    internal void Run()
    {
        if (File.Exists(report)) throw new InvalidOperationException("fresh_report_required");
        string completeManifest = Path.Combine(Directory.GetParent(checkpoints)!.FullName, "male/fixture.json");
        using (var complete = JsonDocument.Parse(File.ReadAllBytes(completeManifest)))
            Check(complete.RootElement.GetProperty("ready").GetProperty("coldLoginVerified").GetBoolean() &&
                complete.RootElement.GetProperty("ready").GetProperty("hostDisposed").GetBoolean(), "checkpoint-producing full earned journey completed cold verification");
        foreach (string label in new[] { "earned282-level1", "earned-level9", "earned-level10" })
            Scenario(label + "-atomic-replay-cold-tampering", () => Happy(label));
        Scenario("real-growth-pending-denied", Pending);
        foreach (var action in new[] { Quest283Action.Accept, Quest283Action.Finish })
        {
            Scenario(action + "-pre-replace-failure-retry", () => FailBefore(action));
            Scenario(action + "-post-replace-fault-cold-replay", () => FailAfter(action));
        }
        Scenario("authority-contact-reentry-time", Authority);
        Scenario("value-equal-canonical-identity-fences", IdentityFences);
        Scenario("actual-growth-between-accept-finish-and-after-v3", Growth);
        Scenario("legacy-v2-cold-retains-original-domain", Legacy);
        Scenario("explicit-exp-cap-boundary-arrangements", Cap);
        File.WriteAllText(report, JsonSerializer.Serialize(new { passed = true, checks, scenarios,
            realInputs = "exact private fresh TCP earned282 checkpoints L1,L9,L10; no synthetic growth receipts",
            contacts = "explicit test-only owner/contact callbacks; no live283 transport or actual玄慈 contact",
            persistence = "actual BusinessStore full validation/durable replacement/in-place publication/cold read",
            growth = "actual OrdinaryGrowthService and pinned modernLua, direct isolated test tick; not host scheduler proof",
            cap = "separate disclosed rejection/boundary EXP arrangements, not earned balances",
            productionRegistration = false, allHostFaultedReadGate = "SEPARATE_HOST_SUITE_REQUIRED", originalGsExecuted = false, map10007Tested = false }, new JsonSerializerOptions { WriteIndented = true }));
        Console.WriteLine("PASS Quest283 real BusinessStore atomic suite " + checks + " checks");
    }
    private void Happy(string label)
    {
        using var f = new Fixture(checkpoints, label);
        var heldState = f.Store.State; var heldPlayer = f.Player; var heldActor = f.Actor;
        var inventory = f.Player.Inventory; var economy = f.Actor.Economy; var growth = f.Player.OrdinaryGrowth;
        string frozen = JsonSerializer.Serialize(new { f.Player.Inventory, f.Player.Hp, f.Player.MaxHp, f.Actor.Level, f.Actor.Potential, f.Actor.Economy, f.Actor.Skills }, BusinessStore.Json);
        long exp = f.Player.Experience, pr = f.Player.Revision, ar = f.Actor.Revision;
        var accept = f.Request("accept-283");
        Check(f.Apply(Quest283Action.Accept, accept) is { Accepted: true, Saved: true, WasReplay: false }, "accept succeeds");
        Check(f.Player.Revision == pr + 1 && f.Actor.Revision == ar + 1 && f.Player.Experience == exp && f.Player.Sect == 0 &&
            f.Player.Tasks[3359] == 21 && f.Player.Tasks[3017] == 7 && f.Player.Quest283!.MainTaskSlB == 1 &&
            Enumerable.Range(2968, 10).Count(s => f.Player.Tasks[s] == 283) == 1, "single revision, statistic, active task, no premature reward");
        string acceptedLive = f.Live; byte[] acceptedDisk = f.Disk;
        Check(f.Apply(Quest283Action.Accept, accept) is { Accepted: true, WasReplay: true } && f.Live == acceptedLive && f.Disk.SequenceEqual(acceptedDisk), "accept replay zero changes");
        Check(!f.Apply(Quest283Action.Finish, accept).Accepted && f.Live == acceptedLive, "same request different action rejected");
        var finish = f.Request("finish-283");
        Check(f.Apply(Quest283Action.Finish, finish) is { Accepted: true, Saved: true }, "finish whole commit");
        Check(f.Player.Revision == pr + 2 && f.Actor.Revision == ar + 2 && f.Player.Experience == exp + 500 && f.Player.Sect == 1 &&
            f.Player.Route == 0 && f.Player.Quest283!.MainTaskSlB == 1 && f.Player.Tasks[3017] == 15 && f.Player.Tasks[3359] == 21 &&
            Enumerable.Range(2968, 40).All(s => f.Player.Tasks[s] == 0), "251/783 and task bit atomic exactly once without double revision");
        Check(f.Player.OrdinaryProgression is { Version: 3 } m && m.HistoricalReceiptCount == f.Actor.Level - 1 &&
            m.ExpectedActorRevision == finish.ExpectedActorRevision && m.ExpectedPlayerRevision == finish.ExpectedPlayerRevision,
            "v3 references exact one finish transition");
        Check(ReferenceEquals(heldState, f.Store.State) && ReferenceEquals(heldPlayer, f.Player) && ReferenceEquals(heldActor, f.Actor) &&
            ReferenceEquals(inventory, f.Player.Inventory) && ReferenceEquals(economy, f.Actor.Economy) && ReferenceEquals(growth, f.Player.OrdinaryGrowth), "canonical live identities retained");
        Check(frozen == JsonSerializer.Serialize(new { f.Player.Inventory, f.Player.Hp, f.Player.MaxHp, f.Actor.Level, f.Actor.Potential, f.Actor.Economy, f.Actor.Skills }, BusinessStore.Json), "HP/cash/potential/level/inventory/skills unchanged");
        string finishedLive = f.Live; byte[] finishedDisk = f.Disk;
        Check(f.Apply(Quest283Action.Finish, finish) is { Accepted: true, WasReplay: true } && f.Live == finishedLive && f.Disk.SequenceEqual(finishedDisk), "finish same-request replay zero changes");
        Check(!f.Apply(Quest283Action.Finish, f.Request("other-finish")).Accepted, "new request cannot duplicate finish");
        ColdReplay(f, accept, finish, exp + 500);
        void RejectTamper(Action<OnlineState> change, string name)
        {
            var candidate = JsonSerializer.Deserialize<OnlineState>(finishedDisk, BusinessStore.Json)!; change(candidate);
            bool rejected = false; try { BusinessStore.Validate(candidate); } catch (Exception e) when (e is InvalidDataException or JsonException or OverflowException) { rejected = true; }
            Check(rejected, "cold validator rejects " + name);
        }
        RejectTamper(s => s.AdventurePlayers[f.Id].Experience -= 500, "lost500");
        RejectTamper(s => { s.AdventurePlayers[f.Id].Experience -= 500; s.AdventurePlayers[f.Id].Revision++; s.Gameplay.Actors[f.Id].Revision++; }, "lost500 hidden by higher revisions");
        RejectTamper(s => s.AdventurePlayers[f.Id].Quest283!.MainTaskSlB = 2, "duplicate stat969");
        RejectTamper(s => s.AdventurePlayers[f.Id].Sect = 0, "missing faction publish");
        RejectTamper(s => s.AdventurePlayers[f.Id].Tasks[3017] = 7, "missing completion bit");
        RejectTamper(s => s.AdventurePlayers[f.Id].Quest283!.Completion = null, "missing completion receipt");
        RejectTamper(s => s.AdventurePlayers[f.Id].OrdinaryProgression!.HistoricalReceiptCount++, "invented growth count");
        RejectTamper(s => s.AdventurePlayers[f.Id].Quest283!.Acceptance.Sha256 = new string('z', 64), "nonhex receipt hash");
        RejectTamper(s => s.AdventurePlayers[f.Id].Quest283!.Completion!.Data = s.AdventurePlayers[f.Id].Quest283!.Completion!.Data with { ExperienceAfter = exp }, "reward receipt altered without hash");
        RejectTamper(s =>
        {
            var p = s.AdventurePlayers[f.Id]; var r = p.Quest283!.Completion!;
            r.Data = r.Data with { ExperienceBefore = r.Data.ExperienceBefore - 1, ExperienceAfter = r.Data.ExperienceAfter - 1 };
            r.Sha256 = Quest283Policy.ReceiptHash(r.Data); p.Experience--;
        }, "rehashed last receipt still breaks accepted reward chain");
        if (f.Actor.Level == 1)
        {
            Check(f.Player.OrdinaryGrowth is null, "L1 remains null actual history after joining");
            RejectTamper(s => s.Gameplay.Actors[f.Id].Level = 10, "missing current growth cannot be concealed by null domain");
        }
    }
    private void ColdReplay(Fixture f, Quest283Request accept, Quest283Request finish, long expected)
    {
        string path = Path.Combine(f.DirectoryPath, "cold"); Directory.CreateDirectory(path); File.WriteAllBytes(Path.Combine(path, "business-world.json"), f.Disk);
        using var cold = new BusinessStore(path); var s = new Quest283Transaction(cold, (_, _) => null, (_, _) => "no_contact_on_replay", () => true, f.Clock);
        var caller = f.Caller;
        Check(s.Apply(caller, Quest283Action.Accept, accept) is { Accepted: true, WasReplay: true } &&
            s.Apply(caller, Quest283Action.Finish, finish) is { Accepted: true, WasReplay: true }, "actual cold accept/finish replay needs owner but no reward/contact action");
        Check(cold.State.AdventurePlayers[f.Id].Experience == expected && cold.State.AdventurePlayers[f.Id].Sect == 1,
            "cold read complete reward and faction");
    }
    private void Pending()
    {
        using var f = new Fixture(checkpoints, "pending-level9"); string before = f.Live; byte[] disk = f.Disk;
        Check(f.Apply(Quest283Action.Accept, f.Request("pending")) is { Accepted: false, Code: "quest283_growth_timer_pending" }, "actual pending timer rejects");
        Check(f.Live == before && f.Disk.SequenceEqual(disk), "pending rejection preserves complete state");
    }
    private void FailBefore(Quest283Action action)
    {
        using var f = new Fixture(checkpoints, "earned282-level1");
        if (action == Quest283Action.Finish) Check(f.Apply(Quest283Action.Accept, f.Request("accept-before-fault")).Accepted, "setup real acceptance");
        var request = f.Request("pre-replace"); string before = f.Live; byte[] disk = f.Disk;
        f.Store.BeforeReplace = () => throw new IOException("test_pre_replace");
        var rejected = f.Apply(action, request);
        Check(!rejected.Accepted && rejected.Code == "quest283_save_failed" && !f.Service.Faulted && !f.Store.HasPreparedWholeHold, "definite pre-replace failure releases only own hold");
        Check(f.Live == before && f.Disk.SequenceEqual(disk), "pre-replace leaves entire before");
        f.Store.BeforeReplace = null;
        Check(f.Apply(action, request) is { Accepted: true, Saved: true }, "same exact request retries after definite failure");
    }
    private void FailAfter(Quest283Action action)
    {
        using var f = new Fixture(checkpoints, "earned-level9");
        if (action == Quest283Action.Finish) Check(f.Apply(Quest283Action.Accept, f.Request("accept-before-fault")).Accepted, "setup acceptance");
        var request = f.Request("post-replace"); string before = f.Live; byte[] disk = f.Disk; long exp = f.Player.Experience;
        f.Store.AfterWholeTransitionReplace = () => throw new IOException("test_post_replace");
        var failed = f.Apply(action, request);
        Check(!failed.Accepted && failed.Code == "quest283_cold_reload_required" && f.Service.Faulted, "IO after replace latches fault");
        Check(f.Live == before && !f.Disk.SequenceEqual(disk), "unpublished old diagnostic memory, new whole durable bytes");
        Check(f.Apply(action, request) is { Accepted: false, Code: "quest283_cold_reload_required" }, "old service cannot replay against stale memory");
        bool writeDenied = false; try { f.Store.Save(); } catch (InvalidOperationException) { writeDenied = true; }
        Check(writeDenied, "unpublished old store cannot overwrite new durable snapshot");
        string path = Path.Combine(f.DirectoryPath, "cold"); Directory.CreateDirectory(path); File.WriteAllBytes(Path.Combine(path, "business-world.json"), f.Disk);
        using var cold = new BusinessStore(path); var service = new Quest283Transaction(cold, (_, _) => null, (_, _) => null, () => true, f.Clock);
        Check(service.Apply(f.Caller, action, request) is { Accepted: true, Saved: true, WasReplay: true }, "cold recovers exact successful operation as replay");
        var p = cold.State.AdventurePlayers[f.Id];
        Check(p.Experience == exp + (action == Quest283Action.Finish ? 500 : 0) && p.Sect == (action == Quest283Action.Finish ? 1 : 0) &&
            p.Quest283!.MainTaskSlB == 1, "cold complete after, no mixed stat/reward/faction");
    }
    private void Authority()
    {
        using var f = new Fixture(checkpoints, "earned282-level1");
        var request = f.Request("authority"); string before = f.Live; byte[] disk = f.Disk;
        f.Owner = false; Check(f.Apply(Quest283Action.Accept, request).Code == "test_owner_lost", "selected owner denial"); f.Owner = true;
        f.Contact = false; Check(f.Apply(Quest283Action.Accept, request).Code == "test_contact_lost", "trusted contact denial"); f.Contact = true;
        f.Saved = false; Check(f.Apply(Quest283Action.Accept, request).Code == "quest283_other_save_pending", "other-service dirty gate"); f.Saved = true;
        Check(f.Live == before && f.Disk.SequenceEqual(disk), "all authority gate denials unchanged");
        Quest283Result? recursive = null;
        f.AuthorityHook = () => { f.AuthorityHook = null; recursive = f.Apply(Quest283Action.Accept, request); };
        Check(f.Apply(Quest283Action.Accept, request).Accepted && recursive?.Code == "quest283_reentry", "authority callback cannot reenter before lock");
        var finish = f.Request("finish-clock"); recursive = null;
        f.Clock.BeforeRead = () => { f.Clock.BeforeRead = null; recursive = f.Apply(Quest283Action.Finish, finish); };
        Check(f.Apply(Quest283Action.Finish, finish).Accepted && recursive?.Code == "quest283_reentry", "clock callback cannot reenter");
        using var lost = new Fixture(checkpoints, "earned282-level1"); var accept = lost.Request("lost-before-replace"); before = lost.Live; disk = lost.Disk;
        lost.Store.BeforeReplace = () => lost.Contact = false;
        Check(!lost.Apply(Quest283Action.Accept, accept).Accepted && !lost.Service.Faulted && lost.Live == before && lost.Disk.SequenceEqual(disk), "contact recheck immediately before replacement");
        lost.Store.BeforeReplace = null; lost.Contact = true;
        Check(lost.Apply(Quest283Action.Accept, accept).Accepted, "contact-restored same request retry");
        var complete = lost.Request("lost-after-replace"); lost.Store.AfterWholeTransitionReplace = () => lost.Owner = false;
        Check(lost.Apply(Quest283Action.Finish, complete).Code == "quest283_cold_reload_required" && lost.Service.Faulted, "owner lost after replace cold-only recovery");
        using var contactReentry = new Fixture(checkpoints, "earned282-level1"); var contactRequest = contactReentry.Request("contact-reentry");
        recursive = null; contactReentry.ContactHook = () => { contactReentry.ContactHook = null; recursive = contactReentry.Apply(Quest283Action.Accept, contactRequest); };
        Check(contactReentry.Apply(Quest283Action.Accept, contactRequest).Accepted && recursive?.Code == "quest283_reentry", "contact callback cannot reenter");
        using var time = new Fixture(checkpoints, "earned-level10");
        long originalTime = time.Clock.UnixMs; time.Clock.UnixMs = time.Player.OrdinaryGrowth!.Receipts[^1].Timer.CompletedUnixMs - 1;
        Check(time.Apply(Quest283Action.Accept, time.Request("past-time")).Code == "quest283_clock_unsupported", "actual history timer cannot be backdated");
        time.Clock.UnixMs = originalTime; Check(time.Apply(Quest283Action.Accept, time.Request("valid-time")).Accepted, "time restored admission");
        time.Clock.UnixMs--; Check(time.Apply(Quest283Action.Finish, time.Request("finish-in-past")).Code == "quest283_clock_unsupported", "finish never before acceptance");
    }
    private OrdinaryGrowthService GrowthService(Fixture f) => new(f.Store.State,
        Path.Combine(root, "server-business/ModernLua/data/player-growth"), Path.Combine(root, "server-business/Online/WantedCombat/ExperienceSources"),
        (_, _) => null, () => true, f.Store.CommitStarterStory, f.Clock);
    private void Upgrade(Fixture f, OrdinaryGrowthService growth, string key, Action? whilePending = null)
    {
        var caller = new OrdinaryGrowthCaller(f.Id, 1, f.Caller.Account, 1);
        var result = growth.Upgrade(caller, new OrdinaryGrowthRequest { RequestId = key, Generation = 1,
            ExpectedActorRevision = f.Actor.Revision, ExpectedPlayerRevision = f.Player.Revision });
        Check(result.Accepted && result.Saved, "actual manual growth purchase:" + result.Code);
        whilePending?.Invoke();
        f.Clock.UnixMs += 1000;
        Check(growth.Tick(caller) is { Accepted: true, Saved: true }, "actual pinned modernLua timer terminal");
    }
    private void Growth()
    {
        using var f = new Fixture(checkpoints, "earned282-level1");
        Check(f.Apply(Quest283Action.Accept, f.Request("accept-growth")).Accepted, "accept actualL1");
        var growth = GrowthService(f); Upgrade(f, growth, "between-accept-finish", () =>
        {
            string before = f.Live; byte[] disk = f.Disk;
            Check(f.Apply(Quest283Action.Finish, f.Request("pending-finish")).Code == "quest283_growth_timer_pending",
                "finish defers for an actual accepted growth timer");
            Check(f.Live == before && f.Disk.SequenceEqual(disk), "pending finish preserves acceptance and purchase");
        });
        Check(f.Actor.Level == 2 && f.Actor.Potential == 3 && f.Player.Experience == 2920, "actual earned upgrade betweenacceptfinish");
        Check(f.Apply(Quest283Action.Finish, f.Request("finish-after-growth")).Accepted, "finish after one actual growth");
        Check(f.Player.OrdinaryProgression!.HistoricalReceiptCount == 1 && f.Player.Experience == 3420, "snapshot actual prefix only and award500");
        Upgrade(f, growth, "after-v3");
        Check(f.Actor.Level == 3 && f.Actor.Potential == 6 && f.Player.Experience == 3400 && f.Player.OrdinaryProgression.HistoricalReceiptCount == 1,
            "future growth allowed without freezing EXP/potential");
        BusinessStore.Validate(f.Store.State);
        string path = Path.Combine(f.DirectoryPath, "cold"); Directory.CreateDirectory(path); File.WriteAllBytes(Path.Combine(path, "business-world.json"), f.Disk);
        using var cold = new BusinessStore(path); Check(cold.State.AdventurePlayers[f.Id].Experience == 3400, "cold actual future growth valid");
        using var zero = new Fixture(checkpoints, "earned282-level1");
        Check(zero.Apply(Quest283Action.Accept, zero.Request("accept-zero")).Accepted && zero.Apply(Quest283Action.Finish, zero.Request("finish-zero")).Accepted, "zero-prefix v3 adoption");
        Upgrade(zero, GrowthService(zero), "after-zero-v3");
        Check(zero.Player.OrdinaryProgression!.HistoricalReceiptCount == 0 && zero.Player.OrdinaryGrowth!.Receipts.Count == 1 && zero.Player.Experience == 3420,
            "originally NULL history can acquire first real future receipt");
    }
    private void Legacy()
    {
        using var f = new Fixture(checkpoints, "earned-level10");
        var old = new OrdinaryProgressionService(f.Store.State, (_, _) => null, () => true, f.Store.CommitStarterStory, f.Clock);
        var req = new OrdinaryProgressionRequest("legacy-v2", 1, f.Actor.Revision, f.Player.Revision);
        Check(old.AdoptShaolinProfile(new(f.Id, 1, f.Caller.Account, 1), req).Accepted, "existingv2 production service still writes its old exact domain");
        Check(f.Player.OrdinaryProgression!.Version == 2 && f.Player.Quest283 is null, "v2 never rewritten as283");
        string path = Path.Combine(f.DirectoryPath, "legacycold"); Directory.CreateDirectory(path); byte[] legacy = f.Disk; File.WriteAllBytes(Path.Combine(path, "business-world.json"), legacy);
        using var cold = new BusinessStore(path);
        Check(cold.State.AdventurePlayers[f.Id].OrdinaryProgression!.Version == 2 && File.ReadAllBytes(Path.Combine(path, "business-world.json")).SequenceEqual(legacy), "v2 cold read is byte-preserving");
        Check(!Quest283Admission.PrepareAccept(cold, f.Id, f.Request("cannot-rejoin"), f.Clock.UnixMs).Ready, "v2 existing faction cannot rejoin283");
    }
    private void Cap()
    {
        foreach (long before in new[] { 1_999_999_990L, 2_000_000_000L })
        {
            using var f = new Fixture(checkpoints, "earned-level10");
            // Explicit boundary-only input arrangement. Not reported as earned.
            f.Player.Experience = before; f.Store.Save();
            Check(f.Apply(Quest283Action.Accept, f.Request("cap-accept")).Accepted && f.Apply(Quest283Action.Finish, f.Request("cap-finish")).Accepted,
                "cap transaction complete");
            Check(f.Player.Experience == 2_000_000_000L && f.Player.Sect == 1 && f.Player.Quest283!.Completion!.Data.ExperienceBefore == before,
                "bounded award can be10or0 without partial faction or task effects");
        }
    }
}

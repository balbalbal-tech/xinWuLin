using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.OrdinaryGrowth;
using Jianxia2.Shared;

if (args.Length != 3) throw new ArgumentException("usage: CumulativeGameplayHost.Tests ROOT MAPS FRESH_REPORT");
await new CumulativeSuite(args).Run();

internal sealed class CumulativeSuite(string[] args)
{
    private readonly string root = Path.GetFullPath(args[0]), maps = Path.GetFullPath(args[1]), report = Path.GetFullPath(args[2]);
    private readonly string temp = Path.Combine(Path.GetTempPath(), "jianxia2-cumulative-" + Guid.NewGuid().ToString("N"));
    private int assertions;
    private readonly List<string> scenarios = [];
    private void Check(bool condition, string name) { assertions++; if (!condition) throw new InvalidOperationException("FAIL " + name); }
    private static string Digest(byte[] bytes) => Convert.ToHexString(SHA256.HashData(bytes));
    private static Task<ActiveSkillState> Skill(ActiveHostWire c) => Decode<ActiveSkillState>(c, ActiveSkillOp.StateRequest, new EmptyRequest());
    private static Task<OrdinaryGrowthReply> Growth(ActiveHostWire c) => Decode<OrdinaryGrowthReply>(c, OrdinaryGrowthOp.StateRequest, new EmptyRequest());
    private static async Task<T> Decode<T>(ActiveHostWire c, ushort opcode, Versioned request) where T : Versioned => (await c.Call(opcode, request)).Json<T>();
    private static ActiveSkillCastRequest CastIntent(ActiveSkillState s) => new()
    {
        RequestId = Guid.NewGuid().ToString("N"), CastSequence = s.NextCastSequence, ExpectedRevision = s.Revision,
        CasterGeneration = s.Generation, TargetId = s.Target!.EntityId, TargetGeneration = s.Target.Generation,
        TargetRevision = s.Target.Revision, SkillId = 35, SkillLevel = s.SkillLevel
    };
    private static OrdinaryGrowthRequest GrowthIntent(OrdinaryGrowthState s) => new()
    {
        RequestId = Guid.NewGuid().ToString("N"), Generation = s.Generation,
        ExpectedActorRevision = s.ActorRevision, ExpectedPlayerRevision = s.PlayerRevision
    };
    private static async Task<T> Until<T>(Func<Task<T>> get, Func<T, bool> ready)
    {
        // A frozen test second must not exhaust the real 60-request rate limit.
        string last = "";
        for (int attempt = 0; attempt < 24; attempt++)
        {
            var value = await get(); if (ready(value)) return value;
            last = value switch
            {
                OrdinaryGrowthReply g => $"ordinary:saved={g.Saved};code={g.Code};stateCode={g.State?.Code};pending={g.State?.PendingTimer}",
                ActiveSkillState s => $"whole:saved={s.Saved};code={s.Code};pending={s.PendingCastId.Length != 0};events={s.Events.Count};fetters={s.Target?.FetterCount}",
                _ => typeof(T).Name
            };
            await Task.Delay(150);
        }
        throw new TimeoutException("production scheduler wait: " + last);
    }
    private async Task<(ActiveHostWire Wire, AuthRequest Auth, uint Id)> Fresh(CumulativeHostFixture f, bool skill, LuohanQaProfile? profile = null)
    {
        var auth = ActiveHostFixture.Credentials(); var wire = await f.Authenticate(auth, true);
        var created = await ActiveHostFixture.Create(wire, ActiveHostFixture.Intent(skill ? "组合罗汉测试" : "组合普通测试"));
        Check(created.Accepted && created.Saved, "real authenticated fresh character creation");
        await ActiveHostFixture.Select(wire, created.CharacterId);
        await f.Gate(wire, () =>
        {
            if (skill) f.Host.ActiveSkills!.PrepareWholeQa(created.CharacterId, 7, profile ?? new(), 1, 0x010d07);
            else
            {
                // Explicit TEST FUNDING, not earned story EXP or proof of skill acquisition.
                f.Host.Store.State.AdventurePlayers[created.CharacterId].Experience = 100;
                f.Host.Store.Save();
            }
        });
        return (wire, auth, created.CharacterId);
    }
    private async Task<OrdinaryGrowthRequest> Buy(CumulativeHostFixture f, ActiveHostWire c)
    {
        var before = (await Growth(c)).State!; var intent = GrowthIntent(before);
        var reply = await Decode<OrdinaryGrowthReply>(c, OrdinaryGrowthOp.Upgrade, intent);
        Check(reply.Accepted && reply.Saved && reply.State is { Level: 2, Experience: 90, Potential: 3, PendingTimer: true }, "one source upgrade buys level2 and reserves2024 timer");
        var duplicate = await Decode<OrdinaryGrowthReply>(c, OrdinaryGrowthOp.Upgrade, intent);
        Check(duplicate.Accepted && duplicate.WasReplay && duplicate.State!.PlayerRevision == reply.State!.PlayerRevision, "transport duplicate preserves ordinary receipt/revision");
        var next = await Decode<OrdinaryGrowthReply>(c, OrdinaryGrowthOp.Upgrade, GrowthIntent(reply.State!));
        Check(!next.Accepted && next.Code == "ordinary_growth_timer_pending", "pending2024 timer blocks another upgrade");
        return intent;
    }
    private async Task Capacity(CumulativeHostFixture f, ActiveHostWire c, uint ordinary, uint skill)
    {
        await f.Gate(c, () =>
        {
            var state = f.Host.Store.State;
            long ordinaryReserve = OrdinaryGrowthService.ReserveBytes(state), activeReserve = OnlineSnapshotCapacity.ActiveSkillReserveBytes(state);
            Check(ordinaryReserve == OrdinaryGrowthPolicy.TimerReserveBytes && activeReserve == ActiveSkillService.PendingWholeReserve(3) + 2048, "both future2024 and three-slot whole commitments reserved");
            Check(OnlineSnapshotCapacity.ProtectedBytes(state) == OnlineSnapshotCapacity.Bytes(state) + ordinaryReserve + activeReserve, "global ProtectedBytes includes BOTH reservations exactly");
            int remaining = checked((int)(OnlineSnapshotCapacity.MaximumBytes - OnlineSnapshotCapacity.ProtectedBytes(state)));
            Check(OnlineSnapshotCapacity.CanAdmit(state, remaining) && !OnlineSnapshotCapacity.CanAdmit(state, remaining + 1), "exact shared-cap predicate retains both commitments");
            Check(!state.ActiveSkills.ContainsKey(ordinary) && state.AdventurePlayers[skill].OrdinaryGrowth is null && state.Gameplay.Actors.Count == 2 && state.AdventurePlayers.Count == 2,
                "two separate canonical actors without parallel ordinary/QA authority");
            BusinessStore.Validate(state);
        });
    }
    internal async Task Run()
    {
        if (Directory.Exists(report)) throw new InvalidOperationException("fresh_report_required");
        Directory.CreateDirectory(report); Directory.CreateDirectory(temp);
        try
        {
            await Scenario("active-save-gates-ordinary-timer-and-two-real-cold-restarts", SharedPersistence);
            await Scenario("ordinary-save-gates-whole-cast-and-terminal-revision-reservation", OrdinaryFailure);
            await Scenario("pending-logout-defer-and-whole-logout-owner-death-cancellation", Cancellation);
            await Scenario("failed-ordinary-owner-logout-disconnect-releases-pending-whole-cast", () => OfflineRetryRecovery(true));
            await Scenario("failed-ordinary-owner-loss-pushes-idle-whole-same-revision-saved", () => OfflineRetryRecovery(false));
        }
        finally { Directory.Delete(temp, true); }
        File.WriteAllText(Path.Combine(report, "report.json"), JsonSerializer.Serialize(new
        {
            passed = true, assertions, scenarios,
            transport = "random temporary authenticated loopback TCP; production BusinessServer scheduler; one shared canonical store",
            ordinaryExperience = "explicit test-funded100EXP; not evidence of earned story journey or skill ownership acquisition",
            skillProfile = "isolated PrepareWholeQa L7 mature profile; original fully completed skills=0",
            timing = "explicit test TimeProvider, never a wall-clock performance claim",
            enabledTogether = new[] { "starter-story", "city-tour", "starter-training", "starter-town274-278", "ordinary-manual-growth", "whole-Luohan35-QA" },
            additionalOwnerLossCoverage = "P1 addition after original74-assertion/3-scenario run: logout and real socket close, pending and fully idle whole owners, unsolicited same-revision Saved recovery, one durable callback on authenticated return",
            originalGsExecuted = false, acquisitionProven = false, privateFixturesRemoved = !Directory.Exists(temp)
        }, new JsonSerializerOptions { WriteIndented = true }));
        Console.WriteLine(JsonSerializer.Serialize(new { passed = true, assertions, scenarios = scenarios.Count }));
    }
    private async Task Scenario(string name, Func<Task> run) { await run(); scenarios.Add(name); Console.WriteLine("PASS " + name); }

    private async Task SharedPersistence()
    {
        string save = Path.Combine(temp, "shared-persistence");
        AuthRequest ordinaryAuth, skillAuth; uint ordinaryId, skillId; OrdinaryGrowthRequest upgrade; ActiveSkillCastRequest cast;
        string stable = "";
        await using (var f = new CumulativeHostFixture(root, maps, save))
        {
            await f.Host.StartAsync();
            var ordinary = await Fresh(f, false); await using var o = ordinary.Wire; ordinaryAuth = ordinary.Auth; ordinaryId = ordinary.Id;
            var skill = await Fresh(f, true, new() { SubAdd105 = 100, Clock = new() { CancelOnLogout = false } }); await using var s = skill.Wire; skillAuth = skill.Auth; skillId = skill.Id;
            Check((await Growth(s)).State!.Code == "ordinary_growth_profile_unsupported", "mature QA cannot enter ordinary growth");
            upgrade = await Buy(f, o); cast = CastIntent(await Skill(s));
            try
            {
                await f.Fault(s, true);
                string disk = Digest(File.ReadAllBytes(f.StoreFile));
                var accepted = await Decode<ActiveSkillReply>(s, ActiveSkillOp.Cast, cast);
                Check(accepted.Accepted && !accepted.Saved && accepted.State!.Gas == 9, "failed whole admission save retains exactly one gas commitment");
                var replay = await Decode<ActiveSkillReply>(s, ActiveSkillOp.Cast, cast with { RequestId = Guid.NewGuid().ToString("N") });
                Check(replay.Accepted && replay.WasReplay && !replay.Saved && replay.State!.Gas == 9 && replay.Events.Count == 1, "dirty whole intent retry does not debit or draw again");
                Check(!(await Growth(o)).Saved && disk == Digest(File.ReadAllBytes(f.StoreFile)), "ordinary wire shares active dirty gate and disk remains prior durable prefix");
                await Capacity(f, s, ordinaryId, skillId);
                await f.Fault(s, false); await Until(() => Skill(s), x => x.Saved);
            }
            finally { await f.Fault(s, false); }
            // Actual server disposal closes TCP peers and the BusinessStore; the
            // declared CancelOnLogout=false profile preserves pending whole work.
        }
        await using (var f = new CumulativeHostFixture(root, maps, save))
        {
            await f.Host.StartAsync();
            await using var o = await f.Authenticate(ordinaryAuth, false); await ActiveHostFixture.Select(o, ordinaryId);
            await using var s = await f.Authenticate(skillAuth, false); await ActiveHostFixture.Select(s, skillId);
            Check((await Growth(o)).State!.PendingTimer && (await Skill(s)) is { PendingCastId.Length: > 0, Gas: 9 }, "cold relogin preserves both pending commitments");
            await Capacity(f, s, ordinaryId, skillId);
            try
            {
                await f.Fault(s, true); await f.Advance(s, 400);
                var impact = await Until(() => Skill(s), x => !x.Saved && x.Events.Any(e => e.Kind == "Damage"));
                string prefix = ""; await f.Gate(s, () => prefix = JsonSerializer.Serialize(f.Host.Store.State.ActiveSkills[skillId], BusinessStore.Json));
                string disk = Digest(File.ReadAllBytes(f.StoreFile));
                await f.Advance(s, 1000); await f.Ticks(s);
                Check(Volatile.Read(ref f.FailedWrites) >= 2 && !(await Growth(o)).Saved && (await Growth(o)).State!.PendingTimer, "failed active checkpoint defers due2024 callback");
                var replay = await Decode<ActiveSkillReply>(s, ActiveSkillOp.Cast, cast with { RequestId = Guid.NewGuid().ToString("N") });
                Check(replay.WasReplay && !replay.Saved && replay.State!.Target!.Hp == impact.Target!.Hp, "failed impact retry preserves authoritative HP");
                await f.Gate(s, () => Check(prefix == JsonSerializer.Serialize(f.Host.Store.State.ActiveSkills[skillId], BusinessStore.Json), "active dirty prefix retains both RNG streams, gas and all receipts"));
                Check(disk == Digest(File.ReadAllBytes(f.StoreFile)), "neither dirty source overwrites durable shared snapshot");
                await f.Fault(s, false);
                await Until(() => Growth(o), x => x.Saved && x.State is { PendingTimer: false });
                await f.Advance(s, 1400); await Until(() => Skill(s), x => x.Saved && x.PendingCastId == "");
                await f.Advance(s, 3400); await Until(() => Skill(s), x => x.Saved && x.Target!.FetterCount == 0);
                await AssertFinal(f, o, s, ordinaryId, skillId, upgrade, cast);
                await f.Gate(s, () => stable = JsonSerializer.Serialize(f.Host.Store.State, BusinessStore.Json));
            }
            finally { await f.Fault(s, false); }
        }
        await using (var f = new CumulativeHostFixture(root, maps, save, 3400))
        {
            await f.Host.StartAsync();
            await using var o = await f.Authenticate(ordinaryAuth, false); await ActiveHostFixture.Select(o, ordinaryId);
            await using var s = await f.Authenticate(skillAuth, false); await ActiveHostFixture.Select(s, skillId);
            await AssertFinal(f, o, s, ordinaryId, skillId, upgrade, cast);
            await f.Advance(s, 10000); await f.Ticks(s);
            await f.Gate(s, () => Check(stable == JsonSerializer.Serialize(f.Host.Store.State, BusinessStore.Json), "completed cold restart/relogin plus later ticks preserve entire durable state without duplicate reward/gas/timer"));
        }
    }
    private async Task AssertFinal(CumulativeHostFixture f, ActiveHostWire o, ActiveHostWire s, uint ordinaryId, uint skillId, OrdinaryGrowthRequest upgrade, ActiveSkillCastRequest cast)
    {
        var g = await Decode<OrdinaryGrowthReply>(o, OrdinaryGrowthOp.Upgrade, upgrade);
        var a = await Decode<ActiveSkillReply>(s, ActiveSkillOp.Cast, cast with { RequestId = Guid.NewGuid().ToString("N") });
        Check(g.Accepted && g.Saved && g.WasReplay && g.State is { Level: 2, Experience: 90, Potential: 3, PendingTimer: false }, "durable ordinary replay keeps one cost/potential/timer");
        Check(a.Accepted && a.Saved && a.WasReplay && a.State is { Gas: 9, PendingCastId.Length: 0 }, "durable whole replay keeps one gas cost and terminal");
        await f.Gate(s, () =>
        {
            var state = f.Host.Store.State; var p = state.AdventurePlayers[ordinaryId]; var w = state.ActiveSkills[skillId].Whole!;
            Check(p.OrdinaryGrowth!.Receipts is [{ Timer.Completed: true, Timer.Task2499: 0 }] && w.Casts.Count == 1 &&
                w.Casts[0].Slots.Count(x => x.Sub is not null) == 1 && w.Casts[0].Events.Count(e => e.Kind == "Completed") == 1, "exactly one2024 receipt, one child RNG group and one whole terminal");
            Check(state.AdventurePlayers[skillId].Experience == 0 && state.Gameplay.Actors[skillId].Potential == 0 &&
                state.Gameplay.Actors[ordinaryId].Economy!.Cash == 0 && p.Hp == p.MaxHp && p.MaxHp == AdventureInitialPolicy.InitialHp, "whole awards none; fresh ordinary HP100/cash0 remain frozen");
            Check(OrdinaryGrowthService.ReserveBytes(state) == 0 && OnlineSnapshotCapacity.ActiveSkillReserveBytes(state) == 2048, "settled work releases both pending reservations, retaining target lifecycle only");
            BusinessStore.Validate(state);
        });
    }

    private async Task OrdinaryFailure()
    {
        await using var f = new CumulativeHostFixture(root, maps, Path.Combine(temp, "ordinary-save")); await f.Host.StartAsync();
        var ordinary = await Fresh(f, false); await using var o = ordinary.Wire;
        var skill = await Fresh(f, true, new() { SubAdd105 = 100, Clock = new() { FirstImpactMs = 1500, MainSpacingMs = 300, ChildOneMainMs = 2000, ChildTwoMainMs = 2400, CooldownMs = 2500 } }); await using var s = skill.Wire;
        await f.Gate(o, () => { f.Host.Store.State.AdventurePlayers[ordinary.Id].Revision = AdventureInitialPolicy.MaximumRevision - 2; f.Host.Store.Save(); });
        await Buy(f, o);
        await f.Gate(o, () => Check(OrdinaryGrowthService.TimerRevisionReserved(f.Host.Store.State, ordinary.Id), "pending timer retains final player revision"));
        var move = await ActiveHostFixture.State(o);
        var denied = await o.Call(AdventureMovementOp.Move, ActiveHostFixture.Move(move, move.Position with { X = move.Position.X + 1 }));
        Check(denied.Opcode == Op.Result && denied.Json<ActionResult>().Error == "ordinary_growth_timer_revision_reserved", "real move cannot spend reserved terminal revision");
        var cast = CastIntent(await Skill(s));
        Check((await Decode<ActiveSkillReply>(s, ActiveSkillOp.Cast, cast)).Accepted, "different actor still admits whole cast beside reserved2024");
        await Capacity(f, s, ordinary.Id, skill.Id);
        try
        {
            await f.Fault(s, true); string disk = Digest(File.ReadAllBytes(f.StoreFile));
            await f.Advance(s, 1000);
            await Until(() => Growth(o), x => !x.Saved && x.State!.Code == "ordinary_growth_save_failed");
            await f.Advance(s, 1800); await f.Ticks(s);
            var active = await Skill(s);
            Check(!active.Saved && active.Events.Count == 1 && active.Gas == 9 && active.Target!.Hp == active.Target.MaxHp, "ordinary dirty gate stops already-due whole impacts and RNG");
            var blocked = await s.Call(ActiveSkillOp.Cast, CastIntent(active));
            Check(blocked.Opcode == Op.Result && blocked.Json<ActionResult>().Error == "ordinary_growth_save_pending", "ordinary save failure rejects new wire cast before mutation");
            Check(disk == Digest(File.ReadAllBytes(f.StoreFile)), "failed timer proposal leaves prior durable snapshot intact");
            await f.Fault(s, false);
            var done = await Until(() => Growth(o), x => x.Saved && x.State is { PendingTimer: false });
            Check(done.State!.PlayerRevision == AdventureInitialPolicy.MaximumRevision && done.State is { Level: 2, Experience: 90, Potential: 3 }, "2024 retry consumes only final reserved revision with no repeated award");
            await f.Advance(s, 2400); await Until(() => Skill(s), x => x.Saved && x.PendingCastId == "");
            await f.Gate(s, () =>
            {
                var state = f.Host.Store.State;
                Check(!OrdinaryGrowthService.TimerRevisionReserved(state, ordinary.Id) && state.ActiveSkills[skill.Id].Whole!.Casts.Count == 1, "recovery releases reservation without extra cast");
                BusinessStore.Validate(state);
            });
        }
        finally { await f.Fault(s, false); }
    }

    private async Task Cancellation()
    {
        foreach (string reason in new[] { "logout", "owner_dead" })
        {
            await using var f = new CumulativeHostFixture(root, maps, Path.Combine(temp, reason)); await f.Host.StartAsync();
            var ordinary = await Fresh(f, false); await using var o = ordinary.Wire;
            var skill = await Fresh(f, true); await using var s = skill.Wire;
            var upgrade = await Buy(f, o); var cast = CastIntent(await Skill(s));
            Check((await Decode<ActiveSkillReply>(s, ActiveSkillOp.Cast, cast)).Accepted, "pending whole before " + reason);
            if (reason == "logout")
            {
                Check((await o.Call(Op.Logout, new EmptyRequest())).Json<ActionResult>().Success, "actual ordinary logout");
                Check((await s.Call(Op.Logout, new EmptyRequest())).Json<ActionResult>().Success, "actual whole logout");
                await f.Advance(s, 1000); await f.Ticks(s);
                await f.Gate(s, () => Check(!f.Host.Store.State.AdventurePlayers[ordinary.Id].OrdinaryGrowth!.Receipts.Single().Timer.Completed, "offline ordinary timer defers instead of disappearing or awarding again"));
            }
            else
            {
                await f.Gate(s, () => { f.Host.Store.State.AdventurePlayers[skill.Id].Hp = 0; f.Host.Store.Save(); });
                await Until(() => Skill(s), x => x.Saved && x.PendingCastId == "");
                Check((await Growth(o)).State!.PendingTimer, "whole owner-death cancellation leaves other actor timer pending");
                await f.Advance(s, 1000);
            }
            await using var ordinaryAgain = await f.Authenticate(ordinary.Auth, false); await ActiveHostFixture.Select(ordinaryAgain, ordinary.Id);
            await using var skillAgain = await f.Authenticate(skill.Auth, false); await ActiveHostFixture.Select(skillAgain, skill.Id);
            await Until(() => Growth(ordinaryAgain), x => x.Saved && x.State is { PendingTimer: false });
            var replay = await Decode<ActiveSkillReply>(skillAgain, ActiveSkillOp.Cast, cast with { RequestId = Guid.NewGuid().ToString("N") });
            Check(replay.WasReplay && replay.Saved && replay.State!.Gas == 9 && replay.Events.Count(e => e.Kind == "Completed" && e.TerminalReason == reason) == 1, "cancelled whole replay has one terminal and no gas refund: " + reason);
            await f.Advance(skillAgain, 10000); await f.Ticks(skillAgain);
            await f.Gate(skillAgain, () =>
            {
                var state = f.Host.Store.State; var w = state.ActiveSkills[skill.Id].Whole!;
                Check(w.Casts.Single().Slots.All(x => x.Status == "cancelled" && x.Sub is null && x.Impact is null) && w.ProbabilitySeed == w.InitialProbabilitySeed && w.ByteSeed == w.InitialByteSeed,
                    "cancelled future slots never draw after later ticks: " + reason);
                Check(state.AdventurePlayers[ordinary.Id].OrdinaryGrowth!.Receipts.Single().Timer.Completed && state.AdventurePlayers[ordinary.Id].Experience == 90 && state.Gameplay.Actors[ordinary.Id].Potential == 3,
                    "ordinary due-on-relogin fires once beside cancelled whole: " + reason);
                BusinessStore.Validate(state);
            });
            var growthReplay = await Decode<OrdinaryGrowthReply>(ordinaryAgain, OrdinaryGrowthOp.Upgrade, upgrade);
            Check(growthReplay.WasReplay && growthReplay.State is { Level: 2, PendingTimer: false }, "logout/death does not duplicate ordinary receipt");
        }
    }

    // P1 cross-service addition: the old74 assertions did not combine a failed
    // ordinary timer proposal with the owner's departure. Keep that history;
    // this new case must release the discarded-proposal gate, never run an
    // offline callback or rely on a new skill action to refresh an idle UI.
    private async Task OfflineRetryRecovery(bool pendingWhole)
    {
        foreach (string departure in new[] { "logout", "disconnect" })
        {
            string label = (pendingWhole ? "pending-whole-" : "idle-whole-") + departure;
            await using var f = new CumulativeHostFixture(root, maps, Path.Combine(temp, label)); await f.Host.StartAsync();
            var ordinary = await Fresh(f, false); await using var o = ordinary.Wire;
            var skill = await Fresh(f, true, new() { SubAdd105 = 100, Clock = new() { FirstImpactMs = 1500, MainSpacingMs = 300, ChildOneMainMs = 2000, ChildTwoMainMs = 2400, CooldownMs = 2500 } });
            await using var s = skill.Wire;
            var upgrade = await Buy(f, o);
            ActiveSkillCastRequest? cast = null;
            if (pendingWhole)
            {
                cast = CastIntent(await Skill(s));
                Check((await Decode<ActiveSkillReply>(s, ActiveSkillOp.Cast, cast)).Accepted, label + ":whole commitment predates ordinary timer failure");
            }
            try
            {
                await f.Fault(s, true); await f.Advance(s, 1000);
                var failed = await Until(() => Growth(o), x => !x.Saved && x.State!.Code == "ordinary_growth_save_failed");
                var dirty = await Skill(s);
                Check(!dirty.Saved && dirty.Events.Count == (pendingWhole ? 1 : 0) && dirty.Gas == (pendingWhole ? 9 : 10), label + ":stationary whole owner observes ordinary global save barrier");
                string pendingReceipt = "", activePrefix = "";
                await f.Gate(s, () =>
                {
                    var state = f.Host.Store.State;
                    pendingReceipt = JsonSerializer.Serialize(state.AdventurePlayers[ordinary.Id].OrdinaryGrowth, BusinessStore.Json);
                    activePrefix = JsonSerializer.Serialize(state.ActiveSkills[skill.Id], BusinessStore.Json);
                    Check(!state.AdventurePlayers[ordinary.Id].OrdinaryGrowth!.Receipts.Single().Timer.Completed && !f.Host.OrdinaryGrowth!.IsSaved,
                        label + ":actual failed private timer proposal holds live-owner barrier");
                });
                string durablePrefix = Digest(File.ReadAllBytes(f.StoreFile));
                int recoveryStart = s.Observed.Count;
                if (departure == "logout")
                    Check((await o.Call(Op.Logout, new EmptyRequest())).Json<ActionResult>().Success, label + ":real logout acknowledged");
                else
                    await o.DisposeAsync(); // Actual socket EOF, no direct owner cleanup call.
                await f.Fault(s, false);
                // Receive unsolicited Changed only: no StateRequest, Cast, Move,
                // synthetic tick, or further clock advance can create this view.
                var recovered = await s.ActiveChangedAfter(recoveryStart, x => x.Saved && x.Revision == dirty.Revision);
                Check(recovered.RequestId.Length == 0 && recovered.PlayerRevision == dirty.PlayerRevision && recovered.LastEventId == dirty.LastEventId &&
                    recovered.Gas == dirty.Gas && recovered.PendingCastId == dirty.PendingCastId && recovered.Events.SequenceEqual(dirty.Events),
                    label + ":unsolicited same-revision Saved recovery has no skill mutation");
                await f.Gate(s, () =>
                {
                    var state = f.Host.Store.State;
                    Check(f.Host.OrdinaryGrowth!.IsSaved && pendingReceipt == JsonSerializer.Serialize(state.AdventurePlayers[ordinary.Id].OrdinaryGrowth, BusinessStore.Json),
                        label + ":owner retirement releases volatile latch but preserves offline pending receipt");
                    Check(activePrefix == JsonSerializer.Serialize(state.ActiveSkills[skill.Id], BusinessStore.Json), label + ":recovery preserves both RNG streams and all whole receipts");
                });
                Check(durablePrefix == Digest(File.ReadAllBytes(f.StoreFile)), label + ":discarded timer proposal never overwrites durable prefix");

                int completionStart = s.Observed.Count;
                await f.Advance(s, 2400);
                if (pendingWhole)
                {
                    var completed = await s.ActiveChangedAfter(completionStart, x => x.Saved && x.PendingCastId == "" && x.Events.Any(e => e.Kind == "Completed"));
                    Check(completed.Gas == 9 && completed.Events.Count(e => e.Kind == "Completed") == 1 && completed.Target!.Hp < dirty.Target!.Hp,
                        label + ":other owner finishes actual due whole cast while failed owner stays offline");
                    int expiryStart = s.Observed.Count; await f.Advance(s, 4400);
                    await s.ActiveChangedAfter(expiryStart, x => x.Saved && x.Target!.FetterCount == 0);
                    var replay = await Decode<ActiveSkillReply>(s, ActiveSkillOp.Cast, cast! with { RequestId = Guid.NewGuid().ToString("N") });
                    Check(replay.Accepted && replay.WasReplay && replay.Saved && replay.State!.Gas == 9, label + ":completed whole replay retains one gas cost");
                }
                else await f.Ticks(s);
                await f.Gate(s, () =>
                {
                    var state = f.Host.Store.State; var whole = state.ActiveSkills[skill.Id].Whole!;
                    Check(pendingReceipt == JsonSerializer.Serialize(state.AdventurePlayers[ordinary.Id].OrdinaryGrowth, BusinessStore.Json),
                        label + ":offline callback stays pending while independent world advances");
                    Check(whole.Casts.Count == (pendingWhole ? 1 : 0) && (pendingWhole ? whole.Casts.Single().Slots.Count(x => x.Sub is not null) == 1 :
                        whole.ProbabilitySeed == whole.InitialProbabilitySeed && whole.ByteSeed == whole.InitialByteSeed), label + ":exact one child group or entirely idle no-draw state");
                    Check(OrdinaryGrowthService.ReserveBytes(state) == OrdinaryGrowthPolicy.TimerReserveBytes && OnlineSnapshotCapacity.ActiveSkillReserveBytes(state) == 2048,
                        label + ":offline pending timer retains its capacity reservation");
                });

                await using var returned = await f.Authenticate(ordinary.Auth, false); await ActiveHostFixture.Select(returned, ordinary.Id);
                var done = await Until(() => Growth(returned), x => x.Saved && x.State is { PendingTimer: false });
                Check(done.State!.ActorRevision == failed.State!.ActorRevision + 1 && done.State.PlayerRevision == failed.State.PlayerRevision + 1 &&
                    done.State is { Level: 2, Experience: 90, Potential: 3 }, label + ":authenticated return commits callback exactly once without another purchase award");
                var duplicate = await Decode<OrdinaryGrowthReply>(returned, OrdinaryGrowthOp.Upgrade, upgrade);
                Check(duplicate.Accepted && duplicate.WasReplay && duplicate.Saved && duplicate.State!.PlayerRevision == done.State.PlayerRevision,
                    label + ":original purchase replay after return is side-effect free");
                string completedState = "";
                await f.Gate(s, () =>
                {
                    var state = f.Host.Store.State;
                    Check(state.AdventurePlayers[ordinary.Id].OrdinaryGrowth!.Receipts is [{ Timer.Completed: true, Timer.Task2499: 0 }] &&
                        OrdinaryGrowthService.ReserveBytes(state) == 0 && state.AdventurePlayers[skill.Id].Experience == 0 && state.Gameplay.Actors[skill.Id].Potential == 0,
                        label + ":one completed timer, no offline source award and no whole reward");
                    BusinessStore.Validate(state); completedState = JsonSerializer.Serialize(state, BusinessStore.Json);
                });
                await f.Advance(s, 10000); await f.Ticks(s);
                await f.Gate(s, () => Check(completedState == JsonSerializer.Serialize(f.Host.Store.State, BusinessStore.Json), label + ":later production ticks cannot duplicate callback, reward, gas or RNG"));
            }
            finally { await f.Fault(s, false); }
        }
    }
}

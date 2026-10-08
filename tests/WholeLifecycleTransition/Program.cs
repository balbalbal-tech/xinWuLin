using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.Shared;

if (args.Length != 3) throw new ArgumentException("ROOT MAPS REPORT");
string root = Path.GetFullPath(args[0]), maps = Path.GetFullPath(args[1]), report = Path.GetFullPath(args[2]);
if (File.Exists(report)) throw new InvalidOperationException("fresh report required");
string temp = Path.Combine(Path.GetTempPath(), "whole-lifecycle-" + Guid.NewGuid().ToString("N"));
Directory.CreateDirectory(temp);
int assertions = 0, cases = 0; List<string> scenarios = [];
void Check(bool value, string label) { assertions++; if (!value) throw new InvalidOperationException("FAIL " + label); }
void Reject(Action action, string label) { bool rejected = false; try { action(); } catch(Exception e) when(e is InvalidOperationException or InvalidDataException or ArgumentException or OverflowException) { rejected = true; } Check(rejected, label); }
string Dir() => Path.Combine(temp, (++cases).ToString());
WholeHostSession Session(ProposalFixture f, long epoch = 1) => new(f.Id, f.Owner.Generation, 10 + epoch, epoch);
void Bind(ProposalFixture f, Func<uint, WholeHostSession?> reader) => f.Service.ConfigureWholeSessionFence(f.Store, reader, () => true);
try
{
    foreach (int level in Enumerable.Range(1, 7))
    foreach (WholeLifecycleChange change in Enum.GetValues<WholeLifecycleChange>())
    foreach (bool savedRoot in new[] { false, true })
    foreach (bool failedImpact in new[] { false, true })
    {
        using var f = new ProposalFixture(Dir(), level, new() { SubAdd105 = 100 });
        WholeHostSession? current = Session(f); Bind(f, _ => current);
        var context = f.Service.BeginWholeProposalSession(f.Id);
        Check(f.Cast().Accepted, "single accepted gas admission");
        var cast = f.Owner.Whole!.Casts[0]; long at = cast.Slots[0].DueMs;
        if (savedRoot)
        { var first = f.Service.PrepareNextWholeTransition(context, at)!; Check(f.Service.ApplyWholeTransition(f.Store, first).Applied, "root durable before lifecycle"); f.Service.TakeWholeMutationNotices(); at = cast.Slots[1].DueMs; }
        var impact = f.Service.PrepareNextWholeTransition(context, at)!;
        var before = f.Bytes(); var disk = File.ReadAllBytes(f.File); var owner = f.Owner;
        var player = f.State.AdventurePlayers[f.Id]; var actor = f.State.Gameplay.Actors[f.Id]; var world = f.State.Gameplay;
        if (failedImpact)
        { f.Store.BeforeReplace = () => throw new IOException("impact pre-replace exception"); Check(!f.Service.ApplyWholeTransition(f.Store, impact).Applied, "failed private impact retained"); }
        if (change == WholeLifecycleChange.Logout) current = null;
        if (change == WholeLifecycleChange.SessionReplacement) current = Session(f, 2);
        var cancellation = f.Service.PrepareWholeLifecycleTransition(context, change, at);
        var nextContext = f.Service.CurrentWholeProposalContext(f.Id);
        Check(nextContext.Epoch > context.Epoch && ReferenceEquals(nextContext, cancellation.Context), "context epoch retires old callback");
        Check(before.SequenceEqual(f.Bytes()) && disk.SequenceEqual(File.ReadAllBytes(f.File)) && ReferenceEquals(owner, f.Owner), "staging preserves every canonical byte and object");
        Check(!f.Service.Snapshot(f.Id).Saved && f.Service.TakeWholeMutationNotices().Count == 0, "no speculative lifecycle projection or notice");
        Check(f.Service.ApplyWholeTransition(f.Store, impact).Code == "whole_proposal_context_stale", "superseded impact cannot save or reroll");
        Reject(() => f.Service.PrepareNextWholeTransition(context, at), "prior context cannot create callbacks");
        Reject(() => f.Service.PrepareWholeLifecycleTransition(context, change, at), "duplicate stale lifecycle callback rejected");
        Reject(() => f.Service.InterruptWhole(f.Id, "movement"), "legacy lifecycle bypass blocked in opt-in mode");
        Reject(() => f.Service.NotifyWholeTargetUnavailable(f.Id, true), "legacy target bypass blocked in opt-in mode");
        Reject(f.Store.Save, "global writer fenced during staged cancellation");
        Check(!f.Service.Checkpoint() && f.Service.Tick().Count == 0, "checkpoint and legacy scheduler cannot publish pending cancellation");
        var expected = ProposalFixture.Copy(f.State); var clock = new ProposalClock { Ms = at };
        var legacy = new ActiveSkillService(expected, () => {}, clock, null);
        if (change is WholeLifecycleChange.TargetDeath or WholeLifecycleChange.TargetDespawn) legacy.NotifyWholeTargetUnavailable(f.Id, change == WholeLifecycleChange.TargetDeath);
        else legacy.InterruptWhole(f.Id, change switch { WholeLifecycleChange.MapChanged => "map_changed", WholeLifecycleChange.ExplicitInterrupt => "explicit_interrupt", WholeLifecycleChange.Logout or WholeLifecycleChange.SessionReplacement => "logout", _ => "movement" });
        Check(PreparedWholeTransition.Serialize(expected).SequenceEqual(PreparedWholeTransition.Serialize(cancellation.CopySnapshot())), "full-state lifecycle differential against legacy rules");
        f.Store.BeforeReplace = () => throw new UnauthorizedAccessException("cancellation pre-replace exception");
        Check(!f.Service.ApplyWholeTransition(f.Store, cancellation).Applied && before.SequenceEqual(f.Bytes()) && disk.SequenceEqual(File.ReadAllBytes(f.File)), "failed cancellation remains wholly private");
        Check(f.Service.TakeWholeMutationNotices().Count == 0, "failed cancellation cannot notify");
        f.Store.BeforeReplace = null;
        Check(f.Service.ApplyWholeTransition(f.Store, cancellation).Applied && f.Service.IsSaved, "same sealed cancellation retries durably");
        Check(f.Bytes().SequenceEqual(File.ReadAllBytes(f.File)), "whole cancellation snapshot saved before publication");
        Check(ReferenceEquals(player, f.State.AdventurePlayers[f.Id]) && ReferenceEquals(actor, f.State.Gameplay.Actors[f.Id]) && ReferenceEquals(world, f.State.Gameplay), "canonical player actor economy gameplay identities retained");
        Check(f.Service.TakeWholeMutationNotices().SetEquals(new[] { f.Id }) && f.Service.TakeWholeMutationNotices().Count == 0, "exactly one durable lifecycle notice");
        Check(f.Service.ApplyWholeTransition(f.Store, cancellation).Code == "whole_proposal_already_applied", "duplicate apply inert");
        Check(player.CombatResources!.Gas == 9 && f.Owner.Whole!.ProbabilitySeed == owner.Whole!.ProbabilitySeed && f.Owner.Whole.ByteSeed == owner.Whole.ByteSeed, "no refund extra debit or RNG on cancellation");
        Check(f.Owner.PendingCastId == "" && f.Owner.Whole.Casts[0].Slots.All(s => s.Status != "pending"), "remaining slots terminal");
        BusinessStore.Validate(f.State);
    }
    scenarios.Add("196 full-state legacy cancellation differential cases: all7 levels, all7 lifecycle reasons, saved root/no root, retained failed impact/no failure; real file IO failures and exact retry");

    // Accumulating lifecycle facts must be independent of arrival order. Earlier
    // speculative lifecycle proposals may neither leak nor erase later facts.
    foreach (bool deathFirst in new[] { false, true })
    {
        using var f = new ProposalFixture(Dir()); WholeHostSession? current = Session(f); Bind(f, _ => current);
        var c = f.Service.BeginWholeProposalSession(f.Id); Check(f.Cast().Accepted, "cumulative cast");
        var first = f.Service.PrepareWholeLifecycleTransition(c, deathFirst ? WholeLifecycleChange.TargetDeath : WholeLifecycleChange.Movement, 10400);
        c = f.Service.CurrentWholeProposalContext(f.Id);
        var second = f.Service.PrepareWholeLifecycleTransition(c, deathFirst ? WholeLifecycleChange.Movement : WholeLifecycleChange.TargetDeath, 10600);
        c = f.Service.CurrentWholeProposalContext(f.Id); current = null;
        var third = f.Service.PrepareWholeLifecycleTransition(c, WholeLifecycleChange.Logout, 10900);
        c = f.Service.CurrentWholeProposalContext(f.Id);
        var final = f.Service.PrepareWholeLifecycleTransition(c, WholeLifecycleChange.TargetDespawn, 11000);
        Check(f.Service.ApplyWholeTransition(f.Store, first).Code == "whole_proposal_context_stale" && f.Service.ApplyWholeTransition(f.Store, second).Code == "whole_proposal_context_stale" && f.Service.ApplyWholeTransition(f.Store, third).Code == "whole_proposal_context_stale", "all earlier lifecycle candidates retired");
        Check(f.Service.ApplyWholeTransition(f.Store, final).Applied, "cumulative cancellation applies");
        Check(f.Owner.Target.Hp == 0 && !f.Owner.Whole!.TargetPresent && f.Owner.Whole.ExternalTargetDeath && f.Owner.Whole.TargetLifecycle.Count == 2, "cumulative target facts retained");
        Check(f.Owner.Whole!.Casts[0].TerminalReason == "external_target_death" && f.Owner.Whole.Casts[0].CompletedMs == 10400, "deterministic precedence and first lifecycle timestamp");
        Check(f.Owner.Whole.Casts[0].Events.Count(e => e.Kind == "Completed") == 1 && f.Service.TakeWholeMutationNotices().Count == 1, "single completion and notice for merged facts");
    }
    scenarios.Add("cumulative movement/death/despawn/logout supersession uses canonical before-state, deterministic priority, no lost facts, one completion");

    foreach (bool afterReplace in new[] { false, true })
    {
        string dir = Dir(); byte[] committed; uint id;
        using (var f = new ProposalFixture(dir))
        {
            id = f.Id; WholeHostSession? current = Session(f); Bind(f, _ => current); var c = f.Service.BeginWholeProposalSession(f.Id);
            Check(f.Cast().Accepted, "uncertain cast"); var impact = f.Service.PrepareNextWholeTransition(c, 10400)!;
            current = null; var cancel = f.Service.PrepareWholeLifecycleTransition(c, WholeLifecycleChange.Logout, 10500); committed = PreparedWholeTransition.Serialize(cancel.CopySnapshot());
            var before = f.Bytes();
            if (afterReplace) f.Store.AfterWholeTransitionReplace = () => throw new IOException("post-replace injected exception; NOT process kill");
            else f.Store.BeforeReplace = () => throw new IOException("pre-replace cancellation exception");
            var result = f.Service.ApplyWholeTransition(f.Store, cancel);
            Check(!result.Applied && !result.Saved && before.SequenceEqual(f.Bytes()) && f.Service.TakeWholeMutationNotices().Count == 0, "uncertain live publication absent");
            Check(f.Service.WholeProposalFaulted == afterReplace && f.Store.WholeTransitionUnpublished == afterReplace, "durability-specific latch");
            if (afterReplace)
            {
                Check(File.ReadAllBytes(f.File).SequenceEqual(committed), "post-replace cancellation durable on disk");
                Reject(() => f.Service.PrepareWholeLifecycleTransition(f.Service.CurrentWholeProposalContext(f.Id), WholeLifecycleChange.Logout, 10600), "cannot supersede uncertain durable transaction");
                Check(f.Service.ApplyWholeTransition(f.Store, cancel).Code == "whole_proposal_commit_faulted", "no double publication after durable fault");
            }
            Reject(f.Store.Save, "uncertain cancellation protects all writers"); Check(!f.Service.Checkpoint(), "uncertain checkpoint blocked");
        }
        using var cold = new BusinessStore(dir);
        Check(cold.State.AdventurePlayers[id].CombatResources!.Gas == 9 && cold.State.ActiveSkills[id].Target.Hp == 1000, "cold preserves gas without unsaved damage");
        Check((cold.State.ActiveSkills[id].PendingCastId == "") == afterReplace, "cold sees exactly durable side of cancellation replace");
        if (!afterReplace)
        { var service = new ActiveSkillService(cold.State, cold.Save, new ProposalClock(), null); service.InterruptWhole(id, "logout"); Check(cold.State.ActiveSkills[id].PendingCastId == "", "explicit cold QA cancellation, no automatic restart claim"); }
    }
    scenarios.Add("pre/post replace injected exceptions, full same-process store reopen, terminal latch, explicit cold QA cancellation; no process-kill/power-loss claim");

    foreach (bool afterReplace in new[] { false, true })
    {
        using var f = new ProposalFixture(Dir()); WholeHostSession? current = Session(f); Bind(f, _ => current);
        var c = f.Service.BeginWholeProposalSession(f.Id); Check(f.Cast().Accepted, "session-race cast");
        var p = f.Service.PrepareNextWholeTransition(c, 10400)!; var before = f.Bytes(); var disk = File.ReadAllBytes(f.File);
        Action replace = () => { current = Session(f, 2); };
        if (afterReplace) f.Store.AfterWholeTransitionReplace = replace; else f.Store.BeforeReplace = replace;
        Check(!f.Service.ApplyWholeTransition(f.Store, p).Applied && before.SequenceEqual(f.Bytes()), "same canonical bytes cannot bypass session identity race");
        Check(f.Service.WholeProposalFaulted == afterReplace, "post-replace session mismatch latches");
        if (!afterReplace)
        {
            Check(disk.SequenceEqual(File.ReadAllBytes(f.File)), "session recheck after before-replace hook protects disk");
            f.Store.BeforeReplace = null;
            var cancel = f.Service.PrepareWholeLifecycleTransition(c, WholeLifecycleChange.SessionReplacement, 10400);
            Check(f.Service.ApplyWholeTransition(f.Store, cancel).Applied, "replacement supersedes stale-session failure without hit");
        }
    }
    scenarios.Add("explicit host session changes before replacement and after replacement with byte-identical saved state; stale failure can cancel, durable uncertainty latches");

    using (var f = new ProposalFixture(Dir()))
    {
        WholeHostSession? current = Session(f); Bind(f, _ => current); var c = f.Service.BeginWholeProposalSession(f.Id);
        f.Store.BeforeReplace = () => throw new IOException("accepted-unsaved root");
        Check(f.Cast().Accepted && !f.Service.IsSaved, "accepted unsaved root remains admitted");
        Reject(() => f.Service.PrepareNextWholeTransition(c, 10400), "accepted unsaved root cannot impact");
        current = null; var cancel = f.Service.PrepareWholeLifecycleTransition(c, WholeLifecycleChange.Logout, 10001);
        Check(f.State.AdventurePlayers[f.Id].CombatResources!.Gas == 9 && f.Owner.PendingCastId != "", "accepted gas kept with cancellation private");
        f.Store.BeforeReplace = () =>
        {
            Check(f.Service.ApplyWholeTransition(f.Store, cancel).Code == "whole_proposal_reentry", "reentrant apply rejected");
            Reject(() => f.Service.PrepareWholeLifecycleTransition(f.Service.CurrentWholeProposalContext(f.Id), WholeLifecycleChange.Logout, 10002), "reentrant supersession rejected");
        };
        Check(f.Service.ApplyWholeTransition(f.Store, cancel).Applied && f.Owner.PendingCastId == "", "accepted debit and terminal checkpoint persist together without hit");
        Check(f.Service.TakeWholeMutationNotices().Count == 1, "reentry no duplicate notice");
    }
    using (var f = new ProposalFixture(Dir(), 7, new() { GasReduction = 100 }))
    {
        WholeHostSession? current = Session(f); Bind(f, _ => current); var c = f.Service.BeginWholeProposalSession(f.Id);
        for (int n = 0; n < 32; n++)
        {
            f.Clock.Ms = Math.Max(f.Clock.Ms, f.Owner.CooldownUntilMs);
            Check(f.Cast().Accepted, "bounded free-gas cast admitted");
            var p = f.Service.PrepareWholeLifecycleTransition(c, WholeLifecycleChange.Movement, f.Clock.Ms);
            c = f.Service.CurrentWholeProposalContext(f.Id);
            Check(f.Service.ApplyWholeTransition(f.Store, p).Applied, "reserved terminal capacity available through cast32");
            Check(f.Service.TakeWholeMutationNotices().Count == 1, "capacity fixture notice once");
        }
        f.Clock.Ms = f.Owner.CooldownUntilMs; var before = f.Bytes(); var disk = File.ReadAllBytes(f.File);
        var rejected = f.Cast();
        Check(!rejected.Accepted && rejected.Code == "active_round_cast_capacity", "actual32-cast capacity exhausted");
        Check(before.SequenceEqual(f.Bytes()) && disk.SequenceEqual(File.ReadAllBytes(f.File)) && f.Service.TakeWholeMutationNotices().Count == 0, "capacity rejection cannot mutate debit history RNG disk or notices");
        var death = f.Service.PrepareWholeLifecycleTransition(c, WholeLifecycleChange.TargetDeath, f.Clock.Ms);
        Check(f.Service.ApplyWholeTransition(f.Store, death).Applied, "reserved target retirement still fits exhausted cast domain");
    }
    scenarios.Add("accepted-unsaved root plus staged logout, synchronous reentry, duplicate callbacks, full32-cast exhaustion with reserved terminal and target lifecycle capacity");

    using (var f = new ProposalFixture(Dir()))
    {
        WholeHostSession? current = Session(f); Bind(f, _ => current); var c = f.Service.BeginWholeProposalSession(f.Id);
        Check(f.Cast().Accepted, "issuer probe admission"); var legit = f.Service.PrepareNextWholeTransition(c, 10400)!;
        var altered = legit.CopySnapshot(); altered.AdventurePlayers[f.Id].Experience++;
        BusinessStore.Validate(altered);
        var forged = new PreparedWholeTransition(f.Service, f.Id, 10400, f.Bytes(), altered, f.Owner.LastEventId, c);
        var before = f.Bytes(); var disk = File.ReadAllBytes(f.File);
        Check(f.Service.ApplyWholeTransition(f.Store, forged).Code == "whole_proposal_wrong_owner", "valid constructor-forged proposal lacks service issuance");
        Check(before.SequenceEqual(f.Bytes()) && disk.SequenceEqual(File.ReadAllBytes(f.File)), "forged unrelated experience never diverges disk/live");
        Check(f.Service.ApplyWholeTransition(f.Store, legit).Applied, "legitimate issued proposal still applies");
    }
    using (var f = new ProposalFixture(Dir()))
    {
        WholeHostSession? current = Session(f); Bind(f, _ => current); var c = f.Service.BeginWholeProposalSession(f.Id);
        f.Store.BeforeReplace = () => throw new IOException("unsaved admission probe"); Check(f.Cast().Accepted, "dirty probe admission");
        f.State.AdventurePlayers[f.Id].Experience++; var before = f.Bytes(); var disk = File.ReadAllBytes(f.File);
        Reject(() => f.Service.PrepareWholeLifecycleTransition(c, WholeLifecycleChange.Movement, 10400), "unsaved root fingerprint cannot absorb unrelated dirty mutation");
        Check(before.SequenceEqual(f.Bytes()) && disk.SequenceEqual(File.ReadAllBytes(f.File)), "unowned dirty rejection leaves canonical/disk unchanged");
    }
    foreach (bool afterReplace in new[] { false, true })
    {
        using var f = new ProposalFixture(Dir()); uint other = f.AddOwner();
        f.Service.NotifyWholeTargetUnavailable(other, false);
        WholeHostSession? current = Session(f); Bind(f, _ => current); var c = f.Service.BeginWholeProposalSession(f.Id);
        Check(f.Cast().Accepted, "notice probe admission"); var p = f.Service.PrepareNextWholeTransition(c, 10400)!;
        Action drain = () => Reject(() => f.Service.TakeWholeMutationNotices(), "notice drain cannot reenter preallocated publication");
        if (afterReplace) f.Store.AfterWholeTransitionReplace = drain; else f.Store.BeforeReplace = drain;
        Check(f.Service.ApplyWholeTransition(f.Store, p).Applied, "notice reentry caught without breaking durable apply");
        Check(f.Service.TakeWholeMutationNotices().SetEquals(new[] { f.Id, other }) && f.Service.TakeWholeMutationNotices().Count == 0, "undrained prior-owner and new-owner notices each published once");
    }
    scenarios.Add("adversarial valid constructor forgery, unrelated dirty admission adoption, pre/post replace notice-drain reentry all rejected without disk/live divergence or duplicate notices");

    using (var f = new ProposalFixture(Dir()))
    {
        WholeHostSession? current = Session(f); Bind(f, _ => current); var c = f.Service.BeginWholeProposalSession(f.Id);
        Check(f.Cast().Accepted, "post-replace canonical mutation probe"); var p = f.Service.PrepareNextWholeTransition(c, 10400)!;
        long experience = f.State.AdventurePlayers[f.Id].Experience;
        f.Store.AfterWholeTransitionReplace = () => f.State.AdventurePlayers[f.Id].Experience++;
        Check(f.Service.ApplyWholeTransition(f.Store, p).Code == "whole_proposal_commit_faulted" && !f.Service.IsSaved, "valid unrelated post-replace mutation latches instead of false Saved=true");
        Check(f.Service.TakeWholeMutationNotices().Count == 0 && f.Store.WholeTransitionUnpublished, "post-replace mismatch emits no notice and protects disk");
        var durable = JsonSerializer.Deserialize<OnlineState>(File.ReadAllBytes(f.File), BusinessStore.Json)!;
        Check(durable.AdventurePlayers[f.Id].Experience == experience && durable.ActiveSkills[f.Id].Target.Hp < f.Owner.Target.Hp, "durable snapshot complete and unchanged by illegal callback");
        Reject(f.Store.Save, "mismatched callback cannot overwrite durable snapshot");
    }
    using (var f = new ProposalFixture(Dir(), 1, new() { SubAdd105 = 100 }))
    {
        WholeHostSession? current = Session(f); Bind(f, _ => current); var c = f.Service.BeginWholeProposalSession(f.Id);
        Check(f.Cast().Accepted, "expiry reentry fixture");
        while (f.Service.PrepareNextWholeTransition(c, 10900) is {} hit) Check(f.Service.ApplyWholeTransition(f.Store, hit).Applied, "expiry fixture impacts");
        f.Service.TakeWholeMutationNotices(); f.Clock.Ms = f.Owner.Target.FetterDeadlineMs;
        var expiry = f.Service.PrepareNextWholeTransition(c, f.Clock.Ms)!; var before = f.Bytes();
        f.Store.BeforeReplace = () =>
        {
            Check(!f.Cast().Accepted && !f.Service.Checkpoint() && f.Service.Tick().Count == 0, "nested cast checkpoint tick fenced even without pending cast");
            Reject(() => f.Service.InterruptWhole(f.Id, "logout"), "legacy interrupt reentry fenced");
            Reject(() => f.Service.NotifyWholeTargetUnavailable(f.Id, true), "legacy target reentry fenced");
            Reject(() => f.Service.PrepareWholeQa(f.Id, 1, new(), 1, 1), "QA mutator reentry fenced");
            Check(before.SequenceEqual(f.Bytes()), "reentrant source operations cannot debit or mutate canonical graph");
        };
        Check(f.Service.ApplyWholeTransition(f.Store, expiry).Applied, "outer expiry applies after inert nested attempts");
    }
    scenarios.Add("post-replace canonical fingerprint mismatch latches; cast/checkpoint/tick/lifecycle/QA reentry stays inert during no-pending-cast expiry transaction");

    foreach (bool cancelMovement in new[] { false, true })
    foreach (bool cancelLogout in new[] { false, true })
    {
        using var f = new ProposalFixture(Dir(), 1, new() { Clock = new() { CancelOnMovement = cancelMovement, CancelOnLogout = cancelLogout } });
        WholeHostSession? current = Session(f); Bind(f, _ => current); var c = f.Service.BeginWholeProposalSession(f.Id);
        Check(f.Cast().Accepted, "profile flags admission");
        var before = f.Bytes(); var move = f.Service.PrepareWholeLifecycleTransition(c, WholeLifecycleChange.Movement, 9000); c = f.Service.CurrentWholeProposalContext(f.Id);
        Check(move.PublishNotice == cancelMovement && f.Service.ApplyWholeTransition(f.Store, move).Applied, "declared movement flag preserved including no-op");
        Check((f.Owner.PendingCastId == "") == cancelMovement && f.Service.TakeWholeMutationNotices().Count == (cancelMovement ? 1 : 0), "no-op movement publishes no notice");
        if (cancelMovement) Check(f.Owner.Whole!.Casts[0].CompletedMs == 10000, "backward clock cancellation clamps to accepted event");
        else Check(before.SequenceEqual(f.Bytes()), "no-op lifecycle keeps all saved bytes equal");
        current = null; var logout = f.Service.PrepareWholeLifecycleTransition(c, WholeLifecycleChange.Logout, 9000); c = f.Service.CurrentWholeProposalContext(f.Id);
        Check(f.Service.ApplyWholeTransition(f.Store, logout).Applied, "declared logout policy durable");
        Check((f.Owner.PendingCastId == "") == (cancelMovement || cancelLogout), "logout flag preserves explicit no-cancel profile");
        Reject(() => f.Service.PrepareNextWholeTransition(c, 10400), "revoked session never executes offline impact even with cancel-disabled policy");
        current = Session(f, 2); var replace = f.Service.PrepareWholeLifecycleTransition(c, WholeLifecycleChange.SessionReplacement, 9000); c = f.Service.CurrentWholeProposalContext(f.Id);
        Check(ReferenceEquals(replace, f.Service.PrepareWholeLifecycleTransition(c, WholeLifecycleChange.SessionReplacement, 9500)), "duplicate replacement prepare returns sealed retry");
        Check(f.Service.ApplyWholeTransition(f.Store, replace).Applied, "replacement context durable");
        Check(f.Owner.PendingCastId == "" && f.Service.PrepareNextWholeTransition(c, 10400) is null, "opt-in session replacement always cancels prior-session cast even if legacy logout flag is false");
    }
    using (var f = new ProposalFixture(Dir()))
    {
        WholeHostSession? current = Session(f); bool othersSaved = true;
        f.Service.ConfigureWholeSessionFence(f.Store, _ => current, () => othersSaved); var c = f.Service.BeginWholeProposalSession(f.Id);
        Check(f.Cast().Accepted, "other-source gate admission"); var p = f.Service.PrepareNextWholeTransition(c, 10400)!;
        othersSaved = false;
        Reject(() => f.Service.PrepareNextWholeTransition(c, 10400), "other module dirty blocks preparation");
        Reject(() => f.Service.PrepareWholeLifecycleTransition(c, WholeLifecycleChange.Movement, 10400), "other module dirty cannot be adopted by lifecycle");
        Check(f.Service.ApplyWholeTransition(f.Store, p).Code == "whole_proposal_other_sources_pending", "other module dirty blocks application");
        othersSaved = true; f.Store.BeforeReplace = () => othersSaved = false;
        Check(!f.Service.ApplyWholeTransition(f.Store, p).Applied && !f.Service.IsSaved, "other source dirtied at replacement hook rejected before durable replace");
    }
    scenarios.Add("all cancellation flag combinations, no-op lifecycle has no notice, backward event time, sealed replacement retry, replacement cancels even legacy cancel-disabled profiles and other-module dirty gates");

    using (var f = new ProposalFixture(Dir()))
    {
        Check(f.Cast().Accepted, "pre-context legacy root accepted"); WholeHostSession? current = Session(f); Bind(f, _ => current);
        Reject(() => f.Service.BeginWholeProposalSession(f.Id), "already-pending legacy or cold root cannot acquire a new session context");
    }
    using (var f = new ProposalFixture(Dir()))
    {
        WholeHostSession? current = Session(f); Bind(f, _ => current); var c = f.Service.BeginWholeProposalSession(f.Id);
        f.Store.BeforeReplace = () => { f.State.AdventurePlayers[f.Id].Experience++; throw new IOException("root callback contaminates state before failing"); };
        Check(f.Cast().Accepted && !f.Service.IsSaved, "root mutation-plus-throw probe remains accepted unsaved");
        Reject(() => f.Service.PrepareWholeLifecycleTransition(c, WholeLifecycleChange.Movement, 10400), "owned root fingerprint captured before save callbacks cannot absorb callback contamination");
    }
    scenarios.Add("pre-context legacy/cold pending roots cannot be rebound; root admission fingerprint is sealed before save callbacks");

    foreach (var kind in new[] { WholeLifecycleChange.Movement, WholeLifecycleChange.ExplicitInterrupt, WholeLifecycleChange.MapChanged })
    {
        using var f = new ProposalFixture(Dir(), 1, new() { Clock = new() { CancelOnLogout = false } });
        WholeHostSession? current = Session(f); Bind(f, _ => current); var c = f.Service.BeginWholeProposalSession(f.Id); Check(f.Cast().Accepted, "cumulative flag admission");
        var first = f.Service.PrepareWholeLifecycleTransition(c, kind, 10400); c = f.Service.CurrentWholeProposalContext(f.Id); current = null;
        var logout = f.Service.PrepareWholeLifecycleTransition(c, WholeLifecycleChange.Logout, 10500);
        Check(f.Service.ApplyWholeTransition(f.Store, logout).Applied && f.Owner.PendingCastId == "", "disabled logout cannot erase prior enabled cancellation");
        Check(f.Owner.Whole!.Casts[0].TerminalReason == (kind == WholeLifecycleChange.Movement ? "movement" : kind == WholeLifecycleChange.MapChanged ? "map_changed" : "explicit_interrupt"), "strongest applicable accumulated cancellation retained");
    }
    using (var f = new ProposalFixture(Dir()))
    {
        uint other = f.AddOwner(); WholeHostSession? current = Session(f); Bind(f, _ => current); var c = f.Service.BeginWholeProposalSession(f.Id); Check(f.Cast().Accepted, "mixed owner pending admission");
        var p = f.Service.PrepareNextWholeTransition(c, 10400)!; f.Store.BeforeReplace = () => throw new IOException("held opt-in impact");
        Check(!f.Service.ApplyWholeTransition(f.Store, p).Applied, "mixed owner private failure"); var before = f.Bytes();
        Reject(() => f.Service.NotifyWholeTargetUnavailable(other, true), "legacy other-owner target mutation waits for opt-in transaction");
        Reject(() => f.Service.InterruptWhole(other, "logout"), "legacy other-owner cancellation waits for opt-in transaction");
        Reject(() => f.Service.PrepareWholeQa(other, 1, new(), 1, 1), "other-owner QA mutator also waits");
        Check(before.SequenceEqual(f.Bytes()) && f.Service.TakeWholeMutationNotices().Count == 0, "mixed owner cannot invalidate fingerprint or emit speculative notice");
        f.Store.BeforeReplace = null; Check(f.Service.ApplyWholeTransition(f.Store, p).Applied, "original opt-in retry remains valid");
    }
    using (var f = new ProposalFixture(Dir()))
    {
        uint other = f.AddOwner(); WholeHostSession? current = Session(f); Bind(f, _ => current); var c = f.Service.BeginWholeProposalSession(f.Id);
        f.Store.BeforeReplace = () => throw new IOException("multi-owner accepted root checkpoint failure"); Check(f.Cast().Accepted, "recovery owners admission");
        var acceptedBefore = f.Bytes();
        Reject(() => f.Service.NotifyWholeTargetUnavailable(other, true), "other legacy owner cannot contaminate owned unsaved root");
        Reject(() => f.Service.InterruptWhole(other, "logout"), "other legacy interrupt waits for owned unsaved root");
        Check(acceptedBefore.SequenceEqual(f.Bytes()), "owned unsaved root remains exact before lifecycle staging");
        current = null; var cancel = f.Service.PrepareWholeLifecycleTransition(c, WholeLifecycleChange.Logout, 10000); c = f.Service.CurrentWholeProposalContext(f.Id);
        f.Store.BeforeReplace = null; Check(f.Service.ApplyWholeTransition(f.Store, cancel).Applied, "lifecycle recovers failed root checkpoint");
        Check(f.Service.TakeWholeMutationNotices().SetEquals(new[] { f.Id, other }) && f.Service.TakeRecoveryNotices().Count == 0, "all failed-checkpoint owners recover once with durable lifecycle notice");
        current = Session(f, 2); var replace = f.Service.PrepareWholeLifecycleTransition(c, WholeLifecycleChange.SessionReplacement, 10000); c = f.Service.CurrentWholeProposalContext(f.Id);
        Check(f.Service.ApplyWholeTransition(f.Store, replace).Applied && f.Service.TakeWholeMutationNotices().Count == 0, "no-op replacement carries no stale recovery notice");
        f.Clock.Ms = f.Owner.CooldownUntilMs; Check(f.Cast().Accepted && f.Service.TakeRecoveryNotices().Count == 0, "later checkpoint cannot resurrect old recovery notice");
    }
    scenarios.Add("cumulative flag precedence cannot erase prior cancellation; mixed opt-in/legacy owners cannot mutate a held transaction; failed-checkpoint recovery notices reconcile once");

    using (var f = new ProposalFixture(Dir()))
    {
        Check(f.Cast().Accepted, "unfenced legacy proposal admission"); var p = f.Service.PrepareNextWholeTransition(f.Id, 10400)!;
        WholeHostSession? current = Session(f); Bind(f, _ => current);
        Reject(() => f.Service.PrepareNextWholeTransition(f.Id, 10400), "configured host cannot call unfenced prepare overload");
        Check(f.Service.ApplyWholeTransition(f.Store, p).Code == "whole_proposal_context_required", "preconfigured unfenced proposal cannot bypass host context");
    }
    // Exercise the actual host authentication/selection reader over loopback.
    // This does not enable the opt-in scheduler or change lifecycle routing.
    await using (var f = new ActiveHostFixture(root, maps, Dir()))
    {
        await f.Host.StartAsync(); var auth = ActiveHostFixture.Credentials();
        await using var a = await f.Register(auth);
        var created = await ActiveHostFixture.Create(a, ActiveHostFixture.Intent("会话围栏")); Check(created.Accepted, "TCP character created");
        Check(f.Host.CaptureWholeHostSession(created.CharacterId) is null, "authenticated account without selection has no combat session");
        await ActiveHostFixture.Select(a, created.CharacterId); var first = f.Host.CaptureWholeHostSession(created.CharacterId)!;
        Check(first is not null && first.SelectionEpoch > 0, "actual authenticated selected session captured");
        await ActiveHostFixture.Select(a, created.CharacterId); var reselection = f.Host.CaptureWholeHostSession(created.CharacterId)!;
        Check(reselection.PeerId == first!.PeerId && reselection.SelectionEpoch > first.SelectionEpoch, "same peer same saved bytes reselection gets new epoch");
        await using var b = await f.Login(auth); await ActiveHostFixture.Select(b, created.CharacterId);
        var replacement = f.Host.CaptureWholeHostSession(created.CharacterId)!;
        Check(replacement.PeerId != first.PeerId && replacement.SelectionEpoch > reselection.SelectionEpoch, "real TCP replacement changes authenticated authority");
        await b.Call(Op.Logout, new EmptyRequest());
        Check(f.Host.CaptureWholeHostSession(created.CharacterId) is null, "actual logout revokes capture");
    }
    scenarios.Add("real authenticated TCP host capture: account-only refusal, selection, same-peer reselection, different-peer replacement, logout");
    File.WriteAllText(report, JsonSerializer.Serialize(new { passed = true, assertions, cases, scenarios, productionSchedulerActivated = false, rabbitTargets = false, rewards = false, processKillTested = false, powerLossTested = false, originalGsExecuted = false }, new JsonSerializerOptions { WriteIndented = true }));
    Console.WriteLine(JsonSerializer.Serialize(new { passed = true, assertions, cases, report }));
}
finally { Directory.Delete(temp, true); }

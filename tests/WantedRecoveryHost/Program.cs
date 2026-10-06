using System.Globalization;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.WantedQuest;
using Jianxia2.Shared;

if (args.FirstOrDefault() == "--serve") { await RecoveryServeFixture.Run(args.Skip(1).ToArray()); return; }
if (args.FirstOrDefault() == "--verify") { await RecoveryFreshProcess.Verify(args.Skip(1).ToArray()); return; }
if (args.Length != 3) throw new ArgumentException("repository-root maps-pak fresh-report-output");
await new RecoverySuite(args).Run();

internal sealed partial class RecoverySuite
{
    private readonly string _root, _maps, _output;
    private readonly string _private = Path.Combine(Path.GetTempPath(), "wanted-recovery-" + Guid.NewGuid().ToString("N"));
    private readonly List<string> _passed = [];
    private readonly List<object> _outcomes = [];
    private int _assertions;
    internal RecoverySuite(string[] args)
    {
        _root = Path.GetFullPath(args[0]); _maps = Path.GetFullPath(args[1]); _output = Path.GetFullPath(args[2]);
        if (Directory.Exists(_output)) throw new InvalidOperationException("fresh_report_output_required");
        Directory.CreateDirectory(_private); Directory.CreateDirectory(_output);
        if (!OperatingSystem.IsWindows()) File.SetUnixFileMode(_private, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
    }
    internal async Task Run()
    {
        try
        {
            await Test("actual-source-travel-downing-cancel-recover-fresh-process", () => Terminal("downed"));
            await Test("state2-source-earned-experience-retained-no-turnin", () => Terminal("earned"));
            await Test("actual-recovery-return-to-play-new-assignment-travel-strike", ReturnToPlay);
            await Test("original-one-second-source-cooldown-clock-only", Cooldown);
            await Test("old-profile-no-checkpoint-remains-unknown", UnknownPoint);
            await Test("expired-source-not-penalized-twice", () => AlreadyTerminal("expired"));
            await Test("cancelled-source-not-penalized-twice", () => AlreadyTerminal("cancelled"));
            foreach (string phase in new[] { "Reserved", "Cancelling", "Cancelled", "Cleaned", "Returned", "Completed" })
                await Test("durable-phase-" + phase + "-restart", () => PhaseFailure(phase));
            await CancellationPrefixes();
            Directory.Delete(_private, true);
            var report = new { success = true, scenarios = _passed.Count, assertions = _assertions, passed = _passed, outcomes = _outcomes,
                transport = "real authenticated production BusinessServer TCP", policy = "NEW manual downed recovery; original GS resurrection not claimed",
                fixture = "NEW stopped initial HP1/MaxHp1500, RNG1, known UTC clock, safe-station idle actor; earned mode Attack500 only",
                actualSourceAcceptance = true, actualSourceWarrantTravel = true, actualTargetDamageDowned = true,
                testTeleportUsed = false, seededDownedState = false, liveHpSetterUsed = false, arrivalInjectionUsed = false,
                injectedResponses = false, freshOsProcessAuthenticated = true, privateFixtureRemoved = !Directory.Exists(_private),
                boundaries = new[] { "No original GS/stopped NPC16/oldLua execution", "Scripted TCP/controller acceptance is not original rendered/manual UI acceptance", "No credentials, raw saves or logs exported" } };
            string json = JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(Path.Combine(_output, "report.json"), json + "\n"); Console.WriteLine(json);
        }
        finally { if (Directory.Exists(_private)) Directory.Delete(_private, true); }
    }
    private void Check(bool condition, string name) { _assertions++; if (!condition) throw new InvalidOperationException("recovery_assertion:" + name); }
    private async Task Test(string name, Func<Task> action) { await action(); _passed.Add(name); Console.WriteLine("PASS " + name); }
    private RecoveryFixture Fixture(string name, string mode = "downed") => new(_root, _maps, Path.Combine(_private, name), mode);
    private static string Bytes(object value) => JsonSerializer.Serialize(value, BusinessStore.Json);
    private static async Task<WantedLifecycleReply> Lifecycle(TcpFixture client) => (await client.Call(WantedLifecycleOp.StateRequest, new WantedLifecycleStateRequest())).Json<WantedLifecycleReply>();
    private static async Task<WantedCombatReply> Combat(TcpFixture client) => (await client.Call(WantedCombatOp.StateRequest, new WantedCombatStateRequest())).Json<WantedCombatReply>();
    private static async Task<WantedRecoveryReply> Recovery(TcpFixture client) => (await client.Call(WantedRecoveryOp.StateRequest, new WantedRecoveryStateRequest())).Json<WantedRecoveryReply>();
    private static WantedRecoveryRequest RecoverRequest(WantedRecoveryStateView state, string id = "") => new()
    { RequestId = id, ProfileGeneration = state.ProfileGeneration, LifecycleRevision = state.LifecycleRevision,
        CombatRevision = state.CombatRevision, ActorRevision = state.ActorRevision, Revision = state.Revision };
    private static WantedCombatTargetRequest Target(WantedCombatSnapshot snapshot, WantedCombatEntityView entity, string id = "") => new()
    { RequestId = id, ProfileGeneration = snapshot.ProfileGeneration, ProfileRevision = snapshot.ProfileRevision,
        CombatRevision = snapshot.CombatRevision, EntityId = entity.EntityId, EntityGeneration = entity.EntityGeneration };
    private static bool Rejected(Packet packet) => packet.Opcode == Op.Result ? !packet.Json<ActionResult>().Success : !packet.Json<WantedRecoveryReply>().Accepted;
    private static WantedLifecycleChooseRequest Choice(WantedLifecycleReply menu, BusinessOption option, string id = "") => new()
    { RequestId = id, ProfileGeneration = menu.ProfileGeneration, Revision = menu.Revision, Session = menu.Dialogue!.Session,
        DialogueRevision = menu.Dialogue.Revision, Option = option.Token };
    private async Task<WantedLifecycleReply> Officer(TcpFixture client)
    {
        var state = (await Lifecycle(client)).State!;
        return (await client.Call(WantedLifecycleOp.Open, new WantedLifecycleOpenRequest { ProfileGeneration = state.ProfileGeneration, Revision = state.Revision })).Json<WantedLifecycleReply>();
    }
    private async Task AcceptAndTravel(BusinessServer server, TcpFixture client, bool checkpoint = true, bool initial = true, int expectedHp = 1)
    {
        var idle = (await Lifecycle(client)).State!;
        Check((!initial || idle.Stage == "idle" && idle.Selection is null) && idle.Tasks[1100] == 0 && !idle.InventoryItems.Any(i => i is { Genre: 2, Detail: 0, Particular: 338 }) && (await Combat(client)).Snapshot!.Entities.Count == 0,
            "honest_idle_without_assignment_target_or_warrant");
        var menu = await Officer(client);
        var accepted = (await client.Call(WantedLifecycleOp.Choose, Choice(menu, menu.Dialogue!.Options[0]))).Json<WantedLifecycleReply>();
        Check(accepted.ScriptSucceeded && accepted.Saved && accepted.State!.Tasks[1100] == 1 && accepted.State.Stage == "waiting-arrival", "original_officer_acceptance");
        var selection = accepted.State!.Selection!;
        if (checkpoint)
        {
            var recovery = await Recovery(client);
            Check(recovery.State!.TrustedReturnPoint is { SourceMap: 100, RawWorldX: 1607, RawWorldY: 2970 } && !recovery.State.CanRecover && recovery.Combat!.Player!.Hp == expectedHp,
                "source_acceptance_captures_real_safe_point_and_living_actor_cannot_recover");
            Check(Rejected(await client.Call(WantedRecoveryOp.Recover, RecoverRequest(recovery.State))), "alive_recovery_request_rejected");
        }
        var warrant = (await client.Call(WantedWarrantOp.StateRequest, new WantedWarrantStateRequest())).Json<WantedWarrantReply>();
        var item = warrant.Lifecycle!.InventoryItems.Single(i => i is { Genre: 2, Detail: 0, Particular: 338, Quantity: 1 });
        int index = int.Parse(item.Key, NumberStyles.None, CultureInfo.InvariantCulture);
        Check(warrant.State!.HeldItemIndexes.Contains(index), "actual_owned_canonical_item_key");
        var used = (await client.Call(WantedWarrantOp.Use, new WantedWarrantUseRequest
        { ProfileGeneration = warrant.State.ProfileGeneration, LifecycleRevision = warrant.State.LifecycleRevision,
            ActorRevision = warrant.State.ActorRevision, Revision = warrant.State.Revision, ItemIndex = index })).Json<WantedWarrantReply>();
        var moved = (await client.Call(WantedWarrantOp.Choose, new WantedWarrantChooseRequest
        { ProfileGeneration = used.ProfileGeneration, Revision = used.Revision, Session = used.Dialogue!.Session,
            DialogueRevision = used.Dialogue.Revision, Option = used.Dialogue.Options[0].Token })).Json<WantedWarrantReply>();
        Check(moved.Accepted && moved.Saved && moved.NewWorldApplied && moved.FightApplied && moved.Actor!.GsMap == selection.Map &&
            moved.Actor.X == selection.RawWorldX + 3 && moved.Actor.Y == selection.RawWorldY + 3 && moved.Actor.FightState == 1, "actual_source_newworld_and_fight");
        Check(!server.Npc.WorldMemberships().Single(w => w.Map == 100).Actors.Contains(1) && server.Npc.WorldMemberships().Single(w => w.Map == selection.Map).Actors.Contains(1), "real_travel_membership");
        var snapshot = (await Combat(client)).Snapshot!;
        Check(snapshot.Entities.Count == 1 && snapshot.Entities[0].CanTalk && snapshot.Player!.Hp == expectedHp, "normal_arrival_spawns_actual_target");
    }
    private async Task StartFight(TcpFixture client)
    {
        var snapshot = (await Combat(client)).Snapshot!; var entity = snapshot.Entities.Single(e => e.Kind == "main");
        var menu = (await client.Call(WantedCombatOp.OpenTarget, Target(snapshot, entity))).Json<WantedCombatReply>();
        var choice = new WantedCombatChooseRequest { ProfileGeneration = menu.Snapshot!.ProfileGeneration,
            ProfileRevision = menu.Snapshot.ProfileRevision, CombatRevision = menu.Snapshot.CombatRevision,
            EntityId = entity.EntityId, EntityGeneration = entity.EntityGeneration, Session = menu.Dialogue!.Session,
            DialogueRevision = menu.Dialogue.Revision, Option = menu.Dialogue.Options[0].Token };
        var result = (await client.Call(WantedCombatOp.ChooseTarget, choice)).Json<WantedCombatReply>();
        Check(result.Accepted && result.Saved && result.Snapshot!.Entities.Single().Status == "fighting", "actual_original_target_choice_starts_combat");
    }
    private async Task Down(BusinessServer server, TcpFixture client, WarrantClock clock, bool earned = false)
    {
        await StartFight(client);
        var fighting = await Recovery(client);
        Check(!fighting.State!.CanRecover && Rejected(await client.Call(WantedRecoveryOp.Recover, RecoverRequest(fighting.State))), "living_in_combat_recovery_rejected");
        if (earned)
        {
            for (int attempts = 0; ; attempts++)
            {
                var snapshot = (await Combat(client)).Snapshot!; var main = snapshot.Entities.Single(e => e.Kind == "main");
                if (main.Status == "dead") break;
                Check(attempts < 8 && snapshot.Player!.Hp == 1, "bounded_real_main_death_before_npc_cadence");
                var reply = (await client.Call(WantedCombatOp.Attack, Target(snapshot, main))).Json<WantedCombatReply>();
                Check(reply.Accepted && reply.Saved, "real_player_attack_for_prior_source_award");
                clock.Advance(TimeSpan.FromMilliseconds(600));
            }
            var beforeDown = (await Combat(client)).Snapshot!;
            Check(beforeDown.Player!.Experience == 88852 && (await Lifecycle(client)).State!.Tasks[1100] == 2 && beforeDown.Entities.Count(e => e.Kind == "companion") == 3,
                "main_death_source_earns_experience_and_state2_before_player_down");
        }
        for (int attempts = 0; ; attempts++)
        {
            var snapshot = (await Combat(client)).Snapshot!;
            if (snapshot.Player!.Hp == 0) break;
            Check(attempts < 30, "bounded_actual_npc_damage_to_zero");
            clock.Advance(TimeSpan.FromMilliseconds(1600)); await Task.Delay(130);
        }
        var player = server.Store.State.WantedCombat!.Players[1];
        Check(player.Status == "downed" && player.Events.Any(e => e.Actor == "target" && e.Kind == "attack" && e.HpBefore > 0 && e.HpAfter == 0), "actual_authoritative_target_hp_attack_caused_downing");
    }
}

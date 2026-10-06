using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.PlayerGrowth;
using Jianxia2.BusinessHost.WantedQuest;
using Jianxia2.Shared;

// Every initial value is a NEW stopped fixture observation, not a recovered default.
internal sealed class GrowthFixture(string root, string maps, string path, string mode = "exact")
{
    internal const long Cost = 477764379, Next = 554206680, PotentialBefore = 37, Award87 = 87 * 87 * 12;
    internal readonly ExperienceFixture Experience = new(root, maps, path,
        new ExperienceCase(mode, mode == "insufficient" ? Cost - 1 : mode == "surplus" ? Cost + 12345 : Cost, 0));
    internal string Root => root;
    internal string Maps => maps;
    internal string SavePath => path;
    internal string Mode => mode;
    internal string First => Experience.First;
    internal string Password => Experience.Password;
    internal long Balance => Experience.Case.Before;
    internal long Remaining => Balance - Cost;
    internal bool Eligible => mode is not ("insufficient" or "forbidden" or "unknown");
    internal string GrowthRoot => Path.Combine(root, "server-business/ModernLua/data/player-growth");
    internal BusinessServer Server(TimeProvider clock) => new(new(Experience.Data, path, maps, 0,
        WantedSourceRoot: mode.StartsWith("mixed-", StringComparison.Ordinal) ? Path.Combine(root, "server-business/Online/WantedQuest/Sources") : null,
        WantedCatalogRoot: mode.StartsWith("mixed-", StringComparison.Ordinal) ? Path.Combine(root, "server-business/Online/MonsterConfiguration/Sources") : null,
        WantedTurnInRoot: mode.StartsWith("mixed-", StringComparison.Ordinal) ? Experience.Lifecycle : null,
        WantedLifecycleRoot: Experience.Lifecycle, WantedCombatConfig: Experience.ConfigPath,
        WantedDeathSourceRoot: Experience.Death, WantedExperienceRoot: Experience.ExperienceRoot,
        WantedWarrantRoot: mode == "warrant" ? Path.Combine(Experience.Lifecycle, "WarrantSources") : null,
        PlayerGrowthRoot: GrowthRoot), clock);
    internal Task<TcpFixture> Login(BusinessServer server, uint actor = 1) => Experience.Login(server, actor);
    internal void SourceDraws(BusinessServer server) => Experience.SourceDraws(server);
    internal TrustedPlayerGrowthImport Import(BusinessStore store, TimeProvider clock, string subData = "number")
    {
        var actor = store.State.Gameplay.Actors[1]; var lifecycle = store.State.WantedLifecycles[1];
        var combat = store.State.WantedCombat!.Players[1];
        return new() { Version = 1, Players = [new() {
            CharacterId = 1, CharacterGeneration = 1, ProfileGeneration = lifecycle.ProfileGeneration,
            ExpectedActorRevision = actor.Revision, ExpectedLifecycleRevision = lifecycle.Revision,
            ExpectedCombatRevision = combat.Revision, Potential = PotentialBefore,
            Policy = new() { Version = 1, Id = PlayerGrowthPolicy.Contract,
                Provenance = "NEW isolated declared base stats with gains MaxHp120 Attack12 Hit10 Dodge2 Defense1; not original GS refresh",
                RefreshPolicy = PlayerGrowthPolicy.Refresh, EffectPolicy = PlayerGrowthPolicy.Effects,
                SetBytePolicy = PlayerGrowthPolicy.BytePolicy, TriggerPolicy = PlayerGrowthPolicy.TimerPolicy,
                TimePolicy = PlayerGrowthPolicy.ClockPolicy, TriggerDelayMilliseconds = 1000, BaseProfile = combat.Profile,
                MaxHpGain = 120, AttackGain = 12, HitGain = 10, DodgeGain = 2, FixedDefenseGain = 1 },
            Context = new() { ProvenanceKind = "new-test-fixture",
                Observation = "NEW explicit stopped fixture task values and native context, no original production facts inferred",
                UpgradeForbidden = mode == "forbidden", PkEnmity = 0,
                Tasks = new() { [3510] = 23, [1538] = 0x01020304, [2499] = clock.GetUtcNow().ToUnixTimeSeconds() - 10 },
                ActorNpcIndex = 1, BehaviorStatus = 17, EquippedBookIndex = 7,
                OwnedBook = new("new-fixture-book-1", 1, 1, 7, 11, "NEW isolated owned equipped book with explicit observed subdata"),
                BookSubDataKind = subData, BookSubDataBoolean = subData == "true", BookSubDataNumber = 0,
                ReadSpeed = 3, InitialEffectsEmpty = true, ExistingTrigger2024 = false, NextTriggerHandle = 1 }
        }] };
    }
    internal async Task Seed(TimeProvider clock, string subData = "number")
    {
        await Experience.Seed();
        if (mode == "unknown") return;
        using var store = new BusinessStore(path, WantedLifecycleWorlds.All);
        if (mode == "warrant") { store.State.Gameplay.Actors[1].Travel!.FightState = 0; store.State.Gameplay.Actors[1].Revision++; }
        if (mode == "combat-boundary")
        {
            var player = store.State.WantedCombat!.Players[1];
            player.Hp = 1; player.AttackRng = 1; player.ProbabilityRng = 1;
            player.Profile = player.Profile with { Id = "new-growth-boundary-player-v1",
                Provenance = "NEW isolated growth refusal input: living HP1, Dodge1 and explicit seed1 for a genuine production NPC downing", Stats = player.Profile.Stats with { Dodge = 1 } };
        }
        if (mode == "revision-boundary") store.State.Gameplay.Actors[1].Revision = WantedLifecycleService.MaximumRevision - 16;
        if (mode == "cooldown-boundary") store.State.WantedCombat!.Players[1].NextPlayerAttackUtc = clock.GetUtcNow().AddMinutes(1);
        store.Save();
        var input = Import(store, clock, subData);
        if (mode == "pk-boundary") input = input with { Players = [input.Players[0] with { Context = input.Players[0].Context with { PkEnmity = 1 } }] };
        if (mode == "potential-boundary") input = input with { Players = [input.Players[0] with { Potential = int.MaxValue - 10L }] };
        if (subData == "true") input = input with { Players = [input.Players[0] with { Context = input.Players[0].Context with { BookSubDataKind = "boolean", BookSubDataBoolean = true } }] };
        if (subData == "false") input = input with { Players = [input.Players[0] with { Context = input.Players[0].Context with { BookSubDataKind = "boolean", BookSubDataBoolean = false } }] };
        store.ImportPlayerGrowth(input, Experience.Catalog);
        if (mode == "warrant") store.ImportWantedWarrantVip(new() {
            Version = 1, ProvenanceKind = "new-test-fixture",
            ProvenanceDescription = "NEW isolated exact known VIP observations for growth and actual source warrant composition; no unknown entitlement granted",
            Observations = [new() { CharacterId = 1, CharacterGeneration = 1,
                ProfileGeneration = store.State.WantedLifecycles[1].ProfileGeneration,
                ObservationVersion = 1, ObservationRevision = 1, Task1300 = 0,
                Task1301 = checked((int)clock.GetUtcNow().ToUnixTimeSeconds() + 7200),
                ClockPolicyId = "new-utc-unix-seconds-int32-v1", ObservedAtUtc = clock.GetUtcNow() }] });
        if (mode.StartsWith("mixed-", StringComparison.Ordinal))
        {
            // Explicit NEW passive legacy actor2, separate from canonical actor1.
            // Its old logical target is a compatibility input, never the actual
            // canonical target used by the growth/reward workflow.
            store.State.WantedLifecycles.Remove(2); store.State.WantedCombat!.Players.Remove(2); store.Save();
            var catalog = Jianxia2.BusinessHost.MonsterConfiguration.WantedKillerCatalog.Load(Path.Combine(root, "server-business/Online/MonsterConfiguration/Sources"));
            var assignment = GrowthLegacyData.Assignments(catalog); assignment.Assignments.RemoveAll(a => a.CharacterId != 2);
            store.ImportWanted(assignment, catalog);
            store.ImportWantedTurnIn(GrowthLegacyData.TurnIns(store.State), Experience.Lifecycle);
        }
    }
    internal static void RequireCompleted(PlayerGrowthReply reply, long experience, bool timer = true, bool reads = true)
    {
        var p = reply.Combat?.Player; var g = reply.State;
        if (!reply.Saved || g is not { Level: 87, Potential: 48, ArithmeticApplied: true, CallbackCompleted: true, Phase: "Completed", CanUpgrade: false } ||
            g.Experience != experience || g.NextLevelExperience != Next || reply.Actor is not { Level: 87 } || p is not { Level: 87, MaxHp: 1620 } ||
            p.Experience != experience || p.NextLevelExperience != Next || p.Stats.MaxHp != 1620 || p.ProfileId != PlayerGrowthPolicy.Contract ||
            g.Tasks[3510] != 23 || g.Tasks[1538] != 0x01020300 || g.Effects.Count != 2 ||
            !g.Effects.Any(e => e.Name == "state_destiny_attack_point_add" && e.Amount == 97 && e.SourceId == 122745) ||
            !g.Effects.Any(e => e.Name == "state_ignore_poison_damage" && e.Amount == 100 && e.SourceId == 222890) ||
            timer && (g.Timer?.Phase != "Completed" || g.ReadSpeed != (reads ? 9999999 : 3)))
            throw new InvalidOperationException("fixture_growth_terminal_failed");
        if (reply.Actor.Revision != g.ActorRevision || reply.Lifecycle?.Revision != g.LifecycleRevision ||
            reply.Combat!.CombatRevision != g.CombatRevision || reply.Combat.ProfileRevision != g.LifecycleRevision)
            throw new InvalidOperationException("fixture_growth_snapshot_inconsistent");
    }
    internal static async Task<PlayerGrowthReply> State(TcpFixture client) =>
        (await client.Call(PlayerGrowthOp.StateRequest, new PlayerGrowthStateRequest())).Json<PlayerGrowthReply>();
    internal static PlayerGrowthRequest Request(PlayerGrowthStateView g, string id = "") => new() {
        RequestId = id, ProfileGeneration = g.ProfileGeneration, Revision = g.Revision,
        ActorRevision = g.ActorRevision, LifecycleRevision = g.LifecycleRevision, CombatRevision = g.CombatRevision };
}

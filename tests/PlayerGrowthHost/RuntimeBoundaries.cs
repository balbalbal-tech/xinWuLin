using Jianxia2.BusinessHost;
using Jianxia2.Shared;

internal sealed partial class GrowthSuite
{
    private async Task RuntimeBoundaries()
    {
        foreach (var (mode, code) in new[] { ("pk-boundary", "player_growth_pk_unsupported"),
            ("potential-boundary", "player_growth_potential_budget"), ("revision-boundary", "player_growth_revision_budget"),
            ("cooldown-boundary", "player_growth_combat_busy") })
        {
            var fixture = Fixture(mode, mode); var clock = new CombatClock(); await fixture.Seed(clock);
            await using var server = fixture.Server(clock); await server.StartAsync(); await using var client = await fixture.Login(server);
            var state = await GrowthFixture.State(client); string before = Bytes(server.Store.State);
            var result = (await client.Call(PlayerGrowthOp.Upgrade, GrowthFixture.Request(state.State!))).Json<PlayerGrowthReply>();
            Check(!result.Accepted && result.Saved && result.Code == code && before == Bytes(server.Store.State), "actual_tcp_boundary_atomic_" + mode);
            Check(result.Actor!.Level == 86 && result.Combat!.Player!.Experience == GrowthFixture.Cost, "boundary_retains_actual_level_exp_" + mode);
        }
    }
    private async Task CombatBoundary()
    {
        var fixture = Fixture("combat-boundary", "combat-boundary"); var clock = new CombatClock(); await fixture.Seed(clock);
        await using var server = fixture.Server(clock); fixture.SourceDraws(server); await server.StartAsync(); await using var client = await fixture.Login(server);
        Check((await GrowthFixture.State(client)).State!.CanUpgrade, "living_hp1_initial_growth_eligible");
        var menu = await Officer(client);
        var accepted = (await client.Call(WantedLifecycleOp.Choose, Choice(menu, menu.Dialogue!.Options[0], "boundary-source-accept"))).Json<WantedLifecycleReply>();
        Check(accepted.ScriptSucceeded && accepted.Saved, "boundary_genuine_source_acceptance");
        CombatFixture.Arrive(server); var combat = (await Combat(client)).Snapshot!; var entity = combat.Entities.Single();
        var opened = (await client.Call(WantedCombatOp.OpenTarget, Target(combat, entity))).Json<WantedCombatReply>();
        var started = (await client.Call(WantedCombatOp.ChooseTarget, new WantedCombatChooseRequest {
            ProfileGeneration = opened.Snapshot!.ProfileGeneration, ProfileRevision = opened.Snapshot.ProfileRevision,
            CombatRevision = opened.Snapshot.CombatRevision, EntityId = entity.EntityId, EntityGeneration = entity.EntityGeneration,
            Session = opened.Dialogue!.Session, DialogueRevision = opened.Dialogue.Revision, Option = opened.Dialogue.Options[0].Token
        })).Json<WantedCombatReply>();
        Check(started.Accepted && started.Snapshot!.Entities.Single().Status == "fighting", "boundary_actual_source_starts_fight");
        async Task Deny(string code)
        {
            var state = await GrowthFixture.State(client); string before = Bytes(server.Store.State);
            var result = (await client.Call(PlayerGrowthOp.Upgrade, GrowthFixture.Request(state.State!))).Json<PlayerGrowthReply>();
            Check(!result.Accepted && result.Saved && result.Code == code && before == Bytes(server.Store.State), "real_boundary_refusal_" + code);
        }
        await Deny("player_growth_source_pending");
        for (int n = 0; (await Combat(client)).Snapshot!.Player!.Hp > 0; n++)
        {
            Check(n < 20, "bounded_real_npc_downing"); clock.Advance(TimeSpan.FromMilliseconds(1501)); await Task.Delay(150);
        }
        Check(server.Store.State.WantedCombat!.Players[1].Status == "downed" &&
            server.Store.State.Gameplay.Actors[1].Level == 86 && server.Store.State.Gameplay.Actors[1].Potential == 37,
            "actual_npc_damage_downed_player_without_growth");
        await Deny("player_growth_player_not_alive");
    }
}

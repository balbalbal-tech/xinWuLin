using Jianxia2.BusinessHost;
using Jianxia2.Shared;

internal sealed partial class GrowthSuite
{
    private async Task WantedAfterGrowth(GrowthFixture fixture, BusinessServer server, TcpFixture client, CombatClock clock)
    {
        var idle = (await Lifecycle(client)).State!;
        Check(idle.Tasks[1100] == 0 && idle.Selection is null && (await Combat(client)).Snapshot!.Entities.Count == 0,
            "growth_does_not_invent_wanted_task_or_entity");
        var menu = await Officer(client);
        var accepted = (await client.Call(WantedLifecycleOp.Choose, Choice(menu, menu.Dialogue!.Options[0], "after-growth-accept"))).Json<WantedLifecycleReply>();
        Check(accepted.ScriptSucceeded && accepted.Saved && accepted.State!.Stage == "waiting-arrival", "actual_source_acceptance_after_growth");
        if (fixture.Mode == "warrant") await WarrantTravel(fixture, server, client);
        else CombatFixture.Arrive(server);
        var snapshot = (await Combat(client)).Snapshot!; var main = snapshot.Entities.Single();
        Check(snapshot.Player is { Level: 87, MaxHp: 1620 } && snapshot.Player.Stats.AttackMinimum == 169,
            "next_encounter_uses_actual_new_level_and_refreshed_attack");
        var dialogue = (await client.Call(WantedCombatOp.OpenTarget, Target(snapshot, main))).Json<WantedCombatReply>();
        var started = (await client.Call(WantedCombatOp.ChooseTarget, new WantedCombatChooseRequest {
            ProfileGeneration = dialogue.Snapshot!.ProfileGeneration, ProfileRevision = dialogue.Snapshot.ProfileRevision,
            CombatRevision = dialogue.Snapshot.CombatRevision, EntityId = main.EntityId, EntityGeneration = main.EntityGeneration,
            Session = dialogue.Dialogue!.Session, DialogueRevision = dialogue.Dialogue.Revision, Option = dialogue.Dialogue.Options[0].Token
        })).Json<WantedCombatReply>();
        Check(started.Accepted && started.Snapshot!.Entities.Single().Status == "fighting", "real_target_source_starts_combat_after_growth");
        bool mainReward = false, hit = false; int attempts = 0;
        while (true)
        {
            snapshot = (await Combat(client)).Snapshot!;
            var target = snapshot.Entities.FirstOrDefault(e => e.Status == "fighting"); if (target is null) break;
            Check(++attempts < 200 && snapshot.Player!.Hp > 0, "bounded_actual_new_profile_combat");
            clock.Advance(TimeSpan.FromMilliseconds(600)); snapshot = (await Combat(client)).Snapshot!;
            target = snapshot.Entities.Single(e => e.EntityId == target.EntityId);
            var packet = await client.Call(WantedCombatOp.Attack, Target(snapshot, target));
            if (packet.Opcode == Op.Result) { Check(packet.Json<ActionResult>().Error is "wanted_attack_cooldown" or "wanted_combat_revision_stale", "bounded_combat_concurrency"); continue; }
            var attack = packet.Json<WantedCombatReply>();
            if (!attack.Accepted) { Check(attack.Code is "wanted_attack_cooldown" or "wanted_combat_revision_stale", "bounded_combat_revision_retry"); continue; }
            Check(attack.Saved && attack.Snapshot!.Player is { Level: 87, MaxHp: 1620 }, "actual_attack_persists_new_level_and_stats");
            hit |= attack.Events.Any(e => e.Actor == "player" && e.Kind == "attack" && e.HpAfter < e.HpBefore);
            if (!mainReward && attack.Snapshot!.Entities.Single(e => e.Kind == "main").Status == "dead")
            {
                mainReward = true;
                Check(attack.Snapshot.Player!.Experience == fixture.Remaining + GrowthFixture.Award87 && GrowthFixture.Award87 != ExperienceCase.Award,
                    "genuine_death_source_awards_90828_from_actual_level87");
                Check(fixture.Experience.LaterSourceActualLevel == 87 && fixture.Experience.LaterSourceExperience == fixture.Remaining + GrowthFixture.Award87,
                    "post_reward_source_GetLevel_sees_real87");
                Check((await Lifecycle(client)).State!.Tasks[1100] == 2 && attack.Snapshot.Entities.Count(e => e.Kind == "companion") == 3,
                    "actual_source_death_creates_companions_and_completes_task");
                var effect = server.Store.State.WantedLifecycles[1].Events.Single(e => e.Kind == "ModifyExp");
                Check(effect.Value == GrowthFixture.Award87 && effect.Text.Contains("actualLevel=87", StringComparison.Ordinal), "source_reward_receipt_binds_actual87");
            }
        }
        Check(hit && mainReward && snapshot.Entities.All(e => e.Status == "dead" && e.Hp == 0), "main_and_companions_die_through_real_attack_arithmetic");
        menu = await Officer(client);
        var turnedIn = (await client.Call(WantedLifecycleOp.Choose, Choice(menu, menu.Dialogue!.Options.Single(o => o.Text == "我已经杀了"), "after-growth-turn-in"))).Json<WantedLifecycleReply>();
        Check(turnedIn.ScriptSucceeded && turnedIn.Saved && turnedIn.State is { Stage: "completed", Cash: 1254567, Reputation: 17 } &&
            turnedIn.State.Tasks[1100] == 0 && turnedIn.State.InventoryItems.Count == 1, "actual_source_officer_turn_in_retains_existing_rewards");
        Check(server.Store.State.Gameplay.Actors[2].Level == 86 && server.Store.State.Gameplay.Actors[2].Potential is null &&
            server.Store.State.WantedCombat!.Players[2].Experience == 100, "foreign_actor_untouched_by_growth_and_reward");
    }
}

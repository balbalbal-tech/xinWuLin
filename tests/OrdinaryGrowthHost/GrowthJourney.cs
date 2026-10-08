using System.Text.Json;
using Jianxia2.Client.Business;
using Jianxia2.Shared;
internal sealed partial class OrdinaryGrowthHostSuite
{
    private async Task<OrdinaryGrowthReply> Growth(TrainingHostWire client, ushort opcode, Versioned intent)
    {
        var packet = await client.Call(opcode, intent);
        if (!OrdinaryGrowthEnvelope.TryReply(packet, out var reply)) throw new InvalidOperationException("growth_production_client_decoder:" + System.Text.Encoding.UTF8.GetString(packet.Payload));
        return reply;
    }
    private async Task<OrdinaryGrowthRequest> Grow(TrainingHostFixture f, TrainingHostWire c, uint character, string gender)
    {
        var player = f.Host.Store.State.AdventurePlayers[character]; var actor = f.Host.Store.State.Gameplay.Actors[character];
        string inventory = JsonSerializer.Serialize(player.Inventory), tasks = JsonSerializer.Serialize(player.Tasks), town = JsonSerializer.Serialize(player.StarterTown);
        int hp = player.Hp, maxHp = player.MaxHp;
        Check(actor.Level == 1 && player.Experience == 1110 && actor.Potential == 0 && actor.Economy!.Cash == 850, "real278 growth starting authority");
        var view = await Growth(c, OrdinaryGrowthOp.StateRequest, new EmptyRequest());
        Check(view.State is { CanUpgrade: true, Level: 1, Experience: 1110, NextCost: 10 }, "fresh source cost projected");
        foreach (string field in new[] { "playerId", "experience", "level", "potential", "hp", "cost" })
        {
            string id = Guid.NewGuid().ToString("N");
            var result = await c.Raw(OrdinaryGrowthOp.Upgrade, JsonSerializer.Serialize(new Dictionary<string, object> { ["version"] = 1, ["requestId"] = id,
                ["generation"] = view.State!.Generation, ["expectedActorRevision"] = view.State.ActorRevision, ["expectedPlayerRevision"] = view.State.PlayerRevision, [field] = 999 }));
            Check(result.Opcode == Op.Result && !result.Json<ActionResult>().Success && actor.Level == 1 && player.Experience == 1110, "server rejects injected upgrade field:" + field);
        }
        OrdinaryGrowthRequest last = null!;
        for (int target = 2; target <= 8; target++)
        {
            view = await Growth(c, OrdinaryGrowthOp.StateRequest, new EmptyRequest());
            var state = view.State!;
            last = new() { RequestId = Guid.NewGuid().ToString("N"), Generation = state.Generation, ExpectedActorRevision = state.ActorRevision, ExpectedPlayerRevision = state.PlayerRevision };
            var rejected = await Growth(c, OrdinaryGrowthOp.Upgrade, last with { RequestId = Guid.NewGuid().ToString("N"), ExpectedPlayerRevision = state.PlayerRevision - 1 });
            Check(!rejected.Accepted && rejected.Code == "ordinary_growth_revision_stale", "TCP stale experience fence:" + target);
            var bought = await Growth(c, OrdinaryGrowthOp.Upgrade, last);
            Check(bought.Accepted && bought.Saved && !bought.WasReplay && bought.State is { PendingTimer: true } after && after.Level == target &&
                after.Experience == state.Experience - state.NextCost && after.Potential == state.Potential + 3, "actual ordinary manual source purchase:" + target);
            var repeated = await Growth(c, OrdinaryGrowthOp.Upgrade, last);
            Check(repeated.Accepted && repeated.WasReplay && repeated.State!.Level == target && repeated.State.Experience == bought.State!.Experience, "same bytes lostreply replay:" + target);
            var blocked = await Growth(c, OrdinaryGrowthOp.Upgrade, new OrdinaryGrowthRequest { Generation = state.Generation,
                ExpectedActorRevision = bought.State!.ActorRevision, ExpectedPlayerRevision = bought.State.PlayerRevision });
            Check(!blocked.Accepted && blocked.Code == "ordinary_growth_timer_pending", "doubleclick next request pending timer gate:" + target);
            f.Clock.Advance(TimeSpan.FromMilliseconds(1000));
            for (int i = 0; i < 30; i++)
            {
                await Task.Delay(120); view = await Growth(c, OrdinaryGrowthOp.StateRequest, new EmptyRequest());
                if (!view.State!.PendingTimer) break;
            }
            Check(view.State is { PendingTimer: false } && player.OrdinaryGrowth!.Receipts[^1].Timer.Completed, "real scheduler completed one source timer:" + target);
            var story = await StoryState(c);
            Check(story.State!.Revision == view.State!.PlayerRevision && story.State.Level == target && story.State.Experience == view.State.Experience, "story sees canonical level/EXP after growth:" + target);
        }
        Check(view.State is { Level: 8, Experience: 146, Potential: 21, NextCost: 643, CanUpgrade: false, Code: "ordinary_growth_experience_insufficient" }, "real earned journey reaches8 with146EXP21potential");
        var cap = await Growth(c, OrdinaryGrowthOp.Upgrade, new OrdinaryGrowthRequest { Generation = view.State!.Generation,
            ExpectedActorRevision = view.State.ActorRevision, ExpectedPlayerRevision = view.State.PlayerRevision });
        Check(!cap.Accepted && cap.Code == "ordinary_growth_experience_insufficient", "real8→9 insufficient source EXP");
        Check(actor.Economy!.Cash == 850 && player.Hp == hp && player.MaxHp == maxHp && inventory == JsonSerializer.Serialize(player.Inventory) &&
            tasks == JsonSerializer.Serialize(player.Tasks) && town == JsonSerializer.Serialize(player.StarterTown), "growth preserves actual town history owned inventory HP cash");
        Check(actor.Skills.Count == 0 && !f.Host.Store.State.PlayerGrowth.ContainsKey(character) && !f.Host.Store.State.ActiveSkills.ContainsKey(character) &&
            !f.Host.Store.State.CombatSkills.ContainsKey(character), "no legacy parallel authority or maturedQA skill adoption");
        File.WriteAllText(Path.Combine(report, gender + "-earned-growth.json"), JsonSerializer.Serialize(new { Gender = gender, Source = "fresh-account real TCP261–278 and manual1–8",
            State = view.State, Cash = actor.Economy.Cash, Hp = hp, MaxHp = maxHp, FullOriginalSkillCount = 0, SourceLuaExecuted = true,
            NormalOriginalGsExecuted = false, CompletedTimers = player.OrdinaryGrowth!.Receipts.Count(r => r.Timer.Completed) }, new JsonSerializerOptions { WriteIndented = true }));
        Console.WriteLine("PASS " + gender + " genuine261–278 EXP earned, manual1→8 and seven source Lua callbacks/timers");
        return last;
    }
}

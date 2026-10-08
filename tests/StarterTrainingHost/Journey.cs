using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Shared;
using StoryReply = Jianxia2.Shared.StarterStoryReply;

internal sealed partial class StarterTrainingSuite
{
    private async Task<StoryReply> OrdinaryChain(TrainingHostFixture fixture, TrainingHostWire client, string gender)
    {
        await WalkNpc(fixture, client, "yesou"); var story = await Open(client, "yesou");
        story = await Story(client, StarterStoryOp.Accept, Intent(story, 261)); Check(story.Accepted, "ordinary accept261");
        story = await Story(client, StarterStoryOp.Finish, Intent(story, 261)); Check(story.Accepted, "ordinary finish261");
        story = await Story(client, StarterStoryOp.Accept, Intent(story, 262)); Check(story.Accepted, "ordinary accept262");
        await WalkNpc(fixture, client, "weapons"); story = await Open(client, "weapons");
        story = await Story(client, StarterStoryOp.Finish, Intent(story, 262)); Check(story.Accepted, "ordinary finish262");
        story = await Story(client, StarterStoryOp.Accept, Intent(story, 263)); Check(story.Accepted, "ordinary accept263");
        await Reject(fixture, client, StarterStoryOp.Finish, Intent(story, 263), "starter_equipment_required");
        var weapon = story.State!.Items.Single();
        story = await Story(client, StarterStoryOp.Equip, new StarterStoryEquipmentRequest
        { Session = story.InventoryContext!.Session, ExpectedRevision = story.State.Revision, InstanceId = weapon.InstanceId, ItemGeneration = weapon.Generation, EquipmentSlot = 2 });
        Check(story.Accepted && story.State!.Items.Single().EquipmentSlot == 2, "actual task262 weapon equipped");
        story = await Story(client, StarterStoryOp.Finish, Intent(story, 263)); Check(story.Accepted, "ordinary finish263");
        string clothes = gender == "female" ? "womens-clothing" : "mens-clothing";
        (int Task, string From, string To)[] steps =
        [
            (gender == "female" ? 265 : 264, "weapons", clothes),
            (gender == "female" ? 267 : 266, clothes, "accessories"),
            (268, "accessories", "medicine"), (269, "medicine", "general-store"),
            (270, "general-store", "yesou"), (271, "yesou", "city-guard"), (272, "city-guard", "martial-teacher")
        ];
        foreach (var step in steps)
        {
            await WalkNpc(fixture, client, step.From); story = await Open(client, step.From);
            story = await Story(client, StarterStoryOp.Accept, Intent(story, step.Task)); Check(story.Accepted, "ordinary source accept" + step.Task);
            await WalkNpc(fixture, client, step.To); story = await Open(client, step.To);
            story = await Story(client, StarterStoryOp.Finish, Intent(story, step.Task)); Check(story.Accepted, "ordinary source finish" + step.Task);
        }
        Check(story.State is { Experience: 310, Cash: 200, Level: 1, Task3359: 10 }, "legitimate source261-272 totals");
        Check(story.State!.Items.Count == 4 && story.State.Tasks.Where(t => t.TaskId != 273).All(t => t.Completed), "ordinary inventory and exact gender branch complete");
        Console.WriteLine("PASS " + gender + " normal creation, actual equipment and full261-272 movement/contact");
        return story;
    }
    private async Task Journey(string gender, bool detailed)
    {
        var auth = TrainingHostFixture.Credentials(); uint character;
        string save = Path.Combine(temporary, "journey-" + gender), inventory = "";
        long clockTicks = 0; StarterTrainingAttackRequest firstRequest; StarterTrainingState partial;
        await using (var fixture = new TrainingHostFixture(root, maps, save, initialClockTicks: clockTicks))
        {
            await fixture.Host.StartAsync(); await using var client = await fixture.Register(auth);
            var intent = TrainingHostFixture.Intent(gender == "female" ? "木桩女侠" : "木桩男客");
            if (gender == "female") intent = intent with { Gender = "female", AppearanceId = AdventureInitialPolicy.FemaleAppearanceId,
                PolicyId = AdventureInitialPolicy.FemaleId, PolicyVersion = AdventureInitialPolicy.FemaleVersion };
            var created = await TrainingHostFixture.Create(client, intent); Check(created.Accepted && created.Saved, "normal authenticated " + gender + " creation");
            character = created.CharacterId; await TrainingHostFixture.Select(client, character);
            var initial = await Training(client);
            Check(!initial.Adopted && !initial.QuestAccepted && !initial.QuestCompleted && initial.KillCount == 0, "fresh normal actor has no273 progress");
            await Reject(fixture, client, StarterTrainingOp.Attack, new StarterTrainingAttackRequest
            { Session = initial.Session, ExpectedRevision = initial.Revision, TargetId = 1, TargetGeneration = 1 }, "starter_training_quest_required", "starter_training_session_stale");
            var story = await OrdinaryChain(fixture, client, gender);
            inventory = JsonSerializer.Serialize(fixture.Host.Store.State.AdventurePlayers[character].Inventory, BusinessStore.Json);
            if (detailed) await NegativeReserve(fixture, client, character, false);
            story = await Open(client, "martial-teacher");
            var accept = Intent(story, 273);
            if (detailed) await FailedStorySave(fixture, client, StarterStoryOp.Accept, accept);
            story = await Story(client, StarterStoryOp.Accept, accept with { RequestId = Guid.NewGuid().ToString("N") });
            Check(story.Accepted && story.Saved && story.State is { Experience: 310, Cash: 200, Task3359: 11 }, "source273 acceptance changes counter only");
            var player = fixture.Host.Store.State.AdventurePlayers[character];
            Check(player.Tasks[2968] == 273 && player.Tasks[2978] == 256 && player.Tasks[2988] == 0 && player.Tasks[2998] == 0,
                "source trigger1806 count byte2 one and initially clear completion flag");
            Check(player.StarterTraining is { TriggerTemplateId: 1806, TriggerCustomId: 6731, MainTaskNew11B: 1 }, "canonical acceptance owns exact source trigger and statistic");
            if (detailed) PersistenceTampering(fixture, character, false);
            var state = await Training(client);
            Check(state.Adopted && state.QuestAccepted && !state.QuestCompleted && !state.TriggerCompleted && state.RequiredKills == 3 && state.KillCount == 0,
                "accepted273 owns actual three-death objective");
            Check(state.PolicyId == "starter-training-targets-v1" && state.AttackDamage == 10 && state.AttackCooldownMs == 700 && state.Targets.Count == 3 &&
                state.Targets.Select(t => t.TargetId).Distinct().Count() == 3 && state.Targets.All(t => t.Name == "新手练功木桩" && t.Hp == 30 && t.MaxHp == 30 && !t.DeathCredited && t.GsMap == 100),
                "explicit NEW targets30HP damage10 cooldown700 and source quest target name");
            await Reject(fixture, client, StarterStoryOp.Finish, Intent(story, 273), "starter_training_objective_required", "starter_trigger_required");
            if (detailed) await AuthorityBeforeDamage(fixture, client, character);
            state = await Training(client); await Walk(fixture, client, state.Targets.Single(t => t.TargetId == 1).Position, "training-target1");
            state = await Training(client);
            if (detailed) await FailedAttackSave(fixture, client, AttackIntent(state, 1));
            state = await Training(client); firstRequest = AttackIntent(state, 1);
            int observed = client.Observed.Count;
            var first = (await client.Call(StarterTrainingOp.Attack, firstRequest)).Json<StarterTrainingReply>();
            Check(first.Accepted && first.Saved && first.State!.Targets.Single(t => t.TargetId == 1).Hp == 20 && first.State.KillCount == 0 && !first.State.TriggerCompleted,
                "first real hit leaves20HP without death credit"); committedHits++; partial = first.State!;
            await AssertAttackRevisionHandoff(client, first, observed);
            await Reject(fixture, client, StarterTrainingOp.Attack, AttackIntent(partial, 1), "starter_training_cooldown");
            string replayLedgerBefore = JsonSerializer.Serialize(player.StarterTraining, BusinessStore.Json);
            var replay = (await client.Call(StarterTrainingOp.Attack, firstRequest)).Json<StarterTrainingReply>();
            var requestBytes = client.TrainingRequests.Where(r => r.Id == firstRequest.RequestId).Select(r => r.Payload).ToArray();
            bool exactReplayBytes = requestBytes.Length == 2 && requestBytes[0].SequenceEqual(requestBytes[1]);
            object ReplayFacts(StarterTrainingReply r) => new { r.Accepted, r.Saved, r.WasReplay, r.Code,
                revision = r.State?.Revision, killCount = r.State?.KillCount,
                targets = r.State?.Targets.Select(t => new { t.TargetId, t.Hp, t.DeathCredited }).ToArray() };
            File.WriteAllText(Path.Combine(report, gender + "-attack-replay.json"), JsonSerializer.Serialize(new
            {
                exactReplayBytes, requestCount = requestBytes.Length,
                requestSha256 = requestBytes.Select(b => Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(b)).ToLowerInvariant()).ToArray(),
                first = ReplayFacts(first), repeated = ReplayFacts(replay),
                ledgerUnchanged = replayLedgerBefore == JsonSerializer.Serialize(player.StarterTraining, BusinessStore.Json),
                actualHits = player.StarterTraining!.Hits.Count, actualDeaths = player.StarterTraining.Deaths.Count,
                actualTargetHp = player.StarterTraining.Targets.Select(t => new { t.TargetId, t.Hp }).ToArray()
            }, new JsonSerializerOptions { WriteIndented = true }));
            Check(exactReplayBytes, "same attack retry sends exactly identical production request bytes");
            Check(replay.Accepted && replay.WasReplay && replay.State!.Targets.Single(t => t.TargetId == 1).Hp == 20 && replay.State.KillCount == 0,
                "same request and payload repeat never applies another hit");
            await Reject(fixture, client, StarterTrainingOp.Attack, firstRequest with { TargetId = 2 }, "request_id_payload_conflict");
            if (detailed)
            {
                fixture.Clock.AdjustUtcOnly(TimeSpan.FromMilliseconds(700));
                try { await Reject(fixture, client, StarterTrainingOp.Attack, AttackIntent(await Training(client), 1), "starter_training_cooldown"); }
                finally { fixture.Clock.AdjustUtcOnly(TimeSpan.FromMilliseconds(-700)); }
            }
            NoCombatRewards(fixture, character, inventory, 0);
            clockTicks = fixture.Clock.GetTimestamp();
        }
        await using (var fixture = new TrainingHostFixture(root, maps, save, initialClockTicks: clockTicks))
        {
            await fixture.Host.StartAsync();
            await using var client = await fixture.Login(auth); await TrainingHostFixture.Select(client, character);
            var state = await Training(client);
            Check(state.Targets.Single(t => t.TargetId == 1).Hp == 20 && state.KillCount == 0 && state.NextAttackUnixMs == partial.NextAttackUnixMs,
                "cold restart preserves partial damage and exact pending cooldown");
            Check(state.Session != firstRequest.Session, "cold restart creates fresh owner session");
            await Reject(fixture, client, StarterTrainingOp.Attack, firstRequest, "starter_training_session_stale");
            await Reject(fixture, client, StarterTrainingOp.Attack, AttackIntent(state, 1), "starter_training_cooldown");
            fixture.Clock.Advance(TimeSpan.FromMilliseconds(699)); state = await Training(client);
            await Reject(fixture, client, StarterTrainingOp.Attack, AttackIntent(state, 1), "starter_training_cooldown");
            fixture.Clock.Advance(TimeSpan.FromMilliseconds(1)); state = await Training(client);
            var secondRequest = AttackIntent(state, 1);
            int observed = client.Observed.Count;
            var second = (await client.Call(StarterTrainingOp.Attack, secondRequest)).Json<StarterTrainingReply>();
            Check(second.Accepted && second.State!.Targets.Single(t => t.TargetId == 1).Hp == 10 && second.State.KillCount == 0, "exact700ms cooldown permits next server hit"); committedHits++;
            await AssertAttackRevisionHandoff(client, second, observed);
            var third = await Hit(fixture, client, 1);
            Check(third.State!.KillCount == 1 && !third.State.TriggerCompleted && fixture.Host.Store.State.AdventurePlayers[character].Tasks[2988] == 0,
                "three hits create just one death, never complete three-death trigger");
            var oldReplay = (await client.Call(StarterTrainingOp.Attack, secondRequest)).Json<StarterTrainingReply>();
            Check(oldReplay.WasReplay && oldReplay.State!.Targets.Single(t => t.TargetId == 1).Hp == 0 && oldReplay.State.KillCount == 1,
                "old successful attack replay returns currentHP after newer death");
            await Reject(fixture, client, StarterTrainingOp.Attack, AttackIntent(await Training(client), 1), "starter_training_target_dead");
            if (detailed) await ReplayDuringMovement(fixture, client, secondRequest);
            foreach (int target in new[] { 2, 3 })
            {
                state = await Training(client); await Walk(fixture, client, state.Targets.Single(t => t.TargetId == target).Position, "training-target" + target);
                await Hit(fixture, client, target); await Hit(fixture, client, target);
                if (target == 3 && detailed)
                {
                    fixture.Clock.Advance(TimeSpan.FromMilliseconds(700));
                    await FailedAttackSave(fixture, client, AttackIntent(await Training(client), target));
                }
                var final = await Hit(fixture, client, target);
                Check(final.State!.KillCount == target && final.State.TriggerCompleted == (target == 3), "distinct committed death count:" + target);
                NoCombatRewards(fixture, character, inventory, target);
            }
            state = await Training(client);
            Check(state.Targets.All(t => t.Hp == 0 && t.DeathCredited) && fixture.Host.Store.State.AdventurePlayers[character].Tasks[2988] == 1,
                "third distinct death completes source custom6731 ordinal1 only");
            if (detailed) PersistenceTampering(fixture, character, true);
            clockTicks = fixture.Clock.GetTimestamp();
        }
        await using (var fixture = new TrainingHostFixture(root, maps, save, initialClockTicks: clockTicks))
        {
            await fixture.Host.StartAsync();
            await using var client = await fixture.Login(auth); await TrainingHostFixture.Select(client, character);
            var state = await Training(client);
            Check(state.KillCount == 3 && state.TriggerCompleted && !state.QuestCompleted && state.Targets.All(t => t.Hp == 0 && t.DeathCredited),
                "death ledger and pending turn-in survive second cold restart");
            await Reject(fixture, client, StarterTrainingOp.Attack, AttackIntent(state, 1), "starter_training_target_dead");
            NoCombatRewards(fixture, character, inventory, 3);
            await WalkNpc(fixture, client, "martial-teacher");
            if (detailed)
            {
                await NegativeReserve(fixture, client, character, true);
                await CashOverflow(fixture, client, character);
            }
            var story = await Open(client, "martial-teacher"); var finish = Intent(story, 273) with { RequestId = Guid.NewGuid().ToString("N") };
            if (detailed) await FailedStorySave(fixture, client, StarterStoryOp.Finish, finish);
            finish = finish with { RequestId = Guid.NewGuid().ToString("N") };
            var completed = await Story(client, StarterStoryOp.Finish, finish);
            Check(completed.Accepted && completed.Saved && completed.State is { Experience: 390, Cash: 700, Task3359: 11, Level: 1 }, "actual 武师 turn-in grants exact80EXP500铜 once");
            var sourceRewards = completed.Effects.Where(e => e.Kind is "experience" or "cash").ToArray();
            Check(sourceRewards.Length == 2 && sourceRewards[0] is { Kind: "experience", SourceId: 248, Before: 310, After: 390 } &&
                sourceRewards[1] is { Kind: "cash", SourceId: 252, Before: 200, After: 700 }, "source reward order248EXP then252cash");
            var player = fixture.Host.Store.State.AdventurePlayers[character];
            Check(player.Tasks[2968] == 0 && player.Tasks[2978] == 0 && player.Tasks[2988] == 0 && player.Tasks[2998] == 0 &&
                (player.Tasks[3016] & (1L << 24)) != 0, "source completionbit25 set and all four active slots cleared");
            Check(JsonSerializer.Serialize(player.Inventory, BusinessStore.Json) == inventory && player.Hp == 100 && player.Sect == 0 && player.Route == 0,
                "no drops no incoming damage and no invented faction route or original skill");
            var replay = await Story(client, StarterStoryOp.Finish, finish);
            Check(replay.Accepted && replay.WasReplay && replay.Effects.Count == 0 && replay.State is { Experience: 390, Cash: 700 }, "source reward replay emits no effects and never pays again");
            await Reject(fixture, client, StarterStoryOp.Finish, Intent(replay, 273), "starter_task_completed");
            state = await Training(client);
            Check(state.QuestCompleted && !state.QuestAccepted, "training becomes terminal after source turn-in");
            await Reject(fixture, client, StarterTrainingOp.Attack, AttackIntent(state, 1), "starter_training_quest_required", "starter_training_quest_completed", "starter_training_session_stale");
            if (detailed) await ExpiredAndReplacedOwner(fixture, client, auth, character);
            clockTicks = fixture.Clock.GetTimestamp();
        }
        await using (var fixture = new TrainingHostFixture(root, maps, save, initialClockTicks: clockTicks))
        {
            await fixture.Host.StartAsync();
            await using var client = await fixture.Login(auth); await TrainingHostFixture.Select(client, character);
            var story = await StoryState(client); var state = await Training(client);
            Check(story.State is { Experience: 390, Cash: 700, Task3359: 11 } && state.QuestCompleted && state.KillCount == 3,
                "cold final save preserves exact reward and death ownership");
            await WalkNpc(fixture, client, "martial-teacher"); story = await Open(client, "martial-teacher");
            await Reject(fixture, client, StarterStoryOp.Finish, Intent(story, 273), "starter_task_completed");
        }
    }
    private void NoCombatRewards(TrainingHostFixture fixture, uint id, string inventory, int deaths)
    {
        var player = fixture.Host.Store.State.AdventurePlayers[id]; var actor = fixture.Host.Store.State.Gameplay.Actors[id];
        Check(player.Experience == 310 && actor.Economy!.Cash == 200 && player.Hp == 100 && actor.Level == 1 && player.Sect == 0 && player.Route == 0 && actor.Skills.Count == 0,
            "training death" + deaths + " has no killEXP cash attack damage level school or skill grant");
        Check(JsonSerializer.Serialize(player.Inventory, BusinessStore.Json) == inventory, "training death" + deaths + " has no drop or equipment rewrite");
    }
}

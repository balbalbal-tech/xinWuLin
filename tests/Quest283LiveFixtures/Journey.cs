using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.Shared;

internal sealed partial class StarterTownSuite
{
    private readonly List<object> checkpoints = [];
    private const int ReservedGas = 2;

    internal async Task Run()
    {
        if (OperatingSystem.IsWindows()) throw new PlatformNotSupportedException("private_fixture_unix_only");
        PreparePrivateExport();
        if (Directory.Exists(report) || File.Exists(report)) throw new InvalidOperationException("fresh_report_required");
        Directory.CreateDirectory(report);
        Directory.CreateDirectory(temporary, PrivateDirectoryMode);
        try
        {
            await Journey();
            File.WriteAllText(Path.Combine(report, "report.json"), JsonSerializer.Serialize(new
            {
                schema = "quest283-live-earned-fixtures-v1", passed = true, basicOnly=BasicOnly,
                assertions, movements, movementTicks, committedHits, committedDeaths,
                checkpoints, sdkOrHostRunBySourceAuthor = false,
                fixtureAuthority = BasicOnly?"Fresh authenticated TCP creation, ordinary261-282, actual273 training, public35/36 lessons, five real basic rabbit deaths without LiveRabbit promotion, five actual tail pickups and recipe1 craft/consumption, manual growth. Exact committed save bytes only.":"Fresh authenticated TCP creation, ordinary261-282, actual273 training, public martial-teacher35/36 lessons, real source skill rabbit death, five actual tail pickups and recipe1 craft/consumption, manual growth. Exact committed save bytes only.",
                targetSelection = "Read-only inspection of the server-precommitted tail deck chooses the five tail carriers. This is a white-box fixture preparation strategy, not player-visible loot knowledge. No card/seed/HP/death/receipt/resource edits.",
                limits = new[] { "No283 transaction performed by this generator", "No source/client/production package changes", "No synthetic resources or restored rabbits", "Finite gas; fails instead of refilling", "No Godot run", "No claim of original GS or original story Lua execution" }
            }, new JsonSerializerOptions { WriteIndented = true }));
            Console.WriteLine("PASS private earned282 fixtures L1/L9/L10; 35+36, five surviving rabbits; basicOnly="+BasicOnly+"");
        }
        finally
        {
            // Exported checkpoints are outside this disposable working save.
            if (Directory.Exists(temporary)) Directory.Delete(temporary, true);
        }
    }

    private async Task Journey()
    {
        string save = Path.Combine(temporary, "ordinary");
        var auth = TrainingHostFixture.Credentials();
        await using var f = new TrainingHostFixture(root, maps, save);
        await f.Host.StartAsync();
        await using var c = await f.Register(auth);
        var created = await TrainingHostFixture.Create(c, TrainingHostFixture.Intent("留兔少侠"));
        Check(created.Accepted, "fresh normal character");
        uint id = created.CharacterId;
        await TrainingHostFixture.Select(c, id);
        var story = await OrdinaryChain(f, c, "male");
        story = await Story(c, StarterStoryOp.Accept, Intent(story, 273));
        Check(story.Accepted, "actual273 accepted");
        foreach (int target in new[] { 1, 2, 3 })
        {
            await Walk(f, c, (await Training(c)).Targets.Single(x => x.TargetId == target).Position, "training" + target);
            for (int n = 0; n < 3; n++) await Hit(f, c, target);
        }
        await WalkNpc(f, c, "martial-teacher");
        story = await Open(c, "martial-teacher");
        story = await Story(c, StarterStoryOp.Finish, Intent(story, 273));
        Check(story.Accepted && story.State is { Experience: 390, Cash: 700, Task3359: 11 }, "actual273 source totals");
        await Learn(f, c, id, null);
        await Learn(f, c, id, 36);
        Check(f.Host.Store.State.ActiveSkills[id].Learned.Keys.Order().SequenceEqual(new[] { 35, 36 }), "real35 and36 learned");
        Check((await Combat(c)).Gas == 10, "second lesson shares original gas10 without refill");
        Console.WriteLine("PASS actual273 and public35/36 learning; gas10 retained");
        await Through279(f, c);

        // Observe only: choosing five existing tail carriers avoids spending the
        // finite deck's non-tail rabbits. Every effect still uses public TCP.
        int[] tailTargets = f.Host.Store.State.AdventurePlayers[id].NoviceHunting!.Rabbits
            .Where(r => r.DropsTail).Select(r => r.Id).Order().ToArray();
        Check(tailTargets.Length == 5, "server generated five tail carriers");
        int skillTarget = tailTargets[0];
        await Walk(f, c, (await Hunting(c)).Targets.Single(t => t.TargetId == skillTarget).Position, "skill-tail-rabbit");
        for (int n = 0; n < 4; n++) await Basic(f, c, skillTarget);
        Check((await Hunting(c)).Targets.Single(t => t.TargetId == skillTarget).Hp == 10, "four real basic hits leave HP10");
        if(BasicOnly)await Basic(f,c,skillTarget);else await KillWithSkill(f, c, id, skillTarget);
        await Pickup(c, skillTarget);
        foreach (int rabbit in tailTargets.Skip(1))
        {
            await Walk(f, c, (await Hunting(c)).Targets.Single(t => t.TargetId == rabbit).Position, "tail-rabbit");
            while ((await Hunting(c)).Targets.Single(t => t.TargetId == rabbit).Hp > 0) await Basic(f, c, rabbit);
            await Pickup(c, rabbit);
        }
        var p = f.Host.Store.State.AdventurePlayers[id];
        Check(p.Experience == 1120 && p.NoviceHunting!.Rabbits.Count(r => r.Hp == 0) == 5 &&
            p.NoviceHunting.Rabbits.Count(r => r.Hp == 50) == 5 && p.Inventory.Items.Values.Count(i => i.Name == "兔尾") == 5,
            "five actual deaths give10EXP and five tails; other five rabbits remain untouched");
        await Complete279To282(f, c);
        await WalkNpc(f, c, "storage");
        await Settle(f, c);
        await ExportCheckpoint(f, c, auth, id, "earned282-level1");
        for (int level = 1; level < 10; level++)
        {
            var before = (await c.Call(OrdinaryGrowthOp.StateRequest, new EmptyRequest())).Json<OrdinaryGrowthReply>().State!;
            Check(before.Level == level && before.CanUpgrade && !before.PendingTimer, "genuine growth affordability");
            var result = (await c.Call(OrdinaryGrowthOp.Upgrade, new OrdinaryGrowthRequest
            {
                Generation = before.Generation, ExpectedActorRevision = before.ActorRevision,
                ExpectedPlayerRevision = before.PlayerRevision
            })).Json<OrdinaryGrowthReply>();
            Check(result.Accepted && result.Saved && result.State!.Level == level + 1 &&
                result.State.Experience == before.Experience - before.NextCost, "real source-cost upgrade");
            f.Clock.Advance(TimeSpan.FromMilliseconds(1100));
            var growth = result.State!;
            for (int n = 0; n < 160; n++)
            {
                await Task.Delay(25);
                growth = (await c.Call(OrdinaryGrowthOp.StateRequest, new EmptyRequest())).Json<OrdinaryGrowthReply>().State!;
                if (!growth.PendingTimer) break;
            }
            Check(!growth.PendingTimer, "real source2024 lifecycle completion");
            if (level + 1 is 9 or 10) await ExportCheckpoint(f, c, auth, id, "earned-level" + (level + 1));
        }
        Check(f.Host.Store.State.AdventurePlayers[id].Experience == 348, "earned2920 minus genuine2572 growth costs");
    }

    private async Task Through279(TrainingHostFixture f, TrainingHostWire c)
    {
        var story = await Open(c, "martial-teacher");
        story = await Story(c, StarterStoryOp.Accept, Intent(story, 274)); Check(story.Accepted, "accept274");
        story = await Story(c, StarterStoryOp.TeacherOther, new StarterStoryCommand { ExpectedRevision = story.State!.Revision, Session = story.Menu!.Session });
        Check(story.Accepted, "actual3378 teacher visit");
        story = await Story(c, StarterStoryOp.Finish, Intent(story, 274)); Check(story.Accepted, "finish274");
        foreach (var step in new[] { (Id: 275, From: "martial-teacher", To: "restaurant"),
            (Id: 276, From: "restaurant", To: "escort"), (Id: 277, From: "escort", To: "yesou"), (Id: 278, From: "yesou", To: "storage") })
        {
            story = await Open(c, step.From);
            story = await Story(c, StarterStoryOp.Accept, Intent(story, step.Id)); Check(story.Accepted, "accept" + step.Id);
            await WalkNpc(f, c, step.To); story = await Open(c, step.To);
            if (step.Id == 277)
            {
                story = await Story(c, StarterStoryOp.TeamCreate, new StarterTownTeamRequest
                {
                    ExpectedRevision = story.State!.Revision,
                    OperationId = story.State.Revision.ToString(System.Globalization.CultureInfo.InvariantCulture) + ":" + Guid.NewGuid().ToString("N")
                });
                Check(story.Accepted, "real owned solo team");
            }
            story = await Story(c, StarterStoryOp.Finish, Intent(story, step.Id)); Check(story.Accepted, "finish" + step.Id);
        }
        Check(story.State is { Experience: 1110, Cash: 850, Task3359: 16 }, "genuine261-278 source totals with lessons");
        story = await Story(c, StarterStoryOp.Accept, Intent(story, 279)); Check(story.Accepted, "actual279 admission");
    }

    private async Task Complete279To282(TrainingHostFixture f, TrainingHostWire c)
    {
        await WalkNpc(f, c, "storage"); var story = await Open(c, "storage");
        story = await Story(c, StarterStoryOp.Finish, Intent(story, 279));
        Check(story.Accepted && story.State!.Experience == 1420 && story.State.Items.All(i => i.Name != "兔尾"), "279 consumes exact five earned tails");
        story = await Story(c, StarterStoryOp.Accept, Intent(story, 280)); Check(story.Accepted, "accept280");
        await WalkNpc(f, c, "baixiaosheng"); story = await Open(c, "baixiaosheng");
        story = await Story(c, StarterStoryOp.Finish, Intent(story, 280)); Check(story.Accepted && story.State is { Experience: 1920, Cash: 900 }, "actual280");
        story = await Story(c, StarterStoryOp.Accept, Intent(story, 281)); Check(story.Accepted, "accept281");
        await WalkNpc(f, c, "yesou"); story = await Open(c, "yesou");
        story = await Story(c, StarterStoryOp.Finish, Intent(story, 281)); Check(story.Accepted && story.State!.Experience == 2420, "actual281");
        story = await Story(c, StarterStoryOp.Accept, Intent(story, 282)); Check(story.Accepted, "accept282");
        var craft = (await c.Call(OrdinaryCraftingOp.StateRequest, new EmptyRequest())).Json<OrdinaryCraftingReply>().State!;
        var started = (await c.Call(OrdinaryCraftingOp.Start, new OrdinaryCraftingStartRequest
        {
            Generation = craft.Generation, ExpectedActorRevision = craft.ActorRevision,
            ExpectedPlayerRevision = craft.PlayerRevision, RecipeId = 1
        })).Json<OrdinaryCraftingReply>();
        Check(started.Accepted && started.Saved && started.State!.Pending is not null, "actual recipe1 started");
        f.Clock.Advance(TimeSpan.FromMilliseconds(3100));
        for (int n = 0; n < 160; n++)
        {
            await Task.Delay(25);
            craft = (await c.Call(OrdinaryCraftingOp.StateRequest, new EmptyRequest())).Json<OrdinaryCraftingReply>().State!;
            if (craft.Pending is null) break;
        }
        Check(craft.Pending is null && craft.LastReceipt?.Status == "completed", "actual craft scheduler produced loaf");
        story = await Open(c, "yesou");
        story = await Story(c, StarterStoryOp.Finish, Intent(story, 282));
        Check(story.Accepted && story.State is { Experience: 2920, Cash: 900, Task3359: 20 } && story.State.Items.All(i => i.Name != "窝头"), "282 consumed real loaf once");
    }
}

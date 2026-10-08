using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Shared;
using StoryReply = Jianxia2.Shared.StarterStoryReply;

internal sealed partial class OrdinaryGrowthHostSuite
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
        Check(story.State!.Items.Count == 4 && story.State.Tasks.Where(t => t.TaskId < 273).All(t => t.Completed), "ordinary inventory and exact gender branch complete");
        Console.WriteLine("PASS " + gender + " normal creation, actual equipment and full261-272 movement/contact");
        return story;
    }
}

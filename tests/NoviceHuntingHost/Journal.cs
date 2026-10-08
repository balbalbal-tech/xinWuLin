using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.Shared;
internal sealed partial class StarterTownSuite
{
    private async Task VerifyJournalRead(TrainingHostFixture fixture, TrainingHostWire client, uint character, string stage)
    {
        string before = fixture.StateJson(); byte[] disk = File.ReadAllBytes(fixture.StoreFile);
        var first = await StoryState(client); var second = await StoryState(client);
        var state = first.State!; var snapshot = state.JournalRewards!;
        Check(snapshot is not null && TaskJournalReceiptRules.Valid(state), "journal canonical snapshot admitted: " + stage);
        Check(before == fixture.StateJson() && disk.SequenceEqual(File.ReadAllBytes(fixture.StoreFile)) &&
            WireJson.Encode(state).SequenceEqual(WireJson.Encode(second.State)), "journal repeated reads leave disk/live/revision/rewards identical: " + stage);
        Check(snapshot!.Receipts.All(r => r.TaskId > 263), "journal starter quantities stay unavailable: " + stage);
        var player = fixture.Host.Store.State.AdventurePlayers[character];
        foreach (var actual in snapshot.Receipts)
        {
            long exp, cash, revision;
            if (actual.TaskId <= 272)
            {
                var canonical = player.CityTour!.Completions[actual.TaskId];
                exp = canonical.ExperienceAfter - canonical.ExperienceBefore; cash = canonical.CashAfter - canonical.CashBefore; revision = canonical.CompletedAtPlayerRevision;
                if (canonical.ItemInstanceId > 0)
                    Check(actual.Items.Single().InstanceId == canonical.ItemInstanceId && actual.Items.Single().Quantity == canonical.ItemQuantity && actual.Items.Single().PrizeId == canonical.ItemPrizeId,
                        "journal exact canonical historical item issuance: " + actual.TaskId);
            }
            else if (actual.TaskId == 273)
            {
                var canonical = player.StarterTraining!.Completion!; exp = canonical.ExperienceAfter - canonical.ExperienceBefore; cash = canonical.CashAfter - canonical.CashBefore; revision = canonical.PlayerRevision;
            }
            else if (actual.TaskId <= 278)
            {
                var canonical = player.StarterTown!.Completions[actual.TaskId]; exp = canonical.ExperienceAfter - canonical.ExperienceBefore; cash = canonical.CashAfter - canonical.CashBefore; revision = canonical.PlayerRevision;
            }
            else
            {
                var canonical = player.NoviceHunting!.Completions[actual.TaskId]; exp = canonical.ExpAfter - canonical.ExpBefore; cash = canonical.CashAfter - canonical.CashBefore; revision = canonical.Revision;
                if (actual.TaskId == 281) Check(actual.Items.Single() is {Name:"新手头饰包",Quantity:1} && actual.Items.Single().InstanceId == canonical.GrantedItem, "journal281 actual issued bag identity");
            }
            Check(actual.Experience == exp && actual.Cash == cash && actual.CompletedRevision == revision, "journal actual canonical delta/revision: " + actual.TaskId + " " + stage);
        }
        Check(WireJson.Encode(first).Length <= FrameCodec.MaxPayload, "journal actual transport fits unchanged frame: " + stage);
        // Largest admitted item-count shape is a serialization-only bound. This
        // never supplies items to the host, changes a save or grants inventory.
        var capacity = first with { State = state with { Items = Enumerable.Range(1,120).Select(i =>
            new StarterStoryItemState(i,1,1,0,2,"金创散",999,i-1,0,0,1,state.SourceCatalogSha256)).ToArray() } };
        Check(WireJson.Encode(capacity).Length <= FrameCodec.MaxPayload, "journal120-item serialization budget: " + stage);
        if (stage == "cold-complete282")
        {
            Check(snapshot.Receipts.Count == 17 && snapshot.Receipts.Sum(r => r.Experience) == 2880 && snapshot.Receipts.Sum(r => r.Cash) == 850,
                "cold journal keeps earned historical totals after spending EXP on growth");
            File.WriteAllText(Path.Combine(report, player.Gender + "-journal.json"), JsonSerializer.Serialize(new
                { passed = true, snapshot, currentExperience = player.Experience, expectedHistoricalExperience = 2880,
                  snapshotBytes = WireJson.Encode(first).Length, capacityBytes = WireJson.Encode(capacity).Length,
                  stateUnchanged = before == fixture.StateJson() }, new JsonSerializerOptions { WriteIndented = true }));
        }
    }
}

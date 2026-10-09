namespace Jianxia2.Shared;

// NEW read-only projection. These records are never persisted or accepted as
// commands. Amounts are actual canonical completion deltas, not source prizes.
public sealed record TaskJournalRewardSnapshot(uint CharacterId, int Generation, long Revision,
    IReadOnlyList<TaskJournalRewardReceipt> Receipts);
public sealed record TaskJournalRewardReceipt(int TaskId, long CompletedRevision, long Experience,
    long Cash, IReadOnlyList<TaskJournalItemReceipt> Items);
public sealed record TaskJournalItemReceipt(long InstanceId, int Generation, int PrizeId, string Name, int Quantity);

public static class TaskJournalReceiptRules
{
    // A missing field is an older/limited server: presentation must say unknown.
    // An included snapshot is complete for every admitted receipt-backed task.
    public static bool Valid(StarterStoryState state)
    {
        if (!Quest283StoryRules.Valid(state)) return false;
        if (state.JournalRewards is not { } snapshot) return true;
        if (snapshot.CharacterId != state.CharacterId || snapshot.Generation != state.Generation ||
            snapshot.Revision != state.Revision || snapshot.Receipts is null || snapshot.Receipts.Count > 17 ||
            state.Tasks is null || state.Tasks.Any(t => t is null)) return false;
        var expected = state.Tasks.Where(t => t.Completed && t.TaskId is >= 264 and <= 282).OrderBy(t => t.TaskId).ToArray();
        if (snapshot.Receipts.Count != expected.Length) return false;
        long previous = 0; HashSet<long> items = [];
        for (int index = 0; index < expected.Length; ++index)
        {
            var task = expected[index]; var receipt = snapshot.Receipts[index];
            if (receipt is null || receipt.TaskId != task.TaskId || receipt.CompletedRevision <= previous ||
                receipt.CompletedRevision > state.Revision || receipt.Experience < 0 ||
                receipt.Experience > MaximumExperience(task.TaskId) || receipt.Cash != ExpectedCash(task.TaskId) ||
                receipt.Items is null) return false;
            var item = ExpectedItem(task.TaskId);
            if (receipt.Items.Count != (item is null ? 0 : 1)) return false;
            if (item is { } required)
            {
                var actual = receipt.Items[0];
                if (actual is null || actual.InstanceId is < 1 or > int.MaxValue || actual.Generation != 1 ||
                    actual.PrizeId != required.PrizeId || actual.Name != required.Name ||
                    actual.Quantity != required.Quantity || !items.Add(actual.InstanceId)) return false;
            }
            previous = receipt.CompletedRevision;
        }
        return true;
    }
    public static int MaximumExperience(int task) => task switch
    { 264 or 265 or 266 or 267 => 20, >= 268 and <= 271 => 40, 272 or 273 or 274 => 80,
      >= 275 and <= 278 => 160, 279 => 300, >= 280 and <= 282 => 500, _ => -1 };
    public static long ExpectedCash(int task) => task switch
    { 269 or 270 or 271 or 275 or 276 or 278 or 280 => 50, 273 => 500, _ => 0 };
    public static (int PrizeId, string Name, int Quantity)? ExpectedItem(int task) => task switch
    { 264 or 265 => (253, "新手上衣包", 1), 266 or 267 => (254, "新手玉佩", 1),
      268 => (255, "金创散", 20), 281 => (256, "新手头饰包", 1), _ => null };
}

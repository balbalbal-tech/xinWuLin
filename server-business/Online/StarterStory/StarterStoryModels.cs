namespace Jianxia2.BusinessHost.StarterStory;

// Internal trusted host context, never a deserialized network request. The host
// supplies the authenticated account and selected actor, and validates OwnerToken
// against its current selected-connection owner under the same serialization gate.
internal sealed record StarterStoryCaller(uint CharacterId, int Generation, string Account, long OwnerToken);
internal sealed record StarterStoryEffect(string Kind, int SourceId, long Before, long After, string Detail = "");
internal sealed record StarterStoryItemView(long InstanceId, int Generation, int Genre, int Detail, int Particular,
    string Name, int Quantity, int BagCell, int EquipmentSlot, int Weight, int RequiredLevel, string SourceCatalogSha256);
internal sealed record StarterStoryTaskView(int TaskId, string Name, string FromNpcKey, string ToNpcKey,
    bool Accepted, bool Completed, bool ObjectiveMet, bool CanAccept, bool CanFinish, string AcceptCode, string FinishCode,
    IReadOnlyList<string> AcceptDialogue, IReadOnlyList<string> FinishDialogue);
internal sealed record StarterStoryView(uint CharacterId, int Generation, long Revision, int Level, long Experience,
    long Cash, int FreeCells, long CurrentWeight, int MaximumWeight, long Task3359, long Task3378,
    IReadOnlyList<StarterStoryTaskView> Tasks, IReadOnlyList<StarterStoryItemView> Items,
    int MainTaskNew1B, string SourceCatalogSha256, string PolicyId, int MainTaskNew6B = 0, int InventoryVersion = 1, Jianxia2.Shared.StarterTrainingStoryState? StarterTraining = null, Jianxia2.Shared.StarterTownStoryState? StarterTown = null, Jianxia2.Shared.NoviceHuntingStoryState? NoviceHunting=null)
{
    internal IReadOnlyList<Jianxia2.Shared.SourceItemLocationReceipt>? TaskEquipmentReceipts {get;init;}
    internal IReadOnlyList<Jianxia2.Shared.MobileTaskCashReceipt>? TaskCashReceipts {get;init;}
    internal IReadOnlyList<Jianxia2.Shared.SourceItemGrantReceiptView>? TaskItemReceipts {get;init;}
    internal Jianxia2.Shared.TaskJournalRewardSnapshot? JournalRewards { get; init; }
    internal Jianxia2.Shared.OrdinaryContinuationJournalSnapshot? ContinuationJournal { get; init; }
}
internal sealed record StarterStoryReply(bool Accepted, bool Saved, string Code, StarterStoryView? State,
    IReadOnlyList<StarterStoryEffect> Effects);

internal static class StarterStoryPolicy
{
    internal const string Id = "new-original-starter261-263-atomic-v1";
    internal const string ExperiencePolicy = "new-starter-bounded-exp-accumulation-v1";
    internal const long ExperienceCap = 2_000_000_000;
    internal const int RequiredFreeCells = 3, RequiredWeight = 50;
    // Original source task bit ordinals are13,14,15 (one-based source API calls).
    // This NEW finite persisted representation uses their ordinary low-bit masks.
    // No general/native GS GetBit or SetBit emulation is claimed.
    internal static int CompletionVariable(int taskId) => taskId >= 280 ? 3017 : 3016;
    internal static long CompletionMask(int taskId) => taskId switch
    { 261 => 1L << 12, 262 => 1L << 13, 263 => 1L << 14,
      264 or 265 or 266 or 267 or 268 or 269 or 270 or 271 or 272 or 273 or 274 or 275 or 276 or 277 or 278 or 279 or 280 or 281 or 282 or 283 => 1L << ((taskId - 1) % 31),
      _ => throw new ArgumentOutOfRangeException(nameof(taskId)) };
    internal static bool ValidRoute(int route) => route is 2 or 3 or 4 or 6 or 8 or 9 or 11 or 12 or 14 or 15 or 17 or 18 or 20 or 21 or 23 or 25 or 26 or 27 or 29 or 30 or 31 or 32;
    internal static long AwardExperience(long before, int requested)
    {
        if (before is < 0 or > ExperienceCap || requested is not (10 or 20 or 40 or 80 or 160 or 300 or 500)) throw new InvalidDataException("starter_experience_domain");
        return Math.Min(ExperienceCap, checked(before + requested));
    }
}

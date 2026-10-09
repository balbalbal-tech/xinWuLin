namespace Jianxia2.Shared;

// Optional, separate provenance for the original raw3359=21. The original Tasks
// remain the exact twenty-task catalogue; no clamping or synthetic task entry.
public sealed record Quest283StoryLink(string Policy, string SourcePrizeSha256,
    uint CharacterId, int Generation, long ActorRevision, long PlayerRevision,
    string Phase, string AcceptanceOperationId, string AcceptanceReceiptSha256,
    string CompletionOperationId, string CompletionReceiptSha256, long CompletionExperience);

public static class Quest283StoryRules
{
    private static bool Hex(string? value, int count) => value is not null && value.Length == count &&
        value.All(c => char.IsAsciiHexDigit(c) && !char.IsAsciiLetterUpper(c));
    public static bool Valid(StarterStoryState state)
    {
        if (state.Quest283 is not { } q) return true; // Original envelope retains its old upper bound.
        if (q.Policy != Quest283Contract.Policy || q.SourcePrizeSha256 != Quest283Contract.SourcePrizeSha256 ||
            q.CharacterId != state.CharacterId || q.Generation != state.Generation || q.PlayerRevision != state.Revision ||
            q.ActorRevision < 1 || q.Phase is not ("accepted" or "completed") ||
            !Hex(q.AcceptanceOperationId, 32) || !Hex(q.AcceptanceReceiptSha256, 64) ||
            state.Task3359 != 21 || state.NoviceHunting is null || state.Tasks is not { Count: 20 } ||
            state.Tasks.Any(t => t is null || !t.Completed || t.Accepted || t.CanAccept || t.CanFinish || t.TaskId == 283) ||
            state.Tasks.Select(t => t.TaskId).Distinct().Count() != 20) return false;
        int[] first = state.SourceCatalogSha256 switch
        {
            "97f3b65ebf106d53e49a74495527fed4d8b5ffc8b1cfd733a6bf6b9b4ef07085" => [261,262,263,264,266,268,269,270,271,272],
            "d5db7cc602d0a8b32064a8cc3470ec65b14871fc20d444e177944f54bb776941" => [261,262,263,265,267,268,269,270,271,272],
            _ => []
        };
        if (first.Length != 10 || !state.Tasks.Select(t => t.TaskId).Order().SequenceEqual(first.Concat(Enumerable.Range(273,10)))) return false;
        return q.Phase == "accepted" ? q.CompletionOperationId == "" && q.CompletionReceiptSha256 == "" && q.CompletionExperience == 0 :
            Hex(q.CompletionOperationId, 32) && Hex(q.CompletionReceiptSha256, 64) && q.CompletionOperationId != q.AcceptanceOperationId &&
            q.CompletionReceiptSha256 != q.AcceptanceReceiptSha256 && q.CompletionExperience is >= 0 and <= 500;
    }
    // The UI controller also needs the independently requested 283 projection,
    // at this exact owner and revision. A link alone never opens 283 gameplay.
    public static bool Matches(Quest283StoryLink link, Quest283State state) =>
        link.Policy == state.Policy && link.SourcePrizeSha256 == state.SourcePrizeSha256 &&
        link.CharacterId == state.CharacterId && link.Generation == state.Generation &&
        link.ActorRevision == state.ActorRevision && link.PlayerRevision == state.PlayerRevision && link.Phase == state.Phase &&
        link.AcceptanceOperationId == state.AcceptanceOperationId && link.AcceptanceReceiptSha256 == state.AcceptanceReceiptSha256 &&
        link.CompletionOperationId == state.CompletionOperationId && link.CompletionReceiptSha256 == state.CompletionReceiptSha256 &&
        link.CompletionExperience == state.CompletionExperience;
}

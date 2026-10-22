namespace Jianxia2.BusinessHost.StarterStory;

internal sealed record StarterStoryDefinition(int Id, string Name, string FromNpc, string ToNpc,
    string FromKey, string ToKey, IReadOnlyList<string> AcceptDialogue, IReadOnlyList<string> FinishDialogue,
    string AcceptTip, string FinishTip, int SourceLine)
{
    internal string SourceOrigin { get; init; } = "original-gs-pinned";
    internal IReadOnlyList<string> RawAcceptDialogueRow { get; init; } = Array.Empty<string>();
    internal IReadOnlyList<string> RawFinishDialogueRow { get; init; } = Array.Empty<string>();
    internal string AcceptDescription => RawAcceptDialogueRow.Count == 25 ? RawAcceptDialogueRow[22] : "";
    internal string FinishDescription => RawFinishDialogueRow.Count == 25 ? RawFinishDialogueRow[22] : "";
    internal string UnfinishedDialogue => RawAcceptDialogueRow.Count == 25 ? RawAcceptDialogueRow[24] : "";
    internal TaskSpaceReserve AcceptReserve { get; init; } = new(3,50);
    internal TaskSpaceReserve FinishReserve { get; init; } = new(3,50);
    // Other mode-specific catalogs retain their existing bounded handlers.
    internal string? SourceRuleIdentity { get; init; }
    internal StarterStoryActionRules? Actions { get; init; }
    internal StarterStoryConditionRules? Conditions { get; init; }
}


internal sealed record TaskSpaceReserve(int FreeCells,int FreeWeight);

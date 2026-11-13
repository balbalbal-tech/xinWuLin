namespace Jianxia2.Client.Business;

// Presentation of confirmed recorded categories only, never current eligibility.
public static class NewRecordedQuestJournalPresentation
{
    // Counts last-confirmed facts only, never current eligibility or viewport visibility.
    public static string RecordOverview(IEnumerable<string>? categories, int displayedCount)
    {
        if (categories is null)
        {
            if (displayedCount != 0) throw new ArgumentOutOfRangeException(nameof(displayedCount));
            return "";
        }
        var rows = categories.ToArray();
        if (displayedCount < 0 || displayedCount > rows.Length)
            throw new ArgumentOutOfRangeException(nameof(displayedCount));
        int accepted = rows.Count(x => x == "Accepted");
        int awaiting = rows.Count(x => x == "AwaitingSubmit");
        int completed = rows.Count(x => x == "Completed");
        int unknown = rows.Length - accepted - awaiting - completed;
        return $"上次确认 {rows.Length} 条，当前列表 {displayedCount} 条。\n"
            + $"已接取 {accepted} 条；待提交记录 {awaiting} 条；已完成 {completed} 条；状态未知 {unknown} 条。\n";
    }

    public static int CategoryRank(string? category) => category switch
    {
        "AwaitingSubmit" => 0,
        "Accepted" => 1,
        "Completed" => 3,
        _ => 2
    };

    // Keep the recorded phase visible even when the source status widget is a
    // navigation button. This is never a current action or reward capability.
    public static string RecordedPhase(string? category) => category switch
    {
        "Accepted" => "已接取",
        "AwaitingSubmit" => "条件已记录，待显式提交",
        "Completed" => "已完成（奖励回执已核验）",
        _ => "状态未知"
    };

    public static string CategoryLabel(string? category) => category switch
    {
        "AwaitingSubmit" => "待提交",
        "Accepted" => "已接取",
        "Completed" => "已完成",
        _ => "状态未知"
    };
}

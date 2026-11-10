namespace Jianxia2.Client.Business;

// Presentation of confirmed recorded categories only, never current eligibility.
public static class NewRecordedQuestJournalPresentation
{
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

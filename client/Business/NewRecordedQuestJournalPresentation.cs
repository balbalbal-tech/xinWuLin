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

    public static string CategoryLabel(string? category) => category switch
    {
        "AwaitingSubmit" => "待提交",
        "Accepted" => "已接取",
        "Completed" => "已完成",
        _ => "状态未知"
    };
}

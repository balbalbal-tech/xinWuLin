namespace Jianxia2.Client.Business;

// NEW local reading preference over already-confirmed categories, never eligibility.
internal enum NewRecordedQuestJournalFilterMode { All, Unfinished, AwaitingSubmit }
internal static class NewRecordedQuestJournalFilter
{
    internal static NewRecordedQuestJournalFilterMode Next(NewRecordedQuestJournalFilterMode mode) => mode switch
    {
        NewRecordedQuestJournalFilterMode.All => NewRecordedQuestJournalFilterMode.Unfinished,
        NewRecordedQuestJournalFilterMode.Unfinished => NewRecordedQuestJournalFilterMode.AwaitingSubmit,
        NewRecordedQuestJournalFilterMode.AwaitingSubmit => NewRecordedQuestJournalFilterMode.All,
        _ => throw new ArgumentOutOfRangeException(nameof(mode))
    };
    internal static bool Includes(NewRecordedQuestJournalFilterMode mode, string? category) => mode switch
    {
        NewRecordedQuestJournalFilterMode.All => true,
        NewRecordedQuestJournalFilterMode.Unfinished => category != "Completed",
        NewRecordedQuestJournalFilterMode.AwaitingSubmit => category == "AwaitingSubmit",
        _ => throw new ArgumentOutOfRangeException(nameof(mode))
    };
    internal static string Label(NewRecordedQuestJournalFilterMode mode) => mode switch
    {
        NewRecordedQuestJournalFilterMode.All => "全部记录",
        NewRecordedQuestJournalFilterMode.Unfinished => "未完成记录",
        NewRecordedQuestJournalFilterMode.AwaitingSubmit => "待提交记录",
        _ => throw new ArgumentOutOfRangeException(nameof(mode))
    };
    internal static string EmptyDetail(NewRecordedQuestJournalFilterMode mode) => mode switch
    {
        NewRecordedQuestJournalFilterMode.All => "服务器已确认1204–1209范围内没有已记录任务。",
        NewRecordedQuestJournalFilterMode.Unfinished => "已确认记录中没有未完成任务；切回全部可查看已完成记录。",
        NewRecordedQuestJournalFilterMode.AwaitingSubmit => "已确认记录中没有已记录待提交项；切回全部可查看其他记录。筛选结果不代表当前提交资格。",
        _ => throw new ArgumentOutOfRangeException(nameof(mode))
    };
}

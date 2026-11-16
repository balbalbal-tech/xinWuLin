using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

// NEW read-only projection of authenticated GS-backed story state. No local
// availability/reward inference, no task mutation, and no worlddb authority.
public static class TaskJournalModel
{
    public static IReadOnlyList<StarterStoryTaskState> Ordered(StarterStoryState state) =>
        state.Tasks.OrderBy(t => t.Completed ? 2 : t.Accepted ? 0 : 1).ThenBy(t => t.TaskId).ToArray();
    public static string Status(StarterStoryTaskState task) => task.Completed ? "已完成" :
        task.Accepted ? task.ObjectiveMet ? "目标已达成 · 待交付" : "进行中" : "未接取";
    public static bool UsesPracticeTargets(StarterStoryTaskState task) =>
        task.TaskId == 273 && task.Accepted && !task.Completed && !task.ObjectiveMet;
    public static bool UsesNoviceTargets(StarterStoryTaskState task) =>
        task.TaskId == 279 && task.Accepted && !task.Completed && !task.ObjectiveMet;
    // Only ordinary accepted task contacts use the existing explicit approach-and-talk controller.
    public static bool UsesNpcApproach(StarterStoryTaskState task)=>task.Accepted&&!task.Completed&&
        task.TaskId is not (283 or 294 or 295)&&!UsesPracticeTargets(task);
    public static string ContactKey(StarterStoryTaskState task) => task.Completed || UsesPracticeTargets(task) ? "" : task.Accepted ? task.ToNpcKey : task.FromNpcKey;
    public static AdventureVisibleNpc? Contact(StarterStoryTaskState task, IReadOnlyList<AdventureVisibleNpc> npcs) =>
        npcs.SingleOrDefault(n => n.Key == ContactKey(task) && n.InteractionImplemented && n.Position.IsFinite);
    public static int Select(StarterStoryState state, int previous) =>
        state.Tasks.Any(t => t.TaskId == previous) ? previous : Ordered(state).FirstOrDefault()?.TaskId ?? 0;
    public static string EarnedRewards(StarterStoryState state, StarterStoryTaskState task)
    {
        if (!task.Completed) return "尚未完成，暂无实发奖励回执。";
        if (!TaskJournalReceiptRules.Valid(state)) return "奖励回执校验失败，请重新打开任务日志。";
        var receipt = state.JournalRewards?.Receipts.SingleOrDefault(r => r.TaskId == task.TaskId);
        if (receipt is null) return "已完成；历史记录未保存实发奖励明细，数量无法核实。";
        var lines = new List<string> { "完成时实发：", "经验 +" + receipt.Experience, "铜钱 +" + receipt.Cash };
        lines.AddRange(receipt.Items.Select(item => item.Name + " ×" + item.Quantity));
        if (task.TaskId == 279) lines.Add("7003原奖励待核实，未计入实发。");
        lines.Add("历史所得；不代表当前余额或持有数量，不会重复发放。");
        return string.Join("\n", lines);
    }
    public static string Detail(StarterStoryTaskState task, IReadOnlyList<AdventureVisibleNpc> npcs)
    {
        string status = Status(task);
        if (task.Completed) return status + "\n完成记录来自服务器；奖励不会再次发放。";
        if (UsesPracticeTargets(task)) return status + "\n任务目标：击败3个新手练功木桩。\n点击前往尚未击倒的木桩；到达后仍需自行点击攻击。\n状态同步中时，请稍后再次点击；不会自动攻击或交付任务。";
        var contact = Contact(task, npcs);
        return status + "\n" + (task.Accepted ? "交付人物：" : "接取人物：") + (contact?.Name ?? "当前场景未提供") +
            (contact is null ? "" : contact.CanContact ? "\n点击此处与任务人物交谈；接取与交付仍须在菜单中明确选择。" : UsesNpcApproach(task) ? "\n点击此处靠近并交谈；到达经确认后仅打开菜单，不自动接取或交付。" : "\n点击此处前往人物身旁；到达后按 E 交谈。") +
            (task.Accepted && !task.ObjectiveMet ? "\n前往交付人物不会自动完成任务目标。" : "");
    }
    // Separate local history projection. Never feeds Tasks, command eligibility or navigation.
    public static IReadOnlyList<OrdinaryContinuationJournalRow> ContinuationRows(StarterStoryState state, int phaseFilter)
        => OrdinaryContinuationJournalRules.Valid(state) && state.ContinuationJournal is {} snapshot && phaseFilter is >= 0 and <= 2
            ? snapshot.Rows.Where(r => phaseFilter == 0 || r.Phase == (phaseFilter == 1 ? "accepted" : "completed")).ToArray() : [];
    public static string ContinuationDetail(StarterStoryState state, int taskId)
    {
        var row = ContinuationRows(state, 0).SingleOrDefault(r => r.TaskId == taskId);
        if (row is null) return "此快照未提供选定历史；不判断任务资格。";
        return "任务" + row.TaskId + "独立历史（只读，上次确认）\n" +
            "接取修订：" + row.AcceptedRevision + "\n接取收据：" + row.AcceptanceSha256 +
            (row.Phase == "completed" ? "\n完成修订：" + row.CompletedRevision + "\n完成收据：" + row.CompletionSha256 + "\n完成实发经验：+" + row.Experience : "\n尚无完成回执。") +
            "\n不是当前任务资格或余额，不触发读取、导航、接取或提交。";
    }
    public static string ContinuationRecords(StarterStoryState state)
    {
        const string heading="\n\n后继任务独立历史（只读，上次确认）\n";
        if(!OrdinaryContinuationJournalRules.Valid(state))return heading+"后继快照校验失败，请重新读取任务日志。";
        if(state.ContinuationJournal is not {} snapshot)return heading+"服务器未提供后继快照；不推断任务是否接取或完成。";
        if(snapshot.Rows.Count==0)return heading+"此快照没有已持久接取的283/293–295记录；不代表现在可以接取。";
        return heading+string.Join("\n",snapshot.Rows.Select(r=>"任务"+r.TaskId+"："+(r.Phase=="completed"?
            "已记录完成，实发经验+"+r.Experience+"（完成修订"+r.CompletedRevision+"）":"已记录接取（修订"+r.AcceptedRevision+"），尚无完成回执")))+
            "\n仅列历史经验差额，不表示当前余额、现场资格或其他奖励；不会触发请求、导航或提交。";
    }
}

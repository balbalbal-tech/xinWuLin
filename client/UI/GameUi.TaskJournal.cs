using Godot;
using Jianxia2.Shared;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    public event Action? StarterJournalRequested;
    public event Action<StarterStoryState, int>? StarterJournalNavigateRequested;
    private uint _journalOwner;
    private int _journalGeneration, _journalSelected;
    private long _journalRenderEpoch;
    public int TaskJournalSelection => _journalSelected;
    public int TaskJournalRowCount { get; private set; }
    private void ResetTaskJournal() { _journalOwner = 0; _journalGeneration = _journalSelected = TaskJournalRowCount = 0; ++_journalRenderEpoch; }
    public void ShowTaskJournal(StarterStoryState state, IReadOnlyList<AdventureVisibleNpc> npcs, bool selectionChanged = false)
    {
        if (Page != "adventure") return;
        if (_journalOwner != state.CharacterId || _journalGeneration != state.Generation) ResetTaskJournal();
        _journalOwner = state.CharacterId; _journalGeneration = state.Generation;
        _journalSelected = TaskJournalModel.Select(state, _journalSelected);
        var tasks = TaskJournalModel.Ordered(state); TaskJournalRowCount = tasks.Count;
        long epoch = ++_journalRenderEpoch;
        if (WantedEnvelopeProbeOnly) return;
        float Offset(string name) => _section == "starter-journal" && _sourcePanel is not null ? SourcePrefabView.Descendants(_sourcePanel).OfType<SourceScrollRegion>().FirstOrDefault(s => s.Name == name)?.Offset ?? 0 : 0;
        float leftOffset = Offset("TaskJournalListScroll"), rightOffset = selectionChanged ? 0 : Offset("TaskJournalDetailScroll");
        _starterRendering = true;
        try
        {
            var p = OpenRetainedPanel("LegacyQuestListForm", "starter-journal");
            p.SetVisible("$recommendQuest", false); p.SetVisible("$questInfo", tasks.Count > 0);
            p.SetVisible("$giveUpBtn", false); p.SetVisible("$questRewardGrid?", false);
            if (p.Object("$questListTable?") is { } table && p.GridTemplate(table) is { } group)
            { TextIn(group, "$name", "任务记录"); VisibleIn(group, "$showBtn", false); VisibleIn(group, "$hideBtn", true); }
            var grid = p.Object("$Grid?") ?? throw new InvalidDataException("journal_source_grid");
            var template = p.GridTemplate(grid) ?? throw new InvalidDataException("journal_source_row"); template.Visible = false;
            var cell = p.GridCell(grid); int i = 0;
            foreach (var task in tasks)
            {
                var slot = p.CloneSubtree(template, grid); slot.Position = template.Position + new Vector2(0, i++ * cell.Y);
                TextIn(slot, "$name", task.Name); VisibleIn(slot, "$SelectOnObj", task.TaskId == _journalSelected);
                if (FirstButton(slot) is { } button)
                {
                    button.Name = "TaskJournalRow_" + task.TaskId; button.TooltipText = TaskJournalModel.Status(task);
                    button.Pressed += () => { if (epoch != _journalRenderEpoch || _section != "starter-journal" || _starterBusy) return; _journalSelected = task.TaskId; ShowTaskJournal(state, npcs, true); };
                }
            }
            var selected = tasks.SingleOrDefault(t => t.TaskId == _journalSelected);
            if (selected is not null)
            {
                p.SetText("$questName", selected.Name); p.SetText("$questStatus", TaskJournalModel.Detail(selected, npcs));
                // Source GS dialogue is available; do not substitute a worlddb
                // QuestDesc or invent unprovided reward quantities.
                p.SetText("$questDesc", GsText(string.Join("\n\n", selected.AcceptDialogue)));
                p.SetText("$chequeReward", "奖励以服务器完成回执为准");
                if (p.Bind("$questStatus", () => { if (epoch == _journalRenderEpoch && _section == "starter-journal" && !_starterBusy) StarterJournalNavigateRequested?.Invoke(state, selected.TaskId); }, "TaskJournalNavigate") is { } navigate)
                { navigate.Disabled = TaskJournalModel.Contact(selected, npcs) is null; navigate.TooltipText = "前往当前泉州场景中的任务人物"; }
            }
            if (p.Object("$rewardTable") is { } rewards) p.ReflowSourceTable(rewards);
            if (p.Object("$questInfo") is { } info) p.ReflowSourceTable(info);
            if (p.Object("Scroll View") is { } left) p.MakePanelScroll(left, "TaskJournalListScroll", true)?.SetOffset(leftOffset);
            if (p.Object("$rightScrollView") is { } right) p.MakePanelScroll(right, "TaskJournalDetailScroll", true)?.SetOffset(rightOffset);
        }
        finally { _starterRendering = false; }
    }
}

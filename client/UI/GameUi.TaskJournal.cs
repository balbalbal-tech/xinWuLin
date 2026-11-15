using Godot;
using Jianxia2.Shared;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    public event Action? StarterJournalRequested;
    public event Action<StarterStoryState, int>? StarterJournalNavigateRequested;
    public event Action<StarterStoryState,int,string>? StarterJournalTalkRequested;
    private readonly OrdinaryTaskJournalFilter _journalFilter=new();
    private OptionButton? _journalFilterChoice;
    private uint _journalOwner;
    private int _journalGeneration, _journalSelected;
    private long _journalRenderEpoch;
    public int TaskJournalSelection => _journalSelected;
    public int TaskJournalRowCount { get; private set; }
    private void ResetTaskJournal() { _journalFilter.Reset(); _journalOwner = 0; _journalGeneration = _journalSelected = TaskJournalRowCount = 0; ++_journalRenderEpoch; }
    public void ShowTaskJournalNavigationPending()
    {
        if (Page != "adventure" || _section != "starter-journal" || _sourcePanel is not { } panel) return;
        panel.SetText("$questStatus", "木桩目标状态尚未同步。\n已请求刷新，请稍后再次点击；不会自动攻击或交付任务。");
        if (panel.Object("$questInfo") is { } info) panel.ReflowSourceTable(info);
    }
    public void ShowTaskJournal(StarterStoryState state, IReadOnlyList<AdventureVisibleNpc> npcs, bool selectionChanged = false, string actorName = "", string gender = "male")
    {
        if (Page != "adventure") return;
        if (_journalOwner != state.CharacterId || _journalGeneration != state.Generation) ResetTaskJournal();
        _journalOwner = state.CharacterId; _journalGeneration = state.Generation;
        _journalSelected = _journalFilter.Select(state);
        var tasks = _journalFilter.Rows(state); TaskJournalRowCount = tasks.Count;
        long epoch = ++_journalRenderEpoch;
        if (WantedEnvelopeProbeOnly) return;
        float Offset(string name) => _section == "starter-journal" && _sourcePanel is not null ? SourcePrefabView.Descendants(_sourcePanel).OfType<SourceScrollRegion>().FirstOrDefault(s => s.Name == name)?.Offset ?? 0 : 0;
        float leftOffset = Offset("TaskJournalListScroll"), rightOffset = selectionChanged ? 0 : Offset("TaskJournalDetailScroll");
        _starterRendering = true;
        try
        {
            var p = OpenRetainedPanel("LegacyQuestListForm", "starter-journal");
            if(_journalFilterChoice is{} previousFilter&&GodotObject.IsInstanceValid(previousFilter)){previousFilter.Visible=false;previousFilter.QueueFree();}
            var filter=new OptionButton{Name="TaskJournalStatusFilter",Position=new Vector2(16,8),CustomMinimumSize=new Vector2(240,32),ZIndex=10,
                TooltipText="仅按上次确认记录筛选；未接取不代表当前可接"};
            foreach(string label in new[]{"全部记录","进行中","未接取（非可接判断）","已完成"})filter.AddItem(label);
            filter.Select((int)_journalFilter.Mode);p.AddChild(filter);_journalFilterChoice=filter;
            filter.ItemSelected+=index=>{
                if(epoch!=_journalRenderEpoch||_section!="starter-journal"||_starterBusy||
                    _journalOwner!=state.CharacterId||_journalGeneration!=state.Generation||!ReferenceEquals(filter,_journalFilterChoice))return;
                if(_journalFilter.SetMode((int)index)){ShowTaskJournal(state,npcs,true,actorName,gender);_journalFilterChoice?.GrabFocus();}
            };
            p.SetVisible("$recommendQuest", false); p.SetVisible("$questInfo", _journalSelected != 0);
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
                    button.Pressed += () => { if (epoch != _journalRenderEpoch || _section != "starter-journal" || _starterBusy) return; if(!_journalFilter.Choose(state,task.TaskId))return; _journalSelected = task.TaskId; ShowTaskJournal(state, npcs, true, actorName, gender); };
                }
            }
            if (_quest283Ui is { } quest && quest.CharacterId == state.CharacterId && quest.Generation == state.Generation && quest.PlayerRevision == state.Revision && _journalFilter.Includes(quest.Task))
            {
                var row = p.CloneSubtree(template, grid); row.Position = template.Position + new Vector2(0, i * cell.Y);
                TextIn(row, "$name", quest.Task.Name); VisibleIn(row, "$SelectOnObj", false); TaskJournalRowCount++;
                if (FirstButton(row) is { } button)
                {
                    button.Name = "TaskJournalRow_283"; button.TooltipText = TaskJournalModel.Status(quest.Task);
                    button.Pressed += () => { if (epoch == _journalRenderEpoch && _section == "starter-journal" && !_starterBusy) Quest283JournalRequested?.Invoke(); };
                }
            }
            var selected = tasks.SingleOrDefault(t => t.TaskId == _journalSelected);
            if (selected is not null)
            {
                p.SetText("$questName", selected.Name); p.SetText("$questStatus", TaskJournalModel.Detail(selected, npcs));
                p.SetText("$questDesc", TaskJournalSource.Description(selected, actorName, gender));
                p.SetText("$chequeReward", TaskJournalModel.EarnedRewards(state, selected)+TaskJournalModel.ContinuationRecords(state));
                var shownContact=TaskJournalModel.Contact(selected,npcs);
                bool talk=shownContact?.CanContact==true;
                if (p.Bind("$questStatus", () => {
                    if(epoch!=_journalRenderEpoch||_section!="starter-journal"||_starterBusy||
                        _journalOwner!=state.CharacterId||_journalGeneration!=state.Generation||_journalSelected!=selected.TaskId)return;
                    if(talk)StarterJournalTalkRequested?.Invoke(state,selected.TaskId,shownContact!.Key);
                    else StarterJournalNavigateRequested?.Invoke(state,selected.TaskId);
                }, "TaskJournalNavigate") is { } navigate)
                {
                    navigate.Disabled = !TaskJournalModel.UsesPracticeTargets(selected) && TaskJournalModel.Contact(selected, npcs) is null;
                    navigate.TooltipText = TaskJournalModel.UsesPracticeTargets(selected) ? "前往尚未击倒的木桩；只走路，不会自动攻击" : talk ? "与当前身旁的任务人物交谈（不自动接取或提交）" : "前往当前泉州场景中的任务人物";
                    if (p.Component<Label>("$questStatus") is { } status)
                    {
                        // NEW retained-label hitbox repair: follow only the
                        // rendered status label, never the whole details panel.
                        void FitStatusHitbox()
                        {
                            if (!GodotObject.IsInstanceValid(navigate) || navigate.IsQueuedForDeletion()) return;
                            navigate.Position = status.Position; navigate.Size = status.Size;
                        }
                        status.ItemRectChanged += FitStatusHitbox; FitStatusHitbox();
                    }
                }
            }
            if (p.Object("$rewardTable") is { } rewards) p.ReflowSourceTable(rewards);
            if (p.Object("$questInfo") is { } info) p.ReflowSourceTable(info);
            if (p.Object("Scroll View") is { } left) p.MakePanelScroll(left, "TaskJournalListScroll", true)?.SetOffset(leftOffset);
            if (p.Object("$rightScrollView") is { } right) p.MakePanelScroll(right, "TaskJournalDetailScroll", true)?.SetOffset(rightOffset);
        }
        finally { _starterRendering = false; }
    }
}

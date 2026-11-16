using Godot;
using Jianxia2.Shared;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    public event Action? StarterJournalRequested;
    public event Action<StarterStoryState>? StarterJournalRefreshRequested;
    private Button? _journalRefreshButton;
    private Action? _journalRefreshAction;
    public event Action<StarterStoryState,int,string>? StarterJournalTrackedTaskRequested;
    public event Action<StarterStoryState, int>? StarterJournalNavigateRequested;
    public event Action<StarterStoryState,int>? StarterJournalNoviceTargetRequested;
    public event Action<StarterStoryState,int>? StarterJournalCraftingRequested;
    public event Action<StarterStoryState,int,string>? StarterJournalTalkRequested;
    private Action? _journalNoviceAvailability;
    public void RefreshTaskJournalNoviceTarget()=>_journalNoviceAvailability?.Invoke();
    private void BindTaskJournalRefresh(SourcePrefabView panel,StarterStoryState state,long epoch)
    {
        bool Current()=>epoch==_journalRenderEpoch&&Page=="adventure"&&_section=="starter-journal"&&
            ReferenceEquals(panel,_sourcePanel)&&_journalOwner==state.CharacterId&&_journalGeneration==state.Generation&&
            _journalHistoryRevision==state.Revision&&GodotObject.IsInstanceValid(panel)&&!panel.IsQueuedForDeletion()&&panel.IsInsideTree()&&panel.IsVisibleInTree();
        if(!Current())return;
        var old=_journalRefreshButton;var oldAction=_journalRefreshAction;
        _journalRefreshButton=null;_journalRefreshAction=null;
        if(old is not null)
        {
            _starterButtons.Remove(old);
            if(GodotObject.IsInstanceValid(old))
            {if(oldAction is not null)old.Pressed-=oldAction;if(!old.IsQueuedForDeletion())old.QueueFree();}
        }
        if(!Current())return;
        var button=new Button{Name="TaskJournalExplicitRead",Text="重新读取任务记录",Position=new(508,8),CustomMinimumSize=new(190,32),FocusMode=Control.FocusModeEnum.All,ZIndex=10,Disabled=_starterBusy};
        button.TooltipText="NEW：显式读取一次服务器任务快照；保留本地筛选和搜索，不自动移动、交谈、接取或提交。";
        panel.AddChild(button);
        if(!Current()){if(GodotObject.IsInstanceValid(button)&&!button.IsQueuedForDeletion())button.QueueFree();return;}
        Action action=()=>
        {
            if(!Current()||_starterBusy||!ReferenceEquals(button,_journalRefreshButton)||!GodotObject.IsInstanceValid(button)||
                button.IsQueuedForDeletion()||!button.IsInsideTree()||!button.IsVisibleInTree()||button.Disabled||!panel.IsAncestorOf(button))return;
            StarterJournalRefreshRequested?.Invoke(state); // Last operation; the existing busy setter may replace the panel.
        };
        _journalRefreshButton=button;_journalRefreshAction=action;_starterButtons.Add(button);button.Pressed+=action;
    }

    private readonly OrdinaryTaskJournalFilter _journalFilter=new();
    private OptionButton? _journalFilterChoice;
    private readonly OrdinaryJournalSearch _journalSearch = new();
    private LineEdit? _journalSearchBox;
    private LineEdit.TextChangedEventHandler? _journalSearchHandler;
    private void ClearTaskJournalSearch()
    {
        ++_journalRenderEpoch; _journalNoviceAvailability=null; _journalSearch.Clear(); RetireJournalSearchRowEntry();
        var box=_journalSearchBox; var handler=_journalSearchHandler;
        _journalSearchBox=null; _journalSearchHandler=null;
        if(box is not null && GodotObject.IsInstanceValid(box) && handler is not null)box.TextChanged-=handler;
    }
    private uint _journalOwner;
    private int _journalGeneration, _journalSelected;
    private long _journalRenderEpoch, _journalHistoryRevision;
    private int _journalHistorySelected, _journalHistoryPhase;
    private OptionButton? _journalHistoryFilterChoice;
    private OptionButton.ItemSelectedEventHandler? _journalHistoryFilterAction;
    private readonly List<(Button Button, Action Action)> _journalHistoryButtons = [];
    public int TaskJournalHistoryRowCount { get; private set; }
    public int TaskJournalVisibleRowCount { get; private set; }
    public int TaskJournalVisibleHistoryRowCount { get; private set; }
    private Action<StarterStoryState,IReadOnlyList<AdventureVisibleNpc>,Func<bool>>? _journalContactRefresh;
    public void RefreshTaskJournalContacts(StarterStoryState state,IReadOnlyList<AdventureVisibleNpc> npcs,Func<bool> current)
    { if(current())_journalContactRefresh?.Invoke(state,npcs,current); if(current())_journalContactMapRefresh?.Invoke(state,npcs,current); }
    private Button? _journalNavigateButton;
    private Action? _journalNavigateAction, _journalStatusLayoutAction;
    private Label? _journalStatusLabel;
    private bool RetireJournalNavigation(long epoch)
    {
        _journalContactRefresh=null;_journalContactMapRefresh=null;_journalNoviceAvailability=null;
        RetireJournalRowKeys();
        var button = _journalNavigateButton; var action = _journalNavigateAction;
        var label = _journalStatusLabel; var layout = _journalStatusLayoutAction;
        var historyFilter = _journalHistoryFilterChoice; var historyAction = _journalHistoryFilterAction;
        var historyButtons = _journalHistoryButtons.ToArray();
        var searchBox = _journalSearchBox; var searchHandler = _journalSearchHandler;
        _journalSearchBox = null; _journalSearchHandler = null;
        _journalHistoryFilterChoice = null; _journalHistoryFilterAction = null; _journalHistoryButtons.Clear();
        // Publish retirement before any control setter can synchronously rebuild the journal.
        _journalNavigateButton = null; _journalNavigateAction = _journalStatusLayoutAction = null; _journalStatusLabel = null;
        if(searchBox is not null && GodotObject.IsInstanceValid(searchBox) && searchHandler is not null)searchBox.TextChanged-=searchHandler;
        if (historyFilter is not null && GodotObject.IsInstanceValid(historyFilter) && historyAction is not null) historyFilter.ItemSelected -= historyAction;
        foreach (var old in historyButtons)
            if (GodotObject.IsInstanceValid(old.Button)) old.Button.Pressed -= old.Action;
        if (label is not null && GodotObject.IsInstanceValid(label) && layout is not null) label.ItemRectChanged -= layout;
        if (button is not null && GodotObject.IsInstanceValid(button) && action is not null) button.Pressed -= action;
        foreach (var old in historyButtons)
        {
            if (epoch != _journalRenderEpoch) return false;
            if (!GodotObject.IsInstanceValid(old.Button) || old.Button.IsQueuedForDeletion()) continue;
            old.Button.Disabled = true;
            if (epoch != _journalRenderEpoch) return false;
        }
        if (button is null || !GodotObject.IsInstanceValid(button)) return epoch == _journalRenderEpoch;

        if (button.IsQueuedForDeletion()) return epoch == _journalRenderEpoch;
        bool Current() => epoch == _journalRenderEpoch && GodotObject.IsInstanceValid(button) && !button.IsQueuedForDeletion();
        if (!Current()) return false;
        button.Disabled = true;
        if (!Current()) return false;
        button.MouseFilter = Control.MouseFilterEnum.Ignore;
        if (!Current()) return false;
        button.FocusMode = Control.FocusModeEnum.None;
        return Current();
    }
    public int TaskJournalSelection => _journalSelected;
    public int TaskJournalRowCount { get; private set; }
    private bool ResetTaskJournal()
    {
        long epoch = ++_journalRenderEpoch;_journalNoviceAvailability=null;
        _journalSearch.Clear();
        _journalFilter.Reset(); _journalHistorySelected = _journalHistoryPhase = 0; _journalHistoryRevision = 0; TaskJournalHistoryRowCount = TaskJournalVisibleRowCount = TaskJournalVisibleHistoryRowCount = 0; _journalOwner = 0; _journalGeneration = _journalSelected = TaskJournalRowCount = 0;
        return RetireJournalNavigation(epoch);
    }
    public void ShowTaskJournalNavigationPending()
    {
        if (Page != "adventure" || _section != "starter-journal" || _journalHistorySelected != 0 || _sourcePanel is not { } panel) return;
        panel.SetText("$questStatus", "木桩目标状态尚未同步。\n已请求刷新，请稍后再次点击；不会自动攻击或交付任务。");
        if (panel.Object("$questInfo") is { } info) panel.ReflowSourceTable(info);
    }
    public void ShowTaskJournal(StarterStoryState state, IReadOnlyList<AdventureVisibleNpc> npcs, bool selectionChanged = false, string actorName = "", string gender = "male", int explicitTaskId = 0, Func<int,bool>? noviceTargetAvailable = null, Func<int,bool>? craftingAvailable = null)
    {
        if (Page != "adventure") return;
        if ((_journalOwner != state.CharacterId || _journalGeneration != state.Generation) && !ResetTaskJournal()) return;
        _journalOwner = state.CharacterId; _journalGeneration = state.Generation;
        if (_journalHistoryRevision != state.Revision) { _journalHistorySelected = 0; _journalHistoryRevision = state.Revision; }
        if(explicitTaskId>0)
        {
            _journalFilter.Reset();_journalSearch.Clear();_journalHistorySelected=0;_journalHistoryPhase=0;
            _journalFilter.Choose(state,explicitTaskId);
        }
        _journalSelected = explicitTaskId>0&&!state.Tasks.Any(t=>t.TaskId==explicitTaskId)?0:_journalFilter.Select(state);
        var historyRows = TaskJournalModel.ContinuationRows(state, _journalHistoryPhase).Where(r=>_journalSearch.Matches(r.TaskId,"历史·"+r.TaskId)).ToArray();
        TaskJournalHistoryRowCount = TaskJournalModel.ContinuationRows(state, _journalHistoryPhase).Count;
        TaskJournalVisibleHistoryRowCount = historyRows.Length;
        if (!historyRows.Any(r => r.TaskId == _journalHistorySelected)) _journalHistorySelected = 0;
        var tasks = _journalFilter.Rows(state).Where(t=>_journalSearch.Matches(t.TaskId,t.Name)).ToArray(); TaskJournalRowCount = _journalFilter.Rows(state).Count; TaskJournalVisibleRowCount = tasks.Length;
        if(!tasks.Any(t=>t.TaskId==_journalSelected))_journalSelected=0;
        long epoch = ++_journalRenderEpoch;_journalNoviceAvailability=null;
        if (!RetireJournalNavigation(epoch)) return;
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
                if(_journalFilter.SetMode((int)index))
                {
                    ShowTaskJournal(state,npcs,true,actorName,gender,noviceTargetAvailable:noviceTargetAvailable,craftingAvailable:craftingAvailable);
                    var current=_journalFilterChoice;var currentPanel=_sourcePanel;
                    if(_journalRenderEpoch!=epoch+1||Page!="adventure"||_section!="starter-journal"||_starterBusy||
                        _journalOwner!=state.CharacterId||_journalGeneration!=state.Generation||_journalHistoryRevision!=state.Revision||
                        current is null||currentPanel is null||!GodotObject.IsInstanceValid(current)||current.IsQueuedForDeletion()||
                        !GodotObject.IsInstanceValid(currentPanel)||currentPanel.IsQueuedForDeletion()||!currentPanel.IsInsideTree()||
                        !currentPanel.IsVisibleInTree()||!current.IsInsideTree()||!current.IsVisibleInTree()||current.Disabled||
                        !currentPanel.IsAncestorOf(current))return;
                    current.GrabFocus(); // Last operation: never continue writing after synchronous focus callbacks.
                }
            };
            var historyFilter = new OptionButton { Name="TaskJournalHistoryFilter", Position=new Vector2(272,8), CustomMinimumSize=new Vector2(220,32), ZIndex=10,
                TooltipText="独立历史筛选；不改变业务任务列表或资格" };
            foreach (string label in new[] { "全部后继历史", "仅接取，尚无完成回执", "仅完成记录" }) historyFilter.AddItem(label);
            historyFilter.Select(_journalHistoryPhase); p.AddChild(historyFilter); _journalHistoryFilterChoice = historyFilter;
            OptionButton.ItemSelectedEventHandler historyFilterAction = index => {
                if (epoch != _journalRenderEpoch || _section != "starter-journal" || _starterBusy ||
                    _journalOwner != state.CharacterId || _journalGeneration != state.Generation || _journalHistoryRevision != state.Revision ||
                    !ReferenceEquals(historyFilter, _journalHistoryFilterChoice) || index is < 0 or > 2) return;
                _journalHistoryPhase = (int)index; _journalHistorySelected = 0;
                ShowTaskJournal(state, npcs, true, actorName, gender,noviceTargetAvailable:noviceTargetAvailable,craftingAvailable:craftingAvailable);
                RestoreTaskJournalHistoryFilterFocus(state, epoch, (int)index);
            };
            _journalHistoryFilterAction = historyFilterAction; historyFilter.ItemSelected += historyFilterAction;
            var search=new LineEdit{Name="TaskJournalLocalSearch",ClearButtonEnabled=true,Position=new Vector2(16,48),CustomMinimumSize=new Vector2(476,32),MaxLength=64,
                PlaceholderText="本地标题或 #任务ID；不判断资格",Text=_journalSearch.Text,TooltipText="只筛选本次已确认记录；后继无原始标题，仅按显示标记或#ID查找；搜索框按↓进入首个可见行（只聚焦）"};
            p.AddChild(search);_journalSearchBox=search;
            LineEdit.TextChangedEventHandler searchHandler=text=>{
                if(epoch!=_journalRenderEpoch||_section!="starter-journal"||_starterBusy||!ReferenceEquals(search,_journalSearchBox)||
                    _journalOwner!=state.CharacterId||_journalGeneration!=state.Generation||_journalHistoryRevision!=state.Revision)return;
                if(!_journalSearch.Set(text))return;
                string query=_journalSearch.Text;int caret=search.CaretColumn;
                ShowTaskJournal(state,npcs,true,actorName,gender,noviceTargetAvailable:noviceTargetAvailable,craftingAvailable:craftingAvailable);
                var current=_journalSearchBox;var currentPanel=_sourcePanel;
                bool Owns()=>_journalRenderEpoch==epoch+1&&Page=="adventure"&&_section=="starter-journal"&&!_starterBusy&&
                    _journalOwner==state.CharacterId&&_journalGeneration==state.Generation&&_journalHistoryRevision==state.Revision&&
                    _journalSearch.Text==query&&ReferenceEquals(current,_journalSearchBox)&&ReferenceEquals(currentPanel,_sourcePanel)&&
                    current is not null&&GodotObject.IsInstanceValid(current)&&!current.IsQueuedForDeletion()&&current.IsInsideTree()&&current.IsVisibleInTree()&&current.Editable&&
                    currentPanel is not null&&GodotObject.IsInstanceValid(currentPanel)&&!currentPanel.IsQueuedForDeletion()&&
                    currentPanel.IsInsideTree()&&currentPanel.IsVisibleInTree()&&currentPanel.IsAncestorOf(current)&&current.Text==query;
                if(!Owns())return;
                var focus=current!.GetViewport()?.GuiGetFocusOwner();
                if(focus is not null&&!ReferenceEquals(focus,current))return;
                current.GrabFocus();
                if(!Owns()||!current.HasFocus())return;
                current.CaretColumn=Math.Clamp(caret,0,current.Text.Length); // Last operation; never write after caret callbacks.
            };
            _journalSearchHandler=searchHandler;search.TextChanged+=searchHandler;
            BindJournalSearchRowEntry(search,epoch);
            p.SetVisible("$recommendQuest", false); p.SetVisible("$questInfo", true);
            p.SetVisible("$giveUpBtn", false); p.SetVisible("$questRewardGrid?", false);
            if (p.Object("$questListTable?") is { } table && p.GridTemplate(table) is { } group)
            { TextIn(group, "$name", "任务记录"); VisibleIn(group, "$showBtn", false); VisibleIn(group, "$hideBtn", true); }
            var grid = p.Object("$Grid?") ?? throw new InvalidDataException("journal_source_grid");
            var template = p.GridTemplate(grid) ?? throw new InvalidDataException("journal_source_row"); template.Visible = false;
            var cell = p.GridCell(grid); int i = 0;
            foreach (var task in tasks)
            {
                var slot = p.CloneSubtree(template, grid); slot.Position = template.Position + new Vector2(0, i++ * cell.Y);
                TextIn(slot, "$name", task.Name); VisibleIn(slot, "$SelectOnObj", task.TaskId == _journalSelected && _journalHistorySelected == 0);
                if (FirstButton(slot) is { } button)
                {
                    button.Name = "TaskJournalRow_" + task.TaskId; button.TooltipText = TaskJournalModel.Status(task);
                    Action select = () => { if (epoch != _journalRenderEpoch || _section != "starter-journal" || _starterBusy) return; if(!_journalFilter.Choose(state,task.TaskId))return; _journalSelected = task.TaskId; _journalHistorySelected = 0; ShowTaskJournal(state, npcs, true, actorName, gender,noviceTargetAvailable:noviceTargetAvailable,craftingAvailable:craftingAvailable); };
                    string copyText = $"任务{task.TaskId} · {task.Name}\n上次确认：{TaskJournalModel.Status(task)}\n快照修订：{state.Revision}\n只读记录，不表示当前可接取、交谈或提交。";
                    button.TooltipText += "\n聚焦本行后按 Ctrl+Shift+C 请求复制只读摘要（不触发任务操作）。";
                    BindJournalRowKeys(button,epoch,select,copyText);
                    button.Pressed += () => RunJournalRowSelection("TaskJournalRow_"+task.TaskId,epoch,select);
                }
            }
            if (_quest283Ui is {} countedQuest && countedQuest.CharacterId == state.CharacterId && countedQuest.Generation == state.Generation &&
                countedQuest.PlayerRevision == state.Revision && _journalFilter.Includes(countedQuest.Task)) TaskJournalRowCount++;
            if (_quest283Ui is { } quest && quest.CharacterId == state.CharacterId && quest.Generation == state.Generation && quest.PlayerRevision == state.Revision && _journalFilter.Includes(quest.Task) && _journalSearch.Matches(quest.Task.TaskId,quest.Task.Name))
            {
                var row = p.CloneSubtree(template, grid); row.Position = template.Position + new Vector2(0, i++ * cell.Y);
                TextIn(row, "$name", quest.Task.Name); VisibleIn(row, "$SelectOnObj", false); TaskJournalVisibleRowCount++;
                if (FirstButton(row) is { } button)
                {
                    button.Name = "TaskJournalRow_283"; button.TooltipText = TaskJournalModel.Status(quest.Task);
                    BindJournalRowKeys(button,epoch,null);
                    button.Pressed += () => { if (epoch == _journalRenderEpoch && _section == "starter-journal" && !_starterBusy) Quest283JournalRequested?.Invoke(); };
                }
            }
            foreach (var history in historyRows)
            {
                var row = p.CloneSubtree(template, grid); row.Position = template.Position + new Vector2(0, i++ * cell.Y);
                TextIn(row, "$name", "历史·" + history.TaskId + (history.Phase == "completed" ? "（完成）" : "（接取）"));
                VisibleIn(row, "$SelectOnObj", _journalHistorySelected == history.TaskId);
                if (FirstButton(row) is {} button)
                {
                    button.Name = "TaskJournalHistoryRow_" + history.TaskId; button.TooltipText = "只查看此快照的历史收据，不打开任务操作";
                    Action historyAction = () => {
                        if (epoch != _journalRenderEpoch || _section != "starter-journal" || _starterBusy ||
                            _journalOwner != state.CharacterId || _journalGeneration != state.Generation || _journalHistoryRevision != state.Revision ||
                            !TaskJournalModel.ContinuationRows(state, _journalHistoryPhase).Any(r => r.TaskId == history.TaskId && _journalSearch.Matches(r.TaskId,"历史·"+r.TaskId))) return;
                        _journalHistorySelected = history.TaskId; ShowTaskJournal(state, npcs, true, actorName, gender,noviceTargetAvailable:noviceTargetAvailable,craftingAvailable:craftingAvailable);
                    };
                    BindJournalRowKeys(button,epoch,historyAction);
                    Action selectedHistory = () => RunJournalRowSelection("TaskJournalHistoryRow_"+history.TaskId,epoch,historyAction);
                    _journalHistoryButtons.Add((button, selectedHistory)); button.Pressed += selectedHistory;
                }
            }
            var selected = tasks.SingleOrDefault(t => t.TaskId == _journalSelected);
            if (_journalHistorySelected != 0)
            {
                p.SetText("$questName", "独立后继历史·" + _journalHistorySelected);
                int historyId=_journalHistorySelected;
                string historyText="快照修订："+state.Revision+"\n"+TaskJournalModel.ContinuationDetail(state,historyId);
                p.SetText("$questStatus", "复制此只读历史记录"); p.SetText("$questDesc", TaskJournalModel.ContinuationDetail(state, historyId));
                p.SetText("$chequeReward", "");
                Button? copyButton=null;
                bool CopyCurrent()=>epoch==_journalRenderEpoch&&_section=="starter-journal"&&!_starterBusy&&
                    ReferenceEquals(_sourcePanel,p)&&_journalOwner==state.CharacterId&&_journalGeneration==state.Generation&&
                    _journalHistoryRevision==state.Revision&&_journalHistorySelected==historyId&&
                    TaskJournalModel.ContinuationRows(state,_journalHistoryPhase).Any(r=>r.TaskId==historyId&&_journalSearch.Matches(r.TaskId,"历史·"+r.TaskId))&&
                    copyButton is not null&&GodotObject.IsInstanceValid(copyButton)&&!copyButton.IsQueuedForDeletion()&&copyButton.IsVisibleInTree();
                Action copyHistory=()=>
                {
                    if(!CopyCurrent())return;
                    if(!DisplayServer.HasFeature(DisplayServer.Feature.Clipboard))
                    {if(CopyCurrent())p.SetText("$questStatus","此环境不支持剪贴板");return;}
                    DisplayServer.ClipboardSet(historyText);
                    if(CopyCurrent())p.SetText("$questStatus","已请求复制只读历史记录");
                };
                copyButton=p.Bind("$questStatus",copyHistory,"TaskJournalCopyHistory");
                if(copyButton is not null)
                {
                    _journalNavigateButton=copyButton;_journalNavigateAction=copyHistory;
                    copyButton.Disabled=false;
                    if(!CopyCurrent())return;
                    // The same explicit copy action is reachable by Tab; never focus or copy automatically.
                    copyButton.FocusMode=Control.FocusModeEnum.All;
                    if(!CopyCurrent())return;
                    copyButton.TooltipText="只复制本机剪贴板：当前选定历史的快照修订与接取/完成收据。不发送、不导航、不接取或提交。";
                    if(!CopyCurrent())return;
                    if(p.Component<Label>("$questStatus") is {} historyLabel)
                    {
                        void FitHistoryCopyHitbox()
                        {
                            if(!CopyCurrent()||!GodotObject.IsInstanceValid(historyLabel)||historyLabel.IsQueuedForDeletion())return;
                            copyButton!.Position=historyLabel.Position;
                            if(!CopyCurrent())return;
                            copyButton!.Size=historyLabel.Size;
                        }
                        _journalStatusLabel=historyLabel;_journalStatusLayoutAction=FitHistoryCopyHitbox;
                        historyLabel.ItemRectChanged+=FitHistoryCopyHitbox;FitHistoryCopyHitbox();
                    }
                }
            }
            else if (selected is not null)
            {
                p.SetText("$questName", selected.Name); p.SetText("$questStatus", TaskJournalModel.Detail(selected, npcs));
                string description=TaskJournalSource.Description(selected,actorName,gender);
                if(selected.TaskId==279&&selected.Accepted&&!selected.Completed)
                    description=(state.NoviceHunting?.HeldVerifiedTailCount is int held
                        ? "上次确认：行囊中合法兔尾 "+held+"/5（快照修订 "+state.Revision+"）。\n以当前交付菜单为准；物品变化后请重新打开任务日志核对。\n\n"
                        : "此快照未提供合法兔尾数量；不以击杀或历史拾取数推算。\n\n")+description;
                bool noviceObjective=TaskJournalModel.UsesNoviceTargets(selected);
                bool craftingObjective=selected.TaskId==282&&selected.Accepted&&!selected.Completed&&!selected.ObjectiveMet;
                if(noviceObjective)description="【NEW：点击前往已确认狩猎目标】\n优先尚未拾取的兔尾，否则前往存活兔子；不预测掉落。到达后仍须自行攻击或拾取。\n\n"+description;
                if(craftingObjective)description="【NEW：点击打开制作·窝头】\n只打开现有制作界面；仍须核对服务器条件并自行点击制作，不自动制作、休息或消费。\n\n"+description;
                p.SetText("$questDesc",description);
                if(noviceObjective||craftingObjective)
                {
                    bool ObjectiveCurrent()=>epoch==_journalRenderEpoch&&_section=="starter-journal"&&!_starterBusy&&
                        ReferenceEquals(_sourcePanel,p)&&_journalOwner==state.CharacterId&&_journalGeneration==state.Generation&&
                        _journalSelected==selected.TaskId&&GodotObject.IsInstanceValid(p)&&!p.IsQueuedForDeletion();
                    bool ObjectiveAvailable()=>craftingObjective?craftingAvailable?.Invoke(selected.TaskId)==true:noviceTargetAvailable?.Invoke(selected.TaskId)==true;
                    Button? objectiveButton=null;
                    Action objectiveAction=()=>{
                        if(!ObjectiveCurrent()||objectiveButton is null||!GodotObject.IsInstanceValid(objectiveButton)||
                            objectiveButton.IsQueuedForDeletion()||!objectiveButton.IsVisibleInTree()||objectiveButton.Disabled||!p.IsAncestorOf(objectiveButton))return;
                        if(!ObjectiveAvailable()){objectiveButton.Disabled=true;return;}
                        if(craftingObjective)StarterJournalCraftingRequested?.Invoke(state,selected.TaskId);
                        else StarterJournalNoviceTargetRequested?.Invoke(state,selected.TaskId);
                    };
                    if(p.Component<Label>("$questDesc") is{} objectiveLabel&&objectiveLabel.GetParent() is Control objectiveParent)
                    {
                        if(!ObjectiveCurrent()||!GodotObject.IsInstanceValid(objectiveParent)||objectiveParent.IsQueuedForDeletion())return;
                        objectiveButton=new Button{Name=craftingObjective?"Task282OpenCrafting":"Task279ObjectiveNavigate",Flat=true,MouseFilter=Control.MouseFilterEnum.Stop,
                            FocusMode=Control.FocusModeEnum.All,ZIndex=Math.Clamp(objectiveLabel.ZIndex+1,-4096,4096),ZAsRelative=objectiveLabel.ZAsRelative};
                        objectiveButton.Pressed+=objectiveAction;
                        objectiveParent.AddChild(objectiveButton);
                        if(!ObjectiveCurrent())return;
                        bool Live()=>ObjectiveCurrent()&&GodotObject.IsInstanceValid(objectiveButton)&&!objectiveButton.IsQueuedForDeletion()&&
                            GodotObject.IsInstanceValid(objectiveLabel)&&!objectiveLabel.IsQueuedForDeletion()&&p.IsAncestorOf(objectiveButton)&&ReferenceEquals(objectiveButton.GetParent(),objectiveParent);
                        if(!Live())return;
                        void RefreshObjectiveAvailability(){if(!Live())return;bool available=ObjectiveAvailable();if(!Live())return;if(objectiveButton.Disabled==available)objectiveButton.Disabled=!available;}
                        _journalNoviceAvailability=RefreshObjectiveAvailability;
                        objectiveButton.MouseEntered+=RefreshObjectiveAvailability;
                        objectiveButton.FocusEntered+=RefreshObjectiveAvailability;
                        RefreshObjectiveAvailability();if(!Live())return;
                        objectiveButton.FocusMode=Control.FocusModeEnum.All;if(!Live())return;
                        objectiveButton.TooltipText=craftingObjective?"NEW：打开现有制作界面核对窝头配方；不自动制作、休息或消费。原交付人物动作保留。":"NEW：前往已确认兔尾或存活兔子；仅移动，不自动攻击、拾取或交谈。上方任务人物动作保留。状态不可用时请重新打开任务日志核对。";
                        if(!Live())return;
                        void FitObjective(){if(!Live())return;objectiveButton.Position=objectiveLabel.Position;if(!Live())return;objectiveButton.Size=objectiveLabel.Size;}
                        objectiveLabel.ItemRectChanged+=FitObjective;FitObjective();if(!Live())return;
                    }
                }
                p.SetText("$chequeReward", TaskJournalModel.EarnedRewards(state, selected));
                var shownContact=TaskJournalModel.Contact(selected,npcs);
                bool talk=shownContact?.CanContact==true;
                Action navigateAction = () => {
                    if(epoch!=_journalRenderEpoch||_section!="starter-journal"||_starterBusy||
                        _journalOwner!=state.CharacterId||_journalGeneration!=state.Generation||_journalSelected!=selected.TaskId)return;
                    if(talk)StarterJournalTalkRequested?.Invoke(state,selected.TaskId,shownContact!.Key);
                    else StarterJournalNavigateRequested?.Invoke(state,selected.TaskId);
                };
                if (p.Bind("$questStatus", navigateAction, "TaskJournalNavigate") is { } navigate)
                {
                    _journalNavigateButton = navigate; _journalNavigateAction = navigateAction;
                    navigate.Disabled = !TaskJournalModel.UsesPracticeTargets(selected) && TaskJournalModel.Contact(selected, npcs) is null;
                    bool NavigationCurrent()=>epoch==_journalRenderEpoch&&_section=="starter-journal"&&
                        ReferenceEquals(_sourcePanel,p)&&ReferenceEquals(_journalNavigateButton,navigate)&&
                        GodotObject.IsInstanceValid(navigate)&&!navigate.IsQueuedForDeletion();
                    if(!NavigationCurrent())return;
                    // Expose only this existing explicit action to Tab. Never focus or invoke it automatically.
                    navigate.FocusMode=navigate.Disabled?Control.FocusModeEnum.None:Control.FocusModeEnum.All;
                    if(!NavigationCurrent())return;
                    navigate.TooltipText = TaskJournalModel.UsesPracticeTargets(selected) ? "前往尚未击倒的木桩；只走路，不会自动攻击" : talk ? "与当前身旁的任务人物交谈（不自动接取或提交）" : TaskJournalModel.UsesNpcApproach(selected) ? "靠近任务人物并交谈；仅打开菜单，不自动接取或提交" : "前往当前泉州场景中的任务人物";
                    if (p.Component<Label>("$questStatus") is { } status)
                    {
                        // NEW retained-label hitbox repair: follow only the
                        // rendered status label, never the whole details panel.
                        void FitStatusHitbox()
                        {
                            if (!NavigationCurrent()||!GodotObject.IsInstanceValid(status)||status.IsQueuedForDeletion()) return;
                            navigate.Position = status.Position;
                            if(!NavigationCurrent()||!GodotObject.IsInstanceValid(status)||status.IsQueuedForDeletion())return;
                            navigate.Size = status.Size;
                        }
                        _journalStatusLabel = status; _journalStatusLayoutAction = FitStatusHitbox;
                        status.ItemRectChanged += FitStatusHitbox; FitStatusHitbox();
                    }
                    if(!NavigationCurrent())return;
                    string contactDetail=TaskJournalModel.Detail(selected,npcs);
                    long contactUpdate=0;
                    // Keep the current controls, selection, filters and scroll regions.
                    // This callback projects admitted NPC values, never task eligibility.
                    _journalContactRefresh=(shown,freshNpcs,sourceCurrent)=>{
                        long update=++contactUpdate;
                        bool Current()=>sourceCurrent()&&NavigationCurrent()&&update==contactUpdate&&
                            ReferenceEquals(shown,state)&&Page=="adventure"&&!_starterBusy&&
                            _journalOwner==state.CharacterId&&_journalGeneration==state.Generation&&
                            _journalHistoryRevision==state.Revision&&_journalHistorySelected==0&&_journalSelected==selected.TaskId&&
                            GodotObject.IsInstanceValid(p)&&!p.IsQueuedForDeletion()&&p.IsInsideTree()&&p.IsVisibleInTree();
                        if(!Current())return;
                        var next=TaskJournalModel.Contact(selected,freshNpcs);
                        string detail=TaskJournalModel.Detail(selected,freshNpcs);
                        bool changed=detail!=contactDetail||next?.Key!=shownContact?.Key||next?.CanContact!=shownContact?.CanContact;
                        npcs=freshNpcs; // Existing later row/filter actions now project the same confirmed contacts.
                        if(!changed)return;
                        var scroll=SourcePrefabView.Descendants(p).OfType<SourceScrollRegion>().FirstOrDefault(x=>x.Name=="TaskJournalDetailScroll");
                        float offset=scroll?.Offset??0;
                        shownContact=next;talk=next?.CanContact==true;contactDetail=detail;
                        p.SetText("$questStatus",detail);if(!Current())return;
                        navigate.Disabled=!TaskJournalModel.UsesPracticeTargets(selected)&&next is null;if(!Current())return;
                        navigate.FocusMode=navigate.Disabled?Control.FocusModeEnum.None:Control.FocusModeEnum.All;if(!Current())return;
                        navigate.TooltipText=TaskJournalModel.UsesPracticeTargets(selected)?"前往尚未击倒的木桩；只走路，不会自动攻击":
                            talk?"与当前身旁的任务人物交谈（不自动接取或提交）":TaskJournalModel.UsesNpcApproach(selected)?"靠近任务人物并交谈；仅打开菜单，不自动接取或提交":"前往当前泉州场景中的任务人物";
                        if(!Current())return;
                        if(p.Object("$questInfo") is{} info)p.ReflowSourceTable(info);
                        if(!Current())return;
                        if(scroll is not null&&GodotObject.IsInstanceValid(scroll)&&!scroll.IsQueuedForDeletion()&&p.IsAncestorOf(scroll))scroll.SetOffset(offset);
                    };
                }
            }
            else
            {
                // No synthetic task selection or authority: only the separately confirmed history.
                p.SetText("$questName", ""); p.SetText("$questStatus", "");
                bool hasOrdinaryRecords = state.Tasks.Count > 0 || (_quest283Ui is {} knownQuest &&
                    knownQuest.CharacterId == state.CharacterId && knownQuest.Generation == state.Generation && knownQuest.PlayerRevision == state.Revision);
                p.SetText("$questDesc", TaskJournalVisibleRowCount == 0
                    ? (hasOrdinaryRecords ? "普通任务记录在当前搜索/阶段筛选下无匹配。" : "此快照未列出普通任务记录；不判断任务资格。") +
                      "\n可用搜索框清空按钮清除搜索，并将阶段选为‘全部记录’；后继历史另选‘全部后继历史’。仅改变本地显示。"
                    : "");
                p.SetText("$chequeReward", (_journalHistoryPhase != 0 || _journalSearch.Text.Length > 0) && OrdinaryContinuationJournalRules.Valid(state) && state.ContinuationJournal is { Rows.Count: > 0 }
                    ? historyRows.Length == 0 ? "当前本地搜索/历史筛选无匹配；不判断任务资格。" : "请选择上方匹配的只读历史记录查看详情；不判断任务资格。"
                    : TaskJournalModel.ContinuationRecords(state));
                if (p.Component<Button>("$questStatus") is {} emptyNavigate)
                { emptyNavigate.Disabled = true; emptyNavigate.MouseFilter = Control.MouseFilterEnum.Ignore; emptyNavigate.FocusMode = Control.FocusModeEnum.None; }
            }
            if (p.Object("$rewardTable") is { } rewards) p.ReflowSourceTable(rewards);
            if (p.Object("$questInfo") is { } info) p.ReflowSourceTable(info);
            if (p.Object("Scroll View") is { } left) p.MakePanelScroll(left, "TaskJournalListScroll", true)?.SetOffset(leftOffset);
            if (p.Object("$rightScrollView") is { } right) p.MakePanelScroll(right, "TaskJournalDetailScroll", true)?.SetOffset(rightOffset);
            BindTaskJournalRefresh(p,state,epoch);
            BindTaskJournalHudTracking(p,state,epoch);
            BindTaskJournalContactMap(p,state,npcs,epoch);
            BindTaskJournalReward(p,state,epoch);
        }
        finally { _starterRendering = false; }
    }
}

using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Shared;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    public event Action<StarterStoryMenu>? Quest283Requested;
    public event Action? Quest283JournalRequested;
    public event Action<Quest283State>? Quest293Requested;
    public event Action<Quest283State>? Quest283NavigateRequested;
    public event Action<Quest283State>? Quest283TalkRequested;
    private Quest283State? _quest283Ui;
    private long _quest283JournalEpoch;
    public void ObserveQuest283(Quest283State? state)
    {
        _quest283Ui = state;
        if (_starterMenu is { NpcKey: Quest283Contract.Yesou } menu && _section == "starter-npc" && StarterStoryTaskId == 0)
        { _starterMenu = null; ShowStarterStoryMenu(menu, _starterActorName, _starterTown); }
    }
    private bool OffersQuest283(StarterStoryMenu menu) => _quest283Ui is { Enabled: true, Saved: true, Phase: "unaccepted" } state &&
        state.CharacterId == menu.CharacterId && state.Generation == menu.Generation && state.PlayerRevision == menu.Revision;
    public void ResetQuest283Ui() { _quest283Ui = null; ++_quest283JournalEpoch; }
    public void ShowQuest283Journal(Quest283State state, IReadOnlyList<AdventureVisibleNpc> npcs, string actorName)
    {
        if (Page != "adventure") return;
        long epoch = ++_quest283JournalEpoch;
        TaskJournalRowCount = 1; _journalSelected = 283;
        if (WantedEnvelopeProbeOnly) return;
        _starterRendering = true;
        try
        {
            // Same source prefab, field and retained scroll semantics as the
            // original task journal. Never synthesize a StarterStoryState.
            var p = OpenRetainedPanel("LegacyQuestListForm", "starter-journal");
            p.SetVisible("$recommendQuest", false); p.SetVisible("$questInfo", true);
            p.SetVisible("$giveUpBtn", false); p.SetVisible("$questRewardGrid?", false);
            if (p.Object("$questListTable?") is { } table && p.GridTemplate(table) is { } group)
            { TextIn(group, "$name", "任务记录"); VisibleIn(group, "$showBtn", false); VisibleIn(group, "$hideBtn", true); }
            var grid = p.Object("$Grid?") ?? throw new InvalidDataException("quest283_source_grid");
            var template = p.GridTemplate(grid) ?? throw new InvalidDataException("quest283_source_row"); template.Visible = false;
            var row = p.CloneSubtree(template, grid); row.Position = template.Position;
            TextIn(row, "$name", state.Task.Name); VisibleIn(row, "$SelectOnObj", true);
            if (FirstButton(row) is { } rowButton) { rowButton.Name = "TaskJournalRow_283"; rowButton.Disabled = true; }
            p.SetText("$questName", state.Task.Name);
            var contact = TaskJournalModel.Contact(state.Task, npcs);
            bool talk = contact?.CanContact == true;
            string status = TaskJournalModel.Detail(state.Task, npcs);
            if (state.Enabled && contact is not null) status = (talk ? "【点击与任务人物交谈】\n" : "【点击前往任务人物】\n") + status;
            if (!state.Enabled) status += "\n当前服务器未开放此任务操作。";
            p.SetText("$questStatus", status);
            p.SetText("$questDesc", "原始接取对白：\n" + SourcePrefabView.PlainSourceText(GsText(string.Join("\n", state.Task.AcceptDialogue)), "野叟", actorName) +
                "\n\n原文记录；交付对白原文为空。当前采用NEW有限任务协议。");
            p.SetText("$chequeReward", state.Phase == "completed" ? "完成时实发：\n经验 +" + state.CompletionExperience +
                "\n门派：少林\n历史回执；不代表当前经验余额，不会重复发放。" : "尚未完成，暂无实发奖励回执。");
            if (p.Bind("$questStatus", () => {
                if (epoch != _quest283JournalEpoch || _section != "starter-journal" || _starterBusy || !ReferenceEquals(state, _quest283Ui)) return;
                if (talk) Quest283TalkRequested?.Invoke(state); else Quest283NavigateRequested?.Invoke(state);
            }, "Quest283JournalNavigate") is { } navigate)
            {
                navigate.Disabled = !state.Enabled || contact is null;
                navigate.TooltipText = talk ? "显式打开当前身旁任务人物的菜单，不自动接取或提交；联系人过期时不改为移动。" : "前往当前场景的任务人物；到达后自行交谈";
                if (p.Component<Label>("$questStatus") is { } label)
                { navigate.Position = label.Position; navigate.Size = label.Size; }
            }
            if(state.Phase=="completed")
            {
                bool CurrentSuccessor()=>epoch==_quest283JournalEpoch&&Page=="adventure"&&_section=="starter-journal"&&
                    ReferenceEquals(state,_quest283Ui)&&ReferenceEquals(p,_sourcePanel)&&
                    GodotObject.IsInstanceValid(p)&&!p.IsQueuedForDeletion()&&p.IsInsideTree()&&p.IsVisibleInTree();
                p.SetVisible("$giveUpBtn",true);p.SetText("$giveUpBtn","查看293后续任务（NEW）");
                if(p.Bind("$giveUpBtn",()=>{if(CurrentSuccessor()&&!_starterBusy)Quest293Requested?.Invoke(state);},"Quest293ReadSuccessor") is { } next)
                {
                    next.Disabled=!CurrentSuccessor()||_starterBusy;
                    if(!CurrentSuccessor())return;
                    next.FocusMode=FocusModeEnum.All;if(!CurrentSuccessor())return;
                    next.TooltipText="只读取293状态；不是接取或提交，仅新293角色可操作。";
                    if(!CurrentSuccessor())return;
                    _starterButtons.Add(next);
                }
            }
            if (p.Object("$rewardTable") is { } rewards) p.ReflowSourceTable(rewards);
            if (p.Object("$questInfo") is { } info) p.ReflowSourceTable(info);
            if (p.Object("Scroll View") is { } left) p.MakePanelScroll(left, "TaskJournalListScroll", true);
            if (p.Object("$rightScrollView") is { } right) p.MakePanelScroll(right, "TaskJournalDetailScroll", true);
        }
        finally { _starterRendering = false; }
    }
}

using Godot;
using Jianxia2.Shared;

namespace Jianxia2.Client.UI;

public partial class GameUi
{
    private Button? _journalTrackButton;
    private Action? _journalTrackAction;

    // NEW local display preference. No request, movement, or task authorization.
    private void BindTaskJournalHudTracking(SourcePrefabView panel,StarterStoryState state,long epoch)
    {
        bool Current()=>epoch==_journalRenderEpoch&&Page=="adventure"&&_section=="starter-journal"&&
            ReferenceEquals(panel,_sourcePanel)&&_journalOwner==state.CharacterId&&_journalGeneration==state.Generation&&
            _journalHistoryRevision==state.Revision&&GodotObject.IsInstanceValid(panel)&&!panel.IsQueuedForDeletion()&&
            panel.IsInsideTree()&&panel.IsVisibleInTree();
        if(!Current())return;
        var old=_journalTrackButton;var oldAction=_journalTrackAction;
        _journalTrackButton=null;_journalTrackAction=null;
        if(old is not null)
        {
            _starterButtons.Remove(old);
            if(GodotObject.IsInstanceValid(old))
            {if(oldAction is not null)old.Pressed-=oldAction;if(!old.IsQueuedForDeletion())old.QueueFree();}
        }
        if(!Current())return;
        int taskId=_journalSelected;
        bool Trackable()=>Current()&&!_starterBusy&&_journalHistorySelected==0&&_journalSelected==taskId&&
            _hudActor==state.CharacterId&&_hudGeneration==state.Generation&&_hudTaskSelection.InScope&&
            ReferenceEquals(state,_hudTaskSelection.State)&&taskId!=283&&
            state.Tasks.Any(t=>t.TaskId==taskId&&t.Accepted&&!t.Completed);
        // Completed, unaccepted and independent history records cannot become active HUD tracking.
        if(!Trackable())return;
        var button=new Button{Name="TaskJournalTrackSelected",Text="追踪当前任务",Position=new(508,48),
            CustomMinimumSize=new(190,32),FocusMode=Control.FocusModeEnum.All,ZIndex=10,
            TooltipText="NEW：将当前选中记录设为泉州HUD追踪。仅改变本地显示；待交付不代表当前可提交，不会移动、交谈或接交任务。"};
        panel.AddChild(button);
        if(!Trackable()){if(GodotObject.IsInstanceValid(button)&&!button.IsQueuedForDeletion())button.QueueFree();return;}
        int displayedSelection=_hudTaskSelection.Selection;
        var displayedHistory=_hudHistorySelection.Selected;
        bool ButtonCurrent()=>Trackable()&&ReferenceEquals(button,_journalTrackButton)&&GodotObject.IsInstanceValid(button)&&
            !button.IsQueuedForDeletion()&&button.IsInsideTree()&&button.IsVisibleInTree()&&panel.IsAncestorOf(button);
        bool DisplayCurrent()=>displayedSelection==_hudTaskSelection.Selection&&ReferenceEquals(displayedHistory,_hudHistorySelection.Selected);
        bool stopping=false;
        void RefreshButton()
        {
            if(!ButtonCurrent())return;
            displayedSelection=_hudTaskSelection.Selection;displayedHistory=_hudHistorySelection.Selected;
            stopping=displayedHistory is null&&_hudTaskSelection.SelectedTask?.TaskId==taskId;
            button.Text=stopping?"取消当前追踪":"追踪当前任务";
            if(!ButtonCurrent()||!DisplayCurrent())return;
            button.TooltipText=stopping
                ?"NEW：关闭泉州任务HUD追踪，包括当前自动选择。仅改变本地显示，不放弃任务；可再次明确追踪。"
                :"NEW：将当前选中记录设为泉州HUD追踪。仅改变本地显示，不会移动、交谈或接交任务。";
        }
        Action action=()=>
        {
            if(!ButtonCurrent()||button.Disabled)return;
            // A changed HUD choice must not turn a displayed cancel into a new track (or vice versa).
            if(!DisplayCurrent()){RefreshButton();return;}
            if(!_hudTaskSelection.Choose(state,stopping?-1:taskId))return;
            _hudHistorySelection.ClearSelection();
            RenderAdventureTaskSelection();
            if(ButtonCurrent())RefreshButton(); // Recheck after synchronous HUD callbacks.
        };
        _journalTrackButton=button;_journalTrackAction=action;
        _starterButtons.Add(button);button.Pressed+=action;
        button.MouseEntered+=RefreshButton;button.FocusEntered+=RefreshButton;
        RefreshButton();
    }
}

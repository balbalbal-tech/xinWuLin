using Godot;
using Jianxia2.Shared;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    private readonly OrdinaryContinuationHudSelection _hudHistorySelection=new();
    private OptionButton? _hudHistoryChoice;
    private OptionButton.ItemSelectedEventHandler? _hudHistoryChoiceHandler;
    private long _hudHistoryEpoch;
    private void BindAdventureHudHistory(Control tracker)
    {
        var choice=new OptionButton{Name="AdventureHudContinuationSelection",TooltipText="明确选择上次确认的后继历史；不会读取、移动或提交任务"};
        tracker.AddChild(choice);Ui.Anchor(choice,LayoutPreset.TopLeft,new(0,230),new(352,36));_hudHistoryChoice=choice;
        RenderAdventureHudHistory();
    }
    private void ObserveAdventureHudHistoryOwner(BusinessActorState actor,AdventureMovementState movement)
    {
        if(_hudHistorySelection.ObserveOwner(actor.CharacterId,actor.Generation,movement.GsMap,movement.ClientMap,movement.Session))RenderAdventureHudHistory();
    }
    private void RenderAdventureHudHistory()
    {
        long epoch=++_hudHistoryEpoch;
        var choice=_hudHistoryChoice;var old=_hudHistoryChoiceHandler;_hudHistoryChoiceHandler=null;
        if(choice is null||!GodotObject.IsInstanceValid(choice))return;
        if(old is not null)choice.ItemSelected-=old;
        bool Current()=>epoch==_hudHistoryEpoch&&ReferenceEquals(choice,_hudHistoryChoice)&&GodotObject.IsInstanceValid(choice)&&!choice.IsQueuedForDeletion();
        var state=_hudHistorySelection.State;
        choice.Clear();if(!Current())return;
        choice.AddItem("不追踪后继历史",0);
        var ids=new List<int>{0};
        if(state?.ContinuationJournal is{} snapshot)
            foreach(var row in snapshot.Rows){ids.Add(row.TaskId);choice.AddItem("历史·"+row.TaskId+(row.Phase=="completed"?"（完成）":"（仅接取）"),ids.Count-1);}
        choice.Select(Math.Max(0,ids.IndexOf(_hudHistorySelection.Selection)));if(!Current())return;
        choice.Disabled=state?.ContinuationJournal is not {Rows.Count:>0};if(!Current())return;
        choice.Visible=_hudHistorySelection.InScope;if(!Current())return;
        OptionButton.ItemSelectedEventHandler handler=index=>{
            if(!Current()||Page!="adventure"||state is null||index<0||index>=ids.Count)return;
            if(_hudHistorySelection.Choose(state,ids[(int)index]))RenderAdventureTaskSelection();
        };
        _hudHistoryChoiceHandler=handler;choice.ItemSelected+=handler;
        if(!_hudHistorySelection.InScope||_hudHistorySelection.Selected is not{} selected||state is null)return;
        string name="后继历史·任务"+selected.TaskId;
        string detail=(selected.Phase=="completed"?"已记录完成 · 实发经验+"+selected.Experience:"已记录接取 · 尚无完成回执")+
            "\n上次确认修订 "+state.Revision+"\n仅历史，不判断当前资格；点击打开日志";
        AdventureHudTaskText=name+"\n"+detail;
        if(_hudTaskName is{} title&&GodotObject.IsInstanceValid(title))title.Text=name;
        if(!Current())return;
        if(_hudTaskDetail is{} body&&GodotObject.IsInstanceValid(body))
        { body.Text=detail; if(!Current()||!GodotObject.IsInstanceValid(body))return; body.TooltipText=AdventureHudTaskText; }
    }
    private void ResetAdventureHudHistory()
    {
        ++_hudHistoryEpoch;var choice=_hudHistoryChoice;var handler=_hudHistoryChoiceHandler;
        _hudHistoryChoice=null;_hudHistoryChoiceHandler=null;_hudHistorySelection.Reset();
        if(choice is not null&&GodotObject.IsInstanceValid(choice)&&handler is not null)choice.ItemSelected-=handler;
    }
}

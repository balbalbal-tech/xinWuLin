using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    public event Action? OrdinaryBandagePocketDiscardOpenRequested, OrdinaryBandagePocketDiscardCheckRequested;
    public event Action<OrdinaryBandagePocketDiscardState>? OrdinaryBandagePocketDiscardRefreshRequested;
    public event Action<OrdinaryBandagePocketDiscardState,OrdinaryBandagePocketDiscardItem>? OrdinaryBandagePocketDiscardRequested;
    private uint _pocketDiscardOwner;
    private int _pocketDiscardGeneration,_pocketDiscardMap;
    private string _pocketDiscardMovement="";
    private long _pocketDiscardEpoch,_pocketDiscardRender;
    private OrdinaryBandagePocketDiscardState? _pocketDiscardState;
    private OrdinaryBandagePocketDiscardItem? _pocketDiscardSelection;
    private bool _pocketDiscardBusy,_pocketDiscardFresh,_pocketDiscardUnknown,_pocketDiscardArmed;
    private string _pocketDiscardNotice="";
    private VBoxContainer? _pocketDiscardPanel;
    private OptionButton? _pocketDiscardChoice;
    private OptionButton.ItemSelectedEventHandler? _pocketDiscardChoiceHandler;
    private readonly List<(Button Button,Action Handler)> _pocketDiscardHandlers=[];
    private static bool PocketDiscardLive(GodotObject? value)=>value is Node n&&GodotObject.IsInstanceValid(n)&&!n.IsQueuedForDeletion();

    private void RetirePocketDiscardPanel()
    {
        var panel=_pocketDiscardPanel;var choice=_pocketDiscardChoice;var choose=_pocketDiscardChoiceHandler;
        var handlers=_pocketDiscardHandlers.ToArray();
        _pocketDiscardPanel=null;_pocketDiscardChoice=null;_pocketDiscardChoiceHandler=null;_pocketDiscardHandlers.Clear();
        foreach(var (button,handler) in handlers)if(GodotObject.IsInstanceValid(button))button.Pressed-=handler;
        if(choice is not null&&GodotObject.IsInstanceValid(choice)&&choose is not null)choice.ItemSelected-=choose;
        if(PocketDiscardLive(panel))panel!.QueueFree();
    }
    public void ResetOrdinaryBandagePocketDiscard()
    {
        ++_pocketDiscardEpoch;++_pocketDiscardRender;
        _pocketDiscardOwner=0;_pocketDiscardGeneration=_pocketDiscardMap=0;_pocketDiscardMovement="";
        _pocketDiscardState=null;_pocketDiscardSelection=null;
        _pocketDiscardBusy=_pocketDiscardFresh=_pocketDiscardUnknown=_pocketDiscardArmed=false;_pocketDiscardNotice="";
        RetirePocketDiscardPanel();
    }
    public void BindOrdinaryBandagePocketDiscardScope(uint characterId,int generation,string movementSession,int gsMap)
    {
        if(Page!="adventure"||characterId==0||generation<1||string.IsNullOrEmpty(movementSession)||gsMap is not (100 or 204))
        {ResetOrdinaryBandagePocketDiscard();return;}
        if(_pocketDiscardOwner==characterId&&_pocketDiscardGeneration==generation&&_pocketDiscardMovement==movementSession&&_pocketDiscardMap==gsMap)return;
        long epoch=_pocketDiscardEpoch,render=_pocketDiscardRender;
        ResetOrdinaryBandagePocketDiscard();
        if(_pocketDiscardEpoch!=epoch+1||_pocketDiscardRender!=render+1||_pocketDiscardOwner!=0||Page!="adventure")return;
        _pocketDiscardOwner=characterId;_pocketDiscardGeneration=generation;_pocketDiscardMovement=movementSession;_pocketDiscardMap=gsMap;
    }
    public void ShowOrdinaryBandagePocketDiscard(OrdinaryBandagePocketDiscardState? state,bool busy,bool fresh,bool unknown,string notice)
    {
        if(Page!="adventure"||_pocketDiscardOwner==0)return;
        if(state is not null&&(state.CharacterId!=_pocketDiscardOwner||state.Generation!=_pocketDiscardGeneration||
            state.MovementSession!=_pocketDiscardMovement||state.GsMap!=_pocketDiscardMap))return;
        if(state is not null&&_pocketDiscardState is{} old&&(state.ActorRevision<old.ActorRevision||state.PlayerRevision<old.PlayerRevision||
            state.PositionRevision<old.PositionRevision||state.DiscardRevision<old.DiscardRevision))return;
        _pocketDiscardState=state;_pocketDiscardBusy=busy;_pocketDiscardFresh=fresh;_pocketDiscardUnknown=unknown;
        _pocketDiscardNotice=notice;_pocketDiscardSelection=null;_pocketDiscardArmed=false;
        RenderPocketDiscardPanel();
    }
    private void RenderPocketDiscardPanel(bool restoreChoiceFocus=false)
    {
        long epoch=_pocketDiscardEpoch,render=++_pocketDiscardRender;
        var state=_pocketDiscardState;var selected=_pocketDiscardSelection;
        RetirePocketDiscardPanel();
        bool Scope()=>epoch==_pocketDiscardEpoch&&render==_pocketDiscardRender&&Page=="adventure"&&_pocketDiscardOwner!=0&&
            ReferenceEquals(state,_pocketDiscardState)&&ReferenceEquals(selected,_pocketDiscardSelection);
        var regions=_adventureHud?.Object("MainWindow")?.GetNodeOrNull<Control>("AdventureHudRegions");
        if(!Scope()||!PocketDiscardLive(regions)||WantedEnvelopeProbeOnly)return;
        var box=new VBoxContainer{Name="OrdinaryBandagePocketDiscardPanel",CustomMinimumSize=new(390,0),MouseFilter=MouseFilterEnum.Stop};
        Ui.Anchor(box,LayoutPreset.BottomRight,new(-420,-460),new(390,290));
        bool Current()=>Scope()&&ReferenceEquals(box,_pocketDiscardPanel)&&PocketDiscardLive(box)&&box.IsInsideTree()&&box.IsVisibleInTree();
        bool actionable=_pocketDiscardFresh&&!_pocketDiscardBusy&&!_pocketDiscardUnknown&&state is{Saved:true,CanDiscard:true};
        int index=state is null||selected is null?-1:state.Items.ToList().FindIndex(x=>ReferenceEquals(x,selected));
        string summary="NEW随身丢弃自制绷带\n只处理服务器确认的配方2单件；须已完成279。\n永久移除一件，零退款、零奖励，不恢复生命。\n"+
            (_pocketDiscardUnknown?"结果未知：只能核实原丢弃请求。":_pocketDiscardBusy?"请求处理中":!_pocketDiscardFresh?"状态待确认":state is null?"尚无已确认库存。":$"上次确认可选 {state.Items.Count} 件 · {state.Code}")+"\n"+_pocketDiscardNotice;
        if(_pocketDiscardArmed&&selected is not null)summary+=$"\n待确认：格{selected.BagCell+1} · {selected.Name} · #{selected.InstanceId}。永久删除，零返还。";
        var label=Ui.Wrap(summary,14);label.TooltipText=summary;box.AddChild(label);
        var choice=new OptionButton{Name="OrdinaryBandagePocketDiscardItems",FocusMode=FocusModeEnum.All,
            Disabled=!actionable||state!.Items.Count==0};
        choice.AddItem(state is{Saved:true}&&_pocketDiscardFresh&&!_pocketDiscardBusy&&!_pocketDiscardUnknown&&state.Items.Count==0?"上次确认没有可丢弃的随身绷带":"选择要永久丢弃的一件绷带");
        if(state is not null)foreach(var item in state.Items)choice.AddItem($"格{item.BagCell+1} · {item.Name} · #{item.InstanceId}");
        choice.Select(index+1);box.AddChild(choice);
        OptionButton.ItemSelectedEventHandler choose=value=>
        {
            if(!Current()||!ReferenceEquals(choice,_pocketDiscardChoice)||!PocketDiscardLive(choice)||choice.Disabled||!actionable)return;
            _pocketDiscardSelection=state is not null&&value>0&&value<=state.Items.Count?state.Items[(int)value-1]:null;
            _pocketDiscardArmed=false;RenderPocketDiscardPanel(choice.HasFocus());
        };
        choice.ItemSelected+=choose;
        var handlers=new List<(Button Button,Action Handler)>();var buttons=new List<Button>();
        void Add(string text,bool enabled,Action action)
        {
            var button=new Button{Text=text,Disabled=!enabled,FocusMode=FocusModeEnum.All};buttons.Add(button);box.AddChild(button);
            Action click=()=>{if(Current()&&PocketDiscardLive(button)&&!button.Disabled)action();};button.Pressed+=click;handlers.Add((button,click));
        }
        bool Lock()
        {
            _pocketDiscardBusy=true;_pocketDiscardArmed=false;
            foreach(var button in buttons)
            {
                if(!Current()||!PocketDiscardLive(button))return false;
                button.Disabled=true;if(!Current())return false;
            }
            return Current();
        }
        Add(_pocketDiscardArmed?"确认永久丢弃此件（零返还）":"丢弃所选绷带…",actionable&&index>=0,()=>
        {
            if(!ReferenceEquals(selected,_pocketDiscardSelection)||selected is null)return;
            if(!_pocketDiscardArmed){_pocketDiscardArmed=true;RenderPocketDiscardPanel(buttons[0].HasFocus());return;}
            if(Lock())OrdinaryBandagePocketDiscardRequested?.Invoke(state!,selected);
        });
        Add("刷新可丢弃库存",!_pocketDiscardBusy&&!_pocketDiscardUnknown,()=>
        {if(!Lock())return;if(state is null)OrdinaryBandagePocketDiscardOpenRequested?.Invoke();else OrdinaryBandagePocketDiscardRefreshRequested?.Invoke(state);});
        Add("核实原丢弃请求",!_pocketDiscardBusy&&_pocketDiscardUnknown,()=>{if(Lock())OrdinaryBandagePocketDiscardCheckRequested?.Invoke();});
        Add("关闭面板",true,()=>{_pocketDiscardSelection=null;_pocketDiscardArmed=false;++_pocketDiscardRender;RetirePocketDiscardPanel();});
        if(!Scope()||!PocketDiscardLive(regions))
        {foreach(var(b,h) in handlers)b.Pressed-=h;choice.ItemSelected-=choose;box.QueueFree();return;}
        _pocketDiscardPanel=box;_pocketDiscardChoice=choice;_pocketDiscardChoiceHandler=choose;_pocketDiscardHandlers.AddRange(handlers);
        regions!.AddChild(box);
        // Do not focus the armed confirmation after rebuilding: held Enter must not consume it.
        if(restoreChoiceFocus&&Current()&&ReferenceEquals(choice,_pocketDiscardChoice)&&PocketDiscardLive(choice)&&!choice.Disabled)
            choice.GrabFocus();
    }
}

using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    public event Action? OrdinaryLoafDiscardOpenRequested, OrdinaryLoafDiscardCheckRequested;
    public event Action<OrdinaryLoafDiscardState>? OrdinaryLoafDiscardRefreshRequested;
    public event Action<OrdinaryLoafDiscardState,OrdinaryLoafDiscardItem>? OrdinaryLoafDiscardRequested;
    public bool OrdinaryLoafRecoveryCanOpen=>!ModalOpen&&!TextFocused&&
        !VisibleLoafRecoveryConflict(_retaliationPanel)&&!VisibleLoafRecoveryConflict(_lethalPanel)&&
        !VisibleLoafRecoveryConflict(_earlyGasPanel)&&!VisibleLoafRecoveryConflict(_pocketDiscardPanel);
    private static bool VisibleLoafRecoveryConflict(Control? panel)=>panel is not null&&GodotObject.IsInstanceValid(panel)&&!panel.IsQueuedForDeletion()&&panel.IsInsideTree()&&panel.IsVisibleInTree();
    public bool OrdinaryLoafDiscardOpen=>LoafDiscardLive(_loafDiscardPanel)&&_loafDiscardPanel!.IsInsideTree()&&_loafDiscardPanel.IsVisibleInTree();
    public bool HandleOrdinaryLoafDiscardInput(InputEvent input)
    {
        if(!OrdinaryLoafDiscardOpen)return false;
        if(input is InputEventKey{Pressed:true,Echo:false,Keycode:Key.Escape})
        {_loafDiscardSelection=null;_loafDiscardArmed=false;++_loafDiscardRender;RetireLoafDiscardPanel();return true;}
        return input is InputEventKey k&&(k.Keycode is Key.Key0 or Key.Key1 or Key.Key2 or Key.Key3 or Key.Key4 or Key.E);
    }
    public long OrdinaryLoafDiscardViewTicket => _loafDiscardRender;
    public bool OrdinaryLoafDiscardViewCurrent(long ticket) => ticket==_loafDiscardRender && LoafDiscardLive(_loafDiscardPanel);
    private uint _loafDiscardOwner;
    private int _loafDiscardGeneration,_loafDiscardMap;
    private string _loafDiscardMovement="";
    private long _loafDiscardEpoch,_loafDiscardRender;
    private OrdinaryLoafDiscardState? _loafDiscardState;
    private OrdinaryLoafDiscardItem? _loafDiscardSelection;
    private bool _loafDiscardBusy,_loafDiscardFresh,_loafDiscardUnknown,_loafDiscardArmed;
    private string _loafDiscardNotice="";
    private VBoxContainer? _loafDiscardPanel;
    private OptionButton? _loafDiscardChoice;
    private OptionButton.ItemSelectedEventHandler? _loafDiscardChoiceHandler;
    private readonly List<(Button Button,Action Handler)> _loafDiscardHandlers=[];
    private static bool LoafDiscardLive(GodotObject? value)=>value is Node n&&GodotObject.IsInstanceValid(n)&&!n.IsQueuedForDeletion();

    private void RetireLoafDiscardPanel()
    {
        var panel=_loafDiscardPanel;var choice=_loafDiscardChoice;var choose=_loafDiscardChoiceHandler;
        var handlers=_loafDiscardHandlers.ToArray();
        _loafDiscardPanel=null;_loafDiscardChoice=null;_loafDiscardChoiceHandler=null;_loafDiscardHandlers.Clear();
        foreach(var (button,handler) in handlers)if(GodotObject.IsInstanceValid(button))button.Pressed-=handler;
        if(choice is not null&&GodotObject.IsInstanceValid(choice)&&choose is not null)choice.ItemSelected-=choose;
        if(LoafDiscardLive(panel))panel!.QueueFree();
    }
    public void ResetOrdinaryLoafDiscard()
    {
        ++_loafDiscardEpoch;++_loafDiscardRender;
        _loafDiscardOwner=0;_loafDiscardGeneration=_loafDiscardMap=0;_loafDiscardMovement="";
        _loafDiscardState=null;_loafDiscardSelection=null;
        _loafDiscardBusy=_loafDiscardFresh=_loafDiscardUnknown=_loafDiscardArmed=false;_loafDiscardNotice="";
        RetireLoafDiscardPanel();
    }
    public void BindOrdinaryLoafDiscardScope(uint characterId,int generation,string movementSession,int gsMap)
    {
        if(Page!="adventure"||characterId==0||generation<1||string.IsNullOrEmpty(movementSession)||gsMap is not (100 or 204))
        {ResetOrdinaryLoafDiscard();return;}
        if(_loafDiscardOwner==characterId&&_loafDiscardGeneration==generation&&_loafDiscardMovement==movementSession&&_loafDiscardMap==gsMap)return;
        long epoch=_loafDiscardEpoch,render=_loafDiscardRender;
        ResetOrdinaryLoafDiscard();
        if(_loafDiscardEpoch!=epoch+1||_loafDiscardRender!=render+1||_loafDiscardOwner!=0||Page!="adventure")return;
        _loafDiscardOwner=characterId;_loafDiscardGeneration=generation;_loafDiscardMovement=movementSession;_loafDiscardMap=gsMap;
    }
    public void ShowOrdinaryLoafDiscard(OrdinaryLoafDiscardState? state,bool busy,bool fresh,bool unknown,string notice)
    {
        if(Page!="adventure"||_loafDiscardOwner==0)return;
        if(state is not null&&(state.CharacterId!=_loafDiscardOwner||state.Generation!=_loafDiscardGeneration||
            state.MovementSession!=_loafDiscardMovement||state.GsMap!=_loafDiscardMap))return;
        if(state is not null&&_loafDiscardState is{} old&&(state.ActorRevision<old.ActorRevision||state.PlayerRevision<old.PlayerRevision||
            state.PositionRevision<old.PositionRevision||state.DiscardRevision<old.DiscardRevision))return;
        _loafDiscardState=state;_loafDiscardBusy=busy;_loafDiscardFresh=fresh;_loafDiscardUnknown=unknown;
        _loafDiscardNotice=notice;_loafDiscardSelection=null;_loafDiscardArmed=false;
        RenderLoafDiscardPanel();
    }
    private void RenderLoafDiscardPanel(bool restoreChoiceFocus=false)
    {
        long epoch=_loafDiscardEpoch,render=++_loafDiscardRender;
        var state=_loafDiscardState;var selected=_loafDiscardSelection;
        RetireLoafDiscardPanel();
        bool Scope()=>epoch==_loafDiscardEpoch&&render==_loafDiscardRender&&Page=="adventure"&&_loafDiscardOwner!=0&&
            ReferenceEquals(state,_loafDiscardState)&&ReferenceEquals(selected,_loafDiscardSelection);
        var regions=_adventureHud?.Object("MainWindow")?.GetNodeOrNull<Control>("AdventureHudRegions");
        if(!Scope()||!LoafDiscardLive(regions)||WantedEnvelopeProbeOnly)return;
        var box=new VBoxContainer{Name="OrdinaryLoafDiscardPanel",CustomMinimumSize=new(390,0),MouseFilter=MouseFilterEnum.Stop};
        Ui.Anchor(box,LayoutPreset.BottomRight,new(-420,-460),new(390,290));
        bool Current()=>Scope()&&ReferenceEquals(box,_loafDiscardPanel)&&LoafDiscardLive(box)&&box.IsInsideTree()&&box.IsVisibleInTree();
        bool actionable=_loafDiscardFresh&&!_loafDiscardBusy&&!_loafDiscardUnknown&&state is{Saved:true,CanDiscard:true};
        int index=state is null||selected is null?-1:state.Items.ToList().FindIndex(x=>ReferenceEquals(x,selected));
        string summary="NEW 丢弃额外自制窝头\n只处理服务器确认的配方1单件；须已完成282。\n永久移除一件，零退款、零奖励，不恢复生命。\n"+
            (_loafDiscardUnknown?"结果未知：只能核实原丢弃请求。关闭后按 F4 重开。":_loafDiscardBusy?"请求处理中":!_loafDiscardFresh?"状态待确认":state is null?"尚无已确认库存。":$"上次确认可选 {state.Items.Count} 件 · {state.Code}")+"\n"+_loafDiscardNotice;
        if(_loafDiscardArmed&&selected is not null)summary+=$"\n待确认：格{selected.BagCell+1} · 自制窝头 · #{selected.InstanceId}。永久删除，零返还。";
        var label=Ui.Wrap(summary,14);label.TooltipText=summary;box.AddChild(label);
        var choice=new OptionButton{Name="OrdinaryLoafDiscardItems",FocusMode=FocusModeEnum.All,
            Disabled=!actionable||state!.Items.Count==0};
        choice.AddItem(state is{Saved:true}&&_loafDiscardFresh&&!_loafDiscardBusy&&!_loafDiscardUnknown&&state.Items.Count==0?"上次确认没有可丢弃的随身窝头":"选择要永久丢弃的一件窝头");
        if(state is not null)foreach(var item in state.Items)choice.AddItem($"格{item.BagCell+1} · 自制窝头 · #{item.InstanceId}");
        choice.Select(index+1);box.AddChild(choice);
        OptionButton.ItemSelectedEventHandler choose=value=>
        {
            if(!Current()||!ReferenceEquals(choice,_loafDiscardChoice)||!LoafDiscardLive(choice)||choice.Disabled||!actionable)return;
            _loafDiscardSelection=state is not null&&value>0&&value<=state.Items.Count?state.Items[(int)value-1]:null;
            _loafDiscardArmed=false;RenderLoafDiscardPanel(choice.HasFocus());
        };
        choice.ItemSelected+=choose;
        var handlers=new List<(Button Button,Action Handler)>();var buttons=new List<Button>();
        void Add(string text,bool enabled,Action action)
        {
            var button=new Button{Text=text,Disabled=!enabled,FocusMode=FocusModeEnum.All};buttons.Add(button);box.AddChild(button);
            Action click=()=>{if(Current()&&LoafDiscardLive(button)&&!button.Disabled)action();};button.Pressed+=click;handlers.Add((button,click));
        }
        bool Lock()
        {
            _loafDiscardBusy=true;_loafDiscardArmed=false;
            foreach(var button in buttons)
            {
                if(!Current()||!LoafDiscardLive(button))return false;
                button.Disabled=true;if(!Current())return false;
            }
            return Current();
        }
        Add(_loafDiscardArmed?"确认永久丢弃此件（零返还）":"丢弃所选窝头…",actionable&&index>=0,()=>
        {
            if(!ReferenceEquals(selected,_loafDiscardSelection)||selected is null)return;
            if(!_loafDiscardArmed){_loafDiscardArmed=true;RenderLoafDiscardPanel(buttons[0].HasFocus());return;}
            if(Lock())OrdinaryLoafDiscardRequested?.Invoke(state!,selected);
        });
        Add("刷新可丢弃库存",!_loafDiscardBusy&&!_loafDiscardUnknown,()=>
        {if(!Lock())return;if(state is null)OrdinaryLoafDiscardOpenRequested?.Invoke();else OrdinaryLoafDiscardRefreshRequested?.Invoke(state);});
        Add("核实原丢弃请求",!_loafDiscardBusy&&_loafDiscardUnknown,()=>{if(Lock())OrdinaryLoafDiscardCheckRequested?.Invoke();});
        Add("关闭面板",true,()=>{_loafDiscardSelection=null;_loafDiscardArmed=false;++_loafDiscardRender;RetireLoafDiscardPanel();});
        if(!Scope()||!LoafDiscardLive(regions))
        {foreach(var(b,h) in handlers)b.Pressed-=h;choice.ItemSelected-=choose;box.QueueFree();return;}
        _loafDiscardPanel=box;_loafDiscardChoice=choice;_loafDiscardChoiceHandler=choose;_loafDiscardHandlers.AddRange(handlers);
        regions!.AddChild(box);
        // Do not focus the armed confirmation after rebuilding: held Enter must not consume it.
        if(restoreChoiceFocus&&Current()&&ReferenceEquals(choice,_loafDiscardChoice)&&LoafDiscardLive(choice)&&!choice.Disabled)
            choice.GrabFocus();
    }
}

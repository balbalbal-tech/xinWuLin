using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    public event Action? OrdinaryBandageUseOpenRequested, OrdinaryBandageUseCheckRequested;
    public event Action<OrdinaryBandageUseState>? OrdinaryBandageUseRefreshRequested;
    public event Action<OrdinaryBandageUseState,OrdinaryBandageUseItem>? OrdinaryBandageUseRequested;
    private uint _bandageUseOwner;
    private int _bandageUseGeneration;
    private string _bandageUseSession="";
    private long _bandageUseEpoch,_bandageUseRender;
    private long _bandageReadSelectionTicket;
    public long OrdinaryBandageReadSelectionTicket=>_bandageReadSelectionTicket;
    public bool OrdinaryBandageReadSelectionCurrent(long ticket)=>ticket==_bandageReadSelectionTicket&&
        Page=="adventure"&&BandageUseLive(_bandageUsePanel)&&_bandageUsePanel!.IsInsideTree()&&_bandageUsePanel.IsVisibleInTree();
    public void DismissOrdinaryBandageReadSelection(long ticket)
    {
        if(!OrdinaryBandageReadSelectionCurrent(ticket))return;
        long epoch=_bandageUseEpoch;
        _bandageUseBusy=false;_bandageUseSelected=null;_bandageUseArmed=false;
        RetireBandageUsePanel();
        if(epoch==_bandageUseEpoch&&_bandageReadSelectionTicket==ticket+1&&BandageUseLive(_bandageUseEntry))
            _bandageUseEntry!.Disabled=false;
    }
    private Button? _bandageUseEntry;
    private Action? _bandageUseEntryHandler;
    private VBoxContainer? _bandageUsePanel;
    private OrdinaryBandageUseState? _bandageUseState;
    private OrdinaryBandageUseItem? _bandageUseSelected;
    private bool _bandageUseBusy,_bandageUseFresh,_bandageUseUnknown,_bandageUseArmed;
    private string _bandageUseNotice="";
    private Func<OrdinaryBandageUseState,Func<bool>,bool>? _invalidateBandageProjection;
    public bool InvalidateOrdinaryBandageUseProjection(OrdinaryBandageUseState expected,Func<bool> current)
        =>_invalidateBandageProjection?.Invoke(expected,current)==true;
    private readonly List<(Button Button,Action Handler)> _bandageUseHandlers=[];
    private OptionButton? _bandageUseChoice;
    private OptionButton.ItemSelectedEventHandler? _bandageUseChoiceHandler;
    private static bool BandageUseLive(GodotObject? value)=>value is Node n&&GodotObject.IsInstanceValid(n)&&!n.IsQueuedForDeletion();
    public void ResetOrdinaryBandageUse()
    {
        ++_bandageUseEpoch;_bandageUseOwner=0;_bandageUseGeneration=0;_bandageUseSession="";
        _bandageUseState=null;_bandageUseSelected=null;_bandageUseBusy=_bandageUseFresh=_bandageUseUnknown=_bandageUseArmed=false;
        _bandageUseNotice="";
        var entry=_bandageUseEntry;var handler=_bandageUseEntryHandler;_bandageUseEntry=null;_bandageUseEntryHandler=null;
        RetireBandageUsePanel();
        if(BandageUseLive(entry)){if(handler is not null)entry!.Pressed-=handler;entry!.QueueFree();}
    }
    private void RetireBandageUsePanel()
    {
        ++_bandageReadSelectionTicket;
        _invalidateBandageProjection=null;
        var panel=_bandageUsePanel;var handlers=_bandageUseHandlers.ToArray();var choice=_bandageUseChoice;var selected=_bandageUseChoiceHandler;
        _bandageUsePanel=null;_bandageUseHandlers.Clear();_bandageUseChoice=null;_bandageUseChoiceHandler=null;
        foreach(var (button,handler) in handlers)if(GodotObject.IsInstanceValid(button))button.Pressed-=handler;
        if(choice is not null&&GodotObject.IsInstanceValid(choice)&&selected is not null)choice.ItemSelected-=selected;
        if(BandageUseLive(panel))panel!.QueueFree();
    }
    public void BindOrdinaryBandageUseEntry(uint characterId,int generation,string movementSession)
    {
        if(Page!="adventure"||characterId==0||generation<1||string.IsNullOrEmpty(movementSession)){ResetOrdinaryBandageUse();return;}
        if(_bandageUseOwner!=characterId||_bandageUseGeneration!=generation||_bandageUseSession!=movementSession)ResetOrdinaryBandageUse();
        _bandageUseOwner=characterId;_bandageUseGeneration=generation;_bandageUseSession=movementSession;
        if(BandageUseLive(_bandageUseEntry))return;
        var regions=_adventureHud?.Object("MainWindow")?.GetNodeOrNull<Control>("AdventureHudRegions");
        if(!BandageUseLive(regions)||WantedEnvelopeProbeOnly)return;
        long epoch=_bandageUseEpoch;
        var button=new Button{Name="OrdinaryBandageUseOpen",Text="NEW绷带",TooltipText="显式读取本人自制绷带；不需要重新开启制作或仓管。不自动消耗。",MouseFilter=MouseFilterEnum.Stop,FocusMode=FocusModeEnum.All};
        Ui.Anchor(button,LayoutPreset.BottomRight,new(-218,-156),new(100,32));
        bool Current()=>epoch==_bandageUseEpoch&&Page=="adventure"&&_bandageUseOwner==characterId&&_bandageUseGeneration==generation&&_bandageUseSession==movementSession&&
            ReferenceEquals(button,_bandageUseEntry)&&BandageUseLive(button)&&button.IsInsideTree()&&button.IsVisibleInTree();
        Action clicked=()=>{if(!Current()||_bandageUseBusy)return;if(_bandageUseUnknown){RenderBandageUsePanel();return;}long render=_bandageUseRender;_bandageUseBusy=true;button.Disabled=true;if(Current()&&render==_bandageUseRender&&_bandageUseBusy)OrdinaryBandageUseOpenRequested?.Invoke();};
        button.Pressed+=clicked;
        if(epoch!=_bandageUseEpoch||!BandageUseLive(regions)){button.Pressed-=clicked;button.QueueFree();return;}
        _bandageUseEntry=button;_bandageUseEntryHandler=clicked;regions!.AddChild(button);
    }
    // Presentation of explicit server reasons, not an independent eligibility decision.
    private static string BandageUseReason(string? code)=>code switch
    {
        "bandage_use_full_health"=>"上次确认生命已满；没有恢复收益，不消耗绷带。（"+code+"）",
        "bandage_use_health_history_required"=>"当前人物缺少此功能要求的对练健康记录；不据此判断是否受伤。（"+code+"）",
        "bandage_use_activity_pending"=>"仍有活动尚未结束，当前不能使用绷带。（"+code+"）",
        "bandage_use_cast_pending"=>"仍有未结束的活动或施放状态，当前不能使用绷带。（"+code+"）",
        "bandage_use_history_full"=>"本人物的绷带使用记录已达上限，当前不能继续使用。（"+code+"）",
        _=>code??""
    };
    public void ShowOrdinaryBandageUse(OrdinaryBandageUseState? state,bool busy,bool fresh,bool unknown,string notice,OrdinaryBandageUseItem? preferred=null)
    {
        if(Page!="adventure"||_bandageUseOwner==0)return;
        if(state is not null&&(state.CharacterId!=_bandageUseOwner||state.Generation!=_bandageUseGeneration||state.MovementSession!=_bandageUseSession))return;
        if(state is not null&&_bandageUseState is{} old&&(state.ActorRevision<old.ActorRevision||state.PlayerRevision<old.PlayerRevision||state.UseRevision<old.UseRevision))return;
        _bandageUseState=state;_bandageUseBusy=busy;_bandageUseFresh=fresh;_bandageUseUnknown=unknown;
        _bandageUseNotice=notice;_bandageUseSelected=fresh&&!busy&&!unknown&&preferred is not null&&state?.Items.Any(x=>ReferenceEquals(x,preferred))==true?preferred:null;_bandageUseArmed=false;
        RenderBandageUsePanel();
    }
    private void RenderBandageUsePanel(bool restoreChoiceFocus=false)
    {
        // Entry survives each local render; only total owner/session retirement changes its epoch.
        ++_bandageUseRender;RetireBandageUsePanel();
        long epoch=_bandageUseEpoch;var state=_bandageUseState;
        var regions=_adventureHud?.Object("MainWindow")?.GetNodeOrNull<Control>("AdventureHudRegions");
        if(Page!="adventure"||_bandageUseOwner==0||!BandageUseLive(regions)||WantedEnvelopeProbeOnly)return;
        var box=new VBoxContainer{Name="OrdinaryBandageUsePanel",CustomMinimumSize=new(390,0),MouseFilter=MouseFilterEnum.Stop};
        Ui.Anchor(box,LayoutPreset.BottomRight,new(-420,-460),new(390,290));
        bool Current()=>epoch==_bandageUseEpoch&&Page=="adventure"&&ReferenceEquals(state,_bandageUseState)&&ReferenceEquals(box,_bandageUsePanel)&&BandageUseLive(box)&&box.IsInsideTree()&&box.IsVisibleInTree();
        var label=Ui.Wrap("NEW自制绷带 · 每次消耗一件\n"+(state is null?"尚无已确认库存。":$"上次确认 HP {state.Hp}/{state.MaxHp} · 合法绷带 {state.Items.Count} 件")+
            "\n恢复缺失生命，最多20；不是原版持续疗效。\n"+(_bandageUseUnknown?"结果未知：仅核实原请求，不得重复使用。":_bandageUseBusy?"请求处理中":!_bandageUseFresh?"状态待确认":BandageUseReason(state?.Code))+"\n"+_bandageUseNotice,14);
        label.MaxLinesVisible=6;label.ClipText=true;label.TooltipText=label.Text;box.AddChild(label);
        bool confirmedEmpty=state is{Saved:true}&&_bandageUseFresh&&!_bandageUseBusy&&!_bandageUseUnknown&&state.Items.Count==0;
        if(confirmedEmpty)
        {
            var empty=Ui.Wrap("上次确认：行囊中没有可选的自制绷带。此列表不含仓库中或已消耗的物品，不代表从未制作。",14);
            empty.TooltipText=empty.Text;box.AddChild(empty);
        }
        var choice=new OptionButton{Name="OrdinaryBandageUseItems",FocusMode=FocusModeEnum.All,Disabled=_bandageUseBusy||_bandageUseUnknown||!_bandageUseFresh||state is null||state.Items.Count==0};
        choice.AddItem(confirmedEmpty?"没有可选绷带，可手动刷新核实":"选择服务器确认的绷带");
        if(state is not null)foreach(var item in state.Items)choice.AddItem($"格{item.BagCell+1} · {item.Name} · #{item.InstanceId}");
        int selectedIndex=state is null||_bandageUseSelected is null?-1:state.Items.ToList().FindIndex(x=>ReferenceEquals(x,_bandageUseSelected));
        choice.Select(selectedIndex+1);box.AddChild(choice);
        OptionButton.ItemSelectedEventHandler choose=index=>
        {
            if(!Current()||!ReferenceEquals(choice,_bandageUseChoice)||!BandageUseLive(choice)||choice.Disabled||_bandageUseBusy||_bandageUseUnknown)return;
            _bandageUseSelected=state is not null&&index>0&&index<=state.Items.Count?state.Items[(int)index-1]:null;
            _bandageUseArmed=false;RenderBandageUsePanel(choice.HasFocus());
        };
        choice.ItemSelected+=choose;
        var buttons=new List<Button>();var handlers=new List<(Button,Action)>();
        void Add(string text,bool enabled,Action action)
        {
            var button=new Button{Text=text,Disabled=!enabled,FocusMode=FocusModeEnum.All};buttons.Add(button);box.AddChild(button);
            Action click=()=>{if(!Current()||!BandageUseLive(button)||button.Disabled)return;action();};button.Pressed+=click;handlers.Add((button,click));
        }
        bool Lock()
        {
            _bandageUseBusy=true;
            foreach(var b in buttons){if(!Current()||!BandageUseLive(b))return false;b.Disabled=true;if(!Current())return false;}
            return Current();
        }
        var selectedItem=_bandageUseSelected;
        Add(_bandageUseArmed?"确认消耗此件绷带":"使用所选绷带…",!_bandageUseBusy&&!_bandageUseUnknown&&_bandageUseFresh&&state is{Saved:true,CanUse:true}&&selectedItem is not null&&selectedIndex>=0,()=>
        {
            if(!ReferenceEquals(selectedItem,_bandageUseSelected))return;
            if(!_bandageUseArmed){_bandageUseArmed=true;RenderBandageUsePanel(buttons[0].HasFocus());return;}
            _bandageUseArmed=false;if(Lock())OrdinaryBandageUseRequested?.Invoke(state!,selectedItem!);
        });
        Add("刷新库存与生命",!_bandageUseBusy&&!_bandageUseUnknown,()=>{if(!Lock())return;if(state is null)OrdinaryBandageUseOpenRequested?.Invoke();else OrdinaryBandageUseRefreshRequested?.Invoke(state);});
        Add("核实原使用请求",!_bandageUseBusy&&_bandageUseUnknown,()=>{if(Lock())OrdinaryBandageUseCheckRequested?.Invoke();});
        Add("查看随身丢弃（NEW）",!_bandageUseBusy,()=>
        {
            // This opens a separately authorized read; CanUse grants no discard permission.
            long heldRender=_bandageUseRender;
            _bandageUseSelected=null;_bandageUseArmed=false;RetireBandageUsePanel();
            if(epoch==_bandageUseEpoch&&heldRender==_bandageUseRender&&ReferenceEquals(state,_bandageUseState)&&Page=="adventure"&&_bandageUseOwner!=0)
                OrdinaryBandagePocketDiscardOpenRequested?.Invoke();
        });
        Add("关闭面板",true,()=>DismissOrdinaryBandageReadSelection(_bandageReadSelectionTicket));
        if(epoch!=_bandageUseEpoch||!ReferenceEquals(state,_bandageUseState)||!BandageUseLive(regions)){foreach(var(b,h)in handlers)b.Pressed-=h;choice.ItemSelected-=choose;box.QueueFree();return;}
        _bandageUsePanel=box;_bandageUseHandlers.AddRange(handlers);_bandageUseChoice=choice;_bandageUseChoiceHandler=choose;
        _invalidateBandageProjection=(expected,sourceCurrent)=>
        {
            bool Still()=>sourceCurrent()&&Current()&&ReferenceEquals(expected,state)&&!_bandageUseBusy&&!_bandageUseUnknown&&
                ReferenceEquals(choice,_bandageUseChoice)&&BandageUseLive(choice)&&BandageUseLive(label)&&BandageUseLive(buttons[0]);
            if(!Still())return false;
            _bandageUseFresh=false;_bandageUseArmed=false;_bandageUseSelected=null;
            _bandageUseNotice="状态已变化，请显式读取；上次生命与库存不代表当前状态。";
            buttons[0].Disabled=true;if(!Still())return false;
            choice.Disabled=true;if(!Still())return false;
            label.Text="NEW自制绷带 · 状态已变化，请显式读取\n"+
                $"上次确认 HP {expected.Hp}/{expected.MaxHp} · 合法绷带 {expected.Items.Count} 件\n旧选择已失效；未自动读取或消费。";
            if(!Still())return false;
            label.TooltipText=label.Text;
            return Still();
        };
        regions!.AddChild(box);
        if(!Current())return;
        if(BandageUseLive(_bandageUseEntry)){_bandageUseEntry!.Disabled=_bandageUseBusy;}
        // Rebuilding retires the focused native control. Return to the selector, never
        // directly to the armed confirm button: another explicit Tab is required.
        if(restoreChoiceFocus&&Current()&&ReferenceEquals(choice,_bandageUseChoice)&&BandageUseLive(choice)&&
           !choice.Disabled&&_bandageUseFresh&&!_bandageUseBusy&&!_bandageUseUnknown)
            choice.GrabFocus(); // No writes after synchronous focus callbacks.
    }
}

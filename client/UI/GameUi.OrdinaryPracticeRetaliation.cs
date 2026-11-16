using Godot;
namespace Jianxia2.Client.UI;

// Presentation only. No Shared protocol, opcode, target resolver or admission rule.
public enum PracticeRetaliationDisplayStatus { None, Active, Paused, Closed, Unknown, Exhausted }
public sealed record PracticeRetaliationPresentation(
    uint CharacterId,int Generation,string MovementSession,int GsMap,long Revision,
    string SessionId,string TargetLabel,PracticeRetaliationDisplayStatus Status,
    int Hp,int MaximumHp,int Hits,int MaximumHits,bool Busy,bool CanRead,
    bool CanStart,bool CanPause,bool CanResume,bool CanEnd,bool CanReconcile,string Notice);

public partial class GameUi
{
    public event Action<PracticeRetaliationPresentation>? OrdinaryPracticeRetaliationReadRequested,
        OrdinaryPracticeRetaliationStartRequested,OrdinaryPracticeRetaliationResumeRequested,
        OrdinaryPracticeRetaliationEndRequested,OrdinaryPracticeRetaliationReconcileRequested;
    // hideTicket is a local UI correlation only, never a mutation nonce or wire authority.
    public event Action<PracticeRetaliationPresentation,long>? OrdinaryPracticeRetaliationPauseRequested;
    private PracticeRetaliationPresentation? _retaliationPresentation;
    private Button? _retaliationEntry,_retaliationQuickPause;
    private VBoxContainer? _retaliationPanel;
    private long _retaliationEpoch,_retaliationRender,_retaliationHideTicket;
    private (uint Owner,int Generation,string Movement,string Session,long Ticket)? _retaliationHide;
    private bool _retaliationVisible,_retaliationSending;
    private static bool RetaliationLive(GodotObject? value)=>value is Node n&&GodotObject.IsInstanceValid(n)&&!n.IsQueuedForDeletion();
    private static bool RetaliationScope(PracticeRetaliationPresentation a,PracticeRetaliationPresentation b)=>
        a.CharacterId==b.CharacterId&&a.Generation==b.Generation&&a.MovementSession==b.MovementSession&&a.GsMap==b.GsMap;
    public void ResetOrdinaryPracticeRetaliation()
    {
        ClearOrdinaryDetail(OrdinaryDetailKind.Retaliation);
        ++_retaliationEpoch;++_retaliationRender;_retaliationPresentation=null;_retaliationHide=null;
        _retaliationVisible=_retaliationSending=false;
        var entry=_retaliationEntry;var pause=_retaliationQuickPause;var panel=_retaliationPanel;_retaliationEntry=null;_retaliationQuickPause=null;_retaliationPanel=null;
        if(RetaliationLive(entry))entry!.QueueFree();if(RetaliationLive(pause))pause!.QueueFree();if(RetaliationLive(panel))panel!.QueueFree();
    }
    // The controller supplies all capabilities, including availability after target death/GS204.
    public void ShowOrdinaryPracticeRetaliation(PracticeRetaliationPresentation view)
    {
        if(Page!="adventure"||view.CharacterId==0||view.Generation<1||string.IsNullOrEmpty(view.MovementSession)||view.Revision<0)return;
        if(_retaliationPresentation is{} old)
        {
            if(!RetaliationScope(old,view))
            {
                long epoch=_retaliationEpoch;ResetOrdinaryPracticeRetaliation();
                if(epoch+1!=_retaliationEpoch||_retaliationPresentation is not null||Page!="adventure")return;
            }
            else if(view.Revision<old.Revision)return;
        }
        if(_retaliationHide is{} hide&&(hide.Owner!=view.CharacterId||hide.Generation!=view.Generation||hide.Movement!=view.MovementSession||hide.Session!=view.SessionId))_retaliationHide=null;
        _retaliationPresentation=view;_retaliationSending=false;
        RenderPracticeRetaliation();
    }
    // Call only for the exact pause result. Merely receiving a paused snapshot never hides UI.
    public void CompleteOrdinaryPracticeRetaliationPause(long hideTicket,PracticeRetaliationPresentation view,bool stopped)
    {
        if(!ReferenceEquals(view,_retaliationPresentation)||_retaliationHide is not{} hide||hide.Ticket!=hideTicket||
            hide.Owner!=view.CharacterId||hide.Generation!=view.Generation||hide.Movement!=view.MovementSession||hide.Session!=view.SessionId)return;
        _retaliationHide=null;
        if(stopped&&!view.Busy&&(view.Status is PracticeRetaliationDisplayStatus.Paused or PracticeRetaliationDisplayStatus.Exhausted or PracticeRetaliationDisplayStatus.Closed))
            _retaliationVisible=false;
        RenderPracticeRetaliation();
    }
    private void RenderPracticeRetaliation()
    {
        var view=_retaliationPresentation;if(view is null)return;
        long epoch=_retaliationEpoch,render=++_retaliationRender;
        var oldEntry=_retaliationEntry;var oldPause=_retaliationQuickPause;var oldPanel=_retaliationPanel;_retaliationEntry=null;_retaliationQuickPause=null;_retaliationPanel=null;
        if(RetaliationLive(oldEntry))oldEntry!.QueueFree();if(RetaliationLive(oldPause))oldPause!.QueueFree();if(RetaliationLive(oldPanel))oldPanel!.QueueFree();
        bool Current()=>epoch==_retaliationEpoch&&render==_retaliationRender&&ReferenceEquals(view,_retaliationPresentation)&&Page=="adventure";
        var regions=_adventureHud?.Object("MainWindow")?.GetNodeOrNull<Control>("AdventureHudRegions");
        if(!Current()||!RetaliationLive(regions)||WantedEnvelopeProbeOnly)return;
        // NEW local shortcut; capabilities and pause authority remain in the controller.
        string entryStatus=view.Status switch{PracticeRetaliationDisplayStatus.Active=>"活动中",PracticeRetaliationDisplayStatus.Paused=>"已暂停",PracticeRetaliationDisplayStatus.Exhausted=>"已耗尽",PracticeRetaliationDisplayStatus.Closed=>"已结束",PracticeRetaliationDisplayStatus.Unknown=>"结果未知",_=>"无会话"};
        bool countsKnown=!view.Busy&&(view.Status is PracticeRetaliationDisplayStatus.Active or PracticeRetaliationDisplayStatus.Paused)&&
            view.MaximumHits>0&&view.Hits>=0&&view.Hits<=view.MaximumHits;
        string remaining=countsKnown?$" · 余{view.MaximumHits-view.Hits}次":"";
        var entry=new Button{Name="OrdinaryPracticeRetaliationEntry",Text=$"NEW反击·上次{entryStatus}{remaining}",FocusMode=FocusModeEnum.All,
            TooltipText="上次确认的会话状态；余次只是本会话已确认次数的差值，不保证仍可攻击或实际剩余时间。点击切换详情；切换面板不暂停、不结束会话。"};
        entry.AddThemeFontSizeOverride("font_size",12);
        Ui.Anchor(entry,LayoutPreset.TopLeft,new(500,542),new(214,32));
        entry.Pressed+=()=>{if(!Current()||!ReferenceEquals(entry,_retaliationEntry)||!RetaliationLive(entry)||!entry.IsVisibleInTree())return;
            var chosen=SelectOrdinaryDetail(OrdinaryDetailKind.Retaliation,view.CharacterId,view.Generation,view.MovementSession,view.GsMap);
            if(chosen is null||!Current()||!ReferenceEquals(entry,_retaliationEntry)||!OrdinaryDetailCurrent(chosen))return;
            _retaliationVisible=true;RenderPracticeRetaliation();};
        _retaliationEntry=entry;regions!.AddChild(entry);if(!Current())return;
        var quickPause=new Button{Name="OrdinaryPracticeRetaliationQuickPause",Text="暂停反击",FocusMode=FocusModeEnum.All,
            Disabled=view.Busy||_retaliationSending||!view.CanPause||view.Status!=PracticeRetaliationDisplayStatus.Active,
            TooltipText="显式请求暂停同一会话；不收起、不永久结束，不撤销已提交伤害。须等待服务器确认。"};
        Ui.Anchor(quickPause,LayoutPreset.TopLeft,new(718,542),new(92,32));
        bool QuickCurrent()=>Current()&&ReferenceEquals(quickPause,_retaliationQuickPause)&&RetaliationLive(quickPause)&&
            quickPause.IsInsideTree()&&quickPause.IsVisibleInTree()&&ReferenceEquals(quickPause.GetParent(),regions)&&
            ReferenceEquals(regions,_adventureHud?.Object("MainWindow")?.GetNodeOrNull<Control>("AdventureHudRegions"));
        quickPause.Pressed+=()=>
        {
            if(!QuickCurrent()||quickPause.Disabled||view.Busy||_retaliationSending||!view.CanPause||view.Status!=PracticeRetaliationDisplayStatus.Active)return;
            _retaliationSending=true;
            quickPause.Disabled=true;
            if(!QuickCurrent())return;
            OrdinaryPracticeRetaliationPauseRequested?.Invoke(view,0);
        };
        _retaliationQuickPause=quickPause;regions!.AddChild(quickPause);if(!Current())return;
        if(!_retaliationVisible||!TryOrdinaryDetail(OrdinaryDetailKind.Retaliation,view.CharacterId,view.Generation,view.MovementSession,view.GsMap,out var selection))return;
        var box=new VBoxContainer{Name="OrdinaryPracticeRetaliationPanel",CustomMinimumSize=new(370,0),MouseFilter=MouseFilterEnum.Stop};
        Ui.Anchor(box,LayoutPreset.TopLeft,new(820,470),new(370,240));
        var status=view.Status switch{PracticeRetaliationDisplayStatus.Active=>"活动中",PracticeRetaliationDisplayStatus.Paused=>"已暂停",PracticeRetaliationDisplayStatus.Exhausted=>"本次反击次数已耗尽（不可继续）",PracticeRetaliationDisplayStatus.Closed=>"已结束",PracticeRetaliationDisplayStatus.Unknown=>"结果未知",_=>"尚无会话"};
        box.AddChild(Ui.Wrap($"切换面板不暂停、不结束任何会话。\nNEW非致死反击练功 · {status}\n上次确认：{view.TargetLabel}\n生命 {view.Hp}/{view.MaximumHp} · 已确认反击 {view.Hits}/{view.MaximumHits}\n非致死，下限1；无额外奖励。暂停不撤销已提交伤害。\n创建会话占用有限名额：每轮最多1次、每角色最多4次；永久结束不能重开。\n{view.Notice}",14));
        var buttons=new List<Button>();
        bool PanelCurrent()=>Current()&&OrdinaryDetailCurrent(selection)&&ReferenceEquals(box,_retaliationPanel)&&RetaliationLive(box)&&box.IsInsideTree()&&box.IsVisibleInTree();
        bool Lock()
        {
            if(!PanelCurrent()||_retaliationSending||view.Busy)return false;
            _retaliationSending=true;
            foreach(var b in buttons){if(!PanelCurrent()||!RetaliationLive(b))return false;b.Disabled=true;if(!PanelCurrent())return false;}
            return PanelCurrent();
        }
        void Add(string text,bool enabled,Action action)
        {
            var b=new Button{Text=text,Disabled=view.Busy||_retaliationSending||!enabled,FocusMode=FocusModeEnum.All};buttons.Add(b);box.AddChild(b);
            b.Pressed+=()=>{if(PanelCurrent()&&RetaliationLive(b)&&!b.Disabled&&Lock())action();};
        }
        Add("读取会话状态",view.CanRead,()=>OrdinaryPracticeRetaliationReadRequested?.Invoke(view));
        Add("创建NEW非致死会话（尚不反击）",view.CanStart,()=>OrdinaryPracticeRetaliationStartRequested?.Invoke(view));
        Add("暂停反击",view.CanPause,()=>OrdinaryPracticeRetaliationPauseRequested?.Invoke(view,0));
        Add("继续同一会话",view.CanResume,()=>OrdinaryPracticeRetaliationResumeRequested?.Invoke(view));
        Add("永久结束本次反击会话",view.CanEnd,()=>OrdinaryPracticeRetaliationEndRequested?.Invoke(view));
        Add("核对原未确认操作",view.CanReconcile,()=>OrdinaryPracticeRetaliationReconcileRequested?.Invoke(view));
        if(view.Status==PracticeRetaliationDisplayStatus.Active)
            Add("暂停并收起",view.CanPause,()=>
            {
                long ticket=++_retaliationHideTicket;
                _retaliationHide=(view.CharacterId,view.Generation,view.MovementSession,view.SessionId,ticket);
                OrdinaryPracticeRetaliationPauseRequested?.Invoke(view,ticket);
            });
        else if(view.Status is PracticeRetaliationDisplayStatus.Paused or PracticeRetaliationDisplayStatus.Exhausted or PracticeRetaliationDisplayStatus.Closed or PracticeRetaliationDisplayStatus.None)
        {
            var close=new Button{Text="收起界面（不改变会话）",Disabled=view.Busy||_retaliationSending,FocusMode=FocusModeEnum.All};box.AddChild(close);
            close.Pressed+=()=>{if(!PanelCurrent()||!RetaliationLive(close)||close.Disabled||view.Busy||_retaliationSending)return;_retaliationVisible=false;RenderPracticeRetaliation();};
        }
        if(!Current()||!OrdinaryDetailCurrent(selection)||!RetaliationLive(regions)){box.QueueFree();return;}
        _retaliationPanel=box;regions!.AddChild(box);
    }
}

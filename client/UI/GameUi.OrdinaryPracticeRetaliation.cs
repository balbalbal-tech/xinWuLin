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
    private Button? _retaliationEntry;
    private VBoxContainer? _retaliationPanel;
    private long _retaliationEpoch,_retaliationRender,_retaliationHideTicket;
    private (uint Owner,int Generation,string Movement,string Session,long Ticket)? _retaliationHide;
    private bool _retaliationVisible,_retaliationSending;
    private static bool RetaliationLive(GodotObject? value)=>value is Node n&&GodotObject.IsInstanceValid(n)&&!n.IsQueuedForDeletion();
    private static bool RetaliationScope(PracticeRetaliationPresentation a,PracticeRetaliationPresentation b)=>
        a.CharacterId==b.CharacterId&&a.Generation==b.Generation&&a.MovementSession==b.MovementSession&&a.GsMap==b.GsMap;
    public void ResetOrdinaryPracticeRetaliation()
    {
        ++_retaliationEpoch;++_retaliationRender;_retaliationPresentation=null;_retaliationHide=null;
        _retaliationVisible=_retaliationSending=false;
        var entry=_retaliationEntry;var panel=_retaliationPanel;_retaliationEntry=null;_retaliationPanel=null;
        if(RetaliationLive(entry))entry!.QueueFree();if(RetaliationLive(panel))panel!.QueueFree();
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
        var oldEntry=_retaliationEntry;var oldPanel=_retaliationPanel;_retaliationEntry=null;_retaliationPanel=null;
        if(RetaliationLive(oldEntry))oldEntry!.QueueFree();if(RetaliationLive(oldPanel))oldPanel!.QueueFree();
        bool Current()=>epoch==_retaliationEpoch&&render==_retaliationRender&&ReferenceEquals(view,_retaliationPresentation)&&Page=="adventure";
        var regions=_adventureHud?.Object("MainWindow")?.GetNodeOrNull<Control>("AdventureHudRegions");
        if(!Current()||!RetaliationLive(regions)||WantedEnvelopeProbeOnly)return;
        var entry=new Button{Name="OrdinaryPracticeRetaliationEntry",Text="NEW反击练功 · 打开会话",FocusMode=FocusModeEnum.All};
        Ui.Anchor(entry,LayoutPreset.TopLeft,new(500,470),new(310,32));
        entry.Pressed+=()=>{if(!Current()||!ReferenceEquals(entry,_retaliationEntry)||!RetaliationLive(entry)||!entry.IsVisibleInTree())return;
            _retaliationVisible=true;RenderPracticeRetaliation();};
        _retaliationEntry=entry;regions!.AddChild(entry);if(!Current())return;
        if(!_retaliationVisible)return;
        var box=new VBoxContainer{Name="OrdinaryPracticeRetaliationPanel",CustomMinimumSize=new(370,0),MouseFilter=MouseFilterEnum.Stop};
        Ui.Anchor(box,LayoutPreset.TopLeft,new(820,470),new(370,240));
        var status=view.Status switch{PracticeRetaliationDisplayStatus.Active=>"活动中",PracticeRetaliationDisplayStatus.Paused=>"已暂停",PracticeRetaliationDisplayStatus.Exhausted=>"本次反击次数已耗尽（不可继续）",PracticeRetaliationDisplayStatus.Closed=>"已结束",PracticeRetaliationDisplayStatus.Unknown=>"结果未知",_=>"尚无会话"};
        box.AddChild(Ui.Wrap($"NEW非致死反击练功 · {status}\n上次确认：{view.TargetLabel}\n生命 {view.Hp}/{view.MaximumHp} · 已确认反击 {view.Hits}/{view.MaximumHits}\n非致死，下限1；无额外奖励。暂停不撤销已提交伤害。\n创建会话占用有限名额：每轮最多1次、每角色最多4次；永久结束不能重开。\n{view.Notice}",14));
        var buttons=new List<Button>();
        bool PanelCurrent()=>Current()&&ReferenceEquals(box,_retaliationPanel)&&RetaliationLive(box)&&box.IsInsideTree()&&box.IsVisibleInTree();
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
        if(!Current()||!RetaliationLive(regions)){box.QueueFree();return;}
        _retaliationPanel=box;regions!.AddChild(box);
    }
}

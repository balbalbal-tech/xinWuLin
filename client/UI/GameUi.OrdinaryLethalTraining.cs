using Godot;
namespace Jianxia2.Client.UI;

// Presentation only. No Shared protocol, opcode, target resolver or admission rule.
public enum LethalTrainingDisplayStatus { None, Active, Paused, Closed, Dead, Revived, Unknown, Exhausted }
public sealed record LethalTrainingPresentation(
    uint CharacterId,int Generation,string MovementSession,int GsMap,long Revision,
    string EncounterId,string TargetLabel,LethalTrainingDisplayStatus Status,
    int Hp,int MaximumHp,int Hits,int MaximumHits,bool Busy,bool CanRead,
    bool CanBegin,bool CanPause,bool CanResume,bool CanEnd,bool CanRevive,bool CanReconcile,string Notice);

public partial class GameUi
{
    public event Action<LethalTrainingPresentation>? OrdinaryLethalTrainingReadRequested,
        OrdinaryLethalTrainingBeginRequested,OrdinaryLethalTrainingResumeRequested,
        OrdinaryLethalTrainingEndRequested,OrdinaryLethalTrainingReviveRequested,OrdinaryLethalTrainingReconcileRequested;
    // hideTicket is a local UI correlation only, never a mutation nonce or wire authority.
    public event Action<LethalTrainingPresentation,long>? OrdinaryLethalTrainingPauseRequested;
    private LethalTrainingPresentation? _lethalPresentation;
    private Button? _lethalEntry,_lethalQuickPause;
    private ScrollContainer? _lethalPanel;
    private long _lethalEpoch,_lethalRender,_lethalHideTicket;
    private (uint Owner,int Generation,string Movement,string Session,long Ticket)? _lethalHide;
    private bool _lethalVisible,_lethalSending;
    private static bool LethalLive(GodotObject? value)=>value is Node n&&GodotObject.IsInstanceValid(n)&&!n.IsQueuedForDeletion();
    private static bool LethalScope(LethalTrainingPresentation a,LethalTrainingPresentation b)=>
        a.CharacterId==b.CharacterId&&a.Generation==b.Generation&&a.MovementSession==b.MovementSession&&a.GsMap==b.GsMap;
    public void ResetOrdinaryLethalTraining()
    {
        ClearOrdinaryDetail(OrdinaryDetailKind.Lethal);
        ++_lethalEpoch;++_lethalRender;_lethalPresentation=null;_lethalHide=null;
        _lethalVisible=_lethalSending=false;
        var entry=_lethalEntry;var pause=_lethalQuickPause;var panel=_lethalPanel;_lethalEntry=null;_lethalQuickPause=null;_lethalPanel=null;
        if(LethalLive(entry))entry!.QueueFree();if(LethalLive(pause))pause!.QueueFree();if(LethalLive(panel))panel!.QueueFree();
    }
    // The controller supplies all capabilities, including availability after target death/GS204.
    public void ShowOrdinaryLethalTraining(LethalTrainingPresentation view)
    {
        if(Page!="adventure"||view.CharacterId==0||view.Generation<1||string.IsNullOrEmpty(view.MovementSession)||view.Revision<0)return;
        if(_lethalPresentation is{} old)
        {
            if(!LethalScope(old,view))
            {
                long epoch=_lethalEpoch;ResetOrdinaryLethalTraining();
                if(epoch+1!=_lethalEpoch||_lethalPresentation is not null||Page!="adventure")return;
            }
            else if(view.Revision<old.Revision)return;
        }
        if(_lethalHide is{} hide&&(hide.Owner!=view.CharacterId||hide.Generation!=view.Generation||hide.Movement!=view.MovementSession||hide.Session!=view.EncounterId))_lethalHide=null;
        _lethalPresentation=view;_lethalSending=false;
        RenderLethalTraining();
    }
    // Call only for the exact pause result. Merely receiving a paused snapshot never hides UI.
    public void CompleteOrdinaryLethalTrainingPause(long hideTicket,LethalTrainingPresentation view,bool stopped)
    {
        if(!ReferenceEquals(view,_lethalPresentation)||_lethalHide is not{} hide||hide.Ticket!=hideTicket||
            hide.Owner!=view.CharacterId||hide.Generation!=view.Generation||hide.Movement!=view.MovementSession||hide.Session!=view.EncounterId)return;
        _lethalHide=null;
        if(stopped&&!view.Busy&&(view.Status is LethalTrainingDisplayStatus.Paused or LethalTrainingDisplayStatus.Exhausted or LethalTrainingDisplayStatus.Closed))
            _lethalVisible=false;
        RenderLethalTraining();
    }
    private void RenderLethalTraining()
    {
        var view=_lethalPresentation;if(view is null)return;
        long epoch=_lethalEpoch,render=++_lethalRender;
        var oldEntry=_lethalEntry;var oldPause=_lethalQuickPause;var oldPanel=_lethalPanel;_lethalEntry=null;_lethalQuickPause=null;_lethalPanel=null;
        if(LethalLive(oldEntry))oldEntry!.QueueFree();if(LethalLive(oldPause))oldPause!.QueueFree();if(LethalLive(oldPanel))oldPanel!.QueueFree();
        bool Current()=>epoch==_lethalEpoch&&render==_lethalRender&&ReferenceEquals(view,_lethalPresentation)&&Page=="adventure";
        var regions=_adventureHud?.Object("MainWindow")?.GetNodeOrNull<Control>("AdventureHudRegions");
        if(!Current()||!LethalLive(regions)||WantedEnvelopeProbeOnly)return;
        // NEW local shortcut; capabilities and pause authority remain in the controller.
        string entryStatus=view.Status switch{LethalTrainingDisplayStatus.Active=>"活动中",LethalTrainingDisplayStatus.Paused=>"已暂停",LethalTrainingDisplayStatus.Exhausted=>"已耗尽",LethalTrainingDisplayStatus.Closed=>"已结束",LethalTrainingDisplayStatus.Dead=>"已死亡",LethalTrainingDisplayStatus.Revived=>"已复苏",LethalTrainingDisplayStatus.Unknown=>"结果未知",_=>"无会话"};
        bool countsKnown=!view.Busy&&(view.Status is LethalTrainingDisplayStatus.Active or LethalTrainingDisplayStatus.Paused)&&
            view.MaximumHits>0&&view.Hits>=0&&view.Hits<=view.MaximumHits;
        string remaining=countsKnown?$" · 余{view.MaximumHits-view.Hits}次":"";
        var entry=new Button{Name="OrdinaryLethalTrainingEntry",Text=$"NEW死亡·上次{entryStatus}{remaining}",FocusMode=FocusModeEnum.All,
            TooltipText="上次确认的会话状态；余次只是本会话已确认次数的差值，不保证仍可攻击或实际剩余时间。点击切换详情；切换面板不暂停、不结束会话。"};
        entry.AddThemeFontSizeOverride("font_size",12);
        Ui.Anchor(entry,LayoutPreset.TopLeft,new(500,578),new(214,32));
        entry.Pressed+=()=>{if(!Current()||!ReferenceEquals(entry,_lethalEntry)||!LethalLive(entry)||!entry.IsVisibleInTree())return;
            var chosen=SelectOrdinaryDetail(OrdinaryDetailKind.Lethal,view.CharacterId,view.Generation,view.MovementSession,view.GsMap);
            if(chosen is null||!Current()||!ReferenceEquals(entry,_lethalEntry)||!OrdinaryDetailCurrent(chosen))return;
            _lethalVisible=true;RenderLethalTraining();};
        _lethalEntry=entry;regions!.AddChild(entry);if(!Current())return;
        var quickPause=new Button{Name="OrdinaryLethalTrainingQuickPause",Text="暂停反击",FocusMode=FocusModeEnum.All,
            Disabled=view.Busy||_lethalSending||!view.CanPause||view.Status!=LethalTrainingDisplayStatus.Active,
            TooltipText="显式请求暂停同一会话；不收起、不永久结束，不撤销已提交伤害。须等待服务器确认。"};
        Ui.Anchor(quickPause,LayoutPreset.TopLeft,new(718,578),new(92,32));
        bool QuickCurrent()=>Current()&&ReferenceEquals(quickPause,_lethalQuickPause)&&LethalLive(quickPause)&&
            quickPause.IsInsideTree()&&quickPause.IsVisibleInTree()&&ReferenceEquals(quickPause.GetParent(),regions)&&
            ReferenceEquals(regions,_adventureHud?.Object("MainWindow")?.GetNodeOrNull<Control>("AdventureHudRegions"));
        quickPause.Pressed+=()=>
        {
            if(!QuickCurrent()||quickPause.Disabled||view.Busy||_lethalSending||!view.CanPause||view.Status!=LethalTrainingDisplayStatus.Active)return;
            _lethalSending=true;
            quickPause.Disabled=true;
            if(!QuickCurrent())return;
            OrdinaryLethalTrainingPauseRequested?.Invoke(view,0);
        };
        _lethalQuickPause=quickPause;regions!.AddChild(quickPause);if(!Current())return;
        if(!_lethalVisible||!TryOrdinaryDetail(OrdinaryDetailKind.Lethal,view.CharacterId,view.Generation,view.MovementSession,view.GsMap,out var selection))return;
        var scroll=new ScrollContainer{Name="OrdinaryLethalTrainingPanel",MouseFilter=MouseFilterEnum.Stop,
            HorizontalScrollMode=ScrollContainer.ScrollMode.Disabled,VerticalScrollMode=ScrollContainer.ScrollMode.Auto,FollowFocus=true};
        // HUD uses a minimum 1920x1080 design canvas. Bound the viewport, not dynamic text height.
        Ui.Anchor(scroll,LayoutPreset.TopLeft,new(820,506),new(370,500));
        var box=new VBoxContainer{SizeFlagsHorizontal=SizeFlags.ExpandFill,MouseFilter=MouseFilterEnum.Stop};
        scroll.AddChild(box);
        var status=view.Status switch{LethalTrainingDisplayStatus.Active=>"活动中",LethalTrainingDisplayStatus.Paused=>"已暂停",LethalTrainingDisplayStatus.Exhausted=>"本次反击次数已耗尽（不可继续）",LethalTrainingDisplayStatus.Closed=>"已结束",LethalTrainingDisplayStatus.Dead=>"已死亡",LethalTrainingDisplayStatus.Revived=>"已复苏并终结",LethalTrainingDisplayStatus.Unknown=>"结果未知",_=>"尚无会话"};
        box.AddChild(Ui.Wrap($"切换面板不暂停、不结束任何会话。\nNEW一次性死亡训练 · {status}\n上次确认：{view.TargetLabel}\n生命 {view.Hp}/{view.MaximumHp} · 已确认反击 {view.Hits}/{view.MaximumHits}\n可致死至0；无额外奖励。暂停不撤销已提交伤害。\n每角色仅1次，最多20击；结束或复苏后不能重开。复苏仅恢复至1生命，不重置怒气或施放额度。\n{view.Notice}",14));
        var buttons=new List<Button>();
        bool PanelCurrent()=>Current()&&OrdinaryDetailCurrent(selection)&&ReferenceEquals(scroll,_lethalPanel)&&LethalLive(scroll)&&scroll.IsInsideTree()&&scroll.IsVisibleInTree()&&LethalLive(box)&&ReferenceEquals(box.GetParent(),scroll);
        bool Lock()
        {
            if(!PanelCurrent()||_lethalSending||view.Busy)return false;
            _lethalSending=true;
            foreach(var b in buttons){if(!PanelCurrent()||!LethalLive(b))return false;b.Disabled=true;if(!PanelCurrent())return false;}
            return PanelCurrent();
        }
        void Add(string text,bool enabled,Action action)
        {
            var b=new Button{Text=text,Disabled=view.Busy||_lethalSending||!enabled,FocusMode=FocusModeEnum.All};buttons.Add(b);box.AddChild(b);
            b.Pressed+=()=>{if(PanelCurrent()&&LethalLive(b)&&!b.Disabled&&Lock())action();};
        }
        Add("读取会话状态",view.CanRead,()=>OrdinaryLethalTrainingReadRequested?.Invoke(view));
        Add("创建NEW死亡训练（尚不攻击）",view.CanBegin,()=>OrdinaryLethalTrainingBeginRequested?.Invoke(view));
        Add("暂停反击",view.CanPause,()=>OrdinaryLethalTrainingPauseRequested?.Invoke(view,0));
        Add("继续同一会话",view.CanResume,()=>OrdinaryLethalTrainingResumeRequested?.Invoke(view));
        Add("永久结束本次反击会话",view.CanEnd,()=>OrdinaryLethalTrainingEndRequested?.Invoke(view));
        Add("明确复苏至1生命并终结",view.CanRevive,()=>OrdinaryLethalTrainingReviveRequested?.Invoke(view));
        Add("核对原未确认操作",view.CanReconcile,()=>OrdinaryLethalTrainingReconcileRequested?.Invoke(view));
        if(view.Status==LethalTrainingDisplayStatus.Active)
            Add("暂停并收起",view.CanPause,()=>
            {
                long ticket=++_lethalHideTicket;
                _lethalHide=(view.CharacterId,view.Generation,view.MovementSession,view.EncounterId,ticket);
                OrdinaryLethalTrainingPauseRequested?.Invoke(view,ticket);
            });
        else if(view.Status is LethalTrainingDisplayStatus.Paused or LethalTrainingDisplayStatus.Exhausted or LethalTrainingDisplayStatus.Closed or LethalTrainingDisplayStatus.Revived or LethalTrainingDisplayStatus.None)
        {
            var close=new Button{Text="收起界面（不改变会话）",Disabled=view.Busy||_lethalSending,FocusMode=FocusModeEnum.All};box.AddChild(close);
            close.Pressed+=()=>{if(!PanelCurrent()||!LethalLive(close)||close.Disabled||view.Busy||_lethalSending)return;_lethalVisible=false;RenderLethalTraining();};
        }
        if(!Current()||!OrdinaryDetailCurrent(selection)||!LethalLive(regions)){scroll.QueueFree();return;}
        _lethalPanel=scroll;regions!.AddChild(scroll);
    }
}

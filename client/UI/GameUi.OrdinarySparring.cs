using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    public event Action<StarterStoryMenu>? OrdinarySparringOpenRequested;
    public event Action<OrdinarySparringState>? OrdinarySparringBeginRequested,OrdinarySparringAttackRequested,OrdinarySparringRefreshRequested;
    private StarterStoryMenu? _sparringMenu;
    private OrdinarySparringState? _sparringShown;
    private VBoxContainer? _sparringPanel;
    private readonly List<(Button Button,Action Handler)> _sparringHandlers=[];
    private long _sparringUiEpoch;
    private bool _sparringBusy;
    private string _sparringNotice="";
    private OrdinarySparringState? _sparringInvalidatedProjection;
    private Func<OrdinarySparringState,Func<bool>,bool>? _invalidateSparringProjection;
    public bool InvalidateOrdinarySparringProjection(OrdinarySparringState expected,Func<bool> current)
        =>_invalidateSparringProjection?.Invoke(expected,current)==true;
    public void ResetOrdinarySparringUi()
    {
        ++_sparringUiEpoch;_sparringInvalidatedProjection=null;_sparringMenu=null;_sparringShown=null;_sparringBusy=false;_sparringNotice="";
        RetireOrdinarySparringPanel();
    }
    private void RetireOrdinarySparringPanel()
    {
        _invalidateSparringProjection=null;
        var old=_sparringPanel;var handlers=_sparringHandlers.ToArray();
        _sparringPanel=null;_sparringHandlers.Clear();
        foreach(var (button,handler) in handlers)
            if(GodotObject.IsInstanceValid(button))button.Pressed-=handler;
        if(old is not null&&GodotObject.IsInstanceValid(old)&&!old.IsQueuedForDeletion())old.QueueFree();
    }
    public void ObserveOrdinarySparringMenu(StarterStoryMenu? menu)
    {
        if(menu is not null&&(menu.NpcKey!="martial-teacher"||menu.CharacterId==0||menu.Generation<=0))menu=null;
        if(menu is not null&&_sparringShown is{} state&&(menu.CharacterId!=state.CharacterId||menu.Generation!=state.Generation))
            ResetOrdinarySparringUi();
        _sparringMenu=menu;RenderOrdinarySparring();
    }
    public void ObserveOrdinarySparring(OrdinarySparringState? state,bool busy,string notice)
    {
        if(state is null||Page!="adventure"){ResetOrdinarySparringUi();return;}
        if(_sparringShown is{} old)
        {
            if(old.CharacterId!=state.CharacterId||old.Generation!=state.Generation||old.MovementSession!=state.MovementSession)
                ResetOrdinarySparringUi();
            else if(state.ActorRevision<old.ActorRevision||state.PlayerRevision<old.PlayerRevision||state.PositionRevision<old.PositionRevision)return;
        }
        if(_sparringMenu is{} menu&&(menu.CharacterId!=state.CharacterId||menu.Generation!=state.Generation))_sparringMenu=null;
        if(!ReferenceEquals(state,_sparringShown))_sparringInvalidatedProjection=null;
        _sparringShown=state;_sparringBusy=busy;_sparringNotice=notice;RenderOrdinarySparring();
    }
    private void RenderOrdinarySparring()
    {
        long epoch=++_sparringUiEpoch;RetireOrdinarySparringPanel();
        var menu=_sparringMenu;var state=_sparringShown;
        if(Page!="adventure"||WantedEnvelopeProbeOnly||menu is null&&state is null)return;
        var regions=_adventureHud?.Object("MainWindow")?.GetNodeOrNull<Control>("AdventureHudRegions");
        if(regions is null||!GodotObject.IsInstanceValid(regions)||regions.IsQueuedForDeletion())return;
        var box=new VBoxContainer{Name="OrdinarySparring",CustomMinimumSize=new Vector2(310,0)};
        var label=Ui.Wrap("NEW基础对练 · 无奖励",14);label.MaxLinesVisible=5;label.ClipText=true;
        string detail=state is null?"先显式查看服务器对练状态；尚未开始。":
            $"上次确认：{state.HitCount}/{OrdinarySparringContract.MaximumHits}手 · 自身HP {state.PlayerHp}/{state.PlayerMaxHp}\n"+
            (state.Target is{} t?$"对手HP {t.Hp}/{t.MaxHp}（非实时）":"尚无已确认对手")+"\n"+
            (state.Completed?"本次对练已确认结束":state.Enrolled?"本次对练进行中":"尚未登记本次对练")+"\n"+
            (_sparringBusy?"请求处理中":ReferenceEquals(state,_sparringInvalidatedProjection)?"状态已变化，请显式读取":state.Code.Length>0?"服务器说明："+state.Code:"仅按服务器上次确认的按钮状态显示");
        label.Text+="\n"+detail;label.TooltipText=label.Text+"\n"+_sparringNotice+
            "\n每次击打必须独立点击，最多5次；对手仍存活时才非致死反击。冷却或位置变化后请显式刷新；不按本地计时放开击打。无经验、现金或物品奖励，不是原版对战。结果未知时不得重复请求，按提示手动登录核对。";
        box.AddChild(label);
        var buttons=new List<Button>();var handlers=new List<(Button Button,Action Handler)>();
        bool Current()=>epoch==_sparringUiEpoch&&Page=="adventure"&&ReferenceEquals(menu,_sparringMenu)&&ReferenceEquals(state,_sparringShown)&&
            ReferenceEquals(box,_sparringPanel)&&GodotObject.IsInstanceValid(box)&&!box.IsQueuedForDeletion()&&box.IsInsideTree()&&box.IsVisibleInTree();
        void Add(string name,string text,bool available,Action action,Func<bool>? currentPermission=null)
        {
            var b=new Button{Name=name,Text=text,Disabled=_sparringBusy||!available};buttons.Add(b);box.AddChild(b);
            Action pressed=()=>
            {
                if(!Current()||_sparringBusy||!GodotObject.IsInstanceValid(b)||b.IsQueuedForDeletion()||b.Disabled||!b.IsVisibleInTree()||currentPermission is not null&&!currentPermission())return;
                _sparringBusy=true;
                foreach(var button in buttons)
                {
                    if(!Current()||!GodotObject.IsInstanceValid(button)||button.IsQueuedForDeletion())return;
                    button.Disabled=true;if(!Current())return;
                }
                action(); // Controller rechecks the exact snapshot and real owner before sending.
            };
            b.Pressed+=pressed;handlers.Add((b,pressed));
        }
        if(menu is not null)Add("OrdinarySparringOpen","查看NEW基础对练",menu.ExpiresUnixMs>DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),()=>OrdinarySparringOpenRequested?.Invoke(menu),()=>menu.ExpiresUnixMs>DateTimeOffset.UtcNow.ToUnixTimeMilliseconds());
        if(state is not null)
        {
            if(state.Enrolled)Add("OrdinarySparringRefresh","刷新当前对练状态",state.Saved,()=>OrdinarySparringRefreshRequested?.Invoke(state));
            Add("OrdinarySparringBegin","显式开始本次对练（NEW）",!ReferenceEquals(state,_sparringInvalidatedProjection)&&state.Saved&&state.CanBegin,()=>OrdinarySparringBeginRequested?.Invoke(state));
            Add("OrdinarySparringAttack","手动击打一次（NEW）",!ReferenceEquals(state,_sparringInvalidatedProjection)&&state.Saved&&state.CanAttack,()=>OrdinarySparringAttackRequested?.Invoke(state));
        }
        // Same authored HUD canvas: practice card occupies x500..810; this separate card starts at820.
        Ui.Anchor(box,LayoutPreset.TopLeft,new Vector2(820,268),new Vector2(310,245));
        if(epoch!=_sparringUiEpoch||Page!="adventure"||!ReferenceEquals(menu,_sparringMenu)||!ReferenceEquals(state,_sparringShown)||
            !GodotObject.IsInstanceValid(regions)||regions.IsQueuedForDeletion()){box.QueueFree();return;}
        _sparringPanel=box;_sparringHandlers.AddRange(handlers);
        _invalidateSparringProjection=(expected,sourceCurrent)=>
        {
            bool Still()=>sourceCurrent()&&Current()&&ReferenceEquals(expected,state)&&!_sparringBusy&&GodotObject.IsInstanceValid(label)&&!label.IsQueuedForDeletion();
            if(!Still())return false;
            _sparringInvalidatedProjection=expected;_sparringNotice="状态已变化，请显式读取；旧生命值不是当前状态。";
            foreach(var button in buttons)
            {
                if(button.Name!="OrdinarySparringBegin"&&button.Name!="OrdinarySparringAttack")continue;
                if(!Still()||!GodotObject.IsInstanceValid(button)||button.IsQueuedForDeletion())return false;
                button.Disabled=true;if(!Still())return false;
            }
            label.Text=$"NEW基础对练 · 状态已变化，请显式读取\n上次确认：{expected.HitCount}/5手 · 自身HP {expected.PlayerHp}/{expected.PlayerMaxHp}\n旧快照不代表当前生命或击打资格；未自动读取。";
            if(!Still())return false;
            label.TooltipText=label.Text;return Still();
        };
        regions.AddChild(box);
        // No setters after entering the tree: nested Observe/Reset owns any replacement render.
    }
}

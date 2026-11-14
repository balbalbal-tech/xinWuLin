using Godot;
using Jianxia2.Client.UI;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
public partial class NewConfiguredGuide1203Client:Control
{
    private readonly NewConfiguredGuide1203ClientState state=new();
    private NewQuest1203UnifiedView view=null!;private NewQuest1203ExploreEntry entry=null!;
    private Func<NewConfiguredGuideClientContext?>? context;private Func<uint,NewConfiguredGuide1203Npc?>? lookup;
    private Func<NewConfiguredGuide1203Request,Task>? send;private Func<bool>? interactionAllowed;
    private Action? closeOtherPanels;private Action<string>? status,fatal;
    private bool admitted,refreshRequested,suppress,entryEligible,focused=true;private NewQuest1203ViewScope? shownScope;
    public event Action<NewConfirmedTaskRecord>? RecordConfirmed;
    public string? ConfirmedRecordOwner=>context?.Invoke() is{} c&&c.ConnectionGeneration==authenticatedLocal&&c.ServerConnectionGeneration==authenticatedServer&&c.MapId==1
        ?c.ConnectionGeneration+":"+c.ServerConnectionGeneration+":"+c.MapEpoch:null;
    public bool IsOpen=>view?.IsOpen==true||state.PendingRequest?.Operation is NewConfiguredGuideOperation.Open or NewConfiguredGuideOperation.Confirm;
    public override void _Ready()
    {
        Ui.Fill(this);MouseFilter=MouseFilterEnum.Ignore;view=new();AddChild(view);view.Closed+=()=>{if(!suppress)Cancel(true);};
        view.PresentationUnavailable+=message=>{Cancel(true);status?.Invoke(message);};
        entry=new(){Position=new Vector2(16,86),ZIndex=1250};AddChild(entry);entry.Cancelled+=()=>Cancel(true);
    }
    public void Configure(Func<NewConfiguredGuideClientContext?> current,Func<uint,NewConfiguredGuide1203Npc?> npc,
        Func<NewConfiguredGuide1203Request,Task> sender,Func<bool> allowed,Action closePanels,Action<string> message,Action<string> failure)
    {context=current;lookup=npc;send=sender;interactionAllowed=allowed;closeOtherPanels=closePanels;status=message;fatal=failure;}
    // Must follow matching authenticated Join; initial Read waits until complete roster ACK has been sent.
    private long authenticatedLocal,authenticatedServer;
    public void AuthenticateSession(long local,long server){Invalidate();if(local<1||server<1)throw new InvalidDataException("guide_authenticated_session");authenticatedLocal=local;authenticatedServer=server;view.ResetSession();}
    public void ResumeAuthenticatedMap(NewConfiguredGuideClientContext c){if(c.ConnectionGeneration!=authenticatedLocal||c.ServerConnectionGeneration!=authenticatedServer)throw new InvalidDataException("guide_map_rebind_requires_authenticated_session");Invalidate();state.Bind(c);admitted=true;}
    public void Authenticate(NewConfiguredGuideClientContext c){AuthenticateSession(c.ConnectionGeneration,c.ServerConnectionGeneration);ResumeAuthenticatedMap(c);}
    public void ReadAfterRoster(){if(admitted){refreshRequested=true;TryRead();}}
    public void RequestRefresh(){if(admitted)refreshRequested=true;}
    public void Invalidate(){admitted=false;refreshRequested=false;state.Reset();entryEligible=false;CloseVisual();entry?.Invalidate();}
    private void CloseVisual(){shownScope=null;suppress=true;try{view?.Close();}finally{suppress=false;}}
    public void Cancel(bool sendCancellation)
    {
        var packet=state.Cancel(context?.Invoke());CloseVisual();entryEligible=false;entry?.Invalidate();refreshRequested=admitted;
        if(sendCancellation&&packet is not null)Send(packet);
    }
    public override void _Notification(int what)
    {if(what==NotificationApplicationFocusOut){focused=false;Cancel(true);refreshRequested=false;}else if(what==NotificationApplicationFocusIn){focused=true;refreshRequested=admitted;}}
    public override void _UnhandledKeyInput(InputEvent input)
    {if(IsOpen&&input is InputEventKey{Pressed:true,Echo:false,Keycode:Key.Escape}){Cancel(true);GetViewport().SetInputAsHandled();}}
    public override void _Process(double delta)
    {
        if(!admitted)return;var c=context?.Invoke();if(c is null){Invalidate();return;}
        if(!state.ScopeCurrent(c)||state.Expired||shownScope is{} shown&&(shown.MapEpoch!=c.MapEpoch||shown.WorldRevision!=c.WorldRevision))
        {Cancel(true);status?.Invoke("NEW1203：范围变化或10秒能力失效；未确认探索，请重新核验。");}
        if(entry is not null)entry.Visible=focused&&entryEligible&&!state.Pending&&!IsOpen&&interactionAllowed?.Invoke()==true;
        TryRead();
    }
    private void TryRead()
    {
        if(!focused||!admitted||!refreshRequested||state.Pending||IsOpen||interactionAllowed?.Invoke()!=true||context?.Invoke() is not{} c)return;
        refreshRequested=false;Send(state.Read(c));
    }
    public void OpenNpc(NewConfiguredEntityState target,NewConfiguredGuideAction action)
    {
        if(!admitted||context?.Invoke() is not{} c)return;var npc=lookup?.Invoke(target.Entity.EntityId);if(npc is null)return;
        Cancel(true);refreshRequested=false;Send(state.Open(c,action,npc));status?.Invoke("NEW1203：只请求服务器核验原NPC及10秒能力；尚未接取或交付。");
    }
    private void OpenExplore(NewQuest1203ExploreOpenIntent intent)
    {
        var c=context?.Invoke();if(!admitted||c is null||interactionAllowed?.Invoke()!=true||state.View?.Phase!="Active"||intent.PolicyId!=NewQuest1203ViewSource.PolicyId||intent.Scope.ConnectionGeneration!=c.ConnectionGeneration||intent.Scope.MapEpoch!=c.MapEpoch||intent.Scope.WorldRevision!=c.WorldRevision)return;
        closeOtherPanels?.Invoke();Cancel(true);refreshRequested=false;
        Send(state.Open(c,NewConfiguredGuideAction.Explore,null));
        status?.Invoke("NEW1203地点核验：仅请求Guide2范围能力；未执行原陪同/战斗剧情，尚未确认探索。");
    }
    public void Receive(NewConfiguredGuide1203Reply r)
    {
        if(!admitted||context?.Invoke() is not{} c)return;
        var issued=state.PendingRequest;uint id=issued?.TargetEntityId??0;var delivery=state.Receive(r,c,id==0?null:lookup?.Invoke(id));
        if(delivery.Kind=="Ignored")return;
        if(delivery.Kind=="Rejected")
        {CloseVisual();RefreshEntry(c);entry.ServerFeedback(delivery.Code=="source_or_range"?"尚未满足原目标身份或三维1.5范围；请到Guide2地点附近再次手动核验。":delivery.Code);status?.Invoke("NEW1203未获准："+delivery.Code+"；未推进任务，未发奖。");return;}
        RefreshEntry(c);
        if(delivery.Snapshot is{} snapshot)
        {
            shownScope=snapshot.Scope;view.Show(snapshot,Confirm);if(!view.IsOpen)return;
            // Receive already checked the exact request, StoreRevision, aggregate,
            // event transitions and 0/650 experience receipt; Show validates the real model.
            if(delivery.Kind=="Committed"&&issued is{Operation:NewConfiguredGuideOperation.Confirm})
                view.ConfirmOutcome(issued.Token.ToString("N"),Enum.Parse<NewQuest1203ViewAction>(issued.Action.ToString()));
            if(!view.IsOpen)return;entry.Visible=false;
        }
        if(state.View is{} confirmed)
        {
            RecordConfirmed?.Invoke(new(1203,c.ConnectionGeneration+":"+c.ServerConnectionGeneration+":"+c.MapEpoch,"StoreRevision/Aggregate",confirmed.StoreRevision,confirmed.AggregateSha256,confirmed.Phase,confirmed.Phase is "Ready" or "Completed"?1:0,1,NewQuest1203ViewSource.Name,"NEW Guide2地点替代；原陪同/战斗剧情未恢复，到达或开窗不等于完成。"));
        }
        status?.Invoke(delivery.Kind=="Committed"?"NEW1203本次服务器持久化已确认；仅NEW地点替代规则，未恢复原剧情。":"NEW1203服务器状态："+state.View?.Phase+" · 当前总经验 "+state.View?.TotalExperience+"（服务器存档；非本次发奖凭证）；到达或开窗不完成任务。");
    }
    private void RefreshEntry(NewConfiguredGuideClientContext c)
    {if(state.Entry(c) is{} active){entry.Bind(active,OpenExplore);entryEligible=active.Phase==NewQuest1203ViewPhase.Active;}else{entry.Invalidate();entryEligible=false;}}
    private void Confirm(NewQuest1203ViewIntent intent)
    {
        if(context?.Invoke() is not{} c)return;var q=state.Confirm(c,intent);
        if(q is null){Cancel(true);status?.Invoke("NEW1203确认已失效；请重新核验。");return;}
        refreshRequested=false;Send(q);status?.Invoke("NEW1203显式确认已发送；等待服务器持久化，不从点击推算完成或经验。");
    }
    private async void Send(NewConfiguredGuide1203Request q)
    {
        try{if(send is not null)await send(q);}
        catch(Exception e)when(NewConfiguredWorldClientInputs.IsRecoverable(e)){Invalidate();fatal?.Invoke("NEW1203发送结果未确认，不自动重试："+e.Message);}
    }
}

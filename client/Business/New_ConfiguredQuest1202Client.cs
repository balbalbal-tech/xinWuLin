using Godot;
using Jianxia2.Client.UI;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;

// Honest client correlation only. Server owns source eligibility, progress, capability and persistence.
public partial class NewConfiguredQuest1202Client:Control
{
    private NewQuest1202UnifiedView view=null!;
    private readonly NewQuest1202ConfirmedProgress confirmedProgress=new();
    public event Action<NewConfirmedTaskRecord>? RecordConfirmed;
    public string? ConfirmedRecordOwner=>ProgressOwner() is{} o?o.ConnectionGeneration+":"+o.Mode+":"+o.CombatInstanceId+":"+o.MapEpoch:null;
    private Func<NewConfiguredQuest1202Action,Task>? send;
    private Func<NewConfiguredWorldPosition?>? current;
    private Func<NewConfiguredCombatClientContext?>? context;
    private Func<string?>? instance;
    private Action<string>? status;
    private NewConfiguredQuest1202Action? pending,last;
    private NewQuest1202ViewSnapshot? snapshot;
    private long sequence,issuedAt,shownAt,storeRevision=-1;
    private string aggregate="";private bool suppress;
    private readonly TimeProvider clock=TimeProvider.System;
    public bool IsOpen=>pending is not null||view?.IsOpen==true;
    public override void _Ready(){Ui.Fill(this);MouseFilter=MouseFilterEnum.Ignore;view=new();AddChild(view);view.Closed+=()=>{if(!suppress)Invalidate();};view.PresentationUnavailable+=message=>status?.Invoke(message);}
    public void Configure(Func<NewConfiguredQuest1202Action,Task> sender,Func<NewConfiguredWorldPosition?> position,Func<NewConfiguredCombatClientContext?> scope,Func<string?> combatInstance,Action<string> message)
    {send=sender;current=position;context=scope;instance=combatInstance;status=message;}
    public void ResetSession(){confirmedProgress.Clear();Invalidate();view?.ResetSession();storeRevision=-1;aggregate="";}
    public void Invalidate(){pending=last=null;snapshot=null;suppress=true;try{view?.Close();}finally{suppress=false;}}
    public override void _Notification(int what){if(what==NotificationApplicationFocusOut)Invalidate();}
    public override void _Process(double delta)
    {
        ObserveProgressOwner();
        if(!IsOpen)return;
        var p=current?.Invoke();var c=context?.Invoke();
        if(p is null||c is null||last is null||last.MapEpoch!=p.MapEpoch||last.WorldRevision!=p.Revision||c.MapEpoch!=p.MapEpoch||
            clock.GetElapsedTime(pending is null?shownAt:issuedAt,clock.GetTimestamp()).TotalSeconds>=30)
        {Invalidate();status?.Invoke("NEW1202：位置范围或能力已失效，请重新点击原NPC核验。");}
    }
    public void Activate(NewConfiguredEntityState target,NewConfiguredWorldPosition p)
    {
        Invalidate();var e=target.Entity;
        if(send is null||context?.Invoke() is null||string.IsNullOrEmpty(instance?.Invoke())||!target.Alive||!e.IsNpc||e.EntityId!=100013420||e.SourceId!=13420||e.PrototypeId!=1002||e.SourceRecordSha256!=NewQuest1202ViewSource.NpcRecordSha256)return;
        Issue(new(1,Next(),p.MapEpoch,p.Revision,e.EntityId,target.Generation,"Inspect"));
        status?.Invoke("NEW1202：由服务器核验原NPC、距离及前置任务；尚未接取或发奖。");
    }
    public void Receive(NewConfiguredQuest1202Result r)
    {
        var c=context?.Invoke();var p=current?.Invoke();if(c is null||p is null)return;
        if(r.Kind=="Progress")
        {
            NewConfiguredQuest1202Projection.ValidateProgress(r,c,instance?.Invoke()??"",storeRevision,aggregate);
            if(!RecordConfirmedProgress(r))return;
            storeRevision=r.StoreRevision;aggregate=r.AggregateSha256;
            if(snapshot is not null&&(snapshot.Scope.StoreRevision!=r.StoreRevision||snapshot.Scope.AggregateSha256!=r.AggregateSha256))Invalidate();
            status?.Invoke($"NEW1202：服务器进度 {r.KillCount}/3 · {r.Phase} · 总经验 {r.TotalExperience}；不是本次奖励凭证");return;
        }
        if(pending is not{} q||r.RequestId!=q.RequestId)return;
        if(clock.GetElapsedTime(issuedAt,clock.GetTimestamp()).TotalSeconds>=30||p.MapEpoch!=q.MapEpoch||p.Revision!=q.WorldRevision){Invalidate();return;}
        pending=null;
        if(r.Code=="CommitOutcomeUnknown"){Invalidate();throw new InvalidDataException("quest1202_commit_outcome_unknown_reconnect_no_retry");}
        if(r.Code.StartsWith("Rejected:",StringComparison.Ordinal)){Invalidate();status?.Invoke("NEW1202未获准："+r.Code);return;}
        var projected=NewConfiguredQuest1202Projection.Project(r,q,c,instance?.Invoke()??"",storeRevision,aggregate);
        if(!RecordConfirmedProgress(r)){if(ReferenceEquals(last,q))Invalidate();return;}
        snapshot=projected;
        if(q.Action is "Accept" or "Submit")view.ConfirmOutcome(q.Capability,Enum.Parse<NewQuest1202ViewAction>(q.Action));
        storeRevision=r.StoreRevision;aggregate=r.AggregateSha256;shownAt=clock.GetTimestamp();view.Show(snapshot,Execute);if(!view.IsOpen)return;
        status?.Invoke($"NEW1202：服务器 {r.Phase}，进度 {r.KillCount}/3；{(snapshot.Receipt is null?"无本次奖励凭证":"已核对本次持久化奖励凭证")}");
    }
    private NewQuest1202ProgressOwner? ProgressOwner()
    {
        var c=context?.Invoke();var p=current?.Invoke();var id=instance?.Invoke();
        return c is not null&&p is not null&&c.MapId==1&&p.ClientMapId==1&&c.MapEpoch==p.MapEpoch&&!string.IsNullOrEmpty(id)
            ?new(c.ConnectionGeneration,c.Mode,c.MapId,c.MapEpoch,id):null;
    }
    private void ObserveProgressOwner()
    {confirmedProgress.Observe(ProgressOwner());}
    private bool RecordConfirmedProgress(NewConfiguredQuest1202Result result)
    {
        ObserveProgressOwner();var owner=ProgressOwner();
        if(owner is null||!confirmedProgress.RecordAdmitted(owner,result.StoreRevision,result.AggregateSha256,Enum.Parse<NewQuest1202ViewPhase>(result.Phase),result.KillCount)||confirmedProgress.Current is not{} confirmed)return false;
        RecordConfirmed?.Invoke(new(1202,owner.ConnectionGeneration+":"+owner.Mode+":"+owner.CombatInstanceId+":"+owner.MapEpoch,"StoreRevision/Aggregate",confirmed.StoreRevision,confirmed.AggregateSha256,confirmed.Phase.ToString(),confirmed.Count,3,NewQuest1202ViewSource.Name,"任务累计击杀记录，跨生命持久保留；非实时或本生命击杀数。"));
        return true;
    }
    public override void _ExitTree(){confirmedProgress.Clear();}
    private void Execute(NewQuest1202ViewIntent i)
    {
        var p=current?.Invoke();var c=context?.Invoke();
        if(pending is not null||snapshot is null||p is null||c is null||i.Scope!=snapshot.Scope||c.ConnectionGeneration!=i.Scope.ConnectionGeneration||p.MapEpoch!=i.Scope.MapEpoch||p.Revision!=i.Scope.WorldRevision||clock.GetElapsedTime(shownAt,clock.GetTimestamp()).TotalSeconds>=30){Invalidate();return;}
        var cap=i.Action==NewQuest1202ViewAction.Accept?snapshot.AcceptCapability:snapshot.SubmitCapability;
        if(cap is null||cap.Action!=i.Action||cap.OpaqueToken!=i.OpaqueCapabilityToken)return;
        Issue(new(1,Next(),p.MapEpoch,p.Revision,i.Scope.EntityId,i.Scope.EntityGeneration,i.Action.ToString(),i.OpaqueCapabilityToken));
    }
    private long Next()=>checked(++sequence);
    private void Issue(NewConfiguredQuest1202Action q){pending=last=q;issuedAt=clock.GetTimestamp();_=Send(q);}
    private async Task Send(NewConfiguredQuest1202Action q){try{if(send is not null)await send(q);}catch(Exception e)when(NewConfiguredWorldClientInputs.IsRecoverable(e)){if(pending?.RequestId==q.RequestId){Invalidate();status?.Invoke("NEW1202发送未确认，不自动重试："+e.Message);}}}
}

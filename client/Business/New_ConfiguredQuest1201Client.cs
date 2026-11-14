using Godot;
using Jianxia2.Client.UI;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;

/// <summary>Honest-client correlation and original UI adapter. All authorization and reward writes stay on server.</summary>
public partial class NewConfiguredQuest1201Client:Control
{
    private NewQuest1201UnifiedView task=null!;private NewQuest1201ConditionDialogueView dialogue=null!;
    private Func<ushort,NewConfiguredQuest1201Request,Task>? send;private Func<NewConfiguredWorldPosition?>? current;
    private Action<string>? status;private readonly TimeProvider clock=TimeProvider.System;
    private ushort pendingOpcode;private NewConfiguredQuest1201Request? pending,lastIssued;private NewConfiguredQuest1201Scope? scope;
    private string sourceRecord="";private NewConfiguredQuest1201Snapshot? snapshot;private long sequence,issuedAt,capabilityAt;private bool suppress;
    public event Action<NewConfirmedTaskRecord>? RecordConfirmed;
    private string? recordSourceOwner;
    public string? ConfirmedRecordOwner {get{ObserveConfirmedRecord();return recordSourceOwner;}}
    private (uint MapId,long Epoch)? recordedMap;
    private void RetireConfirmedRecord(){recordedMap=null;recordSourceOwner=null;}
    private void ObserveConfirmedRecord()
    {if(recordedMap is{} old&&(current?.Invoke() is not{} p||p.ClientMapId!=old.MapId||p.MapEpoch!=old.Epoch))RetireConfirmedRecord();}
    public bool IsOpen=>pending is not null||task?.IsOpen==true||dialogue?.IsOpen==true;
    public override void _Ready()
    {
        Ui.Fill(this);MouseFilter=MouseFilterEnum.Ignore;
        task=new();AddChild(task);task.Closed+=()=>{if(!suppress)Invalidate();};task.PresentationUnavailable+=_=>LocalPresentationUnavailable();
        dialogue=new();AddChild(dialogue);dialogue.Closed+=_=>{if(!suppress)Invalidate();};
    }
    public void Configure(Func<ushort,NewConfiguredQuest1201Request,Task> sender,Func<NewConfiguredWorldPosition?> position,Action<string> message)
    {Invalidate();send=sender;current=position;status=message;}
    public override void _Notification(int what){if(what==NotificationApplicationFocusOut&&IsOpen)Invalidate();}
    public override void _UnhandledKeyInput(InputEvent input)
    {if(IsOpen&&input is InputEventKey{Pressed:true,Echo:false,Keycode:Key.Escape}){Invalidate();GetViewport().SetInputAsHandled();}}
    public override void _Process(double delta)
    {
        ObserveConfirmedRecord();
        if(!IsOpen)return;var p=current?.Invoke();
        if(p is null||lastIssued is{} r&&(r.MapEpoch!=p.MapEpoch||r.WorldRevision!=p.Revision||r.ClientMapId!=p.ClientMapId)||
            pending is not null&&clock.GetElapsedTime(issuedAt,clock.GetTimestamp()).TotalSeconds>=30||
            scope is not null&&clock.GetElapsedTime(capabilityAt,clock.GetTimestamp()).TotalSeconds>=30)
        {Invalidate();status?.Invoke("NEW 1201：范围变化或能力过期，请重新点击原NPC");}
    }
    public void Activate(NewConfiguredEntityState target,NewConfiguredWorldPosition p)
    {
        Invalidate();if(send is null||!target.Alive||!target.Entity.IsNpc)return;
        var e=target.Entity;sourceRecord=e.SourceRecordSha256;var request=new NewConfiguredQuest1201Request(1,Next(),p.MapEpoch,p.Revision,p.ClientMapId,e.EntityId,e.SourceId,e.PrototypeId,target.Generation,NewConfiguredQuest1201Protocol.PolicySha256,1201);
        Issue(NewConfiguredQuest1201Protocol.Inspect,request);status?.Invoke("NEW 1201：服务端核验当前NPC及1.5m范围；未接取/发奖");
    }
    public void Receive(NewConfiguredQuest1201Result value)
    {
        if(pending is not{} issued||value.RequestId!=issued.RequestId)return;
        var p=current?.Invoke();
        if(p is null||p.MapEpoch!=issued.MapEpoch||p.Revision!=issued.WorldRevision||p.ClientMapId!=issued.ClientMapId){Invalidate();return;}
        if(value.Version!=1||value.Mode!=NewConfiguredQuest1201Protocol.Mode||value.PolicySha256!=NewConfiguredQuest1201Protocol.PolicySha256||value.QuestId!=1201)throw Bad("result_profile");
        if(clock.GetElapsedTime(issuedAt,clock.GetTimestamp()).TotalSeconds>=30){Invalidate();return;}
        ushort issuedOpcode=pendingOpcode;pending=null;
        if(value.Status is not("Snapshot" or "PageIssued" or "Committed" or "Replayed"))
        {Invalidate();status?.Invoke(value.Status=="CommitOutcomeUnknown"?"NEW 1201 提交结果未确认，可能已落盘；重新读取服务器状态，不自动重试。":"NEW 1201未获准："+value.Code+"（需重新打开；不得视为奖励到账）");return;}
        if(issuedOpcode==NewConfiguredQuest1201Protocol.Inspect&&value.Status!="Snapshot"||issuedOpcode==NewConfiguredQuest1201Protocol.BeginTalk&&value.Status!="PageIssued"||issuedOpcode is NewConfiguredQuest1201Protocol.Execute or NewConfiguredQuest1201Protocol.Acknowledge&&value.Status is not("Committed" or "Replayed"))throw Bad("response_opcode_correlation");
        var s=value.Scope??throw Bad("missing_scope");
        if(s.CharacterId.Length!=32||s.ConnectionGeneration<1||s.ClientMapId!=issued.ClientMapId||s.MapEpoch!=issued.MapEpoch||s.WorldRevision!=issued.WorldRevision||s.EntityId!=issued.EntityId||s.SourceSpawnId!=issued.SourceSpawnId||s.PrototypeId!=issued.PrototypeId||s.Generation!=issued.Generation||s.SourceRecordSha256!=sourceRecord||s.QuestRevision<0||s.CheckpointSha256.Length!=64)throw Bad("result_target");
        if(scope is{} prior&&(s.CharacterId!=prior.CharacterId||s.ConnectionGeneration!=prior.ConnectionGeneration))throw Bad("result_connection");
        if(value.Status=="PageIssued")
        {
            if(scope is null||s!=scope||issued.Action!="BeginTalk"||value.Snapshot is not null||value.Page is not{} page)throw Bad("page_correlation");
            var envelope=new NewQuest1201TalkEnvelope(value.RequestId,s.CharacterId,ViewScope(s),true,new(page.DeliveryId,1201,value.PolicySha256,page.SourceGroupId,page.SourceDialogueId,page.PageIndex,page.PageCount,page.SourceText,page.SourceTextSha256,page.CompletionNonce,page.ExpiresAtUtc));
            try { if(!dialogue.Show(envelope,ViewScope(s))){Invalidate();throw Bad("page_rejected");} task.ConfirmRead(issued.Capability); }
            catch(NewQuest1201PresentationException){LocalPresentationUnavailable();}return;
        }
        var snap=value.Snapshot??throw Bad("missing_snapshot");
        if(value.Page is not null||!Enum.TryParse<NewQuest1201ViewPhase>(snap.Phase,out var phase)||!Enum.IsDefined(phase)||snap.ConditionProgress is <0 or >1||snap.Experience<0)throw Bad("snapshot_shape");
        if(value.Status is "Committed" or "Replayed")
        {
            if(issued.ExpectedQuestRevision<0||s.QuestRevision!=issued.ExpectedQuestRevision+1||snap.Receipt is not{PersistenceAcknowledged:true})throw Bad("commit_fence");
            string expected=issued.Action==""?"Talk":issued.Action;if(snap.Receipt.Action!=expected)throw Bad("receipt_action");
        }
        scope=s;snapshot=snap;capabilityAt=clock.GetTimestamp();
        suppress=true;try{dialogue.Close();}finally{suppress=false;}
        NewQuest1201ViewCapability? accept=null,submit=null,beginTalk=null;
        if(snap.Capability is{} cap)
        {
            if(cap.Action is not("Accept" or "Submit" or "BeginTalk")||cap.ExpiresAfterSeconds is <1 or >30||cap.OpaqueToken.Length!=64||cap.OpaqueToken.Any(c=>!char.IsAsciiHexDigit(c)))throw Bad("capability_shape");
            if(cap.Action=="Accept")accept=new(NewQuest1201ViewAction.Accept,cap.OpaqueToken,ViewScope(s),cap.ExpiresAfterSeconds,value.PolicySha256);
            if(cap.Action=="Submit")submit=new(NewQuest1201ViewAction.Submit,cap.OpaqueToken,ViewScope(s),cap.ExpiresAfterSeconds,value.PolicySha256);
            if(cap.Action=="BeginTalk")beginTalk=new(NewQuest1201ViewAction.BeginTalk,cap.OpaqueToken,ViewScope(s),cap.ExpiresAfterSeconds,value.PolicySha256);
        }
        NewQuest1201ViewReceipt? receipt=snap.Receipt is{} rec?new(rec.PersistenceAcknowledged,rec.QuestRevision,rec.CheckpointSha256,rec.ReceiptSha256,Enum.Parse<NewQuest1201ViewAction>(rec.Action),rec.ExperienceDelta,rec.ExperienceAfter):null;
        try
        {
        task.Show(new(NewQuest1201ViewMode.NewExecutionCandidate,value.PolicySha256,NewConfiguredQuest1201Protocol.QuestRowSha256,ViewScope(s),true,phase,snap.ConditionProgress,snap.Experience,accept is not null,submit is not null,"服务器未授予接取能力","服务器未授予提交能力",accept,submit,receipt,beginTalk is not null,beginTalk),Execute);
        if(!task.IsOpen)return;
        if(issuedOpcode==NewConfiguredQuest1201Protocol.Execute&&issued.Action is "Accept" or "Submit")
            task.ConfirmOutcome(issued.Capability,Enum.Parse<NewQuest1201ViewAction>(issued.Action));
        else if(issuedOpcode==NewConfiguredQuest1201Protocol.Acknowledge)task.ConfirmAcknowledgement(issued);
        if(!task.IsOpen)return;
        }
        catch(NewQuest1201PresentationException){LocalPresentationUnavailable();return;}
        ObserveConfirmedRecord();
        if(recordSourceOwner is null){recordedMap=(s.ClientMapId,s.MapEpoch);recordSourceOwner=s.CharacterId+":"+s.ConnectionGeneration+":"+s.MapEpoch;}
        RecordConfirmed?.Invoke(new(1201,s.CharacterId+":"+s.ConnectionGeneration+":"+s.MapEpoch,"QuestRevision/Checkpoint",s.QuestRevision,s.CheckpointSha256,snap.Phase,snap.ConditionProgress,1,NewQuest1201ViewSource.Name,"1201独立任务检查点；不从翻页或关闭推算完成。"));
        status?.Invoke($"NEW 1201 · 服务端状态 {snap.Phase} · 该1201任务凭证记载经验 {snap.Experience}（仅此隔离profile）");
    }
    private void LocalPresentationUnavailable()
    {
        // Retire this interaction and capability, but do not disconnect/clear the healthy world.
        // Only the typed local-render exception reaches here. Invalid server DTOs still escape.
        Invalidate();status?.Invoke("任务界面资源不可用，已关闭本次交互；修复客户端资源后重新点击NPC。未确认任务进度或奖励。");
    }
    private void Execute(NewQuest1201ViewIntent intent)
    {
        if(!task.IsOpen||!ScopeCurrent()||scope is null||snapshot?.Capability is not{} cap||pending is not null||intent.QuestId!=1201||intent.PolicySha256!=NewConfiguredQuest1201Protocol.PolicySha256||intent.Scope!=ViewScope(scope)||intent.OpaqueCapabilityToken!=cap.OpaqueToken||intent.Action.ToString()!=cap.Action)return;
        if(intent.Action==NewQuest1201ViewAction.BeginTalk){BeginTalk();return;}
        var r=Request(cap.Action,cap.OpaqueToken);snapshot=snapshot with{Capability=null};Issue(NewConfiguredQuest1201Protocol.Execute,r);
    }
    private void BeginTalk()
    {
        if(!task.IsOpen||!ScopeCurrent()||scope is null||snapshot is not{Phase:"Active",Capability:{Action:"BeginTalk"} cap}||pending is not null)return;
        capabilityAt=clock.GetTimestamp();var r=Request("BeginTalk",cap.OpaqueToken);snapshot=snapshot with{Capability=null};
        suppress=true;try{task.Close();}finally{suppress=false;}
        dialogue.ExpectPage(new(r.RequestId,scope.CharacterId,ViewScope(scope),NewQuest1201ViewMode.NewExecutionCandidate,true,true),Acknowledge,_=>{if(!suppress)Invalidate();});
        Issue(NewConfiguredQuest1201Protocol.BeginTalk,r);
    }
    private void Acknowledge(NewQuest1201TalkAckIntent ack)
    {
        if(!ScopeCurrent()||scope is null||pending is not null)return;
        var r=Request() with{DeliveryId=ack.DeliveryId,PageIndex=ack.PageIndex,CompletionNonce=ack.CompletionNonce};
        // The original dialogue owns/consumes the nonce. Track only this exact request's outcome.
        if(!task.TrackAcknowledgement(r)){Invalidate();status?.Invoke("上次操作结果未确认；不重复发送对白确认，请显式核对。");return;}
        Issue(NewConfiguredQuest1201Protocol.Acknowledge,r);
    }
    private bool ScopeCurrent()
    {
        var p=current?.Invoke();if(scope is null||p is null||scope.MapEpoch!=p.MapEpoch||scope.WorldRevision!=p.Revision||scope.ClientMapId!=p.ClientMapId||clock.GetElapsedTime(capabilityAt,clock.GetTimestamp()).TotalSeconds>=30){Invalidate();return false;}return true;
    }
    private NewConfiguredQuest1201Request Request(string action="",string cap="")
    {var s=scope??throw Bad("no_scope");return new(1,Next(),s.MapEpoch,s.WorldRevision,s.ClientMapId,s.EntityId,s.SourceSpawnId,s.PrototypeId,s.Generation,NewConfiguredQuest1201Protocol.PolicySha256,1201,s.QuestRevision,s.CheckpointSha256,action,cap);}
    private void Issue(ushort opcode,NewConfiguredQuest1201Request request)
    {pendingOpcode=opcode;pending=lastIssued=request;issuedAt=clock.GetTimestamp();_=Send(opcode,request);}
    private async Task Send(ushort opcode,NewConfiguredQuest1201Request request)
    {try{if(send is not null)await send(opcode,request);}catch(Exception e)when(NewConfiguredWorldClientInputs.IsRecoverable(e)){if(pending?.RequestId==request.RequestId&&lastIssued?.RequestId==request.RequestId){Invalidate(false);status?.Invoke("NEW1201发送失败；结果未确认："+e.Message);}}}
    public void ResetSession()
    {
        RetireConfirmedRecord();Invalidate(false);suppress=true;try{task.ResetSession();dialogue.ResetSession();}finally{suppress=false;}
    }
    public void Invalidate(bool notifyServer=true)
    {
        var old=lastIssued;pending=null;lastIssued=null;scope=null;snapshot=null;
        suppress=true;try{task?.Close();dialogue?.Close();}finally{suppress=false;}
        if(notifyServer&&old is not null&&send is not null)
        {var cancel=old with{RequestId=Next(),ExpectedQuestRevision=-1,ExpectedCheckpoint="",Action="",Capability="",DeliveryId="",PageIndex=0,CompletionNonce="",CancelThroughRequestId=old.RequestId};_=Send(NewConfiguredQuest1201Protocol.Cancel,cancel);}
    }
    public override void _ExitTree(){RetireConfirmedRecord();Invalidate(false);}
    private long Next()=>checked(++sequence);
    private static NewQuest1201ViewScope ViewScope(NewConfiguredQuest1201Scope s)=>new(s.ConnectionGeneration,(int)s.ClientMapId,s.MapEpoch,s.EntityId,s.SourceSpawnId,s.PrototypeId,s.Generation,s.SourceRecordSha256,s.QuestRevision,s.CheckpointSha256);
    private static InvalidDataException Bad(string code)=>new("quest1201_client_"+code);
}

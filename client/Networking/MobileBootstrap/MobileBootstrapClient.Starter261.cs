using Jianxia2.Shared;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Client.Networking.OrdinaryObjects;

namespace Jianxia2.Client.Networking.MobileBootstrap;

public enum MobileStarter261LoadState { Unknown,Loading,Ready,Error }
public sealed record MobileStarter261Snapshot(MobileStarter261LoadState State,StarterStoryReply? Reply,
    ushort? PendingOpcode,string Error);

public sealed partial class MobileBootstrapClient
{
    public bool EnableStarter261 { get; }
    private bool _starter261Accepted,_starter261Sending;
    private string? _starter261Pending;
    private ushort? _starter261Opcode;
    private StarterStoryReply? _starter261Reply;
    private MobileStarter261LoadState _starter261State;
    private New_OrdinaryObject? _starter261Npc;
    private string _starter261Error="";
    private CancellationTokenSource _starter261Cancellation=new();
    private New_OrdinaryObject? CurrentStarter261Npc => CanMutateLivingHero && EnableStarter261 && _starter261Accepted &&
        EnableManualLevelUp && _manualLevelUpAccepted && (EnableSourceWorld?FixedTaskAdapterAccepted:EnableEquipmentCrossMap) && WorldOwnerCurrent &&
        Connection.Connected && Phase==MobileBootstrapPhase.InMap && (EnableSourceWorld||EnteredMap?.InstanceGuid.MapId==25) &&
        OrdinaryScope is { Registry.Active:true } scope ? (TaskFlowVersion==0?scope.Registry.FindController(ObjGuid.Create(24849,10)):SelectedTaskFlowNpc) : null;
    public bool CanUseStarter261 => CurrentStarter261Npc is { Alive:true } npc && !npc.Snapshot().Body.Unit.IsDead;
    public MobileStarter261Snapshot Starter261
    {
        get { TickStarter261();return new(_starter261State,_starter261Reply,_starter261Opcode,_starter261Error); }
    }
    public bool TryRequestStarter261State()=>SubmitStarter261(StarterStoryOp.StateRequest,TaskFlowVersion==0?new EmptyRequest():TaskFlowRequest());
    public bool TryOpenStarter261()
    { TickStarter261();return _starter261Reply?.State is {} state &&
        SubmitStarter261(StarterStoryOp.Open,TaskFlowVersion==0?new StarterStoryOpenRequest{NpcKey="yesou",ExpectedRevision=state.Revision}:TaskFlowRequest() with{ExpectedRevision=state.Revision}); }
    public bool TryAcceptStarter261()=>SubmitStarter261Task(StarterStoryOp.Accept);
    public bool TryFinishStarter261()=>SubmitStarter261Task(StarterStoryOp.Finish);
    private bool SubmitStarter261Task(ushort opcode)
    {
        TickStarter261();if(_starter261Reply?.Menu is not {} menu)return false;
        var task=TaskFlowVersion==0?menu.Tasks.SingleOrDefault(t=>t.TaskId==261):menu.Tasks.FirstOrDefault(t=>opcode==StarterStoryOp.Accept?t.CanAccept:t.CanFinish);
        if(task is null || (opcode==StarterStoryOp.Accept?!task.CanAccept:!task.CanFinish))return false;
        return SubmitStarter261(opcode,TaskFlowVersion==0?new StarterStoryTaskRequest{TaskId=261,Session=menu.Session,ExpectedRevision=menu.Revision}:TaskFlowRequest() with{TaskId=task.TaskId,Session=menu.Session,ExpectedRevision=menu.Revision});
    }
    public bool TryCloseStarter261()
    { TickStarter261();return _starter261Reply?.Menu is {} menu &&
        SubmitStarter261(StarterStoryOp.Close,TaskFlowVersion==0?new StarterStoryCloseRequest{Session=menu.Session}:TaskFlowRequest() with{Session=menu.Session}); }
    private bool SubmitStarter261(ushort opcode,Versioned request)
    {
        TickStarter261();if(!CanUseStarter261||_starter261Pending is not null||
            !MobileStarter261SessionLifetime.HasRequiredSnapshot(opcode,_starter261Reply))return false;
        _starter261Sending=true;
        try
        {
            _starter261Npc=CurrentStarter261Npc;
            _starter261Pending=SendControl(opcode,request);_starter261Opcode=opcode;
            _starter261State=MobileStarter261LoadState.Loading;_starter261Error="";return true;
        }
        finally { _starter261Sending=false; }
    }
    private bool AdmitStarter261Control(ushort opcode,Versioned value)=>_starter261Sending && CanUseStarter261 && (TaskFlowVersion!=0?AdmitTaskFlowControl(opcode,value):(opcode switch
    {
        StarterStoryOp.StateRequest=>value is EmptyRequest,
        StarterStoryOp.Open=>value is StarterStoryOpenRequest{NpcKey:"yesou",ExpectedRevision:>0},
        StarterStoryOp.Accept or StarterStoryOp.Finish=>value is StarterStoryTaskRequest{TaskId:261,Session.Length:>0,ExpectedRevision:>0},
        StarterStoryOp.Close=>value is StarterStoryCloseRequest{Session.Length:>0},
        _=>false
    }));
    private static bool IsStarter261Request(ushort opcode)=>opcode is StarterStoryOp.StateRequest or StarterStoryOp.Open or
        StarterStoryOp.Accept or StarterStoryOp.Finish or StarterStoryOp.Close or StarterStoryOp.Equip or StarterStoryOp.Unequip;
    private Versioned PrepareStarter261Authentication(ushort opcode,Versioned value)
    {
        if(opcode is Op.AuthLogin or Op.AuthRegister && value is AuthRequest auth)
        { if(auth.Starter261&&!EnableStarter261)throw new InvalidOperationException("mobile_starter261_not_enabled");
          _starter261Accepted=false;_taskFlowIdentity=null;return auth with{Starter261=EnableStarter261,TaskFlowVersion=TaskFlowVersion}; }
        if(opcode==Op.AuthResume && value is ResumeRequest resume)
        { if(resume.Starter261&&!EnableStarter261)throw new InvalidOperationException("mobile_starter261_not_enabled");
          _starter261Accepted=false;_taskFlowIdentity=null;return resume with{Starter261=EnableStarter261,TaskFlowVersion=TaskFlowVersion}; }
        return value;
    }
    private void ReceiveStarter261(StarterStoryReply reply)
    {
        if(!EnableSourceWorld)ValidateTaskFlowReply(reply); // Preserve strict legacy preflight ordering.
        if(!EnableStarter261||!_starter261Accepted)throw new InvalidDataException("mobile_starter261_capability");
        if(_starter261Pending!=reply.RequestId)return;
        if(_starter261Opcode!=reply.RequestOpcode||!IsStarter261Request(reply.RequestOpcode))
            throw new InvalidDataException("mobile_starter261_correlation");
        TickStarter261();if(_starter261Pending!=reply.RequestId)return;
        if(EnableSourceWorld)ValidateTaskFlowReply(reply);
        if(reply.State is {} state && (state.CharacterId!=_selectingCharacter||state.Generation<1||state.Revision<1||
            !ValidTaskFlowTasks(state.Tasks)))
            throw new InvalidDataException("mobile_starter261_state_owner");
        if(reply.State is {} itemState)ValidateTaskItemState(itemState);
        if(reply.Menu is {} menu && (reply.State is not {} owner||menu.CharacterId!=owner.CharacterId||
            menu.Generation!=owner.Generation||
            (EnableSourceWorld?menu.Target!=_fixedTaskTarget||menu.SourceSpawnId!=0||menu.SourceEntryId!=0||menu.NpcKey!=_taskFlowNpcKey:
             TaskFlowVersion==0?menu.NpcKey!="yesou"||menu.SourceSpawnId!=24849:
             !_taskFlowNpcRoles.Any(r=>r.Key==menu.NpcKey&&r.Key==_taskFlowNpcKey&&r.SourceSpawnId==menu.SourceSpawnId&&r.EntryId==menu.SourceEntryId))||menu.Revision<1||
            string.IsNullOrEmpty(menu.Session)||!ValidTaskFlowTasks(menu.Tasks)))
            throw new InvalidDataException("mobile_starter261_menu_owner");
        if(reply.InventoryContext is {} inventory&&(TaskFlowVersion==0||!_taskEquipmentEnabled||reply.State is not{} inventoryState||
            inventory.CharacterId!=inventoryState.CharacterId||inventory.Generation!=inventoryState.Generation||reply.Menu is not{} inventoryMenu||inventory.Revision!=inventoryMenu.Revision||inventory.Revision>inventoryState.Revision||string.IsNullOrEmpty(inventory.Session))||reply.Accepted&&reply.RequestOpcode!=StarterStoryOp.Close&&reply.State is null)
            throw new InvalidDataException("mobile_starter261_unsupported_reply");
        // Commit the cash overlay only after all owner/menu/inventory preflight succeeds.
        if(TaskFlowVersion!=0&&reply.State is{} cashState&&Presentation.Hero is{} cashHero)
        { _taskCashHero=cashHero;_taskCurrentCash=cashState.Cash;_taskLastItemState=cashState with{
            TaskCashReceipts=Array.AsReadOnly(cashState.TaskCashReceipts!.ToArray()),
            TaskEquipmentReceipts=Array.AsReadOnly(cashState.TaskEquipmentReceipts!.ToArray()),
            TaskItemReceipts=Array.AsReadOnly(cashState.TaskItemReceipts!.ToArray())}; }
        _starter261Pending=null;_starter261Opcode=null;_starter261Reply=reply;
        _starter261State=reply.Accepted?MobileStarter261LoadState.Ready:MobileStarter261LoadState.Error;
        _starter261Error=reply.Accepted?"":reply.Code;
    }
    private void TickStarter261()
    {
        if(_starter261Npc is not null && (!CanUseStarter261||!ReferenceEquals(_starter261Npc,CurrentStarter261Npc)||
            MobileStarter261SessionLifetime.ShouldRetire(_starter261Reply,EnableSourceWorld,
                _starter261Pending is not null,_unixMilliseconds())))
        {RetireStarter261();RetireFixedTaskSelection();}
    }
    private void RetireStarter261()
    {
        if(_starter261Pending is {} id){_pending.Remove(id);_controlDeadline.Complete(id);}
        _starter261Cancellation.Cancel();_starter261Cancellation.Dispose();_starter261Cancellation=new();
        _starter261Pending=null;_starter261Opcode=null;_starter261Reply=null;_starter261Npc=null;
        _starter261State=MobileStarter261LoadState.Unknown;_starter261Error="";
    }
}

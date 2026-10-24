using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
namespace Jianxia2.Client.Networking.MobileBootstrap;
public sealed partial class MobileBootstrapClient
{
    public int TaskFlowVersion {get;}
    public int AcceptedTaskFlowVersion=>_starter261Accepted&&_taskFlowIdentity is{Length:64}?TaskFlowVersion:0;
    private string? _taskFlowIdentity;
    private IReadOnlyList<MobileTaskNpcRole> _taskFlowNpcRoles=Array.Empty<MobileTaskNpcRole>();
    private string _taskFlowNpcKey="";
    private New_OrdinaryObject? _taskFlowSelection;
    public IReadOnlyList<MobileTaskNpcRole> TaskFlowNpcRoles=>_taskFlowNpcRoles;
    public bool CanChooseTaskFlowNpc=>AcceptedTaskFlowVersion==MobileTaskFlowContract.Version&&CanMutateLivingHero&&
        WorldOwnerCurrent&&Connection.Connected&&Phase==MobileBootstrapPhase.InMap&&OrdinaryScope is {Registry.Active:true};
    public bool IsTaskFlowNpc(New_OrdinaryObject target)=>EnableSourceWorld?IsFixedTaskNpc(target):CanChooseTaskFlowNpc&&target.Alive&&!target.Snapshot().Body.Unit.IsDead&&
        _taskFlowNpcRoles.Any(r=>r.MapId==EnteredMap?.InstanceGuid.MapId&&target.Guid==ObjGuid.Create(r.SourceSpawnId,10)&&
            target.Snapshot().Body.Unit.CharPrototypeId==r.EntryId&&target.Snapshot().Body.Locatable.ModelId==r.ModelId)&&
        ReferenceEquals(OrdinaryScope!.Registry.FindController(target.Guid),target);
    public bool IsSelectedTaskFlowNpc(New_OrdinaryObject target)=>IsTaskFlowNpc(target)&&ReferenceEquals(CurrentStarter261Npc,target);
    public bool TrySelectTaskFlowNpc(New_OrdinaryObject target)
    {
        if(EnableSourceWorld)return TrySelectFixedTaskNpc(target);
        if(!IsTaskFlowNpc(target))return false;
        var role=_taskFlowNpcRoles.Single(r=>target.Guid==ObjGuid.Create(r.SourceSpawnId,10));
        if(_taskFlowNpcKey!=role.Key||!ReferenceEquals(_taskFlowSelection,target))RetireStarter261();
        _taskFlowNpcKey=role.Key;_taskFlowSelection=target;return true;
    }
    private New_OrdinaryObject? SelectedTaskFlowNpc
    {
        get {
            if(EnableSourceWorld)return CurrentFixedTaskNpc;
            if(!CanChooseTaskFlowNpc)return null;
            var role=_taskFlowNpcRoles.SingleOrDefault(r=>r.Key==_taskFlowNpcKey&&r.MapId==EnteredMap?.InstanceGuid.MapId);
            if(role is null)return null;
            var current=OrdinaryScope!.Registry.FindController(ObjGuid.Create(role.SourceSpawnId,10));
            if(current is null||!IsTaskFlowNpc(current)||_taskFlowSelection is not null&&!ReferenceEquals(current,_taskFlowSelection))return null;
            return current;
        }
    }
    private bool _taskEquipmentEnabled;
    private IReadOnlyList<MobileTaskCashCapability> _taskCashCapabilities=Array.Empty<MobileTaskCashCapability>();
    private MobileHeroPresentation? _taskCashHero;
    private StarterStoryState? _taskLastItemState;
    private long? _taskCurrentCash;
    public bool TaskEquipmentEnabled=>AcceptedTaskFlowVersion==MobileTaskFlowContract.Version&&_taskEquipmentEnabled;
    private string? _taskItemPolicy;
    private IReadOnlyList<SourceItemGrantCapability> _taskItemCapabilities=Array.Empty<SourceItemGrantCapability>();
    private IReadOnlyList<SourceItemTaskGrantBinding> _taskItemBindings=Array.Empty<SourceItemTaskGrantBinding>();
    public IReadOnlyList<SourceItemGrantCapability> TaskItemCapabilities=>AcceptedTaskFlowVersion==MobileTaskFlowContract.Version?_taskItemCapabilities:Array.Empty<SourceItemGrantCapability>();
    private MobileTaskFlowExperienceDomain? _taskFlowDomain;
    public MobileTaskFlowExperienceDomain? TaskFlowDomain=>AcceptedTaskFlowVersion==MobileTaskFlowContract.Version?_taskFlowDomain:null;
    private readonly record struct TaskFlowAuthenticationDecision(string? Identity,MobileTaskFlowExperienceDomain? Domain,IReadOnlyList<MobileTaskNpcRole>? NpcRoles,string? ItemPolicy,IReadOnlyList<SourceItemGrantCapability>? ItemCapabilities,IReadOnlyList<SourceItemTaskGrantBinding>? ItemBindings,bool EquipmentEnabled,IReadOnlyList<MobileTaskCashCapability>? CashCapabilities,SourceFixedTaskAdapterCapability? FixedTasks);
    private TaskFlowAuthenticationDecision PreflightTaskFlowAuthentication(AuthResult auth)
    {
        var fixedTasks=PreflightFixedTaskAuthentication(auth);
        if(auth.TaskFlowVersionAccepted!=TaskFlowVersion||
            (TaskFlowVersion==0?(auth.TaskFlowCatalogIdentity is not null||auth.TaskFlowExperienceDomain is not null||auth.TaskFlowNpcRoles is not null):
             auth.TaskFlowCatalogIdentity is not{Length:64} identity||!identity.All(char.IsAsciiHexDigit)||auth.TaskFlowExperienceDomain is not{ValidShape:true}))
            throw new InvalidDataException("mobile_task_flow_authentication");
        if(fixedTasks is not null&&auth.TaskFlowNpcRoles is {Count:>0})throw new InvalidDataException("fixed_task_client_legacy_roles");
        if(TaskFlowVersion!=0&&fixedTasks is null&&(auth.TaskFlowNpcRoles is not{Count:>0 and <=32} roles||roles.Any(x=>x is null||!x.ValidShape)||
            roles.Select(x=>x.Key).Distinct().Count()!=roles.Count||roles.Select(x=>x.SourceSpawnId).Distinct().Count()!=roles.Count))
            throw new InvalidDataException("mobile_task_flow_npc_authentication");
        if(TaskFlowVersion==0?(auth.TaskItemPolicyIdentity is not null||auth.TaskItemCapabilities is not null||auth.TaskItemBindings is not null):
            !SourceItemGrantContract.AreCapabilitiesValid(auth.TaskItemCapabilities,auth.TaskItemPolicyIdentity??"")||auth.TaskItemBindings is null||auth.TaskItemBindings.Count>64||
            auth.TaskItemBindings.Any(b=>!SourceItemGrantContract.IsTaskBindingValid(b,auth.TaskItemCapabilities!))||auth.TaskItemBindings.Select(b=>(b.TaskId,b.ActionSourceId)).Distinct().Count()!=auth.TaskItemBindings.Count||
            !auth.TaskItemCapabilities!.Select(c=>c.DefinitionIdentity).ToHashSet().SetEquals(auth.TaskItemBindings.Select(b=>b.DefinitionIdentity)))
            throw new InvalidDataException("mobile_task_item_authentication");
        if(TaskFlowVersion==0?auth.TaskEquipmentEnabled||auth.TaskCashCapabilities is not null:!MobileTaskCashContract.CapabilitiesValid(auth.TaskCashCapabilities)||!MobileTaskCashContract.IsPossibleBalance(auth.TaskCashCapabilities,0))
            throw new InvalidDataException("mobile_task_cash_authentication");
        return new(auth.TaskFlowCatalogIdentity,auth.TaskFlowExperienceDomain,auth.TaskFlowNpcRoles,auth.TaskItemPolicyIdentity,auth.TaskItemCapabilities,auth.TaskItemBindings,auth.TaskEquipmentEnabled,auth.TaskCashCapabilities,fixedTasks);
    }
    private void CommitTaskFlowAuthentication(TaskFlowAuthenticationDecision decision)
    { RetireFixedTaskSelection();_fixedTaskCapability=decision.FixedTasks;_taskCashHero=null;_taskLastItemState=null;_taskCurrentCash=null;_taskEquipmentEnabled=decision.EquipmentEnabled;_taskCashCapabilities=Array.AsReadOnly((decision.CashCapabilities??Array.Empty<MobileTaskCashCapability>()).ToArray());_taskFlowIdentity=decision.Identity;_taskFlowDomain=decision.Domain;_taskFlowNpcRoles=Array.AsReadOnly((decision.NpcRoles??Array.Empty<MobileTaskNpcRole>()).ToArray());_taskFlowNpcKey=_taskFlowNpcRoles.FirstOrDefault()?.Key??"";_taskFlowSelection=null;_taskItemPolicy=decision.ItemPolicy;_taskItemCapabilities=Array.AsReadOnly((decision.ItemCapabilities??Array.Empty<SourceItemGrantCapability>()).ToArray());_taskItemBindings=Array.AsReadOnly((decision.ItemBindings??Array.Empty<SourceItemTaskGrantBinding>()).ToArray()); }
    private MobileTaskFlowRequest TaskFlowRequest()=>new(){TaskFlowVersion=TaskFlowVersion,CatalogIdentity=_taskFlowIdentity??"",NpcKey=_taskFlowNpcKey,Target=EnableSourceWorld?SelectedFixedTaskTarget:null};
    private bool ValidTaskFlowTasks(IReadOnlyList<StarterStoryTaskState>? tasks)=>tasks is not null&&
        (TaskFlowVersion==0?tasks.Count==1&&tasks[0].TaskId==261:
            tasks.Count is >0 and <=MobileTaskFlowContract.MaximumTasks&&tasks.All(t=>t is not null&&t.TaskId>0&&(!EnableSourceWorld||t.TaskId is >=261 and <=263))&&tasks.Select(t=>t.TaskId).Distinct().Count()==tasks.Count);
    private void ValidateTaskFlowReply(StarterStoryReply reply)
    {
        ValidateFixedTaskReply(reply);
        if(reply.TaskFlowVersion!=TaskFlowVersion||(TaskFlowVersion==0?reply.TaskFlowCatalogIdentity is not null:reply.TaskFlowCatalogIdentity!=_taskFlowIdentity))
            throw new InvalidDataException("mobile_task_flow_reply_identity");
    }
    private void ValidateTaskItemState(StarterStoryState state)
    {
        if(TaskFlowVersion==0){if(state.TaskItemReceipts is not null||state.TaskCashReceipts is not null||state.TaskEquipmentReceipts is not null)throw new InvalidDataException("mobile_task_item_unnegotiated");return;}
        if(state.Items is null||state.Items.Any(i=>i is null)||!SourceItemGrantContract.IsInventoryStateValid(_taskItemCapabilities,_taskItemBindings,state.TaskItemReceipts,
            state.Items.Select(i=>new SourceItemGrantBagEntry(i.InstanceId,i.Generation,i.Genre,i.Detail,i.Particular,i.Name,i.Quantity,i.BagCell,i.EquipmentSlot,i.Weight,i.RequiredLevel,i.SourceCatalogSha256)).ToArray(),state.TaskEquipmentReceipts,
            _taskItemPolicy??"",state.CharacterId,state.Generation,state.Revision)||state.FreeCells!=64-state.Items.Count(i=>i.BagCell>=0)||state.CurrentWeight!=state.Items.Sum(i=>(long)i.Weight*i.Quantity)||state.MaximumWeight!=1000||
            state.SourceCatalogSha256!=_taskFlowIdentity||_taskFlowDomain?.Contains(state.Experience)!=true||!MobileTaskCashContract.Validate(_taskCashCapabilities,state.TaskCashReceipts,state.Tasks.Select(t=>new MobileTaskCashTaskState(t.TaskId,t.Accepted,t.Completed)).ToArray(),state.CharacterId,state.Generation,state.Revision,state.Cash)||state.InventoryVersion!=1||
            state.TaskEquipmentReceipts is null||!_taskEquipmentEnabled&&state.TaskEquipmentReceipts.Count!=0||state.TaskEquipmentReceipts.Any(e=>e.CatalogIdentity!=_taskFlowIdentity)||
            state.TaskItemReceipts!.Any(r=>state.Tasks.SingleOrDefault(t=>t.TaskId==r.TaskId) is not{Completed:true}))
            throw new InvalidDataException("mobile_task_source_item_state");
        if(Presentation.Hero is {} hero)
        {
            if(!ReferenceEquals(_taskCashHero,hero)&&hero.Cash!=state.Cash)throw new InvalidDataException("mobile_task_creation_cash_mismatch");
            if(ReferenceEquals(_taskCashHero,hero)&&_taskLastItemState is{} prior&&
                (state.Generation!=prior.Generation||state.Revision<prior.Revision||state.Cash<prior.Cash||
                 !ReceiptPrefix(prior.TaskCashReceipts!,state.TaskCashReceipts!)||
                 !ReceiptPrefix(prior.TaskEquipmentReceipts!,state.TaskEquipmentReceipts!)||
                 !ReceiptPrefix(prior.TaskItemReceipts!,state.TaskItemReceipts!)))throw new InvalidDataException("mobile_task_history_regression");
        }
    }
    private static bool ReceiptPrefix<T>(IReadOnlyList<T> before,IReadOnlyList<T> after)=>after.Count>=before.Count&&before.SequenceEqual(after.Take(before.Count));
    private bool AdmitTaskFlowControl(ushort opcode,Versioned value)=>value is MobileTaskEquipmentRequest e ?
        TaskTargetAdmitted(e.Target)&&_taskEquipmentEnabled&&(opcode is StarterStoryOp.Equip or StarterStoryOp.Unequip)&&e.TaskFlowVersion==TaskFlowVersion&&e.CatalogIdentity==_taskFlowIdentity&&e.NpcKey==_taskFlowNpcKey&&e.MenuSession.Length>0&&e.Session.Length>0&&e.ExpectedRevision>0&&e.InstanceId>=10&&e.ItemGeneration>0 : value is MobileTaskFlowRequest r&&
        TaskTargetAdmitted(r.Target)&&r.TaskFlowVersion==TaskFlowVersion&&r.CatalogIdentity==_taskFlowIdentity&&(opcode switch{
            StarterStoryOp.StateRequest=>TaskNpcKeyAdmitted(r.NpcKey),
            StarterStoryOp.Open=>r.NpcKey==_taskFlowNpcKey&&TaskNpcKeyAdmitted(r.NpcKey)&&r.ExpectedRevision>0,
            StarterStoryOp.Accept or StarterStoryOp.Finish=>r.NpcKey==_taskFlowNpcKey&&r.TaskId>0&&(!EnableSourceWorld||r.TaskId is >=261 and <=263)&&r.Session.Length>0&&r.ExpectedRevision>0,
            StarterStoryOp.Close=>r.Session.Length>0,_=>false});
    public bool TryEquipTaskItem(long instanceId,bool equip)
    {
        TickStarter261();if(!TaskEquipmentEnabled||_starter261Reply is not{State:{} state,InventoryContext:{} context,Menu:{} menu}||
            state.Items.SingleOrDefault(i=>i.InstanceId==instanceId) is not{} item||
            !_taskItemCapabilities.Any(c=>c.CanEquip&&c.DefinitionIdentity==item.SourceCatalogSha256)||
            (equip?item.BagCell<0:item.EquipmentSlot<=0))return false;
        return SubmitStarter261(equip?StarterStoryOp.Equip:StarterStoryOp.Unequip,new MobileTaskEquipmentRequest {
            TaskFlowVersion=TaskFlowVersion,CatalogIdentity=_taskFlowIdentity!,NpcKey=_taskFlowNpcKey!,MenuSession=menu.Session,Session=context.Session,ExpectedRevision=context.Revision,
            InstanceId=instanceId,ItemGeneration=item.Generation,Target=EnableSourceWorld?SelectedFixedTaskTarget:null});
    }
    public bool TryChooseTaskFlow(int taskId,bool finish)
    {
        TickStarter261();if(TaskFlowVersion==0||_starter261Reply?.Menu is not{} menu)return false;
        var task=menu.Tasks.SingleOrDefault(t=>t.TaskId==taskId);
        if(task is null||(finish?!task.CanFinish:!task.CanAccept))return false;
        return SubmitStarter261(finish?StarterStoryOp.Finish:StarterStoryOp.Accept,
            TaskFlowRequest() with{TaskId=taskId,Session=menu.Session,ExpectedRevision=menu.Revision});
    }
}

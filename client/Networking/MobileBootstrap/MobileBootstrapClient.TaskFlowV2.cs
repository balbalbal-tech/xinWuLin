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
    public bool IsTaskFlowNpc(New_OrdinaryObject target)=>CanChooseTaskFlowNpc&&target.Alive&&!target.Snapshot().Body.Unit.IsDead&&
        _taskFlowNpcRoles.Any(r=>r.MapId==EnteredMap?.InstanceGuid.MapId&&target.Guid==ObjGuid.Create(r.SourceSpawnId,10)&&
            target.Snapshot().Body.Unit.CharPrototypeId==r.EntryId&&target.Snapshot().Body.Locatable.ModelId==r.ModelId)&&
        ReferenceEquals(OrdinaryScope!.Registry.FindController(target.Guid),target);
    public bool IsSelectedTaskFlowNpc(New_OrdinaryObject target)=>IsTaskFlowNpc(target)&&ReferenceEquals(CurrentStarter261Npc,target);
    public bool TrySelectTaskFlowNpc(New_OrdinaryObject target)
    {
        if(!IsTaskFlowNpc(target))return false;
        var role=_taskFlowNpcRoles.Single(r=>target.Guid==ObjGuid.Create(r.SourceSpawnId,10));
        if(_taskFlowNpcKey!=role.Key||!ReferenceEquals(_taskFlowSelection,target))RetireStarter261();
        _taskFlowNpcKey=role.Key;_taskFlowSelection=target;return true;
    }
    private New_OrdinaryObject? SelectedTaskFlowNpc
    {
        get {
            if(!CanChooseTaskFlowNpc)return null;
            var role=_taskFlowNpcRoles.SingleOrDefault(r=>r.Key==_taskFlowNpcKey&&r.MapId==EnteredMap?.InstanceGuid.MapId);
            if(role is null)return null;
            var current=OrdinaryScope!.Registry.FindController(ObjGuid.Create(role.SourceSpawnId,10));
            if(current is null||!IsTaskFlowNpc(current)||_taskFlowSelection is not null&&!ReferenceEquals(current,_taskFlowSelection))return null;
            return current;
        }
    }
    private string? _taskItemPolicy;
    private IReadOnlyList<SourceItemGrantCapability> _taskItemCapabilities=Array.Empty<SourceItemGrantCapability>();
    private IReadOnlyList<SourceItemTaskGrantBinding> _taskItemBindings=Array.Empty<SourceItemTaskGrantBinding>();
    public IReadOnlyList<SourceItemGrantCapability> TaskItemCapabilities=>AcceptedTaskFlowVersion==MobileTaskFlowContract.Version?_taskItemCapabilities:Array.Empty<SourceItemGrantCapability>();
    private MobileTaskFlowExperienceDomain? _taskFlowDomain;
    public MobileTaskFlowExperienceDomain? TaskFlowDomain=>AcceptedTaskFlowVersion==MobileTaskFlowContract.Version?_taskFlowDomain:null;
    private readonly record struct TaskFlowAuthenticationDecision(string? Identity,MobileTaskFlowExperienceDomain? Domain,IReadOnlyList<MobileTaskNpcRole>? NpcRoles,string? ItemPolicy,IReadOnlyList<SourceItemGrantCapability>? ItemCapabilities,IReadOnlyList<SourceItemTaskGrantBinding>? ItemBindings);
    private TaskFlowAuthenticationDecision PreflightTaskFlowAuthentication(AuthResult auth)
    {
        if(auth.TaskFlowVersionAccepted!=TaskFlowVersion||
            (TaskFlowVersion==0?(auth.TaskFlowCatalogIdentity is not null||auth.TaskFlowExperienceDomain is not null||auth.TaskFlowNpcRoles is not null):
             auth.TaskFlowCatalogIdentity is not{Length:64} identity||!identity.All(char.IsAsciiHexDigit)||auth.TaskFlowExperienceDomain is not{ValidShape:true}))
            throw new InvalidDataException("mobile_task_flow_authentication");
        if(TaskFlowVersion!=0&&(auth.TaskFlowNpcRoles is not{Count:>0 and <=32} roles||roles.Any(x=>x is null||!x.ValidShape)||
            roles.Select(x=>x.Key).Distinct().Count()!=roles.Count||roles.Select(x=>x.SourceSpawnId).Distinct().Count()!=roles.Count))
            throw new InvalidDataException("mobile_task_flow_npc_authentication");
        if(TaskFlowVersion==0?(auth.TaskItemPolicyIdentity is not null||auth.TaskItemCapabilities is not null||auth.TaskItemBindings is not null):
            !SourceItemGrantContract.AreCapabilitiesValid(auth.TaskItemCapabilities,auth.TaskItemPolicyIdentity??"")||auth.TaskItemBindings is null||auth.TaskItemBindings.Count>64||
            auth.TaskItemBindings.Any(b=>!SourceItemGrantContract.IsTaskBindingValid(b,auth.TaskItemCapabilities!))||auth.TaskItemBindings.Select(b=>(b.TaskId,b.ActionSourceId)).Distinct().Count()!=auth.TaskItemBindings.Count||
            !auth.TaskItemCapabilities!.Select(c=>c.DefinitionIdentity).ToHashSet().SetEquals(auth.TaskItemBindings.Select(b=>b.DefinitionIdentity)))
            throw new InvalidDataException("mobile_task_item_authentication");
        return new(auth.TaskFlowCatalogIdentity,auth.TaskFlowExperienceDomain,auth.TaskFlowNpcRoles,auth.TaskItemPolicyIdentity,auth.TaskItemCapabilities,auth.TaskItemBindings);
    }
    private void CommitTaskFlowAuthentication(TaskFlowAuthenticationDecision decision)
    { _taskFlowIdentity=decision.Identity;_taskFlowDomain=decision.Domain;_taskFlowNpcRoles=Array.AsReadOnly((decision.NpcRoles??Array.Empty<MobileTaskNpcRole>()).ToArray());_taskFlowNpcKey=_taskFlowNpcRoles.FirstOrDefault()?.Key??"";_taskFlowSelection=null;_taskItemPolicy=decision.ItemPolicy;_taskItemCapabilities=Array.AsReadOnly((decision.ItemCapabilities??Array.Empty<SourceItemGrantCapability>()).ToArray());_taskItemBindings=Array.AsReadOnly((decision.ItemBindings??Array.Empty<SourceItemTaskGrantBinding>()).ToArray()); }
    private MobileTaskFlowRequest TaskFlowRequest()=>new(){TaskFlowVersion=TaskFlowVersion,CatalogIdentity=_taskFlowIdentity??"",NpcKey=_taskFlowNpcKey};
    private bool ValidTaskFlowTasks(IReadOnlyList<StarterStoryTaskState>? tasks)=>tasks is not null&&
        (TaskFlowVersion==0?tasks.Count==1&&tasks[0].TaskId==261:
            tasks.Count is >0 and <=MobileTaskFlowContract.MaximumTasks&&tasks.All(t=>t.TaskId>0)&&tasks.Select(t=>t.TaskId).Distinct().Count()==tasks.Count);
    private void ValidateTaskFlowReply(StarterStoryReply reply)
    {
        if(reply.TaskFlowVersion!=TaskFlowVersion||(TaskFlowVersion==0?reply.TaskFlowCatalogIdentity is not null:reply.TaskFlowCatalogIdentity!=_taskFlowIdentity))
            throw new InvalidDataException("mobile_task_flow_reply_identity");
    }
    private void ValidateTaskItemState(StarterStoryState state)
    {
        if(TaskFlowVersion==0){if(state.TaskItemReceipts is not null)throw new InvalidDataException("mobile_task_item_unnegotiated");return;}
        if(state.Items is null||state.Items.Any(i=>i is null)||!SourceItemGrantContract.IsBagStateValid(_taskItemCapabilities,_taskItemBindings,state.TaskItemReceipts,
            state.Items.Select(i=>new SourceItemGrantBagEntry(i.InstanceId,i.Generation,i.Genre,i.Detail,i.Particular,i.Name,i.Quantity,i.BagCell,i.EquipmentSlot,i.Weight,i.RequiredLevel,i.SourceCatalogSha256)).ToArray(),
            _taskItemPolicy??"",state.CharacterId,state.Generation,state.Revision)||state.FreeCells!=64-state.Items.Count||state.CurrentWeight!=state.Items.Sum(i=>(long)i.Weight*i.Quantity)||state.MaximumWeight!=1000||
            state.SourceCatalogSha256!=_taskFlowIdentity||_taskFlowDomain?.Contains(state.Experience)!=true||state.Cash!=0||state.InventoryVersion!=1||
            state.TaskItemReceipts!.Any(r=>state.Tasks.SingleOrDefault(t=>t.TaskId==r.TaskId) is not{Completed:true}))
            throw new InvalidDataException("mobile_task_source_item_state");
    }
    private bool AdmitTaskFlowControl(ushort opcode,Versioned value)=>value is MobileTaskFlowRequest r&&
        r.TaskFlowVersion==TaskFlowVersion&&r.CatalogIdentity==_taskFlowIdentity&&(opcode switch{
            StarterStoryOp.StateRequest=>_taskFlowNpcRoles.Any(x=>x.Key==r.NpcKey),
            StarterStoryOp.Open=>r.NpcKey==_taskFlowNpcKey&&_taskFlowNpcRoles.Any(x=>x.Key==r.NpcKey)&&r.ExpectedRevision>0,
            StarterStoryOp.Accept or StarterStoryOp.Finish=>r.NpcKey==_taskFlowNpcKey&&r.TaskId>0&&r.Session.Length>0&&r.ExpectedRevision>0,
            StarterStoryOp.Close=>r.Session.Length>0,_=>false});
    public bool TryChooseTaskFlow(int taskId,bool finish)
    {
        TickStarter261();if(TaskFlowVersion==0||_starter261Reply?.Menu is not{} menu)return false;
        var task=menu.Tasks.SingleOrDefault(t=>t.TaskId==taskId);
        if(task is null||(finish?!task.CanFinish:!task.CanAccept))return false;
        return SubmitStarter261(finish?StarterStoryOp.Finish:StarterStoryOp.Accept,
            TaskFlowRequest() with{TaskId=taskId,Session=menu.Session,ExpectedRevision=menu.Revision});
    }
}

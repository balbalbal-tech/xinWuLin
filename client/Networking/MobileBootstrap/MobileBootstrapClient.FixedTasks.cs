using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;

namespace Jianxia2.Client.Networking.MobileBootstrap;

// NEW explicit adapter. This is neither the original GS task switch nor a
// name/model/UID mapping. Local identities constrain requests, not Host authority.
public sealed record MobileFixedTaskLaunchOptions(int Version,string Profile,string ContactCatalogIdentity,string TaskCatalogIdentity)
{
    public const string Prefix="--mobile-fixed-task-adapter-";
    public const string VersionFlag=Prefix+"version",ProfileFlag=Prefix+"profile",
        ContactFlag=Prefix+"contact-catalog",TaskFlag=Prefix+"task-catalog";
    public const string Notice="NEW 原GS固定NPC任务261–263适配；必须精确协商，默认仍只读；并非原生任务协议";
    private static readonly string[] AdapterFlags=[VersionFlag,ProfileFlag,ContactFlag,TaskFlag];
    private static readonly string[] TaskFlags=[MobileTaskFlowContract.LaunchOption,MobileStarter261LaunchOptions.Flag,MobileManualLevelUpLaunchOptions.Flag];
    // Parse the whole closed tuple before reading any source file. Only these
    // validated flags may be removed for the unchanged isolated source parser.
    public static MobileFixedTaskLaunchOptions? Parse(string[] args,out string[] sourceArguments)
    {
        sourceArguments=args;
        if(!args.Any(a=>a.StartsWith("--mobile-fixed-task",StringComparison.Ordinal)))return null;
        if(args.Any(a=>a.StartsWith("--mobile-fixed-task",StringComparison.Ordinal)&&!AdapterFlags.Contains(a,StringComparer.Ordinal)))
            throw new InvalidDataException("fixed_task_client_unknown_option");
        string Read(string flag)
        {
            var hits=args.Select((value,index)=>(value,index)).Where(x=>x.value.StartsWith(flag,StringComparison.Ordinal)).ToArray();
            if(hits.Length!=1||hits[0].value!=flag||hits[0].index+1>=args.Length||args[hits[0].index+1].StartsWith("--",StringComparison.Ordinal))
                throw new InvalidDataException("fixed_task_client_partial_or_duplicate:"+flag);
            return args[hits[0].index+1];
        }
        string version=Read(VersionFlag),profile=Read(ProfileFlag),contact=Read(ContactFlag),task=Read(TaskFlag);
        if(version!="1"||profile!=SourceFixedTaskAdapterContract.Profile||!Hash(contact)||!Hash(task)||
            Read(MobileTaskFlowContract.LaunchOption)!="4"||Read(MobileStarter261LaunchOptions.Flag)!="true"||Read(MobileManualLevelUpLaunchOptions.Flag)!="true"||
            !args.Contains(MobileSourceWorldLaunchOptions.ContractFlag,StringComparer.Ordinal))
            throw new InvalidDataException("fixed_task_client_launch_tuple");
        var filtered=new List<string>();
        for(int i=0;i<args.Length;i++)
        { if(AdapterFlags.Contains(args[i],StringComparer.Ordinal)||TaskFlags.Contains(args[i],StringComparer.Ordinal)){i++;continue;}filtered.Add(args[i]); }
        sourceArguments=filtered.ToArray();
        return new(1,profile,contact,task);
    }
    public SourceFixedTaskAdapterIdentity Bind(SourceNpcClientConfiguration? world,SourceFixedClientConfiguration? fixedConfiguration)
    {
        if(world is null||fixedConfiguration is null)throw new InvalidDataException("fixed_task_client_source_configuration");
        var identity=new SourceFixedTaskAdapterIdentity(Version,Profile,ContactCatalogIdentity,TaskCatalogIdentity,world.Identity,fixedConfiguration.Identity);
        SourceFixedTaskAdapterContract.ValidateIdentity(identity);return identity;
    }
    private static bool Hash(string value)=>value.Length==64&&value.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f');
}

public sealed partial class MobileBootstrapClient
{
    public SourceFixedTaskAdapterIdentity? FixedTaskAdapter {get;}
    private SourceFixedTaskAdapterCapability? _fixedTaskCapability;
    private SourceFixedTaskTarget? _fixedTaskTarget;
    private SourceFixedPresentation? _fixedTaskRow;
    private object? _fixedTaskCreation,_fixedTaskDeath;
    private MobileHeroPresentation? _fixedTaskHero;
    private long _fixedTaskConnection,_fixedTaskAuthentication,_fixedTaskScope;
    public bool FixedTaskAdapterAccepted=>FixedTaskAdapter is not null&&_fixedTaskCapability is not null&&
        AcceptedTaskFlowVersion==MobileTaskFlowContract.Version&&SourceWorldAccepted&&SourceFixedAccepted;
    public SourceFixedTaskTarget? SelectedFixedTaskTarget=>CurrentFixedTaskNpc is null?null:_fixedTaskTarget;

    private SourceFixedTaskAdapterCapability? PreflightFixedTaskAuthentication(AuthResult auth)
    {
        if(FixedTaskAdapter is null)
        {if(auth.FixedTaskAdapterAccepted is not null)throw new InvalidDataException("fixed_task_client_unrequested_capability");return null;}
        if(auth.FixedTaskAdapterAccepted is not{} capability||capability.Identity!=FixedTaskAdapter||
            auth.TaskFlowVersionAccepted!=MobileTaskFlowContract.Version||auth.TaskFlowCatalogIdentity!=FixedTaskAdapter.TaskCatalogIdentity||
            auth.SourceWorldAccepted!=FixedTaskAdapter.SourceWorld||auth.SourceFixedAccepted!=FixedTaskAdapter.SourceFixed||!auth.TaskEquipmentEnabled)
            throw new InvalidDataException("fixed_task_client_authentication");
        SourceFixedTaskAdapterContract.ValidateCapability(capability);
        // The shared constructor snapshots every collection into readonly values.
        return capability;
    }
    private Versioned PrepareFixedTaskAuthentication(ushort opcode,Versioned value)
    {
        if(opcode is not(Op.AuthLogin or Op.AuthRegister or Op.AuthResume))return value;
        RetireFixedTaskSelection();_fixedTaskCapability=null;
        return value switch{
            AuthRequest auth when auth.FixedTaskAdapter is null||auth.FixedTaskAdapter==FixedTaskAdapter=>auth with{FixedTaskAdapter=FixedTaskAdapter},
            ResumeRequest resume when resume.FixedTaskAdapter is null||resume.FixedTaskAdapter==FixedTaskAdapter=>resume with{FixedTaskAdapter=FixedTaskAdapter},
            _=>throw new InvalidDataException("fixed_task_client_auth_request")};
    }
    private bool FixedTaskWorldCurrent=>FixedTaskAdapterAccepted&&CanChooseTaskFlowNpc&&
        Presentation is{Entered:true,Hero:{IsDead:false} hero,CurrentHp:>0}&&hero.Guid==HeroGuid&&HeroGuid.Uid==_selectingCharacter&&
        HeroAttributes is{Active:true} attributes&&ReferenceEquals(attributes.Scope.CreationIdentity,hero)&&
        attributes.Scope.FacadeId==InstanceId&&attributes.Scope.ConnectionGeneration==ConnectionGeneration&&attributes.Scope.MapEpoch==ScopeEpoch&&
        attributes.Scope.Guid==HeroGuid&&
        SourceWorldRoster is{OwnerCurrent:true,IsCommitted:true} dynamicRoster&&
        SourceFixedRoster is{OwnerCurrent:true,IsCommitted:true,WorldEpoch:{},SelectionEpoch:{}} fixedRoster&&
        dynamicRoster.Instance==fixedRoster.Instance&&dynamicRoster.WorldEpoch==fixedRoster.WorldEpoch&&dynamicRoster.SelectionEpoch==fixedRoster.SelectionEpoch&&
        EnteredMap?.InstanceGuid==fixedRoster.Instance&&OrdinaryScope is{Active:true} scope&&ReferenceEquals(scope.FixedRoster,fixedRoster);
    private SourceFixedTaskContact? FixedTaskContact(New_OrdinaryObject target)
    {
        if(!FixedTaskWorldCurrent||OrdinaryScope is not{} scope||!scope.Current(target)||!target.Alive||
            target.Snapshot().Body.Unit.IsDead||SourceFixedRoster!.Find(target.Guid) is not{Current:true} row||
            !ReferenceEquals(scope.FindSourcePresentation(target.Guid),row)||row.OwnerInstance!=EnteredMap!.InstanceGuid)return null;
        return _fixedTaskCapability!.Contacts.SingleOrDefault(c=>c.OriginIdentitySha256==row.Instance.OriginIdentitySha256&&
            c.TemplateIdentitySha256==row.Template.FixedTemplateIdentitySha256&&c.SourceMapId==Presentation.Map?.SourceGsMapId);
    }
    public bool IsFixedTaskNpc(New_OrdinaryObject target)=>FixedTaskContact(target) is not null;
    private bool TrySelectFixedTaskNpc(New_OrdinaryObject target)
    {
        if(FixedTaskContact(target) is not{} contact||Presentation.Hero is not{} hero)return false;
        var row=SourceFixedRoster!.Find(target.Guid)!;
        var next=new SourceFixedTaskTarget(_fixedTaskCapability!.Identity,contact.NpcKey,contact.SourceMapId,
            row.OwnerInstance.Raw,contact.OriginIdentitySha256,contact.TypedPlanIdentitySha256,contact.TemplateIdentitySha256,
            target.Guid.Raw,row.Instance.Generation,SourceFixedRoster.WorldEpoch!,SourceFixedRoster.SelectionEpoch!.Value);
        SourceFixedTaskAdapterContract.ValidateTarget(next,_fixedTaskCapability);
        if(_fixedTaskTarget!=next||!ReferenceEquals(_taskFlowSelection,target)||!ReferenceEquals(_fixedTaskCreation,target.CreationIdentity))RetireStarter261();
        _taskFlowNpcKey=contact.NpcKey;_taskFlowSelection=target;_fixedTaskTarget=next;_fixedTaskRow=row;
        _fixedTaskCreation=target.CreationIdentity;_fixedTaskDeath=target.DeathIdentity;_fixedTaskHero=hero;
        _fixedTaskConnection=ConnectionGeneration;_fixedTaskAuthentication=AuthenticationGeneration;_fixedTaskScope=ScopeEpoch;
        if(CurrentFixedTaskNpc is not null)return true;
        RetireStarter261();RetireFixedTaskSelection();return false;
    }
    private New_OrdinaryObject? CurrentFixedTaskNpc
    {
        get{
            if(_taskFlowSelection is not{} target||_fixedTaskTarget is not{} selected||_fixedTaskRow is not{} row||
                _fixedTaskConnection!=ConnectionGeneration||_fixedTaskAuthentication!=AuthenticationGeneration||_fixedTaskScope!=ScopeEpoch||
                !ReferenceEquals(_fixedTaskHero,Presentation.Hero)||!ReferenceEquals(_fixedTaskCreation,target.CreationIdentity)||
                !ReferenceEquals(_fixedTaskDeath,target.DeathIdentity)||FixedTaskContact(target) is not{} contact||
                !ReferenceEquals(SourceFixedRoster!.Find(target.Guid),row)||!row.Current||
                selected.WorldEpoch!=SourceFixedRoster.WorldEpoch||selected.SelectionEpoch!=SourceFixedRoster.SelectionEpoch||
                selected.RootGeneration!=row.Instance.Generation||selected.RuntimeGuidRaw!=target.Guid.Raw||selected.NpcKey!=contact.NpcKey||
                target.Snapshot().Body.Unit.Move.IsMoving||RepeatedPath is not{ActiveOperation:null} path||path.IsRetired||
                path.SourceOwnerMotionEnabled&&!path.SourceOwnerGoalSettled||!MovementWritesCompleted||MovementWritesFailed)return null;
            var position=path.Motion.Position;var npc=target.Snapshot().Body.Locatable.Position;
            double x=(double)position.X-npc.X,y=(double)position.Y-npc.Y,z=(double)position.Z-npc.Z;
            double distanceSquared=x*x+y*y+z*z;
            return double.IsFinite(distanceSquared)&&distanceSquared<=4d?target:null;
        }
    }
    private bool FixedTaskTargetCurrent(SourceFixedTaskTarget? target)=>FixedTaskAdapterAccepted&&
        CurrentFixedTaskNpc is not null&&target is not null&&target==_fixedTaskTarget;
    private bool TaskTargetAdmitted(SourceFixedTaskTarget? target)=>EnableSourceWorld?FixedTaskTargetCurrent(target):target is null;
    private bool TaskNpcKeyAdmitted(string key)=>EnableSourceWorld?FixedTaskAdapterAccepted&&key==_taskFlowNpcKey&&
        _fixedTaskCapability!.Contacts.Any(c=>c.NpcKey==key):_taskFlowNpcRoles.Any(r=>r.Key==key);
    private void ValidateFixedTaskReply(StarterStoryReply reply)
    {
        if(!EnableSourceWorld)
        {if(reply.Target is not null||reply.Menu?.Target is not null||reply.InventoryContext?.Target is not null)throw new InvalidDataException("fixed_task_client_unnegotiated_target");return;}
        if(!FixedTaskTargetCurrent(reply.Target))throw new InvalidDataException("fixed_task_client_reply_target");
        SourceFixedTaskAdapterContract.ValidateReply(reply,_fixedTaskCapability!,_fixedTaskTarget!);
        if(reply.InventoryContext is{} inventory&&(inventory.Target!=_fixedTaskTarget||inventory.ExpiresUnixMs<=_unixMilliseconds()))
            throw new InvalidDataException("fixed_task_client_inventory_target");
        if(reply.Menu is{} currentMenu&&currentMenu.ExpiresUnixMs<=_unixMilliseconds())throw new InvalidDataException("fixed_task_client_menu_expired");
        if(reply.State is{} state&&_starter261Reply?.State is{} prior&&(state.Generation!=prior.Generation||state.Revision<prior.Revision))
            throw new InvalidDataException("fixed_task_client_actor_generation");
    }
    private void ResetFixedTaskAuthentication(){_fixedTaskCapability=null;RetireFixedTaskSelection();}
    private void RetireFixedTaskSelection()
    {
        _fixedTaskTarget=null;_fixedTaskRow=null;_fixedTaskCreation=null;_fixedTaskDeath=null;_fixedTaskHero=null;
        if(EnableSourceWorld){_taskFlowSelection=null;_taskFlowNpcKey="";}
    }
}

using System.Text.Json.Serialization;
using Jianxia2.Shared.SourceWorld;

namespace Jianxia2.Shared;

// NEW independent opt-in. This is neither task schema4 nor a native GS opcode.
// These DTOs describe source identity and client hints, never a live contact proof.
public sealed record SourceFixedTaskAdapterIdentity(int Version, string Profile,
    string ContactCatalogIdentity, string TaskCatalogIdentity,
    SourceWorldIdentity SourceWorld, SourceFixedIdentity SourceFixed);

public sealed record SourceFixedTaskContact
{
    public string NpcKey { get; }
    public string Name { get; }
    public string OriginIdentitySha256 { get; }
    public string TypedPlanIdentitySha256 { get; }
    public string TemplateIdentitySha256 { get; }
    public string ScriptRawHex { get; }
    public int SourceMapId { get; }
    public IReadOnlyList<int> AcceptTasks { get; }
    public IReadOnlyList<int> FinishTasks { get; }

    [JsonConstructor]
    public SourceFixedTaskContact(string npcKey, string name, string originIdentitySha256,
        string typedPlanIdentitySha256, string templateIdentitySha256, string scriptRawHex,
        int sourceMapId, IReadOnlyList<int> acceptTasks, IReadOnlyList<int> finishTasks)
    {
        NpcKey=npcKey; Name=name; OriginIdentitySha256=originIdentitySha256;
        TypedPlanIdentitySha256=typedPlanIdentitySha256; TemplateIdentitySha256=templateIdentitySha256;
        ScriptRawHex=scriptRawHex; SourceMapId=sourceMapId;
        // Snapshot bounded collections so caller-owned arrays cannot alter negotiation.
        AcceptTasks=Snapshot(acceptTasks); FinishTasks=Snapshot(finishTasks);
    }
    private static IReadOnlyList<int> Snapshot(IReadOnlyList<int> source)
    {
        if(source is null || source.Count>SourceFixedTaskAdapterContract.MaximumTasks)
            throw new InvalidDataException("source_fixed_task_contact_tasks");
        return Array.AsReadOnly(source.ToArray());
    }
}

public sealed record SourceFixedTaskAdapterCapability
{
    public SourceFixedTaskAdapterIdentity Identity { get; }
    public IReadOnlyList<SourceFixedTaskContact> Contacts { get; }
    [JsonConstructor]
    public SourceFixedTaskAdapterCapability(SourceFixedTaskAdapterIdentity identity,
        IReadOnlyList<SourceFixedTaskContact> contacts)
    {
        if(contacts is null || contacts.Count>SourceFixedTaskAdapterContract.MaximumContacts)
            throw new InvalidDataException("source_fixed_task_contacts");
        Identity=identity; Contacts=Array.AsReadOnly(contacts.ToArray());
    }
}

// RuntimeGuidRaw retains the full current object GUID. RootGeneration is the
// fixed roster generation / source-root lease generation, NOT a fixture UID.
public sealed record SourceFixedTaskTarget(SourceFixedTaskAdapterIdentity Identity,
    string NpcKey, int SourceMapId, ulong InstanceRaw, string OriginIdentitySha256,
    string TypedPlanIdentitySha256, string TemplateIdentitySha256, ulong RuntimeGuidRaw,
    long RootGeneration, string WorldEpoch, long SelectionEpoch);

public static class SourceFixedTaskAdapterContract
{
    public const int Version=1;
    public const string Profile="NEW-explicit-gs100-task261-263-contact-v1";
    public const int SourceMapId=100, MaximumContacts=2, MaximumTasks=3;
    public const int MaximumScriptHexLength=2048;

    public static void ValidateIdentity(SourceFixedTaskAdapterIdentity value)
    {
        if(value is null || value.Version!=Version || value.Profile!=Profile)throw Bad("identity");
        Hash(value.ContactCatalogIdentity); Hash(value.TaskCatalogIdentity);
        SourceWorldWire.ValidateIdentity(value.SourceWorld); SourceFixedWire.ValidateIdentity(value.SourceFixed);
        if(value.SourceWorld.SourceInventorySha256!=value.SourceFixed.SourceInventorySha256)throw Bad("source_identity");
    }

    public static void ValidateCapability(SourceFixedTaskAdapterCapability value)
    {
        if(value is null || value.Contacts is not {Count:>0 and <=MaximumContacts})throw Bad("capability");
        ValidateIdentity(value.Identity);
        var keys=new HashSet<string>(StringComparer.Ordinal);
        var origins=new HashSet<string>(StringComparer.Ordinal);
        var plans=new HashSet<string>(StringComparer.Ordinal);
        var accept=new HashSet<int>(); var finish=new HashSet<int>();
        foreach(var contact in value.Contacts)
        {
            ValidateContact(contact);
            if(!keys.Add(contact.NpcKey)||!origins.Add(contact.OriginIdentitySha256)||
                !plans.Add(contact.TypedPlanIdentitySha256))throw Bad("duplicate_contact");
            foreach(int id in contact.AcceptTasks)if(!accept.Add(id))throw Bad("duplicate_accept");
            foreach(int id in contact.FinishTasks)if(!finish.Add(id))throw Bad("duplicate_finish");
        }
        if(!accept.SetEquals(new[]{261,262,263})||!finish.SetEquals(new[]{261,262,263}))throw Bad("task_coverage");
    }

    public static void ValidateCapability(SourceFixedTaskAdapterCapability value, SourceFixedTaskAdapterIdentity expected)
    {
        ValidateIdentity(expected); ValidateCapability(value);
        if(value.Identity!=expected)throw Bad("negotiation_mismatch");
    }

    public static void ValidateContact(SourceFixedTaskContact value)
    {
        if(value is null || value.SourceMapId!=SourceMapId)throw Bad("contact");
        Key(value.NpcKey); Text(value.Name,128); Hash(value.OriginIdentitySha256);
        Hash(value.TypedPlanIdentitySha256); Hash(value.TemplateIdentitySha256);
        // Exact bytes, including one trailing NUL; never derive a script from a name.
        if(value.ScriptRawHex is not {Length:>=4 and <=MaximumScriptHexLength} raw ||
            raw.Length%2!=0 || raw.Any(c=>!LowerHex(c)) || !raw.EndsWith("00",StringComparison.Ordinal))throw Bad("script");
        for(int i=0;i<raw.Length-2;i+=2)if(raw[i]=='0'&&raw[i+1]=='0')throw Bad("script_nul");
        Tasks(value.AcceptTasks); Tasks(value.FinishTasks);
        if(value.AcceptTasks.Count+value.FinishTasks.Count==0)throw Bad("contact_without_tasks");
    }

    public static bool IsTaskSupported(int taskId)=>taskId is >=261 and <=263;

    public static void ValidateTarget(SourceFixedTaskTarget value)
    {
        if(value is null || value.SourceMapId!=SourceMapId || value.InstanceRaw==0 ||
            value.RuntimeGuidRaw==0 || value.RootGeneration<1 || value.SelectionEpoch<0 ||
            value.WorldEpoch is not {Length:32} || !Guid.TryParseExact(value.WorldEpoch,"N",out var epoch) || epoch==Guid.Empty)
            throw Bad("target");
        ValidateIdentity(value.Identity); Key(value.NpcKey);
        Hash(value.OriginIdentitySha256); Hash(value.TypedPlanIdentitySha256); Hash(value.TemplateIdentitySha256);
    }

    public static void ValidateTarget(SourceFixedTaskTarget value, SourceFixedTaskAdapterCapability accepted)
        => _=RequireContact(accepted,value);

    // Equality here checks public shape only. Host must additionally re-resolve the
    // authenticated owner, current roster/root/creation/FIFO/AOI, life, movement and distance.
    public static SourceFixedTaskContact RequireContact(SourceFixedTaskAdapterCapability accepted, SourceFixedTaskTarget target)
    {
        ValidateCapability(accepted); ValidateTarget(target);
        if(target.Identity!=accepted.Identity)throw Bad("target_identity");
        var contact=accepted.Contacts.SingleOrDefault(c=>c.NpcKey==target.NpcKey &&
            c.SourceMapId==target.SourceMapId && c.OriginIdentitySha256==target.OriginIdentitySha256 &&
            c.TypedPlanIdentitySha256==target.TypedPlanIdentitySha256 && c.TemplateIdentitySha256==target.TemplateIdentitySha256);
        return contact??throw Bad("target_contact");
    }

    public static void ValidateRequest(MobileTaskFlowRequest value, SourceFixedTaskAdapterCapability accepted)
    {
        if(value is null || value.Version!=1 || value.TaskFlowVersion!=MobileTaskFlowContract.Version ||
            value.CatalogIdentity!=accepted?.Identity?.TaskCatalogIdentity || value.Target is null ||
            value.NpcKey!=value.Target.NpcKey || value.ExpectedRevision<0 ||
            value.TaskId!=0&&!IsTaskSupported(value.TaskId))throw Bad("request");
        ValidateTarget(value.Target,accepted!); Text(value.Session,128,true);
    }

    public static void ValidateEquipmentRequest(MobileTaskEquipmentRequest value, SourceFixedTaskAdapterCapability accepted)
    {
        if(value is null || value.Version!=1 || value.TaskFlowVersion!=MobileTaskFlowContract.Version ||
            value.CatalogIdentity!=accepted?.Identity?.TaskCatalogIdentity || value.Target is null ||
            value.NpcKey!=value.Target.NpcKey || value.ExpectedRevision<1 || value.InstanceId<1 ||
            value.ItemGeneration<1)throw Bad("equipment_request");
        ValidateTarget(value.Target,accepted!); Text(value.Session,128); Text(value.MenuSession,128);
        if(value.Session==value.MenuSession)throw Bad("inventory_purpose");
    }

    public static StarterStoryMenu CreateMenu(string session, uint characterId, int generation, long revision,
        long expiresUnixMs, IReadOnlyList<StarterStoryTaskState> tasks,
        SourceFixedTaskTarget target, SourceFixedTaskAdapterCapability accepted)
    {
        var contact=RequireContact(accepted,target);
        if(tasks is null || tasks.Count>MaximumTasks)throw Bad("menu_tasks");
        // Explicit zero sentinels in the NEW negotiated branch. These legacy fields
        // keep their source meaning; no runtime GUID bits or fixture IDs go here.
        var menu=new StarterStoryMenu(session,characterId,generation,revision,contact.NpcKey,contact.Name,
            0,0,expiresUnixMs,Array.AsReadOnly(tasks.ToArray())){Target=target};
        ValidateMenu(menu,accepted,target); return menu;
    }

    public static void ValidateMenu(StarterStoryMenu value, SourceFixedTaskAdapterCapability accepted, SourceFixedTaskTarget expectedTarget)
    {
        var contact=RequireContact(accepted,expectedTarget);
        if(value is null || value.Target!=expectedTarget || value.SourceSpawnId!=0 || value.SourceEntryId!=0 ||
            value.NpcKey!=contact.NpcKey || value.NpcName!=contact.Name || value.CharacterId==0 ||
            value.Generation<1 || value.Revision<1 || value.ExpiresUnixMs<1 ||
            value.Tasks is not {Count:<=MaximumTasks})throw Bad("menu");
        Text(value.Session,128); var ids=new HashSet<int>();
        foreach(var task in value.Tasks)
        {
            if(task is null || !IsTaskSupported(task.TaskId) || !ids.Add(task.TaskId) ||
                task.CanAccept&&!contact.AcceptTasks.Contains(task.TaskId) ||
                task.CanFinish&&!contact.FinishTasks.Contains(task.TaskId) ||
                task.FromNpcKey!=accepted.Contacts.Single(c=>c.AcceptTasks.Contains(task.TaskId)).NpcKey ||
                task.ToNpcKey!=accepted.Contacts.Single(c=>c.FinishTasks.Contains(task.TaskId)).NpcKey)throw Bad("menu_task");
            Text(task.Name,128); Key(task.FromNpcKey); Key(task.ToNpcKey);
            Text(task.AcceptCode,128,true); Text(task.FinishCode,128,true);
            Dialogue(task.AcceptDialogue); Dialogue(task.FinishDialogue);
        }
    }

    public static void ValidateInventoryContext(StarterStoryInventoryContext value, StarterStoryMenu menu,
        SourceFixedTaskAdapterCapability accepted, SourceFixedTaskTarget expectedTarget)
    {
        ValidateMenu(menu,accepted,expectedTarget);
        if(value is null || value.Target!=expectedTarget || value.CharacterId!=menu.CharacterId ||
            value.Generation!=menu.Generation || value.Revision!=menu.Revision || value.ExpiresUnixMs<1 ||
            value.Session==menu.Session)throw Bad("inventory_context");
        Text(value.Session,128);
    }

    public static void ValidateReply(StarterStoryReply value, SourceFixedTaskAdapterCapability accepted,
        SourceFixedTaskTarget expectedTarget)
    {
        ValidateTarget(expectedTarget,accepted);
        if(value is null || value.Version!=1 || value.Target!=expectedTarget ||
            value.TaskFlowVersion!=MobileTaskFlowContract.Version || value.TaskFlowCatalogIdentity!=accepted.Identity.TaskCatalogIdentity ||
            value.RequestOpcode is <StarterStoryOp.StateRequest or >StarterStoryOp.Close)throw Bad("reply");
        if(value.State is {} state && (state.CharacterId==0 || state.Generation<1 || state.Revision<1 ||
            state.SourceCatalogSha256!=accepted.Identity.TaskCatalogIdentity || state.Tasks is null ||
            state.Tasks.Count>MaximumTasks || state.Tasks.Any(t=>t is null || !IsTaskSupported(t.TaskId)) ||
            state.Tasks.Select(t=>t.TaskId).Distinct().Count()!=state.Tasks.Count))throw Bad("reply_state");
        if(value.Menu is {} menu)
        {
            ValidateMenu(menu,accepted,expectedTarget);
            if(value.State is not {} owner || menu.CharacterId!=owner.CharacterId || menu.Generation!=owner.Generation ||
                menu.Revision>owner.Revision)throw Bad("reply_menu_owner");
        }
        if(value.InventoryContext is {} inventory)
        {
            if(value.Menu is null)throw Bad("reply_inventory_menu");
            ValidateInventoryContext(inventory,value.Menu,accepted,expectedTarget);
        }
        if(value.Accepted && value.RequestOpcode!=StarterStoryOp.Close && value.State is null)throw Bad("reply_state_missing");
    }

    private static void Tasks(IReadOnlyList<int> values)
    {
        if(values is null || values.Count>MaximumTasks || values.Any(id=>!IsTaskSupported(id)) ||
            values.Distinct().Count()!=values.Count)throw Bad("tasks");
    }
    private static void Dialogue(IReadOnlyList<string> values)
    {
        if(values is null || values.Count>64)throw Bad("dialogue");
        foreach(string value in values)Text(value,4096,true,true);
    }
    private static bool LowerHex(char c)=>c is >= '0' and <= '9' or >= 'a' and <= 'f';
    private static void Hash(string value)
    {if(value is not {Length:64} || value.Any(c=>!LowerHex(c)))throw Bad("hash");}
    private static void Key(string value)
    {
        if(value is not {Length:>0 and <=32} || value.Any(c=>!char.IsAsciiLetterOrDigit(c)&&c!='-'&&c!='_'))throw Bad("key");
    }
    private static void Text(string value,int maximum,bool allowEmpty=false,bool allowNewline=false)
    {
        if(value is null || value.Length>maximum || (!allowEmpty&&string.IsNullOrWhiteSpace(value)) ||
            value.Any(c=>char.IsControl(c)&&!(allowNewline&&c is '\n' or '\r' or '\t')))throw Bad("text");
        for(int i=0;i<value.Length;i++)
            if(char.IsSurrogate(value[i]) && (!char.IsHighSurrogate(value[i]) || ++i>=value.Length || !char.IsLowSurrogate(value[i])))throw Bad("unicode");
    }
    private static InvalidDataException Bad(string reason)=>new("source_fixed_task_adapter_"+reason);
}

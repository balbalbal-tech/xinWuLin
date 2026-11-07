using Jianxia2.BusinessHost.SourceItems;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.StarterStory;

internal sealed record MobileTaskStorage(int Variable, int Bit)
{
    internal long Mask => 1L << (Bit - 1);
}
// Trusted runtime input, never deserialized from a save/client. Load verifies the
// complete original closure before compiling capabilities or reading storage.
internal sealed class StarterStoryMobileV2Catalog
{
    internal StarterStoryCatalog Story { get; }
    internal SourceItemCatalog SourceItems=>Story.SourceItems;
    internal IReadOnlyList<SourceItemGrantCapability> ItemCapabilities {get;}
    internal IReadOnlyList<SourceItemTaskGrantBinding> ItemBindings {get;}
    internal string SourceIdentity { get; }
    internal bool EquipmentEnabled=>Story.SourceAdmission?.EquipmentLocationEnabled==true;
    internal bool AcceptItemAvailabilityEnabled=>Story.SourceAdmission?.AcceptItemAvailabilityEnabled==true;
    internal bool CashEnabled=>Story.SourceAdmission?.CashRewardsEnabled==true;
    internal IReadOnlyList<MobileTaskCashCapability> CashCapabilities {get;}
    internal long CashMaximum=>MobileTaskCashContract.Maximum(CashCapabilities);
    internal long AwardCash(long before,int amount)=>before>=0&&amount>0&&before<=CashMaximum-amount?checked(before+amount):throw new InvalidDataException("mobile_task_cash_budget");
    internal IReadOnlyList<TaskNpcRole> MobileNpcRoles { get; }
    internal IReadOnlyList<Adventure.AdventureNavigationNpc> ContactNpcBindings { get; }
    internal TaskNpcRole? Role(string key)=>MobileNpcRoles.SingleOrDefault(x=>x.Key==key);
    internal string Identity { get; }
    internal int ExperienceRulesVersion {get;}
    internal long AwardExperience(long before,int amount)=>ExperienceRulesVersion==StarterStoryMobileExperiencePolicy.Legacy ? StarterStoryPolicy.AwardExperience(before,amount) : StarterStoryMobileExperiencePolicy.Award(before,amount,ExperienceDomain.Maximum);
    internal MobileTaskFlowExperienceDomain ExperienceDomain {get;}
    internal IReadOnlyDictionary<int,MobileTaskStorage> Storage { get; }
    internal IReadOnlyList<int> ActiveSlots { get; }
    internal IReadOnlyDictionary<int,string> Denied { get; }
    internal StarterStoryMobileV2Catalog(StarterStoryCatalog story,string sourceIdentity,
        IReadOnlyDictionary<int,MobileTaskStorage> storage,IReadOnlyList<int> activeSlots,int experienceRulesVersion=StarterStoryMobileExperiencePolicy.Legacy)
    {
        if(string.IsNullOrEmpty(sourceIdentity)||story.Definitions.Count is <1 or >MobileTaskFlowContract.MaximumTasks ||
            storage.Count!=story.Definitions.Count||activeSlots.Count!=10||activeSlots.Distinct().Count()!=activeSlots.Count)
            throw new InvalidDataException("mobile_task_v2_source_shape");
        if(experienceRulesVersion is not(StarterStoryMobileExperiencePolicy.Legacy or StarterStoryMobileExperiencePolicy.PositiveInteger))throw new InvalidDataException("mobile_task_experience_rules_version");
        ExperienceRulesVersion=experienceRulesVersion;
        Story=story;SourceIdentity=sourceIdentity;
        MobileNpcRoles=Array.AsReadOnly((story.SourceAdmission?.NpcRoles??Array.Empty<TaskNpcRole>()).Where(x=>x.EnabledForMobile).ToArray());
        if(MobileNpcRoles.Count==0)throw new InvalidDataException("mobile_task_contact_capability_empty");
        foreach(var role in MobileNpcRoles) {
            var known=MobileTaskNpcContacts.Resolve(role);
            if(known is null||known.Name!=role.Name||known.UnitySpawnId!=role.SourceSpawnId||known.UnityEntryId!=role.EntryId||known.ModelResource!=role.Model||
                role.MapId!=25||role.SourceMapId!=100||Math.Abs(known.Position.X-role.X)>0.00001||Math.Abs(known.Position.Z-role.Z)>0.00001)
                throw new InvalidDataException("mobile_task_npc_binding_evidence_mismatch");
        }
        ContactNpcBindings=Array.AsReadOnly(Adventure.AdventureNavigation.Npcs.Concat(MobileNpcRoles.Select(role=>MobileTaskNpcContacts.Resolve(role)!).Where(n=>!Adventure.AdventureNavigation.Npcs.Any(old=>old.Key==n.Key))).ToArray());
        Storage=new System.Collections.ObjectModel.ReadOnlyDictionary<int,MobileTaskStorage>(storage.ToDictionary(x=>x.Key,x=>x.Value));
        ActiveSlots=Array.AsReadOnly(activeSlots.ToArray());
        var denied=new Dictionary<int,string>();
        foreach(var d in story.Definitions.Values)
        {
            if(!Storage.TryGetValue(d.Id,out var cell)||cell.Bit is <1 or >31||cell.Variable<1||d.Id<1)
                throw new InvalidDataException("mobile_task_v2_storage_shape");
            denied[d.Id]=Compile(d,sourceIdentity,experienceRulesVersion);
        }
        if(Storage.Values.GroupBy(x=>(x.Variable,x.Bit)).Any(g=>g.Count()!=1))throw new InvalidDataException("mobile_task_v2_storage_collision");
        Denied=new System.Collections.ObjectModel.ReadOnlyDictionary<int,string>(denied);
        long quantum=OrdinaryGrowth.OrdinaryGrowthPolicy.Costs[2],budget=0;
        static long Gcd(long a,long b){while(b!=0){long remainder=a%b;a=b;b=remainder;}return a;}
        foreach(var d in story.Definitions.Values.Where(d=>denied[d.Id]==""))
            foreach(var action in d.Actions!.Accept.Concat(d.Actions.Finish).Where(a=>a.Kind==StarterStoryActionKind.Experience))
            {quantum=Gcd(quantum,action.Amount);budget=checked(budget+action.Amount);}
        var grants=story.Definitions.Values.Where(d=>denied[d.Id]=="").SelectMany(d=>d.Actions!.Finish.Where(a=>a.Kind==StarterStoryActionKind.SourceItem).Select(a=>(Task:d,Action:a,Definition:SourceItems.ResolveGrantArguments(a.Text,a.SourceName)))).ToArray();
        ItemCapabilities=Array.AsReadOnly(grants.Select(g=>g.Definition).DistinctBy(d=>d.Identity).Select(SourceItemWireProjection.Capability).ToArray());
        ItemBindings=Array.AsReadOnly(grants.Select(g=>new SourceItemTaskGrantBinding(g.Task.Id,g.Action.SourceId,g.Task.SourceRuleIdentity!,g.Definition.Identity,g.Action.Text)).ToArray());
        CashCapabilities=Array.AsReadOnly(story.Definitions.Values.Where(d=>denied[d.Id]=="").OrderBy(d=>d.Id).Select(d=>new MobileTaskCashCapability(d.Id,d.SourceRuleIdentity!,Array.AsReadOnly(d.Actions!.Accept.Where(a=>a.Kind==StarterStoryActionKind.Cash).Select(a=>new MobileTaskCashAction(a.SourceId,a.Amount)).ToArray()),Array.AsReadOnly(d.Actions.Finish.Where(a=>a.Kind==StarterStoryActionKind.Cash).Select(a=>new MobileTaskCashAction(a.SourceId,a.Amount)).ToArray()))).ToArray());
        if(!MobileTaskCashContract.CapabilitiesValid(CashCapabilities)||!MobileTaskCashContract.IsPossibleBalance(CashCapabilities,0))throw new InvalidDataException("mobile_task_cash_bindings");
        ExperienceDomain=new(quantum,budget);
        if(!ExperienceDomain.ValidShape)throw new InvalidDataException("mobile_task_v2_experience_budget");
        var canonical=new{Version=MobileTaskFlowContract.Version,SourceIdentity,ActiveSlots,ExperienceDomain,CashCapabilities,EquipmentEnabled,CashEnabled,
            Tasks=story.Definitions.Values.OrderBy(d=>d.Id).Select(d=>new{d.Id,d.Name,d.FromKey,d.ToKey,d.SourceOrigin,d.AcceptReserve,d.FinishReserve,
                Storage=Storage[d.Id],AcceptActions=d.Actions?.Accept,FinishActions=d.Actions?.Finish,
                AcceptConditions=d.Conditions?.Accept,FinishConditions=d.Conditions?.Finish,Denied=denied[d.Id]}).ToArray()};
        // Current catalog identity binds the chosen experience policy and all compiled content.
        // Configuration changes require restart and a fresh test world; no live migration.
        byte[] identityBytes=ExperienceRulesVersion==StarterStoryMobileExperiencePolicy.Legacy?JsonSerializer.SerializeToUtf8Bytes(canonical):JsonSerializer.SerializeToUtf8Bytes(new{ExperienceRulesVersion,Catalog=canonical});
        var expressions=story.Definitions.Values.OrderBy(d=>d.Id)
            .Where(d=>d.Conditions?.AcceptExpression is not null||d.Conditions?.FinishExpression is not null)
            .Select(d=>new{d.Id,Accept=d.Conditions!.AcceptExpression?.SourceExpression,Finish=d.Conditions.FinishExpression?.SourceExpression}).ToArray();
        // Preserve every legacy conjunction byte. New trees bind exact phase text
        // and the verified Lua4 semantic version, not merely their flattened leaves.
        if(expressions.Length!=0)identityBytes=JsonSerializer.SerializeToUtf8Bytes(new{
            ConditionExpressionPolicy="gs-lua4-boolean-v1",Expressions=expressions,Catalog=JsonSerializer.Deserialize<JsonElement>(identityBytes)});
        if(AcceptItemAvailabilityEnabled)identityBytes=JsonSerializer.SerializeToUtf8Bytes(new{AcceptItemAvailabilityPolicy="task-item-accept-proof-v1",Catalog=JsonSerializer.Deserialize<JsonElement>(identityBytes)});
        if(MobileNpcRoles.Any(role=>role.Key==MobileTaskClothingNpcCatalog.NpcKey))
            identityBytes=JsonSerializer.SerializeToUtf8Bytes(new{TaskNpcPolicy=MobileTaskClothingNpcCatalog.Profile,TaskNpcDigest=MobileTaskClothingNpcCatalog.Digest,Catalog=JsonSerializer.Deserialize<JsonElement>(identityBytes)});
        if(MobileNpcRoles.Any(role=>role.Key==MobileTaskAccessoriesNpcCatalog.NpcKey))
            identityBytes=JsonSerializer.SerializeToUtf8Bytes(new{TaskNpcPolicy=MobileTaskAccessoriesNpcCatalog.Profile,TaskNpcDigest=MobileTaskAccessoriesNpcCatalog.Digest,Catalog=JsonSerializer.Deserialize<JsonElement>(identityBytes)});
        Identity=Convert.ToHexString(SHA256.HashData(identityBytes)).ToLowerInvariant();
    }
    internal static StarterStoryMobileV2Catalog Load(string root,int experienceRulesVersion=StarterStoryMobileExperiencePolicy.Legacy)
    {
        var story=StarterStoryCatalog.Load(root);
        byte[] bytes=ResourceAssetBytes.ReadFile(Path.Combine(root,"first-slice-source-contract.json"),1024*1024);
        using var doc=ResourceAssetBytes.ParseJson(bytes);var s=doc.RootElement.GetProperty("storage");
        if(s.GetProperty("triggerCountOffset").GetInt32()!=10||s.GetProperty("triggerStateOffset").GetInt32()!=20||s.GetProperty("extraOffset").GetInt32()!=30)
            throw new InvalidDataException("mobile_task_v2_trigger_storage_unsupported");
        return new(story,story.SourceAdmission!.Identity,
            story.Definitions.Keys.ToDictionary(id=>id,id=>new MobileTaskStorage(3016,(id-1)%31+1)),
            s.GetProperty("activeSlots").EnumerateArray().Select(x=>x.GetInt32()).ToArray(),experienceRulesVersion);
    }
    internal string Capability(int id)=>Denied.TryGetValue(id,out var reason)?reason:
        Story.SourceAdmission?.Admissions.FirstOrDefault(x=>x.Id==id) is {} row && row.Diagnostics.Count>0
            ? "mobile_task_v2_source_denied:"+row.Diagnostics[0] : "mobile_task_v2_unknown_task";
    private string Compile(StarterStoryDefinition d,string source,int experienceRulesVersion)
    {
        if(d.SourceRuleIdentity!=source)return "mobile_task_v2_source_identity";
        if(Role(d.FromKey) is null||Role(d.ToKey) is null)return "mobile_task_v2_npc_unsupported";
        if(d.Actions is null||d.Conditions is null)return "mobile_task_v2_rules_missing";
        if(d.Conditions.Finish.Any(x=>x.Kind==StarterStoryConditionKind.SourceItemAvailability))return "mobile_task_finish_item_consume_unsupported";
        foreach(var item in d.Conditions.Accept.Where(x=>x.Kind==StarterStoryConditionKind.SourceItemAvailability))
            if(!AcceptItemAvailabilityEnabled||item.Item is not{} itemKey||!SourceItems.Grants.ContainsKey(itemKey)||item.Value is <1 or >32767)return "mobile_task_accept_item_capability";
        foreach(var condition in d.Conditions.Accept.Concat(d.Conditions.Finish).Where(x=>x.Kind==StarterStoryConditionKind.SourceEquipment))
            if(!EquipmentEnabled||condition.Item is not{} key||!SourceEquipmentCatalog.Admitted(SourceItems,condition.Key,key))return "mobile_task_equipment_capability_unavailable";
        if(d.Conditions.Accept.Concat(d.Conditions.Finish).Any(x=>x.Kind is not(StarterStoryConditionKind.MinimumLevel or StarterStoryConditionKind.TaskVariableEquals or StarterStoryConditionKind.TaskVariableGreaterThan or StarterStoryConditionKind.TaskVariableComparison or StarterStoryConditionKind.NoPlayerRoute or StarterStoryConditionKind.PreviousTaskComplete or StarterStoryConditionKind.SourceEquipment or StarterStoryConditionKind.SpecifiedTaskComplete or StarterStoryConditionKind.SpecifiedTaskNotTaken or StarterStoryConditionKind.PlayerSex or StarterStoryConditionKind.SourceItemAvailability)))
            return "mobile_task_v2_condition_unsupported";
        foreach(var a in d.Actions.Accept.Concat(d.Actions.Finish))
        {
            if(a.Kind==StarterStoryActionKind.Experience)
            {try{if(experienceRulesVersion==StarterStoryMobileExperiencePolicy.Legacy)StarterStoryPolicy.AwardExperience(0,a.Amount);else StarterStoryMobileExperiencePolicy.Award(0,a.Amount,MobileTaskFlowContract.MaximumExperience);}catch(InvalidDataException){return "mobile_task_v2_experience_unsupported";}}
            else if(a.Kind==StarterStoryActionKind.Cash){if(!CashEnabled||a.Amount<=0)return "mobile_task_cash_capability_unavailable";}
            else if(a.Kind==StarterStoryActionKind.Statistic){if(!StarterStoryAdmissionPolicy.Shipping.AllowsStatistic(a.Text,a.Amount))return "mobile_task_v2_statistic_unsupported";}
            else if(a.Kind is StarterStoryActionKind.AddTaskVariable or StarterStoryActionKind.SetTaskVariable)
            {if(!StarterStoryAdmissionPolicy.Shipping.AllowsVariable(a.Key))return "mobile_task_v2_variable_unsupported";}
            else if(a.Kind==StarterStoryActionKind.SourceItem)
            {try{_=SourceItems.ResolveGrantArguments(a.Text,a.SourceName);}catch(InvalidOperationException){return "mobile_task_source_item_capability_missing";}}
            else return "mobile_task_v2_action_unsupported";
        }
        if(d.Actions.Accept.Any(a=>a.Kind==StarterStoryActionKind.SourceItem)||d.Actions.FinishItemCount>1)return "mobile_task_source_item_phase_or_count_unsupported";
        return "";
    }
}

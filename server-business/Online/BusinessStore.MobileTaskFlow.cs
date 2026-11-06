using Jianxia2.BusinessHost.SourceItems;
using System.Text.Json.Serialization;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.StarterStory;
using Jianxia2.BusinessHost.OrdinaryGrowth;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;

internal sealed record StoredMobileTaskFlowWorld([property:JsonRequired]int Version,[property:JsonRequired]string Policy,[property:JsonRequired]string CatalogIdentity);
internal sealed partial class OnlineState
{
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public StoredMobileTaskFlowWorld? MobileTaskFlowWorld {get;set;}
}
internal sealed class StoredMobileTaskFlow
{
    [JsonRequired] public int Version { get; set; }=MobileTaskFlowContract.Version;
    [JsonRequired] public string Policy { get; set; }=MobileTaskFlowContract.Policy;
    [JsonRequired] public string CatalogIdentity { get; set; }="";
    [JsonRequired] public int Generation { get; set; }
    [JsonRequired] public List<StoredMobileTaskReceipt> Receipts { get; set; }=[];
    [JsonRequired] public List<SourceItemLocationReceipt> EquipmentReceipts {get;set;}=[];
}
internal sealed record StoredMobileTaskReceipt([property:JsonRequired]int Sequence,[property:JsonRequired]int TaskId,[property:JsonRequired]bool Finish,[property:JsonRequired]long PlayerRevision,
    [property:JsonRequired]int Level,[property:JsonRequired]int ActiveSlot,[property:JsonRequired]long ExperienceAward,[property:JsonRequired]int Statistics,
    [property:JsonRequired]long AcceptedMs,[property:JsonRequired]IReadOnlyList<SourceItemGrantReceipt> ItemGrants,
    [property:JsonRequired]long CashBefore,[property:JsonRequired]long CashAward,[property:JsonRequired]long CashAfter,
    [property:JsonRequired]IReadOnlyList<StoredMobileTaskEquipmentProof> EquipmentProofs)
{
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<StoredMobileTaskItemAvailabilityProof>? ItemAvailabilityProofs {get;init;}
}

internal static class MobileTaskFlowPolicy
{
    internal static void Open(OnlineState state,StarterStoryMobileV2Catalog? catalog,bool existed)
    {
        if(catalog is null){if(state.MobileTaskFlowWorld is not null)throw new InvalidDataException("mobile_task_v2_world_capability_required");return;}
        if(state.MobileTaskFlowWorld is null)
        {
            if(existed)throw new InvalidDataException("mobile_task_v2_new_world_required");
            state.MobileTaskFlowWorld=new(MobileTaskFlowContract.Version,MobileTaskFlowContract.Policy,catalog.Identity);
        }
        ValidateWorld(state,catalog);
    }
    private static void ValidateWorld(OnlineState state,StarterStoryMobileV2Catalog? catalog)
    {
        if(catalog is null){if(state.MobileTaskFlowWorld is not null)throw new InvalidDataException("mobile_task_v2_world_capability_required");return;}
        if(state.MobileTaskFlowWorld is not{} world||world.Version!=MobileTaskFlowContract.Version||world.Policy!=MobileTaskFlowContract.Policy||world.CatalogIdentity!=catalog.Identity)
            throw new InvalidDataException("mobile_task_v2_world_identity");
    }
    internal static bool Complete(StoredAdventurePlayer p,int id)=>p.MobileTaskFlow?.Receipts.Any(x=>x.TaskId==id&&x.Finish)==true;
    internal static long StructuralCash(StoredAdventurePlayer p)=>p.MobileTaskFlow?.Receipts?.LastOrDefault()?.CashAfter??0;
    internal static int Active(StoredAdventurePlayer p,int id)=>Complete(p,id)?0:p.MobileTaskFlow?.Receipts.FirstOrDefault(x=>x.TaskId==id&&!x.Finish)?.ActiveSlot??0;
    internal static void Structure(StoredAdventurePlayer p)
    {
        var h=p.MobileTaskFlow??throw new InvalidDataException("mobile_task_v2_missing");
        if(h.Version!=MobileTaskFlowContract.Version||h.Policy!=MobileTaskFlowContract.Policy||h.Generation!=p.CharacterGeneration||
            h.CatalogIdentity is not{Length:64}||h.Receipts is null||h.EquipmentReceipts is null||h.EquipmentReceipts.Count>SourceItemLocationContract.MaximumEvents||h.EquipmentReceipts.Any(e=>e is null)||h.Receipts.Count>MobileTaskFlowContract.MaximumTasks*2||
            p.Tasks is null||!AdventureInitialPolicy.TaskIds.ToHashSet().SetEquals(p.Tasks.Keys)||
            h.Receipts.Any(r=>r is null||r.TaskId<1||r.PlayerRevision<2||r.PlayerRevision>p.Revision||r.ExperienceAward<0||r.CashBefore<0||r.CashAward<0||r.CashAfter<0||r.EquipmentProofs is null||r.EquipmentProofs.Count>32||r.EquipmentProofs.Any(e=>e is null)||r.Statistics<0||r.AcceptedMs<0||r.ItemGrants is null||r.ItemGrants.Count>1||!r.Finish&&r.ItemGrants.Count!=0||r.ItemGrants.Any(g=>g is null||g.Context is null)))
            throw new InvalidDataException("mobile_task_v2_history_shape");
    }
    // Structural profile checks are separate from mandatory trusted-source replay
    // at every Store load/write. This method never accepts a catalog from a save.
    internal static bool Eligible(OnlineState s,uint id)
    {
        if(!s.AdventurePlayers.TryGetValue(id,out var p)||p.MobileTaskFlow is null||!s.MobileMetricRecords.TryGetValue(id,out var metric)||
            metric.GrowthPolicy!=MobileTaskFlowContract.Policy||!MobileMetricStorePolicy.MapOf(metric).AllowsPortalTravel||
            !s.Gameplay.Actors.TryGetValue(id,out var a)||!s.Characters.TryGetValue(id,out var c)||
            c.ProvenanceKind!=AdventureInitialPolicy.ProvenanceKind||a.Generation!=p.CharacterGeneration||metric.CharacterGeneration!=p.CharacterGeneration||
            !AdventureInitialPolicy.ProfileValid(p)||p.AppearanceId!=1011||p.Gender!="male"||p.Sect!=0||p.Route!=0||
            !MobilePlayerDeathPolicy.ValidHealth(metric,p.Hp,p.MaxHp)||p.MaxHp!=100||a.Level is <1 or >2||a.Skills.Count!=0||a.Economy?.Cash is not{} actualCash||actualCash!=StructuralCash(p)||
            a.Economy.Skill3Recipes is not{Count:0}||a.Travel?.FightState!=0||a.Travel.PartyId is not null||
            p.CombatResources is not null||p.NoviceHunting is not null||p.OrdinaryCrafting is not null||p.OrdinaryProgression is not null||
            p.OrdinaryStorage is not null||p.HeadgearUse is not null||p.Quest283 is not null||p.FactionTravel is not null||p.CityTour is not null||
            p.StarterTraining is not null||p.StarterTown is not null||s.ActiveSkills.ContainsKey(id)||s.CombatSkills.ContainsKey(id)||s.MobileRuntimeRecords.ContainsKey(id))return false;
        try{Structure(p);if(!MobileTaskSourceItemPolicy.InventoryShape(p))return false;}catch(InvalidDataException){return false;}
        return true;
    }
    internal static void Validate(OnlineState s,StarterStoryMobileV2Catalog? catalog)
    {
        ValidateWorld(s,catalog);
        if(catalog is not null&&s.AdventurePlayers.Values.Any(p=>p.MobileTaskFlow is null))throw new InvalidDataException("mobile_task_v2_new_world_required");
        foreach(var (id,p) in s.AdventurePlayers)
        {
            if(p.MobileTaskFlow is not{} h)continue;
            Structure(p);
            if(catalog is null||h.CatalogIdentity!=catalog.Identity)throw new InvalidDataException("mobile_task_v2_trusted_catalog_required");
            if(!Eligible(s,id))throw new InvalidDataException("mobile_task_v2_profile");
            MobileTaskSourceItemPolicy.ValidateTimes(p);
            var verifiedGrants=new List<SourceItemGrantReceipt>();
            var tasks=AdventureInitialPolicy.TaskIds.ToDictionary(x=>x,_=>0L);
            long experience=0,cash=0,priorRevision=0;int sequence=0,level=1;var accepted=new HashSet<int>();var completed=new HashSet<int>();
            var growth=p.OrdinaryGrowth?.Receipts.OrderBy(x=>x.ExpectedPlayerRevision).ToArray()??[];int growIndex=0,equipIndex=0;
            var equipment=h.EquipmentReceipts.ToArray();
            if(equipment.Any(e=>e.CatalogIdentity!=catalog.Identity||e.PolicyIdentity!=catalog.SourceItems.Identity||!catalog.EquipmentEnabled))throw new InvalidDataException("task_equipment_catalog_identity");
            if(growth.Any(g=>h.Receipts.Any(t=>t.PlayerRevision==g.ExpectedPlayerRevision+1)))throw new InvalidDataException("mobile_task_v2_revision_collision");
            void ApplyGrowth(long before)
            {
                while(growIndex<growth.Length&&growth[growIndex].ExpectedPlayerRevision+1<before)
                {
                    var g=growth[growIndex++];if(experience<g.Cost)throw new InvalidDataException("mobile_task_v2_growth_unearned");
                    experience-=g.Cost;level=g.TargetLevel;
                }
            }
            void ApplyEquipment(long before)
            {
                while(equipIndex<equipment.Length&&equipment[equipIndex].PlayerRevisionAfter<before)
                {
                    var e=equipment[equipIndex++];ApplyGrowth(e.PlayerRevisionAfter);
                    if(e.Level!=level)throw new InvalidDataException("task_equipment_historical_level");
                }
            }
            foreach(var r in h.Receipts)
            {
                if(r.Sequence!=++sequence||r.PlayerRevision<=priorRevision||catalog.Capability(r.TaskId)!="")throw new InvalidDataException("mobile_task_v2_receipt_order_or_capability");
                ApplyEquipment(r.PlayerRevision);ApplyGrowth(r.PlayerRevision);priorRevision=r.PlayerRevision;
                if(r.Level!=level)throw new InvalidDataException("mobile_task_v2_receipt_level");
                var d=catalog.Story.Definitions[r.TaskId];var cell=catalog.Storage[r.TaskId];
                if(!tasks.ContainsKey(cell.Variable)||catalog.ActiveSlots.Any(x=>!tasks.ContainsKey(x)))throw new InvalidDataException("mobile_task_v2_storage_uninitialized");
                var sourceConditions=d.Conditions!;
                var proved=new List<StoredMobileTaskEquipmentProof>();
                var itemProofs=new List<StoredMobileTaskItemAvailabilityProof>();
                if(catalog.AcceptItemAvailabilityEnabled ? r.ItemAvailabilityProofs is null||r.ItemAvailabilityProofs.Count>32||r.ItemAvailabilityProofs.Any(x=>x is null) : r.ItemAvailabilityProofs is not null)
                    throw new InvalidDataException("task_item_receipt_version_or_catalog");
                bool ItemAvailability(StarterStoryCondition condition)
                {
                    if(r.Finish)throw new InvalidDataException("task_item_finish_consume_unsupported");
                    var proof=MobileTaskItemAvailabilityPolicy.FromValidatedPrefix(catalog,verifiedGrants,equipment.Take(equipIndex).ToArray(),
                        p.CharacterId,p.CharacterGeneration,r.PlayerRevision-1,r.TaskId,condition);
                    if(proof is null)return false;itemProofs.Add(proof);return true;
                }
                bool Equipment(StarterStoryCondition condition)
                {
                    var proof=MobileTaskEquipmentPolicy.Proof(catalog,verifiedGrants,equipment.Take(equipIndex).ToArray(),condition,p.CharacterId,p.CharacterGeneration,r.PlayerRevision-1);
                    if(proof is null)return false;proved.Add(proof);return true;
                }
                bool conditions=sourceConditions.Evaluate(r.Finish,x=>x.Kind switch {
                    StarterStoryConditionKind.MinimumLevel=>level>=x.Value,
                    StarterStoryConditionKind.TaskVariableEquals or StarterStoryConditionKind.TaskVariableGreaterThan or StarterStoryConditionKind.TaskVariableComparison=>
                        GsTaskVariableComparison.Matches(tasks.GetValueOrDefault(x.Key),x.Value,GsTaskVariableComparison.Mode(x)),
                    StarterStoryConditionKind.NoPlayerRoute=>p.Route==0,
                    StarterStoryConditionKind.PreviousTaskComplete=>completed.Contains(r.TaskId-1),
                    StarterStoryConditionKind.SpecifiedTaskComplete=>completed.Contains(x.Key),
                    // Replay the state before this receipt, not the player's later completed history.
                    StarterStoryConditionKind.SpecifiedTaskNotTaken=>!completed.Contains(x.Key)&&!accepted.Contains(x.Key),
                    StarterStoryConditionKind.PlayerSex=>StarterStoryConditionRules.MatchesPlayerSex(x.Value,p.Gender),
                    StarterStoryConditionKind.SourceEquipment=>Equipment(x),StarterStoryConditionKind.SourceItemAvailability=>ItemAvailability(x),_=>false});
                if(catalog.AcceptItemAvailabilityEnabled&&!itemProofs.SequenceEqual(r.ItemAvailabilityProofs!))throw new InvalidDataException("task_item_receipt_prefix_proof");
                if(!conditions||!proved.SequenceEqual(r.EquipmentProofs))throw new InvalidDataException("mobile_task_v2_receipt_prerequisite");
                if(!r.Finish)
                {
                    if(completed.Contains(r.TaskId)||!accepted.Add(r.TaskId)||catalog.ActiveSlots.Any(x=>tasks[x]!=0))throw new InvalidDataException("mobile_task_v2_accept_order");
                    int slot=catalog.ActiveSlots.First(x=>tasks[x]==0);if(r.ActiveSlot!=slot)throw new InvalidDataException("mobile_task_v2_accept_slot");
                    tasks[slot]=r.TaskId;tasks[cell.Variable]&=~cell.Mask;
                }
                else
                {
                    if(!accepted.Remove(r.TaskId)||!completed.Add(r.TaskId)||r.ActiveSlot==0||tasks.GetValueOrDefault(r.ActiveSlot)!=r.TaskId)throw new InvalidDataException("mobile_task_v2_finish_order");
                    foreach(int offset in new[]{0,10,20,30})tasks[r.ActiveSlot+offset]=0;
                    tasks[cell.Variable]|=cell.Mask;
                }
                long priorExp=experience,priorCash=cash;int statistics=0,grantIndex=0;
                foreach(var a in r.Finish?d.Actions!.Finish:d.Actions!.Accept)
                    switch(a.Kind){
                        case StarterStoryActionKind.Experience:experience=catalog.AwardExperience(experience,a.Amount);break;
                        case StarterStoryActionKind.Cash:cash=catalog.AwardCash(cash,a.Amount);break;
                        case StarterStoryActionKind.AddTaskVariable:tasks[a.Key]=checked(tasks[a.Key]+a.Amount);break;
                        case StarterStoryActionKind.SetTaskVariable:tasks[a.Key]=a.Amount;break;
                        case StarterStoryActionKind.Statistic:statistics=checked(statistics+a.Amount);break;
                        case StarterStoryActionKind.SourceItem:
                            if(!r.Finish||grantIndex>=r.ItemGrants.Count)throw new InvalidDataException("mobile_task_item_receipt_missing");
                            var grant=r.ItemGrants[grantIndex++];var context=MobileTaskSourceItemPolicy.Context(catalog,p,d,a,r.Sequence,r.PlayerRevision,r.AcceptedMs);
                            var definition=AuthorizedTaskItemGrant.FromCompiledFinish(catalog.SourceItems,context,a.Text,a.SourceName).Definition;
                            if(grant.Context!=context||grant.RawSourceArguments!=a.Text||!SourceItemGrantPolicy.ReceiptMatchesDefinition(grant,definition))throw new InvalidDataException("mobile_task_item_receipt_source_binding");
                            verifiedGrants.Add(grant);break;
                        default:throw new InvalidDataException("mobile_task_v2_action_unsupported");}
                if(r.CashBefore!=priorCash||r.CashAward!=cash-priorCash||r.CashAfter!=cash||r.ExperienceAward!=experience-priorExp||r.Statistics!=statistics||grantIndex!=r.ItemGrants.Count)throw new InvalidDataException("mobile_task_v2_reward_receipt");
            }
            ApplyEquipment(long.MaxValue);ApplyGrowth(long.MaxValue);
            if(s.Gameplay.Actors[id].Economy?.Cash!=cash||p.Experience!=experience||s.Gameplay.Actors[id].Level!=level||tasks.Any(x=>p.Tasks[x.Key]!=x.Value))throw new InvalidDataException("mobile_task_v2_replay_mismatch");
            SourceItemInventoryHostAdapter.ValidateTaskOnly(catalog.SourceItems,p,verifiedGrants,equipment);
            OrdinaryGrowthService.Validate(s);
        }
    }
}
internal sealed partial class BusinessStore
{
    private readonly StarterStoryMobileV2Catalog? _mobileTaskFlowCatalog;
    internal bool MobileTaskFlowEnabled=>_mobileTaskFlowCatalog is not null;
    private void ValidateMobileTaskFlow(OnlineState state)=>MobileTaskFlowPolicy.Validate(state,_mobileTaskFlowCatalog);
    internal void InitializeMobileTaskFlow(OnlineState proposal,uint id)
    {
        var catalog=_mobileTaskFlowCatalog??throw new InvalidOperationException("mobile_task_v2_disabled");var p=proposal.AdventurePlayers[id];
        if(p.Revision!=1||p.Experience!=0||p.Tasks.Values.Any(x=>x!=0)||p.MobileTaskFlow is not null||!proposal.MobileMetricRecords.TryGetValue(id,out var metric)||metric.GrowthPolicy is not null)
            throw new InvalidDataException("mobile_task_v2_fresh_required");
        p.Inventory.NextInstanceId=SharedDynamicInventoryAllocator.DynamicStart;
        p.MobileTaskFlow=new(){CatalogIdentity=catalog.Identity,Generation=p.CharacterGeneration};
        proposal.MobileMetricRecords[id]=metric with{GrowthPolicy=MobileTaskFlowContract.Policy};ValidateMobileTaskFlow(proposal);
    }
}

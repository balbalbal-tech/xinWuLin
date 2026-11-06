using Jianxia2.BusinessHost.SourceItems;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessScripts;
namespace Jianxia2.BusinessHost.StarterStory;
internal sealed partial class StarterStoryService
{
    private readonly StarterStoryMobileV2Catalog? mobileTaskFlow;
    private bool IsMobileV2(StarterStoryCaller caller)=>state.AdventurePlayers.TryGetValue(caller.CharacterId,out var p)&&p.MobileTaskFlow is not null;
    internal string MobileV2Capability(int id)=>mobileTaskFlow?.Capability(id)??"mobile_task_v2_disabled";
    private bool MobileV2Conditions(StarterStoryConditionRules rules,StoredAdventurePlayer p,LearningActor a,int id,bool finish,
        List<StoredMobileTaskEquipmentProof>? visitedProofs=null,List<StoredMobileTaskItemAvailabilityProof>? visitedItems=null,
        OnlineState? itemAuthorityState=null) =>
        rules.Evaluate(finish, new StarterStoryConditionContext(a.Level,
            // Preserve this profile's existing absent-variable zero behavior;
            // this callback does not normalize absent source configuration cells.
            (key, expected) => p.Tasks.GetValueOrDefault(key) == expected,
            () => p.Route == 0,
            () => Complete(p, id - 1),
            taskId => Complete(p, taskId),
            sourceSex => StarterStoryConditionRules.MatchesPlayerSex(sourceSex, p.Gender),
            condition => {
                var proof=mobileTaskFlow is null?null:MobileTaskEquipmentPolicy.CurrentProof(mobileTaskFlow,p,condition);
                if(proof is null)return false;
                visitedProofs?.Add(proof);return true;
            },
            (key, expected) => p.Tasks.GetValueOrDefault(key) > expected,
            (key, expected, mode) => GsTaskVariableComparison.Matches(p.Tasks.GetValueOrDefault(key),expected,mode),
            condition=>{
                if(finish||mobileTaskFlow?.AcceptItemAvailabilityEnabled!=true)return false;
                var proof=MobileTaskItemAvailabilityPolicy.Current(itemAuthorityState??state,mobileTaskFlow,p,id,condition);
                if(proof is null)return false;visitedItems?.Add(proof);return true;
            },
            taskId=>!Complete(p,taskId)&&ActiveSlot(p,taskId)==0));
    private string MobileV2Code(StoredAdventurePlayer p,LearningActor a,string npc,int id,bool finish,StarterStoryFixedContactProof? contact=null,OnlineState? itemAuthorityState=null)
    {
        if(mobileTaskFlow is null||p.MobileTaskFlow?.CatalogIdentity!=mobileTaskFlow.Identity)return "mobile_task_v2_catalog";
        string code=mobileTaskFlow.Capability(id);if(code.Length!=0)return code;
        var d=catalog.Definitions[id];code=contact is null?ContactCode(p,npc,finish?d.ToKey:d.FromKey):contact.Contact(p,mobileTaskFlow.Identity,npc,finish?d.ToKey:d.FromKey,id,finish);if(code.Length!=0)return code;
        if(Complete(p,id))return "starter_task_completed";
        if(finish ? ActiveSlot(p,id)==0 : ActiveSlot(p,id)!=0)return finish?"starter_task_not_accepted":"starter_task_already_accepted";
        if(!finish&&mobileTaskFlow.ActiveSlots.Any(slot=>p.Tasks[slot]!=0))return "mobile_task_v2_active_task_exists";
        if(!MobileV2Conditions(d.Conditions!,p,a,id,finish,itemAuthorityState:itemAuthorityState))return "starter_prerequisite";
        if(time.GetUtcNow().ToUnixTimeMilliseconds()<MobileTaskSourceItemPolicy.CommittedTime(p))return "mobile_task_clock_rollback";
        var reserve=finish?d.FinishReserve:d.AcceptReserve;
        if(p.Inventory.FreeCells<reserve.FreeCells||p.Inventory.MaximumWeight-p.Inventory.CurrentWeight<reserve.FreeWeight)return "starter_inventory_reserve";
        try
        {
            long exp=p.Experience,cash=a.Economy!.Cash!.Value;var variables=new Dictionary<int,long>(p.Tasks);
            foreach(var action in finish?d.Actions!.Finish:d.Actions!.Accept)
                switch(action.Kind){
                    case StarterStoryActionKind.Experience:exp=mobileTaskFlow.AwardExperience(exp,action.Amount);break;
                    case StarterStoryActionKind.Cash:cash=mobileTaskFlow.AwardCash(cash,action.Amount);break;
                    case StarterStoryActionKind.AddTaskVariable:variables[action.Key]=checked(variables[action.Key]+action.Amount);break;
                    case StarterStoryActionKind.SetTaskVariable:variables[action.Key]=action.Amount;break;
                    case StarterStoryActionKind.Statistic:break;
                    case StarterStoryActionKind.SourceItem:
                        if(!finish)return "mobile_task_item_accept_unsupported";
                        var context=MobileTaskSourceItemPolicy.Context(mobileTaskFlow,p,d,action,p.MobileTaskFlow!.Receipts.Count+1,checked(p.Revision+1),time.GetUtcNow().ToUnixTimeMilliseconds());
                        _=SourceItemInventoryHostAdapter.StageTaskGrant(mobileTaskFlow.SourceItems,p,AuthorizedTaskItemGrant.FromCompiledFinish(mobileTaskFlow.SourceItems,context,action.Text,action.SourceName),MobileTaskSourceItemPolicy.Receipts(p),reserve.FreeCells,reserve.FreeWeight,p.MobileTaskFlow!.EquipmentReceipts);
                        break;
                    default:return "mobile_task_v2_action_unsupported";}
            if(variables.Values.Any(x=>x is <0 or >int.MaxValue))return "mobile_task_v2_variable_domain";
        }
        catch(Exception e) when(e is OverflowException or InvalidDataException or InvalidOperationException){return "mobile_task_v2_reward_domain";}
        return "";
    }
    private StarterStoryReply ExecuteMobileV2(StarterStoryCaller caller,string npc,int id,long revision,bool finish,StarterStoryFixedContactProof? contact=null)=>
        Execute(caller,revision,(p,a)=>MobileV2Code(p,a,npc,id,finish,contact),(next,p,a,effects)=>
        {
            var rules=mobileTaskFlow!;var d=catalog.Definitions[id];var cell=rules.Storage[id];
            // Replay the same read-only path before slot/bitmap/reward mutation; only
            // visited successful equipment leaves contribute historical proofs.
            List<StoredMobileTaskEquipmentProof>? visitedProofs=null;
            List<StoredMobileTaskItemAvailabilityProof>? visitedItems=rules.AcceptItemAvailabilityEnabled?[]:null;
            if((finish?d.Conditions!.FinishExpression:d.Conditions!.AcceptExpression) is not null||rules.AcceptItemAvailabilityEnabled)
            {
                visitedProofs=[];
                if(!MobileV2Conditions(d.Conditions!,p,a,id,finish,visitedProofs,visitedItems,next))throw new InvalidDataException("task_condition_proof_changed");
            }
            int slot=finish?ActiveSlot(p,id):rules.ActiveSlots.First(s=>p.Tasks[s]==0);
            if(finish){foreach(int offset in new[]{0,10,20,30})p.Tasks[slot+offset]=0;p.Tasks[cell.Variable]|=cell.Mask;}
            else{p.Tasks[slot]=id;p.Tasks[cell.Variable]&=~cell.Mask;}
            long before=p.Experience,cashBefore=a.Economy!.Cash!.Value;
            // Conjunction-only profiles retain the exact legacy proof collection path.
            var proofs=visitedProofs?.ToArray()??(finish?d.Conditions!.Finish:d.Conditions!.Accept).Where(c=>c.Kind==StarterStoryConditionKind.SourceEquipment).Select(c=>MobileTaskEquipmentPolicy.CurrentProof(rules,p,c)??throw new InvalidDataException("task_equipment_finish_proof")).ToArray();
            
            var actions=finish?d.Actions!.Finish:d.Actions!.Accept;
            var h=p.MobileTaskFlow!;long acceptedMs=time.GetUtcNow().ToUnixTimeMilliseconds();var grants=new List<SourceItemGrantReceipt>();
            foreach(var action in actions)
            {
                if(action.Kind!=StarterStoryActionKind.SourceItem){ApplySourceActions(p,a,new[]{action},effects,rules);continue;}
                var context=MobileTaskSourceItemPolicy.Context(rules,p,d,action,h.Receipts.Count+1,checked(p.Revision+1),acceptedMs);
                var authority=AuthorizedTaskItemGrant.FromCompiledFinish(rules.SourceItems,context,action.Text,action.SourceName);
                var grant=SourceItemInventoryHostAdapter.StageTaskGrant(rules.SourceItems,p,authority,MobileTaskSourceItemPolicy.Receipts(p),d.FinishReserve.FreeCells,d.FinishReserve.FreeWeight,h.EquipmentReceipts);
                if(grant.Replayed||grant.PlayerRevision!=p.Revision+1)throw new InvalidDataException("mobile_task_item_stage_contract");
                p.Inventory=grant.Inventory;grants.Add(grant.Receipt);
                effects.Add(new("source-item-grant-only",action.SourceId,0,grant.Receipt.InstanceId,action.SourceName));
            }
            h.Receipts.Add(new(h.Receipts.Count+1,id,finish,checked(p.Revision+1),a.Level,slot,p.Experience-before,
                actions.Where(x=>x.Kind==StarterStoryActionKind.Statistic).Sum(x=>x.Amount),acceptedMs,grants.AsReadOnly(),cashBefore,a.Economy!.Cash!.Value-cashBefore,a.Economy.Cash.Value,Array.AsReadOnly(proofs)){ItemAvailabilityProofs=visitedItems?.AsReadOnly()});
        });
}


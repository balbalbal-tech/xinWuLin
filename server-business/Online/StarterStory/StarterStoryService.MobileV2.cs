using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessScripts;
namespace Jianxia2.BusinessHost.StarterStory;
internal sealed partial class StarterStoryService
{
    private readonly StarterStoryMobileV2Catalog? mobileTaskFlow;
    private bool IsMobileV2(StarterStoryCaller caller)=>state.AdventurePlayers.TryGetValue(caller.CharacterId,out var p)&&p.MobileTaskFlow is not null;
    internal string MobileV2Capability(int id)=>mobileTaskFlow?.Capability(id)??"mobile_task_v2_disabled";
    private bool MobileV2Conditions(IReadOnlyList<StarterStoryCondition> rules,StoredAdventurePlayer p,LearningActor a,int id)=>rules.All(c=>c.Kind switch{
        StarterStoryConditionKind.MinimumLevel=>a.Level>=c.Value,
        StarterStoryConditionKind.TaskVariableEquals=>p.Tasks.GetValueOrDefault(c.Key)==c.Value,
        StarterStoryConditionKind.NoPlayerRoute=>p.Route==0,
        StarterStoryConditionKind.PreviousTaskComplete=>Complete(p,id-1),_=>false});
    private string MobileV2Code(StoredAdventurePlayer p,LearningActor a,string npc,int id,bool finish)
    {
        if(mobileTaskFlow is null||p.MobileTaskFlow?.CatalogIdentity!=mobileTaskFlow.Identity)return "mobile_task_v2_catalog";
        string code=mobileTaskFlow.Capability(id);if(code.Length!=0)return code;
        var d=catalog.Definitions[id];code=ContactCode(p,npc,finish?d.ToKey:d.FromKey);if(code.Length!=0)return code;
        if(Complete(p,id))return "starter_task_completed";
        if(finish ? ActiveSlot(p,id)==0 : ActiveSlot(p,id)!=0)return finish?"starter_task_not_accepted":"starter_task_already_accepted";
        if(!finish&&mobileTaskFlow.ActiveSlots.Any(slot=>p.Tasks[slot]!=0))return "mobile_task_v2_active_task_exists";
        if(!MobileV2Conditions(finish?d.Conditions!.Finish:d.Conditions!.Accept,p,a,id))return "starter_prerequisite";
        if(!HasRoom(p))return "starter_inventory_reserve";
        try
        {
            long exp=p.Experience;var variables=new Dictionary<int,long>(p.Tasks);
            foreach(var action in finish?d.Actions!.Finish:d.Actions!.Accept)
                switch(action.Kind){
                    case StarterStoryActionKind.Experience:exp=mobileTaskFlow.AwardExperience(exp,action.Amount);break;
                    case StarterStoryActionKind.AddTaskVariable:variables[action.Key]=checked(variables[action.Key]+action.Amount);break;
                    case StarterStoryActionKind.SetTaskVariable:variables[action.Key]=action.Amount;break;
                    case StarterStoryActionKind.Statistic:break;
                    default:return "mobile_task_v2_action_unsupported";}
            if(variables.Values.Any(x=>x<0))return "mobile_task_v2_variable_domain";
        }
        catch(Exception e) when(e is OverflowException or InvalidDataException){return "mobile_task_v2_reward_domain";}
        return "";
    }
    private StarterStoryReply ExecuteMobileV2(StarterStoryCaller caller,string npc,int id,long revision,bool finish)=>
        Execute(caller,revision,(p,a)=>MobileV2Code(p,a,npc,id,finish),(next,p,a,effects)=>
        {
            var rules=mobileTaskFlow!;var d=catalog.Definitions[id];var cell=rules.Storage[id];
            int slot=finish?ActiveSlot(p,id):rules.ActiveSlots.First(s=>p.Tasks[s]==0);
            if(finish){foreach(int offset in new[]{0,10,20,30})p.Tasks[slot+offset]=0;p.Tasks[cell.Variable]|=cell.Mask;}
            else{p.Tasks[slot]=id;p.Tasks[cell.Variable]&=~cell.Mask;}
            long before=p.Experience;
            var actions=finish?d.Actions!.Finish:d.Actions!.Accept;
            ApplySourceActions(p,a,actions,effects,rules);
            var h=p.MobileTaskFlow!;
            h.Receipts.Add(new(h.Receipts.Count+1,id,finish,checked(p.Revision+1),a.Level,slot,p.Experience-before,
                actions.Where(x=>x.Kind==StarterStoryActionKind.Statistic).Sum(x=>x.Amount)));
        });
}

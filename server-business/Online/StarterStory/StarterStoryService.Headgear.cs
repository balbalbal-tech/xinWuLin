using Jianxia2.BusinessHost.Headgear;
using Jianxia2.BusinessHost.NoviceHunting;
using Jianxia2.BusinessHost.OrdinaryCrafting;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.StarterStory;
internal sealed partial class StarterStoryService
{
    internal bool HeadgearReplay(StarterStoryCaller c,StarterHeadgearRequest q,out StarterStoryReply? reply)
    {
        reply=null;
        if(!TryContext(c,out var p,out _,out var code)){reply=Rejected(code);return true;}
        if(p.HeadgearUse is not{} r)return false;
        bool same=r.OperationId==q.OperationId&&r.Consumed.InstanceId==q.InstanceId&&r.Consumed.Generation==q.ItemGeneration&&r.ExpectedPlayerRevision==q.ExpectedRevision&&r.ExpectedActorRevision==q.ExpectedActorRevision;
        reply=same?new(true,true,"",View(c),[]):Rejected(r.OperationId==q.OperationId?"headgear_operation_conflict":"headgear_already_used");return true;
    }
    internal StarterStoryReply UseHeadgear(StarterStoryCaller caller,StarterHeadgearRequest q)=>Execute(caller,q.ExpectedRevision,(p,a)=>
    {
        if(!OrdinaryCraftingPolicy.RequestValid(q.OperationId)||q.ItemGeneration!=1||q.InstanceId<1)return "headgear_request_invalid";
        if(q.ExpectedActorRevision!=a.Revision)return "headgear_actor_revision_stale";
        if(HeadgearPolicy.Choice(p)==0)return "headgear_profile_unsupported";
        if(p.HeadgearUse is not null)return "headgear_already_used";
        if(OrdinaryCraftingPolicy.Pending(p) is not null || OrdinaryCraftingRestHistory.Pending(p) is not null)return "headgear_craft_pending";
        if(p.OrdinaryGrowth?.Receipts.LastOrDefault()?.Timer is{Completed:false})return "headgear_growth_pending";
        if(p.NoviceHunting?.Completions.TryGetValue(281,out var gift)!=true||gift is null||gift.GrantedItem!=q.InstanceId||
            !p.Inventory.Items.TryGetValue(q.InstanceId,out var bag)||!NovicePolicy.IsHeadgear(bag))return "headgear_owned_reward_required";
        if(!p.Inventory.BagSlots.Contains(q.InstanceId))return "headgear_item_not_in_bag";
        if(p.Inventory.NextInstanceId>int.MaxValue)return "headgear_instance_exhausted";
        if(p.Inventory.CurrentWeight+5>p.Inventory.MaximumWeight)return "headgear_weight_exceeded";
        return "";
    },(next,p,a,effects)=>
    {
        int choice=HeadgearPolicy.Choice(p),cell=p.Inventory.BagSlots.IndexOf(q.InstanceId);long id=p.Inventory.NextInstanceId++;
        var bag=p.Inventory.Items[q.InstanceId];p.Inventory.Items.Remove(q.InstanceId);
        p.Inventory.Items.Add(id,new(){InstanceId=id,Generation=1,Genre=0,Detail=103,Particular=choice,Name=HeadgearPolicy.Name(choice),Quantity=1,Weight=5,RequiredLevel=8,EquipmentSlot=0,SourceCatalogSha256=HeadgearPolicy.CapSha256});
        p.Inventory.BagSlots[cell]=id;
        p.HeadgearUse=new(){CharacterId=p.CharacterId,Generation=p.CharacterGeneration,AppearanceId=p.AppearanceId,CreationSha256=p.PolicySha256,
            OperationId=q.OperationId,ExpectedPlayerRevision=q.ExpectedRevision,ExpectedActorRevision=q.ExpectedActorRevision,BagCell=cell,Consumed=bag,
            GrantedInstanceId=id,Particular=choice,SourceAddItemArguments=HeadgearPolicy.SourceVector(choice)};
        effects.Add(new("new-headgear-base-replacement",choice,q.InstanceId,id,"NEW fixed-base policy; no native Body/AddItem equivalence, equip, modifier, or appearance restoration"));
    });
}

using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
    private sealed record JournalRewardIntent(StarterStoryState Source,TaskJournalItemReceipt Item,long Epoch,string RequestId,long Connection,long Authentication,object Transport);
    private JournalRewardIntent? _journalRewardIntent;
    private void LocateTaskJournalReward(StarterStoryState shown,int taskId,TaskJournalItemReceipt item)
    {
        if(_starterStoryView!="journal"||!ReferenceEquals(shown,_starterStoryReply?.State)||_ui.TaskJournalSelection!=taskId||
            shown.CharacterId!=_selected||shown.Generation!=_cachedBusinessState?.Generation||!TaskJournalReceiptRules.Valid(shown)||
            shown.JournalRewards is not{} rewards||!shown.Tasks.Any(t=>t.TaskId==taskId&&t.Completed)||
            rewards.Receipts.SingleOrDefault(r=>r.TaskId==taskId)?.Items.Any(i=>ReferenceEquals(i,item))!=true||
            !CanSendStarterStory(StarterStoryOp.StateRequest))return;
        var transport=_connection;long connection=_connectionGeneration,authentication=_authenticationGeneration,epoch=_starterStoryEpoch;
        OpenStarterInventory();
        if(_starterStoryView=="inventory"&&_starterStoryEpoch==epoch+1&&
            _pendingStarterStory is {Opcode:StarterStoryOp.StateRequest} pending&&pending.Epoch==_starterStoryEpoch&&
            pending.Character==shown.CharacterId&&pending.Generation==shown.Generation&&
            ReferenceEquals(transport,_connection)&&connection==_connectionGeneration&&authentication==_authenticationGeneration&&
            _craftProductIntent is null)
            _journalRewardIntent=new(shown,item,pending.Epoch,pending.Id,connection,authentication,transport);
    }
    private long TakeTaskJournalReward(StarterStoryReply reply,StarterStoryPending? pending)
    {
        if(_journalRewardIntent is not{} intent)return 0;
        _journalRewardIntent=null;
        if(pending is null||pending.Opcode!=StarterStoryOp.StateRequest||pending.Id!=intent.RequestId||pending.Epoch!=intent.Epoch||
            intent.Epoch!=_starterStoryEpoch||intent.Connection!=_connectionGeneration||intent.Authentication!=_authenticationGeneration||
            !ReferenceEquals(intent.Transport,_connection)||intent.Source.CharacterId!=_selected||intent.Source.Generation!=_cachedBusinessState?.Generation||
            !reply.Accepted||!reply.Saved||reply.State is not{} state||reply.InventoryContext is not{} context||
            state.CharacterId!=intent.Source.CharacterId||state.Generation!=intent.Source.Generation||state.Revision<intent.Source.Revision||
            context.CharacterId!=state.CharacterId||context.Generation!=state.Generation||context.Revision!=state.Revision||
            context.ExpiresUnixMs<=DateTimeOffset.UtcNow.ToUnixTimeMilliseconds())return 0;
        var found=state.Items.Where(i=>i.InstanceId==intent.Item.InstanceId&&i.Generation==intent.Item.Generation&&i.BagCell is >=0 and <64&&i.EquipmentSlot==0).ToArray();
        var item=found.Length==1&&state.Items.Count(i=>i.BagCell==found[0].BagCell)==1?found[0]:null;
        _ui.SetAdventureNotice(item is null?"当前行囊未找到原奖励实例":"已定位原奖励实例 · 行囊第"+(item.BagCell+1)+"格");
        return item?.InstanceId??0;
    }
}

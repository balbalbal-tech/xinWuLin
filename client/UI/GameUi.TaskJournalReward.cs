using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.UI;
public partial class GameUi
{
    public event Action<StarterStoryState,int,TaskJournalItemReceipt>? StarterJournalRewardRequested;
    private void BindTaskJournalReward(SourcePrefabView panel,StarterStoryState state,long epoch)
    {
        int taskId=_journalSelected;
        if(_journalHistorySelected!=0||!TaskJournalReceiptRules.Valid(state)||state.JournalRewards is not{} rewards||
            !state.Tasks.Any(t=>t.TaskId==taskId&&t.Completed))return;
        var receipt=rewards.Receipts.SingleOrDefault(r=>r.TaskId==taskId);
        if(receipt?.Items.Count!=1)return;
        var item=receipt.Items[0];
        bool Current()=>epoch==_journalRenderEpoch&&Page=="adventure"&&_section=="starter-journal"&&!_starterBusy&&
            ReferenceEquals(panel,_sourcePanel)&&_journalOwner==state.CharacterId&&_journalGeneration==state.Generation&&
            _journalHistoryRevision==state.Revision&&_journalSelected==taskId&&_journalHistorySelected==0&&
            GodotObject.IsInstanceValid(panel)&&!panel.IsQueuedForDeletion()&&panel.IsInsideTree()&&panel.IsVisibleInTree();
        if(!Current())return;
        Button? button=null;
        button=panel.Bind("$giveUpBtn",()=>
        {
            if(!Current()||button is null||!GodotObject.IsInstanceValid(button)||button.IsQueuedForDeletion()||
                !button.IsInsideTree()||!button.IsVisibleInTree()||button.Disabled||!panel.IsAncestorOf(button))return;
            StarterJournalRewardRequested?.Invoke(state,taskId,item);
        },"TaskJournalRewardLocate");
        if(button is null)return;
        panel.SetText("$giveUpBtn","在行囊查找奖励");if(!Current())return;
        panel.SetVisible("$giveUpBtn",true);if(!Current())return;
        button.Disabled=false;if(!Current())return;
        button.FocusMode=Control.FocusModeEnum.All;if(!Current())return;
        button.TooltipText="NEW：明确读取一次当前行囊，只查原奖励实例；不领取、使用或替换物品。";
        _starterButtons.Add(button);
    }
}

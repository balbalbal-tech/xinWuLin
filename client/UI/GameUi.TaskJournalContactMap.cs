using Godot;
using Jianxia2.Shared;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.UI;
public partial class GameUi
{
    public event Action<StarterStoryState,int,AdventureWorldState,string>? StarterJournalMapRequested;
    // Reuse the hidden source abandon-button footprint; this binding has no abandon action.
    private void BindTaskJournalContactMap(SourcePrefabView panel,StarterStoryState state,IReadOnlyList<AdventureVisibleNpc> npcs,long epoch)
    {
        int taskId=_journalSelected;
        if(taskId is 283 or 294 or 295||_journalHistorySelected!=0||
            _npcMinimapSnapshot is not{} world||!ReferenceEquals(npcs,world.Npcs)||!world.Saved||
            world.CharacterId!=state.CharacterId||world.CharacterGeneration!=state.Generation||world.Self.Revision!=state.Revision)return;
        var task=state.Tasks.SingleOrDefault(t=>t.TaskId==taskId);
        var contact=task is null||task.Completed?null:TaskJournalModel.Contact(task,npcs);
        if(contact is null||!CanPreviewOrdinaryReadonlyNpc(world,contact.Key))return;
        bool Current()=>epoch==_journalRenderEpoch&&Page=="adventure"&&_section=="starter-journal"&&!_starterBusy&&
            ReferenceEquals(panel,_sourcePanel)&&_journalOwner==state.CharacterId&&_journalGeneration==state.Generation&&
            _journalHistoryRevision==state.Revision&&_journalSelected==taskId&&_journalHistorySelected==0&&
            GodotObject.IsInstanceValid(panel)&&!panel.IsQueuedForDeletion()&&panel.IsInsideTree()&&panel.IsVisibleInTree()&&
            CanPreviewOrdinaryReadonlyNpc(world,contact.Key);
        if(!Current())return;
        Button? button=null;
        button=panel.Bind("$giveUpBtn",()=>
        {
            if(!Current()||button is null||!GodotObject.IsInstanceValid(button)||button.IsQueuedForDeletion()||
                !button.IsInsideTree()||!button.IsVisibleInTree()||button.Disabled||!panel.IsAncestorOf(button))return;
            StarterJournalMapRequested?.Invoke(state,taskId,world,contact.Key);
        },"TaskJournalContactMapPreview");
        if(button is null)return;
        panel.SetText("$giveUpBtn","仅地图查看联系人");if(!Current())return;
        panel.SetVisible("$giveUpBtn",true);if(!Current())return;
        button.Disabled=false;if(!Current())return; // New read-only action does not inherit source abandon eligibility.
        button.FocusMode=Control.FocusModeEnum.All;if(!Current())return;
        button.TooltipText="NEW：关闭此日志，仅在当前泉州只读地图查看已确认联系人；不靠近、交谈、接交任务或重新查询。";
        _starterButtons.Add(button);
    }
}

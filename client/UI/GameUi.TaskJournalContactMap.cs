using Godot;
using Jianxia2.Shared;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.UI;
public partial class GameUi
{
    public event Action<StarterStoryState,int,AdventureWorldState,string>? StarterJournalMapRequested;
    private Action<StarterStoryState,IReadOnlyList<AdventureVisibleNpc>,Func<bool>>? _journalContactMapRefresh;
    // Reuse the hidden source abandon-button footprint; this binding has no abandon action.
    private void BindTaskJournalContactMap(SourcePrefabView panel,StarterStoryState state,IReadOnlyList<AdventureVisibleNpc> npcs,long epoch)
    {
        int taskId=_journalSelected;
        if(taskId is 283 or 294 or 295||_journalHistorySelected!=0)return;
        var task=state.Tasks.SingleOrDefault(t=>t.TaskId==taskId);
        if(task is null||task.Completed)return; // Completed rewards keep their separate binding.
        bool Scope()=>epoch==_journalRenderEpoch&&Page=="adventure"&&_section=="starter-journal"&&!_starterBusy&&
            ReferenceEquals(panel,_sourcePanel)&&_journalOwner==state.CharacterId&&_journalGeneration==state.Generation&&
            _journalHistoryRevision==state.Revision&&_journalSelected==taskId&&_journalHistorySelected==0&&
            GodotObject.IsInstanceValid(panel)&&!panel.IsQueuedForDeletion()&&panel.IsInsideTree()&&panel.IsVisibleInTree();
        if(!Scope())return;
        Button? button=null;
        AdventureWorldState? displayedWorld=null;
        AdventureVisibleNpc? displayedContact=null;
        long binding=0;
        (AdventureWorldState World,string Key,long Binding)? pressed=null;
        bool ButtonCurrent()=>Scope()&&button is not null&&GodotObject.IsInstanceValid(button)&&!button.IsQueuedForDeletion()&&
            button.IsInsideTree()&&panel.IsAncestorOf(button);
        bool Available()=>ButtonCurrent()&&button!.IsVisibleInTree()&&!button.Disabled&&
            displayedWorld is not null&&displayedContact is not null&&CanPreviewOrdinaryReadonlyNpc(displayedWorld,displayedContact.Key);
        button=panel.Bind("$giveUpBtn",()=>
        {
            var intent=pressed;pressed=null;
            if(intent is not{} click||!Available()||click.Binding!=binding||
                !ReferenceEquals(click.World,displayedWorld)||click.Key!=displayedContact!.Key)return;
            StarterJournalMapRequested?.Invoke(state,taskId,click.World,click.Key);
        },"TaskJournalContactMapPreview");
        if(button is null)return;
        button.ButtonDown+=()=>{pressed=Available()?(displayedWorld!,displayedContact!.Key,binding):null;};
        button.FocusExited+=()=>pressed=null;
        panel.SetText("$giveUpBtn","仅地图查看联系人");if(!ButtonCurrent())return;
        button.FocusMode=Control.FocusModeEnum.All;if(!ButtonCurrent())return;
        button.TooltipText="NEW：关闭此日志，仅在当前泉州只读地图查看已确认联系人；不靠近、交谈、接交任务或重新查询。";
        if(!ButtonCurrent())return;
        _starterButtons.Add(button);
        void Update(StarterStoryState shown,IReadOnlyList<AdventureVisibleNpc> freshNpcs,Func<bool> sourceCurrent)
        {
            if(!sourceCurrent()||!ReferenceEquals(shown,state)||!ButtonCurrent())return;
            var world=_npcMinimapSnapshot;
            var contact=TaskJournalModel.Contact(task,freshNpcs);
            bool valid=world is not null&&ReferenceEquals(freshNpcs,world.Npcs)&&world.Saved&&
                world.CharacterId==state.CharacterId&&world.CharacterGeneration==state.Generation&&world.Self.Revision==state.Revision&&
                contact is not null&&CanPreviewOrdinaryReadonlyNpc(world,contact.Key);
            long update=++binding;
            // Retire any held mouse/keyboard press before publishing the new displayed snapshot.
            pressed=null;displayedWorld=valid?world:null;displayedContact=valid?contact:null;
            bool Current()=>update==binding&&sourceCurrent()&&ButtonCurrent();
            button.Disabled=!valid;if(!Current())return;
            panel.SetVisible("$giveUpBtn",valid);if(!Current())return;
            button.FocusMode=valid?Control.FocusModeEnum.All:Control.FocusModeEnum.None;
        }
        _journalContactMapRefresh=Update;
        Update(state,npcs,Scope);
    }
}

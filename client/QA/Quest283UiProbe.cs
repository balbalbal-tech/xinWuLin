using Godot;
using Jianxia2.Client.UI;
using Jianxia2.Client.Business;
using Jianxia2.Shared;
namespace Jianxia2.Client.QA;

// Explicit synthetic presentation fixture. Uses the real retained source UI,
// never a production server reply, account, save, or task mutation.
public partial class Quest283UiProbe : Node
{
    private GameUi ui=null!;
    private int checks;
    private static IEnumerable<Node> Walk(Node node){yield return node;foreach(var child in node.GetChildren())foreach(var nested in Walk(child))yield return nested;}
    private Button FindButton(string name)=>Walk(ui).OfType<Button>().Single(b=>b.Name==name&&!b.IsQueuedForDeletion()&&b.IsVisibleInTree());
    private void Check(bool value,string label){if(!value)throw new InvalidDataException(label);checks++;GD.Print("PASS QUEST283_UI "+label);}
    private async Task Frames(){for(int i=0;i<4;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
    private async Task Click(Button button)
    {
        var point=button.GetGlobalTransformWithCanvas()*(button.Size/2);Check(button.IsVisibleInTree()&&!button.Disabled&&GetViewport().GetVisibleRect().HasPoint(point),"source_pointer_target_visible");
        GetViewport().GuiReleaseFocus();GetViewport().PushInput(new InputEventMouseMotion{Position=point,GlobalPosition=point},true);
        GetViewport().PushInput(new InputEventMouseButton{Position=point,GlobalPosition=point,ButtonIndex=MouseButton.Left,Pressed=true},true);await Frames();
        GetViewport().PushInput(new InputEventMouseButton{Position=point,GlobalPosition=point,ButtonIndex=MouseButton.Left,Pressed=false},true);await Frames();
    }
    public override async void _Ready()
    {
        try
        {
            GetTree().Root.Size=new(1440,900);GetTree().Root.ContentScaleSize=new(1440,900);GetTree().Root.ContentScaleMode=Window.ContentScaleModeEnum.CanvasItems;
            ui=new(){BusinessUiEnabled=true,AdventureUiEnabled=true};AddChild(ui);await Frames();
            var actor=new BusinessActorState{CharacterId=1,Generation=1,Name="测试少侠",Level=1,Adventure=new(){CharacterId=1,CharacterGeneration=1,AppearanceId=1011,Gender="male",Hp=100,MaxHp=100}};
            ui.ShowAdventureWorld(actor);string token=new('a',64);
            var task=new StarterStoryTaskState(283,Quest283Contract.TaskName,"yesou","xuan-ci",false,false,false,true,false,"","",Quest283Envelope.AcceptDialogue,[]);
            var menu=new StarterStoryMenu(token,1,1,10,"yesou","野叟",24849,1116,DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()+30000,[task]);
            int accepts=0,finishes=0;ui.StarterStoryTaskRequested+=(m,t,f)=>{Check(ReferenceEquals(m,menu)&&ReferenceEquals(t,task),"source_callback_exact_identity");if(f)finishes++;else accepts++;};
            ui.ShowStarterStoryMenu(menu,actor.Name);await Frames();
            var panel=Walk(ui).OfType<SourcePrefabView>().Single(p=>p.Name=="UnityLegacyNpcMainWindow"&&!p.IsQueuedForDeletion());
            Check(panel.SourcePath.EndsWith("NpcMainWindow.prefab"),"original_npc_prefab_retained");
            await Click(FindButton("StarterTask_283"));Check(ui.StarterStoryDialoguePage==0&&ui.StarterStoryText==Quest283Envelope.AcceptDialogue[0],"first_exact_original_page");
            await Click(FindButton("StarterDialogueContinue"));Check(ui.StarterStoryDialoguePage==1&&ui.StarterStoryText.Contains("PlayerName"),"second_original_page_keeps_source_template");
            await Click(FindButton("StarterDialogueContinue"));Check(ui.StarterStoryDialoguePage==2,"third_source_page");
            var retired=FindButton("StarterDialogueContinue").GetSignalConnectionList(Button.SignalName.Pressed).Select(c=>c["callable"].AsCallable()).ToArray();
            ui.SetStarterStoryBusy(true);foreach(var cb in retired)cb.Call();Check(accepts==0,"busy_prevents_double_commit");ui.SetStarterStoryBusy(false);
            await Click(FindButton("StarterDialogueContinue"));Check(accepts==1&&finishes==0,"only_explicit_last_page_accepts");
            ui.CloseStarterStoryLocally();foreach(var cb in retired)cb.Call();Check(accepts==1,"closed_source_callback_cannot_commit");await Frames();
            task=task with{Accepted=true,ObjectiveMet=true,CanAccept=false,CanFinish=true};menu=menu with{Session=new('b',64),NpcKey="xuan-ci",NpcName="玄慈",SourceSpawnId=15280,SourceEntryId=1252,Tasks=[task]};
            ui.ShowStarterStoryMenu(menu,actor.Name);await Frames();await Click(FindButton("StarterTask_283"));
            Check(finishes==1&&ui.StarterStoryDialoguePage==-1&&ui.StarterStoryText=="","empty_finish_has_no_invented_xuanci_dialogue");
            ui.CloseStarterStoryLocally();await Frames();
            var state=new Quest283State{Enabled=true,Saved=true,CharacterId=1,Generation=1,ActorRevision=12,PlayerRevision=12,PositionRevision=3,GsMap=204,ClientMap=10007,MovementSession=new('4',32),MapEpoch=token,Phase="completed",Sect=1,Experience=700,AcceptanceOperationId=new('2',32),AcceptanceReceiptSha256=token,CompletionOperationId=new('3',32),CompletionReceiptSha256=new('b',64),CompletionExperience=200,Task=task with{Accepted=false,Completed=true,CanFinish=false}};
            ui.ShowQuest283Journal(state,[],actor.Name);await Frames();
            var journal=Walk(ui).OfType<SourcePrefabView>().Single(p=>p.Name=="UnityLegacyQuestListForm"&&!p.IsQueuedForDeletion());
            Check(journal.SourcePath.EndsWith("QuestListForm.prefab"),"original_journal_prefab_retained");
            Check(ui.TaskJournalSelection==283&&ui.TaskJournalRowCount==1,"independent_283_projection_not_fake_twenty_task_state");
            Check(journal.Component<Label>("$chequeReward")!.Text.Contains("经验 +200")&&!journal.Component<Label>("$chequeReward")!.Text.Contains("经验 +500"),"actual_receipt_delta_not_assumed_reward");
            Check(FindButton("Quest283JournalNavigate").Disabled,"completed_task_cannot_navigate_or_finish_again");
            Check(journal.Component<Label>("$questDesc")!.Text.Contains("决定好了么")&&journal.Component<Label>("$questDesc")!.Text.Contains("交付对白原文为空"),"original_dialogue_provenance_visible");
            string output=OS.GetEnvironment("QUEST283_UI_OUTPUT");
            if(output.Length>0&&DisplayServer.GetName()!="headless"){Directory.CreateDirectory(output);await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);using var shot=GetViewport().GetTexture().GetImage();shot.SavePng(Path.Combine(output,"quest283-source-journal.png"));}
            ui.CloseStarterStoryLocally();ui.QueueFree();await Frames();ui=null!;panel=null!;journal=null!;retired=[];GC.Collect();GC.WaitForPendingFinalizers();await Frames();
            GD.Print($"QUEST283_UI_PASS checks={checks}; synthetic retained-source presentation only; no live task283 Host registration");GetTree().Quit(0);
        }
        catch(Exception error){GD.PrintErr("QUEST283_UI_FAILED "+error);GetTree().Quit(1);}
    }
}

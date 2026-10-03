using Godot;
using Jianxia2.Client.UI;
using Jianxia2.Shared;
using System.Text.Json;
namespace Jianxia2.Client.QA;

/// <summary>Original NPC/quest controls with explicit synthetic server packets.
/// No TCP or account writes. Pointer events exercise the actual GUI dispatcher.</summary>
public partial class SourceUiSlice3Probe : Node
{
    private GameUi _ui=null!;private int _checks;private readonly List<(ushort Op,object Body)> _requests=[];
    private QuestState _quest=new(){Id="1201",NativeQuestId=1201,Name="不平静的江湖",PublisherNpcId=13154,VerifierNpcId=13420,PublisherName="接引人",VerifierName="玄慈",Required=1,RewardExperience=70,RewardGold=0,CanAccept=true,Conditions=[new(){Type=1,TargetIds=[1002],Required=1,Supported=true}]};
    private WorldSnapshot Snapshot(QuestState quest)=>new(){RuntimeMode="unity-source",SelfId=1,MapId=10001,Players=[new(){Id=1,Name="原角色甲",MapId=10001,Level=1,Hp=10,MaxHp=10,Quests=[quest],NativeExperience=quest.Claimed?70:0}],Npcs=[new(){Id=13154,Name="接引人",Role="quest"},new(){Id=13420,Name="玄慈",SourceEntryId=1002,Role="quest"}]};
    public override async void _Ready()
    {
        try
        {
            GetTree().Root.Size=new Vector2I(1440,900);GetTree().Root.ContentScaleSize=new Vector2I(1440,900);GetTree().Root.ContentScaleMode=Window.ContentScaleModeEnum.CanvasItems;await Frames();
            var canvas=new CanvasLayer();AddChild(canvas);_ui=new GameUi();canvas.AddChild(_ui);_ui.Request+=(op,body)=>_requests.Add((op,body));await Frames();_ui.ShowWorld();_ui.UpdateWorld(Snapshot(_quest),0);await Frames();
            var introduction=new NpcDialogue{NpcId=13154,Title="接引人",Text="原任务接取",Quests=[_quest],Lines=[new(){Id=120110001,Text="[00fc00]NpcName[-]：又来了一位生力军。"},new(){Id=120110002,Text="[ffff00]PlayerName[-]：我该怎么做呢？"}]};
            Packet(Op.NpcDialogue,introduction);await Frames();Check(View("UnityLegacyDialogueForm").SourceNodeCount==11,"original 11-node DialogueForm");Check(_ui.SourceDialogueRemaining==2&&QuestRequests().Count==0,"opening dialogue does not acknowledge a quest");
            var text=Find<RichTextLabel>("DialogueText")!;Check(text.GetParsedText()=="接引人：又来了一位生力军。"&&text.Text.Contains("[color=#00fc00]"),"source NGUI color tags and name placeholders render without losing text");
            await Click(Button("DialogueNext"));Check(_ui.SourceDialogueRemaining==1&&QuestRequests().Count==0,"one pointer advance shows the second line without a quest mutation");
            Check(Find<RichTextLabel>("DialogueText")!.GetParsedText()=="原角色甲：我该怎么做呢？","second original line replaces rather than duplicates the first");
            _ui.CloseModal();await Frames();Check(QuestRequests().Count==0,"closing before completion sends no token");
            Packet(Op.NpcDialogue,introduction with{Lines=[]});await Frames();Check(View("UnityLegacyNpcMainWindow").SourceNodeCount==16,"original 16-node NPC menu");await Click(Button("NpcQuest_1201"));Check(View("UnityLegacyTaskForm").SourceNodeCount==29,"original 29-node TaskForm");await Click(Button("TaskAccept_1201"));
            var accept=QuestRequests().Single();Check(accept.Action=="accept"&&accept.NpcId==13154&&accept.QuestId=="1201"&&accept.DialogueToken=="","source accept sends the actual publisher and no dialogue token");Check(Button("TaskAccept_1201").Disabled,"pending task submission disables repeated clicks");
            Packet(Op.Result,new ActionResult{RequestOpcode=Op.Quest,Success=true,RequestId=accept.RequestId});_quest=_quest with{Accepted=true,CanAccept=false,Status="active"};_ui.UpdateWorld(Snapshot(_quest),0);await Frames();
            var talk=new NpcDialogue{NpcId=13420,Title="玄慈",Quests=[_quest],TalkQuestId=1201,DialogueToken="synthetic-once-token",Lines=[new(){Id=120120001,Text="[00fc00]PlayerName[-]：师傅，我已准备妥当了。"},new(){Id=120120002,Text="[ffff00]NpcName[-]：很好。"}]};
            Packet(Op.NpcDialogue,talk);await Frames();Check(QuestRequests().Count==1,"opening token-bearing dialogue still does not acknowledge");await Click(Button("DialogueNext"));Check(QuestRequests().Count==1,"intermediate token-bearing line does not acknowledge");await Click(Button("DialogueNext"));var ack=QuestRequests().Single(q=>q.Action=="talk");
            Check(ack.NpcId==13420&&ack.QuestId=="1201"&&ack.DialogueToken==talk.DialogueToken,"only final pointer advance acknowledges the exact server token");Check(_ui.SourceDialogueRemaining==0&&Find<Button>("DialogueNext")==null,"completed dialogue cannot be advanced a second time");
            Packet(Op.Result,new ActionResult{RequestOpcode=Op.Quest,Success=true,RequestId=ack.RequestId});_quest=_quest with{Progress=1,CanClaim=true,Status="ready",Conditions=[new(){Type=1,TargetIds=[1002],Required=1,Progress=1,Supported=true}]};_ui.UpdateWorld(Snapshot(_quest),0);await Frames();await Click(Button("NpcQuest_1201"));await Click(Button("TaskClaim_1201"));var claim=QuestRequests().Single(q=>q.Action=="claim");Check(claim.NpcId==13420&&claim.DialogueToken=="","claim remains an independent original task button action");
            Packet(Op.Result,new ActionResult{RequestOpcode=Op.Quest,Success=true,RequestId=claim.RequestId});_quest=_quest with{Claimed=true,CanClaim=false,Status="claimed"};_ui.UpdateWorld(Snapshot(_quest),0);_ui.OpenJournal();await Frames();Check(View("UnityLegacyQuestListForm").SourceNodeCount==70,"original 70-node quest list");Check(Find<SourceScrollRegion>("QuestListScroll")!=null&&Find<SourceScrollRegion>("QuestDetailScroll")!=null,"both original UIPanel clip regions exist");await Click(Button("QuestRow_1201"));Check(View("UnityLegacyQuestListForm").Component<Label>("$questName")!.Text==_quest.Name,"original source row controls the source details");Check(View("UnityLegacyQuestListForm").Component<Label>("$chequeReward")!.Text=="经验 70","native reward does not claim demo currency");
            int mutations=QuestRequests().Count;string longLine="[00fc00]NpcName[-]："+string.Concat(Enumerable.Repeat("这是用于验证原字号宽度与完整裁剪滚动的合成长对白。",70))+"末尾校验";
            Packet(Op.NpcDialogue,talk with{DialogueToken="synthetic-long-token",Lines=[new(){Id=99001,Text=longLine}]});await Frames();var scroll=Find<SourceScrollRegion>("DialogueTextScroll")!;Check(scroll.Maximum>0&&Button("DialogueNext").Disabled,"long source text requires scrolling rather than shrinking or truncating");Check(Find<RichTextLabel>("DialogueText")!.GetParsedText().EndsWith("末尾校验"),"all long text is retained including its final characters");
            for(int i=0;i<100&&!scroll.AtBottom;i++)await Wheel(scroll,MouseButton.WheelDown);Check(scroll.AtBottom&&!Button("DialogueNext").Disabled,"actual wheel events reveal the complete original text");float max=scroll.Maximum;await Wheel(scroll,MouseButton.WheelDown);Check(scroll.Offset==max,"scroll cannot overshoot the source content");Check(QuestRequests().Count==mutations,"scrolling alone never spends the token");
            _ui.CloseModal();await Frames();Check(QuestRequests().Count==mutations,"cancel after fully reading still sends no completion token");
            _ui.QueueFree();await Frames();GC.Collect();GC.WaitForPendingFinalizers();await Frames();
            GD.Print($"SOURCE_UI_SLICE3_PROBE PASS checks={_checks} synthetic=true TCP=false screenshots=false");GetTree().Quit();
        }
        catch(Exception e){GD.PushError("SOURCE_UI_SLICE3_PROBE FAIL "+e);GetTree().Quit(1);}
    }
    private void Packet(ushort op,object value)=>_ui.HandlePacket(new Packet(op,JsonSerializer.SerializeToUtf8Bytes(value,value.GetType(),WireJson.Options)));
    private List<QuestRequest> QuestRequests()=>_requests.Where(x=>x.Op==Op.Quest).Select(x=>(QuestRequest)x.Body).ToList();
    private static IEnumerable<Node> Walk(Node n){yield return n;foreach(var c in n.GetChildren())foreach(var child in Walk(c))yield return child;}
    private T? Find<T>(string name)where T:Node=>Walk(_ui).OfType<T>().FirstOrDefault(n=>n.Name==name&&!n.IsQueuedForDeletion());
    private SourcePrefabView View(string name)=>Find<SourcePrefabView>(name)??throw new Exception("Missing "+name);
    private Button Button(string name)=>Find<Button>(name)??throw new Exception("Missing "+name);
    private void Check(bool value,string message){if(!value)throw new Exception(message);_checks++;GD.Print("SOURCE_UI_SLICE3_CHECK "+message);}
    private async Task Frames(){for(int i=0;i<3;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
    private async Task Click(Button button)
    {
        var p=button.GetGlobalRect().GetCenter();Check(button.IsVisibleInTree()&&!button.Disabled,"visible source control "+button.Name);Check(GetViewport().GetVisibleRect().HasPoint(p),"source pointer within viewport "+button.Name);GetViewport().GuiReleaseFocus();GetViewport().PushInput(new InputEventMouseMotion{Position=p,GlobalPosition=p},true);GetViewport().PushInput(new InputEventMouseButton{Position=p,GlobalPosition=p,ButtonIndex=MouseButton.Left,ButtonMask=MouseButtonMask.Left,Pressed=true},true);await Frames();GetViewport().PushInput(new InputEventMouseButton{Position=p,GlobalPosition=p,ButtonIndex=MouseButton.Left,Pressed=false},true);await Frames();
    }
    private async Task Wheel(Control control,MouseButton direction)
    {var p=control.GetGlobalRect().GetCenter();GetViewport().PushInput(new InputEventMouseMotion{Position=p,GlobalPosition=p},true);GetViewport().PushInput(new InputEventMouseButton{Position=p,GlobalPosition=p,ButtonIndex=direction,Pressed=true},true);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);GetViewport().PushInput(new InputEventMouseButton{Position=p,GlobalPosition=p,ButtonIndex=direction,Pressed=false},true);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
}

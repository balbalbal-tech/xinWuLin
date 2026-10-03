using Godot;
using Jianxia2.Client.UI;
using Jianxia2.Shared;
namespace Jianxia2.Client.QA;

/// <summary>Source reset-parameter binding with synthetic long data, including
/// actual wheel/click dispatch. It never modifies source Transform values.</summary>
public partial class SourceUiScrollProbe : Node
{
    private GameUi _ui=null!;private int _checks;private readonly List<QuestState> _quests=[];
    private WorldSnapshot Snapshot(long experience=0)=>new(){RuntimeMode="unity-source",SelfId=1,MapId=10001,Players=[new(){Id=1,Name="原滚动测试",MapId=10001,Level=1,Hp=1,MaxHp=1,NativeExperience=experience,Quests=_quests}]};
    public override async void _Ready()
    {
        try
        {
            GetTree().Root.Size=new Vector2I(1440,900);GetTree().Root.ContentScaleSize=new Vector2I(1440,900);GetTree().Root.ContentScaleMode=Window.ContentScaleModeEnum.CanvasItems;await Frames();
            string description=string.Concat(Enumerable.Repeat("合成任务长文用于验证原字号、原宽度、原滚动边界与快照后的滚动保持。",80));
            for(uint i=1;i<=24;i++)_quests.Add(new(){Id=(1200+i).ToString(),NativeQuestId=1200+i,Name="原任务测试"+i,Description=description,Required=1,Accepted=true,RewardGold=0,RewardExperience=70,Conditions=[new(){Type=1,TargetIds=[1002],Required=1,Supported=true}],PublisherName="原发布者",VerifierName="原验收者"});
            var canvas=new CanvasLayer();AddChild(canvas);_ui=new GameUi();canvas.AddChild(_ui);await Frames();_ui.ShowWorld();_ui.UpdateWorld(Snapshot(),0);_ui.OpenJournal();await Frames();
            var left=Scroll("QuestListScroll");var right=Scroll("QuestDetailScroll");var first=Button("QuestRow_1201");
            Check(left.GetMeta("unity_scroll_reset_binding").AsString()=="source-parameters-new-binding","reset is explicitly a new binding of source parameters");Check(left.GetMeta("unity_scroll_content_pivot").AsInt32()==0&&left.GetMeta("unity_scroll_reset_position").AsVector2()==Vector2.Zero,"original TopLeft pivot and reset00 are retained");
            Check(left.Offset==0&&Inside(left,first),"first source row is visible immediately after original reset");var view=Find<SourcePrefabView>("UnityLegacyQuestListForm")!;var panel=view.Object("Scroll View")!;
            Check(Math.Abs(panel.Position.Y-370.1985f)<.001f&&view.SerializedNode(panel).GetProperty("components")[0].GetProperty("serialized").GetProperty("mClipOffset").GetProperty("y").GetSingle()==306,"source panel Transform and serialized clip offset are unchanged");
            for(int i=0;i<60&&!left.AtBottom;i++)await Wheel(left);Check(left.AtBottom&&Inside(left,Button("QuestRow_1224")),"last row is reachable with actual mouse wheel inside the original clip");float leftOffset=left.Offset;await Click(Button("QuestRow_1224"));left=Scroll("QuestListScroll");right=Scroll("QuestDetailScroll");
            Check(Math.Abs(left.Offset-leftOffset)<.1f,"selecting a scrolled source row preserves list offset");Check(Find<SourcePrefabView>("UnityLegacyQuestListForm")!.Component<Label>("$questName")!.Text=="原任务测试24","last row actually selects its original detail fields");Check(right.Maximum>0&&right.Offset==0,"new selected long detail starts at source reset position");
            for(int i=0;i<5;i++)await Wheel(right);float detailOffset=right.Offset;Check(detailOffset>0,"long original detail scrolls through pointer wheel events");_ui.UpdateWorld(Snapshot(1),0);await Frames();
            Check(Math.Abs(Scroll("QuestListScroll").Offset-leftOffset)<.1f&&Math.Abs(Scroll("QuestDetailScroll").Offset-detailOffset)<.1f,"unrelated authoritative snapshot refresh preserves both user scroll offsets");
            _ui.CloseModal();await Frames();_ui.OpenJournal();await Frames();Check(Scroll("QuestListScroll").Offset==0&&Scroll("QuestDetailScroll").Offset==0&&Inside(Scroll("QuestListScroll"),Button("QuestRow_1201")),"explicit close and reopen applies the original reset again");
            _ui.QueueFree();await Frames();GC.Collect();GC.WaitForPendingFinalizers();await Frames();GD.Print($"SOURCE_UI_SCROLL_PROBE PASS checks={_checks} synthetic=true TCP=false screenshots=false");GetTree().Quit();
        }
        catch(Exception e){GD.PushError("SOURCE_UI_SCROLL_PROBE FAIL "+e);GetTree().Quit(1);}
    }
    private static IEnumerable<Node> Walk(Node n){yield return n;foreach(var c in n.GetChildren())foreach(var child in Walk(c))yield return child;}
    private T? Find<T>(string name)where T:Node=>Walk(_ui).OfType<T>().FirstOrDefault(n=>n.Name==name&&!n.IsQueuedForDeletion());
    private SourceScrollRegion Scroll(string name)=>Find<SourceScrollRegion>(name)??throw new Exception("Missing "+name);
    private Button Button(string name)=>Find<Button>(name)??throw new Exception("Missing "+name);
    private static bool Inside(Control clip,Control control)=>clip.GetGlobalRect().HasPoint(control.GetGlobalRect().GetCenter());
    private void Check(bool value,string message){if(!value)throw new Exception(message);_checks++;GD.Print("SOURCE_UI_SCROLL_CHECK "+message);}
    private async Task Frames(){for(int i=0;i<3;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
    private async Task Wheel(Control control)
    {var p=control.GetGlobalRect().GetCenter();GetViewport().PushInput(new InputEventMouseMotion{Position=p,GlobalPosition=p},true);GetViewport().PushInput(new InputEventMouseButton{Position=p,GlobalPosition=p,ButtonIndex=MouseButton.WheelDown,Pressed=true},true);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);GetViewport().PushInput(new InputEventMouseButton{Position=p,GlobalPosition=p,ButtonIndex=MouseButton.WheelDown,Pressed=false},true);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
    private async Task Click(Button button)
    {Check(button.IsVisibleInTree()&&!button.Disabled,"source row accepts pointer input");var p=button.GetGlobalRect().GetCenter();GetViewport().GuiReleaseFocus();GetViewport().PushInput(new InputEventMouseMotion{Position=p,GlobalPosition=p},true);GetViewport().PushInput(new InputEventMouseButton{Position=p,GlobalPosition=p,ButtonIndex=MouseButton.Left,ButtonMask=MouseButtonMask.Left,Pressed=true},true);await Frames();GetViewport().PushInput(new InputEventMouseButton{Position=p,GlobalPosition=p,ButtonIndex=MouseButton.Left,Pressed=false},true);await Frames();}
}

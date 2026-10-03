using Godot;
using Jianxia2.Client.UI;
using Jianxia2.Shared;
namespace Jianxia2.Client.QA;

/// <summary>Original UI synthetic presentation/pointer contract. No TCP claims.</summary>
public partial class SourceUiSlice1Probe : Node
{
    private GameUi _ui=null!;private int _checks;private readonly List<(ushort Op,object Body)> _requests=[];private readonly List<(string User,string Password,bool Register)> _auth=[];
    public override async void _Ready()
    {
        try
        {
            GetTree().Root.Size=new Vector2I(1440,900);GetTree().Root.ContentScaleSize=new Vector2I(1440,900);GetTree().Root.ContentScaleMode=Window.ContentScaleModeEnum.CanvasItems;await Frames();
            var canvas=new CanvasLayer();AddChild(canvas);_ui=new GameUi();canvas.AddChild(_ui);_ui.Request+=(op,body)=>_requests.Add((op,body));_ui.Authenticate+=(user,password,register)=>_auth.Add((user,password,register));await Frames();
            Check(_ui.Size==new Vector2(1440,900),"explicit reference viewport size");
            Check(Find<SourcePrefabView>("UnityLoginForm")?.SourceNodeCount==112,"original 112-node UGUI login");
            Find<LineEdit>("Username")!.Text="source_probe";Find<LineEdit>("Password")!.Text="SourceProbeOnly123!";await Click(Button("LoginButton"));Check(_auth.Count==1&&!_auth[0].Register,"source login pointer submits exact form");
            await Click(Button("RegisterButton"));Check(Find<LineEdit>("RegistrationUsername")!.IsVisibleInTree(),"original register panel opens");await Click(Button("RegisterConfirmButton"));Check(_auth.Count==2&&_auth[1].Register,"original register confirm pointer");await Click(Button("RegistrationBackButton"));Check(Find<LineEdit>("Username")!.IsVisibleInTree(),"original registration back returns to login");
            _ui.ShowSourceLoading(.25f,"原加载窗测试");await Frames();Check(Find<SourcePrefabView>("UnityLoadingForm")?.SourceNodeCount==23,"original loading form");_ui.HideSourceLoading();await Frames();
            _ui.ShowWorld();var sword=new InventoryItem{InstanceId=42,Name="测试原槽兵刃",Kind="weapon",Quantity=1,RequiredLevel=1,AttackBonus=7};
            var player=new PlayerState{Id=1,Name="原界面测试",MapId=10001,Level=10,Hp=80,MaxHp=100,Mp=30,MaxMp=50,Gold=40,Inventory=[sword],InventoryCapacity=100};
            _ui.UpdateWorld(new WorldSnapshot{SelfId=1,MapId=10001,Players=[player]},0);await Frames();var hud=Find<SourcePrefabView>("UnityMainWindow")!;
            Check(hud.SourceNodeCount==117&&hud.SourcePath=="Assets/Resources/UI/Forms/MainWindow.prefab","original 117-node live UGUI HUD");Check(hud.Component<Label>("$playerName")!.Text==player.Name,"server name in source label");Check(Math.Abs(hud.At<SourcePrefabImage>("$myHpSlider/fg")!.Fill-.8f)<.001f,"server HP in source fill image");
            await Click(Button("OpenInventory"));Check(Find<SourcePrefabView>("UnityLegacyRoleBagForm")?.SourceNodeCount==273,"original bag pointer entry");Check(Find<Control>("JianghuNotebook")==null,"bag entry has no handmade notebook");await Click(Button("InventoryItem_42"));
            var tip=Find<SourcePrefabView>("UnityLegacyItemTips")!;Check(tip.SourceNodeCount==44,"original item tip");var equip=Button("EquipItem_42");Check(equip.ZIndex>Button("InventoryItem_42").ZIndex,"tip hit layer remains above bag");await Click(equip);Check(_requests.Any(x=>x.Op==Op.Equip&&x.Body is EquipRequest r&&r.InstanceId==42&&r.Equip),"original item action pointer sends exact equip request");
            _ui.CloseModal();_ui.ToggleInventory();await Frames();Check(Find<SourcePrefabView>("UnityLegacyRoleBagForm")!=null,"bag reopens");_ui.ToggleInventory();Check(!_ui.ModalOpen,"second bag shortcut closes");
            _ui.SetStatus("原提示窗测试");await Frames();Check(Find<SourcePrefabView>("UnityLegacyPromptBubblingBox")?.Component<Label>("Label")?.Text=="原提示窗测试","original notice receives status");
            GD.Print($"SOURCE_UI_SLICE1_PROBE PASS checks={_checks} synthetic=true TCP=false");GetTree().Quit();
        }
        catch(Exception e){GD.PushError("SOURCE_UI_SLICE1_PROBE FAIL "+e);GetTree().Quit(1);}
    }
    private static IEnumerable<Node> Walk(Node node){yield return node;foreach(var c in node.GetChildren())foreach(var n in Walk(c))yield return n;}
    private T? Find<T>(string name)where T:Node=>Walk(_ui).OfType<T>().FirstOrDefault(n=>n.Name==name&&!n.IsQueuedForDeletion());
    private Button Button(string name)=>Find<Button>(name)??throw new Exception("Missing "+name);
    private void Check(bool value,string message){if(!value)throw new Exception(message);_checks++;GD.Print("SOURCE_UI_SLICE1_CHECK "+message);}
    private async Task Frames(){for(int i=0;i<3;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
    private async Task Click(Button button)
    {
        var p=button.GetGlobalRect().GetCenter();Check(button.IsVisibleInTree()&&!button.Disabled,"visible source control "+button.Name);
        Check(GetViewport().GetVisibleRect().HasPoint(p),"source pointer within viewport "+button.Name);GetViewport().GuiReleaseFocus();GetViewport().PushInput(new InputEventMouseMotion{Position=p,GlobalPosition=p},true);
        GetViewport().PushInput(new InputEventMouseButton{Position=p,GlobalPosition=p,ButtonIndex=MouseButton.Left,ButtonMask=MouseButtonMask.Left,Pressed=true},true);await Frames();GetViewport().PushInput(new InputEventMouseButton{Position=p,GlobalPosition=p,ButtonIndex=MouseButton.Left,Pressed=false},true);await Frames();
    }
}

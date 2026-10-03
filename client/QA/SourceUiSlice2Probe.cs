using Godot;
using Jianxia2.Client.UI;
using Jianxia2.Shared;
using System.Text.Json;
namespace Jianxia2.Client.QA;

/// <summary>Source character/confirmation/native-ledger presentation contract.
/// Synthetic snapshots and requests; no account or server mutations.</summary>
public partial class SourceUiSlice2Probe : Node
{
    private GameUi _ui=null!;private int _checks;private readonly List<(ushort Op,object Body)> _requests=[];
    public override async void _Ready()
    {
        try
        {
            GetTree().Root.Size=new Vector2I(1440,900);GetTree().Root.ContentScaleSize=new Vector2I(1440,900);GetTree().Root.ContentScaleMode=Window.ContentScaleModeEnum.CanvasItems;await Frames();
            var canvas=new CanvasLayer();AddChild(canvas);_ui=new GameUi();canvas.AddChild(_ui);_ui.Request+=(op,body)=>_requests.Add((op,body));await Frames();
            Check(_ui.Size==new Vector2(1440,900),"explicit reference viewport size");
            _ui.HandlePacket(new Packet(Op.AuthResult,JsonSerializer.SerializeToUtf8Bytes(new AuthResult{Success=true,RuntimeMode="unity-source"},WireJson.Options)));
            Check(_ui.UnityRuntimeEnabled,"native mode is known before character selection");_ui.ShowCharacters([],"source_probe");await Frames();
            Check(View("UnityLegacyRoleCreatorForm").SourceNodeCount==118,"original 118-node role creator");Check(Button("CharacterBody_2011").Disabled&&Button("CharacterBody_1012").Disabled,"unavailable native bodies remain disabled");
            Find<LineEdit>("CharacterName")!.Text="原角色甲";await Click(Button("CreateCharacterButton"));
            Check(_requests.Any(x=>x.Op==Op.CharacterCreate&&x.Body is CharacterCreateRequest r&&r.AppearanceId==1011&&r.Gender=="male"&&r.Archetype=="sword"&&r.Name=="原角色甲"),"native creation submits verified role1011 combination");
            var active=Enumerable.Range(1,4).Select(i=>new CharacterSummary{Id=(uint)i,Name="角色"+i,Level=1,AppearanceId=1011}).ToArray();var archived=new CharacterSummary{Id=9,Name="原封存角色",Archived=true};
            _ui.ShowCharacters(active,"source_probe",[archived]);await Frames();var selector=View("UnityLegacyRoleSelectorForm");Check(selector.SourceNodeCount==102,"original 102-node role selector");
            await Click(Button("SelectCharacter_2"));await Click(Button("EnterSelectedCharacter"));Check(_requests.Any(x=>x.Op==Op.CharacterSelect&&x.Body is CharacterSelectRequest r&&r.CharacterId==2),"source enter control uses the selected identity");
            var clip=selector.Object("$itemGrid?")!.GetNode<Control>("SourcePanelClip");var content=clip.GetNode<Control>("SourcePanelContent");float y=content.Position.Y;var point=clip.GetGlobalRect().GetCenter();
            GetViewport().PushInput(new InputEventMouseMotion{Position=point,GlobalPosition=point},true);GetViewport().PushInput(new InputEventMouseButton{Position=point,GlobalPosition=point,ButtonIndex=MouseButton.WheelDown,Pressed=true},true);await Frames();GetViewport().PushInput(new InputEventMouseButton{Position=point,GlobalPosition=point,ButtonIndex=MouseButton.WheelDown,Pressed=false},true);await Frames();
            Check(content.Position.Y<y,"original role panel scrolls to the fourth slot");Check(clip.GetGlobalRect().HasPoint(Button("SelectCharacter_4").GetGlobalRect().GetCenter()),"fourth role is inside original clip after scrolling");await Click(Button("SelectCharacter_4"));Check(selector.Component<Label>("$RoleName")!.Text=="角色4","fourth source row actually becomes selected");Check(SourcePrefabView.ChildNamed((Control)Button("SelectCharacter_4").GetParent(),"$select")!.IsVisibleInTree(),"source nested selected overlay remains visible");await Click(Button("ArchiveSelectedCharacter"));
            Check(View("UnityLegacyInputForm").SourceNodeCount==18,"original input form is used for confirmation");Check(Button("ConfirmCharacterArchive").Disabled,"confirmation cannot submit an empty name");
            Fill("CharacterLifecycleName","错误名字");await Frames();Check(Button("ConfirmCharacterArchive").Disabled,"wrong name does not enable archive");await Click(Button("CancelCharacterLifecycle"));Check(!_requests.Any(x=>x.Op==Op.CharacterArchive),"cancel sends no archive request");
            await Click(Button("ArchiveSelectedCharacter"));Fill("CharacterLifecycleName","角色4");await Frames();await Click(Button("ConfirmCharacterArchive"));Check(_requests.Any(x=>x.Op==Op.CharacterArchive&&x.Body is CharacterLifecycleRequest r&&r.CharacterId==4&&r.ConfirmName=="角色4"&&r.RequestId.Length>0),"exact identity/name/token submitted only after confirmation");
            _ui.ShowCharacters(active.Take(3).ToArray(),"source_probe",[archived,active[3]with{Archived=true}]);await Frames();await Click(Button("OpenArchivedCharacters"));await Click(Button("SelectCharacter_4"));await Click(Button("RestoreSelectedCharacter"));Fill("CharacterLifecycleName","角色4");await Frames();await Click(Button("ConfirmCharacterRestore"));Check(_requests.Any(x=>x.Op==Op.CharacterRestore&&x.Body is CharacterLifecycleRequest r&&r.CharacterId==4),"original recovery control preserves archive workflow");
            _ui.ShowWorld();var item=new InventoryItem{InstanceId=42,NativeItemId=1001,Name="戒刀",Kind="weapon",Quantity=1,IconId=10001,IconAtlas="UI_Item",IconSprite="wea_bla_003a0",Description="源物品说明"};
            var player=new PlayerState{Id=1,NativeRoleId=1011,Name="原角色甲",MapId=10001,Level=1,Hp=1,MaxHp=1,Mp=0,MaxMp=0,NativeExperience=70,NextLevelExperience=0,ProgressionStatus="native_exp_ledger_level_curve_unresolved",CombatStatus="native_combat_host_unavailable",Inventory=[item]};
            _ui.UpdateWorld(new WorldSnapshot{RuntimeMode="unity-source",SelfId=1,MapId=10001,Players=[player]},0);await Frames();var hud=View("UnityMainWindow");
            Check(hud.Component<Label>("$lblexp")!.Text=="70"&&hud.Component<Label>("$lblexp")!.TooltipText.Contains("等级曲线尚未恢复"),"native experience is shown without invented level denominator");Check(hud.Component<Label>("$hpLbl")!.Text=="—"&&hud.Component<Label>("$mpLbl")!.Text=="—"&&hud.Component<Label>("$hpLbl")!.TooltipText.Contains("原战斗属性宿主尚未恢复")&&hud.At<SourcePrefabImage>("$myHpSlider/fg")!.Fill==0,"host sentinel HP is not advertised as real native combat stats");
            _ui.ToggleInventory();await Frames();var bag=View("UnityLegacyRoleBagForm");Check(bag.Component<Label>("$PresentExpLabel")!.Text=="70"&&bag.Component<Label>("$NeedExpLabel")!.Text=="待恢复","native ledger reaches original bag labels");
            var slot=(Control)Button("InventoryItem_42").GetParent();var icon=SourcePrefabView.ChildComponent<SourcePrefabImage>(slot,"$icon")!.Texture as AtlasTexture;
            Check(icon!=null&&icon.Region==new Rect2(1523,2,104,112),"item1001 uses exact original atlas rectangle");Check(icon!.Margin==new Rect2(9,4,16,8)&&icon.GetSize()==new Vector2(120,120),"source trimmed sprite preserves 120-square logical padding");
            await Click(Button("InventoryItem_42"));var tip=View("UnityLegacyItemTips");_ui.ShowSourceLoading(.5f,"叠层测试");await Frames();var loading=View("UnityLoadingForm");Check(loading.ZIndex==4000&&!loading.ZAsRelative&&loading.ZIndex>Button("EquipItem_42").ZIndex,"source loading wrapper stays above an open item modal");
            _ui.HideSourceLoading();_ui.CloseModal();await Frames();GD.Print($"SOURCE_UI_SLICE2_PROBE PASS checks={_checks} synthetic=true TCP=false screenshots=false");GetTree().Quit();
        }
        catch(Exception e){GD.PushError("SOURCE_UI_SLICE2_PROBE FAIL "+e);GetTree().Quit(1);}
    }
    private static IEnumerable<Node> Walk(Node node){yield return node;foreach(var c in node.GetChildren())foreach(var n in Walk(c))yield return n;}
    private T? Find<T>(string name)where T:Node=>Walk(_ui).OfType<T>().FirstOrDefault(n=>n.Name==name&&!n.IsQueuedForDeletion());
    private SourcePrefabView View(string name)=>Find<SourcePrefabView>(name)??throw new Exception("Missing "+name);
    private Button Button(string name)=>Find<Button>(name)??throw new Exception("Missing "+name);
    private void Check(bool value,string message){if(!value)throw new Exception(message);_checks++;GD.Print("SOURCE_UI_SLICE2_CHECK "+message);}
    private void Fill(string name,string text){var field=Find<LineEdit>(name)??throw new Exception("Missing "+name);field.Text=text;field.EmitSignal(LineEdit.SignalName.TextChanged,text);}
    private async Task Frames(){for(int i=0;i<3;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
    private async Task Click(Button button)
    {
        var p=button.GetGlobalRect().GetCenter();Check(button.IsVisibleInTree()&&!button.Disabled,"visible source control "+button.Name);Check(GetViewport().GetVisibleRect().HasPoint(p),"source pointer within viewport "+button.Name);GetViewport().GuiReleaseFocus();GetViewport().PushInput(new InputEventMouseMotion{Position=p,GlobalPosition=p},true);
        GetViewport().PushInput(new InputEventMouseButton{Position=p,GlobalPosition=p,ButtonIndex=MouseButton.Left,ButtonMask=MouseButtonMask.Left,Pressed=true},true);await Frames();GetViewport().PushInput(new InputEventMouseButton{Position=p,GlobalPosition=p,ButtonIndex=MouseButton.Left,Pressed=false},true);await Frames();
    }
}
